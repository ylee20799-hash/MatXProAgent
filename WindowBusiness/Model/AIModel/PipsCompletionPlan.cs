namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    PipsCompletionPlan
    ///功能描述:  封装移液完成计划的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装移液完成计划的数据及相关操作
    /// </summary>
    public class PipsCompletionPlan
    {
        /// <summary>
        /// 获取或设置移液启动原始状态
        /// </summary>
        public int PipsStartOriginalState { get; set; }
        /// <summary>
        /// 获取或设置移液启动事件
        /// </summary>
        public string PipsStartEvent { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置完成原始状态
        /// </summary>
        public int CompletionOriginalState { get; set; }
        /// <summary>
        /// 获取或设置完成事件
        /// </summary>
        public string CompletionEvent { get; set; } = string.Empty;
    }
}
