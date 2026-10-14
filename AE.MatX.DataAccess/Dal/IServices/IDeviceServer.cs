using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;

namespace AE.MatX.DataAccess.Dal.IServices
{
    /*****************************************************************************
    ///类名称:    IDeviceServer
    ///功能描述:  定义设备服务器接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义设备服务器接口的操作约定
    /// </summary>
    public interface IDeviceServer : IServicesBase<DeviceEntity>
    {
        /// <summary>
        /// 获取总线设备信息
        /// </summary>
        List<CanDeviceInfo> GetCanDeviceInfos();
        /// <summary>
        /// 获取串口设备信息
        /// </summary>
        List<SerialDeviceInfo> GetSerialDeviceInfos();
        /// <summary>
        /// 获取通信设备信息
        /// </summary>
        List<CommunicateDeviceInfo> GetCommunicateDeviceInfos();
    }
}
