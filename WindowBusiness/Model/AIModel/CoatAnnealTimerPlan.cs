namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    CoatAnnealTimerPlan
    ///功能描述:  封装涂膜退火计时器计划的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装涂膜退火计时器计划的数据及相关操作
    /// </summary>
    public class CoatAnnealTimerPlan
    {
        /// <summary>
        /// 获取或设置涂膜完成阶段原始状态
        /// </summary>
        public int CoatFnOriginalState { get; set; }
        /// <summary>
        /// 获取或设置转运原始状态
        /// </summary>
        public int TransferOriginalState { get; set; }
        /// <summary>
        /// 获取或设置转运完成阶段原始状态
        /// </summary>
        public int TransferFnOriginalState { get; set; }
        /// <summary>
        /// 获取或设置退火计时器原始状态
        /// </summary>
        public int AnnealTimerOriginalState { get; set; }
        /// <summary>
        /// 获取或设置涂膜完成阶段状态转换状态
        /// </summary>
        public int CoatFnTransitionState { get; set; }
        /// <summary>
        /// 获取或设置转运状态转换状态
        /// </summary>
        public int TransferTransitionState { get; set; }
        /// <summary>
        /// 获取或设置转运完成阶段状态转换状态
        /// </summary>
        public int TransferFnTransitionState { get; set; }
        /// <summary>
        /// 获取或设置退火计时器状态转换状态
        /// </summary>
        public int AnnealTimerTransitionState { get; set; }
        /// <summary>
        /// 获取或设置涂膜完成阶段事件
        /// </summary>
        public string CoatFnEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置转运事件
        /// </summary>
        public string TransferEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置转运完成阶段事件
        /// </summary>
        public string TransferFnEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置退火计时器事件
        /// </summary>
        public string AnnealTimerEvent { get; set; } = string.Empty;
    }
}
