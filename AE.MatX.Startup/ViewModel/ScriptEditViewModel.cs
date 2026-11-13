using Dm.util;
using SqlSugar;
using System.Text;
using System.Windows;
using AE.MatX.Utility;
using System.Diagnostics;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using System.Windows.Input;
using System.Windows.Media;
using WindowBusiness.Model;
using Infragistics.DragDrop;
using AE.MatX.Model.Entities;
using AE.MatX.Startup.Utility;
using System.Windows.Controls;
using AE.MatX.Service.Register;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Interfaces;
using GongSolutions.Wpf.DragDrop;
using WindowBusiness.CodeGenerator;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Threading;
using System.Collections.Specialized;
using AE.MatX.Startup.View.LogicCommandsView;
using WindowBusiness.Model.LogicCommandsModel;
using AE.MatX.Startup.ViewModel.GRACommandsViewModel;
using AE.MatX.Startup.ViewModel.PGACommandsViewModel;
using AE.MatX.Startup.ViewModel.LogicCommandsViewModel;


namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    ScriptEditViewModel
    ///功能描述:  提供脚本编辑视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供脚本编辑视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class ScriptEditViewModel : VariableManageViewModel
    {
        private readonly HashSet<string> nodeVariableNames = new(StringComparer.Ordinal);
        private bool isSynchronizingVariableNodes;

        /// <summary>
        /// 保存对话框服务
        /// </summary>
        private readonly IDialogService dialogService;
        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;
        /// <summary>
        /// 保存拖拽释放管理器
        /// </summary>
        private readonly IDragDropManager dragDropManager;
        /// <summary>
        /// 保存当前用户控件
        /// </summary>
        private UserControl thisUserControl;
        /// <summary>
        /// 初始化脚本编辑视图模型的新实例
        /// </summary>
        /// <param name="dialogService">对话框服务</param>
        /// <param name="registerService">注册服务</param>
        /// <param name="_dragDropManager">拖拽释放管理器</param>
        public ScriptEditViewModel(IDialogService dialogService, IRegisterService registerService, IDragDropManager _dragDropManager)
        {

            this.registerService = registerService;
            RefreshNodeNumbers();
            this.dialogService = dialogService;
            dragDropManager = _dragDropManager;
            BorderList = new List<Border>();
            IsCheckSaveCommand = new DelegateCommand(CheckSave);
            RenameCommand = new DelegateCommand(RenameConfirm);
            LoadedCommand = new DelegateCommand<UserControl>(Loaded);
            UnloadedCommand = new DelegateCommand(Unloaded);
            RunCommand = new DelegateCommand(RunScript);
            StartPauseCommand = new DelegateCommand(ToggleStartPause);
            PauseCommand = new DelegateCommand(PauseScript);
            ContinueCommand = new DelegateCommand(ContinueScript);
            StopCommand = new DelegateCommand(StopScript);
            SaveCommand = new DelegateCommand(Save);
            HandleKeyDownCommand = new DelegateCommand<KeyEventArgs>(HandleKeyDown);

            DelegateCenterUI.RefreshTaskNames = () =>
            {
                IList<string> taskNames = TreeHelper<TreeNodeBase>.GetTaskNames(TreeNodes);
                var taskNameList = AppSession.Instance[0].ScriptContext.TaskNames;
                foreach (var taskName in taskNameList.ToList())
                {
                    if (!taskNames.Contains(taskName))
                    {
                        taskNameList.Remove(taskName);
                    }
                }
                foreach (var taskName in taskNames)
                {
                    if (!taskNameList.Contains(taskName) && !string.IsNullOrEmpty(taskName))
                    {
                        taskNameList.Add(taskName);
                    }
                }
            };
            DelegateCenterUI.RefreshTimekNames = () =>
            {
                IList<string> taskNames = TreeHelper<TreeNodeBase>.GetTimeNames(TreeNodes);
                foreach (var taskName in AppSession.Instance[0].ScriptContext.TimeNames.ToList())
                {
                    if (!taskNames.Contains(taskName))
                    {
                        AppSession.Instance[0].ScriptContext.TimeNames.Remove(taskName);
                    }
                }
                foreach (var taskName in taskNames)
                {
                    if (!AppSession.Instance[0].ScriptContext.TimeNames.Contains(taskName))
                    {
                        AppSession.Instance[0].ScriptContext.TimeNames.Add(taskName);
                    }
                }
            };
            DelegateInit();
            //AppSession.Instance[0].ScriptContext.CurrentScripUid = Uid;
        }

        /// <summary>
        /// Keeps the right-side variable table and the workflow variable fields in sync.
        /// Variables entered directly in the table are retained even if no node declares them.
        /// </summary>
        private void RefreshVariableModelsFromTree()
        {
            if (isSynchronizingVariableNodes || Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }

            var context = AppSession.Instance[0].ScriptContext;
            var nodeVariables = TreeHelper<TreeNodeBase>.GetVariableModels(TreeNodes)
                .Where(variable => !string.IsNullOrWhiteSpace(variable.Name))
                .GroupBy(variable => variable.Name, StringComparer.Ordinal)
                .Select(group => group.First())
                .ToList();
            var currentNodeNames = nodeVariables
                .Select(variable => variable.Name)
                .ToHashSet(StringComparer.Ordinal);

            foreach (var removedName in nodeVariableNames.Except(currentNodeNames, StringComparer.Ordinal).ToList())
            {
                var removedModel = VariableModels.FirstOrDefault(variable => variable.Name == removedName);
                if (removedModel != null)
                {
                    VariableModels.Remove(removedModel);
                }

                context.VariableNames.Remove(removedName);
                context.GlobalVariableNames.Remove(removedName);
            }

            foreach (var nodeVariable in nodeVariables)
            {
                var model = VariableModels.FirstOrDefault(variable => variable.Name == nodeVariable.Name);
                if (model == null)
                {
                    VariableModels.Add((nodeVariable.Clone() as VariableModel).ChangeUid());
                }
                else
                {
                    model.Type = nodeVariable.Type;
                    model.Value = nodeVariable.Value;
                }

                if (!context.VariableNames.Contains(nodeVariable.Name))
                {
                    context.VariableNames.Add(nodeVariable.Name);
                }
                if (!context.GlobalVariableNames.Contains(nodeVariable.Name))
                {
                    context.GlobalVariableNames.Add(nodeVariable.Name);
                }
            }

            foreach (var variable in VariableModels.Where(variable => !string.IsNullOrWhiteSpace(variable.Name)))
            {
                if (!context.VariableNames.Contains(variable.Name))
                {
                    context.VariableNames.Add(variable.Name);
                }
                if (!context.GlobalVariableNames.Contains(variable.Name))
                {
                    context.GlobalVariableNames.Add(variable.Name);
                }
            }

            nodeVariableNames.Clear();
            nodeVariableNames.UnionWith(currentNodeNames);
        }

        /// <summary>
        /// Propagates a table edit to all workflow nodes that declare the same variable.
        /// </summary>
        protected override void OnVariableEdited(string oldName, VariableModel updatedVariable)
        {
            SynchronizeWorkflowVariable(oldName, updatedVariable.Name, updatedVariable.Value, clear: false);
        }

        /// <summary>
        /// Clears matching workflow fields before removing the variable from the table.
        /// </summary>
        protected override void OnVariableDeleting(VariableModel variable)
        {
            SynchronizeWorkflowVariable(variable.Name, string.Empty, string.Empty, clear: true);
        }

        private void SynchronizeWorkflowVariable(string oldName, string newName, string newValue, bool clear)
        {
            isSynchronizingVariableNodes = true;
            try
            {
                UpdateWorkflowNodes(TreeNodes, oldName, newName, newValue, clear);
            }
            finally
            {
                isSynchronizingVariableNodes = false;
            }

            RefreshVariableModelsFromTree();
        }

        private static void UpdateWorkflowNodes(
            ObservableCollection<TreeNodeBase> nodes,
            string oldName,
            string newName,
            string newValue,
            bool clear)
        {
            foreach (var node in nodes)
            {
                switch (node)
                {
                    case LoopModel loop when loop.VariableName == oldName:
                        loop.VariableName = clear ? string.Empty : newName;
                        if (clear)
                        {
                            loop.Iterations = string.Empty;
                        }
                        else
                        {
                            loop.Iterations = newValue;
                        }
                        break;
                    case SetVariableModel setVariable when setVariable.VariableName == oldName:
                        setVariable.VariableName = clear ? string.Empty : newName;
                        setVariable.VariableValue = clear ? string.Empty : newValue;
                        break;
                    case UserInputModel userInput when userInput.InPutName == oldName:
                        userInput.InPutName = clear ? string.Empty : newName;
                        userInput.InPutValue = clear ? string.Empty : newValue;
                        break;
                }

                if (node.Children.Any())
                {
                    UpdateWorkflowNodes(node.Children, oldName, newName, newValue, clear);
                }
            }
        }
        #region 属性

        //public ObservableCollection<TreeNodeBase> TreeNodes { get; set; } = new() { };
        /// <summary>
        /// 保存生成的操作树节点集合
        /// </summary>
        private ObservableCollection<TreeNodeBase> treeNodes = new() { };
        /// <summary>
        /// 获取或设置树形节点
        /// </summary>
        public ObservableCollection<TreeNodeBase> TreeNodes
        {
            get => treeNodes;
            set
            {
                if (SetProperty(ref treeNodes, value))
                    RefreshNodeNumbers();
            }
        }
        /// <summary>
        /// 获取或设置选项卡项
        /// </summary>
        public HandyControl.Controls.TabItem TabItem { get; set; }
        /// <summary>
        /// 保存或提供唯一标识
        /// </summary>
        public string Uid { get; set; }

        /// <summary>
        /// 保存脚本实体
        /// </summary>
        private ScriptEntity scriptEntity;
        /// <summary>
        /// 获取或设置脚本实体
        /// </summary>
        public ScriptEntity ScriptEntity
        {
            get => scriptEntity;
            private set
            {
                SetProperty(ref scriptEntity, value);
            }
        }

        /// <summary>
        /// 保存重命名
        /// </summary>
        private string rename = "";
        /// <summary>
        /// 获取或设置重命名
        /// </summary>
        public string Rename
        {
            get => rename;
            set
            {
                SetProperty(ref rename, value);
            }
        }

        /// <summary>
        /// 获取或设置缓存列表
        /// </summary>
        private List<ObservableCollection<TreeNodeBase>> CacheList { get; set; } = new() { };
        /// <summary>
        /// 获取或设置复制树形节点
        /// </summary>
        private static TreeNodeBase CopyTreeNode { get; set; }
        /// <summary>
        /// 获取或设置是否保存
        /// </summary>
        public bool IsSave { get; set; }


        /// <summary>
        /// 保存是否已勾选停止
        /// </summary>
        private bool isCheckedStop = false;
        /// <summary>
        /// 获取或设置是否已勾选停止
        /// </summary>
        public bool IsCheckedStop
        {
            get => isCheckedStop;
            set
            {
                SetProperty(ref isCheckedStop, value);
            }
        }

        /// <summary>
        /// 保存是否已勾选暂停
        /// </summary>
        private bool isCheckedPause = false;
        /// <summary>
        /// 获取或设置是否已勾选暂停
        /// </summary>
        public bool IsCheckedPause
        {
            get => isCheckedPause;
            set
            {
                SetProperty(ref isCheckedPause, value);
            }
        }

        /// <summary>
        /// 保存是否已勾选运行
        /// </summary>
        private bool isCheckedRun = true;
        /// <summary>
        /// 获取或设置是否已勾选运行
        /// </summary>
        public bool IsCheckedRun
        {
            get => isCheckedRun;
            set
            {
                SetProperty(ref isCheckedRun, value);
            }
        }

        /// <summary>
        /// 保存是否已暂停
        /// </summary>
        private bool isPaused;
        /// <summary>
        /// 获取或设置是否已暂停
        /// </summary>
        public bool IsPaused
        {
            get => isPaused;
            set
            {
                if (SetProperty(ref isPaused, value))
                {
                    RaisePropertyChanged(nameof(PauseOrContinueCommand));
                    RaisePropertyChanged(nameof(PauseOrContinueIcon));
                    RaisePropertyChanged(nameof(PauseOrContinueToolTip));
                    RefreshStartPauseState();
                }
            }
        }

        /// <summary>
        /// 获取或设置暂停或继续命令
        /// </summary>
        public ICommand PauseOrContinueCommand => IsPaused ? ContinueCommand : PauseCommand;
        /// <summary>
        /// 获取或设置暂停或继续图标
        /// </summary>
        public string PauseOrContinueIcon => IsPaused ? "/Resources/Images/Run.png" : "/Resources/Images/Pause.png";
        /// <summary>
        /// 获取或设置暂停或继续工具吸头
        /// </summary>
        public string PauseOrContinueToolTip => IsPaused ? "Continue" : "Pause";
        public string StartPauseText => isScriptRunning && !IsPaused ? "暂停" : "启动";
        public string StartPauseIcon => isScriptRunning && !IsPaused ? "/Resources/Images/Pause.png" : "/Resources/Images/Run.png";
        //public Brush StartPauseBackground => isScriptRunning && !IsPaused ? Brushes.Yellow : Brushes.Transparent;
        public bool CanStartPause => !isStartingScript || isScriptRunning;
        private bool isStartingScript;
        private bool isScriptRunning;
        private void RefreshStartPauseState()
        {
            RaisePropertyChanged(nameof(StartPauseText));
            RaisePropertyChanged(nameof(StartPauseIcon));
            //RaisePropertyChanged(nameof(StartPauseBackground));
            RaisePropertyChanged(nameof(CanStartPause));
        }

        #endregion

        #region 命令 

        /// <summary>
        /// 获取或设置句柄键按下命令
        /// </summary>
        public ICommand HandleKeyDownCommand { get; set; }
        /// <summary>
        /// 获取或设置是否检查保存命令
        /// </summary>
        public ICommand IsCheckSaveCommand { get; set; }
        /// <summary>
        /// 获取或设置重命名命令
        /// </summary>
        public ICommand RenameCommand { get; set; }
        /// <summary>
        /// 获取或设置已加载命令
        /// </summary>
        public ICommand LoadedCommand { get; set; }
        /// <summary>
        /// 获取或设置已卸载命令
        /// </summary>
        public ICommand UnloadedCommand { get; set; }
        /// <summary>
        /// 获取或设置运行命令
        /// </summary>
        public ICommand RunCommand { get; set; }
        public ICommand StartPauseCommand { get; set; }
        /// <summary>
        /// 获取或设置暂停命令
        /// </summary>
        public ICommand PauseCommand { get; set; }
        /// <summary>
        /// 获取或设置继续命令
        /// </summary>
        public ICommand ContinueCommand { get; set; }
        /// <summary>
        /// 获取或设置停止命令
        /// </summary>
        public ICommand StopCommand { get; set; }
        /// <summary>
        /// 获取或设置保存命令
        /// </summary>
        public ICommand SaveCommand { get; }
        /// <summary>
        /// 重命名确认
        /// </summary>
        private void RenameConfirm()
        {
            if (ScriptEntity.ScriptName == Rename)
            {
                return;
            }
            if (Rename.Contains("*"))
            {
                MessageBox.Show("The name cannot contain *.");
                return;
            }
            ScriptEntity.ScriptName = Rename;
            if (ScriptEntity.Id != 0)
            {
                MethodResult<bool> result = registerService.ScriptManage.RenameScriptData(ScriptEntity);
                if (!result.IsSuccessful)
                {
                    MessageBox.Show(result.Msg);
                    return;
                }
            }
            else
            {
                MethodResult<bool> result = registerService.ScriptManage.IsScriptNameSingle(Rename);
                if (!result.IsSuccessful)
                {
                    MessageBox.Show(result.Msg);
                    return;
                }
            }
            TabItem.Header = Rename;
            CheckSave();
        }

        /// <summary>
        /// 检查保存
        /// </summary>
        private void CheckSave()
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }
            ScriptSaveInfo saveInfo = new ScriptSaveInfo();
            string? scriptContent = "";
            if (DelegateCenterUI.ScriptSaveCallback != null)
            {
                var delegates = DelegateCenterUI.ScriptSaveCallback.GetInvocationList();
                foreach (ScriptSaveCallback de in delegates)
                {
                    if (de.Invoke() == "Skip")
                    {
                        continue;
                    }
                    else
                    {
                        scriptContent = de.Invoke();
                        break;
                    }
                }
            }
            string? variableContent = "";
            if (DelegateCenterUI.VariableSaveCallback != null)
            {
                var delegates = DelegateCenterUI.VariableSaveCallback.GetInvocationList();
                foreach (VariableSaveCallback de in delegates)
                {
                    if (de.Invoke() == "Skip")
                    {
                        continue;
                    }
                    else
                    {
                        variableContent = de.Invoke();
                        break;
                    }
                }
            }
            saveInfo.ScriptContent = scriptContent;
            saveInfo.VariableContent = variableContent;
            saveInfo.ScriptType = ScriptEntity.ScriptType;
            ScriptEntity.ScriptContent = ScriptEntity.ScriptContent.Replace("#TypeValue", ((int)ScriptEntity.ScriptType).toString());
            string s = saveInfo.ToJson();
            if (ScriptEntity.ScriptContent != s)
            {
                if (TabItem is not null)
                {
                    var hStr = TabItem.Header.ToString();
                    if (!hStr.EndsWith("*"))
                    {
                        TabItem.Header = TabItem?.Header.ToString() + "*";
                    }
                }
                IsSave = false;
            }
            else
            {
                if (TabItem is not null)
                {
                    var hStr = TabItem.Header.ToString();
                    if (hStr.EndsWith("*"))
                    {
                        TabItem.Header = TabItem?.Header.ToString().Substring(0, hStr.Length - 1);
                    }
                }
                IsSave = true;
            }
        }

        /// <summary>
        /// 停止脚本
        /// </summary>
        private void StopScript()
        {
            SystemStatus status = registerService.GetSystemStatus();
            if (status is SystemStatus.Pause or SystemStatus.Runing)
            {
                registerService.StopExecution();
            }
        }
        /// <summary>
        /// 暂停脚本
        /// </summary>
        private void ToggleStartPause()
        {
            var status = registerService.GetSystemStatus();
            if (status == SystemStatus.Runing) PauseScript();
            else if (status == SystemStatus.Pause) ContinueScript();
            else if (status is SystemStatus.None or SystemStatus.Stop)
            {
                isStartingScript = true;
                RefreshStartPauseState();
                try { RunScript(); }
                finally { isStartingScript = false; RefreshStartPauseState(); }
            }
        }

        private void PauseScript()
        {
            SystemStatus status = registerService.GetSystemStatus();
            if (status is SystemStatus.Runing)
            {
                registerService.PauseExecution();
            }
        }

        /// <summary>
        /// 继续脚本
        /// </summary>
        private void ContinueScript()
        {
            SystemStatus status = registerService.GetSystemStatus();
            if (status is SystemStatus.Pause)
            {
                registerService.TryContinueExecution();
            }
        }

        /// <summary>
        /// 运行脚本
        /// </summary>
        private void RunScript()
        {
            SystemStatus status = registerService.GetSystemStatus();
            if (status is SystemStatus.None or SystemStatus.Stop)
            {
                DelegateCenterUI.ScriptStartExecute?.Invoke();
            }
        }

        /// <summary>
        /// 保存
        /// </summary>
        private void Save()
        {
            DelegateCenterUI.SaveScript?.Invoke();
        }

        /// <summary>
        /// 句柄键按下
        /// </summary>
        /// <param name="args">事件参数</param>
        protected void HandleKeyDown(KeyEventArgs args)
        {
            switch (args.Key)
            {
                case Key.Z when Keyboard.Modifiers == ModifierKeys.Control:
                    DelegateCenterUI.Revoke?.Invoke();
                    break;
            }
        }


        #endregion

        #region 辅助函数

        /// <summary>
        /// 已卸载
        /// </summary>
        private void Unloaded()
        {
            UnDelegate();
            registerService.StartExecutionCallback -= StartExecutionCallback;
            registerService.StopExecutionCallback -= StopExecutionCallback;
            registerService.PauseExecutionCallback -= PauseExecutionCallback;
            registerService.ExecutionOverCallback -= RegisterServiceOnExecutionOverCallback;
            registerService.ContinueExecutionCallback -= ContinueOnExecutionOverCallback;
        }

        /// <summary>
        /// 已加载
        /// </summary>
        /// <param name="control">控件</param>
        private void Loaded(UserControl control)
        {
            thisUserControl = control;
            RefreshNodeNumbers();
            DelegateInit();
            registerService.StartExecutionCallback += StartExecutionCallback;
            registerService.StopExecutionCallback += StopExecutionCallback;
            registerService.PauseExecutionCallback += PauseExecutionCallback;
            registerService.ExecutionOverCallback += RegisterServiceOnExecutionOverCallback;
            registerService.ContinueExecutionCallback += ContinueOnExecutionOverCallback;
            var status = registerService.GetSystemStatus();
            isScriptRunning = (status is SystemStatus.Runing or SystemStatus.Pause)
                && Uid == AppSession.Instance[0].CurrentScripUid;
            IsPaused = isScriptRunning && status == SystemStatus.Pause;
            RefreshStartPauseState();
        }

        /// <summary>
        /// 启动执行回调
        /// </summary>
        /// <param name="status">状态</param>
        private void StartExecutionCallback(SystemStatus status)
        {
            isScriptRunning = Uid == AppSession.Instance[0].CurrentScripUid;
            RefreshStartPauseState();
            IsVariableEnable = false;
            IsPaused = false;
            IsCheckedRun = false;
            IsCheckedStop = true;
            IsCheckedPause = true;
        }
        /// <summary>
        /// 停止执行回调
        /// </summary>
        /// <param name="status">状态</param>
        private void StopExecutionCallback(SystemStatus status)
        {
            isScriptRunning = false;
            isStartingScript = false;
            RefreshStartPauseState();
            IsVariableEnable = true;
            IsPaused = false;
            IsCheckedRun = true;
            IsCheckedStop = false;
            IsCheckedPause = false;
        }
        /// <summary>
        /// 继续响应执行上方回调
        /// </summary>
        /// <param name="status">状态</param>
        private void ContinueOnExecutionOverCallback(SystemStatus status)
        {
            isScriptRunning = Uid == AppSession.Instance[0].CurrentScripUid;
            RefreshStartPauseState();
            IsVariableEnable = false;
            IsPaused = false;
            IsCheckedRun = false;
            IsCheckedStop = true;
            IsCheckedPause = true;
        }

        /// <summary>
        /// 暂停执行回调
        /// </summary>
        /// <param name="status">状态</param>
        private void PauseExecutionCallback(SystemStatus status)
        {
            isScriptRunning = Uid == AppSession.Instance[0].CurrentScripUid;
            RefreshStartPauseState();
            IsVariableEnable = false;
            IsPaused = true;
            IsCheckedRun = false;
            IsCheckedStop = true;
            IsCheckedPause = true;
        }

        /// <summary>
        /// 获取父节点节点
        /// </summary>
        /// <param name="targetNode">目标节点</param>
        private ObservableCollection<TreeNodeBase> GetParentNode(TreeNodeBase targetNode)
        {
            ObservableCollection<TreeNodeBase> parentNodes = null;
            TreeNodeBase parentNode = null;
            foreach (var root in TreeNodes)
            {
                if (root == targetNode)
                {
                    parentNodes = TreeNodes;
                    break;
                }
                parentNode = TreeHelper<TreeNodeBase>.FindParentNode(root, targetNode);
                if (parentNode is not null)
                {
                    parentNodes = parentNode.Children;
                    break;
                }
            }
            return parentNodes;
        }

        /// <summary>
        /// 粘贴节点
        /// </summary>
        /// <param name="targetNode">目标节点</param>
        private void PasteNode(TreeNodeBase targetNode)
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }
            if (CopyTreeNode is null)
            {
                return;
            }
            CacheScript();
            var parentNode = GetParentNode(targetNode);
            if (parentNode is not null)
            {

                int indexOf = parentNode.IndexOf(targetNode);
                if (CopyTreeNode is ElseViewModel)
                {
                    if (targetNode is not IfViewModel)
                    {
                        MessageBox.Show("\"Else\" must be inserted into the \"If\" module.");
                        return;
                    }

                    if (parentNode.Count > indexOf + 1)
                    {
                        if (parentNode[indexOf + 1] is ElseViewModel)
                        {
                            MessageBox.Show("The \"Else\" module already exists.");
                            return;
                        }
                    }
                }
                TreeNodeBase newNode = (TreeNodeBase)CopyTreeNode.Clone();
                parentNode.Insert(indexOf + 1, newNode);
                SetTransferNodeFromParent(newNode);
                ReLoadNumber();
            }
        }
        /// <summary>
        /// 删除节点
        /// </summary>
        /// <param name="targetNode">目标节点</param>
        private void DeleteNode(TreeNodeBase targetNode)
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }
            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete it?", "Question", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                var parentNode = GetParentNode(targetNode);
                if (parentNode is not null)
                {

                    CacheScript();
                    if (targetNode is IfViewModel)
                    {
                        int indexOf = parentNode.IndexOf(targetNode);
                        if (parentNode.Count > indexOf + 1)
                        {
                            if (parentNode[indexOf + 1] is ElseViewModel)
                            {
                                parentNode.Remove(parentNode[indexOf + 1]);
                            }
                        }
                    }
                    parentNode.Remove(targetNode);
                    ReLoadNumber();
                    if (targetNode is GetTipsViewModel)
                    {
                        var keys = AppSession.Instance[0].TipsClassInfo
    .Where(x => x.Value.Uid == targetNode.Uid)
    .Select(x => x.Key)
    .ToList();
                        foreach (var key in keys)
                        {
                            AppSession.Instance[0].TipsClassInfo.Remove(key);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 查找等级
        /// </summary>
        /// <param name="obj">对象</param>
        private int FindLevel(TreeNodeBase obj)
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return -1;
            }
            foreach (var root in TreeNodes)
            {
                var level = TreeHelper<TreeNodeBase>.FindNodeLevel(root, obj);
                if (level > 0)
                {
                    return level;
                }
            }
            return 0;
        }

        /// <summary>
        /// 撤销
        /// </summary>
        private void Revoke()
        {
            var lastOrDefault = CacheList.LastOrDefault();
            if (lastOrDefault is not null)
            {
                CacheList.Remove(lastOrDefault);
                this.TreeNodes = lastOrDefault;
                foreach (var treeNode in TreeNodes)
                {
                    SetTransferNodeFromParent(treeNode);
                }
                thisUserControl.Focus();
            }
        }
        /// <summary>
        /// 复制节点
        /// </summary>
        /// <param name="obj">对象</param>
        private void CopyNode(TreeNodeBase obj)
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }
            CopyTreeNode = obj.Clone() as TreeNodeBase;
        }
        /// <summary>
        /// 抬起移动
        /// </summary>
        /// <param name="targetNode">目标节点</param>
        private void UpMove(TreeNodeBase targetNode)
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }
            if (targetNode is ElseViewModel)
            {
                return;
            }
            CacheScript();
            var parentNode = GetParentNode(targetNode);
            if (parentNode is not null)
            {
                int indexOf = parentNode.IndexOf(targetNode);
                if (indexOf > 0)
                {
                    ElseViewModel elseView = null;
                    if (targetNode is IfViewModel)
                    {
                        if (parentNode.Count > indexOf + 1)
                        {
                            if (parentNode[indexOf + 1] is ElseViewModel)
                            {
                                elseView = parentNode[indexOf + 1] as ElseViewModel;
                            }
                        }
                    }
                    if (elseView is not null &&
                         indexOf - 2 >= 0 &&
                        parentNode[indexOf - 2] is IfViewModel &&
                        parentNode[indexOf - 1] is ElseViewModel)
                    {
                        parentNode.Remove(targetNode);
                        parentNode.Insert(indexOf - 2, targetNode);
                        parentNode.Remove(elseView);
                        parentNode.Insert(indexOf - 1, elseView);
                    }
                    else if (elseView is not null)
                    {
                        parentNode.Remove(targetNode);
                        parentNode.Insert(indexOf - 1, targetNode);
                        parentNode.Remove(elseView);
                        parentNode.Insert(indexOf, elseView);
                    }
                    else if (indexOf - 2 >= 0 &&
                           parentNode[indexOf - 2] is IfViewModel &&
                           parentNode[indexOf - 1] is ElseViewModel)
                    {
                        parentNode.Remove(targetNode);
                        parentNode.Insert(indexOf - 2, targetNode);
                    }
                    else
                    {
                        parentNode.Remove(targetNode);
                        parentNode.Insert(indexOf - 1, targetNode);
                    }
                    targetNode.ShouldFocus = true;
                    ReLoadNumber();
                }
            }
        }
        /// <summary>
        /// 按下移动
        /// </summary>
        /// <param name="targetNode">目标节点</param>
        private void DownMove(TreeNodeBase targetNode)
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }
            if (targetNode is ElseViewModel)
            {
                return;
            }
            CacheScript();
            var parentNode = GetParentNode(targetNode);
            if (parentNode is not null)
            {
                int indexOf = parentNode.IndexOf(targetNode);
                if (indexOf < parentNode.Count - 1)
                {
                    ElseViewModel elseView = null;
                    if (targetNode is IfViewModel)
                    {
                        if (parentNode.Count > indexOf + 1)
                        {
                            if (parentNode[indexOf + 1] is ElseViewModel)
                            {
                                elseView = parentNode[indexOf + 1] as ElseViewModel;
                            }
                        }
                    }

                    if (elseView is not null &&
                        parentNode.Count > indexOf + 3 &&
                        parentNode[indexOf + 2] is IfViewModel &&
                        parentNode[indexOf + 3] is ElseViewModel)
                    {
                        parentNode.Remove(targetNode);
                        parentNode.Insert(indexOf + 3, targetNode);
                        parentNode.Remove(elseView);
                        parentNode.Insert(indexOf + 3, elseView);
                    }
                    else if (elseView is not null)
                    {
                        if (parentNode.Count < indexOf + 3)
                        {
                            return;
                        }
                        parentNode.Remove(targetNode);
                        parentNode.Insert(indexOf + 2, targetNode);
                        parentNode.Remove(elseView);
                        parentNode.Insert(indexOf + 2, elseView);
                    }
                    else if (parentNode.Count > indexOf + 2 &&
                           parentNode[indexOf + 1] is IfViewModel &&
                           parentNode[indexOf + 2] is ElseViewModel)
                    {
                        parentNode.Remove(targetNode);
                        parentNode.Insert(indexOf + 2, targetNode);
                    }
                    else
                    {

                        parentNode.Remove(targetNode);
                        parentNode.Insert(indexOf + 1, targetNode);
                    }
                    targetNode.ShouldFocus = true;
                    ReLoadNumber();
                }
            }
        }
        /// <summary>
        /// 记录已订阅的节点集合，避免重复注册变化事件
        /// </summary>
        private readonly HashSet<ObservableCollection<TreeNodeBase>> numberedCollections = new();
        private readonly HashSet<TreeNodeBase> validationNodes = new();
        private readonly HashSet<INotifyCollectionChanged> validationCollections = new();
        private bool contextValidationPending;
        private bool contextValidationRunning;

        private void RequestContextValidation()
        {
            if (contextValidationPending || contextValidationRunning) return;
            contextValidationPending = true;
            System.Windows.Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
            {
                contextValidationPending = false;
                ValidateContext();
            }));
        }

        private void ValidateContext()
        {
            if (contextValidationRunning) return;
            contextValidationRunning = true;
            try { TreeHelper<TreeNodeBase>.ValidateContext(TreeNodes); }
            finally { contextValidationRunning = false; }
        }

        private void ValidationPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(TreeNodeBase.IsVerification) or nameof(TreeNodeBase.ErrorMsg)
                or nameof(TreeNodeBase.ContextError) or nameof(TreeNodeBase.Number) or nameof(TreeNodeBase.ShouldFocus)) return;
            if (!contextValidationRunning) RefreshValidationSubscriptions();
        }

        private void ValidationCollectionChanged(object sender, NotifyCollectionChangedEventArgs e) => RequestContextValidation();

        private void RefreshValidationSubscriptions()
        {
            var current = new HashSet<TreeNodeBase>();
            var collections = new HashSet<INotifyCollectionChanged>();
            void Visit(IEnumerable<TreeNodeBase> nodes)
            {
                foreach (var node in nodes)
                {
                    if (!current.Add(node)) continue;
                    foreach (var property in node.GetType().GetProperties())
                    {
                        if (property.GetIndexParameters().Length == 0 && property.CanRead
                            && typeof(INotifyCollectionChanged).IsAssignableFrom(property.PropertyType)
                            && property.GetValue(node) is INotifyCollectionChanged collection) collections.Add(collection);
                    }
                    Visit(node.Children);
                }
            }
            Visit(TreeNodes);
            foreach (var node in validationNodes.Except(current))
            {
                node.PropertyChanged -= ValidationPropertyChanged;
                node.ContextValidationRequested = null;
            }
            foreach (var node in current.Except(validationNodes))
            {
                node.PropertyChanged += ValidationPropertyChanged;
                node.ContextValidationRequested = RequestContextValidation;
            }
            foreach (var collection in validationCollections.Except(collections)) collection.CollectionChanged -= ValidationCollectionChanged;
            foreach (var collection in collections.Except(validationCollections)) collection.CollectionChanged += ValidationCollectionChanged;
            validationNodes.Clear();
            validationNodes.UnionWith(current);
            validationCollections.Clear();
            validationCollections.UnionWith(collections);
            RequestContextValidation();
        }

        /// <summary>
        /// 节点新增、删除、移动或重置后同步显示序号
        /// </summary>
        private void NodeCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshNodeNumbers();
            RefreshVariableModelsFromTree();
        }

        /// <summary>
        /// 按父节点及其子节点的显示顺序连续编号，并维护集合订阅
        /// </summary>
        private void RefreshNodeNumbers()
        {
            var currentCollections = new HashSet<ObservableCollection<TreeNodeBase>>();
            int index = 1;
            void Visit(ObservableCollection<TreeNodeBase> nodes)
            {
                if (nodes == null || !currentCollections.Add(nodes)) return;
                foreach (var node in nodes)
                {
                    node.Number = index++;
                    Visit(node.Children);
                }
            }
            Visit(TreeNodes);
            foreach (var nodes in numberedCollections.Except(currentCollections).ToList())
                nodes.CollectionChanged -= NodeCollectionChanged;
            foreach (var nodes in currentCollections.Except(numberedCollections))
                nodes.CollectionChanged += NodeCollectionChanged;
            numberedCollections.Clear();
            numberedCollections.UnionWith(currentCollections);
            RefreshValidationSubscriptions();
        }
        /// <summary>
        /// 重新加载编号
        /// </summary>
        private void ReLoadNumber()
        {
            RefreshNodeNumbers();

            CheckSave();
        }

        /// <summary>
        /// 脚本保存回调
        /// </summary>
        private string ScriptSaveCallback()
        {
            if (Uid == AppSession.Instance[0].CurrentScripUid)
            {
                return ScriptHelper.SaveScriptToJson(TreeNodes);
            }
            return "Skip";
        }

        /// <summary>
        /// 脚本加载
        /// </summary>
        /// <param name="info">信息</param>
        private void ScriptLoad(ScriptSaveInfo info)
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }
            ObservableCollection<TreeNodeBase> loadJsonScript = ScriptHelper.LoadJsonScript(info.ScriptContent);
            if (loadJsonScript.Any())
            {
                TreeNodes.Clear();
                foreach (var script in loadJsonScript)
                {
                    SetTransferNodeFromParent(script);
                    TreeNodes.Add(script);
                }
            }
            ScriptEntity.ScriptContent = info.ToJson();
        }

        /// <summary>
        /// 获取变量
        /// </summary>
        private ObservableCollection<VariableModel> GetVariable()
        {
            if (Uid == AppSession.Instance[0].CurrentScripUid)
            {
                return VariableModels;
            }
            return null;
        }

        /// <summary>
        /// 变量保存回调
        /// </summary>
        private string VariableSaveCallback()
        {
            if (Uid == AppSession.Instance[0].CurrentScripUid)
            {
                return VariableModels.ToJson();
            }
            return "Skip";
        }
        /// <summary>
        /// 变量加载
        /// </summary>
        /// <param name="info">信息</param>
        private void VariableLoad(ScriptSaveInfo info)
        {
            if (Uid == AppSession.Instance[0].CurrentScripUid)
            {
                VariableModels =
                    new ObservableCollection<VariableModel>(info.VariableContent.JsonToObject<List<VariableModel>>());
                RefreshVariableModelsFromTree();
            }
        }
        /// <summary>
        /// 设置唯一标识
        /// </summary>
        /// <param name="uid">唯一标识</param>
        public void SetUid(string uid = "")
        {
            if (string.IsNullOrEmpty(uid))
            {
                Uid = Guid.NewGuid().ToString();
            }
            else
            {
                Uid = uid;
            }
            AppSession.Instance[0].CurrentScripUid = Uid;
            if (!AppSession.Instance[0].ScriptContextDictionary.Keys.Contains(Uid))
            {
                AppSession.Instance[0].ScriptContextDictionary.Add(Uid, new ScriptContext());
            }
        }
        /// <summary>
        /// 排序树形节点
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="parentIndex">父节点索引</param>
        private void SortTreeNode(TreeNodeBase node, ref int parentIndex)
        {
            // 设置当前节点的序号
            node.Number = parentIndex++;

            // 如果有子节点，递归排序
            foreach (var child in node.Children)
            {
                SortTreeNode(child, ref parentIndex);
            }
        }


        /// <summary>
        /// 注册服务响应执行上方回调
        /// </summary>
        /// <param name="status">状态</param>
        private void RegisterServiceOnExecutionOverCallback(SystemStatus status)
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }

            isScriptRunning = false;
            isStartingScript = false;
            RefreshStartPauseState();
            IsVariableEnable = true;
            IsPaused = false;
            IsCheckedRun = true;
            IsCheckedStop = false;
            IsCheckedPause = false;
        }
        /// <summary>
        /// 执行启动
        /// </summary>
        private void PerformStart()
        {
            if (Uid != AppSession.Instance[0].CurrentScripUid)
            {
                return;
            }
            bool canExecuted = TreeHelper<TreeNodeBase>.IsCanExecuted(TreeNodes, out string validationMessage);
            if (canExecuted)
            {
                TreeHelper<SubroutineModel>.RemoveTypeNodes(TreeNodes,
                     out var filteredNodes,
                     out var subroutineNodes);
                StringBuilder sb = new StringBuilder();
                ObservableCollection<VariableModel> variableLList = null;
                if (DelegateCenterUI.GetVariable != null)
                {
                    var delegates = DelegateCenterUI.GetVariable.GetInvocationList();
                    foreach (Func<ObservableCollection<VariableModel>> de in delegates)
                    {
                        if (de.Invoke() == null)
                        {
                            continue;
                        }
                        else
                        {
                            variableLList = de.Invoke();
                            break;
                        }
                    }
                }
                if (variableLList != null)
                {
                    sb.Append(CodeGenerator.GetVariableCode(variableLList));
                }
                sb.Append(CodeGenerator.GenerateCode(subroutineNodes));
                sb.Append(CodeGenerator.GenerateCode(filteredNodes));
                if (string.IsNullOrWhiteSpace(sb.ToString()))
                {
                    MessageBox.Show("Execution failed，The script cannot be empty.", "Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                registerService.StartExecution(sb.ToString());
            }
            else
            {
                MessageBox.Show(validationMessage, "节点校验失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            //Thread.Sleep(5000);
            //AppSession.Instance[0].SystemStatus = SystemStatus.Pause;
            //Debug.WriteLine(AppSession.Instance[0].SystemStatus);
            //Thread.Sleep(5000);
            //AppSession.Instance[0].SystemStatus = SystemStatus.Runing;
            //Debug.WriteLine(AppSession.Instance[0].SystemStatus);
            //Thread.Sleep(5000);
            //codeExecutor.StopExecute();
            //AppSession.Instance[0].SystemStatus = SystemStatus.Stop;
            //Debug.WriteLine(AppSession.Instance[0].SystemStatus);
            //Console.WriteLine();
        }

        /// <summary>
        /// 查找父节点节点
        /// </summary>
        /// <param name="root">根节点</param>
        /// <param name="targetUid">目标唯一标识</param>
        private TreeNodeBase FindParentNode(TreeNodeBase root, string targetUid)
        {
            // 检查当前节点的子节点是否包含目标节点
            foreach (var child in root.Children)
            {
                if (child.Uid == targetUid)
                {
                    return root; // 找到父节点
                }

                // 递归检查子节点的子节点
                var parent = FindParentNode(child, targetUid);
                if (parent != null)
                {
                    return parent;
                }
            }

            return null; // 未找到
        }
        /// <summary>
        /// 移除节点来源父节点
        /// </summary>
        /// <param name="node">节点</param>
        private void RemoveNodeFromParent(TreeNodeBase node)
        {

            // 从父节点的Children集合中移除
            foreach (var parent in TreeNodes)
            {
                if (parent.Children.Contains(node))
                {
                    parent.Children.Remove(node);
                    return;
                }

                // 递归检查子节点
                RemoveFromChildren(parent, node);
            }

            // 从根节点移除
            if (TreeNodes.Contains(node))
            {
                TreeNodes.Remove(node);
            }
        }
        /// <summary>
        /// 设置转运节点来源父节点
        /// </summary>
        /// <param name="node">节点</param>
        private void SetTransferNodeFromParent(TreeNodeBase node)
        {
            if (node is TransferViewModel treeNode)
            {
                ShareProperty share = treeNode.PickUpTypeList.FirstOrDefault(p => p.Name == treeNode.PickUpTypeId.Name);
                treeNode.PickUpTypeId = share;
                if (treeNode.PlacementTypeId == null)
                    treeNode.PlacementTypeId = new();
                ShareProperty share2 = treeNode.PlacementTypeList.FirstOrDefault(p => p.Name == treeNode.PlacementTypeId.Name);
                treeNode.PlacementTypeId = share2;
            }
            if (node is GetTipsViewModel getTipsViewModel)
            {
                ShareProperty share = getTipsViewModel.TipTypeList.FirstOrDefault(p => p.Name == getTipsViewModel.TipTypeId.Name);

                getTipsViewModel.TipTypeId = share;
            }
            //if (node is AspirateViewModel aspirateViewModel)
            //{
            //    ShareProperty share = aspirateViewModel.LabWareList.FirstOrDefault(p => p.Name == aspirateViewModel.LabWareId.Name);
            //    aspirateViewModel.LabWareId = share;
            //}
            //if (node is DispenseViewModel dispenseViewModel)
            //{
            //    ShareProperty share = dispenseViewModel.LabWareList.FirstOrDefault(p => p.Name == dispenseViewModel.LabWareId.Name);
            //    dispenseViewModel.LabWareId = share;
            //}
            //if (node is MixViewModel mixViewModel)
            //{
            //    ShareProperty share = mixViewModel.LabWareList.FirstOrDefault(p => p.Name == mixViewModel.LabWareId.Name);
            //    mixViewModel.LabWareId = share;
            //}
            if (node.CanHaveChildren && node.Children.Any())
            {
                foreach (var child in node.Children)
                {
                    SetTransferNodeFromParent(child);
                }
            }
        }

        /// <summary>
        /// 移除来源子节点
        /// </summary>
        /// <param name="parent">父节点</param>
        /// <param name="nodeToRemove">节点目标移除</param>
        private void RemoveFromChildren(TreeNodeBase parent, TreeNodeBase nodeToRemove)
        {
            foreach (var child in parent.Children)
            {
                if (child.Children.Contains(nodeToRemove))
                {
                    child.Children.Remove(nodeToRemove);
                    return;
                }
                RemoveFromChildren(child, nodeToRemove);
            }
        }

        /// <summary>
        /// 判断是否总线其他
        /// </summary>
        /// <param name="nodes">节点</param>
        /// <param name="elseViewModel">其他视图模型</param>
        private bool IsCanElse(ObservableCollection<TreeNodeBase> nodes, ElseViewModel elseViewModel)
        {
            if (elseViewModel is not null)
            {
                if (nodes.Any())
                {
                    if (nodes.Last() is IfViewModel)
                    {
                        return true;
                    }
                }
                //MessageBox.Show("Else must be inserted into the If module.");
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取条件下方其他
        /// </summary>
        /// <param name="ifViewModel">条件视图模型</param>
        private ElseViewModel GetIfBelowElse(IfViewModel ifViewModel)
        {
            if (ifViewModel is not null)
            {
                var treeNodeBases = GetParentNode(ifViewModel);
                int indexOf = treeNodeBases.IndexOf(ifViewModel);
                if (treeNodeBases.Count > indexOf + 1)
                {
                    if (treeNodeBases[indexOf + 1] is ElseViewModel)
                    {
                        return treeNodeBases[indexOf + 1] as ElseViewModel;
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 委托初始化
        /// </summary>
        private void DelegateInit()
        {
            if (DelegateCenterUI.GetVariable == null || !DelegateCenterUI.GetVariable.GetInvocationList().Contains(GetVariable))
            {
                DelegateCenterUI.GetVariable += GetVariable;
                DelegateCenterUI.RefreshVariableModel += RefreshVariableModelsFromTree;
                DelegateCenterUI.VariableSaveCallback += VariableSaveCallback;
                DelegateCenterUI.VariableLoad += VariableLoad;
                DelegateCenterUI.ScriptSaveCallback += ScriptSaveCallback;
                DelegateCenterUI.ScriptStartExecute += PerformStart;
                DelegateCenterUI.ScriptLoad += ScriptLoad;
                DelegateCenterUI.UpMove += UpMove;
                DelegateCenterUI.DownMove += DownMove;
                DelegateCenterUI.CopyNode += CopyNode;
                DelegateCenterUI.PasteNode += PasteNode;
                DelegateCenterUI.Delete += DeleteNode;
                DelegateCenterUI.Revoke += Revoke;
                DelegateCenterUI.FindLevel += FindLevel;
                DelegateCenterUI.CheckSave += CheckSave;
            }
        }

        /// <summary>
        /// 未委托
        /// </summary>
        private void UnDelegate()
        {
            DelegateCenterUI.GetVariable -= GetVariable;
            DelegateCenterUI.RefreshVariableModel -= RefreshVariableModelsFromTree;
            DelegateCenterUI.VariableSaveCallback -= VariableSaveCallback;
            DelegateCenterUI.VariableLoad -= VariableLoad;
            DelegateCenterUI.ScriptSaveCallback -= ScriptSaveCallback;
            DelegateCenterUI.ScriptStartExecute -= PerformStart;
            DelegateCenterUI.ScriptLoad -= ScriptLoad;
            DelegateCenterUI.UpMove -= UpMove;
            DelegateCenterUI.DownMove -= DownMove;
            DelegateCenterUI.CopyNode -= CopyNode;
            DelegateCenterUI.PasteNode -= PasteNode;
            DelegateCenterUI.Revoke -= Revoke;
            DelegateCenterUI.Delete -= DeleteNode;
            DelegateCenterUI.FindLevel -= FindLevel;
            DelegateCenterUI.CheckSave -= CheckSave;
        }

        /// <summary>
        /// 缓存脚本
        /// </summary>
        private void CacheScript()
        {
            ObservableCollection<TreeNodeBase> cache = new ObservableCollection<TreeNodeBase>();
            foreach (var treeNode in TreeNodes)
            {
                cache.Add(treeNode.Clone() as TreeNodeBase);
            }
            CacheList.Add(cache);
            if (CacheList.Count > 5)
            {
                CacheList.RemoveAt(0);
            }
        }
        /// <summary>
        /// 设置脚本实体
        /// </summary>
        /// <param name="scriptEntity">脚本实体</param>
        public void SetScriptEntity(ScriptEntity scriptEntity)
        {
            if (scriptEntity is null)
            {
                ScriptEntity = new ScriptEntity();
                ScriptEntity.ScriptContent = "";
            }
            else
            {
                ScriptEntity = scriptEntity;
            }
            Rename = ScriptEntity.ScriptName;
            CheckSave();
        }
        /// <summary>
        /// 拖拽上方
        /// </summary>
        /// <param name="dropInfo">释放信息</param>
        public void DragOver(IDropInfo dropInfo)
        {
            //if (registerService.GetSystemStatus() is SystemStatus.Runing or SystemStatus.Pause)
            //{
            //    dropInfo.Effects = DragDropEffects.None;
            //    return;
            //}
            //if (dropInfo.Data is TreeNodeBase dragItem && dragItem.IsSource)
            //{
            //    dropInfo.Effects = DragDropEffects.Copy;
            //    dropInfo.DropTargetAdorner = DropTargetAdorners.Insert;
            //}
            //// 允许在TreeView内部重新排序
            //else if (dropInfo.Data is TreeNodeBase && dropInfo.TargetCollection is ObservableCollection<TreeNodeBase>)
            //{
            //    dropInfo.Effects = DragDropEffects.Move;
            //    dropInfo.DropTargetAdorner = DropTargetAdorners.Insert;
            //}
            //else
            //{
            //    dropInfo.Effects = DragDropEffects.None;
            //}
        }

        /// <summary>
        /// 释放
        /// </summary>
        /// <param name="dropInfo">释放信息</param>
        public void Drop(IDropInfo dropInfo)
        {

            //CacheScript();
            //int insertIndex = 0;
            //switch (dropInfo.InsertPosition)
            //{
            //    case RelativeInsertPosition.BeforeTargetItem:
            //        insertIndex = 0;
            //        break;
            //    case RelativeInsertPosition.AfterTargetItem:
            //        insertIndex = 1;
            //        break;
            //    case RelativeInsertPosition.TargetItemCenter | RelativeInsertPosition.BeforeTargetItem:
            //    case RelativeInsertPosition.TargetItemCenter | RelativeInsertPosition.AfterTargetItem:
            //    case RelativeInsertPosition.TargetItemCenter:
            //        insertIndex = 2;
            //        break;
            //}
            //if (dropInfo.Data is TreeNodeBase dragItem && dragItem.IsSource)
            //{
            //    var newNode = dragItem.Clone() as TreeNodeBase;

            //    ElseViewModel elseViewModel = null;
            //    if (newNode is ElseViewModel)
            //    {
            //        elseViewModel = newNode as ElseViewModel;
            //    }
            //    if (dropInfo.TargetItem is TreeNodeBase parentNode && parentNode.CanHaveChildren && insertIndex == 2)
            //    {
            //        if (elseViewModel is not null && parentNode is IfViewModel)
            //        {
            //            var treeNodeBases = GetParentNode(parentNode);
            //            int indexOf = treeNodeBases.IndexOf(parentNode);
            //            if (treeNodeBases.Count <= indexOf + 1 || treeNodeBases[indexOf + 1] is not ElseViewModel)
            //            {
            //                treeNodeBases.Insert(indexOf + 1, newNode);
            //            }
            //        }
            //        else
            //        {
            //            bool isCanElse = IsCanElse(parentNode.Children, elseViewModel);
            //            if (!isCanElse)
            //            {
            //                return;
            //            }
            //            // 作为子节点添加
            //            parentNode.Children.Add(newNode);
            //        }
            //    }
            //    else if (dropInfo.TargetItem is TreeNodeBase parent)
            //    {
            //        if (elseViewModel is not null)
            //        {
            //            return;
            //        }

            //        if (insertIndex == 2) insertIndex = 1;
            //        if (TreeNodes.Contains(parent))
            //        {
            //            RemoveNodeFromParent(newNode);
            //            int indexOf = TreeNodes.IndexOf(parent);
            //            TreeNodes.Insert(indexOf + insertIndex, newNode);
            //            ReLoadNumber();
            //            thisUserControl.Focus();
            //            return;
            //        }
            //        foreach (var root in TreeNodes.ToList())
            //        {
            //            var nodeBase = FindParentNode(root, parent.Uid);
            //            if (nodeBase != null)
            //            {
            //                int indexOf = nodeBase.Children.IndexOf(parent);
            //                nodeBase.Children.Insert(indexOf + insertIndex, newNode);
            //                ReLoadNumber();
            //                thisUserControl.Focus();
            //                return;
            //            }
            //        }
            //        TreeNodes.Add(newNode);
            //    }
            //    else
            //    {
            //        bool isCanElse = IsCanElse(TreeNodes, elseViewModel);
            //        if (!isCanElse)
            //        {
            //            return;
            //        }
            //        // 添加到根节点
            //        TreeNodes.Add(newNode);
            //    }
            //}
            //else if (dropInfo.Data is TreeNodeBase treeNode)
            //{
            //    // TreeView内部移动节点
            //    ElseViewModel elseViewModel = null;
            //    if (treeNode is ElseViewModel)
            //    {
            //        elseViewModel = treeNode as ElseViewModel;
            //    }
            //    IfViewModel ifViewModel = null;
            //    if (treeNode is IfViewModel)
            //    {
            //        ifViewModel = treeNode as IfViewModel;
            //    }
            //    if (dropInfo.TargetItem is TreeNodeBase targetParent)
            //    {
            //        if (treeNode == targetParent)
            //        {
            //            return;
            //        }
            //        if (targetParent.CanHaveChildren && insertIndex == 2)
            //        {
            //            foreach (var root in TreeNodes.ToList())
            //            {
            //                var nodeBase = FindParentNode(root, targetParent.Uid);
            //                if (nodeBase != null)
            //                {
            //                    if (nodeBase == treeNode)
            //                    {
            //                        return;
            //                    }
            //                }
            //            }
            //            if (elseViewModel is not null && targetParent is IfViewModel)
            //            {
            //                var treeNodeBases = GetParentNode(targetParent);
            //                int indexOf = treeNodeBases.IndexOf(targetParent);
            //                if (treeNodeBases.Count <= indexOf + 1 || treeNodeBases[indexOf + 1] is not ElseViewModel)
            //                {
            //                    RemoveNodeFromParent(treeNode);
            //                    indexOf = treeNodeBases.IndexOf(targetParent);
            //                    treeNodeBases.Insert(indexOf + 1, treeNode);

            //                }
            //            }
            //            else
            //            {
            //                bool isCanElse = IsCanElse(targetParent.Children, elseViewModel);
            //                if (!isCanElse)
            //                {
            //                    return;
            //                }

            //                ElseViewModel ifElse = GetIfBelowElse(ifViewModel);
            //                if (ifElse == targetParent)
            //                {
            //                    return;
            //                }
            //                // 从原位置移除
            //                RemoveNodeFromParent(treeNode);
            //                // 添加到新位置
            //                targetParent.Children.Add(treeNode);

            //                if (ifElse is not null)
            //                {
            //                    // 从原位置移除
            //                    RemoveNodeFromParent(ifElse);
            //                    // 添加到新位置
            //                    targetParent.Children.Add(ifElse);
            //                }
            //            }

            //        }
            //        else
            //        {
            //            if (elseViewModel is not null)
            //            {
            //                return;
            //            }

            //            ElseViewModel ifElse = GetIfBelowElse(ifViewModel);

            //            if (TreeNodes.Contains(targetParent))
            //            {
            //                RemoveNodeFromParent(treeNode);
            //                int indexOf = TreeNodes.IndexOf(targetParent);
            //                TreeNodes.Insert(indexOf + insertIndex, treeNode);
            //                if (ifElse is not null)
            //                {
            //                    RemoveNodeFromParent(ifElse);
            //                    indexOf = TreeNodes.IndexOf(treeNode);
            //                    TreeNodes.Insert(indexOf + 1, ifElse);
            //                }
            //                ReLoadNumber();
            //                thisUserControl.Focus();
            //                return;
            //            }
            //            foreach (var root in TreeNodes.ToList())
            //            {
            //                var nodeBase = FindParentNode(root, targetParent.Uid);
            //                if (nodeBase != null)
            //                {
            //                    if (nodeBase == treeNode)
            //                    {
            //                        return;
            //                    }
            //                    RemoveNodeFromParent(treeNode);
            //                    int indexOf = nodeBase.Children.IndexOf(targetParent);
            //                    nodeBase.Children.Insert(indexOf + insertIndex, treeNode);
            //                    if (ifElse is not null)
            //                    {
            //                        RemoveNodeFromParent(ifElse);
            //                        indexOf = nodeBase.Children.IndexOf(treeNode);
            //                        nodeBase.Children.Insert(indexOf + 1, ifElse);
            //                    }
            //                    ReLoadNumber();
            //                    thisUserControl.Focus();
            //                    return;
            //                }
            //            }
            //        }
            //    }
            //    else
            //    {
            //        bool isCanElse = IsCanElse(TreeNodes, elseViewModel);
            //        if (!isCanElse)
            //        {
            //            return;
            //        }
            //        ElseViewModel ifElse = GetIfBelowElse(ifViewModel);
            //        // 移动到根节点
            //        RemoveNodeFromParent(treeNode);
            //        TreeNodes.Add(treeNode);
            //        if (ifElse is not null)
            //        {
            //            // 从原位置移除
            //            RemoveNodeFromParent(ifElse);
            //            // 添加到新位置
            //            TreeNodes.Add(ifElse);
            //        }
            //    }
            //}
            //ReLoadNumber();
            //thisUserControl.Focus();
        }
        #endregion
        /// <summary>
        /// 获取或设置拖拽边框
        /// </summary>
        private Border DragBorder { get; set; }
        /// <summary>
        /// 获取或设置边框列表
        /// </summary>
        private List<Border> BorderList { get; set; }

        /// <summary>
        /// 右侧释放插入
        /// </summary>
        /// <param name="targetControlDataContext">目标控件数据上下文</param>
        /// <param name="targetControl">目标控件</param>
        /// <param name="underMouseItem">下方鼠标项</param>
        /// <param name="DataModel">数据模型</param>
        /// <param name="fatherItem">父节点项</param>
        /// <param name="DataContext">数据上下文</param>
        private void RightDropInsert(object targetControlDataContext, UIElement targetControl, UIElement underMouseItem, FrameworkElement DataModel, object fatherItem, TreeNodeBase DataContext)
        {
            switch (targetControlDataContext)
            {
                case IfViewModel ifViewModel:
                    Point position1 = Mouse.GetPosition(targetControl);
                    var index1 = GetRightElementGoWhereIndex(underMouseItem, DataModel);
                    ResetMarginsInTreeViewItems(targetControl as TreeViewItem);
                    RightDropRemove(fatherItem, DataContext);
                    if (index1 == -1) return;
                    ifViewModel.Children.Insert(index1, DataContext);
                    break;
                case SubroutineViewModel subroutineViewModel:
                    Point position2 = Mouse.GetPosition(targetControl);
                    var index2 = GetRightElementGoWhereIndex(underMouseItem, DataModel);
                    ResetMarginsInTreeViewItems(targetControl as TreeViewItem);
                    RightDropRemove(fatherItem, DataContext);
                    if (index2 == -1) return;
                    subroutineViewModel.Children.Insert(index2, DataContext);
                    break;
                case GroupViewModel groupViewModel:
                    Point position3 = Mouse.GetPosition(targetControl);
                    var index3 = GetRightElementGoWhereIndex(underMouseItem, DataModel);
                    ResetMarginsInTreeViewItems(targetControl as TreeViewItem);
                    RightDropRemove(fatherItem, DataContext);
                    if (index3 == -1) return;
                    groupViewModel.Children.Insert(index3, DataContext);
                    break;
                case LoopViewModel loopViewModel:
                    Point position4 = Mouse.GetPosition(targetControl);
                    var index4 = GetRightElementGoWhereIndex(underMouseItem, DataModel);
                    ResetMarginsInTreeViewItems(targetControl as TreeViewItem);
                    RightDropRemove(fatherItem, DataContext);
                    if (index4 == -1) return;
                    loopViewModel.Children.Insert(index4, DataContext);
                    break;
                case ElseViewModel elseViewModel:
                    Point position5 = Mouse.GetPosition(targetControl);
                    var index5 = GetRightElementGoWhereIndex(underMouseItem, DataModel);
                    ResetMarginsInTreeViewItems(targetControl as TreeViewItem);
                    RightDropRemove(fatherItem, DataContext);
                    if (index5 == -1) return;
                    elseViewModel.Children.Insert(index5, DataContext);
                    break;
                case ScriptEditViewModel scriptEditViewModel:
                    Point position = Mouse.GetPosition(targetControl);
                    var index = GetRightElementGoWhereIndex(underMouseItem, DataModel);
                    for (int i = 0; i < (targetControl as TreeView).Items.Count; i++)
                    {
                        var getelement2 = GetUserControlFromTreeViewItem(GetElementAtIndex(targetControl as TreeView, i) as TreeViewItem);
                        if (getelement2 != null)
                        {
                            getelement2.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                        }
                    }
                    RightDropRemove(fatherItem, DataContext);
                    scriptEditViewModel.TreeNodes.Insert(index, DataContext);
                    break;
            }
        }
        /// <summary>
        /// 右侧释放移除
        /// </summary>
        /// <param name="fatherItem">父节点项</param>
        /// <param name="DataContext">数据上下文</param>
        private void RightDropRemove(object fatherItem, TreeNodeBase DataContext)
        {
            switch (fatherItem)
            {
                case SubroutineViewModel subroutineViewModel:
                    subroutineViewModel.Children.Remove(DataContext);
                    break;
                case GroupViewModel groupViewModel:
                    groupViewModel.Children.Remove(DataContext);
                    break;
                case LoopViewModel loopViewModel:
                    loopViewModel.Children.Remove(DataContext);
                    break;
                case ElseViewModel elseViewModel:
                    elseViewModel.Children.Remove(DataContext);
                    break;
                case IfViewModel ifViewModel1:
                    ifViewModel1.Children.Remove(DataContext);
                    break;
                case ScriptEditViewModel scriptEditViewModel:
                    scriptEditViewModel.TreeNodes.Remove(DataContext);
                    break;
            }
        }
        /// <summary>
        /// 左侧释放
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void LeftDrop(DropEventArgs e)
        {
            UIElement targetElement = e.DropTarget;
            UIElement sourceControl = e.DragSource as UIElement;
            UIElement underMouseItem = GetUnderMouseItem(targetElement);
            UIElement targetControl = GetElementGoWhere(underMouseItem) as UIElement;
            var targetControlDataContext = targetControl?.GetValue(FrameworkElement.DataContextProperty);
            TreeNodeBase sourceControlClone = NewTreeNode(sourceControl);
            LeftDropInsert(targetControlDataContext, targetControl, underMouseItem, sourceControlClone);
            ResetAllBorders();
            RemoveAllBorders();
            if (targetControl is not TreeView)
            {
                targetControl = GetTreeView(targetControl as DependencyObject);
                ResetMarginsInTreeViewItems(targetControl as TreeView);
            }
            else
            {
                ResetMarginsInTreeViewItems(targetControl as TreeView);
            }
        }

        /// <summary>
        /// 右侧释放
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void RightDrop(DropEventArgs e)
        {
            UIElement targetElement = e.DropTarget;
            FrameworkElement DataModel = e.DragSource as FrameworkElement;
            UIElement underMouseItem = GetUnderMouseItem(targetElement);
            UIElement elementUnderMouse = GetElementUnderMouse1<UIElement>(targetElement);
            UIElement targetControl = GetElementGoWhere(underMouseItem) as UIElement;
            var targetControlDataContext = targetControl?.GetValue(FrameworkElement.DataContextProperty);
            UIElement fatherUIElement = GetElementGoWhere(GetTreeViewOrTreeViewItem(DataModel) as UIElement) as UIElement;
            var fatherItem = fatherUIElement?.GetValue(FrameworkElement.DataContextProperty);
            TreeNodeBase DataContext = DataModel?.GetValue(FrameworkElement.DataContextProperty) as TreeNodeBase;
            RightDropInsert(targetControlDataContext, targetControl, underMouseItem, DataModel, fatherItem, DataContext);
            ResetAllBorders();
            if (targetControl is not TreeView)
            {
                targetControl = GetTreeView(targetControl as DependencyObject);
                ResetMarginsInTreeViewItems(targetControl as TreeView);
            }
            else
            {
                ResetMarginsInTreeViewItems(targetControl as TreeView);
            }
        }

        /// <summary>
        /// 右侧释放上方
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void RightDropOver(DragDropMoveEventArgs e)
        {
            UIElement targetElement = e.DropTarget;
            FrameworkElement DataModel = e.DragSource as FrameworkElement;
            UIElement underMouseItem = GetUnderMouseItem(targetElement);
            UIElement targetControl = GetElementGoWhere(underMouseItem) as UIElement;
            UserControl fatherControl = GetPartherViewFromTreeViewItem(targetControl as TreeViewItem);
            var targetControlDataContext = (targetControl as DependencyObject)?.GetValue(FrameworkElement.DataContextProperty);

            if (targetElement != null)
            {
                LeftDropOverExtrude(targetControlDataContext, fatherControl, targetControl, underMouseItem);
            }
        }

        /// <summary>
        /// 获取下方鼠标项
        /// </summary>
        /// <param name="targetElement">目标元素</param>
        private UIElement GetUnderMouseItem(UIElement targetElement)
        {
            UIElement underMouseElement = GetElementUnderMouse1<UIElement>(targetElement);
            return GetTreeViewOrTreeViewItem(underMouseElement) as UIElement;
        }
        /// <summary>
        /// 新建树形节点
        /// </summary>
        /// <param name="sourceControl">来源控件</param>
        private TreeNodeBase NewTreeNode(UIElement sourceControl)
        {
            var sourceControlDataContext = sourceControl?.GetValue(FrameworkElement.DataContextProperty) as TreeNodeBase;
            return sourceControlDataContext.Clone() as TreeNodeBase;
        }
        /// <summary>
        /// 重置边距内部树形视图项
        /// </summary>
        /// <param name="itemsControl">项控件</param>
        private void ResetMarginsInTreeViewItems(TreeViewItem itemsControl)
        {
            if (itemsControl?.Items == null) return;

            for (int i = 0; i < itemsControl.Items.Count; i++)
            {
                var treeViewItem = GetElementAtIndex(itemsControl, i) as TreeViewItem;
              
                var userControl = GetUserControlFromTreeViewItem(treeViewItem); if (userControl == null) continue;
                userControl.Margin = new System.Windows.Thickness(0, 0, 0, 0);
            }
        }
        /// <summary>
        /// 重置边距内部树形视图项
        /// </summary>
        /// <param name="itemsControl">项控件</param>
        private void ResetMarginsInTreeViewItems(TreeView itemsControl)
        {
            if (itemsControl?.Items == null) return;

            for (int i = 0; i < itemsControl.Items.Count; i++)
            {
                var treeViewItem = GetElementAtIndex(itemsControl, i) as TreeViewItem;
                ResetMarginsInTreeViewItems(treeViewItem);
                var userControl = GetUserControlFromTreeViewItem(treeViewItem);
                if (userControl == null) continue;
                userControl.Margin = new System.Windows.Thickness(0, 0, 0, 0);
            }
        }
        /// <summary>
        /// 重置全部边框
        /// </summary>
        private void ResetAllBorders()
        {
            if (DragBorder == null || BorderList == null) return;

            foreach (var border in BorderList.ToList())
            {
                border.BorderThickness = new Thickness(0);
            }
        }
        /// <summary>
        /// 移除全部边框
        /// </summary>
        private void RemoveAllBorders()
        {
            foreach (var border in BorderList.ToList())
            {
                BorderList.Remove(border);
            }
        }
        /// <summary>
        /// 父节点节点插入
        /// </summary>
        /// <param name="fatherNode">父节点节点</param>
        /// <param name="targetControl">目标控件</param>
        /// <param name="underMouseItem">下方鼠标项</param>
        /// <param name="sourceControlClone">来源控件克隆</param>
        private void FatherNodeInsert(TreeNodeBase fatherNode, UIElement targetControl, UIElement underMouseItem, TreeNodeBase sourceControlClone)
        {
            Point position1 = Mouse.GetPosition(targetControl);
            var index1 = GetElementGoWhereIndex(underMouseItem);
            ResetMarginsInTreeViewItems(underMouseItem as TreeViewItem);
            fatherNode.Children.Insert(index1, sourceControlClone);
        }
        /// <summary>
        /// 左侧释放插入
        /// </summary>
        /// <param name="targetControlDataContext">目标控件数据上下文</param>
        /// <param name="targetControl">目标控件</param>
        /// <param name="underMouseItem">下方鼠标项</param>
        /// <param name="sourceControlClone">来源控件克隆</param>
        private void LeftDropInsert(object targetControlDataContext, UIElement targetControl, UIElement underMouseItem, TreeNodeBase sourceControlClone)
        {
            switch (targetControlDataContext)
            {
                case LoopViewModel loopViewModel:
                    FatherNodeInsert(loopViewModel, targetControl, underMouseItem, sourceControlClone);
                    break;
                case ElseViewModel elseViewModel:
                    FatherNodeInsert(elseViewModel, targetControl, underMouseItem, sourceControlClone);
                    break;
                case SubroutineViewModel subroutineViewModel:
                    FatherNodeInsert(subroutineViewModel, targetControl, underMouseItem, sourceControlClone);
                    break;
                case GroupViewModel groupViewModel:
                    FatherNodeInsert(groupViewModel, targetControl, underMouseItem, sourceControlClone);
                    break;
                case IfViewModel ifViewModel:
                    FatherNodeInsert(ifViewModel, targetControl, underMouseItem, sourceControlClone);
                    break;
                case ScriptEditViewModel scriptEditViewModel:
                    Point position = Mouse.GetPosition(targetControl);
                    var index2 = GetElementGoWhereIndex(underMouseItem);
                    for (int i = 0; i < (targetControl as TreeView).Items.Count; i++)
                    {
                        var getelement2 = GetUserControlFromTreeViewItem(GetElementAtIndex(targetControl as TreeView, i) as TreeViewItem);
                        if (getelement2 != null)
                        {
                            getelement2.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                        }
                    }
                    scriptEditViewModel.TreeNodes.Insert(index2, sourceControlClone);
                    break;
                default:
                    Debug.WriteLine("Dropped on unknown type");
                    break;
            }
        }
      
        /// <summary>
        /// 左侧释放上方拉伸
        /// </summary>
        /// <param name="targetControlDataContext">目标控件数据上下文</param>
        /// <param name="fatherControl">父节点控件</param>
        /// <param name="targetControl">目标控件</param>
        /// <param name="underMouseItem">下方鼠标项</param>
        private void LeftDropOverExtrude(object targetControlDataContext, UserControl fatherControl, UIElement targetControl, UIElement underMouseItem)
        {
            ResetAllBorders();
            RemoveAllBorders();
            switch (targetControlDataContext)
            {
                case IfViewModel ifViewModel:
                case SubroutineViewModel subroutineViewModel:
                case ElseViewModel elseViewModel:
                case LoopViewModel loopViewModel:
                case GroupViewModel groupViewModel:
                    Extrude(fatherControl, targetControl, underMouseItem);
                    break;
                case ScriptEditViewModel scriptEditViewModel:
                    Point position = Mouse.GetPosition(underMouseItem);
                    var index = GetElementGoWhereIndex(underMouseItem);
                    for (int i = 0; i < (targetControl as TreeView).Items.Count; i++)
                    {
                        var getelement = GetUserControlFromTreeViewItem(GetElementAtIndex(targetControl as TreeView, i) as TreeViewItem);
                        if (getelement != null)
                        {
                            if (i == index - 1 || i == index)
                            {
                                if (i == index)
                                {
                                    getelement.Margin = new System.Windows.Thickness(0, 20, 0, 0);
                                }
                                else
                                {
                                    getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                }
                            }
                            else
                            {
                                getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                            }
                        }
                    }
                    break;
            }
         //   ResetAllBorders();
           // RemoveAllBorders();
        }
        /// <summary>
        /// 拉伸
        /// </summary>
        /// <param name="fatherControl">父节点控件</param>
        /// <param name="targetControl">目标控件</param>
        /// <param name="underMouseItem">下方鼠标项</param>
        private void Extrude(UserControl fatherControl, UIElement targetControl, UIElement underMouseItem)
        {
            if (fatherControl is IfView || fatherControl is SubRoutineView || fatherControl is LoopView || fatherControl is ElseView || fatherControl is GroupView)
            {
                switch (fatherControl)
                {
                    case IfView ifView:
                        DragBorder = ifView.DragBorder;
                        break;
                    case SubRoutineView subRoutineView:
                        DragBorder = subRoutineView.DragBorder;
                        break;
                    case LoopView loopView:
                        DragBorder = loopView.DragBorder;
                        break;
                    case ElseView elseView:
                        DragBorder = elseView.DragBorder;
                        break;
                    case GroupView groupview:
                        DragBorder = groupview.DragBorder;
                        break;
                }
            }
            if (DragBorder == null) return;
            DragBorder.BorderBrush = Brushes.Green;
            DragBorder.BorderThickness = new Thickness(2);
            BorderList.Add(DragBorder);
            Point position1 = Mouse.GetPosition(fatherControl);
            var index1 = GetElementGoWhereIndex(underMouseItem);
            for (int i = 0; i < (targetControl as TreeViewItem).Items.Count; i++)
            {
                var getelement = GetUserControlFromTreeViewItem(GetElementAtIndex(targetControl as TreeViewItem, i) as TreeViewItem);

                if (getelement != null)
                {
                    if (i == index1 - 1 || i == index1)
                    {
                        if (i == index1)
                        {
                            getelement.Margin = new System.Windows.Thickness(0, 20, 0, 0);
                        }
                        else
                        {
                            getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                        }
                    }
                    else
                    {
                        getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                    }
                }
            }
           
        }
        /// <summary>
        /// 左侧释放上方
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void LeftDropOver(DragDropMoveEventArgs e)
        {
            UIElement targetElement = e.DropTarget;
            UIElement underMouseItem = GetUnderMouseItem(targetElement);
            UIElement targetControl = GetElementGoWhere(underMouseItem) as UIElement;
            UserControl fatherControl = GetPartherViewFromTreeViewItem(targetControl as TreeViewItem);
            var targetControlDataContext = (targetControl as DependencyObject)?.GetValue(FrameworkElement.DataContextProperty);

            if (targetElement != null)
            {
                LeftDropOverExtrude(targetControlDataContext, fatherControl, targetControl, underMouseItem);
            }
        }


        /// <summary>
        /// 获取元素位置索引
        /// </summary>
        /// <param name="container">容器</param>
        /// <param name="index">索引</param>
        public UIElement GetElementAtIndex(ItemsControl container, int index)
        {
            if (container == null || index < 0)
                return null;

            // 对于TreeView/TreeViewItem，使用ItemContainerGenerator获取容器
            DependencyObject containerElement = container.ItemContainerGenerator.ContainerFromIndex(index);

            return containerElement as UIElement;
        }

        /// <summary>
        /// 查找父节点
        /// </summary>
        /// <param name="child">子节点</param>
        public T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            if (child == null) return null;
            DependencyObject parent = VisualTreeHelper.GetParent(child);

            while (parent != null && !(parent is T))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }

            return parent as T;
        }

        /// <summary>
        /// 获取树形视图或树形视图项
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetTreeViewOrTreeViewItem(DependencyObject child)
        {
            DependencyObject parent = child;
            while (parent != null)
            {
                if (parent != null && (IsCanHaveChildView1(parent)))
                {
                    return parent;
                }
                if (parent is TreeView treeView)
                {
                    return treeView;
                }

                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }

        /// <summary>
        /// 获取树形视图或树形视图项1
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetTreeViewOrTreeViewItem1(DependencyObject child)
        {
            DependencyObject parent = child;
            while (parent != null)
            {
                if (parent is TreeView treeView)
                {
                    return treeView;
                }
                if (parent != null && (IsCanHaveChildView(parent, child)))
                {
                    return parent;
                }
                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }
        /// <summary>
        /// 获取树形视图
        /// </summary>
        /// <param name="child">子节点</param>
        public TreeView GetTreeView(DependencyObject child)
        {
            DependencyObject parent = child;
            while (parent != null)
            {
                if (parent is TreeView treeView)
                {
                    return treeView;
                }
                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }
        /// <summary>
        /// 获取元素前往条件
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetElementGoWhere(DependencyObject child)
        {
            DependencyObject parent = child;
            Point position = Mouse.GetPosition(parent as IInputElement);
            FrameworkElement uIElement = parent as FrameworkElement;
            if (uIElement is TreeView)
            { return uIElement; }
            else
            {
                var fartherItem = GetTreeViewOrTreeViewItem1(child);
                if (fartherItem == null)
                {
                    return null;
                }
                else if (fartherItem != null)
                {
                    var item = parent as TreeViewItem;
                    TreeNodeBase fatherItem = item.DataContext as TreeNodeBase;
                    if (fatherItem.CanHaveChildren)
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 3 && position.Y < (uint)uIElement.ActualHeight / 3 * 2)
                        {
                            return parent;
                        }
                        //分鼠标三段
                        else if (position.Y >= (uint)uIElement.ActualHeight / 3)
                        {
                            return GetTreeViewOrTreeViewItem1(parent);
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 3)
                        {
                            return GetTreeViewOrTreeViewItem1(parent);
                        }
                    }
                    else
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 2)
                        {
                            return GetTreeViewOrTreeViewItem1(parent);
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 2)
                        {
                            return GetTreeViewOrTreeViewItem1(parent);
                        }
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 获取元素前往条件索引
        /// </summary>
        /// <param name="child">子节点</param>
        public int GetElementGoWhereIndex(DependencyObject child)
        {
            DependencyObject parent = child;
            Point position = Mouse.GetPosition(parent as IInputElement);
            FrameworkElement uIElement = parent as FrameworkElement;
            if (uIElement is TreeView)
            {
                var treeview = uIElement as TreeView;
                return treeview.Items.Count;
            }
            else
            {
                var fartherItem = GetTreeViewOrTreeViewItem1(child);
                if (fartherItem == null)
                {
                    return -1;
                }
                else if (fartherItem != null)
                {
                    var item = parent as TreeViewItem;
                    TreeNodeBase fatherItem = item.DataContext as TreeNodeBase;
                    if (fatherItem.CanHaveChildren)
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 3 && position.Y < (uint)uIElement.ActualHeight / 3 * 2)
                        {
                            return item.Items.Count;
                        }
                        //分鼠标三段

                        else if (position.Y >= (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext) + 1;
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext) + 1;
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                            }

                        }
                    }
                    else
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext) + 1;
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext) + 1;
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                            }
                        }
                    }
                }
            }
            return -1;
        }
        /// <summary>
        /// 获取右侧元素前往条件索引
        /// </summary>
        /// <param name="child">子节点</param>
        /// <param name="needDragElement">需要拖拽元素</param>
        public int GetRightElementGoWhereIndex(DependencyObject child, FrameworkElement needDragElement)
        {
            DependencyObject parent = child;
            Point position = Mouse.GetPosition(parent as IInputElement);
            FrameworkElement uIElement = parent as FrameworkElement;
            bool isSameElement = false;
            if (uIElement.DataContext.GetHashCode == needDragElement.DataContext.GetHashCode)
            {
                isSameElement = true;
            }
            if (uIElement is TreeView)
            {
                var treeview = uIElement as TreeView;
                var needDragItem = GetTreeViewOrTreeViewItem1(needDragElement);
                var needDragItemParther = GetTreeViewOrTreeViewItem1(needDragItem as DependencyObject);
                if (treeview.GetHashCode == needDragItem.GetHashCode || treeview.GetHashCode == needDragItemParther.GetHashCode)
                    return treeview.Items.Count - 1;
                else return treeview.Items.Count;
            }
            else
            {
                var fartherItem = GetTreeViewOrTreeViewItem1(child);
                if (fartherItem == null)
                {
                    return -1;
                }
                else if (fartherItem != null)
                {

                    var item = parent as TreeViewItem;
                    var fateherItem = item.DataContext as TreeNodeBase;
                    if (fateherItem.CanHaveChildren)
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 3 && position.Y < (uint)uIElement.ActualHeight / 3 * 2)
                        {
                            if (!isSameElement)
                                return item.Items.Count;
                            else { var tree = GetTreeViewOrTreeViewItem1(needDragElement); return (tree as TreeViewItem).Items.IndexOf(needDragElement.DataContext); }
                        }
                        //分鼠标三段

                        else if (position.Y >= (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                if (!isSameElement)
                                {
                                    //    var needDragElementparther= GetTreeViewOrTreeViewItem1(needDragElement);
                                    int oldindex = (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex == -1) return newindex + 1;
                                    if (oldindex < newindex)
                                    {
                                        return newindex;
                                    }
                                    else
                                    {
                                        return oldindex;
                                    }
                                }
                                else
                                    return (treeview as TreeView).Items.IndexOf(item.DataContext);

                            }
                            else if (treeview is TreeViewItem)
                            {
                                if (!isSameElement)
                                    if (!isSameElement)
                                    {
                                        int oldindex = (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                                        int newindex = (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                                        if (oldindex < newindex)
                                        {
                                            return newindex;
                                        }
                                        else
                                        {
                                            return oldindex;
                                        }
                                    }

                                    else
                                        return (treeview as TreeView).Items.IndexOf(item.DataContext);
                                // return (treeview as TreeViewItem).Items.IndexOf(item.DataContext);
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex < newindex)
                                    {if(oldindex==-1) return newindex;
                                    
                                        return oldindex;
                                    }
                                    else
                                    {
                                        return newindex;
                                    }
                                }
                                else
                                    return (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex == -1) return newindex;
                                    if (oldindex < newindex)
                                    {
                                        return oldindex;
                                    }
                                    else
                                    {
                                        return newindex;
                                    }
                                }
                                else
                                    return (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                            }
                        }
                    }
                    else
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex < newindex)
                                    {
                                        return newindex;
                                    }
                                    else
                                    {
                                        return oldindex-1;//todo
                                    }
                                }

                                else
                                    return (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);

                            }
                            else if (treeview is TreeViewItem)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex < newindex)
                                    {
                                        return newindex;
                                    }
                                    else
                                    {
                                        return oldindex;
                                    }
                                }
                                else
                                    return (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex == -1) return newindex;
                                    if (oldindex < newindex)
                                    {
                                        return oldindex;
                                    }
                                    else
                                    {
                                        return newindex;
                                    }
                                }
                                else
                                    return (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex == -1) return newindex;
                                    if (oldindex < newindex)
                                    {
                                        return oldindex;
                                    }
                                    else
                                    {
                                        return newindex;
                                    }
                                }
                                else
                                    return (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                            }
                        }
                    }
                }
            }
            return -1;
        }


        /// <summary>
        /// 获取父节点树形视图项
        /// </summary>
        /// <param name="child">子节点</param>
        public TreeViewItem GetParentTreeViewItem(DependencyObject child)
        {
            DependencyObject parent = child;
            while (parent != null && !(IsCanHaveChildView(parent, child)))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return parent as TreeViewItem;
        }
        /// <summary>
        /// 判断是否总线包含子节点视图1
        /// </summary>
        /// <param name="parent">父节点</param>
        public bool IsCanHaveChildView1(DependencyObject parent)
        {
            if (parent is TreeViewItem)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 判断是否总线包含子节点视图
        /// </summary>
        /// <param name="parent">父节点</param>
        /// <param name="child">子节点</param>
        public bool IsCanHaveChildView(DependencyObject parent, DependencyObject child)
        {
            if (parent is TreeViewItem && parent.GetHashCode != child.GetHashCode)
            {
                var item = parent as TreeViewItem;
                if (item.DataContext is TreeNodeBase)
                {
                    TreeNodeBase partherNode = item.DataContext as TreeNodeBase;
                    if (partherNode.CanHaveChildren)
                        return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 获取条件视图来源树形视图项
        /// </summary>
        /// <param name="treeViewItem">树形视图项</param>
        public IfView GetIfViewFromTreeViewItem(TreeViewItem treeViewItem)
        {
            var contentPresenter = FindVisualChild<ContentPresenter>(treeViewItem);
            if (contentPresenter != null)
            {
                IfView ifView = contentPresenter.ContentTemplate?.LoadContent() as IfView;
                if (ifView != null)
                {
                    return ifView;
                }
                ifView = FindVisualChild<IfView>(contentPresenter);
                if (ifView != null)
                {
                    return ifView;
                }
            }
            return null;
        }
        /// <summary>
        /// 获取父节点视图来源树形视图项
        /// </summary>
        /// <param name="treeViewItem">树形视图项</param>
        public UserControl GetPartherViewFromTreeViewItem(TreeViewItem treeViewItem)
        {
            var contentPresenter = FindVisualChild<ContentPresenter>(treeViewItem);
            if (contentPresenter != null)
            {
                // UserControl partherUserControl = contentPresenter.ContentTemplate?.LoadContent() as UserControl;
                var dataContext = treeViewItem.DataContext;
                switch (dataContext)
                {
                    case IfViewModel ifViewModel:
                        IfView ifView = contentPresenter.ContentTemplate?.LoadContent() as IfView;
                        if (ifView != null)
                            return ifView;
                        ifView = FindVisualChild<IfView>(contentPresenter);
                        if (ifView != null)
                        {
                            return ifView;
                        }
                        break;
                    case GroupViewModel groupViewModel:
                        GroupView groupView = contentPresenter.ContentTemplate?.LoadContent() as GroupView;
                        if (groupView != null)
                            return groupView;
                        groupView = FindVisualChild<GroupView>(contentPresenter);
                        if (groupView != null)
                        {
                            return groupView;
                        }
                        break;
                    case ElseViewModel elseViewModel:
                        ElseView elseView = contentPresenter.ContentTemplate?.LoadContent() as ElseView;
                        if (elseView != null)
                            return elseView;
                        elseView = FindVisualChild<ElseView>(contentPresenter);
                        if (elseView != null)
                        {
                            return elseView;
                        }
                        break;
                    case LoopViewModel loopViewMOdel:
                        LoopView loopView = contentPresenter.ContentTemplate?.LoadContent() as LoopView;
                        if (loopView != null)
                            return loopView;
                        loopView = FindVisualChild<LoopView>(contentPresenter);
                        if (loopView != null)
                        {
                            return loopView;
                        }
                        break;
                    case SubroutineViewModel subroutineViewModel:
                        SubRoutineView subroutineView = contentPresenter.ContentTemplate?.LoadContent() as SubRoutineView;
                        if (subroutineView != null)
                            return subroutineView;
                        subroutineView = FindVisualChild<SubRoutineView>(contentPresenter);
                        if (subroutineView != null)
                        {
                            return subroutineView;
                        }
                        break;
                }
            }
            return null;
        }
        /// <summary>
        /// 获取用户控件来源树形视图项
        /// </summary>
        /// <param name="treeViewItem">树形视图项</param>
        public UserControl GetUserControlFromTreeViewItem(TreeViewItem treeViewItem)
        {
            var contentPresenter = FindVisualChild<ContentPresenter>(treeViewItem);
            if (contentPresenter != null)
            {
                UserControl ifView = contentPresenter.ContentTemplate?.LoadContent() as UserControl;
                if (ifView != null)
                {
                    return ifView;
                }
                ifView = FindVisualChild<UserControl>(contentPresenter);
                if (ifView != null)
                {
                    return ifView;
                }
            }
            return null;
        }

        /// <summary>
        /// 查找可视化子节点
        /// </summary>
        /// <param name="parent">父节点</param>
        public T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                {
                    return result;
                }
                var descendant = FindVisualChild<T>(child);
                if (descendant != null)
                {
                    return descendant;
                }
            }
            return null;
        }

        /// <summary>
        /// 获取元素下方鼠标1
        /// </summary>
        /// <param name="reference">引用</param>
        public T GetElementUnderMouse1<T>(UIElement reference) where T : UIElement
        {
            Point position = Mouse.GetPosition(reference);
            // 使用 InputHitTest 而不是 VisualTreeHelper.HitTest
            IInputElement element = reference.InputHitTest(position) as IInputElement;

            DependencyObject current = element as DependencyObject;
            while (current != null)
            {
                if (current is T foundElement)
                {
                    return foundElement;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }
    }
}
