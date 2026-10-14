using AE.MatX.Model;
using AE.MatX.Utility;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.HardWare.CanDevice;
using AE.MatX.Model.Entities.PLC;
using AE.MatX.Common.DeviceHelper;
using AE.MatX.HardwareCommunicate.PLC.Models;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
{
    /*****************************************************************************
    ///类名称:    LiquidDevice
    ///功能描述:  提供液体设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供液体设备的设备控制与状态
    /// </summary>
    public class LiquidDevice : ILiquidDevice, IPlcDevice, IMultipleInstance
    {
        /// <summary>
        /// 获取或设置可编程控制器服务器
        /// </summary>
        public PlcServer PlcServer { get; set; }
        /// <summary>
        /// 保存设备标识
        /// </summary>
        public int deviceId;
        /// <summary>
        /// 初始化液体设备的新实例
        /// </summary>
        public LiquidDevice()
        {
            var deviceEntities = AppSession.Instance.DeviceContext.PlcDeviceList.Where(d => d.Type == DeviceType.Liquid).ToList();
            if (deviceEntities.Any())
            {
                deviceId = deviceEntities[0].Id;
            }
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            // 轴行程限制
            MaxXAxis = AppSession.Instance[0].CanContext.LiquidMaxXAxis;
            MaxYAxis = AppSession.Instance[0].CanContext.LiquidMaxYAxis;
            MaxZAxis = AppSession.Instance[0].CanContext.LiquidMaxZAxis;
            MaxGAxis = AppSession.Instance[0].CanContext.LiquidMaxGAxis;

            // 轴速度限制
            MaxXSpeed = (short)AppSession.Instance[0].CanContext.LiquidMaxXSpeed;
            MaxYSpeed = (short)AppSession.Instance[0].CanContext.LiquidMaxYSpeed;
            MaxZSpeed = (short)AppSession.Instance[0].CanContext.LiquidMaxZSpeed;
            MaxGSpeed = (short)AppSession.Instance[0].CanContext.LiquidMaxGSpeed;

            // 初始化
            YAxisCan = new IMotorBase[AppSession.Instance[0].CanContext.LiquidCanIdY.Count];
            for (int i = 0; i < YAxisCan.Length; i++)
            {
                YAxisCan[i] = new MotorBase(AppSession.Instance[0].CanContext.LiquidCanIdY[i]);
            }
            ZAxisCan = new IMotorBase[AppSession.Instance[0].CanContext.LiquidCanIdZ.Count];
            for (int i = 0; i < ZAxisCan.Length; i++)
            {
                ZAxisCan[i] = new MotorBase(AppSession.Instance[0].CanContext.LiquidCanIdZ[i]);
            }
            GAxisCan = new IMotorBase[AppSession.Instance[0].CanContext.LiquidCanIdG.Count];
            for (int i = 0; i < GAxisCan.Length; i++)
            {
                GAxisCan[i] = new MotorBase(AppSession.Instance[0].CanContext.LiquidCanIdG[i]);
            }
            XAxisCan = new LineMotorBase(AppSession.Instance[0].CanContext.LiquidCanIdX);
            CanService.Init();
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SetPlcInstance(InstanceNumber.Instance1);
        }

        #region 属性

        /// <summary>
        /// 获取或设置最大横向轴
        /// </summary>
        public float MaxXAxis { get; }
        /// <summary>
        /// 获取或设置最大纵向轴
        /// </summary>
        public float MaxYAxis { get; }
        /// <summary>
        /// 获取或设置最大垂直方向轴
        /// </summary>
        public float MaxZAxis { get; }
        /// <summary>
        /// 获取或设置最大增益轴
        /// </summary>
        public float MaxGAxis { get; }
        /// <summary>
        /// 获取或设置最大横向速度
        /// </summary>
        public short MaxXSpeed { get; }
        /// <summary>
        /// 获取或设置最大纵向速度
        /// </summary>
        public short MaxYSpeed { get; }
        /// <summary>
        /// 获取或设置最大垂直方向速度
        /// </summary>
        public short MaxZSpeed { get; }
        /// <summary>
        /// 获取或设置最大增益速度
        /// </summary>
        public short MaxGSpeed { get; }
        /// <summary>
        /// 获取或设置横向轴总线
        /// </summary>
        public ILineMotorBase XAxisCan { get; }
        /// <summary>
        /// 获取或设置纵向轴总线
        /// </summary>
        public IMotorBase[] YAxisCan { get; }
        /// <summary>
        /// 获取或设置垂直方向轴总线
        /// </summary>
        public IMotorBase[] ZAxisCan { get; }
        /// <summary>
        /// 获取或设置增益轴总线
        /// </summary>
        public IMotorBase[] GAxisCan { get; }

        /// <summary>
        /// 保存纵向轴位置
        /// </summary>
        private Dictionary<int, float>? yAxisPosition;
        /// <summary>
        /// 保存横向轴位置
        /// </summary>
        private float? xAxisPosition = null;
        /// <summary>
        /// 保存垂直方向轴位置
        /// </summary>
        private Dictionary<int, float>? zAxisPosition = null;
        /// <summary>
        /// 保存增益轴位置
        /// </summary>
        private Dictionary<int, float>? gAxisPosition = null;
        /// <summary>
        /// 获取或设置是否多个实例
        /// </summary>
        public bool IsMultipleInstance { get; private set; }
        #endregion

        #region 主要方法

        /// <summary>
        /// 切换实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public bool SwitchInstance(InstanceNumber instanceNumber)
        {
            SetPlcInstance(instanceNumber);
            IsMultipleInstance = true;
            ReleaseAction();
            return true;
        }

        /// <summary>
        /// 释放动作
        /// </summary>
        public void ReleaseAction()
        {
            try
            {
                DelegateCenter.SwitchInstanceFunc -= SwitchInstance;
            }
            catch (Exception e)
            {

            }
        }
        /// <summary>
        /// 设置可编程控制器实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public void SetPlcInstance(InstanceNumber instanceNumber)
        {
            PlcServer = PlcServer.GetInstance(instanceNumber);
            if (XAxisCan is IPlcDevice xAxis)
            {
                xAxis.SetPlcInstance(instanceNumber);
            }

            foreach (var motor in YAxisCan)
            {
                if (motor is IPlcDevice plcDevice)
                {
                    plcDevice.SetPlcInstance(instanceNumber);
                }
            }
            foreach (var motor in ZAxisCan)
            {
                if (motor is IPlcDevice plcDevice)
                {
                    plcDevice.SetPlcInstance(instanceNumber);
                }
            }
            foreach (var motor in GAxisCan)
            {
                if (motor is IPlcDevice plcDevice)
                {
                    plcDevice.SetPlcInstance(instanceNumber);
                }
            }
        }
        /// <summary>
        /// 横向轴
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> XAxis(float position, short velocity)
        {
            try
            {
                if (MaxXAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxXSpeed < velocity)
                {
                    velocity = MaxXSpeed;
                }
                MethodResult<bool> motor = XAxisCan.LiquidMoveMotor(position, velocity);
                return motor;
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }
        /// <summary>
        /// 纵向切换轴
        /// </summary>
        /// <param name="tipIndexList">吸头索引列表</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> YTogAxis(HashSet<int> tipIndexList, float position, short velocity)
        {
            if (MaxYAxis < position)
            {
                return MethodResult<bool>.Fail($"移动失败，超出安全高度");
            }
            MethodResult<bool> result= YAxisCan[0].YMoveMotor(position, velocity);
            if(!result.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"Y同步移动失败: {result.Msg}", result.Code);
            }
            return MethodResult<bool>.Success(true);
        }
        /// <summary>
        /// 垂直方向切换轴
        /// </summary>
        /// <param name="tipIndexList">吸头索引列表</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> ZTogAxis(HashSet<int> tipIndexList, float position, short velocity)
        {
            if (tipIndexList == null || tipIndexList.Count == 0)
            {
                return MethodResult<bool>.Fail("Z同步移动失败，未指定枪头");
            }

            var motors = new List<IMotorBase>();
            foreach (var tipIndex in tipIndexList)
            {
                var motor = ZAxisCan.FirstOrDefault(item => item.MotorId == tipIndex);
                if (motor == null)
                {
                    return MethodResult<bool>.Fail($"Z同步移动失败，未找到Z轴电机{tipIndex}");
                }

                motors.Add(motor);
            }

            if (MaxZAxis < position)
            {
                return MethodResult<bool>.Fail($"移动失败，超出安全高度");
            }

            MethodResult<bool> result = ZAxisCan[0].ZMoveMotor(position, velocity);
            if (!result.IsSuccessful && result.Code != MotionErrorCodes.PositionTimeout)
            {
                return MethodResult<bool>.Fail(result.Msg, result.Code);
            }

            var verifyResult = VerifyZAxisPositions(motors, position);
            if (result.IsSuccessful)
            {
                return verifyResult;
            }

            if (!verifyResult.IsSuccessful && verifyResult.Code != MotionErrorCodes.PositionTimeout)
            {
                return MethodResult<bool>.Fail($"{result.Msg}; {verifyResult.Msg}", verifyResult.Code);
            }

            return verifyResult.IsSuccessful
                ? MethodResult<bool>.Fail(result.Msg, MotionErrorCodes.PositionTimeout)
                : MethodResult<bool>.Fail($"{result.Msg}; {verifyResult.Msg}", MotionErrorCodes.PositionTimeout);
        }

        /// <summary>
        /// 验证垂直方向轴位置
        /// </summary>
        /// <param name="motors">电机</param>
        /// <param name="position">位置</param>
        private MethodResult<bool> VerifyZAxisPositions(List<IMotorBase> motors, float position)
        {
            var timeoutMessages = new List<string>();
            foreach (var motor in motors)
            {
                var positionResult = motor.GetMotorPosition();
                if (!positionResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{motor.MotorId}位置读取失败: {positionResult.Msg}");
                }

                if (float.IsNaN(positionResult.Data) || float.IsInfinity(positionResult.Data))
                {
                    return MethodResult<bool>.Fail($"{motor.MotorId}位置反馈无效: {positionResult.Data}");
                }

                if (Math.Abs(positionResult.Data - position) >= PositionTolerance)
                {
                    timeoutMessages.Add($"{motor.MotorId}未到位，目标: {position}，实际: {positionResult.Data}");
                }
            }

            if (timeoutMessages.Count > 0)
            {
                return MethodResult<bool>.Fail(string.Join("; ", timeoutMessages), MotionErrorCodes.PositionTimeout);
            }

            return MethodResult<bool>.Success(true);
        }
        /// <summary>
        /// 纵向轴
        /// </summary>
        /// <param name="tipIndexList">吸头索引列表</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> YAxis(HashSet<int> tipIndexList, float position, short velocity)
        {
            try
            {
                if (MaxYAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }               
                if (yAxisPosition == null)
                {
                    MethodResult<Dictionary<int, float>> methodResult = GetYAxis();
                    if (methodResult.IsSuccessful)
                    {
                        yAxisPosition = methodResult.Data;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"移动失败，Y轴位置不明确:{methodResult.Msg}");
                    }
                }
                //if (YAxisCan.Length == tipIndexList.Count)
                //{
                //    MethodResult<bool> axis = AllYAxis(position, velocity);
                //    if (axis.IsSuccessful)
                //    {
                //        foreach (var k in yAxisPosition.Keys)
                //        {
                //            yAxisPosition[k] = GetDeviation("Y", k) + position;
                //        }
                //    }
                //    return axis;
                //}
                Dictionary<int, float> deviationDictionary = new Dictionary<int, float>();
                foreach (var canId in tipIndexList)
                {
                    deviationDictionary.Add(canId, GetDeviation("Y", canId) + position);
                    if (deviationDictionary[canId] > MaxYAxis)
                    {
                        return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                    }
                }
                var yPositions = yAxisPosition.ToDictionary();
                float yp = float.MaxValue;
                foreach (var key in yPositions.Keys.OrderByDescending(k => k).ToList())
                {
                    if (tipIndexList.Contains(key))
                    {
                        yPositions[key] = deviationDictionary[key];
                    }
                    if (yPositions[key] > yp)
                    {
                        return MethodResult<bool>.Fail($"移动失败，Y轴位置错误");
                    }
                    yp = yPositions[key];
                }
                float gap = 0;
                foreach (var index in tipIndexList)
                {
                    float abs = Math.Abs(deviationDictionary[index] - yAxisPosition[index]);
                    if (gap < abs)
                    {
                        gap = abs;
                    }
                }
                var speed = gap / velocity;
                /*
                 * 如果y轴1号枪头的目标位置小于当前位置，则从Y轴1号枪头开始移动，否则从Y轴8号枪头开始移动，
                 * 避免Y轴位置错误导致移动失败
                 */

                if (yAxisPosition.ContainsKey(YAxisCan[0].MotorId))
                {
                    if (yAxisPosition[YAxisCan[0].MotorId] > yPositions[YAxisCan[0].MotorId])
                    {
                        var options = new ParallelOptions { MaxDegreeOfParallelism = YAxisCan.Length };
                        Parallel.ForEach(YAxisCan, options, yAxis =>
                        {
                            int? indexY = tipIndexList.FirstOrDefault(index => index == yAxis.MotorId);
                            if (indexY is > 0)
                            {
                                MethodResult<bool> result = yAxis.MoveMotor(deviationDictionary[yAxis.MotorId], velocity);
                                if (!result.IsSuccessful)
                                {
                                    throw new Exception($"{yAxis.MotorId}移动失败");
                                }
                                lock (yAxisPosition)
                                {
                                    if (yAxisPosition.ContainsKey(yAxis.MotorId))
                                    {
                                        yAxisPosition[yAxis.MotorId] = deviationDictionary[yAxis.MotorId];
                                    }
                                }
                            }
                        });
                    }
                    else
                    {
                        var reversed = YAxisCan.Reverse().ToArray();
                        var options = new ParallelOptions { MaxDegreeOfParallelism = reversed.Length };

                        Parallel.ForEach(reversed, options, yAxis =>
                        {

                            int? indexY = tipIndexList.FirstOrDefault(index => index == yAxis.MotorId);
                            if (indexY is > 0)
                            {
                                MethodResult<bool> result = yAxis.MoveMotor(deviationDictionary[yAxis.MotorId], velocity);
                                if (!result.IsSuccessful)
                                {
                                    throw new Exception($"{yAxis.MotorId}移动失败");
                                }

                                lock (yAxisPosition)
                                {
                                    if (yAxisPosition.ContainsKey(yAxis.MotorId))
                                    {
                                        yAxisPosition[yAxis.MotorId] = deviationDictionary[yAxis.MotorId];
                                    }
                                }
                            }
                        });
                    }
                }
                else
                {
                    return MethodResult<bool>.Fail($"移动失败，无法判断1号枪头位置");
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取吸头垂直方向轴
        /// </summary>
        /// <param name="tipIndexList">吸头索引列表</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> GetTipZAxis(HashSet<int> tipIndexList, float position, short velocity)
        {
            try
            {
                if (MaxZAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxZSpeed < velocity)
                {
                    velocity = MaxZSpeed;
                }
                if (zAxisPosition == null)
                {
                    MethodResult<Dictionary<int, float>> result = GetZAxis();
                    if (result.IsSuccessful)
                    {
                        zAxisPosition = result.Data;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"Z获取位置失败:{result.Msg}");
                    }
                }
                Dictionary<int, float> deviationDictionary = new Dictionary<int, float>();
                foreach (var canId in tipIndexList)
                {
                    deviationDictionary.Add(canId, GetDeviation("Z", canId) + position);
                    if (deviationDictionary[canId] > MaxZAxis)
                    {
                        return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                    }
                }
                float gap = 0;
                foreach (var index in tipIndexList)
                {
                    float abs = Math.Abs(deviationDictionary[index] - zAxisPosition[index]);
                    if (gap < abs)
                    {
                        gap = abs;
                    }
                }
                var speed = gap / velocity;
                foreach (var tipIndex in tipIndexList)
                {
                    var firstOrDefault = ZAxisCan.FirstOrDefault(y => y.MotorId == tipIndex);
                    if (firstOrDefault != null)
                    {
                        MethodResult<bool> result = firstOrDefault.GetTipMoveMotor(deviationDictionary[tipIndex], velocity);
                        if (!result.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail($"{firstOrDefault.MotorId}移动失败");
                        }
                        if (zAxisPosition.ContainsKey(tipIndex))
                        {
                            zAxisPosition[tipIndex] = deviationDictionary[tipIndex];
                        }
                    }
                }
                Thread.Sleep((int)(speed * 1000));
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 释放吸头执行
        /// </summary>
        public MethodResult<bool> DropTipExecute()
        {
            try
            {
                var param = PlcServer.GetModbusParamsByDevice(deviceId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.DropTip.ToString(), 1, deviceId);
                    if (!@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                    DateTime starTime = DateTime.Now;
                    while (starTime < starTime.AddMilliseconds(40000))
                    {
                        Thread.Sleep(500);
                        MethodResult<short> returnZerorResult = PlcServer.GetParams<short>(param, ModbusParam.DropTip.ToString(), deviceId);
                        if (returnZerorResult.IsSuccessful)
                        {
                            if (returnZerorResult.Data == 0)
                            {
                                return MethodResult<bool>.Success(true);
                            }
                        }
                        else
                        {
                            return MethodResult<bool>.Fail(returnZerorResult.Msg);
                        }
                    }
                    return MethodResult<bool>.Fail("移液机械臂初始化超时");
                }
                return MethodResult<bool>.Fail("设备参数未找到");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }

        }

        /// <summary>
        /// 保存位置容差
        /// </summary>
        private const float PositionTolerance = 0.1f;

        /// <summary>
        /// 保存锁定对象
        /// </summary>
        private readonly object lockObject = new object();
        /// <summary>
        /// 垂直方向轴
        /// </summary>
        /// <param name="tipIndexList">吸头索引列表</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> ZAxis(HashSet<int> tipIndexList, float position, short velocity)
        {
            try
            {
                if (MaxZAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxZSpeed < velocity)
                {
                    velocity = MaxZSpeed;
                }
                if (tipIndexList == null || tipIndexList.Count == 0)
                {
                    return MethodResult<bool>.Fail("Z轴移动失败，未指定枪头");
                }

                var motors = new List<IMotorBase>();
                foreach (var tipIndex in tipIndexList)
                {
                    var motor = ZAxisCan.FirstOrDefault(item => item.MotorId == tipIndex);
                    if (motor == null)
                    {
                        return MethodResult<bool>.Fail($"Z轴移动失败，未找到Z轴电机{tipIndex}");
                    }

                    motors.Add(motor);
                }

                var results = new MethodResult<bool>[motors.Count];
              
                lock (lockObject)
                {
                    var options = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, motors.Count) };
                    Parallel.For(0, motors.Count, options, index =>
                    {
                        results[index] = motors[index].MoveMotor(position, velocity);
                    });
                }

                var timeoutAxes = new List<int>();
                for (var index = 0; index < motors.Count; index++)
                {
                    var result = results[index];
                    if (result.IsSuccessful)
                    {
                        continue;
                    }

                    if (result.Code != MotionErrorCodes.PositionTimeout)
                    {
                        return MethodResult<bool>.Fail($"{motors[index].MotorId}移动失败: {result.Msg}", result.Code);
                    }

                    timeoutAxes.Add(motors[index].MotorId);
                }

                if (timeoutAxes.Count > 0)
                {
                    return MethodResult<bool>.Fail($"Z轴移动超时，未到位轴: {string.Join(",", timeoutAxes)}", MotionErrorCodes.PositionTimeout);
                }

                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 增益轴
        /// </summary>
        /// <param name="tipIndexList">吸头索引列表</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> GAxis(HashSet<int> tipIndexList, float position, short velocity)
        {
            try
            {
                if (MaxGAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxGSpeed < velocity)
                {
                    velocity = MaxGSpeed;
                }
                Dictionary<int, float> deviationDictionary = new Dictionary<int, float>();
                foreach (var canId in tipIndexList)
                {
                    deviationDictionary.Add(canId, GetDeviation("G", canId) + position);
                    if (deviationDictionary[canId] > MaxGAxis)
                    {
                        return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                    }
                }
                if (gAxisPosition == null)
                {
                    MethodResult<Dictionary<int, float>> result = GetGAxis();
                    if (result.IsSuccessful)
                    {
                        gAxisPosition = result.Data;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"G获取位置失败:{result.Msg}");
                    }
                }
                float gap = 0;
                foreach (var index in tipIndexList)
                {
                    float abs = Math.Abs(deviationDictionary[index] - gAxisPosition[index]);
                    if (gap < abs)
                    {
                        gap = abs;
                    }
                }
                var speed = gap / velocity;
                foreach (var tipIndex in tipIndexList)
                {
                    var firstOrDefault = GAxisCan.FirstOrDefault(y => y.MotorId == tipIndex);
                    if (firstOrDefault != null)
                    {
                        MethodResult<bool> result = firstOrDefault.MoveMotor(deviationDictionary[tipIndex], velocity);
                        if (!result.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail($"{firstOrDefault.MotorId}移动失败");
                        }

                        if (gAxisPosition.ContainsKey(tipIndex))
                        {
                            gAxisPosition[tipIndex] = deviationDictionary[tipIndex];
                        }
                    }
                }
                Thread.Sleep((int)(speed * 1000));
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取横向轴
        /// </summary>
        public MethodResult<float> GetXAxis()
        {
            try
            {
                MethodResult<float> result = XAxisCan.GetMotorPosition();
                return result;
            }
            catch (Exception e)
            {
                return MethodResult<float>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取纵向轴
        /// </summary>
        public MethodResult<Dictionary<int, float>> GetYAxis()
        {
            try
            {
                Dictionary<int, float> data = new();
                foreach (var axis in YAxisCan)
                {
                    var result = axis.GetMotorPosition();
                    if (result.IsSuccessful)
                    {
                        data.Add(axis.MotorId, result.Data);
                    }
                    else
                    {
                        return MethodResult<Dictionary<int, float>>.Fail(result.Msg);
                    }
                }
                return MethodResult<Dictionary<int, float>>.Success(data);
            }
            catch (Exception e)
            {
                return MethodResult<Dictionary<int, float>>.Fail($"{e}");
            }

        }

        /// <summary>
        /// 获取垂直方向轴
        /// </summary>
        public MethodResult<Dictionary<int, float>> GetZAxis()
        {
            try
            {
                Dictionary<int, float> data = new();
                foreach (var axis in ZAxisCan)
                {
                    var result = axis.GetMotorPosition();
                    if (result.IsSuccessful)
                    {
                        data.Add(axis.MotorId, result.Data);
                    }
                    else
                    {
                        return MethodResult<Dictionary<int, float>>.Fail(result.Msg);
                    }
                }
                return MethodResult<Dictionary<int, float>>.Success(data);
            }
            catch (Exception e)
            {
                return MethodResult<Dictionary<int, float>>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取增益轴
        /// </summary>
        public MethodResult<Dictionary<int, float>> GetGAxis()
        {

            const int maxRetries = 3;
            const int retryDelayMs = 50;

            Dictionary<int, float> data = new Dictionary<int, float>();
            List<Exception> errors = new List<Exception>();

            foreach (var axis in GAxisCan)
            {
                int retryCount = 0;
                bool success = false;

                while (retryCount < maxRetries && !success)
                {
                    try
                    {
                        var result = axis.GetMotorPosition();
                        if (result.IsSuccessful)
                        {
                            data.Add(axis.MotorId, result.Data);
                            success = true;
                        }
                        else if (retryCount < maxRetries - 1)
                        {
                            Thread.Sleep(retryDelayMs);
                        }
                    }
                    catch (Exception e)
                    {
                        if (retryCount == maxRetries - 1)
                        {
                            errors.Add(new Exception($"Failed to read axis {axis.MotorId} after {maxRetries} attempts", e));
                        }
                        Thread.Sleep(retryDelayMs);
                    }

                    retryCount++;
                }
            }

            if (errors.Count > 0)
            {
                var combinedError = new AggregateException("Failed to read some axes", errors);
                return MethodResult<Dictionary<int, float>>.Success(data, combinedError.Message);
            }

            return MethodResult<Dictionary<int, float>>.Success(data);
        }

        /// <summary>
        /// 获取纵向轴
        /// </summary>
        /// <param name="canId">总线标识</param>
        public MethodResult<Dictionary<int, float>> GetYAxis(int canId)
        {
            try
            {
                Dictionary<int, float> data = new();
                foreach (var axis in YAxisCan.Where(can => can.MotorId == canId))
                {
                    var result = axis.GetMotorPosition();
                    if (result.IsSuccessful)
                    {
                        data.Add(axis.MotorId, result.Data);
                        break;
                    }
                    else
                    {
                        return MethodResult<Dictionary<int, float>>.Fail(result.Msg);
                    }
                }
                return MethodResult<Dictionary<int, float>>.Success(data);
            }
            catch (Exception e)
            {
                return MethodResult<Dictionary<int, float>>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取垂直方向轴
        /// </summary>
        /// <param name="canId">总线标识</param>
        public MethodResult<Dictionary<int, float>> GetZAxis(int canId)
        {
            try
            {
                Dictionary<int, float> data = new();
                foreach (var axis in ZAxisCan.Where(can => can.MotorId == canId))
                {
                    var result = axis.GetMotorPosition();
                    if (result.IsSuccessful)
                    {
                        data.Add(axis.MotorId, result.Data);
                        break;
                    }
                    else
                    {
                        return MethodResult<Dictionary<int, float>>.Fail(result.Msg);
                    }
                }
                return MethodResult<Dictionary<int, float>>.Success(data);
            }
            catch (Exception e)
            {
                return MethodResult<Dictionary<int, float>>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取增益轴
        /// </summary>
        /// <param name="canId">总线标识</param>
        public MethodResult<Dictionary<int, float>> GetGAxis(int canId)
        {
            try
            {
                Dictionary<int, float> data = new();
                foreach (var axis in GAxisCan.Where(can => can.MotorId == canId))
                {
                    var result = axis.GetMotorPosition();
                    if (result.IsSuccessful)
                    {
                        data.Add(axis.MotorId, result.Data);
                        break;
                    }
                    else
                    {
                        return MethodResult<Dictionary<int, float>>.Fail(result.Msg);
                    }
                }
                return MethodResult<Dictionary<int, float>>.Success(data);
            }
            catch (Exception e)
            {
                return MethodResult<Dictionary<int, float>>.Fail($"{e}");
            }
        }
        /// <summary>
        /// 液体初始化
        /// </summary>
        public MethodResult<bool> LiquidInit()
        {
            try
            {
                MethodResult<bool> result;
                MethodResult<bool> resultHome;
                MethodResult<bool> motor;
                HashSet<int> a = new HashSet<int>();
                foreach (var axis in ZAxisCan)
                {
                    result = axis.SwitchBrake(true);
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}刹车失败;");
                    }
                }
                foreach (var axis in ZAxisCan)
                {
                    result = axis.ReturnZero();
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}恢复原点失败;");
                    }
                    resultHome = axis.IsGoHome();
                    if (!resultHome.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}恢复原点失败;");
                    }
                    a.Add(axis.MotorId);
                    motor = ZAxis(a, 5, 100);
                    a.Remove(axis.MotorId);
                    if (!motor.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"Z轴移动失败:{motor.Msg}");
                    }
                }
                foreach (var axis in GAxisCan)
                {
                    result = axis.ReturnZero();
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}恢复原点失败;");
                    }
                }
                foreach (var axis in GAxisCan)
                {
                    resultHome = axis.IsGoHome();
                    if (!resultHome.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}恢复原点失败;");
                    }
                }
                foreach (var axis in YAxisCan)
                {
                    result = axis.ReturnZero();
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}恢复原点失败;");
                    }
                }
                foreach (var axis in YAxisCan)
                {
                    resultHome = axis.IsGoHome();
                    if (!resultHome.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}恢复原点失败;");
                    }
                }
                
                var motor1 = YAxis(AppSession.Instance[0].CanContext.LiquidCanIdY.ToHashSet(), 120, 200);
                if (!motor1.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"Y轴移动失败:");
                }
                result = XAxisCan.GoHome();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{XAxisCan.MotorId}恢复原点失败;");
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }
        //public MethodResult<bool> LiquidInit()
        //{
        //    try
        //    {
        //        MethodResult<bool> result;
        //        foreach (var axis in ZAxisCan)
        //        {
        //            result = axis.SwitchBrake(true);
        //            if (!result.IsSuccessful)
        //            {
        //                return MethodResult<bool>.Fail($"{axis.MotorId}刹车失败;");
        //            }
        //        }
        //        var param = PlcServer.GetModbusParamsByDevice(deviceId);
        //        if (param.Any())
        //        {
        //            MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Init.ToString(), (short)1, deviceId);
        //            if (!@params.IsSuccessful)
        //            {
        //                return MethodResult<bool>.Fail(@params.Msg);
        //            }
        //            DateTime starTime = DateTime.Now;
        //            while (starTime < starTime.AddMilliseconds(40000))
        //            {
        //                Thread.Sleep(500);
        //                MethodResult<short> returnZerorResult = PlcServer.GetParams<short>(param, ModbusParam.Init.ToString(), deviceId);
        //                if (returnZerorResult.IsSuccessful)
        //                {
        //                    if (returnZerorResult.Data == 0)
        //                    {
        //                        return MethodResult<bool>.Success(true);
        //                    }
        //                }
        //                else
        //                {
        //                    return MethodResult<bool>.Fail(returnZerorResult.Msg);
        //                }
        //            }
        //            return MethodResult<bool>.Fail("移液机械臂初始化超时");
        //        }
        //        return MethodResult<bool>.Fail("设备参数未找到");
        //    }
        //    catch (Exception e)
        //    {
        //        return MethodResult<bool>.Fail($"{e}");
        //    }
        //}
        /// <summary>
        /// 恢复原点
        /// </summary>
        public MethodResult<bool> RestoreOrigin()
        {
            try
            {
                foreach (var axis in YAxisCan)
                {
                    axis.ReturnZero();
                }

                foreach (var axis in ZAxisCan)
                {
                    axis.ReturnZero();
                }
                foreach (var axis in GAxisCan)
                {
                    axis.ReturnZero();
                }
                XAxisCan.ReturnZero();
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 判断是否恢复原点
        /// </summary>
        public MethodResult<bool> IsRestoreOrigin()
        {
            try
            {
                bool isRestoreOrigin = false;
                foreach (var axis in YAxisCan)
                {
                    MethodResult<bool> result = axis.IsReturnZero();
                    if (result.IsSuccessful)
                    {
                        if (!result.Data)
                        {
                            isRestoreOrigin = false;
                            return MethodResult<bool>.Success(isRestoreOrigin);
                        }
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}获取失败");
                    }
                }
                foreach (var axis in ZAxisCan)
                {
                    MethodResult<bool> result = axis.IsReturnZero();
                    if (result.IsSuccessful)
                    {
                        if (!result.Data)
                        {
                            isRestoreOrigin = false;
                            return MethodResult<bool>.Success(isRestoreOrigin);
                        }
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}获取失败");
                    }
                }
                foreach (var axis in GAxisCan)
                {
                    MethodResult<bool> result = axis.IsReturnZero();
                    if (result.IsSuccessful)
                    {
                        if (!result.Data)
                        {
                            isRestoreOrigin = false;
                            return MethodResult<bool>.Success(isRestoreOrigin);
                        }
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}获取失败");
                    }
                }

                MethodResult<float> resultX = XAxisCan.GetMotorPosition();
                if (resultX.IsSuccessful)
                {
                    if (resultX.Data != 0)
                    {
                        isRestoreOrigin = false;
                        return MethodResult<bool>.Success(isRestoreOrigin);
                    }
                }
                return MethodResult<bool>.Success(isRestoreOrigin);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 垂直方向轴切换制动
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> ZAxisSwitchBrake(bool isOpen)
        {
            try
            {
                foreach (var axis in ZAxisCan)
                {
                    MethodResult<bool> result = axis.SwitchBrake(isOpen);
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}刹车失败");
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
        /// 功率关闭
        /// </summary>
        public MethodResult<bool> PowerOff()
        {
            try
            {
                foreach (var axis in YAxisCan)
                {
                    MethodResult<bool> result = axis.PowerOff();
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}断电失败");
                    }
                }
                foreach (var axis in ZAxisCan)
                {
                    MethodResult<bool> result = axis.PowerOff();
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}断电失败");
                    }
                }
                foreach (var axis in GAxisCan)
                {
                    MethodResult<bool> result = axis.PowerOff();
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"{axis.MotorId}断电失败");
                    }
                }

                MethodResult<bool> methodResult = XAxisCan.MotorStop();
                if (!methodResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{XAxisCan.MotorId}断电失败");
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }
        /// <summary>
        /// 切换电磁铁
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> SwitchElectromagnet(bool isOpen)
        {
            return PlcServer.SiemensPlCS7.Send("DB31.DBX1051.4", isOpen);
        }
        //public MethodResult<bool> SwitchElectromagnet(bool isOpen)
        //{
        //    try
        //    {

        //        var bytes = CanMessageHelper.SwitchElectromagnet(AppSession.Instance[0].CanContext.ElectromagnetCanId, out int frameId, isOpen);
        //        CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
        //        return MethodResult<bool>.Success(true);
        //    }
        //    catch (Exception e)
        //    {
        //        return MethodResult<bool>.Fail($"{e}");
        //    }
        //}

        /// <summary>
        /// 吸头状态
        /// </summary>
        /// <param name="canid">总线帧标识</param>
        public MethodResult<bool> TipState(int canid)
        {
            try
            {
                return MethodResult<bool>.Success();
                //return MethodResult<bool>.Fail($"接收到未知状态");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 全部纵向轴
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        private MethodResult<bool> AllYAxis(float position, short velocity)
        {
            try
            {
                var bytes = GetMotorByte(200, position, velocity);
                MethodResult<bool> result = PlcServer.SiemensTcp.SendWithAckAsync(new PlcMessage()
                {
                    DataBytes = PlcServer.SiemensTcp.PadRight(bytes, 30)
                }, 10000).GetAwaiter().GetResult();
                if (result.IsSuccessful)
                {
                    DateTime starTime = DateTime.Now;
                    while (starTime < starTime.AddMilliseconds(40000))
                    {
                        Thread.Sleep(500);
                        var motorResult = YAxisCan[0].GetMotorPosition();
                        if (motorResult.IsSuccessful)
                        {
                            float abs = Math.Abs(motorResult.Data - position);
                            if (abs < PositionTolerance)
                            {
                                return MethodResult<bool>.Success(true);
                            }
                        }
                        else
                        {
                            return MethodResult<bool>.Fail(motorResult.Msg);
                        }
                    }
                }
                else
                {
                    return MethodResult<bool>.Fail("未收到设备确认响应");
                }
                return MethodResult<bool>.Fail("未收到设备确认响应");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 全部垂直方向轴
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        private MethodResult<bool> AllZAxis(float position, short velocity)
        {
            try
            {
                var bytes = GetMotorByte(201, position, velocity);
                MethodResult<bool> result = PlcServer.SiemensTcp.SendWithAckAsync(new PlcMessage()
                {
                    DataBytes = PlcServer.SiemensTcp.PadRight(bytes, 30)
                }, 10000).GetAwaiter().GetResult();
                if (result.IsSuccessful)
                {
                    DateTime starTime = DateTime.Now;
                    while (starTime < starTime.AddMilliseconds(40000))
                    {
                        Thread.Sleep(500);
                        bool b = true;
                        for (int i = 0; i < ZAxisCan.Length; i++)
                        {
                            var motorResult = ZAxisCan[i].GetMotorPosition();
                            if (motorResult.IsSuccessful)
                            {
                                float abs = Math.Abs(motorResult.Data - position);
                                if (abs >= PositionTolerance)
                                {
                                    b = false;
                                }
                            }
                            else
                            {
                                return MethodResult<bool>.Fail(motorResult.Msg);
                            }
                            Thread.Sleep(50);
                        }
                        if (b)
                        {
                            return MethodResult<bool>.Success(true);
                        }
                    }
                }
                else
                {
                    return MethodResult<bool>.Fail("未收到设备确认响应");
                }
                return MethodResult<bool>.Fail("未收到设备确认响应");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }
        /// <summary>
        /// 获取偏差
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="canId">总线标识</param>
        private float GetDeviation(string type, int canId)
        {

            switch (type)
            {
                case "Y":
                    if (AppSession.Instance[0].CanContext.LiquidCanIdY.Count <=
                        AppSession.Instance[0].CanContext.LiquidDeviationYs.Count)
                    {
                        return AppSession.Instance[0].CanContext.LiquidDeviationYs[
                            AppSession.Instance[0].CanContext.LiquidCanIdY.FindIndex(i => i == canId)];
                    }
                    break;
                case "Z":
                    if (AppSession.Instance[0].CanContext.LiquidCanIdZ.Count <=
                        AppSession.Instance[0].CanContext.LiquidDeviationZs.Count)
                    {
                        return AppSession.Instance[0].CanContext.LiquidDeviationZs[
                            AppSession.Instance[0].CanContext.LiquidCanIdZ.FindIndex(i => i == canId)];
                    }
                    break;
                case "G":
                    if (AppSession.Instance[0].CanContext.LiquidCanIdG.Count <=
                        AppSession.Instance[0].CanContext.LiquidDeviationGs.Count)
                    {
                        return AppSession.Instance[0].CanContext.LiquidDeviationGs[
                            AppSession.Instance[0].CanContext.LiquidCanIdG.FindIndex(i => i == canId)];
                    }
                    break;
            }

            return 0;

        }

        /// <summary>
        /// 获取电机字节
        /// </summary>
        /// <param name="id">标识</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public byte[] GetMotorByte(short id, float position, int velocity)
        {
            return ByteHelper.HexStrToByte($"{(id).ToByte(false).ToHexStr()} {position.ToByte(false).ToHexStr()} {velocity.ToByte(false).ToHexStr()}");
        }





        #endregion

    }
}
