using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare.CanDevice
{
    /*****************************************************************************
    ///类名称:    AirBlowingMotorController
    ///功能描述:  封装气体吹气电机控制器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装气体吹气电机控制器的数据及相关操作
    /// </summary>
    public class AirBlowingMotorController : IAirBlowingMotorController
    {

        /// <summary>
        /// 初始化气体吹气电机控制器的新实例
        /// </summary>
        public AirBlowingMotorController()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.AirBlow);
            if (result.IsSuccessful && result.Data.Any())
            {
                AirBlowingSerialDevice1 = result.Data[0];
                AirBlowingSerialDevice1.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"气吹|{key}", LoggerTypeEnum.Error);
                };
                AirBlowingSerialDevice1?.Connect();
                if (result.Data.Count > 1)
                {
                    AirBlowingSerialDevice2 = result.Data[1];
                    AirBlowingSerialDevice2.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"气吹|{key}", LoggerTypeEnum.Error);
                    };
                    AirBlowingSerialDevice2?.Connect();
                }
            }
        }

        #region 属性

        /// <summary>
        /// 保存设备
        /// </summary>
        private List<IAirBlowingMotorDevice> devices = new();
        /// <summary>
        /// 获取或设置长度
        /// </summary>
        public int Length
        {
            get => devices?.Count ?? 0;
        }

        /// <summary>
        /// 获取或设置 索引器
        /// </summary>
        /// <param name="index">索引</param>
        public IAirBlowingMotorDevice this[int index] => devices[index];
        /// <summary>
        /// 获取或设置气体吹气串口设备1
        /// </summary>
        internal IDeviceBase AirBlowingSerialDevice1 { get; private set; }
        /// <summary>
        /// 获取或设置气体吹气串口设备2
        /// </summary>
        internal IDeviceBase AirBlowingSerialDevice2 { get; private set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="createDevice">创建设备</param>
        public void Init(Func<IList<IAirBlowingMotorDevice>> createDevice)
        {
            IList<IAirBlowingMotorDevice> airBlowingMotorDevices = createDevice?.Invoke();
            if (airBlowingMotorDevices is not null && airBlowingMotorDevices.Any())
            {
                devices.AddRange(airBlowingMotorDevices);
            }
        }

        /// <summary>
        /// 气体吹气电机移动
        /// </summary>
        /// <param name="airBlowingId">气体吹气标识</param>
        /// <param name="time">时间</param>
        public async Task<MethodResult<bool>> AirBlowMotorMove(int airBlowingId, int time = 1)
        {
            try
            {
                byte[] openBytes = SerialMessageHelper.AirBlowingSwitch(true);
                byte[] closeBytes = SerialMessageHelper.AirBlowingSwitch(false);
                if (airBlowingId == 1)
                {
                    //devices[1].MoveMotor(8, 1200);
                    //await Task.Delay(1000);
                    //AirBlowingDevice.Switch(true, 1);
                    //await Task.Delay(time * 1000);
                    //AirBlowingDevice.Switch(false, 1);
                    //devices[1].MoveMotor(1, 1200);
                    await Task.Delay(1000);
                    return MethodResult<bool>.Success(true);
                }
                else
                    if (airBlowingId == 2)
                    {
                        //devices[0].MoveMotor(8, 1200);
                        //await Task.Delay(1000);
                        //AirBlowingDevice.Switch(true, 2);
                        //await Task.Delay(time * 1000);
                        //AirBlowingDevice.Switch(false, 2);
                        //devices[0].MoveMotor(1, 1200);
                        await Task.Delay(1000);
                        return MethodResult<bool>.Success(true);
                    }
                    else if (airBlowingId == 3)
                {
                    var t1 = Task.Run(() => devices[0].MoveMotor(10, 1200));
                    var t2 = Task.Run(() => devices[1].MoveMotor(10, 1200));
                    await Task.Delay(1000);
                    //Thread.Sleep(1000);
                    await Task.WhenAll(t1, t2);
                    var t3 = Task.Run(() => AirBlowingSerialDevice1.Send(openBytes));
                    var t4 = Task.Run(() => AirBlowingSerialDevice2.Send(openBytes));
                    await Task.WhenAll(t3, t4);
                    await Task.Delay(time * 1000);
                    //Thread.Sleep(time * 1000);
                    AirBlowingSerialDevice1.Send(closeBytes);
                    AirBlowingSerialDevice2.Send(closeBytes);
                    var t5 = Task.Run(() => devices[0].MoveMotor(0, 1200));
                    var t6 = Task.Run(() => devices[1].MoveMotor(0, 1200));
                    await Task.Delay(1000);
                    //Thread.Sleep(1000);
                    await Task.WhenAll(t1, t2);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该气吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        #endregion

    }
}
