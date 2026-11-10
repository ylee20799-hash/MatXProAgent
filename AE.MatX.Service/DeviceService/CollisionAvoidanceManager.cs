using System.Diagnostics;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;

namespace AE.MatX.Service.DeviceService
{
    /// <summary>
    /// 双臂业务所有权与X轴预约仲裁；硬件等待不持有全局锁。
    /// </summary>
    public class CollisionAvoidanceManager : ICollisionAvoidanceManager
    {
        private const float SafeThreshold = 20f;
        private const int WaitTimeoutMs = 60000;
        private readonly object collisionLock = new();
        private readonly Dictionary<ArmType, ArmMotionState> motionStates = new()
        {
            [ArmType.Liquid] = new(), [ArmType.Gripper] = new()
        };
        private readonly Dictionary<ArmType, BusinessScope> businesses = new();
        private readonly HashSet<ArmType> faults = new();
        private readonly HashSet<ArmType> unknownAxes = new();
        private readonly AsyncLocal<BusinessScope?> currentBusiness = new();
        private Func<IDisposable?>? tryAcquireGripperOperationScope;
        private bool initializing;
        private long generation;
        private long nextPlanId;

        public void SetGripperOperationScope(Func<IDisposable> acquireGripperOperationScope, Func<IDisposable?>? tryAcquireGripperOperationScope = null)
        {
            if (tryAcquireGripperOperationScope == null)
                throw new ArgumentException("抓手业务锁必须提供非阻塞获取入口", nameof(tryAcquireGripperOperationScope));
            lock (collisionLock) this.tryAcquireGripperOperationScope = tryAcquireGripperOperationScope;
        }

        public async Task<MethodResult<bool>> ExecuteBusinessAsync(ArmType arm, Func<Task<MethodResult<bool>>> execute)
        {
            if (!motionStates.ContainsKey(arm)) return MethodResult<bool>.Fail("无效的机械臂业务");
            BusinessScope scope;
            long requestGeneration;
            lock (collisionLock) requestGeneration = generation;
            var timer = Stopwatch.StartNew();
            while (true)
            {
                lock (collisionLock)
                {
                    if (requestGeneration != generation)
                        return MethodResult<bool>.Fail("等待中的机械臂业务已取消");
                    if (initializing || faults.Contains(arm) || unknownAxes.Count > 0)
                        return MethodResult<bool>.Fail("机械臂状态故障或正在初始化，请确认安全并重新初始化");
                    if (!businesses.ContainsKey(arm) && motionStates[arm].PlanId == 0)
                    {
                        scope = new BusinessScope(arm, generation);
                        businesses.Add(arm, scope);
                        break;
                    }
                    if (currentBusiness.Value != null || timer.ElapsedMilliseconds >= WaitTimeoutMs)
                        return MethodResult<bool>.Fail("机械臂业务占用等待超时或不允许嵌套业务");
                }
                await Task.Delay(50);
            }
            var previous = currentBusiness.Value;
            currentBusiness.Value = scope;
            bool successful = false;
            try
            {
                var result = await execute();
                lock (collisionLock)
                {
                    if (scope.Generation != generation)
                        return MethodResult<bool>.Fail("机械臂业务已停止，必须重新初始化");
                    successful = result.IsSuccessful;
                }
                return result;
            }
            catch (Exception exception)
            {
                return MethodResult<bool>.Fail($"机械臂业务异常：{exception.Message}");
            }
            finally
            {
                currentBusiness.Value = previous;
                lock (collisionLock)
                {
                    if (!successful || scope.Generation != generation) faults.Add(arm);
                    businesses.Remove(arm);
                    Monitor.PulseAll(collisionLock);
                }
            }
        }

        public bool HasRecoveryBlock
        {
            get
            {
                lock (collisionLock) return initializing || faults.Count > 0 || unknownAxes.Count > 0;
            }
        }

        public void ThrowIfBusinessInvalid()
        {
            lock (collisionLock)
            {
                var scope = currentBusiness.Value;
                if (scope != null && (scope.Generation != generation || faults.Contains(scope.Arm)
                    || !businesses.TryGetValue(scope.Arm, out var owner) || owner != scope))
                    throw new OperationCanceledException("机械臂业务已停止或所有权失效");
            }
        }

        public void InvalidatePendingMoves()
        {
            lock (collisionLock)
            {
                generation++;
                foreach (var entry in motionStates)
                    if (entry.Value.Running) unknownAxes.Add(entry.Key);
                Monitor.PulseAll(collisionLock);
            }
        }

        public MethodResult<bool> ExecuteInitialization(ArmType arm, Func<MethodResult<bool>> initialize)
            => ExecuteInitializationAsync(new[] { arm }, () => Task.FromResult(initialize())).GetAwaiter().GetResult();

        public async Task<MethodResult<bool>> ExecuteInitializationAsync(ArmType[] arms, Func<Task<MethodResult<bool>>> initialize)
        {
            long startedGeneration;
            lock (collisionLock)
            {
                if (arms == null || arms.Length == 0 || arms.Any(arm => !motionStates.ContainsKey(arm)))
                    return MethodResult<bool>.Fail("无效的初始化机械臂");
                if (initializing || businesses.Count > 0 || motionStates.Values.Any(state => state.PlanId != 0))
                    return MethodResult<bool>.Fail("机械臂业务或运动尚未结束，不能并发初始化");
                initializing = true;
                startedGeneration = generation;
            }
            bool successful = false;
            try
            {
                var result = await initialize();
                lock (collisionLock)
                {
                    if (startedGeneration != generation)
                        return MethodResult<bool>.Fail("初始化期间已停止，请确认设备停止后重新初始化");
                    successful = result.IsSuccessful;
                }
                return result;
            }
            catch (Exception exception)
            {
                return MethodResult<bool>.Fail($"机械臂初始化异常：{exception.Message}");
            }
            finally
            {
                lock (collisionLock)
                {
                    foreach (var arm in arms)
                    {
                        if (successful && startedGeneration == generation)
                        {
                            faults.Remove(arm);
                            unknownAxes.Remove(arm);
                        }
                        else unknownAxes.Add(arm);
                    }
                    initializing = false;
                    Monitor.PulseAll(collisionLock);
                }
            }
        }

        // 保留调用入口；仅等待预约，不重发已经失败的硬件运动。
        public MethodResult<bool> CheckCollisionRiskWithRetry(ILiquidDevice liquidDevice, IGripperDevice gripperDevice, ArmType moveArm, float targetPosition,
            Func<float, short, MethodResult<bool>> liquidAxisFunc, Func<float, short, MethodResult<bool>> gripperAxisFunc, int maxRetries = 3)
            => CheckCollisionRisk(liquidDevice, gripperDevice, moveArm, targetPosition, liquidAxisFunc, gripperAxisFunc);

        public MethodResult<bool> CheckCollisionRisk(ILiquidDevice liquidDevice, IGripperDevice gripperDevice, ArmType moveArm, float targetPosition,
            Func<float, short, MethodResult<bool>> liquidAxisFunc, Func<float, short, MethodResult<bool>> gripperAxisFunc)
        {
            if (!motionStates.ContainsKey(moveArm) || !float.IsFinite(targetPosition))
                return MethodResult<bool>.Fail("无效的X轴运动请求");
            long requestGeneration;
            var business = currentBusiness.Value;
            lock (collisionLock) requestGeneration = generation;
            var timer = Stopwatch.StartNew();
            try
            {
                while (timer.ElapsedMilliseconds < WaitTimeoutMs)
                {
                    MovePlan? plan = null;
                    Func<IDisposable?>? scopeFactory = null;
                    IDisposable? gripperScope = null;
                    try
                    {
                        lock (collisionLock)
                        {
                            var validation = ValidateRequest(moveArm, requestGeneration);
                            if (!validation.IsSuccessful) return validation;
                            if (business != null) business.Waiting = false;
                            if (!initializing)
                            {
                                var refresh = RefreshIdlePositions(liquidDevice, gripperDevice);
                                if (!refresh.IsSuccessful) return refresh;
                                if (CanReserve(moveArm, targetPosition, out bool avoidance))
                                {
                                    var other = OtherArm(moveArm);
                                    if (avoidance && faults.Contains(other))
                                        return MethodResult<bool>.Fail("被动避让机械臂业务故障，请重新初始化");
                                    if (avoidance && businesses.TryGetValue(other, out var otherBusiness))
                                    {
                                        if (business != null && otherBusiness.Waiting)
                                            return MethodResult<bool>.Fail("双臂业务相互依赖，已拒绝运动，请调整业务顺序并重新初始化");
                                        if (business != null) business.Waiting = true;
                                    }
                                    else if (avoidance && moveArm == ArmType.Liquid && tryAcquireGripperOperationScope != null)
                                        scopeFactory = tryAcquireGripperOperationScope;
                                    else
                                        plan = ReservePlan(moveArm, targetPosition, avoidance, requestGeneration);
                                }
                            }
                        }
                        if (scopeFactory != null)
                        {
                            // 不占预约、不持全局锁等待外层转运锁。
                            gripperScope = scopeFactory();
                            if (gripperScope != null)
                            {
                                lock (collisionLock)
                                {
                                    var validation = ValidateRequest(moveArm, requestGeneration);
                                    if (!validation.IsSuccessful) return validation;
                                    if (!initializing)
                                    {
                                        var refresh = RefreshIdlePositions(liquidDevice, gripperDevice);
                                        if (!refresh.IsSuccessful) return refresh;
                                        if (CanReserve(moveArm, targetPosition, out bool avoidance)
                                            && (!avoidance || (!businesses.ContainsKey(ArmType.Gripper) && !faults.Contains(ArmType.Gripper))))
                                            plan = ReservePlan(moveArm, targetPosition, avoidance, requestGeneration);
                                    }
                                }
                            }
                        }
                        if (plan != null)
                            return ExecuteMovePlan(plan, liquidDevice, gripperDevice, liquidAxisFunc, gripperAxisFunc);
                    }
                    finally { gripperScope?.Dispose(); }
                    lock (collisionLock) Monitor.Wait(collisionLock, 100);
                }
                return MethodResult<bool>.Fail($"等待X轴预约超时，机械臂={moveArm}，目标X={targetPosition}");
            }
            catch (Exception exception)
            {
                return MethodResult<bool>.Fail($"X轴仲裁异常：{exception.Message}");
            }
            finally
            {
                lock (collisionLock)
                {
                    if (business != null) business.Waiting = false;
                    Monitor.PulseAll(collisionLock);
                }
            }
        }

        private MethodResult<bool> ValidateRequest(ArmType arm, long requestGeneration)
        {
            var scope = currentBusiness.Value;
            if (requestGeneration != generation || (scope != null && scope.Generation != generation))
                return MethodResult<bool>.Fail("X轴运动请求已取消");
            if (unknownAxes.Count > 0 || faults.Contains(arm))
                return MethodResult<bool>.Fail("机械臂状态未知或业务故障，请确认设备停止并重新初始化");
            if (scope != null && (scope.Arm != arm || !businesses.TryGetValue(arm, out var active) || active != scope))
                return MethodResult<bool>.Fail("X轴业务所有权已失效或机械臂不匹配");
            if (businesses.TryGetValue(arm, out var owner) && owner != scope)
                return MethodResult<bool>.Fail("机械臂正在执行业务，禁止外部X运动");
            return MethodResult<bool>.Success();
        }

        private static ArmType OtherArm(ArmType arm) => arm == ArmType.Liquid ? ArmType.Gripper : ArmType.Liquid;

        private MethodResult<bool> RefreshIdlePositions(ILiquidDevice liquidDevice, IGripperDevice gripperDevice)
        {
            foreach (var entry in motionStates)
            {
                if (entry.Value.PlanId != 0) continue;
                var result = entry.Key == ArmType.Liquid ? liquidDevice.GetXAxis() : gripperDevice.GetXAxis();
                if (!result.IsSuccessful || !float.IsFinite(result.Data))
                    return MethodResult<bool>.Fail($"{entry.Key}实际X位置读取失败：{result.Msg}", result.Code);
                entry.Value.CurrentX = entry.Value.TargetX = result.Data;
            }
            return MethodResult<bool>.Success();
        }

        // liquidX + SafeThreshold <= gripperX；并发时使用完整运动区间包络。
        private bool CanReserve(ArmType arm, float target, out bool avoidance)
        {
            avoidance = false;
            var own = motionStates[arm];
            var other = motionStates[OtherArm(arm)];
            if (own.PlanId != 0) return false;
            if (other.PlanId != 0)
            {
                float maxLiquid = arm == ArmType.Liquid ? Math.Max(own.CurrentX, target) : Math.Max(other.CurrentX, other.TargetX);
                float minGripper = arm == ArmType.Gripper ? Math.Min(own.CurrentX, target) : Math.Min(other.CurrentX, other.TargetX);
                return maxLiquid + SafeThreshold <= minGripper;
            }
            avoidance = arm == ArmType.Liquid ? target + SafeThreshold > other.CurrentX : other.CurrentX + SafeThreshold > target;
            return true;
        }

        private MovePlan ReservePlan(ArmType arm, float target, bool avoidance, long requestGeneration)
        {
            var plan = new MovePlan(++nextPlanId, requestGeneration);
            if (avoidance) plan.Steps.Add(new MoveStep(OtherArm(arm), arm == ArmType.Liquid ? target + SafeThreshold : target - SafeThreshold));
            plan.Steps.Add(new MoveStep(arm, target));
            foreach (var step in plan.Steps)
            {
                var state = motionStates[step.Arm];
                state.PlanId = plan.Id;
                state.TargetX = step.Target;
            }
            return plan;
        }

        private MethodResult<bool> ExecuteMovePlan(MovePlan plan, ILiquidDevice liquidDevice, IGripperDevice gripperDevice,
            Func<float, short, MethodResult<bool>> liquidAxisFunc, Func<float, short, MethodResult<bool>> gripperAxisFunc)
        {
            try
            {
                // 在任何运动下发前验证整个组合计划，避免避让完成后才发现主运动越界。
                foreach (var step in plan.Steps)
                {
                    float maximum = step.Arm == ArmType.Liquid ? liquidDevice.MaxXAxis : gripperDevice.MaxXAxis;
                    if (!float.IsFinite(step.Target) || !float.IsFinite(maximum) || step.Target > maximum)
                        return MethodResult<bool>.Fail($"{step.Arm}目标X超出有效行程：{step.Target}");
                }
                if (plan.Steps.Count > 1)
                {
                    var safety = ConfirmPassiveZ(plan.Steps[0].Arm, liquidDevice, gripperDevice);
                    if (!safety.IsSuccessful) return safety;
                }
                foreach (var step in plan.Steps)
                {
                    lock (collisionLock)
                    {
                        if (plan.Generation != generation || unknownAxes.Count > 0)
                            return MethodResult<bool>.Fail("X轴计划已取消或状态未知");
                        motionStates[step.Arm].Running = true;
                    }
                    MethodResult<bool> result;
                    try
                    {
                        MyLogHelper.Info($"X轴运动 PlanId={plan.Id}，机械臂={step.Arm}，目标X={step.Target}");
                        result = step.Arm == ArmType.Liquid
                            ? liquidAxisFunc(step.Target, (short)AppSession.Instance[0].CanContext.LiquidXSpeed)
                            : gripperAxisFunc(step.Target, (short)AppSession.Instance[0].CanContext.GripperXSpeed);
                        if (result.IsSuccessful) result = ConfirmActualPosition(step, liquidDevice, gripperDevice, plan.Generation);
                    }
                    catch (Exception exception) { result = MethodResult<bool>.Fail($"X轴运动异常：{exception.Message}"); }
                    lock (collisionLock)
                    {
                        motionStates[step.Arm].Running = false;
                        if (!result.IsSuccessful || plan.Generation != generation)
                        {
                            unknownAxes.Add(step.Arm);
                            return MethodResult<bool>.Fail($"X轴运动失败或已停止，PlanId={plan.Id}：{result.Msg}", result.Code);
                        }
                        motionStates[step.Arm].CurrentX = step.Target;
                    }
                }
                return MethodResult<bool>.Success();
            }
            finally
            {
                lock (collisionLock)
                {
                    foreach (var step in plan.Steps)
                    {
                        var state = motionStates[step.Arm];
                        if (state.PlanId != plan.Id) continue;
                        state.PlanId = 0;
                        state.TargetX = state.CurrentX;
                        state.Running = false;
                    }
                    Monitor.PulseAll(collisionLock);
                }
            }
        }

        private static MethodResult<bool> ConfirmPassiveZ(ArmType arm, ILiquidDevice liquidDevice, IGripperDevice gripperDevice)
        {
            var context = AppSession.Instance[0].CanContext;
            if (arm == ArmType.Gripper)
            {
                var position = gripperDevice.GetZAxis();
                if (!context.HasGripperZSafe || !float.IsFinite(context.GripperZSafe)
                    || !position.IsSuccessful || !float.IsFinite(position.Data)
                    || Math.Abs(position.Data - context.GripperZSafe) >= 0.1f)
                    return MethodResult<bool>.Fail("抓手Z未确认处于配置安全位置，禁止被动避让");
            }
            else
            {
                var positions = liquidDevice.GetZAxis();
                var channels = context.LiquidCanIdZ;
                if (!context.HasLiquidZSafe || !float.IsFinite(context.LiquidZSafe)
                    || channels == null || channels.Count == 0 || !positions.IsSuccessful || positions.Data == null)
                    return MethodResult<bool>.Fail("移液Z安全位置无法确认，禁止被动避让");
                for (int index = 0; index < channels.Count; index++)
                {
                    float deviation = context.LiquidDeviationZs != null && index < context.LiquidDeviationZs.Count
                        ? context.LiquidDeviationZs[index] : 0f;
                    float expected = context.LiquidZSafe + deviation;
                    if (!positions.Data.TryGetValue(channels[index], out float position) || !float.IsFinite(position)
                        || !float.IsFinite(expected) || !(Math.Abs(position - expected) < 0.1f
                            || Math.Abs(position - context.LiquidZSafe) < 0.1f))
                        return MethodResult<bool>.Fail($"移液Z轴{channels[index]}未确认安全高度，禁止被动避让");
                }
            }
            return MethodResult<bool>.Success();
        }

        private MethodResult<bool> ConfirmActualPosition(MoveStep step, ILiquidDevice liquidDevice, IGripperDevice gripperDevice, long requestGeneration)
        {
            var timer = Stopwatch.StartNew();
            int reads = 0;
            while (timer.ElapsedMilliseconds < 30000)
            {
                lock (collisionLock)
                    if (requestGeneration != generation) return MethodResult<bool>.Fail("X轴运动已停止");
                var position = step.Arm == ArmType.Liquid ? liquidDevice.GetXAxis() : gripperDevice.GetXAxis();
                if (!position.IsSuccessful || !float.IsFinite(position.Data))
                    return MethodResult<bool>.Fail($"X轴到位位置读取失败：{position.Msg}", position.Code);
                reads = Math.Abs(position.Data - step.Target) < 0.1f ? reads + 1 : 0;
                if (reads >= 3) return MethodResult<bool>.Success();
                Thread.Sleep(10);
            }
            return MethodResult<bool>.Fail($"X轴实际到位确认超时：{step.Target}");
        }

        private sealed class BusinessScope(ArmType arm, long generation)
        {
            public ArmType Arm { get; } = arm;
            public long Generation { get; } = generation;
            public bool Waiting { get; set; }
        }
        private sealed class ArmMotionState
        {
            public float CurrentX { get; set; }
            public float TargetX { get; set; }
            public long PlanId { get; set; }
            public bool Running { get; set; }
        }
        private sealed class MovePlan(long id, long generation)
        {
            public long Id { get; } = id;
            public long Generation { get; } = generation;
            public List<MoveStep> Steps { get; } = new();
        }
        private sealed record MoveStep(ArmType Arm, float Target);
    }
}
