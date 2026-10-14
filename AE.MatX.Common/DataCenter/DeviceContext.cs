using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;

namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    DeviceContext
    ///功能描述:  封装设备上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设备上下文的数据及相关操作
    /// </summary>
    public class DeviceContext
    {

        /// <summary>
        /// 网络设备集合
        /// </summary>
        public List<CommunicateDeviceInfo> CommunicateDeviceList { get; set; }
        /// <summary>
        /// 串口设备集合
        /// </summary>
        public List<SerialDeviceInfo> SerialDeviceList { get; set; }
        /// <summary>
        /// CAN设备集合
        /// </summary>
        public List<CanDeviceInfo> CanDeviceList { get; set; }
        /// <summary>
        /// Plc设备集合
        /// </summary>
        public List<DeviceEntity> PlcDeviceList { get; set; }

    }
}
