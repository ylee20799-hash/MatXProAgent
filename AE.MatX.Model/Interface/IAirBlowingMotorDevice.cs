namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IAirBlowingMotorDevice
    ///功能描述:  吹气电缸设备接口
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 吹气电缸设备接口
    /// </summary>
    public interface IAirBlowingMotorDevice : IMotorBase, IDeviceBuildBase
    {
        /// <summary>
        /// 获取或设置最大轴
        /// </summary>
        float MaxAxis { get; }
        /// <summary>
        /// 获取或设置最大速度
        /// </summary>
        short MaxSpeed { get; }
    }
}