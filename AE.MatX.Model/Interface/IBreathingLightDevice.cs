using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IBreathingLightDevice
    ///功能描述:  呼吸灯设备接口
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 呼吸灯设备接口
    /// </summary>
    public interface IBreathingLightDevice : ICanDeviceBase, IDeviceBuildBase
    {
        /// <summary>
        /// 开关
        /// </summary>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public MethodResult<bool> Switch(bool isOpen);
    }
}
