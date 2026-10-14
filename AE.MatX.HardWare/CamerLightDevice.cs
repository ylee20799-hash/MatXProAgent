using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare
{
    /*****************************************************************************
    ///类名称:    CamerLightDevice
    ///功能描述:  提供相机光源设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供相机光源设备的设备控制与状态
    /// </summary>
    public class CamerLightDevice : ICamerLightDevice
    {
        /// <summary>
        /// 初始化相机光源设备的新实例
        /// </summary>
        public CamerLightDevice()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.CameraLight);
            if (result.IsSuccessful && result.Data.Any())
            {
                CamerLightTopSerialDevice = result.Data[0];
                CamerLightTopSerialDevice.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"相机顶灯|{key}", LoggerTypeEnum.Error);
                };
                // CamerLightTopSerialDevice?.Connect();
                if (result.Data.Count > 1)
                {
                    CamerLightBottomSerialDevice = result.Data[1];
                    CamerLightBottomSerialDevice.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"相机底灯|{key}", LoggerTypeEnum.Error);
                    };
                    // CamerLightBottomSerialDevice?.Connect();
                }
            }
        }

        #region 属性

        /// <summary>
        /// 获取或设置相机光源标识
        /// </summary>
        public int CameraLightId { get; }

        /// <summary>
        /// 获取或设置相机光源顶部串口设备
        /// </summary>
        internal IDeviceBase CamerLightTopSerialDevice { get; private set; }

        /// <summary>
        /// 获取或设置相机光源底部串口设备
        /// </summary>
        internal IDeviceBase CamerLightBottomSerialDevice { get; private set; }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="lightId">光源标识</param>
        public MethodResult<bool> Switch(bool isOpen, int lightId)
        {
            try
            {
                byte[] bytes = SerialMessageHelper.CameraTopLightSwitch(isOpen);
                if (lightId == 1)
                {
                    CamerLightTopSerialDevice.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (lightId == 2)
                {
                    CamerLightBottomSerialDevice.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该摄像灯编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        #endregion

    }
}
