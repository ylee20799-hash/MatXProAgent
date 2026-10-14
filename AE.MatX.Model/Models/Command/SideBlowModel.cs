namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    SideBlowModel
    ///功能描述:  提供侧向吹气模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供侧向吹气模型的模型的数据与状态
    /// </summary>
    public class SideBlowModel : BaseModel
    {
        /// <summary>
        /// 气吹Id
        /// </summary>
        public int SelectSideBlow { get; set; }
        /// <summary>
        /// 流量
        /// </summary>
        public int Flow { get; set; }
    }
}
