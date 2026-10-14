namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    LocationSubtype
    ///功能描述:  定义位置子类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义位置子类型的可选取值
    /// </summary>
    public enum LocationSubtype
    {
        /// <summary>
        /// 表示无选项
        /// </summary>
        None = 0,
        /// <summary>
        /// 表示玻璃小端选项
        /// </summary>
        GlassLittle = 1,
        /// <summary>
        /// 表示载具小端选项
        /// </summary>
        CarrierLittle = 2,
        /// <summary>
        /// 表示玻璃大端选项
        /// </summary>
        GlassBig = 3,
        /// <summary>
        /// 表示载具大端选项
        /// </summary>
        CarrierBig = 4,
    }
}
