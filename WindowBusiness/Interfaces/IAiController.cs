using WindowBusiness.Model;
using WindowBusiness.Model.AIModel;
using System.Collections.ObjectModel;

namespace WindowBusiness.Interfaces
{
    /*****************************************************************************
    ///类名称:    IAiController
    ///功能描述:  定义智能调度控制器接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义智能调度控制器接口的操作约定
    /// </summary>
    public interface IAiController
    {
        /// <summary>
        /// 执行指定事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        Task ExecuteEvent(string eventName, CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置吹扫结束前是否异步启动退火后的转运
        /// </summary>
        /// <param name="shouldStartTransferAsync">是否异步启动退火等待后的转运</param>
        void SetAnnealTransferBeforeAirPurgeEndContext(bool shouldStartTransferAsync);
        /// <summary>
        /// 设置当前事件执行前退火等待与转运的状态转换及转运完成事件
        /// </summary>
        /// <param name="annealTransition">退火流程的状态转换；为空时不安排该转换</param>
        /// <param name="transferTransition">转运流程的状态转换；为空时不安排该转换</param>
        /// <param name="transferFnTransition">转运完成阶段的状态转换；为空时不安排该转换</param>
        /// <param name="transferFnEvent">转运完成阶段的事件名称</param>
        void SetWftTranBeforeCurrentEventContext(StateTransition? annealTransition, StateTransition? transferTransition, StateTransition? transferFnTransition, string? transferFnEvent);
        /// <summary>
        /// 设置当前事件执行前真空干燥完成与转运的状态转换及转运完成事件
        /// </summary>
        /// <param name="vcdFnTransition">真空干燥完成阶段的状态转换；为空时不安排该转换</param>
        /// <param name="transferTransition">转运流程的状态转换；为空时不安排该转换</param>
        /// <param name="transferFnTransition">转运完成阶段的状态转换；为空时不安排该转换</param>
        /// <param name="transferFnEvent">转运完成阶段的事件名称</param>
        void SetVcdTransBeforeCurrentEventContext(StateTransition? vcdFnTransition, StateTransition? transferTransition, StateTransition? transferFnTransition, string? transferFnEvent);
        /// <summary>
        /// 设置移液流程内部待执行的转运状态转换
        /// </summary>
        /// <param name="transferTransition">转运流程的状态转换；为空时不安排该转换</param>
        void SetTransferInsidePipsScopeContext(StateTransition? transferTransition);
        /// <summary>
        /// 设置涂膜等待之前待启动的退火计时状态转换
        /// </summary>
        /// <param name="annealTimerTransition">退火计时阶段的状态转换；为空时不安排该转换</param>
        void SetAnnealTimerBeforeCoatWaitContext(StateTransition? annealTimerTransition);
        /// <summary>
        /// 设置真空干燥转运等待之后待启动的退火计时状态转换
        /// </summary>
        /// <param name="annealTimerTransition">退火计时阶段的状态转换；为空时不安排该转换</param>
        void SetAnnealTimerAfterVcdTransWaitContext(StateTransition? annealTimerTransition);
        /// <summary>
        /// 根据当前及下一状态转换生成操作节点，并输出后续执行状态
        /// </summary>
        /// <param name="currNode">当前执行节点的状态转换</param>
        /// <param name="nextNode">下一执行节点的状态转换</param>
        /// <param name="nodeout">输出的后续执行状态编号</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        public bool ExecuteEvent(StateTransition currNode, StateTransition nextNode, out int nodeout ,out ObservableCollection<TreeNodeBase>  treeNodes, SchedulerParameterModel schedulerParameterModel);
        /// <summary>
        /// 根据配方参数生成吸头、吸液、分液及丢弃吸头的操作节点
        /// </summary>
        /// <param name="recipeParameters">用于生成移液操作的配方参数集合</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        public bool ExecuteRecipeEvent(List<RecipeParameter> recipeParameters,out ObservableCollection<TreeNodeBase> treeNodes);
    }
}
