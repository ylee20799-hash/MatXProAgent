using AE.MatX.Model;
using AE.MatX.Common.Helper;
using Dm.util;
using WindowBusiness.Model;
using System.Collections.ObjectModel;
using AE.MatX.DataAccess.Dal.Services;
using WindowBusiness.Model.LogicCommandsModel;
using WindowBusiness.Model.PGACommandsModel;
using AE.MatX.Model.Enums;
using WindowBusiness.Enums;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

/*****************************************************************************
///类名称:    TreeHelper
///功能描述:  提供树形辅助工具的辅助操作
///创建作者:  许飞龙
///创建时间:  2026-10-14
///修改描述:  补充代码注释
///修改作者:  许飞龙
///修改日期:  2026-10-14
///版权所有(c):四川高熵科技有限公司
*****************************************************************************/
/// <summary>
/// 提供树形辅助工具的辅助操作
/// </summary>
public static class TreeHelper<T> where T : TreeNodeBase
{

    #region 主要函数

    /// <summary>
    /// 递归查找目标节点在根节点中的层级（根节点为第0层）
    /// </summary>
    /// <param name="root">当前搜索的根节点</param>
    /// <param name="targetNode">目标节点</param>
    /// <param name="currentLevel">当前层级（默认0）</param>
    /// <returns>目标节点的层级，未找到返回-1</returns>
    public static int FindNodeLevel(TreeNodeBase root, TreeNodeBase targetNode, int currentLevel = 0)
    {
        if (root == null || targetNode == null)
            return -1;

        // 如果当前节点就是目标节点，返回当前层级
        if (root == targetNode)
            return currentLevel;

        // 遍历子节点，递归查找
        foreach (var child in root.Children)
        {
            int level = FindNodeLevel(child, targetNode, currentLevel + 1);
            if (level != -1)  // 找到目标节点
                return level;
        }
        return -1;  // 未找到
    }

    /// <summary>
    /// 在根节点中搜索指定节点，并返回其父节点
    /// </summary>
    /// <param name="root">根节点</param>
    /// <param name="targetNode">要搜索的目标节点</param>
    /// <returns>目标节点的父节点，如果未找到则返回null</returns>
    public static TreeNodeBase FindParentNode(TreeNodeBase root, TreeNodeBase targetNode)
    {
        // 检查参数有效性
        if (root == null || targetNode == null)
            return null;

        // 如果根节点就是要找的节点，则没有父节点
        if (root == targetNode)
            return null;

        // 遍历根节点的直接子节点
        foreach (var child in root.Children)
        {
            // 如果直接子节点就是要找的节点，则根节点就是父节点
            if (child == targetNode)
            {
                return root;
            }

            // 递归在子节点的子树中查找
            var parent = FindParentNode(child, targetNode);
            if (parent != null)
            {
                return parent;
            }
        }
        // 未找到目标节点
        return null;
    }

    /// <summary>
    /// 获取所有T类型的节点及其子节点
    /// </summary>
    public static List<TreeNodeBase> GetAllTypeNodes(TreeNodeBase node)
    {
        var result = new List<TreeNodeBase>();
        if (node is T)
        {
            // 如果是 T，收集它和所有子节点
            result.Add(node);
            foreach (var child in node.Children)
            {
                result.AddRange(GetAllTypeNodes(child));
            }
        }
        else
        {
            // 否则只遍历子节点
            foreach (var child in node.Children)
            {
                result.AddRange(GetAllTypeNodes(child));
            }
        }

        return result;
    }

    /// <summary>
    /// 设置结构化数据忽略
    /// </summary>
    /// <param name="nodes">节点</param>
    /// <param name="isJsonIgnore">是否结构化数据忽略</param>
    public static void SetJsonIgnore(ObservableCollection<TreeNodeBase> nodes, bool isJsonIgnore)
    {
        foreach (var node in nodes)
        {
            node.ShouldSerializeChildren = isJsonIgnore;
            if (node.Children.Any())
            {
                SetJsonIgnore(node.Children, isJsonIgnore);
            }
        }
    }
    /// <summary>
    /// 获取任务名称
    /// </summary>
    /// <param name="nodes">节点</param>
    public static IList<string> GetTaskNames(ObservableCollection<TreeNodeBase> nodes)
    {
        List<string> names = new List<string>();
        foreach (var node in nodes)
        {
            if (node is SubroutineModel subroutine)
            {
                names.add(subroutine.Name);
            }
            if (node.Children.Any())
            {
                names.AddRange(GetTaskNames(node.Children));
            }
        }
        return names;
    }

    /// <summary>
    /// 获取时间名称
    /// </summary>
    /// <param name="nodes">节点</param>
    public static IList<string> GetTimeNames(ObservableCollection<TreeNodeBase> nodes)
    {
        List<string> names = new List<string>();
        foreach (var node in nodes)
        {
            if (node is StartTimerModel subroutine)
            {
                names.add(subroutine.TimerId.toString());
            }
            if (node.Children.Any())
            {
                names.AddRange(GetTimeNames(node.Children));
            }
        }
        return names;
    }
    /// <summary>
    /// 获取变量模型
    /// </summary>
    /// <param name="nodes">节点</param>
    public static IList<VariableModel> GetVariableModels(ObservableCollection<TreeNodeBase> nodes)
    {
        List<VariableModel> VariableInfos = new List<VariableModel>();
        foreach (var node in nodes)
        {
            switch (node)
            {
                case LoopModel:
                    VariableModel variableForLoopModel = new VariableModel();
                    variableForLoopModel.Name = (node as LoopModel).VariableName;
                    variableForLoopModel.Type = VariableType.Int;
                    variableForLoopModel.Value = (node as LoopModel).Iterations;
                    VariableInfos.Add(variableForLoopModel);
                    break;
                case UserInputModel:
                    VariableModel variableForUserInputModel = new VariableModel();
                    variableForUserInputModel.Name = (node as UserInputModel).InPutName;
                    variableForUserInputModel.Type = VariableType.Int;
                    variableForUserInputModel.Value = (node as UserInputModel).InPutValue;
                    VariableInfos.Add(variableForUserInputModel);
                    break;
                case SetVariableModel:
                    VariableModel variableForSetVariableModel = new VariableModel();
                    variableForSetVariableModel.Name = (node as SetVariableModel).VariableName;
                    variableForSetVariableModel.Type = VariableType.Int;
                    variableForSetVariableModel.Value = (node as SetVariableModel).VariableValue;
                    VariableInfos.Add(variableForSetVariableModel);
                    break;
            }
            if (node.Children.Any())
            {
                VariableInfos.AddRange(GetVariableModels(node.Children));
            }
        }
        return VariableInfos;
    }
    /// <summary>
    /// 判断是否总线已执行
    /// </summary>
    /// <param name="nodes">节点</param>
    public static bool IsCanExecuted(ObservableCollection<TreeNodeBase> nodes) =>
        IsCanExecuted(nodes, out _);

    /// <summary>
    /// 校验所有节点并返回供界面展示的摘要；完整失败明细写入脚本日志。
    /// </summary>
    public static bool IsCanExecuted(ObservableCollection<TreeNodeBase> nodes, out string failureMessage)
    {
        ValidateContext(nodes);
        var failures = new List<string>();
        CollectVerificationFailures(nodes, "主流程", failures);
        if (failures.Count == 0)
        {
            failureMessage = string.Empty;
            return true;
        }

        string summary = $"校验未通过，共 {failures.Count} 个节点存在问题，已禁止启动。";
        // 单条日志只占一行，避免现有日志面板截断换行后的具体原因。
        MyLogHelper.Script(summary, LoggerTypeEnum.Warning, DelegateCenter.AddLog != null);
        foreach (string failure in failures)
            MyLogHelper.Script("[节点校验失败] " + failure, LoggerTypeEnum.Warning, DelegateCenter.AddLog != null);

        const int previewCount = 5;
        failureMessage = summary + Environment.NewLine + Environment.NewLine
            + string.Join(Environment.NewLine + Environment.NewLine, failures.Take(previewCount))
            + Environment.NewLine + Environment.NewLine
            + (failures.Count > previewCount ? "其余错误及完整详情请查看脚本日志。" : "完整详情已写入脚本日志。");
        return false;
    }

    private static void CollectVerificationFailures(IEnumerable<TreeNodeBase> nodes, string parentPath, List<string> failures)
    {
        int index = 0;
        foreach (var node in nodes)
        {
            string label = node switch
            {
                GroupModel group when !string.IsNullOrWhiteSpace(group.Comment) => group.Comment,
                SubroutineModel subroutine when !string.IsNullOrWhiteSpace(subroutine.Name) => subroutine.Name,
                _ => string.IsNullOrWhiteSpace(node.ExpanderTag) ? node.CommandType.ToString() : node.ExpanderTag
            };
            string path = $"{parentPath} → [{++index}] {SingleLine(label)}";
            if (!node.IsVerification)
            {
                string reason = string.IsNullOrWhiteSpace(node.ErrorMsg)
                    ? "节点校验标记为失败，但未提供错误原因，请检查该节点参数。"
                    : SingleLine(node.ErrorMsg);
                failures.Add($"路径：{path}；类型：{node.GetType().Name}；UID：{node.Uid}；原因：{reason}");
            }
            // 父节点失败也继续检查子节点，不再短路丢失后续错误。
            CollectVerificationFailures(node.Children, path, failures);
        }
    }

    private static string SingleLine(string value) =>
        value.Replace("\r\n", "；").Replace("\r", "；").Replace("\n", "；");

    public static void ValidateContext(IList<TreeNodeBase> nodes) => new ContextValidator(nodes).Validate();

    private sealed class ContextValidator
    {
        private readonly IList<TreeNodeBase> roots;
        private readonly HashSet<string> loopNames = new(StringComparer.Ordinal);
        private readonly Dictionary<TreeNodeBase, HashSet<string>> errors = new();
        private readonly Dictionary<string, SubroutineModel> tasks = new(StringComparer.Ordinal);
        private readonly HashSet<string> duplicateTasks = new(StringComparer.Ordinal);
        private readonly HashSet<TreeNodeBase> taskBodyNodes = new();
        private readonly Dictionary<TreeNodeBase, List<TreeNodeBase>> blockPaths = new();
        private readonly Dictionary<string, List<SubroutineExecuteModel>> taskDeclarations = new(StringComparer.Ordinal);
        private bool budgetExceeded;
        private int steps;
        private const int MaxSteps = 100000;
        private const int MaxStates = 2048;

        private sealed class PendingTask
        {
            public required SubroutineExecuteModel StartNode { get; init; }
            public required bool UsesPipettor { get; init; }
            public required List<State> Outcomes { get; init; }
        }

        private sealed class State
        {
            public Dictionary<int, (int Capacity, long Volume)> Tips = new();
            // PendingTask 在创建后不修改，因此分支复制只需复制字典。
            public Dictionary<string, PendingTask> Pending = new(StringComparer.Ordinal);
            public Dictionary<string, SubroutineExecuteModel> Completed = new(StringComparer.Ordinal);
            public State Copy() => new() { Tips = new(Tips), Pending = new(Pending), Completed = new(Completed, StringComparer.Ordinal) };
            public string Key => string.Join(";", Tips.OrderBy(p => p.Key)
                .Select(p => $"{p.Key}:{p.Value.Capacity}:{p.Value.Volume}"))
                + "|pending:" + string.Join(";", Pending.OrderBy(p => p.Key).Select(p =>
                    $"{p.Key.Length}:{p.Key}:{p.Value.StartNode.Uid}:" + string.Join("/", p.Value.Outcomes.Select(s => s.Key))))
                + "|done:" + string.Join(";", Completed.OrderBy(p => p.Key).Select(p => $"{p.Key.Length}:{p.Key}:{p.Value.Uid}"));
        }

        public ContextValidator(IList<TreeNodeBase> roots) { this.roots = roots; }

        public void Validate()
        {
            Prepare(roots);
            CheckStructure(roots, new Dictionary<string, long>());
            foreach (var wait in blockPaths.Keys.OfType<SubroutineExecuteModel>()
                .Where(call => call.SubroutineType == SubroutineType.Wait && !string.IsNullOrWhiteSpace(call.TaskName)))
            {
                if (tasks.TryGetValue(wait.TaskName, out var definition) && !UsesPipettor(definition)) continue;
                if (!taskDeclarations.TryGetValue(wait.TaskName, out var declarations)
                    || !declarations.Any(start => IsTaskVisible(start, wait)))
                    Error(wait, $"任务 {wait.TaskName} 在当前代码块或祖先代码块中没有可见的 Running 声明");
            }
            Walk(roots, new List<State> { new() }, new Dictionary<string, long>());
            foreach (var entry in errors)
            {
                entry.Key.ContextError = string.Join(Environment.NewLine, entry.Value);
            }
        }

        private void Prepare(IEnumerable<TreeNodeBase> nodes)
        {
            foreach (var node in nodes)
            {
                node.ContextError = "";
                errors[node] = new HashSet<string>();
                if (node is SubroutineModel definition)
                {
                    if (string.IsNullOrWhiteSpace(definition.Name)) Error(node, "子程序名称不能为空");
                    else if (!tasks.TryAdd(definition.Name, definition))
                    {
                        duplicateTasks.Add(definition.Name);
                        Error(node, $"子程序 {definition.Name} 重复定义");
                        Error(tasks[definition.Name], $"子程序 {definition.Name} 重复定义");
                    }
                    MarkTaskBody(definition.Children);
                }
                if (node is LoopModel loop && !string.IsNullOrWhiteSpace(loop.VariableName)) loopNames.Add(loop.VariableName);
                if (node is GetTipsModel or DropTipsModel or AspirateModel or DispenseModel or MixModel or IfModel or ElseModel or LoopModel)
                {
                    node.Check();
                }
                Prepare(node.Children);
            }
        }

        private void CheckStructure(IList<TreeNodeBase> nodes, Dictionary<string, long> scope, List<TreeNodeBase>? blocks = null)
        {
            blocks ??= new List<TreeNodeBase>();
            for (int i = 0; i < nodes.Count; i++)
            {
                var node = nodes[i];
                blockPaths[node] = blocks;
                if (node is SubroutineExecuteModel call) TryGetTaskDefinition(call, out _);
                if (node is SubroutineExecuteModel { SubroutineType: SubroutineType.Running } start
                    && !string.IsNullOrWhiteSpace(start.TaskName)
                    && tasks.TryGetValue(start.TaskName, out var definition) && UsesPipettor(definition))
                {
                    if (!taskDeclarations.TryGetValue(start.TaskName, out var declarations))
                        taskDeclarations[start.TaskName] = declarations = new List<SubroutineExecuteModel>();
                    foreach (var other in declarations.Where(other => IsBlockAncestor(blockPaths[other], blocks)
                        || IsBlockAncestor(blocks, blockPaths[other])))
                    {
                        Error(start, $"任务 {start.TaskName} 的 Task 声明与同一或嵌套代码块中的其他 Running 节点重名");
                        Error(other, $"任务 {start.TaskName} 的 Task 声明与同一或嵌套代码块中的其他 Running 节点重名");
                    }
                    declarations.Add(start);
                }
                CheckScope(node, scope);
                if (node is ElseModel && (i == 0 || nodes[i - 1] is not IfModel))
                    Error(node, "Else 必须紧邻同层 If，且每个 If 只允许一个 Else");
                var childBlocks = node is GroupModel or IfModel or ElseModel or LoopModel or SubroutineModel
                    ? new List<TreeNodeBase>(blocks) { node } : blocks;
                if (node is SubroutineModel)
                {
                    CheckStructure(node.Children, new Dictionary<string, long>(), childBlocks);
                    continue;
                }
                var inner = new Dictionary<string, long>(scope);
                if (node is LoopModel loop && !string.IsNullOrWhiteSpace(loop.VariableName))
                {
                    if (scope.ContainsKey(loop.VariableName)) Error(node, "嵌套循环不能重复声明同名循环变量");
                    inner[loop.VariableName] = 1;
                }
                CheckStructure(node.Children, inner, childBlocks);
            }
        }

        private static bool IsBlockAncestor(List<TreeNodeBase> ancestor, List<TreeNodeBase> descendant) =>
            ancestor.Count <= descendant.Count && ancestor.SequenceEqual(descendant.Take(ancestor.Count));

        private bool IsTaskVisible(SubroutineExecuteModel start, SubroutineExecuteModel wait) =>
            IsBlockAncestor(blockPaths[start], blockPaths[wait]);

        private bool ConsumeStep(TreeNodeBase node)
        {
            if (budgetExceeded) return false;
            if (++steps <= MaxSteps) return true;
            budgetExceeded = true;
            Error(node, "上下文分析超过安全限额，无法证明所有执行路径合法");
            return false;
        }

        private void Error(TreeNodeBase node, string message)
        {
            if (!errors.TryGetValue(node, out var messages)) errors[node] = messages = new HashSet<string>();
            messages.Add(message);
        }

        private List<State> Walk(IList<TreeNodeBase> nodes, List<State> states, Dictionary<string, long> variables)
        {
            if (budgetExceeded) return states;
            for (int index = 0; index < nodes.Count; index++)
            {
                var node = nodes[index];
                if (!ConsumeStep(node)) return states;
                CheckScope(node, variables);
                if (node is SubroutineModel) continue;
                if (node is SubroutineExecuteModel call)
                {
                    states = ApplyTask(call, states, variables);
                }
                else if (node is IfModel)
                {
                    var yes = Walk(node.Children, states.Select(s => s.Copy()).ToList(), variables);
                    if (budgetExceeded) return states;
                    var no = states.Select(s => s.Copy()).ToList();
                    if (index + 1 < nodes.Count && nodes[index + 1] is ElseModel)
                    {
                        var otherwise = nodes[++index];
                        CheckScope(otherwise, variables);
                        no = Walk(otherwise.Children, no, variables);
                        if (budgetExceeded) return states;
                    }
                    states = yes.Concat(no).GroupBy(s => s.Key).Select(g => g.First()).ToList();
                    if (states.Count > MaxStates) { Error(node, "分支状态超过安全限额，无法证明所有路径合法"); return states; }
                }
                else if (node is ElseModel)
                {
                    Error(node, "Else 必须紧邻同层 If，且每个 If 只允许一个 Else");
                    Walk(node.Children, states.Select(s => s.Copy()).ToList(), variables);
                }
                else if (node is LoopModel loop)
                {
                    if (!TryInt(loop.Iterations, variables, out var count) || count < 0)
                    {
                        Error(node, "无法静态确定非负循环次数，不能证明所有迭代合法");
                        var scope = new Dictionary<string, long>(variables);
                        if (!string.IsNullOrWhiteSpace(loop.VariableName)) scope[loop.VariableName] = 1;
                        Walk(loop.Children, states.Select(s => s.Copy()).ToList(), scope);
                        continue;
                    }
                    if (count > MaxSteps)
                    {
                        Error(node, "循环次数超过上下文分析安全限额");
                        budgetExceeded = true;
                        return states;
                    }
                    var inner = new Dictionary<string, long>(variables);
                    for (long iteration = 1; iteration <= count; iteration++)
                    {
                        if (!ConsumeStep(node)) return states;
                        if (!string.IsNullOrWhiteSpace(loop.VariableName)) inner[loop.VariableName] = iteration;
                        states = Walk(loop.Children, states, inner);
                        if (budgetExceeded) return states;
                    }
                }
                else
                {
                    foreach (var state in states)
                    {
                        if (!ConsumeStep(node)) return states;
                        Apply(node, state);
                    }
                    states = Walk(node.Children, states, variables);
                }
            }
            return states;
        }

        private void MarkTaskBody(IEnumerable<TreeNodeBase> nodes)
        {
            foreach (var node in nodes)
            {
                taskBodyNodes.Add(node);
                MarkTaskBody(node.Children);
            }
        }

        private static bool UsesPipettor(TreeNodeBase node) =>
            node is GetTipsModel or DropTipsModel or AspirateModel or DispenseModel or MixModel or PRAMoveArmModel;

        private static IEnumerable<TreeNodeBase> BodyNodes(IEnumerable<TreeNodeBase> nodes)
        {
            foreach (var node in nodes)
            {
                yield return node;
                foreach (var child in BodyNodes(node.Children)) yield return child;
            }
        }

        private bool UsesPipettor(SubroutineModel definition, HashSet<SubroutineModel>? visited = null)
        {
            visited ??= new HashSet<SubroutineModel>();
            if (!visited.Add(definition)) return false;
            foreach (var node in BodyNodes(definition.Children))
            {
                if (UsesPipettor(node)) return true;
                if (node is SubroutineExecuteModel call && !string.IsNullOrWhiteSpace(call.TaskName)
                    && tasks.TryGetValue(call.TaskName, out var referenced)
                    && UsesPipettor(referenced, visited)) return true;
            }
            return false;
        }

        private bool TryGetTaskDefinition(SubroutineExecuteModel call, out SubroutineModel definition)
        {
            string name = call.TaskName;
            definition = null!;
            if (string.IsNullOrWhiteSpace(name) || !tasks.TryGetValue(name, out definition))
            {
                Error(call, $"找不到子程序定义：{name}");
                return false;
            }
            if (duplicateTasks.Contains(name))
            {
                Error(call, $"子程序 {name} 存在重复定义，无法确定调用目标");
                return false;
            }
            if (call.SubroutineType is not (SubroutineType.Running or SubroutineType.Wait))
            {
                Error(call, $"子程序 {name} 未选择启动或等待操作");
                return false;
            }
            return true;
        }

        private List<State> ApplyTask(SubroutineExecuteModel call, List<State> states, Dictionary<string, long> variables)
        {
            if (!TryGetTaskDefinition(call, out var definition)) return states;
            if (!UsesPipettor(definition)) return states;
            if (taskBodyNodes.Contains(call))
            {
                Error(call, "暂不支持证明子程序内嵌套异步调用或递归调用的安全性");
                return states;
            }
            string name = call.TaskName;
            var result = new List<State>();
            foreach (var state in states)
            {
                if (budgetExceeded) return states;
                if (call.SubroutineType == SubroutineType.Running)
                {
                    if (state.Pending.ContainsKey(name)
                        || (state.Completed.TryGetValue(name, out var previous) && previous != call
                            && IsTaskVisible(previous, call)))
                    {
                        Error(call, $"任务 {name} 重复启动，无法证明任务实例及等待关系安全");
                        result.Add(state);
                        continue;
                    }
                    var body = BodyNodes(definition.Children).ToList();
                    foreach (var bodyNode in body)
                        CheckCounterWrite(bodyNode, variables);
                    bool usesPipettor = UsesPipettor(definition);
                    foreach (var other in state.Pending.Values.Where(p => usesPipettor && p.UsesPipettor))
                        Error(call, $"任务 {name} 与未等待完成的任务 {other.StartNode.TaskName} 同时操作移液器，无法证明并发安全");
                    // 用启动时的状态验证任务正文，但不提前发布异步任务的执行结果。
                    var taskState = new State { Tips = new(state.Tips) };
                    var outcomes = Walk(definition.Children, new List<State> { taskState }, new Dictionary<string, long>());
                    if (budgetExceeded) return states;
                    state.Completed.Remove(name);
                    state.Pending[name] = new PendingTask { StartNode = call, UsesPipettor = usesPipettor, Outcomes = outcomes };
                    result.Add(state);
                }
                else if (state.Pending.TryGetValue(name, out var pending))
                {
                    if (!IsTaskVisible(pending.StartNode, call))
                    {
                        Error(call, $"任务 {name} 的 Running 声明不在当前代码块或祖先代码块中，不能等待完成");
                        result.Add(state);
                        continue;
                    }
                    foreach (var outcome in pending.Outcomes)
                    {
                        var completed = state.Copy();
                        completed.Pending.Remove(name);
                        completed.Completed[name] = pending.StartNode;
                        // 不使用任务的整个状态覆盖主流程；非移液任务不改变吸头状态。
                        if (pending.UsesPipettor) completed.Tips = new(outcome.Tips);
                        result.Add(completed);
                    }
                }
                else
                {
                    if (!state.Completed.TryGetValue(name, out var completedStart))
                        Error(call, $"任务 {name} 在某条执行路径上尚未启动，不能等待完成");
                    else if (!IsTaskVisible(completedStart, call))
                        Error(call, $"任务 {name} 的 Running 声明不在当前代码块或祖先代码块中，不能等待完成");
                    result.Add(state);
                }
            }
            result = result.GroupBy(s => s.Key).Select(g => g.First()).ToList();
            if (result.Count > MaxStates)
            {
                Error(call, "任务完成分支超过安全限额，无法证明所有路径合法");
                return result.Take(MaxStates).ToList();
            }
            return result;
        }

        private void Apply(TreeNodeBase node, State state)
        {
            if (UsesPipettor(node))
            {
                var conflicts = state.Pending.Values.Where(p => p.UsesPipettor).ToList();
                foreach (var pending in conflicts)
                    Error(node, $"移液操作前尚未等待任务 {pending.StartNode.TaskName} 完成，无法确认吸头状态及并发安全");
                if (conflicts.Count > 0) return;
            }
            if (node is GetTipsModel get)
            {
                int capacity = get.TipTypeId?.ID switch { 1 => 50, 2 => 200, 3 => 1000, _ => 0 };
                if (capacity == 0) { Error(node, "请选择有效的吸头型号"); return; }
                foreach (var channel in get.SelectTips)
                {
                    if (state.Tips.ContainsKey(channel)) Error(node, $"通道 {channel + 1} 已安装吸头，不能重复装吸头");
                    else state.Tips[channel] = (capacity, 0);
                }
                return;
            }
            if (node is DropTipsModel) { state.Tips.Clear(); return; }
            HashSet<int>? channels = null;
            IList<int>? volumes = null;
            InputMode mode = InputMode.Single;
            int volume = 0;
            if (node is AspirateModel a) { channels = a.SelectTips; volumes = a.Volumes; mode = a.CurrentMode; volume = a.Volume; }
            if (node is DispenseModel d) { channels = d.SelectTips; volumes = d.Volumes; mode = d.CurrentMode; volume = d.Volume; }
            if (node is MixModel m) { channels = m.SelectTips; volumes = m.Volumes; mode = m.CurrentMode; volume = m.Volume; }
            if (channels == null) return;
            if (channels.Count == 0) Error(node, "必须选择移液通道");
            // 与执行层一致，多体积按所选通道枚举顺序配对。
            int position = 0;
            foreach (var channel in channels)
            {
                long amount = mode == InputMode.Single ? volume : volumes != null && position < volumes.Count ? volumes[position] : 0;
                position++;
                if (amount <= 0) Error(node, $"通道 {channel + 1} 的体积必须大于 0");
                if (!state.Tips.TryGetValue(channel, out var tip))
                {
                    Error(node, $"通道 {channel + 1} 在某条执行路径上未安装吸头");
                    continue;
                }
                if (amount <= 0) continue;
                if (node is DispenseModel)
                {
                    if (amount > tip.Volume) Error(node, $"通道 {channel + 1} 排液 {amount}µL 超过当前液量 {tip.Volume}µL");
                    else state.Tips[channel] = (tip.Capacity, tip.Volume - amount);
                }
                else
                {
                    if (tip.Volume + amount > tip.Capacity) Error(node, $"通道 {channel + 1} 当前液量 {tip.Volume}µL 加本次体积 {amount}µL 超过吸头容量 {tip.Capacity}µL");
                    else if (node is AspirateModel) state.Tips[channel] = (tip.Capacity, tip.Volume + amount);
                    // 混匀允许空液吸头，结束后净液量不变。
                }
            }
        }

        private void CheckCounterWrite(TreeNodeBase node, Dictionary<string, long> variables)
        {
            // 这些目标字段由生成器用于赋值（Loop 也可能复用已有变量）。
            string? target = node switch
            {
                SetVariableModel set => set.VariableName,
                UserInputModel input => input.InPutName,
                LoopModel loop => loop.VariableName,
                _ => null
            };
            if (!string.IsNullOrWhiteSpace(target) && variables.ContainsKey(target))
                Error(node, $"不能对活动循环计数变量 {target} 赋值，无法证明循环次数及所有迭代合法");

            string[] names = { "Condition", "Iterations", "WellOffset", "MixCount", "VariableValue", "Remaining", "TimerInterval" };
            foreach (var name in names)
            {
                if (node.GetType().GetProperty(name)?.GetValue(node) is not string text || string.IsNullOrWhiteSpace(text)) continue;
                foreach (var expression in SyntaxFactory.ParseExpression(text).DescendantNodesAndSelf())
                {
                    ExpressionSyntax? writeTarget = expression switch
                    {
                        AssignmentExpressionSyntax assignment => assignment.Left,
                        PrefixUnaryExpressionSyntax prefix when prefix.Kind() is SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression => prefix.Operand,
                        PostfixUnaryExpressionSyntax postfix when postfix.Kind() is SyntaxKind.PostIncrementExpression or SyntaxKind.PostDecrementExpression => postfix.Operand,
                        _ => null
                    };
                    while (writeTarget is ParenthesizedExpressionSyntax parentheses)
                        writeTarget = parentheses.Expression;
                    if (writeTarget is IdentifierNameSyntax identifier && variables.ContainsKey(identifier.Identifier.ValueText))
                        Error(node, $"不能对活动循环计数变量 {identifier.Identifier.ValueText} 赋值，无法证明循环次数及所有迭代合法");
                }
            }
        }

        private void CheckScope(TreeNodeBase node, Dictionary<string, long> variables)
        {
            CheckCounterWrite(node, variables);
            // 仅扫描代码生成器使用的表达式字段，不扫描名称和路径。
            string[] names = { "Condition", "Iterations", "WellOffset", "MixCount", "VariableValue", "Remaining", "TimerInterval" };
            foreach (var name in names)
            {
                if (node.GetType().GetProperty(name)?.GetValue(node) is not string text || string.IsNullOrWhiteSpace(text)) continue;
                foreach (var identifier in SyntaxFactory.ParseExpression(text).DescendantNodesAndSelf().OfType<IdentifierNameSyntax>())
                {
                    if (identifier.Parent is MemberAccessExpressionSyntax access && access.Name == identifier) continue;
                    string variable = identifier.Identifier.ValueText;
                    if (loopNames.Contains(variable) && !variables.ContainsKey(variable)) Error(node, $"循环变量 {variable} 只能在对应循环内部使用");
                }
            }
        }

        // 仅解释整数算术，不执行用户代码。
        private static bool TryInt(string text, Dictionary<string, long> variables, out long result)
        {
            try { return Evaluate(SyntaxFactory.ParseExpression(text ?? ""), variables, out result); }
            catch (ArithmeticException) { result = 0; return false; }
        }

        private static bool Evaluate(ExpressionSyntax expression, Dictionary<string, long> variables, out long value)
        {
            value = 0;
            if (expression.ContainsDiagnostics) return false;
            if (expression is LiteralExpressionSyntax literal) return long.TryParse(literal.Token.ValueText, out value);
            if (expression is IdentifierNameSyntax identifier) return variables.TryGetValue(identifier.Identifier.ValueText, out value);
            if (expression is ParenthesizedExpressionSyntax parentheses) return Evaluate(parentheses.Expression, variables, out value);
            if (expression is PrefixUnaryExpressionSyntax unary && Evaluate(unary.Operand, variables, out var operand))
            {
                if (unary.Kind() == SyntaxKind.UnaryMinusExpression) { value = checked(-operand); return true; }
                if (unary.Kind() == SyntaxKind.UnaryPlusExpression) { value = operand; return true; }
                return false;
            }
            if (expression is BinaryExpressionSyntax binary && Evaluate(binary.Left, variables, out var left) && Evaluate(binary.Right, variables, out var right))
            {
                switch (binary.Kind())
                {
                    case SyntaxKind.AddExpression: value = checked(left + right); return true;
                    case SyntaxKind.SubtractExpression: value = checked(left - right); return true;
                    case SyntaxKind.MultiplyExpression: value = checked(left * right); return true;
                    case SyntaxKind.DivideExpression: value = left / right; return true;
                    case SyntaxKind.ModuloExpression: value = left % right; return true;
                }
            }
            return false;
        }
    }


    /// <summary>
    /// 从集合中移除所有 T 节点及其子节点，原始集合保持不变，返回新集合和移除的节点
    /// </summary>
    /// <param name="sourceNodes">原始节点集合</param>
    /// <param name="resultNodes">移除T节点后的新集合</param>
    /// <param name="removedNodes">被移除的T节点列表</param>
    /// <param name="isRemoveSubRunNode">是否同时移除子Run节点</param>
    public static void RemoveTypeNodes(
         ObservableCollection<TreeNodeBase> sourceNodes,
         out ObservableCollection<TreeNodeBase> resultNodes,
         out List<TreeNodeBase> removedNodes,
         bool isRemoveSubRunNode = true)
    {
        // 深拷贝原始集合
        resultNodes = new ObservableCollection<TreeNodeBase>(DeepCopyNodes(sourceNodes));
        removedNodes = new List<TreeNodeBase>();

        // 获取所有需要移除的T节点
        var nodesToRemove = resultNodes
            .SelectMany(n => GetAllTypeNodes(n))
            .ToList();

        removedNodes.AddRange(nodesToRemove);

        // 移除节点
        foreach (var node in nodesToRemove.ToList())
        {
            foreach (var parent in resultNodes.ToList())
            {
                RemoveFromParent(parent, node);
            }

            if (resultNodes.Contains(node))
            {
                resultNodes.Remove(node);
            }

            if (isRemoveSubRunNode)
            {
                RemoveAllSubRunNodes(node.Children, out _);
            }
        }
    }

    /// <summary>
    /// 从指定集合中递归删除所有 T 类型的节点及其子节点，返回新集合
    /// </summary>
    /// <param name="sourceNodes">原始节点集合</param>
    /// <param name="resultNodes">处理后的新集合</param>
    public static void RemoveAllSubRunNodes(
        IList<TreeNodeBase> sourceNodes,
        out IList<TreeNodeBase> resultNodes)
    {
        resultNodes = new List<TreeNodeBase>();

        if (sourceNodes == null || sourceNodes.Count == 0)
            return;

        // 深拷贝节点
        var copiedNodes = DeepCopyNodes(sourceNodes);

        foreach (var node in copiedNodes.ToList())
        {
            if (node is T)
            {
                continue; // 跳过T节点
            }

            // 递归处理子节点
            if (node.Children != null && node.Children.Count > 0)
            {
                RemoveAllSubRunNodes(node.Children, out var newChildren);
                node.Children = new ObservableCollection<TreeNodeBase>(newChildren);
            }

            resultNodes.Add(node);
        }
    }

    /// <summary>
    /// 深拷贝节点集合
    /// </summary>
    private static IEnumerable<TreeNodeBase> DeepCopyNodes(IEnumerable<TreeNodeBase> nodes)
    {
        var copiedNodes = new List<TreeNodeBase>();

        foreach (var node in nodes)
        {
            TreeNodeBase newNode = node.Clone() as TreeNodeBase; // 假设TreeNodeBase实现了ICloneable
            if (node.Children != null && node.Children.Count > 0)
            {
                newNode.Children = new ObservableCollection<TreeNodeBase>(DeepCopyNodes(node.Children));
            }
            copiedNodes.Add(newNode);
        }

        return copiedNodes;
    }

    /// <summary>
    /// 从集合中移除所有 T 节点及其子节点
    /// </summary>
    public static List<TreeNodeBase> RemoveTypeNodes(ObservableCollection<TreeNodeBase> nodes, bool isRemoveSubRunNode = true)
    {
        var nodesToRemove = nodes
            .SelectMany(n => GetAllTypeNodes(n))
            .ToList();

        foreach (var node in nodesToRemove.ToList())
        {
            foreach (var parent in nodes)
            {
                RemoveFromParent(parent, node);
            }

            if (nodes.Contains(node))
            {
                nodes.Remove(node);
            }
            if (isRemoveSubRunNode)
            {
                RemoveAllSubRunNodes(node.Children);
            }
        }
        return nodesToRemove;
    }

    /// <summary>
    /// 从指定集合中递归删除所有 T 类型的节点及其子节点
    /// </summary>
    public static void RemoveAllSubRunNodes(IList<TreeNodeBase> nodes)
    {
        if (nodes == null || nodes.Count == 0) return;

        // 使用 ToList() 防止在遍历时修改集合引发异常
        foreach (var node in nodes.ToList())
        {
            if (node is T)
            {
                nodes.Remove(node);
            }
            else
            {
                RemoveAllSubRunNodes(node.Children); // 递归处理子节点
            }
        }
    }

    /// <summary>
    /// 移除来源父节点
    /// </summary>
    /// <param name="parent">父节点</param>
    /// <param name="target">目标</param>
    private static bool RemoveFromParent(TreeNodeBase parent, TreeNodeBase target)
    {
        if (parent.Children.Contains(target))
        {
            parent.Children.Remove(target);
            return true;
        }

        foreach (var child in parent.Children.ToList())
        {
            if (RemoveFromParent(child, target))
                return true;
        }
        return false;
    }

    #endregion

}
