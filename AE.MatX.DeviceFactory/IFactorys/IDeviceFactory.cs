using AE.MatX.Model.Interface;

namespace AE.MatX.DeviceFactory.IFactorys
{
    /*****************************************************************************
    ///类名称:    IDeviceFactory
    ///功能描述:  提供设备工厂接口的对象创建
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供设备工厂接口的对象创建
    /// </summary>
    public interface IDeviceFactory
    {
        /// <summary>
        /// 创建设备
        /// </summary>
        /// <param name="moduleKey">模块键</param>
        T CreateDevice<T>(string moduleKey) where T : IDeviceBuildBase;
        /// <summary>
        /// 创建设备按标识
        /// </summary>
        /// <param name="moduleKey">模块键</param>
        /// <param name="id">标识</param>
        T CreateDeviceById<T>(string moduleKey, int id) where T : IDeviceBuildBase;
        /// <summary>
        /// 创建设备按电机
        /// </summary>
        /// <param name="moduleKey">模块键</param>
        /// <param name="id">标识</param>
        /// <param name="maxAxis">最大轴</param>
        /// <param name="maxSpeed">最大速度</param>
        T CreateDeviceByMotor<T>(string moduleKey, int id, float maxAxis, short maxSpeed) where T : IDeviceBuildBase;
    }
}
