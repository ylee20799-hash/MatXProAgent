using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare
{
    /*****************************************************************************
    ///类名称:    AirBlowingDevice
    ///功能描述:  提供气体吹气设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供气体吹气设备的设备控制与状态
    /// </summary>
    public class AirBlowingDevice : IAirBlowingDevice
    {
        /// <summary>
        /// 初始化气体吹气设备的新实例
        /// </summary>
        public AirBlowingDevice()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.AirBlow);
            if (result.IsSuccessful && result.Data.Any())
            {
                AirBlowingSerialDevice1 = result.Data[1];
                AirBlowingSerialDevice1.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"气吹|{key}", LoggerTypeEnum.Error);
                };
                AirBlowingSerialDevice1?.Connect();
                if (result.Data.Count > 1)
                {
                    AirBlowingSerialDevice2 = result.Data[0];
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
        /// 获取或设置气体吹气标识
        /// </summary>
        public int AirBlowingId { get; }

        /// <summary>
        /// 获取或设置气体吹气串口设备1
        /// </summary>
        internal IDeviceBase AirBlowingSerialDevice1 { get; private set; }

        /// <summary>
        /// 获取或设置气体吹气串口设备2
        /// </summary>
        internal IDeviceBase AirBlowingSerialDevice2 { get; private set; }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="airBlowingId">气体吹气标识</param>
        public MethodResult<bool> Switch(bool isOpen, int airBlowingId)
        {
            try
            {
                byte[] bytes = SerialMessageHelper.AirBlowingSwitch(isOpen);
                if (airBlowingId == 1)
                {
                    AirBlowingSerialDevice1.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (airBlowingId == 2)
                {
                    AirBlowingSerialDevice2.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该气吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 气体吹气
        /// </summary>
        /// <param name="airBlowingId">气体吹气标识</param>
        /// <param name="time">时间</param>
        public async Task<MethodResult<bool>> AirBlowing(int airBlowingId, int time = 3)
        {
            try
            {
                byte[] openBytes = SerialMessageHelper.AirBlowingSwitch(true);
                byte[] closeBytes = SerialMessageHelper.AirBlowingSwitch(false);
                if (airBlowingId == 1)
                {

                    AirBlowingSerialDevice1.Send(openBytes);
                    await Task.Delay(time * 1000);
                    AirBlowingSerialDevice1.Send(closeBytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (airBlowingId == 2)
                {
                    AirBlowingSerialDevice2.Send(openBytes);
                    await Task.Delay(time * 1000);
                    AirBlowingSerialDevice2.Send(closeBytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (airBlowingId == 3)
                {
                    AirBlowingSerialDevice1.Send(openBytes);
                    AirBlowingSerialDevice2.Send(openBytes);
                    await Task.Delay(time * 1000);
                    AirBlowingSerialDevice1.Send(closeBytes);
                    AirBlowingSerialDevice2.Send(closeBytes);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该气吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <param name="time">时间</param>
        /// <param name="airBlowingId">气体吹气标识</param>
        public MethodResult<bool> SetTime(short time, int airBlowingId)
        {
            return MethodResult<bool>.Success();
        }

        #endregion

    }
}
