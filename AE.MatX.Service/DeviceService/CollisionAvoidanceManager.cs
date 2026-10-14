using System;
using System.Threading;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using System.Collections.Generic;

namespace AE.MatX.Service.DeviceService
{
    /*****************************************************************************
    ///类名称:    CollisionAvoidanceManager
    ///功能描述:  封装碰撞避障管理器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装碰撞避障管理器的数据及相关操作
    /// </summary>
    public class CollisionAvoidanceManager : ICollisionAvoidanceManager
    {
        /// <summary>
        /// 保存夹爪风险清空等待超时时间毫秒
        /// </summary>
        private const int GripperRiskClearWaitTimeoutMs = 5000;
        /// <summary>
        /// 保存夹爪风险清空轮询间隔毫秒
        /// </summary>
        private const int GripperRiskClearPollIntervalMs = 100;
        /// <summary>
        /// 保存必需连续次数安全读取
        /// </summary>
        private const int RequiredConsecutiveSafeReads = 3;
        /// <summary>
        /// 保存安全阈值
        /// </summary>
        private readonly float SafeThreshold = 20f;
        /// <summary>
        /// 保存碰撞锁定
        /// </summary>
        private readonly object collisionLock = new object();
        /// <summary>
        /// 保存运动状态
        /// </summary>
        private Dictionary<ArmType, ArmMotionState>? motionStates;
        /// <summary>
        /// 保存采集夹爪操作作用域
        /// </summary>
        private Func<IDisposable>? acquireGripperOperationScope;
        /// <summary>
        /// 保存尝试采集夹爪操作作用域
        /// </summary>
        private Func<IDisposable?>? tryAcquireGripperOperationScope;

        /// <summary>
        /// 设置夹爪操作作用域
        /// </summary>
        /// <param name="acquireGripperOperationScope">采集夹爪操作作用域</param>
        /// <param name="tryAcquireGripperOperationScope">尝试采集夹爪操作作用域</param>
        public void SetGripperOperationScope(Func<IDisposable> acquireGripperOperationScope, Func<IDisposable?>? tryAcquireGripperOperationScope = null)
        {
            lock (collisionLock)
            {
                this.acquireGripperOperationScope = acquireGripperOperationScope;
                this.tryAcquireGripperOperationScope = tryAcquireGripperOperationScope;
            }
        }

        /// <summary>
        /// 检查碰撞风险包含重试
        /// </summary>
        /// <param name="liquidDevice">液体设备</param>
        /// <param name="gripperDevice">夹爪设备</param>
        /// <param name="moveArm">移动机械臂</param>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="liquidAxisFunc">液体轴函数</param>
        /// <param name="gripperAxisFunc">夹爪轴函数</param>
        /// <param name="maxRetries">最大重试</param>
        public MethodResult<bool> CheckCollisionRiskWithRetry(
            ILiquidDevice liquidDevice,
            IGripperDevice gripperDevice,
            ArmType moveArm,
            float targetPosition,
            Func<float, short, MethodResult<bool>> liquidAxisFunc,
            Func<float, short, MethodResult<bool>> gripperAxisFunc,
            int maxRetries = 3)
        {
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                MethodResult<bool> result = CheckCollisionRisk(liquidDevice, gripperDevice, moveArm, targetPosition, liquidAxisFunc, gripperAxisFunc);
                if (result.IsSuccessful || attempt == maxRetries - 1)
                {
                    return result;
                }

                Thread.Sleep(100 * (attempt + 1));
                MyLogHelper.Warn($"碰撞检测第{attempt + 1}次失败，正在重试...");
            }

            return MethodResult<bool>.Fail("碰撞检测重试多次后仍失败");
        }

        /// <summary>
        /// 检查碰撞风险
        /// </summary>
        /// <param name="liquidDevice">液体设备</param>
        /// <param name="gripperDevice">夹爪设备</param>
        /// <param name="moveArm">移动机械臂</param>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="liquidAxisFunc">液体轴函数</param>
        /// <param name="gripperAxisFunc">夹爪轴函数</param>
        public MethodResult<bool> CheckCollisionRisk(
            ILiquidDevice liquidDevice,
            IGripperDevice gripperDevice,
            ArmType moveArm,
            float targetPosition,
            Func<float, short, MethodResult<bool>> liquidAxisFunc,
            Func<float, short, MethodResult<bool>> gripperAxisFunc)
        {
            lock (collisionLock)
            {
                MethodResult<bool> initResult = InitializeMotionStates(liquidDevice, gripperDevice);
                if (!initResult.IsSuccessful)
                {
                    return initResult;
                }
            }

            MovePlan? movePlan = null;
            bool requiresGripperScope = false;
            bool canWaitForGripperMovingAway = false;

            if (moveArm == ArmType.Liquid)
            {
                MethodResult<float> actualGripperResult = gripperDevice.GetXAxis();
                lock (collisionLock)
                {
                    if (actualGripperResult.IsSuccessful)
                    {
                        motionStates[ArmType.Gripper].CurrentX = actualGripperResult.Data;
                        if (IsGripperSafeForLiquidTarget(actualGripperResult.Data, targetPosition))
                        {
                            movePlan = BuildSingleMovePlan(ArmType.Liquid, targetPosition);
                        }
                        else if (CanWaitForGripperMovingAway(targetPosition))
                        {
                            canWaitForGripperMovingAway = true;
                        }
                        else
                        {
                            requiresGripperScope = true;
                        }
                    }
                    else
                    {
                        canWaitForGripperMovingAway = HasGripperCurrentRisk(targetPosition) && CanWaitForGripperMovingAway(targetPosition);
                        requiresGripperScope = !canWaitForGripperMovingAway;
                    }
                }
            }
            else
            {
                MethodResult<float> actualLiquidResult = liquidDevice.GetXAxis();
                if (!actualLiquidResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("移液臂X坐标获取错误");
                }

                lock (collisionLock)
                {
                    ArmMotionState liquidState = motionStates[ArmType.Liquid];
                    liquidState.CurrentX = actualLiquidResult.Data;
                    if (!liquidState.IsMoving)
                    {
                        liquidState.TargetX = actualLiquidResult.Data;
                    }
                    movePlan = BuildMovePlan(moveArm, targetPosition);
                }
            }

            if (movePlan != null)
            {
                return ExecuteMovePlan(movePlan, liquidDevice, gripperDevice, liquidAxisFunc, gripperAxisFunc);
            }

            if (canWaitForGripperMovingAway)
            {
                MethodResult<float> waitResult = WaitForGripperActualXSafe(gripperDevice, targetPosition);
                if (waitResult.IsSuccessful)
                {
                    lock (collisionLock)
                    {
                        motionStates[ArmType.Gripper].CurrentX = waitResult.Data;
                        if (IsGripperSafeForLiquidTarget(motionStates[ArmType.Gripper].TargetX, targetPosition)
                            && IsGripperSafeForLiquidTarget(waitResult.Data, targetPosition))
                        {
                            movePlan = BuildSingleMovePlan(ArmType.Liquid, targetPosition);
                        }
                    }

                    if (movePlan != null)
                    {
                        return ExecuteMovePlan(movePlan, liquidDevice, gripperDevice, liquidAxisFunc, gripperAxisFunc);
                    }
                }

                requiresGripperScope = true;
            }

            if (requiresGripperScope && moveArm == ArmType.Liquid && tryAcquireGripperOperationScope != null)
            {
                return ResolveLiquidMoveWithActualXOrGripperScope(liquidDevice, gripperDevice, targetPosition, liquidAxisFunc, gripperAxisFunc);
            }

            if (requiresGripperScope && acquireGripperOperationScope != null)
            {
                using (acquireGripperOperationScope.Invoke())
                {
                    MethodResult<float> actualGripperResult = gripperDevice.GetXAxis();
                    lock (collisionLock)
                    {
                        if (actualGripperResult.IsSuccessful)
                        {
                            motionStates[ArmType.Gripper].CurrentX = actualGripperResult.Data;
                            movePlan = IsGripperSafeForLiquidTarget(actualGripperResult.Data, targetPosition)
                                ? BuildSingleMovePlan(ArmType.Liquid, targetPosition)
                                : BuildPassiveGripperAvoidancePlanForLiquid(targetPosition);
                        }
                        else
                        {
                            movePlan = BuildPassiveGripperAvoidancePlanForLiquid(targetPosition);
                        }
                    }

                    return ExecuteMovePlan(movePlan, liquidDevice, gripperDevice, liquidAxisFunc, gripperAxisFunc);
                }
            }

            lock (collisionLock)
            {
                movePlan = moveArm == ArmType.Liquid && HasGripperCurrentRisk(targetPosition)
                    ? BuildPassiveGripperAvoidancePlanForLiquid(targetPosition)
                    : BuildMovePlan(moveArm, targetPosition);
            }

            return ExecuteMovePlan(movePlan, liquidDevice, gripperDevice, liquidAxisFunc, gripperAxisFunc);
        }

        /// <summary>
        /// 解析液体移动包含实际横向或夹爪作用域
        /// </summary>
        /// <param name="liquidDevice">液体设备</param>
        /// <param name="gripperDevice">夹爪设备</param>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="liquidAxisFunc">液体轴函数</param>
        /// <param name="gripperAxisFunc">夹爪轴函数</param>
        private MethodResult<bool> ResolveLiquidMoveWithActualXOrGripperScope(
            ILiquidDevice liquidDevice,
            IGripperDevice gripperDevice,
            float targetPosition,
            Func<float, short, MethodResult<bool>> liquidAxisFunc,
            Func<float, short, MethodResult<bool>> gripperAxisFunc)
        {
            DateTime startTime = DateTime.Now;
            float lastActualX = 0;
            while ((DateTime.Now - startTime).TotalMilliseconds < GripperRiskClearWaitTimeoutMs)
            {
                MethodResult<float> actualResult = gripperDevice.GetXAxis();
                if (actualResult.IsSuccessful)
                {
                    lastActualX = actualResult.Data;
                    if (IsGripperSafeForLiquidTarget(lastActualX, targetPosition))
                    {
                        MovePlan plan;
                        lock (collisionLock)
                        {
                            motionStates[ArmType.Gripper].CurrentX = lastActualX;
                            plan = BuildSingleMovePlan(ArmType.Liquid, targetPosition);
                        }
                        return ExecuteMovePlan(plan, liquidDevice, gripperDevice, liquidAxisFunc, gripperAxisFunc);
                    }
                }

                IDisposable? scope = tryAcquireGripperOperationScope.Invoke();
                if (scope != null)
                {
                    using (scope)
                    {
                        MethodResult<float> lockedActualResult = gripperDevice.GetXAxis();
                        MovePlan plan;
                        lock (collisionLock)
                        {
                            if (lockedActualResult.IsSuccessful)
                            {
                                lastActualX = lockedActualResult.Data;
                                motionStates[ArmType.Gripper].CurrentX = lastActualX;
                                plan = IsGripperSafeForLiquidTarget(lastActualX, targetPosition)
                                    ? BuildSingleMovePlan(ArmType.Liquid, targetPosition)
                                    : BuildPassiveGripperAvoidancePlanForLiquid(targetPosition);
                            }
                            else
                            {
                                plan = BuildPassiveGripperAvoidancePlanForLiquid(targetPosition);
                            }
                        }
                        return ExecuteMovePlan(plan, liquidDevice, gripperDevice, liquidAxisFunc, gripperAxisFunc);
                    }
                }

                Thread.Sleep(GripperRiskClearPollIntervalMs);
            }

            return MethodResult<bool>.Fail($"等待抓手实际X安全或获取抓手业务锁超时，LastActualX={lastActualX}，移液目标X={targetPosition}");
        }

        /// <summary>
        /// 判断是否夹爪安全用于液体目标
        /// </summary>
        /// <param name="gripperX">夹爪横向</param>
        /// <param name="liquidTargetX">液体目标横向</param>
        private bool IsGripperSafeForLiquidTarget(float gripperX, float liquidTargetX)
        {
            return gripperX + SafeThreshold >= liquidTargetX;
        }

        /// <summary>
        /// 判断是否包含夹爪当前风险
        /// </summary>
        /// <param name="liquidTargetX">液体目标横向</param>
        private bool HasGripperCurrentRisk(float liquidTargetX)
        {
            return !IsGripperSafeForLiquidTarget(motionStates[ArmType.Gripper].CurrentX, liquidTargetX);
        }

        /// <summary>
        /// 判断总线等待用于夹爪移动移离
        /// </summary>
        /// <param name="liquidTargetX">液体目标横向</param>
        private bool CanWaitForGripperMovingAway(float liquidTargetX)
        {
            ArmMotionState state = motionStates[ArmType.Gripper];
            return state.IsMoving && IsGripperSafeForLiquidTarget(state.TargetX, liquidTargetX);
        }

        /// <summary>
        /// 等待用于夹爪实际横向安全
        /// </summary>
        /// <param name="gripperDevice">夹爪设备</param>
        /// <param name="liquidTargetX">液体目标横向</param>
        private MethodResult<float> WaitForGripperActualXSafe(IGripperDevice gripperDevice, float liquidTargetX)
        {
            DateTime startTime = DateTime.Now;
            int consecutiveSafeReads = 0;
            float lastActualX = 0;
            while ((DateTime.Now - startTime).TotalMilliseconds < GripperRiskClearWaitTimeoutMs)
            {
                MethodResult<float> result = gripperDevice.GetXAxis();
                if (!result.IsSuccessful)
                {
                    return MethodResult<float>.Fail("抓手X坐标获取错误");
                }

                lastActualX = result.Data;
                if (IsGripperSafeForLiquidTarget(lastActualX, liquidTargetX))
                {
                    consecutiveSafeReads++;
                    if (consecutiveSafeReads >= RequiredConsecutiveSafeReads)
                    {
                        return MethodResult<float>.Success(lastActualX);
                    }
                }
                else
                {
                    consecutiveSafeReads = 0;
                }

                Thread.Sleep(GripperRiskClearPollIntervalMs);
            }

            return MethodResult<float>.Fail($"等待抓手实际X离开风险区超时，LastActualX={lastActualX}");
        }

        /// <summary>
        /// 初始化运动状态
        /// </summary>
        /// <param name="liquidDevice">液体设备</param>
        /// <param name="gripperDevice">夹爪设备</param>
        private MethodResult<bool> InitializeMotionStates(ILiquidDevice liquidDevice, IGripperDevice gripperDevice)
        {
            if (motionStates != null)
            {
                return MethodResult<bool>.Success();
            }

            MethodResult<float> liquidResult = liquidDevice.GetXAxis();
            if (!liquidResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail("移液臂X坐标获取错误");
            }

            MethodResult<float> gripperResult = gripperDevice.GetXAxis();
            if (!gripperResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail("抓手臂X坐标获取错误");
            }

            motionStates = new Dictionary<ArmType, ArmMotionState>
            {
                [ArmType.Liquid] = new ArmMotionState(liquidResult.Data),
                [ArmType.Gripper] = new ArmMotionState(gripperResult.Data)
            };
            return MethodResult<bool>.Success();
        }

        /// <summary>
        /// 构建单个移动计划
        /// </summary>
        /// <param name="armType">机械臂类型</param>
        /// <param name="targetPosition">目标位置</param>
        private MovePlan BuildSingleMovePlan(ArmType armType, float targetPosition)
        {
            MovePlan plan = new MovePlan();
            long commandId = RegisterMoveIntent(armType, targetPosition);
            plan.Steps.Add(new MoveStep(armType, targetPosition, commandId));
            return plan;
        }

        /// <summary>
        /// 构建被动夹爪避障计划用于液体
        /// </summary>
        /// <param name="targetPosition">目标位置</param>
        private MovePlan BuildPassiveGripperAvoidancePlanForLiquid(float targetPosition)
        {
            MovePlan plan = new MovePlan();
            float avoidanceTarget = targetPosition + SafeThreshold;
            long gripperCommandId = RegisterMoveIntent(ArmType.Gripper, avoidanceTarget);
            long liquidCommandId = RegisterMoveIntent(ArmType.Liquid, targetPosition);
            plan.Steps.Add(new MoveStep(ArmType.Gripper, avoidanceTarget, gripperCommandId));
            plan.Steps.Add(new MoveStep(ArmType.Liquid, targetPosition, liquidCommandId));
            return plan;
        }

        /// <summary>
        /// 构建移动计划
        /// </summary>
        /// <param name="moveArm">移动机械臂</param>
        /// <param name="targetPosition">目标位置</param>
        private MovePlan BuildMovePlan(ArmType moveArm, float targetPosition)
        {
            MovePlan plan = new MovePlan();
            switch (moveArm)
            {
                case ArmType.Gripper:
                    long gripperCommandId = RegisterMoveIntent(ArmType.Gripper, targetPosition);
                    if (motionStates[ArmType.Liquid].TargetX + SafeThreshold < targetPosition)
                    {
                        plan.Steps.Add(new MoveStep(ArmType.Gripper, targetPosition, gripperCommandId));
                    }
                    else
                    {
                        float liquidAvoidanceTarget = targetPosition - SafeThreshold;
                        long liquidCommandId = RegisterMoveIntent(ArmType.Liquid, liquidAvoidanceTarget);
                        plan.Steps.Add(new MoveStep(ArmType.Liquid, liquidAvoidanceTarget, liquidCommandId));
                        plan.Steps.Add(new MoveStep(ArmType.Gripper, targetPosition, gripperCommandId));
                    }
                    break;
                case ArmType.Liquid:
                    long liquidMainCommandId = RegisterMoveIntent(ArmType.Liquid, targetPosition);
                    if (motionStates[ArmType.Gripper].TargetX + SafeThreshold >= targetPosition)
                    {
                        plan.Steps.Add(new MoveStep(ArmType.Liquid, targetPosition, liquidMainCommandId));
                    }
                    else
                    {
                        float gripperAvoidanceTarget = targetPosition + SafeThreshold;
                        long gripperAvoidanceCommandId = RegisterMoveIntent(ArmType.Gripper, gripperAvoidanceTarget);
                        plan.Steps.Add(new MoveStep(ArmType.Gripper, gripperAvoidanceTarget, gripperAvoidanceCommandId));
                        plan.Steps.Add(new MoveStep(ArmType.Liquid, targetPosition, liquidMainCommandId));
                    }
                    break;
                default:
                    break;
            }
            return plan;
        }

        /// <summary>
        /// 执行移动计划
        /// </summary>
        /// <param name="plan">计划</param>
        /// <param name="liquidDevice">液体设备</param>
        /// <param name="gripperDevice">夹爪设备</param>
        /// <param name="liquidAxisFunc">液体轴函数</param>
        /// <param name="gripperAxisFunc">夹爪轴函数</param>
        private MethodResult<bool> ExecuteMovePlan(
            MovePlan plan,
            ILiquidDevice liquidDevice,
            IGripperDevice gripperDevice,
            Func<float, short, MethodResult<bool>> liquidAxisFunc,
            Func<float, short, MethodResult<bool>> gripperAxisFunc)
        {
            if (plan == null || plan.Steps.Count == 0)
            {
                return MethodResult<bool>.Fail("未知错误，无法判断碰撞风险");
            }

            foreach (MoveStep step in plan.Steps)
            {
                MethodResult<bool> result = ExecuteMoveStep(step, liquidAxisFunc, gripperAxisFunc);
                if (!result.IsSuccessful)
                {
                    ResetMotionState(step.ArmType, step.CommandId, liquidDevice, gripperDevice);
                    return MethodResult<bool>.Fail("X轴移动失败" + $",{result.Msg}");
                }
                CompleteMotionState(step.ArmType, step.TargetPosition, step.CommandId);
            }
            return MethodResult<bool>.Success();
        }

        /// <summary>
        /// 执行移动步骤
        /// </summary>
        /// <param name="step">步骤</param>
        /// <param name="liquidAxisFunc">液体轴函数</param>
        /// <param name="gripperAxisFunc">夹爪轴函数</param>
        private MethodResult<bool> ExecuteMoveStep(MoveStep step, Func<float, short, MethodResult<bool>> liquidAxisFunc, Func<float, short, MethodResult<bool>> gripperAxisFunc)
        {
            switch (step.ArmType)
            {
                case ArmType.Liquid:
                    return liquidAxisFunc.Invoke(step.TargetPosition, (short)AppSession.Instance[0].CanContext.LiquidXSpeed);
                case ArmType.Gripper:
                    return gripperAxisFunc.Invoke(step.TargetPosition, (short)AppSession.Instance[0].CanContext.GripperXSpeed);
                default:
                    return MethodResult<bool>.Fail("未知机械臂类型");
            }
        }

        /// <summary>
        /// 注册移动意图
        /// </summary>
        /// <param name="armType">机械臂类型</param>
        /// <param name="targetPosition">目标位置</param>
        private long RegisterMoveIntent(ArmType armType, float targetPosition)
        {
            ArmMotionState state = motionStates[armType];
            state.TargetX = targetPosition;
            state.IsMoving = true;
            state.LastCommandTime = DateTime.Now;
            state.CommandId++;
            return state.CommandId;
        }

        /// <summary>
        /// 完成运动状态
        /// </summary>
        /// <param name="armType">机械臂类型</param>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="commandId">命令标识</param>
        private void CompleteMotionState(ArmType armType, float targetPosition, long commandId)
        {
            lock (collisionLock)
            {
                ArmMotionState state = motionStates[armType];
                if (state.CommandId != commandId)
                {
                    return;
                }
                state.CurrentX = targetPosition;
                state.TargetX = targetPosition;
                state.IsMoving = false;
            }
        }

        /// <summary>
        /// 重置运动状态
        /// </summary>
        /// <param name="armType">机械臂类型</param>
        /// <param name="commandId">命令标识</param>
        /// <param name="liquidDevice">液体设备</param>
        /// <param name="gripperDevice">夹爪设备</param>
        private void ResetMotionState(ArmType armType, long commandId, ILiquidDevice liquidDevice, IGripperDevice gripperDevice)
        {
            MethodResult<float> result = armType == ArmType.Liquid ? liquidDevice.GetXAxis() : gripperDevice.GetXAxis();
            lock (collisionLock)
            {
                ArmMotionState state = motionStates[armType];
                if (state.CommandId != commandId)
                {
                    return;
                }
                if (result.IsSuccessful)
                {
                    state.CurrentX = result.Data;
                    state.TargetX = result.Data;
                }
                else
                {
                    state.TargetX = state.CurrentX;
                }
                state.IsMoving = false;
            }
        }

        /// <summary>
        /// 包含夹爪步骤
        /// </summary>
        /// <param name="plan">计划</param>
        private static bool ContainsGripperStep(MovePlan plan)
        {
            foreach (MoveStep step in plan.Steps)
            {
                if (step.ArmType == ArmType.Gripper)
                {
                    return true;
                }
            }
            return false;
        }

        /*****************************************************************************
        ///类名称:    ArmMotionState
        ///功能描述:  封装机械臂运动状态的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装机械臂运动状态的数据及相关操作
        /// </summary>
        private sealed class ArmMotionState
        {
            /// <summary>
            /// 初始化机械臂运动状态的新实例
            /// </summary>
            /// <param name="currentX">当前横向</param>
            public ArmMotionState(float currentX)
            {
                CurrentX = currentX;
                TargetX = currentX;
                LastCommandTime = DateTime.Now;
            }

            /// <summary>
            /// 获取或设置当前横向
            /// </summary>
            public float CurrentX { get; set; }
            /// <summary>
            /// 获取或设置目标横向
            /// </summary>
            public float TargetX { get; set; }
            /// <summary>
            /// 获取或设置是否移动
            /// </summary>
            public bool IsMoving { get; set; }
            /// <summary>
            /// 获取或设置末项命令时间
            /// </summary>
            public DateTime LastCommandTime { get; set; }
            /// <summary>
            /// 获取或设置命令标识
            /// </summary>
            public long CommandId { get; set; }
        }

        /*****************************************************************************
        ///类名称:    MovePlan
        ///功能描述:  封装移动计划的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装移动计划的数据及相关操作
        /// </summary>
        private sealed class MovePlan
        {
            /// <summary>
            /// 获取或设置步骤
            /// </summary>
            public List<MoveStep> Steps { get; } = new List<MoveStep>();
        }

        /*****************************************************************************
        ///类名称:    MoveStep
        ///功能描述:  封装移动步骤的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装移动步骤的数据及相关操作
        /// </summary>
        private sealed class MoveStep
        {
            /// <summary>
            /// 初始化移动步骤的新实例
            /// </summary>
            /// <param name="armType">机械臂类型</param>
            /// <param name="targetPosition">目标位置</param>
            /// <param name="commandId">命令标识</param>
            public MoveStep(ArmType armType, float targetPosition, long commandId)
            {
                ArmType = armType;
                TargetPosition = targetPosition;
                CommandId = commandId;
            }

            /// <summary>
            /// 获取或设置机械臂类型
            /// </summary>
            public ArmType ArmType { get; }
            /// <summary>
            /// 获取或设置目标位置
            /// </summary>
            public float TargetPosition { get; }
            /// <summary>
            /// 获取或设置命令标识
            /// </summary>
            public long CommandId { get; }
        }
    }
}
