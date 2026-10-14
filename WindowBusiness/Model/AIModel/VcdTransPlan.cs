namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    VcdTransPlan
    ///功能描述:  封装真空干燥转运计划的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装真空干燥转运计划的数据及相关操作
    /// </summary>
    public class VcdTransPlan
    {
        /// <summary>
        /// 获取或设置锚点原始状态
        /// </summary>
        public int AnchorOriginalState { get; set; }
        /// <summary>
        /// 获取或设置真空干燥完成阶段原始状态
        /// </summary>
        public int VcdFnOriginalState { get; set; }
        /// <summary>
        /// 获取或设置转运原始状态
        /// </summary>
        public int TransferOriginalState { get; set; }
        /// <summary>
        /// 获取或设置转运完成阶段原始状态
        /// </summary>
        public int TransferFnOriginalState { get; set; }
        /// <summary>
        /// 获取或设置锚点状态转换状态
        /// </summary>
        public int AnchorTransitionState { get; set; }
        /// <summary>
        /// 获取或设置真空干燥完成阶段状态转换状态
        /// </summary>
        public int VcdFnTransitionState { get; set; }
        /// <summary>
        /// 获取或设置转运状态转换状态
        /// </summary>
        public int TransferTransitionState { get; set; }
        /// <summary>
        /// 获取或设置转运完成阶段状态转换状态
        /// </summary>
        public int TransferFnTransitionState { get; set; }
        /// <summary>
        /// 获取或设置锚点事件
        /// </summary>
        public string AnchorEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置真空干燥完成阶段事件
        /// </summary>
        public string VcdFnEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置转运事件
        /// </summary>
        public string TransferEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置转运完成阶段事件
        /// </summary>
        public string TransferFnEvent { get; set; } = string.Empty;
    }
}
