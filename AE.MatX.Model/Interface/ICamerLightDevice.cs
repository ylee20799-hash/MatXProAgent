using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    ICamerLightDevice
    ///功能描述:  相机灯
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 相机灯
    /// </summary>
    public interface ICamerLightDevice : IDeviceBuildBase
    {
        /// <summary>
        /// 摄像头灯光编号ID 0为bottom、1为top
        /// </summary>
        public int CameraLightId { get; }

        /// <summary>
        /// 开关
        /// </summary>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public MethodResult<bool> Switch(bool isOpen, int lightId);
    }
}
