using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    ISealingFilmDevice
    ///功能描述:  封膜仪
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封膜仪
    /// </summary>
    public interface ISealingFilmDevice : IDeviceBuildBase
    {
        /// <summary>
        /// 开始封膜
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> SealingFilmStart();
        /// <summary>
        /// 封膜设置
        /// </summary>
        /// <param name="time"></param>
        /// <param name="Temperature"></param>
        /// <returns></returns>
        public MethodResult<bool> SealingFilmSetting(int time, int Temperature);
    }
}
