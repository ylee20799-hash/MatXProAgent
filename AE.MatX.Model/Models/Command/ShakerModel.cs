namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    ShakerModel
    ///功能描述:  提供振荡器模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供振荡器模型的模型的数据与状态
    /// </summary>
    public class ShakerModel : BaseModel
    {
        /// <summary>
        /// 频率
        /// </summary>
        public int Frequency { get; set; }
        /// <summary>
        /// 振荡时间
        /// </summary>
        public int ShakerTime { get; set; }
        /// <summary>
        /// 温度
        /// </summary>
        public float Temperature { get; set; }
    }
}
