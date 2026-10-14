namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    SealingFilmSettingModel
    ///功能描述:  提供封膜膜设置模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供封膜膜设置模型的模型的数据与状态
    /// </summary>
    public class SealingFilmSettingModel : BaseModel
    {
        /// <summary>
        /// 封膜温度
        /// </summary>
        public int SealingTemp { get; set; }
        /// <summary>
        /// 封膜时间
        /// </summary>
        public int SealingTime { get; set; }
    }
}
