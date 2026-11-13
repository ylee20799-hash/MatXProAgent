using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.Service.DeviceService
{
    /*****************************************************************************
    ///类名称:    GripperService
    ///功能描述:  提供夹爪服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供夹爪服务的业务服务
    /// </summary>
    public class GripperService : IGripperService
    {

        /// <summary>
        /// 保存液体设备
        /// </summary>
        private readonly ILiquidDevice liquidDevice;
        /// <summary>
        /// 保存夹爪设备
        /// </summary>
        private readonly IGripperDevice gripperDevice;
        /// <summary>
        /// 保存碰撞避障管理器
        /// </summary>
        private readonly ICollisionAvoidanceManager collisionAvoidanceManager;
        /// <summary>
        /// 初始化夹爪服务的新实例
        /// </summary>
        /// <param name="_gripperDevice">夹爪设备</param>
        /// <param name="_liquidDevice">液体设备</param>
        /// <param name="_collisionAvoidanceManager">碰撞避障管理器</param>
        internal GripperService(IGripperDevice _gripperDevice, ILiquidDevice _liquidDevice, ICollisionAvoidanceManager _collisionAvoidanceManager)
        {
            liquidDevice = _liquidDevice;
            gripperDevice = _gripperDevice;
            collisionAvoidanceManager = _collisionAvoidanceManager;
        }

        private Task<MethodResult<bool>> RunBusiness(Func<Task<MethodResult<bool>>> execute)
        {
            return collisionAvoidanceManager.ExecuteBusinessAsync(ArmType.Gripper, async () =>
            {
                var context = AppSession.Instance[0].CanContext;
                if (!context.HasGripperZSafe || !float.IsFinite(context.GripperZSafe))
                    return MethodResult<bool>.Fail("未配置有效的抓手Z安全位置，禁止开始运动");
                var result = await execute();
                if (!result.IsSuccessful) return result;
                var position = gripperDevice.GetZAxis();
                if (!context.HasGripperZSafe || !float.IsFinite(context.GripperZSafe)
                    || !position.IsSuccessful || !float.IsFinite(position.Data)
                    || Math.Abs(position.Data - context.GripperZSafe) >= ZPositionTolerance)
                    return MethodResult<bool>.Fail("抓手业务结束后无法确认Z安全位置，禁止被动避让，请重新初始化");
                return result;
            });
        }

        public Task<MethodResult<bool>> MoveArmExecute(string labWareName)
            => RunBusiness(() => MoveArmExecuteCore(labWareName));

        public Task<MethodResult<bool>> TransferExecute(string pickUpPosition, string pickUpTtype, int pickUpPoint, string placeMentPosition, string placeMentTtype, int placeMentPoint)
            => RunBusiness(() => TransferExecuteCore(pickUpPosition, pickUpTtype, pickUpPoint, placeMentPosition, placeMentTtype, placeMentPoint));

        #region 主要函数

        /// <summary>
        /// 释放夹指执行
        /// </summary>
        public async Task<MethodResult<bool>> DropFingersExecute()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 获取夹指执行
        /// </summary>
        /// <param name="gripperType">夹爪类型</param>
        public async Task<MethodResult<bool>> GetFingersExecute(string gripperType)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 移动机械臂执行
        /// </summary>
        /// <param name="labWareName">实验器皿名称</param>
        private async Task<MethodResult<bool>> MoveArmExecuteCore(string labWareName)
        {
            try
            {
                var coordinate = GetFirstGlassCoordinate(labWareName);
                var result = ZAxisWithSafeRetract(AppSession.Instance[0].CanContext.GripperZSafe, (short)AppSession.Instance[0].CanContext.GripperZSpeed);
                if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全位置，跳过当前动作剩余步骤 */
                    return result;
                }
                if (!result.IsSuccessful)
                    return MethodResult<bool>.Fail("Z轴移动失败" + $",{result.Msg}", result.Code);
                var xTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Gripper, coordinate.X, liquidDevice.XAxis, gripperDevice.XAxis));
                var yTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return gripperDevice.YAxis(coordinate.Y, (short)AppSession.Instance[0].CanContext.GripperYSpeed); });
                await Task.WhenAll(xTask, yTask);
                var xResult = xTask.Result;
                var yResult = yTask.Result;
                if (!xResult.IsSuccessful)
                    return MethodResult<bool>.Fail("X轴移动失败" + $",{xResult.Msg}");
                if (!yResult.IsSuccessful)
                    return MethodResult<bool>.Fail("Y轴移动失败" + $",{yResult.Msg}");
                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                result = gripperDevice.RAxis(coordinate.R, (short)AppSession.Instance[0].CanContext.GripperRSpeed);
                if (!result.IsSuccessful)
                    return MethodResult<bool>.Fail("R轴移动失败" + $",{result.Msg}");

                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                result = gripperDevice.GAxis(coordinate.G1, (short)AppSession.Instance[0].CanContext.GripperGSpeed);
                if (!result.IsSuccessful)
                    return MethodResult<bool>.Fail("G轴移动失败" + $",{result.Msg}");
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 转运执行
        /// </summary>
        /// <param name="pickUpPosition">抓取抬起位置</param>
        /// <param name="pickUpTtype">抓取抬起目标类型</param>
        /// <param name="pickUpPoint">抓取抬起点</param>
        /// <param name="placeMentPosition">放置处理位置</param>
        /// <param name="placeMentTtype">放置处理目标类型</param>
        /// <param name="placeMentPoint">放置处理点</param>
        private async Task<MethodResult<bool>> TransferExecuteCore(string pickUpPosition, string pickUpTtype, int pickUpPoint, string placeMentPosition, string placeMentTtype, int placeMentPoint)
        {
            try
            {
                var startCoordinate = GetCoordinate(pickUpPosition, pickUpTtype, pickUpPoint);
                var endCoordinate = GetCoordinate(placeMentPosition, placeMentTtype, placeMentPoint);

                var startresult = ZAxisWithSafeRetract(AppSession.Instance[0].CanContext.GripperZSafe, (short)AppSession.Instance[0].CanContext.GripperZSpeed);
                if (startresult.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全位置，跳过当前动作剩余步骤 */
                    return startresult;
                }
                if (!startresult.IsSuccessful)
                    return MethodResult<bool>.Fail("Z轴移动失败" + $",{startresult.Msg}", startresult.Code);

                /* 抓取动作*/
                var xStartTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Gripper, startCoordinate.X, liquidDevice.XAxis, gripperDevice.XAxis));
                var yStartTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return gripperDevice.YAxis(startCoordinate.Y, (short)AppSession.Instance[0].CanContext.GripperYSpeed); });
                var rStartTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return gripperDevice.RAxis(startCoordinate.R, (short)AppSession.Instance[0].CanContext.GripperRSpeed); });
                await Task.WhenAll(xStartTask, yStartTask, rStartTask);
                var xStartResult = xStartTask.Result;
                var yStartResult = yStartTask.Result;
                var rStartResult = rStartTask.Result;
                if (!xStartResult.IsSuccessful)
                    return MethodResult<bool>.Fail("X轴移动失败" + $",{xStartResult.Msg}");
                if (!yStartResult.IsSuccessful)
                    return MethodResult<bool>.Fail("Y轴移动失败" + $",{yStartResult.Msg}");
                if (!rStartResult.IsSuccessful)
                    return MethodResult<bool>.Fail("R轴移动失败" + $",{startresult.Msg}");
                //startresult = collisionAvoidanceManager.CheckCollisionRisk(liquidDevice, gripperDevice, Model.Enums.ArmType.Gripper, startCoordinate.X, liquidDevice.XAxis, gripperDevice.XAxis);
                //if (!startresult.IsSuccessful)
                //    return MethodResult<bool>.Fail("X轴移动失败" + $",{startresult.Msg}");

                //startresult = gripperDevice.YAxis(startCoordinate.Y, (short)AppSession.Instance[0].CanContext.GripperYSpeed);
                //if (!startresult.IsSuccessful)
                //    return MethodResult<bool>.Fail("Y轴移动失败" + $",{startresult.Msg}");

                //startresult = gripperDevice.RAxis(startCoordinate.R, (short)AppSession.Instance[0].CanContext.GripperRSpeed);
                //if (!startresult.IsSuccessful)
                //    return MethodResult<bool>.Fail("R轴移动失败" + $",{startresult.Msg}");

                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                startresult = gripperDevice.GAxis(startCoordinate.G1, (short)AppSession.Instance[0].CanContext.GripperGSpeed);
                if (!startresult.IsSuccessful)
                    return MethodResult<bool>.Fail("G轴移动失败" + $",{startresult.Msg}");

                startresult = ZAxisWithSafeRetract(startCoordinate.Z, (short)AppSession.Instance[0].CanContext.GripperZSpeed);
                if (startresult.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全位置，跳过当前动作剩余步骤 */
                    return startresult;
                }
                if (!startresult.IsSuccessful)
                    return MethodResult<bool>.Fail("Z轴移动失败" + $",{startresult.Msg}", startresult.Code);
                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                startresult = gripperDevice.GAxis(startCoordinate.G2, (short)AppSession.Instance[0].CanContext.GripperGSpeed);
                if (!startresult.IsSuccessful)
                    return MethodResult<bool>.Fail("G轴移动失败" + $",{startresult.Msg}");
                startresult = ZAxisWithSafeRetract(startCoordinate.Z-20, 50);
                if (startresult.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全位置，跳过当前动作剩余步骤 */
                    return startresult;
                }
                if (!startresult.IsSuccessful)
                    return MethodResult<bool>.Fail("Z轴移动失败" + $",{startresult.Msg}", startresult.Code);
                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                startresult = ZAxisWithSafeRetract(AppSession.Instance[0].CanContext.GripperZSafe, (short)AppSession.Instance[0].CanContext.GripperZSpeed);
                if (startresult.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全位置，跳过当前动作剩余步骤 */
                    return startresult;
                }
                if (!startresult.IsSuccessful)
                    return MethodResult<bool>.Fail("Z轴移动失败" + $",{startresult.Msg}", startresult.Code);

                /* 放置动作*/
                var xEndTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Gripper, endCoordinate.X, liquidDevice.XAxis, gripperDevice.XAxis));
                var yEndTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return gripperDevice.YAxis(endCoordinate.Y, (short)AppSession.Instance[0].CanContext.GripperYSpeed); });
                var rendTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return gripperDevice.RAxis(endCoordinate.R, (short)AppSession.Instance[0].CanContext.GripperRSpeed); });
                await Task.WhenAll(xEndTask, yEndTask, rendTask);
                var xEndResult = xEndTask.Result;
                var yEndResult = yEndTask.Result;
                var rendResult = rendTask.Result;
                if (!xEndResult.IsSuccessful)
                    return MethodResult<bool>.Fail("X轴移动失败" + $",{xEndResult.Msg}");
                if (!yEndResult.IsSuccessful)
                    return MethodResult<bool>.Fail("Y轴移动失败" + $",{yEndResult.Msg}");
                if (!rendResult.IsSuccessful)
                    return MethodResult<bool>.Fail("R轴移动失败" + $",{startresult.Msg}");
                //var endresult = collisionAvoidanceManager.CheckCollisionRisk(liquidDevice, gripperDevice, Model.Enums.ArmType.Gripper, endCoordinate.X, liquidDevice.XAxis, gripperDevice.XAxis);
                //if (!endresult.IsSuccessful)
                //    return MethodResult<bool>.Fail("X轴移动失败" + $",{startresult.Msg}");

                //endresult = gripperDevice.YAxis(endCoordinate.Y, (short)AppSession.Instance[0].CanContext.GripperYSpeed);
                //if (!endresult.IsSuccessful)
                //    return MethodResult<bool>.Fail("Y轴移动失败" + $",{startresult.Msg}");

                //var endresult = gripperDevice.RAxis(endCoordinate.R, (short)AppSession.Instance[0].CanContext.GripperRSpeed);
                //if (!endresult.IsSuccessful)
                //    return MethodResult<bool>.Fail("R轴移动失败" + $",{startresult.Msg}");

                var endresult = ZAxisWithSafeRetract(endCoordinate.Z-20, (short)AppSession.Instance[0].CanContext.GripperZSpeed);
                if (endresult.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全位置，跳过当前动作剩余步骤 */
                    return endresult;
                }
                if (!endresult.IsSuccessful)
                    return MethodResult<bool>.Fail("Z轴移动失败" + $",{startresult.Msg}", endresult.Code);
                endresult = ZAxisWithSafeRetract(endCoordinate.Z, 50);
                if (endresult.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全位置，跳过当前动作剩余步骤 */
                    return endresult;
                }
                if (!endresult.IsSuccessful)
                    return MethodResult<bool>.Fail("Z轴移动失败" + $",{startresult.Msg}", endresult.Code);
                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                endresult = gripperDevice.GAxis(endCoordinate.G1, (short)AppSession.Instance[0].CanContext.GripperGSpeed);
                if (!endresult.IsSuccessful)
                    return MethodResult<bool>.Fail("G轴移动失败" + $",{startresult.Msg}");
                endresult = ZAxisWithSafeRetract(AppSession.Instance[0].CanContext.GripperZSafe, (short)AppSession.Instance[0].CanContext.GripperZSpeed);
                if (endresult.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全位置，跳过当前动作剩余步骤 */
                    return endresult;
                }
                if (!endresult.IsSuccessful)
                    return MethodResult<bool>.Fail("Z轴移动失败" + $",{startresult.Msg}", endresult.Code);
                if (placeMentPosition == "spin2")
                {
                    endresult = collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Gripper, 800, liquidDevice.XAxis, gripperDevice.XAxis);
                    if (!endresult.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail("抓手回退X轴移动失败" + $",{endresult.Msg}");
                    }
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }

        }
        /// <summary>
        /// 夹爪服务初始化
        /// </summary>
        public async Task<MethodResult<bool>> GripperServiceInit()
        {
            var isSuccess = collisionAvoidanceManager.ExecuteInitialization(ArmType.Gripper, gripperDevice.GripperInit);
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("初始化失败");
            }
            return MethodResult<bool>.Success();
        }
        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取相应子区域中第一个小玻璃的坐标
        /// </summary>
        /// <param name="subAreaName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static CoordinatesEntity GetFirstGlassCoordinate(string subAreaName)
        {
            var glassTypeId = AppSession.Instance[0].GripperContext.LocationTypes
                .FirstOrDefault(lt => lt.TypeName == "glass")?.LocationTypeId;

            if (glassTypeId == null)
                throw new Exception("未找到小玻璃类型定义");

            var targetSubArea = AppSession.Instance[0].GripperContext.SubAreas
                .FirstOrDefault(sa => sa.SubAreaName.Equals(subAreaName, StringComparison.OrdinalIgnoreCase));

            if (targetSubArea == null)
                throw new Exception($"子区域 {subAreaName} 不存在");

            var firstGlassLocation = AppSession.Instance[0].GripperContext.Locations
                .FirstOrDefault(l =>
                    l.SubAreaId == targetSubArea.SubAreaId &&
                    l.LocationTypeId == glassTypeId &&
                    l.PositionIndex == 1);

            if (firstGlassLocation == null)
                throw new Exception($"{subAreaName} 中未找到小玻璃位置");

            var coordinate = AppSession.Instance[0].GripperContext.Coordinates
    .FirstOrDefault(c => c.LocationId == firstGlassLocation.LocationId);
            if (coordinate == null)
                throw new Exception($"未找到 LocationId={firstGlassLocation.LocationId} 的坐标");
            return coordinate;
        }

        /// <summary>
        /// 通过子区域、位置类型和点位索引获取坐标实体
        /// </summary>
        /// <param name="subAreaName"></param>
        /// <param name="locationTypeName"></param>
        /// <param name="positionIndex"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static CoordinatesEntity GetCoordinate(string subAreaName, string locationTypeName, int positionIndex)
        {
            var subArea = AppSession.Instance[0].GripperContext.SubAreas
                .FirstOrDefault(sa => sa.SubAreaName.Equals(subAreaName, StringComparison.OrdinalIgnoreCase));
            if (subArea == null)
                throw new ArgumentException($"子区域 '{subAreaName}' 不存在");
            var locationType = AppSession.Instance[0].GripperContext.LocationTypes
                .FirstOrDefault(lt => lt.TypeName.Equals(locationTypeName, StringComparison.OrdinalIgnoreCase));
            if (locationType == null)
                throw new ArgumentException($"位置类型 '{locationTypeName}' 不存在");
            var location = AppSession.Instance[0].GripperContext.Locations
                .FirstOrDefault(l =>
                    l.SubAreaId == subArea.SubAreaId &&
                    l.LocationTypeId == locationType.LocationTypeId &&
                    l.PositionIndex == positionIndex);
            if (location == null)
                throw new ArgumentException($"在 {subAreaName} 中未找到 {locationTypeName} 的点位 {positionIndex}");
            var coordinate = AppSession.Instance[0].GripperContext.Coordinates
                .FirstOrDefault(c => c.LocationId == location.LocationId);
            if (coordinate == null)
                throw new ArgumentException($"未找到 {subAreaName}/{locationTypeName}/点位{positionIndex} 的坐标");
            return coordinate;
        }

        /// <summary>
        /// Z轴到位容差
        /// </summary>
        private const float ZPositionTolerance = 0.1f;

        /// <summary>
        /// 抓手Z轴移动包装：调用方原样调用device.ZAxis，仅到位超时(10001)时复核并回撤至安全位置
        /// </summary>
        private MethodResult<bool> ZAxisWithSafeRetract(float position, short velocity)
        {
            collisionAvoidanceManager.ThrowIfBusinessInvalid();
            var result = gripperDevice.ZAxis(position, velocity);
            if (result.IsSuccessful)
            {
                return result;
            }
            /* 非到位超时失败原样返回，不做回撤 */
            if (result.Code != MotionErrorCodes.PositionTimeout)
            {
                return result;
            }
            var positionResult = gripperDevice.GetZAxis();
            if (!positionResult.IsSuccessful || !float.IsFinite(positionResult.Data))
            {
                return MethodResult<bool>.Fail($"Z轴到位超时，读取抓手当前位置失败,{positionResult.Msg}");
            }
            if (Math.Abs(positionResult.Data - position) < ZPositionTolerance)
            {
                /* 复核后实际已到位，按正常成功处理，不跳过后续步骤 */
                return MethodResult<bool>.Success(true, "Z轴到位超时，复核位置已到位");
            }
            if (!AppSession.Instance[0].CanContext.HasGripperZSafe || !float.IsFinite(AppSession.Instance[0].CanContext.GripperZSafe))
            {
                return MethodResult<bool>.Fail("未配置抓手Z轴安全位置，无法回撤");
            }
            /* 回撤直接调用底层ZAxis，不再经过包装，避免递归恢复 */
            collisionAvoidanceManager.ThrowIfBusinessInvalid();
            var retractResult = gripperDevice.ZAxis(AppSession.Instance[0].CanContext.GripperZSafe, velocity);
            if (!retractResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"抓手Z轴回撤安全位置失败,{retractResult.Msg}", retractResult.Code);
            }
            MyLogHelper.Device($"抓手Z轴到位超时，已回撤至安全位置:{AppSession.Instance[0].CanContext.GripperZSafe}", "Gripper", LoggerTypeEnum.Warning);
            return MethodResult<bool>.Success(true, "抓手Z轴未到位已回撤至安全位置", MotionErrorCodes.RetractedToSafeHeight);
        }

        #endregion

    }
}
