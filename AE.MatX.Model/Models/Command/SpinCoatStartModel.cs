namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    SpinCoatStartModel
    ///功能描述:  提供旋涂涂膜启动模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供旋涂涂膜启动模型的模型的数据与状态
    /// </summary>
    public class SpinCoatStartModel : BaseModel
    {

        #region 属性

        /// <summary>
        /// 旋涂仪ID
        /// </summary>
        public int SelectSpinCoatId { get; set; }

        /// <summary>
        /// 旋涂参数列表
        /// </summary>
        public IList<SpinCoterParam> SpinCoterParams { get; set; }

        #endregion

    }
}
