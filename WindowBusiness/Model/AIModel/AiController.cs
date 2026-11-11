using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using WindowBusiness.Enums;
using AE.MatX.Common.Helper;
using WindowBusiness.Interfaces;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using WindowBusiness.Model.GRACommandsModel;
using WindowBusiness.Model.PGACommandsModel;
using WindowBusiness.Model.LogicCommandsModel;
using WindowBusiness.Model.DeviceCommandsModel;

namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    AiController
    ///功能描述:  封装智能调度控制器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装智能调度控制器的数据及相关操作
    /// </summary>
    public class AiController : IAiController
    {
        /// <summary>
        /// 保存异步运行字典
        /// </summary>
        private readonly Dictionary<string, int> asyncRunDict;
        /// <summary>
        /// 保存异步等待字典
        /// </summary>
        private readonly Dictionary<string, int> asyncWaitDict;
        /// <summary>
        /// 保存待处理异步任务
        /// </summary>
        private readonly Dictionary<string, Queue<string>> pendingAsyncTasks;
        /// <summary>
        /// 保存节点
        /// </summary>
        private readonly ObservableCollection<TreeNodeBase> nodes;
        /// <summary>
        /// 保存配方节点
        /// </summary>
        private readonly ObservableCollection<TreeNodeBase> recipeNodes;
        /// <summary>
        /// 保存待处理转运玻璃任务
        /// </summary>
        private readonly Queue<string> pendingTransferGlassTasks;
        /// <summary>
        /// 保存待处理转运载具任务
        /// </summary>
        private readonly Queue<string> pendingTransferCarrierTasks;
        /// <summary>
        /// 保存待处理真空干燥任务
        /// </summary>
        private readonly Queue<string> pendingVcdTasks;
        /// <summary>
        /// 保存待处理退火等待转运等待按转运完成阶段状态
        /// </summary>
        private readonly Dictionary<int, Queue<string>> pendingWftTranWaitByTransferFnState = new();
        /// <summary>
        /// 保存待处理真空干燥转运等待按转运完成阶段状态
        /// </summary>
        private readonly Dictionary<int, Queue<string>> pendingVcdTransWaitByTransferFnState = new();
        /// <summary>
        /// 保存待处理退火等待转运等待按转运完成阶段事件
        /// </summary>
        private readonly Dictionary<string, Queue<string>> pendingWftTranWaitByTransferFnEvent = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>
        /// 保存待处理真空干燥转运等待按转运完成阶段事件
        /// </summary>
        private readonly Dictionary<string, Queue<string>> pendingVcdTransWaitByTransferFnEvent = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>
        /// 保存待处理退火等待转运退火状态转换
        /// </summary>
        private StateTransition? pendingWftTranAnnealTransition;
        /// <summary>
        /// 保存待处理退火等待转运转运状态转换
        /// </summary>
        private StateTransition? pendingWftTranTransferTransition;
        /// <summary>
        /// 保存待处理退火等待转运转运完成阶段状态转换
        /// </summary>
        private StateTransition? pendingWftTranTransferFnTransition;
        /// <summary>
        /// 保存待处理退火等待转运转运完成阶段事件
        /// </summary>
        private string? pendingWftTranTransferFnEvent;
        /// <summary>
        /// 保存待处理真空干燥转运真空干燥完成阶段状态转换
        /// </summary>
        private StateTransition? pendingVcdTransVcdFnTransition;
        /// <summary>
        /// 保存待处理真空干燥转运转运状态转换
        /// </summary>
        private StateTransition? pendingVcdTransTransferTransition;
        /// <summary>
        /// 保存待处理真空干燥转运转运完成阶段状态转换
        /// </summary>
        private StateTransition? pendingVcdTransTransferFnTransition;
        /// <summary>
        /// 保存待处理真空干燥转运转运完成阶段事件
        /// </summary>
        private string? pendingVcdTransTransferFnEvent;
        /// <summary>
        /// 保存待处理转运内部移液作用域状态转换
        /// </summary>
        private StateTransition? pendingTransferInsidePipsScopeTransition;
        /// <summary>
        /// 保存待处理退火计时器之前涂膜等待状态转换
        /// </summary>
        private StateTransition? pendingAnnealTimerBeforeCoatWaitTransition;
        /// <summary>
        /// 保存待处理退火计时器之后真空干燥转运等待状态转换
        /// </summary>
        private StateTransition? pendingAnnealTimerAfterVcdTransWaitTransition;
        /// <summary>
        /// 保存是否需要启动转运之后退火等待
        /// </summary>
        private bool shouldStartTransferAfterAnnealWait;
        /// <summary>
        /// 保存同步事件之后退火转运
        /// </summary>
        private int syncEventsAfterAnnealTransfer;
        /// <summary>
        /// 保存子程序索引
        /// </summary>
        private int subroutineIndex;
        /// <summary>
        /// 保存退火等待转运子程序索引
        /// </summary>
        private int wftTranSubroutineIndex;
        /// <summary>
        /// 保存真空干燥转运子程序索引
        /// </summary>
        private int vcdTransSubroutineIndex;
        /// <summary>
        /// 保存真空干燥子程序索引
        /// </summary>
        private int vcdSubroutineIndex;
        /// <summary>
        /// 保存转运玻璃子程序索引
        /// </summary>
        private int transferGlassSubroutineIndex;
        /// <summary>
        /// 保存转运载具子程序索引
        /// </summary>
        private int transferCarrierSubroutineIndex;
        /// <summary>
        /// 获取或设置调度器参数模型
        /// </summary>
        private SchedulerParameterModel SchedulerParameterModel { get; }

        /// <summary>
        /// 初始化智能调度控制器的新实例
        /// </summary>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        public AiController(SchedulerParameterModel schedulerParameterModel)
        {
            SchedulerParameterModel = schedulerParameterModel;
            nodes = new ObservableCollection<TreeNodeBase>();
            recipeNodes = new ObservableCollection<TreeNodeBase>();
            pendingTransferGlassTasks = new Queue<string>();
            pendingTransferCarrierTasks = new Queue<string>();
            pendingVcdTasks = new Queue<string>();
            asyncRunDict = InitializeAsyncRunDict();
            asyncWaitDict = InitializeAsyncWaitDict();
            pendingAsyncTasks = InitializePendingAsyncTasks();
            subroutineIndex = 100;
            wftTranSubroutineIndex = 100;
            vcdTransSubroutineIndex = 100;
            vcdSubroutineIndex = 100;
            transferGlassSubroutineIndex = 100;
            transferCarrierSubroutineIndex = 100;
        }

        /// <summary>
        /// 初始化智能调度控制器的新实例
        /// </summary>
        public AiController()
        {
            nodes = new ObservableCollection<TreeNodeBase>();
            recipeNodes = new ObservableCollection<TreeNodeBase>();
            pendingTransferGlassTasks = new Queue<string>();
            pendingTransferCarrierTasks = new Queue<string>();
            pendingVcdTasks = new Queue<string>();
            asyncRunDict = InitializeAsyncRunDict();
            asyncWaitDict = InitializeAsyncWaitDict();
            pendingAsyncTasks = InitializePendingAsyncTasks();
            subroutineIndex = 100;
            wftTranSubroutineIndex = 100;
            vcdTransSubroutineIndex = 100;
            vcdSubroutineIndex = 100;
            transferGlassSubroutineIndex = 100;
            transferCarrierSubroutineIndex = 100;
            shouldStartTransferAfterAnnealWait = false;
            syncEventsAfterAnnealTransfer = 0;
        }

        /// <summary>
        /// 按名称异步执行事件；当前实现尚未完成，调用时抛出未实现异常
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        public Task ExecuteEvent(string eventName, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 设置吹扫结束前是否异步启动退火后的转运
        /// </summary>
        /// <param name="shouldStartTransferAsync">是否异步启动退火等待后的转运</param>
        public void SetAnnealTransferBeforeAirPurgeEndContext(bool shouldStartTransferAsync)
        {
            shouldStartTransferAfterAnnealWait = shouldStartTransferAsync;
        }

        /// <summary>
        /// 设置当前事件执行前退火等待与转运的状态转换及转运完成事件
        /// </summary>
        /// <param name="annealTransition">退火流程的状态转换；为空时不安排该转换</param>
        /// <param name="transferTransition">转运流程的状态转换；为空时不安排该转换</param>
        /// <param name="transferFnTransition">转运完成阶段的状态转换；为空时不安排该转换</param>
        /// <param name="transferFnEvent">转运完成阶段的事件名称</param>
        public void SetWftTranBeforeCurrentEventContext(StateTransition? annealTransition, StateTransition? transferTransition, StateTransition? transferFnTransition, string? transferFnEvent)
        {
            pendingWftTranAnnealTransition = annealTransition;
            pendingWftTranTransferTransition = transferTransition;
            pendingWftTranTransferFnTransition = transferFnTransition;
            pendingWftTranTransferFnEvent = transferFnEvent;
        }

        /// <summary>
        /// 设置当前事件执行前真空干燥完成与转运的状态转换及转运完成事件
        /// </summary>
        /// <param name="vcdFnTransition">真空干燥完成阶段的状态转换；为空时不安排该转换</param>
        /// <param name="transferTransition">转运流程的状态转换；为空时不安排该转换</param>
        /// <param name="transferFnTransition">转运完成阶段的状态转换；为空时不安排该转换</param>
        /// <param name="transferFnEvent">转运完成阶段的事件名称</param>
        public void SetVcdTransBeforeCurrentEventContext(StateTransition? vcdFnTransition, StateTransition? transferTransition, StateTransition? transferFnTransition, string? transferFnEvent)
        {
            pendingVcdTransVcdFnTransition = vcdFnTransition;
            pendingVcdTransTransferTransition = transferTransition;
            pendingVcdTransTransferFnTransition = transferFnTransition;
            pendingVcdTransTransferFnEvent = transferFnEvent;
        }

        /// <summary>
        /// 设置移液流程内部待执行的转运状态转换
        /// </summary>
        /// <param name="transferTransition">转运流程的状态转换；为空时不安排该转换</param>
        public void SetTransferInsidePipsScopeContext(StateTransition? transferTransition)
        {
            pendingTransferInsidePipsScopeTransition = transferTransition;
        }

        /// <summary>
        /// 设置涂膜等待之前待启动的退火计时状态转换
        /// </summary>
        /// <param name="annealTimerTransition">退火计时阶段的状态转换；为空时不安排该转换</param>
        public void SetAnnealTimerBeforeCoatWaitContext(StateTransition? annealTimerTransition)
        {
            pendingAnnealTimerBeforeCoatWaitTransition = annealTimerTransition;
        }

        /// <summary>
        /// 设置真空干燥转运等待之后待启动的退火计时状态转换
        /// </summary>
        /// <param name="annealTimerTransition">退火计时阶段的状态转换；为空时不安排该转换</param>
        public void SetAnnealTimerAfterVcdTransWaitContext(StateTransition? annealTimerTransition)
        {
            pendingAnnealTimerAfterVcdTransWaitTransition = annealTimerTransition;
        }

        /// <summary>
        /// 根据配方参数生成吸头、吸液、分液及丢弃吸头的操作节点
        /// </summary>
        /// <param name="recipeParameters">用于生成移液操作的配方参数集合</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        public bool ExecuteRecipeEvent(List<RecipeParameter> recipeParameters, out ObservableCollection<TreeNodeBase> treeNodes)
        {
            ProcessTipsByVolume(recipeParameters);
            ProcessAspirateBySource(recipeParameters);
            ProcessDispenseByDestination(recipeParameters);
            recipeNodes.Add(new DropTipsModel());
            treeNodes = recipeNodes;
            return true;
        }

        /// <summary>
        /// 根据当前及下一状态转换生成操作节点，并输出后续执行状态
        /// </summary>
        /// <param name="currNode">当前执行节点的状态转换</param>
        /// <param name="nextNode">下一执行节点的状态转换</param>
        /// <param name="node">节点</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        public bool ExecuteEvent(StateTransition currNode, StateTransition nextNode, out int node, out ObservableCollection<TreeNodeBase> treeNodes, SchedulerParameterModel schedulerParameterModel)
        {
            TryAddPendingVcdTransSubroutine(schedulerParameterModel);
            bool shouldStartWftTranAfterCoatStart = IsCoatStartEvent(currNode.Event) && HasPendingWftTranSubroutine();
            if (!shouldStartWftTranAfterCoatStart)
            {
                TryAddPendingWftTranSubroutine(schedulerParameterModel);
            }

            TryStartPendingTransferInsidePipsScopeBeforeCurrentEvent(currNode, schedulerParameterModel);

            if (IsSameTransition(currNode, pendingTransferInsidePipsScopeTransition))
            {
                return ProcessCurrentTransferAsAsync(currNode, out node, out treeNodes, schedulerParameterModel);
            }

            if (shouldStartTransferAfterAnnealWait && IsAnnealWaitFnEvent(currNode.Event) && IsTransferGlassStartEvent(nextNode.Event))
            {
                return ProcessAnnealWaitThenAsyncTransfer(currNode, nextNode, out node, out treeNodes, schedulerParameterModel);
            }

            if (syncEventsAfterAnnealTransfer > 0)
            {
                syncEventsAfterAnnealTransfer--;
                return ProcessEventWithoutAsync(currNode, out node, out treeNodes, schedulerParameterModel);
            }

            bool hasNextEvent =
                !(Regex.IsMatch(currNode.Event, @"Transfer", RegexOptions.IgnoreCase) &&
                  Regex.IsMatch(nextNode.Event, @"Transfer", RegexOptions.IgnoreCase)) &&
                !Regex.IsMatch(nextNode.Event, @"^Time_\d+_second$", RegexOptions.IgnoreCase) &&
                !Regex.IsMatch(currNode.Event, @"^Time_\d+_second$", RegexOptions.IgnoreCase) &&
                !IsAnnealTimerEvent(currNode.Event) &&
                !IsAnnealTimerEvent(nextNode.Event) &&
                !IsAsyncFnEvent(currNode.Event) &&
                !IsAsyncFnEvent(nextNode.Event) &&
                !AreSamePipetteArmOperations(currNode.Event, nextNode.Event);

            return hasNextEvent
                ? ProcessEventWithAsync(currNode, nextNode, out node, out treeNodes, schedulerParameterModel)
                : ProcessEventWithoutAsync(currNode, out node, out treeNodes, schedulerParameterModel);
        }

        /// <summary>
        /// 初始化异步运行字典
        /// </summary>
        private static Dictionary<string, int> InitializeAsyncRunDict()
        {
            return new Dictionary<string, int>
            {
                { "Asp", 100 },
                { "VCD", 100 },
                { "Pips", 100 },
                { "Coat", 100 },
                { "Drop", 100 },
                { "Disp", 100 },
                { "AirPurge", 100 },
                { "Film", 100 },
                { "Transfer_Glass", 100 },
                { "Transfer_Carrier", 100 }
            };
        }

        /// <summary>
        /// 初始化异步等待字典
        /// </summary>
        private static Dictionary<string, int> InitializeAsyncWaitDict()
        {
            return new Dictionary<string, int>
            {
                { "Asp", 100 },
                { "Pips", 100 },
                { "Drop", 100 },
                { "Disp", 100 },
                { "AirPurge", 100 },
                { "Film", 100 }
            };
        }

        /// <summary>
        /// 初始化待处理异步任务
        /// </summary>
        private static Dictionary<string, Queue<string>> InitializePendingAsyncTasks()
        {
            return new Dictionary<string, Queue<string>>
            {
                { "Asp", new Queue<string>() },
                { "Pips", new Queue<string>() },
                { "Drop", new Queue<string>() },
                { "Disp", new Queue<string>() },
                { "AirPurge", new Queue<string>() },
                { "Film", new Queue<string>() }
            };
        }

        /// <summary>
        /// 处理流程事件包含异步
        /// </summary>
        /// <param name="currNode">当前执行节点的状态转换</param>
        /// <param name="nextNode">下一执行节点的状态转换</param>
        /// <param name="node">节点</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private bool ProcessEventWithAsync(StateTransition currNode, StateTransition nextNode, out int node, out ObservableCollection<TreeNodeBase> treeNodes, SchedulerParameterModel schedulerParameterModel)
        {
            string eventName = currNode.Event;

            if (TryHandleSpecialEvent(currNode, schedulerParameterModel, out node, out treeNodes))
            {
                node = currNode.NextState;
                return true;
            }

            var asyncTuple = TryCreateAsyncSubroutine(nextNode.Event);
            if (asyncTuple != null)
            {
                nodes.Add(asyncTuple.Item1);
                if (Regex.IsMatch(nextNode.Event, @"^Coat_[12]$", RegexOptions.IgnoreCase))
                {
                    var handledNode = CreateEventNode(eventName, schedulerParameterModel);
                    if (handledNode != null)
                    {
                        nodes.Add(handledNode);
                    }

                    nodes.Add(asyncTuple.Item2);
                    node = nextNode.NextState;
                }
                else
                {
                    nodes.Add(asyncTuple.Item2);
                    var handledNode = CreateEventNode(eventName, schedulerParameterModel);
                    if (handledNode != null)
                    {
                        nodes.Add(handledNode);
                    }

                    node = nextNode.NextState;
                }
            }
            else
            {
                if (IsAsyncFnEvent(eventName))
                {
                    node = currNode.NextState;
                    treeNodes = nodes;
                    return true;
                }

                var handledNode = CreateEventNode(eventName, schedulerParameterModel);
                if (handledNode != null)
                {
                    nodes.Add(handledNode);
                    node = currNode.NextState;
                    treeNodes = nodes;
                    return true;
                }

                node = currNode.NextState;
                treeNodes = nodes;
                MyLogHelper.Error("解析出错，无该事件指令");
                return false;
            }

            treeNodes = nodes;
            return true;
        }

        /// <summary>
        /// 处理流程退火等待之后异步转运
        /// </summary>
        /// <param name="currNode">当前执行节点的状态转换</param>
        /// <param name="nextNode">下一执行节点的状态转换</param>
        /// <param name="node">节点</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private bool ProcessAnnealWaitThenAsyncTransfer(StateTransition currNode, StateTransition nextNode, out int node, out ObservableCollection<TreeNodeBase> treeNodes, SchedulerParameterModel schedulerParameterModel)
        {
            nodes.Add(GetWaitForTimerModel(currNode.Event));

            var asyncTuple = TryCreateAsyncSubroutine(nextNode.Event);
            if (asyncTuple != null)
            {
                nodes.Add(asyncTuple.Item1);
                nodes.Add(asyncTuple.Item2);
                syncEventsAfterAnnealTransfer = 1;
                node = nextNode.NextState;
            }
            else
            {
                node = currNode.NextState;
            }

            treeNodes = nodes;
            return true;
        }

        /// <summary>
        /// 处理流程当前转运作为异步
        /// </summary>
        /// <param name="currNode">当前执行节点的状态转换</param>
        /// <param name="node">节点</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private bool ProcessCurrentTransferAsAsync(StateTransition currNode, out int node, out ObservableCollection<TreeNodeBase> treeNodes, SchedulerParameterModel schedulerParameterModel)
        {
            var asyncTuple = TryCreateAsyncSubroutine(currNode.Event);
            if (asyncTuple != null)
            {
                nodes.Add(asyncTuple.Item1);
                nodes.Add(asyncTuple.Item2);
            }

            pendingTransferInsidePipsScopeTransition = null;
            node = currNode.NextState;
            treeNodes = nodes;
            return true;
        }

        /// <summary>
        /// 尝试启动待处理转运内部移液作用域之前当前事件
        /// </summary>
        /// <param name="currNode">当前执行节点的状态转换</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private void TryStartPendingTransferInsidePipsScopeBeforeCurrentEvent(StateTransition currNode, SchedulerParameterModel schedulerParameterModel)
        {
            if (pendingTransferInsidePipsScopeTransition == null || !IsPipsGetTipsStartEvent(currNode.Event))
            {
                return;
            }

            var asyncTuple = TryCreateAsyncSubroutine(pendingTransferInsidePipsScopeTransition.Event);
            if (asyncTuple != null)
            {
                nodes.Add(asyncTuple.Item1);
                nodes.Add(asyncTuple.Item2);
            }

            pendingTransferInsidePipsScopeTransition = null;
        }

        /// <summary>
        /// 处理流程事件不包含异步
        /// </summary>
        /// <param name="currNode">当前执行节点的状态转换</param>
        /// <param name="node">节点</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private bool ProcessEventWithoutAsync(StateTransition currNode, out int node, out ObservableCollection<TreeNodeBase> treeNodes, SchedulerParameterModel schedulerParameterModel)
        {
            string eventName = currNode.Event;

            if (TryHandleSpecialEvent(currNode, schedulerParameterModel, out node, out treeNodes))
            {
                node = currNode.NextState;
                return true;
            }

            if (eventName.StartsWith("Time", StringComparison.OrdinalIgnoreCase))
            {
                node = currNode.NextState;
                treeNodes = nodes;
                return true;
            }

            if (IsAsyncFnEvent(eventName))
            {
                node = currNode.NextState;
                treeNodes = nodes;
                return true;
            }

            var handledNode = CreateEventNode(eventName, schedulerParameterModel);
            if (handledNode != null)
            {
                nodes.Add(handledNode);
                node = currNode.NextState;
                treeNodes = nodes;
                return true;
            }

            node = currNode.NextState;
            treeNodes = nodes;
            MyLogHelper.Error("解析出错，无该事件指令");
            return false;
        }

        /// <summary>
        /// 尝试句柄特殊事件
        /// </summary>
        /// <param name="currNode">当前执行节点的状态转换</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        /// <param name="node">节点</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        private bool TryHandleSpecialEvent(StateTransition currNode, SchedulerParameterModel schedulerParameterModel, out int node, out ObservableCollection<TreeNodeBase> treeNodes)
        {
            string eventName = currNode.Event;
            node = 0;
            treeNodes = nodes;

            if (Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+_fn$"))
            {
                nodes.Add(GetWaitForTimerModel(eventName));
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+$"))
            {
                nodes.Add(GetStartTimerModel(eventName, schedulerParameterModel));
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Coat_\d+$"))
            {
                var tuple = CreateSubroutine("Coat", eventName);
                nodes.Add(tuple.Item1);
                nodes.Add(tuple.Item2);
                TryAddPendingWftTranSubroutine(schedulerParameterModel);
                return true;
            }

            if (Regex.IsMatch(eventName, @"^VCD_\d+$"))
            {
                var tuple = CreateSubroutine("VCD", eventName);
                nodes.Add(tuple.Item1);
                nodes.Add(tuple.Item2);
                return true;
            }

            if (Regex.IsMatch(eventName, @"^WaitTime_\d+$"))
            {
                nodes.Add(GetWaitModel(eventName));
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Coat_\d+_fn$"))
            {
                if (pendingAnnealTimerBeforeCoatWaitTransition != null)
                {
                    nodes.Add(GetStartTimerModel(pendingAnnealTimerBeforeCoatWaitTransition.Event, schedulerParameterModel));
                    pendingAnnealTimerBeforeCoatWaitTransition = null;
                }

                nodes.Add(CreateWaitSubroutineExecute());
                return true;
            }

            if (Regex.IsMatch(eventName, @"^VCD_\d+_fn$"))
            {
                var waitModel = CreateWaitVcdSubroutineExecute();
                if (waitModel != null)
                {
                    nodes.Add(waitModel);
                }
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Transfer_Glass_.*_fn$"))
            {
                bool hasDedicatedWait = false;
                bool hasVcdTransWait = false;
                SubroutineExecuteModel? waitModel;

                while ((waitModel = CreateWaitVcdTransSubroutineExecute(currNode.CurrentState)) != null)
                {
                    nodes.Add(waitModel);
                    hasDedicatedWait = true;
                    hasVcdTransWait = true;
                }

                while ((waitModel = CreateWaitVcdTransSubroutineExecute(eventName)) != null)
                {
                    nodes.Add(waitModel);
                    hasDedicatedWait = true;
                    hasVcdTransWait = true;
                }

                if (hasVcdTransWait && pendingAnnealTimerAfterVcdTransWaitTransition != null)
                {
                    nodes.Add(GetStartTimerModel(pendingAnnealTimerAfterVcdTransWaitTransition.Event, schedulerParameterModel));
                    pendingAnnealTimerAfterVcdTransWaitTransition = null;
                }

                while ((waitModel = CreateWaitWftTranSubroutineExecute(currNode.CurrentState)) != null)
                {
                    nodes.Add(waitModel);
                    hasDedicatedWait = true;
                }

                while ((waitModel = CreateWaitWftTranSubroutineExecute(eventName)) != null)
                {
                    nodes.Add(waitModel);
                    hasDedicatedWait = true;
                }

                if (!hasDedicatedWait)
                {
                    waitModel = CreateWaitTransferGlassSubroutineExecute();
                    if (waitModel != null)
                    {
                        nodes.Add(waitModel);
                    }
                }

                return true;
            }

            if (Regex.IsMatch(eventName, @"^Transfer_Carrier_.*_fn$"))
            {
                var waitModel = CreateWaitTransferCarrierSubroutineExecute();
                if (waitModel != null)
                {
                    nodes.Add(waitModel);
                }
                return true;
            }

            if (TryGetAsyncWaitType(eventName, out string asyncWaitType))
            {
                var waitModel = CreateWaitAsyncSubroutineExecute(asyncWaitType);
                if (waitModel != null)
                {
                    nodes.Add(waitModel);
                }
                return true;
            }

            return false;
        }

        /// <summary>
        /// 判断是否包含待处理退火等待转运子程序
        /// </summary>
        private bool HasPendingWftTranSubroutine()
        {
            return pendingWftTranAnnealTransition != null && pendingWftTranTransferTransition != null;
        }

        /// <summary>
        /// 尝试添加待处理退火等待转运子程序
        /// </summary>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private void TryAddPendingWftTranSubroutine(SchedulerParameterModel schedulerParameterModel)
        {
            if (!HasPendingWftTranSubroutine())
            {
                return;
            }

            string taskName = $"WftTran{wftTranSubroutineIndex++}";
            SubroutineModel subroutineModel = new() { Name = taskName };
            subroutineModel.Children.Add(GetWaitForTimerModel(pendingWftTranAnnealTransition.Event));

            var transferNode = CreateEventNode(pendingWftTranTransferTransition.Event, schedulerParameterModel);
            if (transferNode != null)
            {
                subroutineModel.Children.Add(transferNode);
            }

            nodes.Add(subroutineModel);
            nodes.Add(new SubroutineExecuteModel
            {
                SubroutineType = SubroutineType.Running,
                TaskName = taskName
            });

            if (pendingWftTranTransferFnTransition != null)
            {
                EnqueuePendingWait(pendingWftTranWaitByTransferFnState, pendingWftTranTransferFnTransition.CurrentState, taskName);
            }
            else if (!string.IsNullOrWhiteSpace(pendingWftTranTransferFnEvent))
            {
                EnqueuePendingWait(pendingWftTranWaitByTransferFnEvent, pendingWftTranTransferFnEvent, taskName);
            }

            pendingWftTranAnnealTransition = null;
            pendingWftTranTransferTransition = null;
            pendingWftTranTransferFnTransition = null;
            pendingWftTranTransferFnEvent = null;
        }

        /// <summary>
        /// 尝试添加待处理真空干燥转运子程序
        /// </summary>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private void TryAddPendingVcdTransSubroutine(SchedulerParameterModel schedulerParameterModel)
        {
            if (pendingVcdTransVcdFnTransition == null || pendingVcdTransTransferTransition == null)
            {
                return;
            }

            string taskName = $"VcdTrans{vcdTransSubroutineIndex++}";
            SubroutineModel subroutineModel = new() { Name = taskName };
            var vcdWaitModel = CreateWaitVcdSubroutineExecute();
            if (vcdWaitModel != null)
            {
                subroutineModel.Children.Add(vcdWaitModel);
            }

            var transferNode = CreateEventNode(pendingVcdTransTransferTransition.Event, schedulerParameterModel);
            if (transferNode != null)
            {
                subroutineModel.Children.Add(transferNode);
            }

            nodes.Add(subroutineModel);
            nodes.Add(new SubroutineExecuteModel
            {
                SubroutineType = SubroutineType.Running,
                TaskName = taskName
            });

            if (pendingVcdTransTransferFnTransition != null)
            {
                EnqueuePendingWait(pendingVcdTransWaitByTransferFnState, pendingVcdTransTransferFnTransition.CurrentState, taskName);
            }
            else if (!string.IsNullOrWhiteSpace(pendingVcdTransTransferFnEvent))
            {
                EnqueuePendingWait(pendingVcdTransWaitByTransferFnEvent, pendingVcdTransTransferFnEvent, taskName);
            }

            pendingVcdTransVcdFnTransition = null;
            pendingVcdTransTransferTransition = null;
            pendingVcdTransTransferFnTransition = null;
            pendingVcdTransTransferFnEvent = null;
        }

        /// <summary>
        /// 创建等待真空干燥转运子程序执行
        /// </summary>
        /// <param name="currentState">当前状态</param>
        private SubroutineExecuteModel? CreateWaitVcdTransSubroutineExecute(int currentState)
        {
            return CreateWaitFromPendingQueue(pendingVcdTransWaitByTransferFnState, currentState);
        }

        /// <summary>
        /// 创建等待真空干燥转运子程序执行
        /// </summary>
        /// <param name="transferFnEvent">转运完成阶段的事件名称</param>
        private SubroutineExecuteModel? CreateWaitVcdTransSubroutineExecute(string transferFnEvent)
        {
            return CreateWaitFromPendingQueue(pendingVcdTransWaitByTransferFnEvent, transferFnEvent);
        }

        /// <summary>
        /// 创建等待退火等待转运子程序执行
        /// </summary>
        /// <param name="currentState">当前状态</param>
        private SubroutineExecuteModel? CreateWaitWftTranSubroutineExecute(int currentState)
        {
            return CreateWaitFromPendingQueue(pendingWftTranWaitByTransferFnState, currentState);
        }

        /// <summary>
        /// 创建等待退火等待转运子程序执行
        /// </summary>
        /// <param name="transferFnEvent">转运完成阶段的事件名称</param>
        private SubroutineExecuteModel? CreateWaitWftTranSubroutineExecute(string transferFnEvent)
        {
            return CreateWaitFromPendingQueue(pendingWftTranWaitByTransferFnEvent, transferFnEvent);
        }

        /// <summary>
        /// 入队待处理等待
        /// </summary>
        /// <param name="pendingWaits">待处理等待</param>
        /// <param name="key">加密密钥</param>
        /// <param name="taskName">任务名称</param>
        private static void EnqueuePendingWait<TKey>(Dictionary<TKey, Queue<string>> pendingWaits, TKey key, string taskName) where TKey : notnull
        {
            if (!pendingWaits.TryGetValue(key, out var queue))
            {
                queue = new Queue<string>();
                pendingWaits[key] = queue;
            }

            queue.Enqueue(taskName);
        }

        /// <summary>
        /// 创建等待来源待处理队列
        /// </summary>
        /// <param name="pendingWaits">待处理等待</param>
        /// <param name="key">加密密钥</param>
        private static SubroutineExecuteModel? CreateWaitFromPendingQueue<TKey>(Dictionary<TKey, Queue<string>> pendingWaits, TKey key) where TKey : notnull
        {
            if (!pendingWaits.TryGetValue(key, out var queue) || queue.Count == 0)
            {
                return null;
            }

            string taskName = queue.Dequeue();
            if (queue.Count == 0)
            {
                pendingWaits.Remove(key);
            }

            return new SubroutineExecuteModel
            {
                SubroutineType = SubroutineType.Wait,
                TaskName = taskName
            };
        }

        /// <summary>
        /// 判断是否退火等待完成阶段事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsAnnealWaitFnEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否退火计时器事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsAnnealTimerEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+(_fn)?$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否转运玻璃启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsTransferGlassStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Transfer_Glass_.*(?<!_fn)$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否移液获取吸头启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsPipsGetTipsStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Pips_.*Get.*tips", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否涂膜启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsCoatStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Coat_\d+$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否相同状态转换
        /// </summary>
        /// <param name="currentTransition">当前执行的状态转换</param>
        /// <param name="expectedTransition">预期状态转换</param>
        private static bool IsSameTransition(StateTransition currentTransition, StateTransition? expectedTransition)
        {
            return expectedTransition != null
                && currentTransition.CurrentState == expectedTransition.CurrentState
                && currentTransition.NextState == expectedTransition.NextState
                && string.Equals(currentTransition.Event, expectedTransition.Event, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 是否相同移液器机械臂操作
        /// </summary>
        /// <param name="currentEvent">当前事件</param>
        /// <param name="nextEvent">下一项事件</param>
        private static bool AreSamePipetteArmOperations(string currentEvent, string nextEvent)
        {
            return IsPipetteArmOperation(currentEvent) && IsPipetteArmOperation(nextEvent);
        }

        /// <summary>
        /// 判断是否移液器机械臂操作
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsPipetteArmOperation(string eventName)
        {
            return Regex.IsMatch(eventName, @"^AirPurge_\d+$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Pip_.*Asp.*(?<!_fn)$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Pip_.*Disp.*(?<!_fn)$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 尝试创建异步子程序
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private Tuple<SubroutineModel, SubroutineExecuteModel> TryCreateAsyncSubroutine(string eventName)
        {
            string type = GetAsyncType(eventName);
            return type == null ? null : CreateSubroutine(type, eventName);
        }

        /// <summary>
        /// 创建子程序
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="eventName">待执行的事件名称</param>
        private Tuple<SubroutineModel, SubroutineExecuteModel> CreateSubroutine(string type, string eventName)
        {
            string taskName = $"{type}{asyncRunDict[type]}";
            SubroutineModel subroutineModel = new() { Name = taskName };
            var handledNode = CreateEventNode(eventName, SchedulerParameterModel);
            if (handledNode != null)
            {
                subroutineModel.Children.Add(handledNode);
            }

            SubroutineExecuteModel subroutineExecuteModel = new()
            {
                SubroutineType = SubroutineType.Running,
                TaskName = taskName
            };

            TrackPendingAsyncTask(type, taskName);
            asyncRunDict[type]++;
            return new Tuple<SubroutineModel, SubroutineExecuteModel>(subroutineModel, subroutineExecuteModel);
        }

        /// <summary>
        /// 创建等待子程序执行
        /// </summary>
        private SubroutineExecuteModel CreateWaitSubroutineExecute()
        {
            SubroutineExecuteModel model = new()
            {
                SubroutineType = SubroutineType.Wait,
                TaskName = $"Coat{subroutineIndex}"
            };
            subroutineIndex++;
            return model;
        }

        /// <summary>
        /// 创建等待真空干燥子程序执行
        /// </summary>
        private SubroutineExecuteModel? CreateWaitVcdSubroutineExecute()
        {
            if (pendingVcdTasks.Count == 0)
            {
                return null;
            }

            vcdSubroutineIndex++;
            return new SubroutineExecuteModel
            {
                SubroutineType = SubroutineType.Wait,
                TaskName = pendingVcdTasks.Dequeue()
            };
        }

        /// <summary>
        /// 创建等待转运玻璃子程序执行
        /// </summary>
        private SubroutineExecuteModel CreateWaitTransferGlassSubroutineExecute()
        {
            if (pendingTransferGlassTasks.Count == 0)
            {
                return null;
            }

            transferGlassSubroutineIndex++;
            return new SubroutineExecuteModel
            {
                SubroutineType = SubroutineType.Wait,
                TaskName = pendingTransferGlassTasks.Dequeue()
            };
        }

        /// <summary>
        /// 创建等待转运载具子程序执行
        /// </summary>
        private SubroutineExecuteModel CreateWaitTransferCarrierSubroutineExecute()
        {
            if (pendingTransferCarrierTasks.Count == 0)
            {
                return null;
            }

            transferCarrierSubroutineIndex++;
            return new SubroutineExecuteModel
            {
                SubroutineType = SubroutineType.Wait,
                TaskName = pendingTransferCarrierTasks.Dequeue()
            };
        }

        /// <summary>
        /// 创建等待异步子程序执行
        /// </summary>
        /// <param name="type">类型</param>
        private SubroutineExecuteModel? CreateWaitAsyncSubroutineExecute(string type)
        {
            if (!pendingAsyncTasks.TryGetValue(type, out var pendingTasks) || pendingTasks.Count == 0)
            {
                return null;
            }

            string taskName = pendingTasks.Dequeue();
            asyncWaitDict[type]++;
            return new SubroutineExecuteModel
            {
                SubroutineType = SubroutineType.Wait,
                TaskName = taskName
            };
        }

        /// <summary>
        /// 追踪待处理异步任务
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="taskName">任务名称</param>
        private void TrackPendingAsyncTask(string type, string taskName)
        {
            if (type == "Transfer_Glass")
            {
                pendingTransferGlassTasks.Enqueue(taskName);
                return;
            }

            if (type == "Transfer_Carrier")
            {
                pendingTransferCarrierTasks.Enqueue(taskName);
                return;
            }

            if (type == "VCD")
            {
                pendingVcdTasks.Enqueue(taskName);
                return;
            }

            if (pendingAsyncTasks.TryGetValue(type, out var pendingTasks))
            {
                pendingTasks.Enqueue(taskName);
            }
        }

        /// <summary>
        /// 获取异步类型
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private string GetAsyncType(string eventName)
        {
            if (eventName.Contains("Asp") && !eventName.StartsWith("Antisolvent", StringComparison.OrdinalIgnoreCase)) return "Asp";
            if (eventName.StartsWith("VCD", StringComparison.OrdinalIgnoreCase)) return "VCD";
            if (eventName.StartsWith("Pips", StringComparison.OrdinalIgnoreCase)) return "Pips";
            if (eventName.StartsWith("Coat", StringComparison.OrdinalIgnoreCase)) return "Coat";
            if (eventName.StartsWith("Drop", StringComparison.OrdinalIgnoreCase)) return "Drop";
            if (eventName.Contains("Disp")) return "Disp";
            if (eventName.StartsWith("AirPurge", StringComparison.OrdinalIgnoreCase) || eventName.StartsWith("AirBlow", StringComparison.OrdinalIgnoreCase)) return "AirPurge";
            if (eventName.StartsWith("Film", StringComparison.OrdinalIgnoreCase)) return "Film";
            if (eventName.StartsWith("Transfer_Glass", StringComparison.OrdinalIgnoreCase)) return "Transfer_Glass";
            if (eventName.StartsWith("Transfer_Carrier", StringComparison.OrdinalIgnoreCase)) return "Transfer_Carrier";
            return null;
        }

        /// <summary>
        /// 尝试获取异步等待类型
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="type">类型</param>
        private static bool TryGetAsyncWaitType(string eventName, out string type)
        {
            type = null;

            if (Regex.IsMatch(eventName, @"^Get_tips(_II)?_fn$", RegexOptions.IgnoreCase))
            {
                type = "Pips";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Liquid_Asp_fn$", RegexOptions.IgnoreCase))
            {
                type = "Asp";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Drop.*_fn$", RegexOptions.IgnoreCase))
            {
                type = "Drop";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^(AirPurge|AirBlow).*_fn$", RegexOptions.IgnoreCase))
            {
                type = "AirPurge";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Film.*_fn$", RegexOptions.IgnoreCase))
            {
                type = "Film";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Pip_.*Disp.*_fn$", RegexOptions.IgnoreCase))
            {
                type = "Disp";
                return true;
            }

            return false;
        }

        /// <summary>
        /// 判断是否异步完成阶段事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsAsyncFnEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^(Transfer_Glass|Transfer_Carrier)_.*_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Get_tips(_II)?_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Liquid_Asp_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Coat_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^VCD_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Drop.*_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^(AirPurge|AirBlow).*_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Film.*_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Pip_.*Disp.*_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 创建事件节点
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private TreeNodeBase CreateEventNode(string eventName, SchedulerParameterModel schedulerParameterModel)
        {
            if (eventName.Contains("Asp") && !eventName.StartsWith("Antisolvent", StringComparison.OrdinalIgnoreCase))
            {
                return GetAspirateModel(eventName);
            }

            if (eventName.Contains("Disp"))
            {
                return GetDispenseModel(eventName);
            }

            if (eventName.StartsWith("Pips", StringComparison.OrdinalIgnoreCase))
            {
                return GetGetTipsModel(eventName);
            }

            if (eventName.StartsWith("Drop", StringComparison.OrdinalIgnoreCase))
            {
                return GetDropTipsModel(eventName);
            }

            if (eventName.StartsWith("Transfer_Glass", StringComparison.OrdinalIgnoreCase) || eventName.StartsWith("Transfer_Carrier", StringComparison.OrdinalIgnoreCase))
            {
                return GetTransferModel(eventName);
            }

            if (Regex.IsMatch(eventName, @"^Coat_\d+$"))
            {
                return GetSpinCoatStartModel(eventName, schedulerParameterModel);
            }

            if (eventName.StartsWith("VCD", StringComparison.OrdinalIgnoreCase))
            {
                return GetVacuumFlashModel(eventName);
            }

            if (eventName.StartsWith("AirPurge", StringComparison.OrdinalIgnoreCase) || eventName.StartsWith("AirBlow", StringComparison.OrdinalIgnoreCase))
            {
                return GetAirBlowModel(eventName);
            }

            if (eventName.StartsWith("Film", StringComparison.OrdinalIgnoreCase))
            {
                return GetCameraModel(eventName);
            }

            if (Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+$"))
            {
                return GetStartTimerModel(eventName, schedulerParameterModel);
            }

            if (Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+_fn$"))
            {
                return GetWaitForTimerModel(eventName);
            }

            if (Regex.IsMatch(eventName, @"^WaitTime_\d+$"))
            {
                return GetWaitModel(eventName);
            }

            return null;
        }

        /// <summary>
        /// 获取位置
        /// </summary>
        /// <param name="position">位置</param>
        private string GetPosition(string position)
        {
            return position switch
            {
                "Prep1" => "PreparationArea1",
                "Prep2" => "PreparationArea2",
                "Prep3" => "PreparationArea3",
                "Prep4" => "PreparationArea4",
                "WTZ1" or "Wait1" => "WaitArea1",
                "WTZ2" or "Wait2" => "WaitArea2",
                "WTZ3" or "Wait3" => "WaitArea3",
                "WTZ4" or "Wait4" => "WaitArea4",
                "Transit1" => "TransitArea1",
                "Film1" or "Film2" => "TakePhoto1",
                "Coat1" => "SpinCoat1",
                "Coat2" => "SpinCoat2",
                "VCD1" => "VCD1",
                "VCD2" => "VCD2",
                "Heat1" or "Anneal1" => "HeatStage1",
                "Heat2" or "Anneal2" => "HeatStage2",
                _ => string.Empty
            };
        }

        /// <summary>
        /// 获取转运模型
        /// </summary>
        /// <param name="transferParse">转运解析</param>
        private TransferModel GetTransferModel(string transferParse)
        {
            TransferModel transferModel = new();
            var parts = transferParse.Split('_');
            string pickupType = parts[1];
            string pickupPosition = $"{parts[3]}{parts[5]}";
            string placementPosition = $"{parts[11]}{parts[13]}";

            if (pickupType == "Carrier")
            {
                transferModel.PickUpTypeId = new() { ID = 2, Name = "Carrier" };
                transferModel.PlacementTypeId = new() { ID = 2, Name = "Carrier" };
                transferModel.PickUpPoint = parts[7];
                transferModel.PlaceMentPoint = parts[15];
            }
            else if (pickupType == "Glass")
            {
                transferModel.PickUpTypeId = new() { ID = 1, Name = "Glass" };
                transferModel.PlacementTypeId = new() { ID = 1, Name = "Glass" };
                transferModel.PickUpPoint = parts[9];
                transferModel.PlaceMentPoint = parts[17];
            }

            transferModel.PickUpPosition = GetPosition(pickupPosition);
            transferModel.PlaceMentPosition = GetPosition(placementPosition);
            return transferModel;
        }

        /// <summary>
        /// 获取获取吸头模型
        /// </summary>
        /// <param name="getTipsString">获取吸头字符串</param>
        private GetTipsModel GetGetTipsModel(string getTipsString)
        {
            GetTipsModel getTipsModel = new();
            var parts = getTipsString.Split('_');
            string firstSelectTips = parts[1];
            string secondSelectTips = parts[3];
            string tipType = parts[5];

            for (int i = Convert.ToInt32(firstSelectTips) - 1; i < Convert.ToInt32(secondSelectTips); i++)
            {
                getTipsModel.SelectTips.Add(i);
            }

            getTipsModel.TipTypeId = tipType switch
            {
                "50" => new ShareProperty() { ID = 1, Name = "50µL" },
                "200" => new ShareProperty() { ID = 2, Name = "200µL" },
                "1000" => new ShareProperty() { ID = 3, Name = "1000µL" },
                _ => getTipsModel.TipTypeId
            };

            return getTipsModel;
        }

        /// <summary>
        /// 获取吸液模型
        /// </summary>
        /// <param name="aspirateModelString">吸液模型字符串</param>
        private AspirateModel GetAspirateModel(string aspirateModelString)
        {
            AspirateModel aspirateModel = new() { CurrentMode = InputMode.Single };
            var parts = aspirateModelString.Split('_');
            string selectTips = parts[1];
            string volume = parts[3];
            string labware = parts[7];
            string selectWell = parts[8];

            aspirateModel.LabWare = ResolveAspirateLabWare(labware, SchedulerParameterModel?.AspirateLabWareBySequence);
            aspirateModel.SelectTips.Add(Convert.ToInt32(selectTips) - 1);
            aspirateModel.Volume = ResolveEventVolume(volume, SchedulerParameterModel?.AspirateVolumesBySequence);
            aspirateModel.SelectWell[ResolveAspirateWell(selectWell, SchedulerParameterModel?.AspirateWellBySequence)] = 1;
            aspirateModel.WellOffset = "0";
            return aspirateModel;
        }

        /// <summary>
        /// 获取索引
        /// </summary>
        /// <param name="cell">单元格</param>
        public int GetIndex(string cell)
        {
            if (string.IsNullOrEmpty(cell) || cell.Length < 2)
            {
                throw new ArgumentException("cell格式不正确");
            }

            string colStr = cell.Substring(0, 1).ToUpper();
            string rowStr = cell.Substring(1);
            int col = colStr[0] - 'A';
            int row = int.Parse(rowStr) - 1;
            return row * 8 + col + 1;
        }

        /// <summary>
        /// 获取分液模型
        /// </summary>
        /// <param name="dispenseModelString">分液模型字符串</param>
        private DispenseModel GetDispenseModel(string dispenseModelString)
        {
            DispenseModel dispenseModel = new();
            var parts = dispenseModelString.Split('_');
            string selectTips = parts[1];
            string volume = parts[3];
            string labware = parts[7];

            dispenseModel.SelectTips.Add(Convert.ToInt32(selectTips) - 1);
            dispenseModel.Volume = ResolveEventVolume(volume, SchedulerParameterModel?.DispenseVolumesBySequence);
            dispenseModel.LabWare = "SpinCoat" + labware;
            dispenseModel.SelectWell[1] = 1;
            dispenseModel.WellOffset = "0";
            return dispenseModel;
        }

        /// <summary>
        /// 解析吸液实验器皿
        /// </summary>
        /// <param name="fallbackLabWare">备用反馈实验器皿</param>
        /// <param name="labWareQueue">实验器皿队列</param>
        private static string ResolveAspirateLabWare(string fallbackLabWare, Queue<string> labWareQueue)
        {
            if (labWareQueue != null && labWareQueue.Count > 0)
            {
                var labWare = labWareQueue.Dequeue();
                if (!string.IsNullOrWhiteSpace(labWare))
                {
                    return labWare;
                }
            }

            return fallbackLabWare switch
            {
                "1" => "4ml 96-well Microplate",
                "2" => "12-well Reagent Rack",
                "3" => "6-well Reagent Rack",
                _ => string.Empty
            };
        }

        /// <summary>
        /// 解析吸液孔位
        /// </summary>
        /// <param name="fallbackSelectWell">备用反馈选择孔位</param>
        /// <param name="wellQueue">孔位队列</param>
        private int ResolveAspirateWell(string fallbackSelectWell, Queue<int> wellQueue)
        {
            if (wellQueue != null && wellQueue.Count > 0)
            {
                int well = wellQueue.Dequeue();
                if (well > 0)
                {
                    return well;
                }
            }

            return GetIndex(fallbackSelectWell);
        }

        /// <summary>
        /// 获取气体吹气模型
        /// </summary>
        /// <param name="airBlowModelString">气体吹气模型字符串</param>
        private AirBlowModel GetAirBlowModel(string airBlowModelString)
        {
            AirBlowModel airBlowModel = new();
            var parts = airBlowModelString.Split('_');
            airBlowModel.SelectAirBlow = Convert.ToInt32(parts[1]);
            airBlowModel.BlowTime = 1;
            return airBlowModel;
        }

        /// <summary>
        /// 获取旋涂涂膜启动模型
        /// </summary>
        /// <param name="spinCoatStartModelString">旋涂涂膜启动模型字符串</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private SpinCoatStartModel GetSpinCoatStartModel(string spinCoatStartModelString, SchedulerParameterModel schedulerParameterModel)
        {
            SpinCoatStartModel spinCoatStartModel = new();
            var parts = spinCoatStartModelString.Split('_');
            spinCoatStartModel.SelectSpinCoatId = Convert.ToInt32(parts[1]);

            var spinCoterParams = ResolveSpinCoterParams(schedulerParameterModel);
            if (spinCoterParams.Count > 0)
            {
                spinCoatStartModel.SpinCoterParams = spinCoterParams;
            }

            return spinCoatStartModel;
        }

        /// <summary>
        /// 获取相机模型
        /// </summary>
        /// <param name="cameraModelString">相机模型字符串</param>
        private CameraModel GetCameraModel(string cameraModelString)
        {
            return new CameraModel();
        }

        /// <summary>
        /// 获取释放吸头模型
        /// </summary>
        /// <param name="dropTipsModelString">释放吸头模型字符串</param>
        private DropTipsModel GetDropTipsModel(string dropTipsModelString)
        {
            return new DropTipsModel();
        }

        /// <summary>
        /// 获取真空闪蒸模型
        /// </summary>
        /// <param name="vacuumFlashModelString">真空闪蒸模型字符串</param>
        private VacuumFlashModel GetVacuumFlashModel(string vacuumFlashModelString)
        {
            var parts = vacuumFlashModelString.Split('_');
            var vacuumFlashModel = ResolveVacuumFlash(SchedulerParameterModel) ?? new VacuumFlashModel();
            vacuumFlashModel.SelectVCDId = Convert.ToInt32(parts[1]);

            if (vacuumFlashModel.Pressure == 0 && vacuumFlashModel.Time == 0 && vacuumFlashModel.Temperature == 0)
            {
                vacuumFlashModel.Pressure = 30;
                vacuumFlashModel.Time = 10;
            }

            return vacuumFlashModel;
        }

        /// <summary>
        /// 获取启动计时器模型
        /// </summary>
        /// <param name="startTimerModelString">启动计时器模型字符串</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private StartTimerModel GetStartTimerModel(string startTimerModelString, SchedulerParameterModel schedulerParameterModel)
        {
            var parts = startTimerModelString.Split('_');
            int zoneIndex = int.Parse(parts[4]);
            int levelIndex = int.Parse(parts[6]) - 1;
            int positionIndex = int.Parse(parts[8]) - 1;
            return new StartTimerModel
            {
                TimerId = CreateAnnealTimerId(zoneIndex, positionIndex),
                TimerInterval = ResolveAnnealTimerInterval(zoneIndex, levelIndex, positionIndex, schedulerParameterModel)
            };
        }

        /// <summary>
        /// 解析退火计时器间隔
        /// </summary>
        /// <param name="zoneIndex">区域索引</param>
        /// <param name="levelIndex">等级索引</param>
        /// <param name="positionIndex">位置索引</param>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private static int ResolveAnnealTimerInterval(int zoneIndex, int levelIndex, int positionIndex, SchedulerParameterModel schedulerParameterModel)
        {
            bool useSecondAnneal = zoneIndex == 2;
            bool isIndividual = useSecondAnneal ? schedulerParameterModel.anneal_ind_II : schedulerParameterModel.anneal_ind;
            var individualTimes = useSecondAnneal ? schedulerParameterModel.ind_anneal_time_II : schedulerParameterModel.ind_anneal_time;
            var uniformTime = useSecondAnneal ? schedulerParameterModel.anneal_time_II : schedulerParameterModel.anneal_time;

            if (isIndividual)
            {
                return GetMatrixValue(individualTimes, levelIndex, positionIndex);
            }

            return int.TryParse(uniformTime, out var timerInterval) ? timerInterval : 0;
        }

        /// <summary>
        /// 获取矩阵值
        /// </summary>
        /// <param name="matrix">矩阵</param>
        /// <param name="rowIndex">行索引</param>
        /// <param name="columnIndex">列索引</param>
        private static int GetMatrixValue(List<List<int>> matrix, int rowIndex, int columnIndex)
        {
            if (rowIndex < 0 || columnIndex < 0 || rowIndex >= matrix.Count || columnIndex >= matrix[rowIndex].Count)
            {
                return 0;
            }

            return matrix[rowIndex][columnIndex];
        }

        /// <summary>
        /// 获取等待用于计时器模型
        /// </summary>
        /// <param name="waitForTimerModelString">等待用于计时器模型字符串</param>
        private WaitForTimerModel GetWaitForTimerModel(string waitForTimerModelString)
        {
            var parts = waitForTimerModelString.Split('_');
            int zoneIndex = int.Parse(parts[4]);
            int positionIndex = int.Parse(parts[8]) - 1;
            return new WaitForTimerModel
            {
                TimerId = CreateAnnealTimerId(zoneIndex, positionIndex)
            };
        }

        /// <summary>
        /// 创建退火计时器标识
        /// </summary>
        /// <param name="zoneIndex">区域索引</param>
        /// <param name="positionIndex">位置索引</param>
        private static string CreateAnnealTimerId(int zoneIndex, int positionIndex)
        {
            return (((zoneIndex - 1) * 16) + positionIndex + 1).ToString();
        }

        /// <summary>
        /// 获取等待模型
        /// </summary>
        /// <param name="waitModelString">等待模型字符串</param>
        private WaitModel GetWaitModel(string waitModelString)
        {
            WaitModel waitModel = new();
            var parts = waitModelString.Split('_');
            waitModel.Remaining = int.Parse(parts[1]);
            return waitModel;
        }

        /// <summary>
        /// 解析事件体积
        /// </summary>
        /// <param name="fallbackVolume">备用反馈体积</param>
        /// <param name="volumeQueue">体积队列</param>
        private static int ResolveEventVolume(string fallbackVolume, Queue<int> volumeQueue)
        {
            if (volumeQueue != null && volumeQueue.Count > 0)
            {
                return volumeQueue.Dequeue();
            }

            return Convert.ToInt32(fallbackVolume);
        }

        /// <summary>
        /// 解析旋涂涂膜机参数
        /// </summary>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private static ObservableCollection<AE.MatX.Model.Models.Command.SpinCoterParam> ResolveSpinCoterParams(SchedulerParameterModel schedulerParameterModel)
        {
            if (schedulerParameterModel?.SpinCoterParamsBySequence != null && schedulerParameterModel.SpinCoterParamsBySequence.Count > 0)
            {
                return CloneSpinCoterParams(schedulerParameterModel.SpinCoterParamsBySequence.Dequeue());
            }

            return CloneSpinCoterParams(schedulerParameterModel?.SpinCoterParams);
        }

        /// <summary>
        /// 克隆旋涂涂膜机参数
        /// </summary>
        /// <param name="source">来源</param>
        private static ObservableCollection<AE.MatX.Model.Models.Command.SpinCoterParam> CloneSpinCoterParams(IEnumerable<AE.MatX.Model.Models.Command.SpinCoterParam> source)
        {
            var result = new ObservableCollection<AE.MatX.Model.Models.Command.SpinCoterParam>();
            if (source == null)
            {
                return result;
            }

            foreach (var param in source)
            {
                result.Add(new AE.MatX.Model.Models.Command.SpinCoterParam
                {
                    Speed = param.Speed,
                    Time = param.Time,
                    Acc = param.Acc
                });
            }

            return result;
        }

        /// <summary>
        /// 解析真空闪蒸
        /// </summary>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        private static VacuumFlashModel ResolveVacuumFlash(SchedulerParameterModel schedulerParameterModel)
        {
            if (schedulerParameterModel?.VacuumFlashBySequence != null && schedulerParameterModel.VacuumFlashBySequence.Count > 0)
            {
                return CloneVacuumFlash(schedulerParameterModel.VacuumFlashBySequence.Dequeue());
            }

            return null;
        }

        /// <summary>
        /// 克隆真空闪蒸
        /// </summary>
        /// <param name="source">来源</param>
        private static VacuumFlashModel CloneVacuumFlash(AE.MatX.Model.Models.Command.VacuumFlashModel source)
        {
            if (source == null)
            {
                return null;
            }

            return new VacuumFlashModel
            {
                SelectVCDId = source.SelectVCDId,
                Time = source.Time,
                Pressure = source.Pressure,
                Temperature = source.Temperature,
                IsOpenDoor = source.IsOpenDoor
            };
        }

        /// <summary>
        /// 处理流程吸头按体积
        /// </summary>
        /// <param name="recipeParameters">用于生成移液操作的配方参数集合</param>
        private void ProcessTipsByVolume(List<RecipeParameter> recipeParameters)
        {
            var tipGroups = new Dictionary<TipTypeEnum, List<int>>();

            for (int i = 0; i < recipeParameters.Count; i++)
            {
                TipTypeEnum tipType = recipeParameters[i].Volum switch
                {
                    < 50 => TipTypeEnum.Fifty,
                    >= 50 and < 200 => TipTypeEnum.TwoHundred,
                    _ => TipTypeEnum.Thousand
                };

                if (!tipGroups.ContainsKey(tipType))
                {
                    tipGroups[tipType] = new List<int>();
                }

                tipGroups[tipType].Add(i);
            }

            foreach (var group in tipGroups)
            {
                GetTipsModel getTipsModel = new()
                {
                    TipTypeId = group.Key switch
                    {
                        TipTypeEnum.Fifty => new ShareProperty { ID = 1, Name = "50µL" },
                        TipTypeEnum.TwoHundred => new ShareProperty { ID = 2, Name = "200µL" },
                        _ => new ShareProperty { ID = 3, Name = "1000µL" }
                    }
                };

                foreach (var tip in group.Value)
                {
                    getTipsModel.SelectTips.Add(tip);
                }

                recipeNodes.Add(getTipsModel);
            }
        }

        /// <summary>
        /// 处理流程吸液按来源
        /// </summary>
        /// <param name="recipeParameters">用于生成移液操作的配方参数集合</param>
        private void ProcessAspirateBySource(List<RecipeParameter> recipeParameters)
        {
            var sourceGroups = recipeParameters
                .Select((param, index) => new { Parameter = param, Index = index })
                .GroupBy(x => new { x.Parameter.SourceLabware, x.Parameter.SourceWell })
                .ToList();

            foreach (var group in sourceGroups)
            {
                AspirateModel aspirateModel = new()
                {
                    LabWare = MapLabware(group.Key.SourceLabware),
                    CurrentMode = InputMode.Multiple
                };

                aspirateModel.SelectWell[group.Key.SourceWell] = 0;
                aspirateModel.Volumes.Clear();

                foreach (var item in group)
                {
                    aspirateModel.SelectTips.Add(item.Index);
                    aspirateModel.SelectWell[group.Key.SourceWell]++;
                    aspirateModel.Volumes.Add(ToRecipeVolume(item.Parameter.Volum));
                }

                recipeNodes.Add(aspirateModel);
            }
        }

        /// <summary>
        /// 处理流程分液按目标
        /// </summary>
        /// <param name="recipeParameters">用于生成移液操作的配方参数集合</param>
        private void ProcessDispenseByDestination(List<RecipeParameter> recipeParameters)
        {
            var destinationGroups = recipeParameters
                .Select((param, index) => new { Parameter = param, Index = index })
                .GroupBy(x => new { x.Parameter.DestinationLabware, x.Parameter.DestinationWell })
                .ToList();

            foreach (var group in destinationGroups)
            {
                DispenseModel dispenseModel = new()
                {
                    LabWare = MapLabware(group.Key.DestinationLabware),
                    CurrentMode = InputMode.Multiple
                };

                dispenseModel.Volumes.Clear();

                foreach (var item in group)
                {
                    dispenseModel.SelectTips.Add(item.Index);
                    dispenseModel.SelectWell[item.Parameter.DestinationWell] = group.Count();
                    dispenseModel.Volumes.Add(ToRecipeVolume(item.Parameter.Volum));
                }

                recipeNodes.Add(dispenseModel);
            }
        }

        /// <summary>
        /// 映射实验器皿
        /// </summary>
        /// <param name="labware">实验器皿</param>
        private static int ToRecipeVolume(decimal volume)
        {
            if (volume <= 0 || volume > 1000 || decimal.Truncate(volume) != volume)
                throw new ArgumentException("配液执行当前仅支持 1 至 1000 的整数体积，不能截断小数体积。");
            return checked((int)volume);
        }

        private static string MapLabware(string labware)
        {
            return labware switch
            {
                "96_Well_2ml_Microplate" => "4ml 96-well Microplate",
                "15_Well_4ml_Bottle" => "12-well Reagent Rack",
                "6_Well_20ml_Bottle" => "6-well Reagent Rack",
                _ => labware
            };
        }
    }
}
