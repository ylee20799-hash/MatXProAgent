namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    WftTranPlan
    ///功能描述:  封装退火等待转运计划的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装退火等待转运计划的数据及相关操作
    /// </summary>
    public class WftTranPlan
    {
        /// <summary>
        /// 获取或设置锚点原始状态
        /// </summary>
        public int AnchorOriginalState { get; set; }
        /// <summary>
        /// 获取或设置退火完成阶段原始状态
        /// </summary>
        public int AnnealFnOriginalState { get; set; }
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
        /// 获取或设置退火完成阶段状态转换状态
        /// </summary>
        public int AnnealFnTransitionState { get; set; }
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
        /// 获取或设置退火完成阶段事件
        /// </summary>
        public string AnnealFnEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置转运事件
        /// </summary>
        public string TransferEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置转运完成阶段事件
        /// </summary>
        public string TransferFnEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置启动之后涂膜启动
        /// </summary>
        public bool StartsAfterCoatStart { get; set; }
        /// <summary>
        /// 获取或设置首项移液吸液原始状态
        /// </summary>
        public int FirstPipAspOriginalState { get; set; }
        /// <summary>
        /// 获取或设置首项移液吸液事件
        /// </summary>
        public string FirstPipAspEvent { get; set; } = string.Empty;
    }
}
