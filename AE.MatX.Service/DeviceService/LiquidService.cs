using System.Diagnostics;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using WindowBusiness.Enums;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using System.Threading.Channels;
using AE.MatX.Model.Entities.DeviceSettingEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;

namespace AE.MatX.Service.DeviceService
{
    /*****************************************************************************
    ///类名称:    LiquidService
    ///功能描述:  提供液体服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供液体服务的业务服务
    /// </summary>
    public class LiquidService : ILiquidService
    {

        /// <summary>
        /// 保存吸头点
        /// </summary>
        private Dictionary<string, int> TipPoint;
        /// <summary>
        /// 保存吸液实验器皿偏移量
        /// </summary>
        private Dictionary<string, int> AspLabWareOffset;
        /// <summary>
        /// 保存距离实验器皿偏移量
        /// </summary>
        private Dictionary<string, int> DisLabWareOffset;
        /// <summary>
        /// 保存液体设备
        /// </summary>
        private readonly ILiquidDevice liquidDevice;
        /// <summary>
        /// 保存碰撞避障管理器
        /// </summary>
        private readonly ICollisionAvoidanceManager collisionAvoidanceManager;
        /// <summary>
        /// 保存夹爪设备
        /// </summary>
        private readonly IGripperDevice gripperDevice;
        /// <summary>
        /// 保存初始化启动地址
        /// </summary>
        private const string InitStartAddress = "DB31.DBX1050.2";
        /// <summary>
        /// 保存初始化完成地址
        /// </summary>
        private const string InitCompleteAddress = "DB30.DBX1050.0";
        /// <summary>
        /// 保存初始化超时时间毫秒
        /// </summary>
        private const int InitTimeoutMs = 90000;
        /// <summary>
        /// 保存初始化轮询间隔毫秒
        /// </summary>
        private const int InitPollingIntervalMs = 100;
        /// <summary>
        /// 初始化液体服务的新实例
        /// </summary>
        /// <param name="_liquidDevice">液体设备</param>
        /// <param name="_gripperDevice">夹爪设备</param>
        /// <param name="_collisionAvoidanceManager">碰撞避障管理器</param>
        public LiquidService(ILiquidDevice _liquidDevice, IGripperDevice _gripperDevice, ICollisionAvoidanceManager _collisionAvoidanceManager)
        {
            liquidDevice = _liquidDevice;
            gripperDevice = _gripperDevice;
            collisionAvoidanceManager = _collisionAvoidanceManager;
            TipPoint = new Dictionary<string, int>();
            AspLabWareOffset = new Dictionary<string, int>();
            DisLabWareOffset = new Dictionary<string, int>();
        }

        private async Task<MethodResult<bool>> RunBusiness(Func<Task<MethodResult<bool>>> execute)
        {
            var session = AppSession.Instance[0];
            var previousLayout = session.ExecutionWorkTableLayout.Value;
            lock (session.WorkTableSyncRoot)
            {
                session.ExecutionWorkTableLayout.Value = session.WorkTableLayout;
                session.WorkTableActiveOperations++;
            }
            try
            {
                return await collisionAvoidanceManager.ExecuteBusinessAsync(ArmType.Liquid, async () =>
            {
                var result = await execute();
                if (!result.IsSuccessful) return result;
                var context = AppSession.Instance[0].CanContext;
                var channels = context.LiquidCanIdZ;
                if (!context.HasLiquidZSafe || !float.IsFinite(context.LiquidZSafe) || channels == null || channels.Count == 0)
                    return MethodResult<bool>.Fail("移液Z安全配置无效，禁止被动避让");
                var positions = liquidDevice.GetZAxis();
                if (!positions.IsSuccessful || positions.Data == null)
                    return MethodResult<bool>.Fail("移液业务结束后读取Z位置失败，禁止被动避让");
                for (int index = 0; index < channels.Count; index++)
                {
                    float deviation = context.LiquidDeviationZs != null && index < context.LiquidDeviationZs.Count
                        ? context.LiquidDeviationZs[index] : 0f;
                    float expected = context.LiquidZSafe + deviation;
                    if (!positions.Data.TryGetValue(channels[index], out float position) || !float.IsFinite(position)
                        || !float.IsFinite(expected) || !(Math.Abs(position - expected) < ZPositionTolerance
                            || Math.Abs(position - context.LiquidZSafe) < ZPositionTolerance))
                        return MethodResult<bool>.Fail($"移液Z轴{channels[index]}未确认安全高度，禁止被动避让，请重新初始化");
                }
                return result;
                });
            }
            finally
            {
                lock (session.WorkTableSyncRoot) session.WorkTableActiveOperations--;
                session.ExecutionWorkTableLayout.Value = previousLayout;
            }
        }

        public Task<MethodResult<bool>> AspirateExecute(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode)
            => RunBusiness(() => AspirateExecuteCore(labWare, liquidClass, TipChannels, volumes, volume, selectWell, wellOffset, inputMode));
        public Task<MethodResult<bool>> DispenseExecute(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode)
            => RunBusiness(() => DispenseExecuteCore(labWare, liquidClass, TipChannels, volumes, volume, selectWell, wellOffset, inputMode));
        public Task<MethodResult<bool>> DropTipExecute() => RunBusiness(DropTipExecuteCore);
        public Task<MethodResult<bool>> GetTipExecute(HashSet<int> TipChannels, string tipTypes) => RunBusiness(() => GetTipExecuteCore(TipChannels, tipTypes));
        public Task<MethodResult<bool>> MoveArmExecute(string labWare) => RunBusiness(() => MoveArmExecuteCore(labWare));
        public Task<MethodResult<bool>> AirBlowMoveArmExecute() => RunBusiness(AirBlowMoveArmExecuteCore);

        #region 主要函数
        /// <summary>
        /// 吸液执行
        /// </summary>
        /// <param name="labWare">实验器皿</param>
        /// <param name="liquidClass">液体类别</param>
        /// <param name="TipChannels">吸头通道</param>
        /// <param name="volumes">体积</param>
        /// <param name="volume">体积</param>
        /// <param name="selectWell">选择孔位</param>
        /// <param name="wellOffset">孔位偏移量</param>
        /// <param name="inputMode">输入模式</param>
        private async Task<MethodResult<bool>> AspirateExecuteCore(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode)
        {
            int count = 0;
            HashSet<int> channelsY = new();
            HashSet<int> channelsZ = new();
            HashSet<int> channelsG = new();
            HashSet<int> allChannelZ = new();
            HashSet<int> allChannelY = new();
            List<int> channelPioint = new();
            var tipCoordinate = GetCoordinate(labWare);
            var stateKey = AppSession.Instance[0].WorkTableLayout.ResolveStateKey(labWare);
            var y = tipCoordinate.Y;
            Dictionary<int, int> channels2WellPoint = new();/* canID wellpoint */
            Dictionary<int, float> channels2Volume = new();
            Dictionary<int, float> channelsGPos = liquidDevice.GetGAxis().Data;
            IList<float> distanceG;
            if (inputMode == InputMode.Single)
            {
                IList<int> volum = new List<int>();
                for (int i = 0; i < TipChannels.Count; i++)
                {
                    volum.Add(volume);
                }
                distanceG = ConvertVolume2Position(volum);
            }
            else
            {
                distanceG = ConvertVolume2Position(volumes);
            }
            foreach (int channel in TipChannels)
            {
                if (channel < 0 || channel >= AppSession.Instance[0].CanContext.LiquidCanIdG.Count)
                {
                    return MethodResult<bool>.Fail($"通道 {channel} 不存在");
                }
                channelsY.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[channel]);
                channelsZ.Add(AppSession.Instance[0].CanContext.LiquidCanIdZ[channel]);
                channelsG.Add(AppSession.Instance[0].CanContext.LiquidCanIdG[channel]);
            }
            /* 移动Z到安全高度 */
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
            {
                allChannelZ.Add(channel);
            }
            var isSuccess = ZTogAxisWithSafeRetract(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
            {
                allChannelY.Add(channel);
            }
            foreach (var kvp in selectWell)
            {
                channelPioint.AddRange(Enumerable.Repeat(kvp.Key, kvp.Value));
            }
            int j = 0;
            foreach (var channely in channelsY)
            {
                AspLabWareOffset.TryAdd(stateKey, 0);
                channels2WellPoint[channely] = channelPioint[j] + AspLabWareOffset[stateKey] * wellOffset;
                channels2Volume[channely] = distanceG[j];
                j++;
            }
            foreach (var channely in channelsY)
            {
                float xoffset;
                float yoffset;

                GetSubAreaXYFromPoint(labWare, channels2WellPoint[channely], out xoffset, out yoffset);
                var targetY = y + yoffset;
                var currentXPosition = liquidDevice.GetXAxis();
                var currentYPosition = liquidDevice.GetYAxis();
                var offsetId = channely - AppSession.Instance[0].CanContext.LiquidCanIdY[0];
                var xTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinate.X + xoffset, liquidDevice.XAxis, gripperDevice.XAxis));
                var yTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return liquidDevice.YTogAxis(allChannelY, targetY - AppSession.Instance[0].CanContext.LiquidTipOffset * offsetId, (short)AppSession.Instance[0].CanContext.LiquidYSpeed); });

                await Task.WhenAll(xTask, yTask);
                var xResult = xTask.Result;
                var yResult = yTask.Result;
                if (!xResult.IsSuccessful)
                    return MethodResult<bool>.Fail("X轴移动失败" + $",{xResult.Msg}");
                if (!yResult.IsSuccessful)
                    return MethodResult<bool>.Fail("Y轴移动失败" + $",{yResult.Msg}");

                /* Z开始下探并吸液 */
                HashSet<int> channelz = new();
                channelz.Add(channelsZ.ToList()[count]);
                //isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                //if (!isSuccess.IsSuccessful)
                //{
                //    return MethodResult<bool>.Fail("Z 移动错误");
                //}
                var channel = TipChannels.ToList()[count];
                float zOffset = 0f;
                if (AppSession.Instance[0].TipsClassInfo.TryGetValue(channel, out var tipInfo))
                {
                    zOffset = tipInfo.TipTypeEnum switch
                    {
                        TipTypeEnum.Fifty => 0.2f,
                        TipTypeEnum.Thousand => -37.3f,
                        _ => 0f
                    };
                }
                if (!tipCoordinate.Z2.HasValue || !float.IsFinite(tipCoordinate.Z2.Value)
                    || !float.IsFinite(tipCoordinate.Z2.Value + zOffset))
                    return MethodResult<bool>.Fail($"区域 {labWare} 通道 {channel} 的Z2下探坐标无效");
                isSuccess = ZAxisWithSafeRetract(channelz, tipCoordinate.Z2.Value + zOffset, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                    return isSuccess;
                }
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                }
                HashSet<int> channelg = new();
                channelg.Add(channelsG.ToList()[count]);
                float targetGPos = channelsGPos[channelsG.ToList()[count]] + channels2Volume[channely];
                if (targetGPos > AppSession.Instance[0].CanContext.LiquidMaxGAxis)
                {
                    return MethodResult<bool>.Fail($"通道 {channely} 的体积超过最大G轴行程");
                }
                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                isSuccess = liquidDevice.GAxis(channelg, targetGPos+1f, (short)AppSession.Instance[0].CanContext.LiquidGSpeed);
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("G 移动错误");
                }
                Thread.Sleep(500);
                /* 吸完液回到安全高度 */
                isSuccess = ZAxisWithSafeRetract(channelz, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                    return isSuccess;
                }
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                }
                count++;
            }
            if (count > 0) AspLabWareOffset[stateKey]++;
            return MethodResult<bool>.Success();
        }
        /// <summary>
        /// 分液执行
        /// </summary>
        /// <param name="labWare">实验器皿</param>
        /// <param name="liquidClass">液体类别</param>
        /// <param name="TipChannels">吸头通道</param>
        /// <param name="volumes">体积</param>
        /// <param name="volume">体积</param>
        /// <param name="selectWell">选择孔位</param>
        /// <param name="wellOffset">孔位偏移量</param>
        /// <param name="inputMode">输入模式</param>
        private async Task<MethodResult<bool>> DispenseExecuteCore(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode)
        {
            int count = 0;
            HashSet<int> channelsY = new();
            HashSet<int> channelsZ = new();
            HashSet<int> channelsG = new();
            HashSet<int> allChannelZ = new();
            HashSet<int> allChannelY = new();
            List<int> channelPioint = new();
            var tipCoordinate = GetCoordinate(labWare);
            var stateKey = AppSession.Instance[0].WorkTableLayout.ResolveStateKey(labWare);
            var y = tipCoordinate.Y;
            Dictionary<int, int> channels2WellPoint = new();/* canID wellpoint */
            Dictionary<int, float> channels2Volume = new();
            Dictionary<int, float> channelsGPos = liquidDevice.GetGAxis().Data;
            IList<float> distanceG;
            if (inputMode == InputMode.Single)
            {
                IList<int> volum = new List<int>();
                for (int i = 0; i < TipChannels.Count; i++)
                {
                    volum.Add(volume);
                }
                distanceG = ConvertVolume2Position(volum);
            }
            else
            {
                distanceG = ConvertVolume2Position(volumes);
            }
            foreach (int channel in TipChannels)
            {
                if (channel < 0 || channel >= AppSession.Instance[0].CanContext.LiquidCanIdG.Count)
                {
                    return MethodResult<bool>.Fail($"通道 {channel} 不存在");
                }
                channelsY.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[channel]);
                channelsZ.Add(AppSession.Instance[0].CanContext.LiquidCanIdZ[channel]);
                channelsG.Add(AppSession.Instance[0].CanContext.LiquidCanIdG[channel]);

                #region 覆盖不同类型的Tip

                //if (AppSession.Instance[0].TipsClassInfo.ContainsKey(channel))
                //{
                //    switch (AppSession.Instance[0].TipsClassInfo[channel].TipTypeEnum)
                //    {
                //        case TipTypeEnum.Fifty:
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]] = new();
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add(tipCoordinate.Z1 + 0.2f);
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add((float)tipCoordinate.Z2 + 0.2f);
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add((float)tipCoordinate.Z3 + 0.2f);
                //            break;
                //        case TipTypeEnum.TwoHundred:
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]] = new();
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add(tipCoordinate.Z1);
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add((float)tipCoordinate.Z2);
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add((float)tipCoordinate.Z3);
                //            break;
                //        case TipTypeEnum.Thousand:
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]] = new();
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add(tipCoordinate.Z1 - 37.3f);
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add((float)tipCoordinate.Z2 - 37.3f);
                //            tipZ[AppSession.Instance[0].CanContext.LiquidCanIdY[channel]].Add((float)tipCoordinate.Z3 - 37.3f);
                //            break;
                //    }
                //}

                #endregion

            }
            /* 移动Z到安全高度 */
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
            {
                allChannelZ.Add(channel);
            }
            var isSuccess = ZTogAxisWithSafeRetract(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
            {
                allChannelY.Add(channel);
            }
            foreach (var kvp in selectWell)
            {
                channelPioint.AddRange(Enumerable.Repeat(kvp.Key, kvp.Value));
            }
            int j = 0;
            foreach (var channely in channelsY)
            {
                DisLabWareOffset.TryAdd(stateKey, 0);
                channels2WellPoint[channely] = channelPioint[j] + DisLabWareOffset[stateKey] * wellOffset;
                channels2Volume[channely] = distanceG[j];
                j++;
            }
            foreach (var channely in channelsY)
            {
                float xoffset;
                float yoffset;
                GetSubAreaXYFromPoint(labWare, channels2WellPoint[channely], out xoffset, out yoffset);
                var targetY = y + yoffset;
                var offsetId = channely - AppSession.Instance[0].CanContext.LiquidCanIdY[0];

                var xTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinate.X + xoffset, liquidDevice.XAxis, gripperDevice.XAxis));
                var yTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return liquidDevice.YTogAxis(allChannelY, targetY - AppSession.Instance[0].CanContext.LiquidTipOffset * offsetId, (short)AppSession.Instance[0].CanContext.LiquidYSpeed); });
                await Task.WhenAll(xTask, yTask);
                var xResult = xTask.Result;
                var yResult = yTask.Result;
                if (!xResult.IsSuccessful)
                    return MethodResult<bool>.Fail("X轴移动失败" + $",{xResult.Msg}");
                if (!yResult.IsSuccessful)
                    return MethodResult<bool>.Fail("Y轴移动失败" + $",{yResult.Msg}");
                
                /* Z开始下探并喷液 */
                HashSet<int> channelz = new();
                channelz.Add(channelsZ.ToList()[count]);
                //isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                //if (!isSuccess.IsSuccessful)
                //{
                //    return MethodResult<bool>.Fail("Z 移动错误");
                //}
                var channel = TipChannels.ToList()[count];
                float zOffset = 0f;
                if (AppSession.Instance[0].TipsClassInfo.TryGetValue(channel, out var tipInfo))
                {
                    zOffset = tipInfo.TipTypeEnum switch
                    {
                        TipTypeEnum.Fifty => 0.2f,
                        TipTypeEnum.Thousand => -37.3f,
                        _ => 0f
                    };
                }
                if (!tipCoordinate.Z2.HasValue || !float.IsFinite(tipCoordinate.Z2.Value)
                    || !float.IsFinite(tipCoordinate.Z2.Value + zOffset))
                    return MethodResult<bool>.Fail($"区域 {labWare} 通道 {channel} 的Z2下探坐标无效");
                isSuccess = ZAxisWithSafeRetract(channelz, tipCoordinate.Z2.Value + zOffset, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                    return isSuccess;
                }
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                }
                HashSet<int> channelg = new();
                channelg.Add(channelsG.ToList()[count]);
                float targetGPos = channelsGPos[channelsG.ToList()[count]] - channels2Volume[channely];
                //if (targetGPos < -1)
                //{
                //    return MethodResult<bool>.Fail($"通道 {channely} 的体积超过最小G轴行程");
                //}
                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                isSuccess = liquidDevice.GAxis(channelg, targetGPos, (short)AppSession.Instance[0].CanContext.LiquidGSpeed);
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("G 移动错误");
                }
                Thread.Sleep(500);
                /* Z回到安全高度 */
                isSuccess = ZAxisWithSafeRetract(channelz, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                    return isSuccess;
                }
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                }
                count++;
            }
            if (count > 0) DisLabWareOffset[stateKey]++;
            return MethodResult<bool>.Success();
        }
        /// <summary>
        /// 释放吸头执行
        /// </summary>
        private async Task<MethodResult<bool>> DropTipExecuteCore()
        {
            
            var droptipsCoordinate = GetCoordinate("GarbageBox");
            MethodResult<Dictionary<int, float>> methodResult;
            HashSet<int> channelsZ = new();
            HashSet<int> channelsY = new();
            HashSet<int> channelsG = new();
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
            {
                channelsZ.Add(channel);
            }
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
            {
                channelsY.Add(channel);
            }
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdG)
            {
                channelsG.Add(channel);
            }
            var isSuccess = ZTogAxisWithSafeRetract(channelsZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }
            var xTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, droptipsCoordinate.X, liquidDevice.XAxis, gripperDevice.XAxis));
            var yTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return liquidDevice.YTogAxis(channelsY, droptipsCoordinate.Y, (short)AppSession.Instance[0].CanContext.LiquidYSpeed); });
            await Task.WhenAll(xTask, yTask);
            var xResult = xTask.Result;
            var yResult = yTask.Result;
            if (!xResult.IsSuccessful)
                return MethodResult<bool>.Fail("X轴移动失败" + $",{xResult.Msg}");
            if (!yResult.IsSuccessful)
                return MethodResult<bool>.Fail("Y轴移动失败" + $",{yResult.Msg}");
            //isSuccess = collisionAvoidanceManager.CheckCollisionRisk(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, droptipsCoordinate.X, liquidDevice.XAxis, gripperDevice.XAxis);
            //if (!isSuccess.IsSuccessful)
            //{
            //    return MethodResult<bool>.Fail("X 移动错误");
            //}
            //isSuccess = liquidDevice.YAxis(channelsY, droptipsCoordinate.Y, (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
            //if (!isSuccess.IsSuccessful)
            //{
            //    return MethodResult<bool>.Fail("Y 移动错误");
            //}
            isSuccess = ZTogAxisWithSafeRetract(channelsZ, (float)droptipsCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }

            collisionAvoidanceManager.ThrowIfBusinessInvalid();
            isSuccess = liquidDevice.SwitchElectromagnet(true);
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("电磁体错误");
            }
            Thread.Sleep(500);

            isSuccess = ZTogAxisWithSafeRetract(channelsZ, (float)droptipsCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }
            collisionAvoidanceManager.ThrowIfBusinessInvalid();
            isSuccess = liquidDevice.SwitchElectromagnet(false);
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("电磁体错误");
            }
            //isSuccess = liquidDevice.ZAxis(channelsZ, (float)droptipsCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            //if (!isSuccess.IsSuccessful)
            //{
            //    return MethodResult<bool>.Fail("Z 移动错误");
            //}

            isSuccess = ZTogAxisWithSafeRetract(channelsZ, (float)droptipsCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }
            isSuccess = ZTogAxisWithSafeRetract(channelsZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }
            return MethodResult<bool>.Success();
        }

        #region 获取枪头原版

        /// <summary>
        /// 获取吸头执行
        /// </summary>
        /// <param name="TipChannels">吸头通道</param>
        /// <param name="tipTypes">吸头类型</param>
        private async Task<MethodResult<bool>> GetTipExecuteCore(HashSet<int> TipChannels, string tipTypes)
        {

            var tipCoordinate = GetCoordinate(tipTypes);
            float tipCoordinateY = tipCoordinate.Y;
            float tipCoordinateX = tipCoordinate.X;
            var stateKey = AppSession.Instance[0].WorkTableLayout.ResolveStateKey(tipTypes);
            if (!float.IsFinite(tipCoordinate.Z1)
                || !tipCoordinate.Z2.HasValue || !float.IsFinite(tipCoordinate.Z2.Value)
                || !tipCoordinate.Z3.HasValue || !float.IsFinite(tipCoordinate.Z3.Value))
                return MethodResult<bool>.Fail($"区域 {tipTypes} 的取头Z1/Z2/Z3坐标无效");
            if (TipChannels.Count > 0)
            {
                TipPoint.TryAdd(stateKey, 1);
                GetSubAreaXYFromPoint(tipTypes, TipPoint[stateKey], out _, out _);
                for (int index = 1; index < TipChannels.Count; index++)
                    GetSubAreaXYFromPoint(tipTypes, checked(TipPoint[stateKey] + index), out _, out _);
            }
            var y = tipCoordinateY;
            var x = tipCoordinateX;

            int count = 0;
            HashSet<int> channelsY = new();
            HashSet<int> channelsZ = new();
            HashSet<int> channelsG = new();
            HashSet<int> allChannelZ = new();
            HashSet<int> allChannelY = new();
            foreach (int channel in TipChannels)
            {
                if (channel < 0 || channel >= AppSession.Instance[0].CanContext.LiquidCanIdG.Count)
                {
                    return MethodResult<bool>.Fail($"通道 {channel} 不存在");
                }
                channelsY.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[channel]);
                channelsZ.Add(AppSession.Instance[0].CanContext.LiquidCanIdZ[channel]);
                channelsG.Add(AppSession.Instance[0].CanContext.LiquidCanIdG[channel]);
            }
            /* 移动Z到安全高度 */
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
            {
                allChannelZ.Add(channel);
            }
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
            {
                allChannelY.Add(channel);
            }
            var isSuccess = ZTogAxisWithSafeRetract(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }

            foreach (var channely in channelsY)
            {
                float xoffset;
                float yoffset;
                MethodResult<bool> isGetTip;
                GetSubAreaXYFromPoint(tipTypes, TipPoint[stateKey], out xoffset, out yoffset);
                tipCoordinateX = x + xoffset;
                tipCoordinateY = y + yoffset;
                var offsetId = channely - AppSession.Instance[0].CanContext.LiquidCanIdY[0];
                var xTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinateX, liquidDevice.XAxis, gripperDevice.XAxis));
                var yTask = Task.Run(() => { collisionAvoidanceManager.ThrowIfBusinessInvalid(); return liquidDevice.YTogAxis(allChannelY, GetYCoordinate(tipCoordinateY, offsetId), (short)AppSession.Instance[0].CanContext.LiquidYSpeed); });
                await Task.WhenAll(xTask, yTask);
                var xResult = xTask.Result;
                var yResult = yTask.Result;
                if (!xResult.IsSuccessful)
                    return MethodResult<bool>.Fail("X轴移动失败" + $",{xResult.Msg}");
                if (!yResult.IsSuccessful)
                    return MethodResult<bool>.Fail("Y轴移动失败" + $",{yResult.Msg}");

                Thread.Sleep(100);
                HashSet<int> channelz = new();
                channelz.Add(channelsZ.ToList()[count]);
                isSuccess = ZAxisWithSafeRetract(channelz, (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                    return isSuccess;
                }
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                }
                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                isSuccess = liquidDevice.GetTipZAxis(channelz, (float)tipCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("Z 移动错误");
                }
                Thread.Sleep(200);
                isSuccess = ZAxisWithSafeRetract(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                    return isSuccess;
                }
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                }

                while (true)
                {
                    collisionAvoidanceManager.ThrowIfBusinessInvalid();
                    if ((liquidDevice.TipState(channelsG.ToList()[count])).IsSuccessful)
                    {
                        break;
                    }
                    // 重试横移及孔位耗尽检查前，先确认所有Z轴已回到安全高度。
                    isSuccess = ZTogAxisWithSafeRetract(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                    if (!isSuccess.IsSuccessful || isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                        return isSuccess;
                    TipPoint[stateKey]++;
                    GetSubAreaXYFromPoint(tipTypes, TipPoint[stateKey], out xoffset, out yoffset);

                    if (!(tipCoordinateX == x + xoffset))
                    {
                        tipCoordinateX = x + xoffset;
                        /* 移动X到目标位置 */
                        isSuccess = collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinateX, liquidDevice.XAxis, gripperDevice.XAxis);
                        if (!isSuccess.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail("X 移动错误");
                        }
                    }
                    tipCoordinateY = y + yoffset;
                    collisionAvoidanceManager.ThrowIfBusinessInvalid();
                    isSuccess = liquidDevice.YTogAxis(allChannelY, GetYCoordinate(tipCoordinateY, offsetId), (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
                    if (!isSuccess.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail("Y 移动错误");
                    }
                    isSuccess = ZAxisWithSafeRetract(channelz, (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                    if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                    {
                        /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                        return isSuccess;
                    }
                    if (!isSuccess.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                    }
                    //todo Move Z3
                    collisionAvoidanceManager.ThrowIfBusinessInvalid();
                    isSuccess = liquidDevice.GetTipZAxis(channelz, (float)tipCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                    if (!isSuccess.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail("Z 移动错误");
                    }
                    Thread.Sleep(200);
                    isSuccess = ZAxisWithSafeRetract(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                    if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                    {
                        /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                        return isSuccess;
                    }
                    if (!isSuccess.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                    }

                    isGetTip = liquidDevice.TipState(channelsG.ToList()[count]);
                    if (isGetTip.IsSuccessful)
                    {
                        break;
                    }
                }
                isSuccess = ZAxisWithSafeRetract(channelz, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
                if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
                {
                    /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                    return isSuccess;
                }
                if (!isSuccess.IsSuccessful)
                {
                    return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
                }
                TipPoint[stateKey]++;
                count++;
            }

            return MethodResult<bool>.Success();
        }

        #endregion

        //public async Task<MethodResult<bool>> GetTipExecute(HashSet<int> TipChannels, string tipTypes)
        //{

        //    var tipCoordinate = GetCoordinate(tipTypes);
        //    float tipCoordinateY = tipCoordinate.Y;
        //    float tipCoordinateX = tipCoordinate.X;
        //    var y = tipCoordinateY;
        //    var x = tipCoordinateX;

        //    int count = 0;
        //    HashSet<int> channelsY = new();
        //    HashSet<int> channelsZ = new();
        //    HashSet<int> channelsG = new();
        //    HashSet<int> allChannelZ = new();
        //    HashSet<int> allChannelY = new();
        //    foreach (int channel in TipChannels)
        //    {
        //        if (channel < 0 || channel >= AppSession.Instance[0].CanContext.LiquidCanIdG.Count)
        //        {
        //            return MethodResult<bool>.Fail($"通道 {channel} 不存在");
        //        }
        //        channelsY.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[channel]);
        //        channelsZ.Add(AppSession.Instance[0].CanContext.LiquidCanIdZ[channel]);
        //        channelsG.Add(AppSession.Instance[0].CanContext.LiquidCanIdG[channel]);
        //    }
        //    /* 移动Z到安全高度 */
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
        //    {
        //        allChannelZ.Add(channel);
        //    }
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
        //    {
        //        allChannelY.Add(channel);
        //    }
        //    var isSuccess = liquidDevice.ZAxis(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }
        //    var getTipsContinYGroups = GroupConsecutiveNumbers(channelsY);
        //    var getTipsContinZGroups = GroupConsecutiveNumbers(channelsZ);
        //    var getTipsContinGGroups = GroupConsecutiveNumbers(channelsG);
        //    for (int i = 0; i < getTipsContinYGroups.Count; i++)
        //    {
        //        //对于连续还是不连续每次先检查是不是需要错位，错位的话先满足当前不错位能够获取的枪头再进行错位获取
        //        if ((9 - TipPoint[tipTypes] % 8) >= getTipsContinYGroups[i].Count && TipPoint[tipTypes] % 8 != 0)
        //        {
        //            float xoffset;
        //            float yoffset;
        //            MethodResult<bool> isGetTip;
        //            GetSubAreaXYFromPoint(tipTypes, TipPoint[tipTypes], out xoffset, out yoffset);
        //            tipCoordinateX = x + xoffset;
        //            tipCoordinateY = y + yoffset;
        //            var offsetId = getTipsContinYGroups[i].First() - AppSession.Instance[0].CanContext.LiquidCanIdY[0];
        //            var xTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinateX, liquidDevice.XAxis, gripperDevice.XAxis));
        //            var yTask = Task.Run(() => liquidDevice.YAxis(allChannelY, GetYCoordinate(tipCoordinateY, offsetId), (short)AppSession.Instance[0].CanContext.LiquidYSpeed));
        //            var xResult = xTask.Result;
        //            var yResult = yTask.Result;
        //            if (!xResult.IsSuccessful)
        //                return MethodResult<bool>.Fail("X轴移动失败" + $",{xResult.Msg}");
        //            if (!yResult.IsSuccessful)
        //                return MethodResult<bool>.Fail("Y轴移动失败" + $",{yResult.Msg}");

        //            Thread.Sleep(100);
        //            HashSet<int> channelz = new();
        //            channelz.Add(channelsZ.ToList()[count]);
        //            isSuccess = liquidDevice.ZAxis(getTipsContinZGroups[i].ToHashSet(), (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //            if (!isSuccess.IsSuccessful)
        //            {
        //                return MethodResult<bool>.Fail("Z 移动错误");
        //            }
        //            foreach(var chZ in getTipsContinZGroups[i])
        //            {
        //                isSuccess = liquidDevice.GetTipZAxis(new HashSet<int> { chZ }, (float)tipCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //                if (!isSuccess.IsSuccessful)
        //                {
        //                    return MethodResult<bool>.Fail("Z 移动错误");
        //                }
        //            }
        //            Thread.Sleep(200);
        //            isSuccess = liquidDevice.ZAxis(getTipsContinZGroups[i].ToHashSet(), (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //            if (!isSuccess.IsSuccessful)
        //            {
        //                return MethodResult<bool>.Fail("Z 移动错误");
        //            }

        //            TipPoint[tipTypes]+= getTipsContinYGroups[i].Count;
        //        }
        //        else if (TipPoint[tipTypes] % 8 == 0 && (9 - TipPoint[tipTypes] % 8) <= getTipsContinYGroups[i].Count)
        //        {

        //        }
        //    }
        //    //foreach (var channely in channelsY)
        //    //{
        //    //    float xoffset;
        //    //    float yoffset;
        //    //    MethodResult<bool> isGetTip;
        //    //    GetSubAreaXYFromPoint(tipTypes, TipPoint[tipTypes], out xoffset, out yoffset);
        //    //    tipCoordinateX = x + xoffset;
        //    //    tipCoordinateY = y + yoffset;
        //    //    var offsetId = channely - AppSession.Instance[0].CanContext.LiquidCanIdY[0];
        //    //    var xTask = Task.Run(() => collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinateX, liquidDevice.XAxis, gripperDevice.XAxis));
        //    //    var yTask = Task.Run(() => liquidDevice.YAxis(allChannelY, GetYCoordinate(tipCoordinateY, offsetId), (short)AppSession.Instance[0].CanContext.LiquidYSpeed));
        //    //    var xResult = xTask.Result;
        //    //    var yResult = yTask.Result;
        //    //    if (!xResult.IsSuccessful)
        //    //        return MethodResult<bool>.Fail("X轴移动失败" + $",{xResult.Msg}");
        //    //    if (!yResult.IsSuccessful)
        //    //        return MethodResult<bool>.Fail("Y轴移动失败" + $",{yResult.Msg}");

        //    //    Thread.Sleep(100);
        //    //    HashSet<int> channelz = new();
        //    //    channelz.Add(channelsZ.ToList()[count]);
        //    //    isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    //    if (!isSuccess.IsSuccessful)
        //    //    {
        //    //        return MethodResult<bool>.Fail("Z 移动错误");
        //    //    }
        //    //    isSuccess = liquidDevice.GetTipZAxis(channelz, (float)tipCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    //    if (!isSuccess.IsSuccessful)
        //    //    {
        //    //        return MethodResult<bool>.Fail("Z 移动错误");
        //    //    }
        //    //    Thread.Sleep(200);
        //    //    isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    //    if (!isSuccess.IsSuccessful)
        //    //    {
        //    //        return MethodResult<bool>.Fail("Z 移动错误");
        //    //    }

        //    //    while (true)
        //    //    {
        //    //        if ((liquidDevice.TipState(channelsG.ToList()[count])).IsSuccessful)
        //    //        {
        //    //            break;
        //    //        }
        //    //        TipPoint[tipTypes]++;
        //    //        GetSubAreaXYFromPoint(tipTypes, TipPoint[tipTypes], out xoffset, out yoffset);

        //    //        if (!(tipCoordinateX == x + xoffset))
        //    //        {
        //    //            tipCoordinateX = x + xoffset;
        //    //            /* 移动X到目标位置 */
        //    //            isSuccess = collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinateX, liquidDevice.XAxis, gripperDevice.XAxis);
        //    //            if (!isSuccess.IsSuccessful)
        //    //            {
        //    //                return MethodResult<bool>.Fail("X 移动错误");
        //    //            }
        //    //        }
        //    //        tipCoordinateY = y + yoffset;
        //    //        isSuccess = liquidDevice.YAxis(allChannelY, GetYCoordinate(tipCoordinateY, offsetId), (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
        //    //        if (!isSuccess.IsSuccessful)
        //    //        {
        //    //            return MethodResult<bool>.Fail("Y 移动错误");
        //    //        }
        //    //        isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    //        if (!isSuccess.IsSuccessful)
        //    //        {
        //    //            return MethodResult<bool>.Fail("Z 移动错误");
        //    //        }
        //    //        //todo Move Z3
        //    //        isSuccess = liquidDevice.GetTipZAxis(channelz, (float)tipCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    //        if (!isSuccess.IsSuccessful)
        //    //        {
        //    //            return MethodResult<bool>.Fail("Z 移动错误");
        //    //        }
        //    //        Thread.Sleep(200);
        //    //        isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    //        if (!isSuccess.IsSuccessful)
        //    //        {
        //    //            return MethodResult<bool>.Fail("Z 移动错误");
        //    //        }

        //    //        isGetTip = liquidDevice.TipState(channelsG.ToList()[count]);
        //    //        if (isGetTip.IsSuccessful)
        //    //        {
        //    //            break;
        //    //        }
        //    //    }
        //    //    isSuccess = liquidDevice.ZAxis(channelz, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    //    if (!isSuccess.IsSuccessful)
        //    //    {
        //    //        return MethodResult<bool>.Fail("Z 移动错误");
        //    //    }
        //    //    TipPoint[tipTypes]++;
        //    //    count++;
        //    //}

        //    return MethodResult<bool>.Success();
        //}
        //public async Task<MethodResult<bool>> AspirateExecute(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode)
        //{
        //    int count = 0;
        //    HashSet<int> channelsY = new();
        //    HashSet<int> channelsZ = new();
        //    HashSet<int> channelsG = new();
        //    HashSet<int> allChannelZ = new();
        //    HashSet<int> allChannelY = new();
        //    List<int> channelPioint = new();
        //    var tipCoordinate = GetCoordinate(labWare);
        //    var y = tipCoordinate.Y;
        //    Dictionary<int, int> channels2WellPoint = new();/* canID wellpoint */
        //    Dictionary<int, float> channels2Volume = new();
        //    Dictionary<int, float> channelsGPos = liquidDevice.GetGAxis().Data;
        //    Dictionary<int,TipTypeEnum> tipType = new Dictionary<int,TipTypeEnum>();
        //    foreach (var channel in TipChannels)
        //    {
        //        if (AppSession.Instance[0].TipsClassInfo.ContainsKey(channel))
        //        {
        //            tipType[channel] = AppSession.Instance[0].TipsClassInfo[channel].TipTypeEnum;
        //            switch(tipType[channel])
        //            {
        //                case TipTypeEnum.Fifty:
        //                    tipCoordinate.Z1=tipCoordinate.Z1+0.2f;
        //                    tipCoordinate.Z2 = tipCoordinate.Z2+ 0.2f;
        //                    tipCoordinate.Z3 = tipCoordinate.Z3 + 0.2f;
        //                    break;
        //                    case TipTypeEnum.TwoHundred:
        //                    tipCoordinate.Z1 = tipCoordinate.Z1;
        //                    tipCoordinate.Z2 = tipCoordinate.Z2;
        //                    tipCoordinate.Z3= tipCoordinate.Z3;
        //                    break;
        //                    case TipTypeEnum.Thousand:
        //                    tipCoordinate.Z1 = tipCoordinate.Z1 - 37.3f;
        //                    tipCoordinate.Z2 = tipCoordinate.Z2-37.3f;
        //                    tipCoordinate.Z3 = tipCoordinate.Z3 - 37.3f;
        //                    break;
        //            }
        //        }                  
        //    }
        //    IList<float> distanceG;
        //    if (inputMode == InputMode.Single)
        //    {
        //        IList<int> volum = new List<int>();
        //        for (int i = 0; i < TipChannels.Count; i++)
        //        {
        //            volum.Add(volume);
        //        }
        //        distanceG = ConvertVolume2Position(volum);
        //    }
        //    else
        //    {
        //        distanceG = ConvertVolume2Position(volumes);
        //    }
        //    foreach (int channel in TipChannels)
        //    {
        //        if (channel < 0 || channel >= AppSession.Instance[0].CanContext.LiquidCanIdG.Count)
        //        {
        //            return MethodResult<bool>.Fail($"通道 {channel} 不存在");
        //        }
        //        channelsY.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[channel]);
        //        channelsZ.Add(AppSession.Instance[0].CanContext.LiquidCanIdZ[channel]);
        //        channelsG.Add(AppSession.Instance[0].CanContext.LiquidCanIdG[channel]);
        //    }
        //    /* 移动Z到安全高度 */
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
        //    {
        //        allChannelZ.Add(channel);
        //    }
        //    var isSuccess = liquidDevice.ZAxis(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
        //    {
        //        allChannelY.Add(channel);
        //    }
        //    foreach (var kvp in selectWell)
        //    {
        //        channelPioint.AddRange(Enumerable.Repeat(kvp.Key, kvp.Value));
        //    }
        //    int j = 0;
        //    foreach (var channely in channelsY)
        //    {
        //        channels2WellPoint[channely] = channelPioint[j] + AspLabWareOffset[labWare] * wellOffset;
        //        channels2Volume[channely] = distanceG[j];
        //        j++;
        //    }
        //    foreach (var channely in channelsY)
        //    {
        //        float xoffset;
        //        float yoffset;

        //        GetSubAreaXYFromPoint(labWare, channels2WellPoint[channely], out xoffset, out yoffset);
        //        //tipCoordinate.X = tipCoordinate.X + xoffset;
        //        /* 移动X到目标位置 */
        //        isSuccess = collisionAvoidanceManager.CheckCollisionRisk(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinate.X + xoffset, liquidDevice.XAxis, gripperDevice.XAxis);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("X 移动错误");
        //        }
        //        /* 移动Y到目标位置 */
        //        tipCoordinate.Y = tipCoordinate.Y + yoffset;
        //        var offsetId = channely - AppSession.Instance[0].CanContext.LiquidCanIdY[0];
        //        isSuccess = liquidDevice.YAxis(allChannelY, tipCoordinate.Y - AppSession.Instance[0].CanContext.LiquidTipOffset * offsetId, (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Y 移动错误");
        //        }
        //        /* Z开始下探并吸液 */
        //        HashSet<int> channelz = new();
        //        channelz.Add(channelsZ.ToList()[count]);
        //        isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        HashSet<int> channelg = new();
        //        channelg.Add(channelsG.ToList()[count]);
        //        float targetGPos = channelsGPos[channelsG.ToList()[count]] + channels2Volume[channely];
        //        if (targetGPos > AppSession.Instance[0].CanContext.LiquidMaxGAxis)
        //        {
        //            return MethodResult<bool>.Fail($"通道 {channely} 的体积超过最大G轴行程");
        //        }
        //        isSuccess = liquidDevice.GAxis(channelg, targetGPos, (short)AppSession.Instance[0].CanContext.LiquidGSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("G 移动错误");
        //        }
        //        Thread.Sleep(500);
        //        /* 吸完液回到安全高度 */
        //        isSuccess = liquidDevice.ZAxis(channelz, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        tipCoordinate.Y = y;
        //        count++;
        //    }
        //    AspLabWareOffset[labWare]++;
        //    return MethodResult<bool>.Success();
        //}
        //public async Task<MethodResult<bool>> DispenseExecute(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode)
        //{
        //    int count = 0;
        //    HashSet<int> channelsY = new();
        //    HashSet<int> channelsZ = new();
        //    HashSet<int> channelsG = new();
        //    HashSet<int> allChannelZ = new();
        //    HashSet<int> allChannelY = new();
        //    List<int> channelPioint = new();
        //    var tipCoordinate = GetCoordinate(labWare);
        //    var y = tipCoordinate.Y;
        //    Dictionary<int, int> channels2WellPoint = new();/* canID wellpoint */
        //    Dictionary<int, float> channels2Volume = new();
        //    Dictionary<int, float> channelsGPos = liquidDevice.GetGAxis().Data;
        //    Dictionary<int, TipTypeEnum> tipType = new Dictionary<int, TipTypeEnum>();
        //    foreach (var channel in TipChannels)
        //    {
        //        if (AppSession.Instance[0].TipsClassInfo.ContainsKey(channel))
        //        {
        //            tipType[channel] = AppSession.Instance[0].TipsClassInfo[channel].TipTypeEnum;
        //            switch (tipType[channel])
        //            {
        //                case TipTypeEnum.Fifty:
        //                    tipCoordinate.Z1 = tipCoordinate.Z1 + 0.2f;
        //                    tipCoordinate.Z2 = tipCoordinate.Z2 + 0.2f;
        //                    tipCoordinate.Z3 = tipCoordinate.Z3 + 0.2f;
        //                    break;
        //                case TipTypeEnum.TwoHundred:
        //                    tipCoordinate.Z1 = tipCoordinate.Z1;
        //                    tipCoordinate.Z2 = tipCoordinate.Z2;
        //                    tipCoordinate.Z3 = tipCoordinate.Z3;
        //                    break;
        //                case TipTypeEnum.Thousand:
        //                    tipCoordinate.Z1 = tipCoordinate.Z1 - 37.3f;
        //                    tipCoordinate.Z2 = tipCoordinate.Z2 - 37.3f;
        //                    tipCoordinate.Z3 = tipCoordinate.Z3 - 37.3f;
        //                    break;
        //            }
        //        }
        //    }
        //    IList<float> distanceG;
        //    if (inputMode == InputMode.Single)
        //    {
        //        IList<int> volum = new List<int>();
        //        for (int i = 0; i < TipChannels.Count; i++)
        //        {
        //            volum.Add(volume);
        //        }
        //        distanceG = ConvertVolume2Position(volum);
        //    }
        //    else
        //    {
        //        distanceG = ConvertVolume2Position(volumes);
        //    }
        //    foreach (int channel in TipChannels)
        //    {
        //        if (channel < 0 || channel >= AppSession.Instance[0].CanContext.LiquidCanIdG.Count)
        //        {
        //            return MethodResult<bool>.Fail($"通道 {channel} 不存在");
        //        }
        //        channelsY.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[channel]);
        //        channelsZ.Add(AppSession.Instance[0].CanContext.LiquidCanIdZ[channel]);
        //        channelsG.Add(AppSession.Instance[0].CanContext.LiquidCanIdG[channel]);
        //    }
        //    /* 移动Z到安全高度 */
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
        //    {
        //        allChannelZ.Add(channel);
        //    }
        //    var isSuccess = liquidDevice.ZAxis(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
        //    {
        //        allChannelY.Add(channel);
        //    }
        //    foreach (var kvp in selectWell)
        //    {
        //        channelPioint.AddRange(Enumerable.Repeat(kvp.Key, kvp.Value));
        //    }
        //    int j = 0;
        //    foreach (var channely in channelsY)
        //    {
        //        channels2WellPoint[channely] = channelPioint[j] + DisLabWareOffset[labWare] * wellOffset;
        //        channels2Volume[channely] = distanceG[j];
        //        j++;
        //    }
        //    foreach (var channely in channelsY)
        //    {
        //        float xoffset;
        //        float yoffset;

        //        GetSubAreaXYFromPoint(labWare, channels2WellPoint[channely], out xoffset, out yoffset);
        //        tipCoordinate.X = tipCoordinate.X + xoffset;
        //        /* 移动X到目标位置 */
        //        isSuccess = collisionAvoidanceManager.CheckCollisionRisk(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinate.X, liquidDevice.XAxis, gripperDevice.XAxis);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("X 移动错误");
        //        }
        //        /* 移动Y到目标位置 */
        //        tipCoordinate.Y = tipCoordinate.Y + yoffset;
        //        var offsetId = channely - AppSession.Instance[0].CanContext.LiquidCanIdY[0];
        //        isSuccess = liquidDevice.YAxis(allChannelY, tipCoordinate.Y - AppSession.Instance[0].CanContext.LiquidTipOffset * offsetId, (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Y 移动错误");
        //        }
        //        /* Z开始下探并喷液 */
        //        HashSet<int> channelz = new();
        //        channelz.Add(channelsZ.ToList()[count]);
        //        isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        HashSet<int> channelg = new();
        //        channelg.Add(channelsG.ToList()[count]);
        //        float targetGPos = channelsGPos[channelsG.ToList()[count]] - channels2Volume[channely];
        //        if (targetGPos < 0)
        //        {
        //            return MethodResult<bool>.Fail($"通道 {channely} 的体积超过最小G轴行程");
        //        }
        //        isSuccess = liquidDevice.GAxis(channelg, targetGPos, (short)AppSession.Instance[0].CanContext.LiquidGSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("G 移动错误");
        //        }
        //        Thread.Sleep(500);
        //        /* Z回到安全高度 */
        //        isSuccess = liquidDevice.ZAxis(channelz, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        tipCoordinate.Y = y;
        //        count++;
        //    }
        //    DisLabWareOffset[labWare]++;
        //    return MethodResult<bool>.Success();
        //}
        //public async Task<MethodResult<bool>> DropTipExecute()
        //{
        //    var droptipsCoordinate = GetCoordinate("GarbageBox");
        //    MethodResult<Dictionary<int, float>> methodResult;
        //    HashSet<int> channelsZ = new();
        //    HashSet<int> channelsY = new();
        //    HashSet<int> channelsG = new();
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
        //    {
        //        channelsZ.Add(channel);
        //    }
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
        //    {
        //        channelsY.Add(channel);
        //    }
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdG)
        //    {
        //        channelsG.Add(channel);
        //    }
        //    var isSuccess = liquidDevice.ZAxis(channelsZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }
        //    isSuccess = collisionAvoidanceManager.CheckCollisionRisk(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, droptipsCoordinate.X, liquidDevice.XAxis, gripperDevice.XAxis);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("X 移动错误");
        //    }
        //    isSuccess = liquidDevice.YAxis(channelsY, droptipsCoordinate.Y, (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Y 移动错误");
        //    }
        //    isSuccess = liquidDevice.ZAxis(channelsZ, (float)droptipsCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }

        //    isSuccess = liquidDevice.SwitchElectromagnet(true);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("电磁体错误");
        //    }
        //    Thread.Sleep(500);

        //    isSuccess = liquidDevice.ZAxis(channelsZ, (float)droptipsCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }
        //    isSuccess = liquidDevice.SwitchElectromagnet(false);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("电磁体错误");
        //    }
        //    //isSuccess = liquidDevice.ZAxis(channelsZ, (float)droptipsCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    //if (!isSuccess.IsSuccessful)
        //    //{
        //    //    return MethodResult<bool>.Fail("Z 移动错误");
        //    //}

        //    isSuccess = liquidDevice.ZAxis(channelsZ, (float)droptipsCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }
        //    isSuccess = liquidDevice.ZAxis(channelsZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }
        //    return MethodResult<bool>.Success();
        //}

        //public async Task<MethodResult<bool>> GetTipExecute(HashSet<int> TipChannels, string tipTypes)
        //{
        //    // 0 1 2 3 4 5 6 7
        //    var tipCoordinate = GetCoordinate(tipTypes);
        //    float tipCoordinateY = GetCoordinate(tipTypes).Y;
        //    float tipCoordinateX = GetCoordinate(tipTypes).X;
        //    var y = tipCoordinateY;
        //    var x = tipCoordinateX;
        //    /*  */
        //    int count = 0;
        //    HashSet<int> channelsY = new();
        //    HashSet<int> channelsZ = new();
        //    HashSet<int> channelsG = new();
        //    HashSet<int> allChannelZ = new();
        //    HashSet<int> allChannelY = new();
        //    foreach (int channel in TipChannels)
        //    {
        //        if (channel < 0 || channel >= AppSession.Instance[0].CanContext.LiquidCanIdG.Count)
        //        {
        //            return MethodResult<bool>.Fail($"通道 {channel} 不存在");
        //        }
        //        channelsY.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[channel]);
        //        channelsZ.Add(AppSession.Instance[0].CanContext.LiquidCanIdZ[channel]);
        //        channelsG.Add(AppSession.Instance[0].CanContext.LiquidCanIdG[channel]);
        //    }
        //    /* 移动Z到安全高度 */
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
        //    {
        //        allChannelZ.Add(channel);
        //    }
        //    foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdY)
        //    {
        //        allChannelY.Add(channel);
        //    }
        //    var isSuccess = liquidDevice.ZAxis(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //    if (!isSuccess.IsSuccessful)
        //    {
        //        return MethodResult<bool>.Fail("Z 移动错误");
        //    }

        //    foreach (var channely in channelsY)
        //    {
        //        float xoffset;
        //        float yoffset;
        //        MethodResult<bool> isGetTip;
        //        GetSubAreaXYFromPoint(tipTypes, TipPoint[tipTypes], out xoffset, out yoffset);
        //        //tipCoordinate.X = tipCoordinate.X + xoffset;
        //        tipCoordinateX = x + xoffset;
        //        /* 移动X到目标位置 */
        //        isSuccess = collisionAvoidanceManager.CheckCollisionRisk(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinateX, liquidDevice.XAxis, gripperDevice.XAxis);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("X 移动错误");
        //        }
        //        /* 移动Y到目标位置 目前默认从第一个开始取 */
        //        //tipCoordinate.Y = tipCoordinate.Y + yoffset;
        //        tipCoordinateY = y + yoffset;

        //        var offsetId = channely - AppSession.Instance[0].CanContext.LiquidCanIdY[0];
        //        //isSuccess = liquidDevice.YAxis(allChannelY, tipCoordinate.Y - AppSession.Instance[0].CanContext.LiquidTipOffset * offsetId, (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
        //        isSuccess = liquidDevice.YAxis(allChannelY, GetYCoordinate(tipCoordinateY, offsetId), (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Y 移动错误");
        //        }
        //        Thread.Sleep(100);
        //        HashSet<int> channelz = new();
        //        channelz.Add(channelsZ.ToList()[count]);
        //        isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        isSuccess = liquidDevice.GetTipZAxis(channelz, (float)tipCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        Thread.Sleep(200);
        //        isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }

        //        while (true)
        //        {
        //            if ((liquidDevice.TipState(channelsG.ToList()[count])).IsSuccessful)
        //            {
        //                break;
        //            }
        //            TipPoint[tipTypes]++;
        //            GetSubAreaXYFromPoint(tipTypes, TipPoint[tipTypes], out xoffset, out yoffset);

        //            if (!(tipCoordinateX == x + xoffset))
        //            {
        //                tipCoordinateX = x + xoffset;
        //                /* 移动X到目标位置 */
        //                isSuccess = collisionAvoidanceManager.CheckCollisionRisk(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, tipCoordinateX, liquidDevice.XAxis, gripperDevice.XAxis);
        //                if (!isSuccess.IsSuccessful)
        //                {
        //                    return MethodResult<bool>.Fail("X 移动错误");
        //                }
        //            }
        //            tipCoordinateY = y + yoffset;
        //            isSuccess = liquidDevice.YAxis(allChannelY, GetYCoordinate(tipCoordinateY, offsetId), (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
        //            if (!isSuccess.IsSuccessful)
        //            {
        //                return MethodResult<bool>.Fail("Y 移动错误");
        //            }
        //            isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z2, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //            if (!isSuccess.IsSuccessful)
        //            {
        //                return MethodResult<bool>.Fail("Z 移动错误");
        //            }
        //            //todo Move Z3
        //            isSuccess = liquidDevice.GetTipZAxis(channelz, (float)tipCoordinate.Z3, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //            if (!isSuccess.IsSuccessful)
        //            {
        //                return MethodResult<bool>.Fail("Z 移动错误");
        //            }
        //            Thread.Sleep(200);
        //            isSuccess = liquidDevice.ZAxis(channelz, (float)tipCoordinate.Z1, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //            if (!isSuccess.IsSuccessful)
        //            {
        //                return MethodResult<bool>.Fail("Z 移动错误");
        //            }

        //            isGetTip = liquidDevice.TipState(channelsG.ToList()[count]);
        //            if (isGetTip.IsSuccessful)
        //            {
        //                break;
        //            }
        //        }
        //        isSuccess = liquidDevice.ZAxis(channelz, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
        //        if (!isSuccess.IsSuccessful)
        //        {
        //            return MethodResult<bool>.Fail("Z 移动错误");
        //        }
        //        //tipCoordinate.Y = y;
        //        TipPoint[tipTypes]++;
        //        count++;
        //    }

        //    return MethodResult<bool>.Success();
        //}
        /// <summary>
        /// 混匀执行
        /// </summary>
        /// <param name="labWare">实验器皿</param>
        /// <param name="liquidClass">液体类别</param>
        /// <param name="TipChannels">吸头通道</param>
        /// <param name="volumes">体积</param>
        /// <param name="volume">体积</param>
        /// <param name="selectWell">选择孔位</param>
        /// <param name="wellOffset">孔位偏移量</param>
        /// <param name="inputMode">输入模式</param>
        /// <param name="mixCount">混匀数量</param>
        public Task<MethodResult<bool>> MixExecute(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode, int mixCount)
        {
            //TODO:润洗实现
            throw new NotImplementedException();
        }
        /// <summary>
        /// 移动机械臂执行
        /// </summary>
        /// <param name="labWare">实验器皿</param>
        private async Task<MethodResult<bool>> MoveArmExecuteCore(string labWare)
        {
            var coordinate = GetCoordinate(labWare);
            HashSet<int> allChannelZ = new();
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
            {
                allChannelZ.Add(channel);
            }
            var isSuccess = ZAxisWithSafeRetract(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }
            isSuccess = collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, coordinate.X, liquidDevice.XAxis, gripperDevice.XAxis);
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("X 移动错误");
            }
            return MethodResult<bool>.Success();
        }
        /// <summary>
        /// 气体吹气移动机械臂执行
        /// </summary>
        private async Task<MethodResult<bool>> AirBlowMoveArmExecuteCore()
        {
            HashSet<int> allChannelZ = new();
            foreach (var channel in AppSession.Instance[0].CanContext.LiquidCanIdZ)
            {
                allChannelZ.Add(channel);
            }
            var isSuccess = ZAxisWithSafeRetract(allChannelZ, AppSession.Instance[0].CanContext.LiquidZSafe, (short)AppSession.Instance[0].CanContext.LiquidZSpeed);
            if (isSuccess.Code == MotionErrorCodes.RetractedToSafeHeight)
            {
                /* 未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤 */
                return isSuccess;
            }
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("Z 移动错误" + $",{isSuccess.Msg}", isSuccess.Code);
            }
            isSuccess = collisionAvoidanceManager.CheckCollisionRiskWithRetry(liquidDevice, gripperDevice, Model.Enums.ArmType.Liquid, 707.4f, liquidDevice.XAxis, gripperDevice.XAxis);
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("X 移动错误");
            }
            return MethodResult<bool>.Success();
        }
        /// <summary>
        /// 液体服务初始化
        /// </summary>
        public async Task<MethodResult<bool>> LiquidServiceInit()
        {
            var isSuccess = collisionAvoidanceManager.ExecuteInitialization(ArmType.Liquid, liquidDevice.LiquidInit);
            if (!isSuccess.IsSuccessful)
            {
                return MethodResult<bool>.Fail("初始化失败");
            }
            return MethodResult<bool>.Success();
        }

        /// <summary>
        /// 初始化设备执行
        /// </summary>
        public Task<MethodResult<bool>> InitDeviceExecute()
            => collisionAvoidanceManager.ExecuteInitializationAsync(new[] { ArmType.Liquid, ArmType.Gripper }, InitDeviceExecuteCore);

        private async Task<MethodResult<bool>> InitDeviceExecuteCore()
        {
            var startResult = SwitchInitStart(true);
            if (!startResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"初始化启动失败:{startResult.Msg}");
            }

            return await WaitInitComplete();
        }
        #endregion

        #region 辅助函数
        /// <summary>
        /// 切换初始化启动
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        private MethodResult<bool> SwitchInitStart(bool isOpen)
        {
            if (liquidDevice is not AE.MatX.HardWare.PlcDevice.LiquidDevice plcLiquidDevice)
            {
                return MethodResult<bool>.Fail("当前移液设备不支持PLC初始化");
            }

            return plcLiquidDevice.PlcServer.SiemensPlCS7.Send(InitStartAddress, isOpen);
        }

        /// <summary>
        /// 等待初始化完成
        /// </summary>
        private async Task<MethodResult<bool>> WaitInitComplete()
        {
            if (liquidDevice is not AE.MatX.HardWare.PlcDevice.LiquidDevice plcLiquidDevice)
            {
                return MethodResult<bool>.Fail("当前移液设备不支持PLC初始化");
            }

            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < InitTimeoutMs)
            {
                var readResult = plcLiquidDevice.PlcServer.SiemensPlCS7.ReadBool(InitCompleteAddress);
                if (!readResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"读取初始化完成标志失败:{readResult.Msg}");
                }

                if (readResult.Data)
                {
                    return MethodResult<bool>.Success();
                }

                await Task.Delay(InitPollingIntervalMs);
            }

            return MethodResult<bool>.Fail("初始化超时");
        }

        /// <summary>
        /// 获取坐标
        /// </summary>
        /// <param name="subAreaName">子项区域名称</param>
        private PipettingCoordinateEntity GetCoordinate(string subAreaName)
        {
            var session = AppSession.Instance[0];
            var coordinate = session.WorkTableLayout.ResolveCoordinate(subAreaName,
                session.LiquidContext.SubAreas, session.LiquidContext.Coordinates);
            var context = session.CanContext;
            if (!float.IsFinite(context.LiquidMaxXAxis) || context.LiquidMaxXAxis <= 0
                || !float.IsFinite(context.LiquidMaxYAxis) || context.LiquidMaxYAxis <= 0)
                throw new InvalidOperationException("移液XY最大行程配置无效，禁止定位");
            if (coordinate.X > context.LiquidMaxXAxis || coordinate.Y > context.LiquidMaxYAxis)
                throw new InvalidOperationException($"区域 {subAreaName} 的布局坐标超出移液XY最大行程");
            return coordinate;
        }
        /// <summary>
        /// 获取子项区域平面坐标来源点
        /// </summary>
        /// <param name="subAreaName">子项区域名称</param>
        /// <param name="point">点</param>
        /// <param name="xOffset">横向偏移量</param>
        /// <param name="yOffset">纵向偏移量</param>
        private void GetSubAreaXYFromPoint(string subAreaName, int point, out float xOffset, out float yOffset)
        {
            var areaName = AppSession.Instance[0].WorkTableLayout.ResolveAreaName(subAreaName);
            SubAreasEntity areasEntity = AppSession.Instance[0].LiquidContext.SubAreas.FirstOrDefault(info => info.SubAreaName == areaName);
            if (areasEntity != null)
            {
                SubAreaParameterEntity subAreaParameter = AppSession.Instance[0].LiquidContext.SubAreaParameters.FirstOrDefault(info => info.SubAreaId == areasEntity.SubAreaId);
                if (subAreaParameter != null)
                {
                    if (subAreaParameter.RowsCount <= 0 || subAreaParameter.ColumnCount <= 0)
                        throw new InvalidOperationException($"区域 {areaName} 的行数和列数必须大于0");
                    long totalPoints = (long)subAreaParameter.RowsCount * subAreaParameter.ColumnCount;
                    if (point < 1 || point > totalPoints)
                        throw new ArgumentOutOfRangeException(nameof(point), point, $"区域 {areaName} 的孔号必须在1到{totalPoints}之间");
                    subAreaParameter.GetXYFromPoint(point, out xOffset, out yOffset);
                    if (!float.IsFinite(xOffset) || !float.IsFinite(yOffset))
                        throw new InvalidOperationException($"区域 {areaName} 的孔位偏移无效");
                }
                else
                {

                    throw new Exception("未找到该区域参数信息");
                }
            }
            else
            {
                throw new Exception("未找到该区域信息");
            }
        }
        /// <summary>
        /// 转换体积2位置
        /// </summary>
        /// <param name="volumes">体积</param>
        private IList<float> ConvertVolume2Position(IList<int> volumes)
        {
            IList<float> distance2Go = new List<float>();
            foreach (var vol in volumes)
            {
                float distance = (float)(vol / 1000.0 * 80);
                distance2Go.Add(distance);
            }
            return distance2Go;
        }

        /// <summary>
        /// 获取纵向坐标
        /// </summary>
        /// <param name="coordinate">坐标</param>
        /// <param name="index">索引</param>
        private float GetYCoordinate(float coordinate, int index)
        {
            return coordinate - AppSession.Instance[0].CanContext.LiquidTipOffset * index;
        }

        /// <summary>
        /// 分组连续次数编号
        /// </summary>
        /// <param name="set">设置</param>
        public List<List<int>> GroupConsecutiveNumbers(HashSet<int> set)
        {
            if (set == null || set.Count == 0)
                return new List<List<int>>();

            // 先排序
            var sorted = set.OrderBy(x => x).ToList();
            var result = new List<List<int>>();

            if (sorted.Count == 1)
            {
                result.Add(new List<int> { sorted[0] });
                return result;
            }

            var currentGroup = new List<int> { sorted[0] };

            for (int i = 1; i < sorted.Count; i++)
            {
                // 如果当前数字与前一个数字连续（差值为1），则加入当前组
                if (sorted[i] == sorted[i - 1] + 1)
                {
                    currentGroup.Add(sorted[i]);
                }
                else
                {
                    // 不连续，结束当前组，开始新组
                    result.Add(currentGroup);
                    currentGroup = new List<int> { sorted[i] };
                }
            }

            // 添加最后一个组
            result.Add(currentGroup);

            return result;
        }

        /// <summary>
        /// 通道包含吸头数量
        /// </summary>
        /// <param name="TipGChannels">吸头增益通道</param>
        private int ChannelHaveTipCount(HashSet<int> TipGChannels)
        {
            int count = 0;
            foreach (var channel in TipGChannels)
            {
                var isHaveTip = liquidDevice.TipState(channel);
                if (isHaveTip.IsSuccessful)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Z轴到位容差
        /// </summary>
        private const float ZPositionTolerance = 0.1f;

        /// <summary>
        /// 普通Z轴移动包装：调用方原样调用device.ZAxis，仅到位超时(10001)时复核并回撤未到位轴
        /// </summary>
        private MethodResult<bool> ZAxisWithSafeRetract(HashSet<int> tipIndexList, float position, short velocity)
        {
            collisionAvoidanceManager.ThrowIfBusinessInvalid();
            return ZAxisRetractWhenPositionTimeout(liquidDevice.ZAxis(tipIndexList, position, velocity), tipIndexList, position, velocity);
        }

        /// <summary>
        /// Z轴同步移动包装：调用方原样调用device.ZTogAxis，仅到位超时(10001)时复核并回撤未到位轴
        /// </summary>
        private MethodResult<bool> ZTogAxisWithSafeRetract(HashSet<int> tipIndexList, float position, short velocity)
        {
            collisionAvoidanceManager.ThrowIfBusinessInvalid();
            return ZAxisRetractWhenPositionTimeout(liquidDevice.ZTogAxis(tipIndexList, position, velocity), tipIndexList, position, velocity);
        }

        /// <summary>
        /// 到位超时后仅将真实未到位的Z轴回撤至安全高度，成功返回RetractedToSafeHeight标记
        /// </summary>
        private MethodResult<bool> ZAxisRetractWhenPositionTimeout(MethodResult<bool> result, HashSet<int> tipIndexList, float position, short velocity)
        {
            if (result.IsSuccessful)
            {
                return result;
            }
            /* 非到位超时失败原样返回，不做回撤 */
            if (result.Code != MotionErrorCodes.PositionTimeout)
            {
                return result;
            }
            /* 到位超时后需要复核，待复核轴集合与目标位置必须先有效，否则按非超时失败返回 */
            if (tipIndexList == null || tipIndexList.Count == 0)
            {
                return MethodResult<bool>.Fail("Z轴到位超时(10001)，未指定待复核的Z轴");
            }
            if (!float.IsFinite(position))
            {
                return MethodResult<bool>.Fail($"Z轴到位超时(10001)，目标位置无效:{position}");
            }
            /* 复核原请求各Z的实际位置，只处理真实未到位的轴 */
            List<int> notReached = new();
            foreach (var canId in tipIndexList)
            {
                var positionResult = liquidDevice.GetZAxis(canId);
                if (!positionResult.IsSuccessful || positionResult.Data == null || !positionResult.Data.TryGetValue(canId, out float currentPosition) || !float.IsFinite(currentPosition))
                {
                    /* 读失败/缺字典key/非有限反馈一律失败，不得当作未到位后继续自动回撤 */
                    return MethodResult<bool>.Fail($"Z轴到位超时，读取{canId}当前位置失败,{positionResult.Msg}");
                }
                if (Math.Abs(currentPosition - position) >= ZPositionTolerance)
                {
                    notReached.Add(canId);
                }
            }
            if (notReached.Count == 0)
            {
                /* 复核后实际已全部到位，按正常成功处理，不跳过后续步骤 */
                return MethodResult<bool>.Success(true, "Z轴到位超时，复核位置已到位");
            }
            if (!AppSession.Instance[0].CanContext.HasLiquidZSafe || !float.IsFinite(AppSession.Instance[0].CanContext.LiquidZSafe))
            {
                return MethodResult<bool>.Fail("未配置移液Z轴安全高度，无法回撤");
            }
            float safeHeight = AppSession.Instance[0].CanContext.LiquidZSafe;
            foreach (var canId in notReached)
            {
                /* 回撤直接调用底层ZAxis，不再经过包装，避免递归恢复 */
                collisionAvoidanceManager.ThrowIfBusinessInvalid();
                var retractResult = liquidDevice.ZAxis(new HashSet<int> { canId }, safeHeight, velocity);
                if (!retractResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"Z轴回撤安全高度失败:{canId},{retractResult.Msg}", retractResult.Code);
                }
            }
            MyLogHelper.Device($"移液Z轴到位超时，未到位轴已回撤至安全高度:{string.Join(",", notReached)}", "Liquid", LoggerTypeEnum.Warning);
            return MethodResult<bool>.Success(true, $"Z轴未到位已回撤至安全高度:{string.Join(",", notReached)}", MotionErrorCodes.RetractedToSafeHeight);
        }

        #endregion

    }
}
