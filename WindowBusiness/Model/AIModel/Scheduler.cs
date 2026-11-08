using System.Linq;
using System.Diagnostics;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    Scheduler
    ///功能描述:  封装调度器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装调度器的数据及相关操作
    /// </summary>
    public class Scheduler
    {
        /// <summary>
        /// 保存模型
        /// </summary>
        private readonly SchedulingModel _model;
        /// <summary>
        /// 保存智能调度控制器
        /// </summary>
        private readonly IAiController _aiController;
        /// <summary>
        /// 保存状态转换映射
        /// </summary>
        private readonly Dictionary<int, StateTransition> _transitionMap;
        /// <summary>
        /// 保存退火等待转运计划按锚点状态
        /// </summary>
        private readonly Dictionary<int, WftTranPlan> _wftTranPlansByAnchorState;
        /// <summary>
        /// 保存真空干燥转运计划按锚点状态
        /// </summary>
        private readonly Dictionary<int, VcdTransPlan> _vcdTransPlansByAnchorState;
        /// <summary>
        /// 保存涂膜退火计时器计划按涂膜完成阶段状态
        /// </summary>
        private readonly Dictionary<int, CoatAnnealTimerPlan> _coatAnnealTimerPlansByCoatFnState;
        /// <summary>
        /// 保存真空干燥转运转运完成阶段事件
        /// </summary>
        private readonly HashSet<string> _vcdTransTransferFnEvents;
        /// <summary>
        /// 保存已处理状态
        /// </summary>
        private readonly HashSet<int> _consumedStates;
        /// <summary>
        /// 保存为退火等待转运锚点预留的退火完成状态
        /// </summary>
        private readonly HashSet<int> _reservedWftTranAnnealFnStates;

        /// <summary>
        /// 初始化调度器的新实例
        /// </summary>
        /// <param name="model">模型</param>
        /// <param name="aiController">智能调度控制器</param>
        public Scheduler(SchedulingModel model, IAiController aiController)
        {
            _model = model;
            _aiController = aiController;
            _transitionMap = BuildTransitionMap(model.Transitions);
            _wftTranPlansByAnchorState = BuildWftTranPlanMap(model.WftTranPlans);
            _vcdTransPlansByAnchorState = BuildVcdTransPlanMap(model.VcdTransPlans);
            _coatAnnealTimerPlansByCoatFnState = BuildCoatAnnealTimerPlanMap(model.CoatAnnealTimerPlans);
            _vcdTransTransferFnEvents = BuildVcdTransTransferFnEventSet(_vcdTransPlansByAnchorState.Values);
            _consumedStates = new HashSet<int>();
            _reservedWftTranAnnealFnStates = BuildReservedWftTranAnnealFnStateSet(_wftTranPlansByAnchorState.Values, _transitionMap);
        }

        /// <summary>
        /// 初始化调度器的新实例
        /// </summary>
        /// <param name="aiController">智能调度控制器</param>
        public Scheduler(IAiController aiController)
        {
            _aiController = aiController;
            _transitionMap = new Dictionary<int, StateTransition>();
            _wftTranPlansByAnchorState = new Dictionary<int, WftTranPlan>();
            _vcdTransPlansByAnchorState = new Dictionary<int, VcdTransPlan>();
            _coatAnnealTimerPlansByCoatFnState = new Dictionary<int, CoatAnnealTimerPlan>();
            _vcdTransTransferFnEvents = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _consumedStates = new HashSet<int>();
            _reservedWftTranAnnealFnStates = new HashSet<int>();
        }

        /// <summary>
        /// 构建状态转换映射
        /// </summary>
        /// <param name="transitions">状态转换</param>
        private static Dictionary<int, StateTransition> BuildTransitionMap(IEnumerable<StateTransition> transitions)
        {
            return transitions.ToDictionary(x => x.CurrentState);
        }

        /// <summary>
        /// 构建退火等待转运预留退火完成状态集合
        /// </summary>
        private static HashSet<int> BuildReservedWftTranAnnealFnStateSet(
            IEnumerable<WftTranPlan> plans,
            Dictionary<int, StateTransition> transitions)
        {
            var reservedStates = new HashSet<int>();
            foreach (var plan in plans)
            {
                if (plan.AnnealFnTransitionState <= 0
                    || plan.AnnealFnTransitionState >= plan.AnchorTransitionState
                    || !transitions.TryGetValue(plan.AnchorTransitionState, out var anchor)
                    || (!string.IsNullOrWhiteSpace(plan.AnchorEvent)
                        && !string.Equals(anchor.Event, plan.AnchorEvent, StringComparison.OrdinalIgnoreCase))
                    || (plan.AnchorOriginalState > 0 && anchor.OriginalState != plan.AnchorOriginalState)
                    || (string.IsNullOrWhiteSpace(plan.TransferEvent)
                        && !transitions.ContainsKey(plan.TransferTransitionState))
                    || !transitions.TryGetValue(plan.AnnealFnTransitionState, out var transition)
                    || !string.Equals(transition.Event, plan.AnnealFnEvent, StringComparison.OrdinalIgnoreCase)
                    || (plan.AnnealFnOriginalState > 0 && transition.OriginalState != plan.AnnealFnOriginalState))
                {
                    continue;
                }

                reservedStates.Add(transition.CurrentState);
            }

            return reservedStates;
        }

        /// <summary>
        /// 构建退火等待转运计划映射
        /// </summary>
        /// <param name="plans">计划</param>
        private static Dictionary<int, WftTranPlan> BuildWftTranPlanMap(IEnumerable<WftTranPlan> plans)
        {
            return plans
                .Where(x => x.AnchorTransitionState > 0
                    && ((x.AnnealFnTransitionState > 0 && x.TransferTransitionState > 0)
                        || (x.AnnealFnOriginalState > 0 && x.TransferOriginalState > 0
                            && !string.IsNullOrWhiteSpace(x.AnnealFnEvent)
                            && !string.IsNullOrWhiteSpace(x.TransferEvent)))
                    && !string.IsNullOrWhiteSpace(x.TransferFnEvent))
                .GroupBy(x => x.AnchorTransitionState)
                .ToDictionary(x => x.Key, x => x.First());
        }

        /// <summary>
        /// 构建真空干燥转运计划映射
        /// </summary>
        /// <param name="plans">计划</param>
        private static Dictionary<int, VcdTransPlan> BuildVcdTransPlanMap(IEnumerable<VcdTransPlan> plans)
        {
            return plans
                .Where(x => x.AnchorTransitionState > 0
                    && x.VcdFnTransitionState > 0
                    && x.TransferTransitionState > 0
                    && !string.IsNullOrWhiteSpace(x.TransferFnEvent))
                .GroupBy(x => x.AnchorTransitionState)
                .ToDictionary(x => x.Key, x => x.First());
        }

        /// <summary>
        /// 构建涂膜退火计时器计划映射
        /// </summary>
        /// <param name="plans">计划</param>
        private static Dictionary<int, CoatAnnealTimerPlan> BuildCoatAnnealTimerPlanMap(IEnumerable<CoatAnnealTimerPlan> plans)
        {
            return plans
                .Where(x => x.CoatFnTransitionState > 0 && x.AnnealTimerTransitionState > 0)
                .GroupBy(x => x.CoatFnTransitionState)
                .ToDictionary(x => x.Key, x => x.First());
        }

        /// <summary>
        /// 构建真空干燥转运转运完成阶段事件设置
        /// </summary>
        /// <param name="plans">计划</param>
        private static HashSet<string> BuildVcdTransTransferFnEventSet(IEnumerable<VcdTransPlan> plans)
        {
            return plans
                .Where(x => !string.IsNullOrWhiteSpace(x.TransferFnEvent))
                .Select(x => x.TransferFnEvent)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 执行配方调度
        /// </summary>
        /// <param name="recipeParameters">用于生成移液操作的配方参数集合</param>
        public ObservableCollection<TreeNodeBase> ExecuteRecipeSchedule(List<RecipeParameter> recipeParameters)
        {
            ObservableCollection<TreeNodeBase> recipeNodes = new();
            foreach (var recipeParameter in recipeParameters.Chunk(8))
            {
                _aiController.ExecuteRecipeEvent(recipeParameter.ToList(), out recipeNodes);
            }

            return recipeNodes;
        }

        /// <summary>
        /// 执行调度
        /// </summary>
        /// <param name="schedulerParameterModel">调度过程使用的参数配置</param>
        public ObservableCollection<TreeNodeBase> ExecuteSchedule(SchedulerParameterModel schedulerParameterModel)
        {
            int currentState = _model.InitialState;
            ObservableCollection<TreeNodeBase> treeNodes = new();

            while (currentState != _model.MarkedState && _transitionMap.TryGetValue(currentState, out var currentTransition))
            {
                if (_reservedWftTranAnnealFnStates.Contains(currentState))
                {
                    currentState = currentTransition.NextState;
                    continue;
                }

                if (_consumedStates.Contains(currentTransition.CurrentState))
                {
                    currentState = currentTransition.NextState;
                    continue;
                }

                var hasNextTransition = _transitionMap.TryGetValue(currentTransition.NextState, out var nextTransition);
                nextTransition ??= new StateTransition
                {
                    CurrentState = currentTransition.NextState,
                    Event = "End",
                    NextState = currentTransition.NextState + 1
                };

                try
                {
                    ApplyExecutionContexts(currentTransition, nextTransition);
                    if (_consumedStates.Contains(nextTransition.CurrentState))
                    {
                        nextTransition = FindNextUnconsumedTransition(nextTransition) ?? nextTransition;
                    }

                    // 预留的退火完成事件必须在锚点作为当前事件执行，避免前瞻提前消费锚点。
                    if (_wftTranPlansByAnchorState.TryGetValue(nextTransition.CurrentState, out var nextPlan)
                        && _reservedWftTranAnnealFnStates.Contains(nextPlan.AnnealFnTransitionState))
                    {
                        nextTransition = new StateTransition
                        {
                            CurrentState = currentTransition.NextState,
                            Event = "End",
                            NextState = currentTransition.NextState
                        };
                    }

                    if (!_aiController.ExecuteEvent(currentTransition, nextTransition, out currentState, out treeNodes, schedulerParameterModel))
                    {
                        break;
                    }

                    if (!hasNextTransition && currentState == currentTransition.NextState)
                    {
                        currentState = _model.MarkedState;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error executing event {currentTransition.Event}: {ex.Message}");
                    throw;
                }
            }

            return treeNodes;
        }

        /// <summary>
        /// 根据当前及下一状态转换设置退火、真空干燥和移液流程的执行上下文
        /// </summary>
        /// <param name="currentTransition">当前执行的状态转换</param>
        /// <param name="nextTransition">下一步执行的状态转换</param>
        private void ApplyExecutionContexts(StateTransition currentTransition, StateTransition nextTransition)
        {
            var wft = FindWftPlan(currentTransition);
            _aiController.SetWftTranBeforeCurrentEventContext(wft?.AnnealTransition, wft?.TransferTransition, null, null);
            _aiController.SetAnnealTransferBeforeAirPurgeEndContext(wft == null && IsAnnealTransferBeforeAirPurge(currentTransition, nextTransition));
            ConsumeWftTransitions(wft?.AnnealTransition, wft?.TransferTransition, wft?.TransferFnTransition);

            var vcd = FindVcdPlan(currentTransition);
            _aiController.SetVcdTransBeforeCurrentEventContext(vcd?.VcdFnTransition, vcd?.TransferTransition, vcd?.TransferFnTransition, vcd?.TransferFnEvent);
            Consume(vcd?.VcdFnTransition, vcd?.TransferTransition);

            var pipsTransfer = FindTransferInsidePipsScope(currentTransition);
            _aiController.SetTransferInsidePipsScopeContext(pipsTransfer);
            Consume(pipsTransfer);

            var coatTimer = FindCoatAnnealTimer(currentTransition);
            _aiController.SetAnnealTimerBeforeCoatWaitContext(coatTimer);
            Consume(coatTimer);

            var afterVcdTimer = FindAnnealTimerAfterVcdTransferWait(currentTransition);
            _aiController.SetAnnealTimerAfterVcdTransWaitContext(afterVcdTimer);
            Consume(afterVcdTimer);
        }

        /// <summary>
        /// 查找退火等待计划状态转换
        /// </summary>
        /// <param name="state">状态</param>
        private StateTransition? FindWftPlanTransition(int state)
        {
            if (!_wftTranPlansByAnchorState.TryGetValue(state, out var plan)) return null;
            return GetTransition(plan.AnnealFnTransitionState);
        }

        /// <summary>
        /// 查找退火等待计划
        /// </summary>
        /// <param name="current">当前</param>
        private (StateTransition? AnnealTransition, StateTransition? TransferTransition, StateTransition? TransferFnTransition, string? TransferFnEvent)? FindWftPlan(StateTransition current)
        {
            if (!_wftTranPlansByAnchorState.TryGetValue(current.CurrentState, out var plan)) return null;
            var anneal = ResolveWftTransition(plan.AnnealFnTransitionState, plan.AnnealFnOriginalState, plan.AnnealFnEvent);
            var transfer = ResolveWftTransition(plan.TransferTransitionState, plan.TransferOriginalState, plan.TransferEvent);
            if (anneal == null || transfer == null || IsWftTransitionConsumed(anneal) || IsWftTransitionConsumed(transfer)) return null;
            if (plan.StartsAfterCoatStart) return (anneal, transfer, null, string.Empty);
            return (anneal, transfer, GetTransition(plan.TransferFnTransitionState), plan.TransferFnEvent);
        }

        /// <summary>
        /// 解析退火等待状态转换
        /// </summary>
        /// <param name="transitionState">状态转换状态</param>
        /// <param name="originalState">原始状态</param>
        /// <param name="eventName">待执行的事件名称</param>
        private StateTransition? ResolveWftTransition(int transitionState, int originalState, string eventName)
        {
            if (transitionState > 0 && _transitionMap.TryGetValue(transitionState, out var transition)
                && (transition.OriginalState == 0 || transition.OriginalState == originalState)
                && (string.IsNullOrWhiteSpace(eventName) || string.Equals(transition.Event, eventName, StringComparison.OrdinalIgnoreCase)))
            {
                return transition;
            }

            return string.IsNullOrWhiteSpace(eventName)
                ? null
                : new StateTransition { CurrentState = 0, OriginalState = originalState, Event = eventName, NextState = 0 };
        }

        /// <summary>
        /// 判断是否退火等待状态转换已处理
        /// </summary>
        /// <param name="transition">状态转换</param>
        private bool IsWftTransitionConsumed(StateTransition transition)
        {
            // 回退事件使用原始状态编号，不能与重编号后的状态消费集合混用
            return ReferenceEquals(GetTransition(transition.CurrentState), transition)
                && _consumedStates.Contains(transition.CurrentState);
        }

        /// <summary>
        /// 标记已处理退火等待状态转换
        /// </summary>
        /// <param name="transitions">状态转换</param>
        private void ConsumeWftTransitions(params StateTransition?[] transitions)
        {
            foreach (var transition in transitions)
            {
                if (transition != null && ReferenceEquals(GetTransition(transition.CurrentState), transition))
                {
                    _consumedStates.Add(transition.CurrentState);
                }
            }
        }

        /// <summary>
        /// 查找真空干燥计划
        /// </summary>
        /// <param name="current">当前</param>
        private (StateTransition? VcdFnTransition, StateTransition? TransferTransition, StateTransition? TransferFnTransition, string? TransferFnEvent)? FindVcdPlan(StateTransition current)
        {
            if (!_vcdTransPlansByAnchorState.TryGetValue(current.CurrentState, out var plan)) return null;
            var vcd = GetTransition(plan.VcdFnTransitionState);
            var transfer = GetTransition(plan.TransferTransitionState);
            if (vcd == null || transfer == null
                || _consumedStates.Contains(vcd.CurrentState)
                || _consumedStates.Contains(transfer.CurrentState)) return null;
            return (vcd, transfer, GetTransition(plan.TransferFnTransitionState), plan.TransferFnEvent);
        }

        /// <summary>
        /// 查找涂膜退火计时器
        /// </summary>
        /// <param name="current">当前</param>
        private StateTransition? FindCoatAnnealTimer(StateTransition current)
        {
            if (!_coatAnnealTimerPlansByCoatFnState.TryGetValue(current.CurrentState, out var plan)
                || IsVcdTransTransferFnEvent(plan)
                || !_transitionMap.TryGetValue(plan.AnnealTimerTransitionState, out var annealTimerTransition)
                || _consumedStates.Contains(annealTimerTransition.CurrentState))
            {
                return null;
            }

            return annealTimerTransition;
        }

        /// <summary>
        /// 查找退火计时器之后真空干燥转运等待
        /// </summary>
        /// <param name="current">当前</param>
        private StateTransition? FindAnnealTimerAfterVcdTransferWait(StateTransition current)
        {
            foreach (var plan in _coatAnnealTimerPlansByCoatFnState.Values)
            {
                if (!IsVcdTransTransferFnEvent(plan)
                    || !IsSameTransferFn(plan, current)
                    || !_transitionMap.TryGetValue(plan.AnnealTimerTransitionState, out var annealTimerTransition)
                    || _consumedStates.Contains(annealTimerTransition.CurrentState))
                {
                    continue;
                }

                return annealTimerTransition;
            }

            return null;
        }

        private bool IsVcdTransTransferFnEvent(CoatAnnealTimerPlan coatTimerPlan)
        {
            if (coatTimerPlan.TransferFnTransitionState <= 0 && coatTimerPlan.TransferFnOriginalState <= 0)
            {
                return IsVcdTransTransferFnEvent(coatTimerPlan.TransferFnEvent);
            }

            foreach (var plan in _vcdTransPlansByAnchorState.Values)
            {
                if (coatTimerPlan.TransferFnTransitionState > 0 && plan.TransferFnTransitionState > 0)
                {
                    if (coatTimerPlan.TransferFnTransitionState == plan.TransferFnTransitionState
                        && string.Equals(coatTimerPlan.TransferFnEvent, plan.TransferFnEvent, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }

                    continue;
                }

                if (coatTimerPlan.TransferFnOriginalState > 0 && plan.TransferFnOriginalState > 0)
                {
                    if (coatTimerPlan.TransferFnOriginalState == plan.TransferFnOriginalState
                        && string.Equals(coatTimerPlan.TransferFnEvent, plan.TransferFnEvent, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }

                    continue;
                }
            }

            return false;
        }

        private bool IsVcdTransTransferFnEvent(string transferFnEvent)
        {
            return !string.IsNullOrWhiteSpace(transferFnEvent)
                && _vcdTransTransferFnEvents.Contains(transferFnEvent);
        }

        private static bool IsSameTransferFn(CoatAnnealTimerPlan plan, StateTransition currentTransition)
        {
            if (plan.TransferFnTransitionState > 0)
            {
                return plan.TransferFnTransitionState == currentTransition.CurrentState;
            }

            if (plan.TransferFnOriginalState > 0)
            {
                return currentTransition.OriginalState > 0
                    && plan.TransferFnOriginalState == currentTransition.OriginalState
                    && string.Equals(plan.TransferFnEvent, currentTransition.Event, StringComparison.OrdinalIgnoreCase);
            }

            return string.Equals(plan.TransferFnEvent, currentTransition.Event, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 查找转运内部移液作用域
        /// </summary>
        /// <param name="current">当前</param>
        private StateTransition? FindTransferInsidePipsScope(StateTransition current)
        {
            if (!Regex.IsMatch(current.Event, @"^Pips_.*Get.*tips$", RegexOptions.IgnoreCase)) return null;

            for (var state = current.NextState; _transitionMap.TryGetValue(state, out var transition); state = transition.NextState)
            {
                if (Regex.IsMatch(transition.Event, @"^Get_tips(_II)?_fn$", RegexOptions.IgnoreCase)
                    || IsPipsScopeBoundary(transition.Event)) return null;
                if (Regex.IsMatch(transition.Event, @"^Transfer_Glass_.*(?<!_fn)$", RegexOptions.IgnoreCase)
                    && GetTransitionByEvent(transition.Event + "_fn", transition.NextState) != null)
                {
                    return transition;
                }
            }

            return null;
        }

        private static bool IsPipsScopeBoundary(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Pips_.*Get.*tips$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Pip_.*Asp.*(?<!_fn)$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Pip_.*Disp.*(?<!_fn)$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^AirPurge_\d+$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Coat_\d+$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^VCD_\d+$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Drop_tips$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 从指定起始状态查找与事件名称匹配的状态转换
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="startState">查找开始的状态编号</param>
        private StateTransition? GetTransitionByEvent(string eventName, int startState)
        {
            for (var state = startState; _transitionMap.TryGetValue(state, out var transition); state = transition.NextState)
            {
                if (string.Equals(transition.Event, eventName, StringComparison.OrdinalIgnoreCase)) return transition;
            }

            return null;
        }

        /// <summary>
        /// 获取状态转换
        /// </summary>
        /// <param name="state">状态</param>
        private StateTransition? GetTransition(int state)
        {
            return state > 0 && _transitionMap.TryGetValue(state, out var transition) ? transition : null;
        }

        /// <summary>
        /// 标记已处理
        /// </summary>
        /// <param name="transitions">状态转换</param>
        private void Consume(params StateTransition?[] transitions)
        {
            foreach (var transition in transitions)
            {
                if (transition != null) _consumedStates.Add(transition.CurrentState);
            }
        }

        /// <summary>
        /// 查找下一项未处理状态转换
        /// </summary>
        /// <param name="transition">状态转换</param>
        private StateTransition? FindNextUnconsumedTransition(StateTransition transition)
        {
            for (var state = transition.CurrentState; _transitionMap.TryGetValue(state, out var candidate); state = candidate.NextState)
            {
                if (!_consumedStates.Contains(candidate.CurrentState)) return candidate;
            }

            return null;
        }

        /// <summary>
        /// 判断是否退火转运之前气体吹扫
        /// </summary>
        /// <param name="current">当前</param>
        /// <param name="next">下一项</param>
        private bool IsAnnealTransferBeforeAirPurge(StateTransition current, StateTransition next)
        {
            if (!Regex.IsMatch(current.Event, @"^Anneal_in_Anneal_.*_fn$", RegexOptions.IgnoreCase)
                || !Regex.IsMatch(next.Event, @"^Transfer_Glass_", RegexOptions.IgnoreCase)) return false;

            for (var state = next.NextState; _transitionMap.TryGetValue(state, out var transition); state = transition.NextState)
            {
                if (Regex.IsMatch(transition.Event, @"^AirPurge_\d+(_fn)?$", RegexOptions.IgnoreCase)) return true;
                if (Regex.IsMatch(transition.Event, @"^Time_\d+_second$", RegexOptions.IgnoreCase)
                    || Regex.IsMatch(transition.Event, @"^Transfer_Glass_.*_fn$", RegexOptions.IgnoreCase)) return false;
            }

            return false;
        }
    }
}
