using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    ISideBlowningDevice
    ///功能描述:  侧吹开关控制接口
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 侧吹开关控制接口
    /// </summary>
    public interface ISideBlowningDevice : IDeviceBuildBase
    {
        /// <summary>
        /// 侧吹ID
        /// </summary>
        public int SideBlowningId { get; }

        /// <summary>
        /// 开关
        /// </summary>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public MethodResult<bool> Switch(bool isOpen, int sideBlowningId);
    }
}
