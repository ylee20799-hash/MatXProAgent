using Dm.util;
using WindowBusiness.Model;
using System.Collections.ObjectModel;
using AE.MatX.DataAccess.Dal.Services;
using WindowBusiness.Model.LogicCommandsModel;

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
    public static bool IsCanExecuted(ObservableCollection<TreeNodeBase> nodes)
    {
        foreach (var node in nodes)
        {
            // 如果当前节点验证失败，直接返回 false
            if (!node.IsVerification)
            {
                return false;
            }

            // 递归检查子节点
            if (node.Children.Count > 0 && !IsCanExecuted(node.Children))
            {
                return false;
            }
        }

        // 所有节点都通过验证
        return true;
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
