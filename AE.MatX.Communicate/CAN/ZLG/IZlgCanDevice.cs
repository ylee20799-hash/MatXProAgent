using AE.MatX.Model.Enums;
using AE.MatX.Model.Interface;

namespace AE.MatX.Communicate.CAN.ZLG
{
    /*****************************************************************************
    ///类名称:    IZlgCanDevice
    ///功能描述:  提供周立功总线设备接口的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供周立功总线设备接口的设备控制与状态
    /// </summary>
    public interface IZlgCanDevice : IDeviceBase
    {
        /// <summary>
        /// 获取或设置定义类型
        /// </summary>
        public DefineType DefineType { get; }
        /// <summary>
        /// 获取或设置设备索引
        /// </summary>
        public uint DeviceIndex { get; }
        /// <summary>
        /// 获取或设置总线索引
        /// </summary>
        public uint CanIndex { get; }
    }
}
