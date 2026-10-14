using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare
{
    /*****************************************************************************
    ///类名称:    SideBlowningDevice
    ///功能描述:  提供侧向吹气设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供侧向吹气设备的设备控制与状态
    /// </summary>
    public class SideBlowningDevice : ISideBlowningDevice
    {
        /// <summary>
        /// 初始化侧向吹气设备的新实例
        /// </summary>
        public SideBlowningDevice()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.SideBlown);
            if (result.IsSuccessful && result.Data.Any())
            {
                SideBlowningSerialDevice1 = result.Data[0];
                SideBlowningSerialDevice1.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"侧气吹|{key}", LoggerTypeEnum.Error);
                };
                SideBlowningSerialDevice1?.Connect();

                if (result.Data.Count > 1)
                {
                    SideBlowningSerialDevice2 = result.Data[1];
                    SideBlowningSerialDevice2.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"侧气吹|{key}", LoggerTypeEnum.Error);
                    };
                    SideBlowningSerialDevice2?.Connect();
                }
            }
        }

        #region 属性

        /// <summary>
        /// 获取或设置侧向吹气标识
        /// </summary>
        public int SideBlowningId { get; }

        /// <summary>
        /// 获取或设置侧向吹气串口设备1
        /// </summary>
        internal IDeviceBase SideBlowningSerialDevice1 { get; private set; }

        /// <summary>
        /// 获取或设置侧向吹气串口设备2
        /// </summary>
        internal IDeviceBase SideBlowningSerialDevice2 { get; private set; }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="sideBlowningId">侧向吹气标识</param>
        public MethodResult<bool> Switch(bool isOpen, int sideBlowningId)
        {
            try
            {
                byte[] bytes = SerialMessageHelper.SideBlownSwitch(isOpen);
                MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.AirBlow);
                if (sideBlowningId == 1)
                {
                    SideBlowningSerialDevice1.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (sideBlowningId == 2)
                {
                    SideBlowningSerialDevice2.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (sideBlowningId == 3)
                {
                    SideBlowningSerialDevice1.Send(bytes);
                    SideBlowningSerialDevice2.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该侧吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        #endregion

    }
}
