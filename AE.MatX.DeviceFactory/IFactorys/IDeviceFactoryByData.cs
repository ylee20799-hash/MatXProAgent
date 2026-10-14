using AE.MatX.Model.Interface;

namespace AE.MatX.DeviceFactory.IFactorys
{
    /*****************************************************************************
    ///类名称:    IDeviceFactoryByData
    ///功能描述:  定义设备工厂按数据接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义设备工厂按数据接口的操作约定
    /// </summary>
    public interface IDeviceFactoryByData
    {
        /// <summary>
        /// 创建设备
        /// </summary>
        T CreateDevice<T>() where T : IDeviceBuildBase;
    }
}
