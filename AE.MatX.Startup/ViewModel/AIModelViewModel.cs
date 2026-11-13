using System.Text;
using AE.MatX.Startup.Helper;
using AE.MatX.Model;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using System.Diagnostics;
using AE.MatX.Model.Enums;
using AE.MatX.Startup.View;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Service.Register;
using WindowBusiness.CodeGenerator;
using WindowBusiness.Model.AIModel;
using System.Collections.ObjectModel;
using WindowBusiness.Model.AIModel.Services;
using AE.MatX.Startup.View.PersonalCenterView;
using WindowBusiness.Model.LogicCommandsModel;
using static AE.MatX.Startup.Test.TestCodeWindowViewModel;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    AIModelViewModel
    ///功能描述:  提供智能调度模型视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供智能调度模型视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class AIModelViewModel : BindableBase
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;
        /// <summary>
        /// 保存智能调度服务
        /// </summary>
        private readonly IIntelligentSchedulingService intelligentSchedulingService;

        /// <summary>
        /// 初始化智能调度模型视图模型的新实例
        /// </summary>
        /// <param name="registerService">注册服务</param>
        /// <param name="intelligentSchedulingService">智能调度服务</param>
        public AIModelViewModel(IRegisterService registerService, IIntelligentSchedulingService intelligentSchedulingService)
        {
            LogLoaded();
            FishVisible = false;
            this.registerService = registerService;
            this.intelligentSchedulingService = intelligentSchedulingService;
            LoadedCommand = new DelegateCommand(Loaded);
            UnloadedCommand = new DelegateCommand(Unloaded);
            ImportCommand = new DelegateCommand(ImportExcel);
            ResolutionCommand = new DelegateCommand(Resolution);
            RunCommand = new DelegateCommand(Run);
            StartPauseCommand = new DelegateCommand(ToggleStartPause);
            InitCommand = new AsyncDelegateCommand(InitDevice);
            PauseCommand = new DelegateCommand(PauseScript);
            ContinueCommand = new DelegateCommand(ContinueScript);
            StopCommand = new DelegateCommand(StopScript);
            SettingsCommand = new DelegateCommand(SettingsView);
            LogoutCommand = new DelegateCommand(LogoutView);
            SchedulerParameterModel = new SchedulerParameterModel();
            FishNodes = new();
            ItemClickCommand = new DelegateCommand<ProcessParameterItem>(GeneFishboneDiagram);
            parsingTimer.Tick += (_, _) => ElapsedText = $"已耗时 {parsingWatch.Elapsed:mm\\:ss}";
            estimateTimer.Tick += (_, _) => RefreshEstimatedEnd(Stopwatch.GetTimestamp());
        }



        #region 属性

        private int selectedModeIndex = -1;
        private IntelligentSchedulingResult extractedRequest;
        private bool isStarting;
        private bool solutionExecutionActive;
        private readonly Stopwatch parsingWatch = new();
        private readonly System.Windows.Threading.DispatcherTimer parsingTimer = new() { Interval = TimeSpan.FromSeconds(1) };
        private readonly System.Windows.Threading.DispatcherTimer estimateTimer = new() { Interval = TimeSpan.FromSeconds(1) };
        private TimeSpan? plannedMakespan;
        private DateTimeOffset estimateStart;
        private bool estimatePending;
        private bool estimateActive;
        private long? pauseTimestamp;
        private double pausedSeconds;
        private long estimateGeneration;
        private int subscriptionVersion;
        private string plannedDurationText = "不可用";
        public string PlannedDurationText { get => plannedDurationText; private set => SetProperty(ref plannedDurationText, value); }
        private string estimatedEndText = "待启动";
        public string EstimatedEndText { get => estimatedEndText; private set => SetProperty(ref estimatedEndText, value); }

        private void ResetEstimate()
        {
            EndEstimate("待启动");
            plannedMakespan = null;
            PlannedDurationText = "不可用";
        }

        private void BeginEstimate()
        {
            EndEstimate("待启动");
            pausedSeconds = 0;
            estimatePending = true;
            // 仅本页面智能启动建立会话，起点紧邻真正的启动调用。
            estimateStart = DateTimeOffset.Now;
        }

        private void EndEstimate(string text)
        {
            System.Threading.Interlocked.Increment(ref estimateGeneration);
            estimatePending = false;
            estimateActive = false;
            pauseTimestamp = null;
            estimateTimer.Stop();
            EstimatedEndText = text;
        }

        private void RefreshEstimatedEnd(long timestamp)
        {
            if (!estimateActive) return;
            if (plannedMakespan is not TimeSpan makespan || makespan < TimeSpan.Zero)
            {
                EstimatedEndText = "不可用";
                return;
            }
            double pause = pausedSeconds + (pauseTimestamp is long start
                ? Math.Max(0, (timestamp - start) / (double)Stopwatch.Frequency) : 0);
            try
            {
                EstimatedEndText = estimateStart.Add(makespan).AddSeconds(pause).ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (ArgumentOutOfRangeException) { EstimatedEndText = "不可用"; }
            catch (OverflowException) { EstimatedEndText = "不可用"; }
        }

        private void QueueExecutionStatus(SystemStatus status, Action<long> updateEstimate = null)
        {
            long timestamp = Stopwatch.GetTimestamp();
            long generation = System.Threading.Volatile.Read(ref estimateGeneration);
            int version = System.Threading.Volatile.Read(ref subscriptionVersion);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!isSubscribed || version != subscriptionVersion || generation != estimateGeneration) return;
                ExecutionStatus = status;
                if (generation == estimateGeneration) updateEstimate?.Invoke(timestamp);
            }));
        }

        private void OnExecutionStarted(SystemStatus status)
        {
            QueueExecutionStatus(status, timestamp =>
            {
                if (!estimatePending || status != SystemStatus.Runing) return;
                estimatePending = false;
                estimateActive = true;
                RefreshEstimatedEnd(timestamp);
            });
        }

        private void OnExecutionPaused(SystemStatus status)
        {
            QueueExecutionStatus(status, timestamp =>
            {
                if (!estimateActive || status != SystemStatus.Pause || pauseTimestamp.HasValue) return;
                pauseTimestamp = timestamp;
                RefreshEstimatedEnd(timestamp);
                estimateTimer.Start();
            });
        }

        private void OnExecutionContinued(SystemStatus status)
        {
            QueueExecutionStatus(status, timestamp =>
            {
                if (!estimateActive || status != SystemStatus.Runing || pauseTimestamp is not long start) return;
                pausedSeconds += Math.Max(0, (timestamp - start) / (double)Stopwatch.Frequency);
                pauseTimestamp = null;
                estimateTimer.Stop();
                RefreshEstimatedEnd(timestamp);
            });
        }

        private void OnExecutionStopped(SystemStatus status)
        {
            QueueExecutionStatus(status, _ =>
            {
                if (estimateActive || estimatePending) EndEstimate("已停止");
            });
        }

        private void OnExecutionOver(SystemStatus status)
        {
            QueueExecutionStatus(status, timestamp =>
            {
                if (!estimateActive && !estimatePending) return;
                RefreshEstimatedEnd(timestamp);
                estimateTimer.Stop();
                // 完成与失败只由带有结果的 ExecutionFinished 判定。
            });
        }

        public int SelectedModeIndex
        {
            get => selectedModeIndex;
            set
            {
                if (!CanEditSchedule || value < -1 || value > 1 || !SetProperty(ref selectedModeIndex, value)) return;
                ResetParsedResult();
                ExcelPath = string.Empty;
                StatusMessage = value < 0 ? "请先选择模式" : "请导入 Excel 提取参数";
                RaisePropertyChanged(nameof(IsSolutionMode));
                RaisePropertyChanged(nameof(IsSchedulingMode));
                RaisePropertyChanged(nameof(CanImport));
                RaisePropertyChanged(nameof(CanResolve));
            }
        }
        public bool IsSolutionMode => SelectedModeIndex == 0;
        public bool IsSchedulingMode => SelectedModeIndex == 1;
        public bool CanImport => SelectedModeIndex >= 0 && CanEditSchedule;
        public bool CanResolve => CanImport && extractedRequest != null;
        private string statusMessage = "请先选择模式";
        public string StatusMessage { get => statusMessage; private set => SetProperty(ref statusMessage, value); }
        private string elapsedText = string.Empty;
        public string ElapsedText { get => elapsedText; private set => SetProperty(ref elapsedText, value); }
        private string solutionStatus = "等待导入配液参数";
        public string SolutionStatus { get => solutionStatus; private set => SetProperty(ref solutionStatus, value); }
        private string shakerTemperature = string.Empty;
        public string ShakerTemperature { get => shakerTemperature; set { if (CanEditSchedule) SetProperty(ref shakerTemperature, value); } }
        private string shakerSpeed = string.Empty;
        public string ShakerSpeed { get => shakerSpeed; set { if (CanEditSchedule) SetProperty(ref shakerSpeed, value); } }
        private string shakerDuration = string.Empty;
        public string ShakerDuration { get => shakerDuration; set { if (CanEditSchedule) SetProperty(ref shakerDuration, value); } }
        public ObservableCollection<SolutionStage> SolutionStages { get; } = new()
        {
            new("准备", "自动换夹爪、封膜仪开机"),
            new("配液", "按 Process_Config 配液"),
            new("封膜", "转运96孔板并封膜"),
            new("振荡", "送回振荡位置并振荡")
        };
        public class SolutionStage : BindableBase
        {
            public SolutionStage(string title, string detail) { Title = title; Detail = detail; }
            public string Title { get; }
            public string Detail { get; }
            private string status = "待执行";
            public string Status { get => status; set => SetProperty(ref status, value); }
        }
        private void ResetParsedResult()
        {
            ResetEstimate();
            extractedRequest = null;
            TreeNodes = null;
            ProcessParametersDic.Clear();
            ProcessParametersItems.Clear();
            FishVisible = false;
            FishNodes.Clear();
            foreach (var stage in SolutionStages) stage.Status = "待执行";
            SolutionStatus = "等待提取参数并解析";
            RaisePropertyChanged(nameof(CanRun));
            RaisePropertyChanged(nameof(CanResolve));
        }
        private void SetParsing(bool busy)
        {
            IsResolving = busy;
            if (busy) { parsingWatch.Restart(); ElapsedText = "已耗时 00:00"; if (isSubscribed) parsingTimer.Start(); }
            else { parsingTimer.Stop(); parsingWatch.Stop(); ElapsedText = $"耗时 {parsingWatch.Elapsed:mm\\:ss}"; }
        }

        private bool isSubscribed;
        private bool isInitializing;
        private SystemStatus executionStatus;
        /// <summary>
        /// 获取当前执行状态
        /// </summary>
        public SystemStatus ExecutionStatus
        {
            get => executionStatus;
            private set
            {
                if (SetProperty(ref executionStatus, value))
                {
                    RaisePropertyChanged(nameof(CanRun));
                    RaisePropertyChanged(nameof(CanPause));
                    RaisePropertyChanged(nameof(CanContinue));
                    RaisePropertyChanged(nameof(CanStop));
                    RaisePropertyChanged(nameof(CanPauseOrContinue));
                    RaisePropertyChanged(nameof(CanEditSchedule));
                    RaisePropertyChanged(nameof(CanImport));
                    RaisePropertyChanged(nameof(CanResolve));
                    RaisePropertyChanged(nameof(IsPaused));
                    RaisePropertyChanged(nameof(PauseOrContinueCommand));
                    RaisePropertyChanged(nameof(PauseOrContinueIcon));
                    RaisePropertyChanged(nameof(PauseOrContinueToolTip));
                    RaisePropertyChanged(nameof(StartPauseText));
                    RaisePropertyChanged(nameof(StartPauseIcon));
                    RaisePropertyChanged(nameof(StartPauseToolTip));
                    //RaisePropertyChanged(nameof(StartPauseBackground));
                    RaisePropertyChanged(nameof(CanStartPause));
                }
            }
        }

        private bool isResolving;
        public bool IsResolving
        {
            get => isResolving;
            private set
            {
                if (SetProperty(ref isResolving, value))
                {
                    RaisePropertyChanged(nameof(CanRun));
                    RaisePropertyChanged(nameof(CanEditSchedule));
                    RaisePropertyChanged(nameof(CanImport));
                    RaisePropertyChanged(nameof(CanResolve));
                }
            }
        }

        public bool CanRun => (ExecutionStatus is SystemStatus.None or SystemStatus.Stop)
            && TreeNodes is { Count: > 0 } && !IsResolving && !isInitializing && !isStarting && !InitializationWaitDialog.IsRunning;
        public bool CanPause => ExecutionStatus == SystemStatus.Runing;
        public bool CanContinue => ExecutionStatus == SystemStatus.Pause;
        public bool CanStop => CanPause || CanContinue;
        public bool CanPauseOrContinue => CanPause || CanContinue;
        public bool CanEditSchedule => (ExecutionStatus is SystemStatus.None or SystemStatus.Stop)
            && !IsResolving && !isInitializing && !isStarting && !InitializationWaitDialog.IsRunning;
        public bool IsPaused => ExecutionStatus == SystemStatus.Pause;
        public ICommand PauseOrContinueCommand => IsPaused ? ContinueCommand : PauseCommand;
        public string PauseOrContinueIcon => IsPaused ? "/Resources/Images/Run.png" : "/Resources/Images/Pause.png";
        public string PauseOrContinueToolTip => IsPaused ? "Continue" : "Pause";
        public string StartPauseText => ExecutionStatus == SystemStatus.Runing ? "暂停" : "启动";
        public string StartPauseToolTip => StartPauseText;
        public string StartPauseIcon => ExecutionStatus == SystemStatus.Runing ? "/Resources/Images/Pause.png" : "/Resources/Images/Run.png";
        //public Brush StartPauseBackground => ExecutionStatus == SystemStatus.Runing ? Brushes.Yellow : Brushes.Transparent;
        public bool CanStartPause => CanRun || CanPause || CanContinue;

        /// <summary>
        /// 保存电子表格路径
        /// </summary>
        private string excelPath;
        /// <summary>
        /// 获取或设置电子表格路径
        /// </summary>
        public string ExcelPath
        {
            get => excelPath;
            set => SetProperty(ref excelPath, value);
        }
        /// <summary>
        /// 保存鱼骨图可见状态
        /// </summary>
        private bool fishVisible;
        /// <summary>
        /// 获取或设置鱼骨图可见状态
        /// </summary>
        public bool FishVisible
        {
            get => fishVisible;
            set => SetProperty(ref fishVisible, value);
        }
        /// <summary>
        /// 保存处理流程参数字典
        /// </summary>
        Dictionary<int, ProcessParameters> ProcessParametersDic = new Dictionary<int, ProcessParameters>();
        /// <summary>
        /// 保存处理流程参数项
        /// </summary>
        private ObservableCollection<ProcessParameterItem> processParametersItems = new();
        /// <summary>
        /// 获取或设置处理流程参数项
        /// </summary>
        public ObservableCollection<ProcessParameterItem> ProcessParametersItems
        {
            get => processParametersItems;
            set => SetProperty(ref processParametersItems, value);
        }
        /// <summary>
        /// 获取或设置调度器参数模型
        /// </summary>
        private SchedulerParameterModel SchedulerParameterModel { get; }
        /// <summary>
        /// 获取或设置树形节点
        /// </summary>
        private ObservableCollection<TreeNodeBase> TreeNodes { get; set; }
        /// <summary>
        /// 保存鱼骨图节点
        /// </summary>
        private ObservableCollection<FishNode> fishNodes;
        /// <summary>
        /// 获取或设置鱼骨图节点
        /// </summary>
        public ObservableCollection<FishNode> FishNodes
        {
            get => fishNodes;
            set => SetProperty(ref fishNodes, value);
        }

        #endregion
        /// <summary>
        /// 保存日志选项卡项来源
        /// </summary>
        private Dictionary<string, IEnumerable<object>> logTabItemsSource;
        /// <summary>
        /// 获取或设置日志选项卡项来源
        /// </summary>
        public Dictionary<string, IEnumerable<object>> LogTabItemsSource
        {
            get => logTabItemsSource;
            set => SetProperty(ref logTabItemsSource, value);
        }
        /// <summary>
        /// 保存日志选中索引
        /// </summary>
        private int logSelectedIndex;
        /// <summary>
        /// 获取或设置选中索引
        /// </summary>
        public int SelectedIndex
        {
            get => logSelectedIndex;
            set => SetProperty(ref logSelectedIndex, value);
        }

        /// <summary>
        ///     脚本日志
        /// </summary>
        public ObservableCollection<LogItemModel> StateLogs { get; set; } = new ObservableCollection<LogItemModel>();
        #region 命令
        public ICommand LoadedCommand { get; set; }
        public ICommand UnloadedCommand { get; set; }
        /// <summary>
        /// 获取或设置运行命令
        /// </summary>
        public ICommand RunCommand { get; set; }
        public ICommand StartPauseCommand { get; set; }
        /// <summary>
        /// 获取或设置初始化命令
        /// </summary>
        public IAsyncCommand InitCommand { get; set; }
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
        /// 获取或设置设置命令
        /// </summary>
        public ICommand SettingsCommand { get; set; }
        /// <summary>
        /// 获取或设置退出登录命令
        /// </summary>
        public ICommand LogoutCommand { get; set; }
        /// <summary>
        /// 获取或设置导入命令
        /// </summary>
        public ICommand ImportCommand { get; set; }
        /// <summary>
        /// 获取或设置分辨率命令
        /// </summary>
        public ICommand ResolutionCommand { get; set; }
        /// <summary>
        /// 获取或设置项点击命令
        /// </summary>
        public ICommand ItemClickCommand { get; set; }

        #endregion

        #region 主要函数
        private void Loaded()
        {
            if (isSubscribed)
            {
                return;
            }

            System.Threading.Interlocked.Increment(ref subscriptionVersion);
            isSubscribed = true;
            registerService.StartExecutionCallback += OnExecutionStarted;
            registerService.StopExecutionCallback += OnExecutionStopped;
            registerService.PauseExecutionCallback += OnExecutionPaused;
            registerService.ContinueExecutionCallback += OnExecutionContinued;
            registerService.ExecutionOverCallback += OnExecutionOver;
            registerService.NodeExecuting += OnNodeExecuting;
            registerService.ExecutionFinished += OnExecutionFinished;
            registerService.ActionRecoveryRequested += OnActionRecoveryRequested;
            foreach (var request in registerService.GetPendingActionRecoveries()) OnActionRecoveryRequested(request);
            if (IsResolving) parsingTimer.Start();
            ExecutionStatus = registerService.GetSystemStatus();
        }

        private void Unloaded()
        {
            parsingTimer.Stop();
            estimateTimer.Stop();
            if (estimateActive || estimatePending) EndEstimate("不可用");
            System.Threading.Interlocked.Increment(ref subscriptionVersion);
            if (!isSubscribed)
            {
                return;
            }

            isSubscribed = false;
            registerService.StartExecutionCallback -= OnExecutionStarted;
            registerService.StopExecutionCallback -= OnExecutionStopped;
            registerService.PauseExecutionCallback -= OnExecutionPaused;
            registerService.ContinueExecutionCallback -= OnExecutionContinued;
            registerService.ExecutionOverCallback -= OnExecutionOver;
            registerService.NodeExecuting -= OnNodeExecuting;
            registerService.ExecutionFinished -= OnExecutionFinished;
            registerService.ActionRecoveryRequested -= OnActionRecoveryRequested;
        }

        private void RefreshOperationAvailability()
        {
            RaisePropertyChanged(nameof(CanRun));
            RaisePropertyChanged(nameof(CanEditSchedule));
            RaisePropertyChanged(nameof(CanImport));
            RaisePropertyChanged(nameof(CanResolve));
        }

        private void OnActionRecoveryRequested(ActionRecoveryRequest request)
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!isSubscribed || registerService.GetSystemStatus() != SystemStatus.Pause) return;
                var choice = MessageBox.Show($"动作执行失败，流程已暂停。\n节点：{request.NodeUid}\n错误：{request.Error}\n\n请确认设备现场安全；选择“是”将跳过此动作并继续后续流程（不会重试）。", "异常恢复确认", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (choice == MessageBoxResult.Yes && !request.ConfirmSkip())
                    MessageBox.Show("恢复请求已失效或设备状态未解除，流程仍保持暂停。", "无法恢复", MessageBoxButton.OK, MessageBoxImage.Warning);
            }));
        }

        private void OnNodeExecuting(string uid)
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished) return;

            try
            {
                dispatcher.BeginInvoke(new Action(() =>
                {
                    if (!isSubscribed || dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished) return;
                    StatusMessage = "正在执行节点：" + uid;
                    if (IsSolutionMode) SolutionStatus = StatusMessage;
                }));
            }
            catch (InvalidOperationException)
            {
                // Dispatcher may shut down between the state check and BeginInvoke.
            }
        }

        private void OnExecutionFinished(bool success, string message)
        {
            var status = registerService.GetSystemStatus();
            long generation = System.Threading.Volatile.Read(ref estimateGeneration);
            int version = System.Threading.Volatile.Read(ref subscriptionVersion);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!isSubscribed || version != subscriptionVersion || generation != estimateGeneration) return;
                ExecutionStatus = status;
                if (generation == estimateGeneration && (estimateActive || estimatePending))
                    EndEstimate(success ? "已完成" : "执行未完成");
                if (solutionExecutionActive) return;
                StatusMessage = string.IsNullOrWhiteSpace(message) ? (success ? "执行完成" : "执行未完成或已停止") : message;
                if (IsSolutionMode) SolutionStatus = StatusMessage;
                RefreshOperationAvailability();
            }));
        }

        private void OnExecutionStatusChanged(SystemStatus status)
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (isSubscribed)
                {
                    ExecutionStatus = registerService.GetSystemStatus();
                }
            }));
        }

        /// <summary>
        /// 生成鱼骨图示意图
        /// </summary>
        /// <param name="item">项</param>
        private async void GeneFishboneDiagram(ProcessParameterItem item)
        {
            if (item == null || !IsSchedulingMode || IsResolving) return;
            InitFishNodes(item.Parameters);
            FishVisible = true;
            await AnimateFishboneSmoothAsync();
        }
        /// <summary>
        /// 导入电子表格
        /// </summary>
        private async void ImportExcel()
        {
            if (!CanImport || registerService.GetSystemStatus() is not (SystemStatus.None or SystemStatus.Stop)) return;
            var dialog = new OpenFileDialog { Title = "选择Excel文件", Filter = "Excel文件|*.xlsx;*.xls" };
            if (dialog.ShowDialog() != true || !CanImport) return;
            ResetParsedResult();
            ExcelPath = dialog.FileName;
            SetParsing(true);
            StatusMessage = "正在提取 Excel 参数";
            try
            {
                var result = await intelligentSchedulingService.ExtractAsync(new IntelligentSchedulingRequest
                {
                    ExcelPath = ExcelPath,
                    Mode = IsSolutionMode ? ExcelRequestMode.LiquidPreparation : ExcelRequestMode.IntelligentScheduling
                });
                if (!result.IsSuccess)
                {
                    StatusMessage = result.ErrorMessage;
                    if (IsSolutionMode) SolutionStatus = StatusMessage;
                    MessageBox.Show(StatusMessage, "提取失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                extractedRequest = result;
                StatusMessage = "参数提取完成，请点击解析";
                if (IsSolutionMode) SolutionStatus = StatusMessage;
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                if (IsSolutionMode) SolutionStatus = StatusMessage;
                MessageBox.Show(ex.Message, "提取失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { SetParsing(false); }
        }

        private async void Resolution()
        {
            if (!CanResolve || registerService.GetSystemStatus() is not (SystemStatus.None or SystemStatus.Stop)) return;
            SetParsing(true);
            ResetEstimate();
            TreeNodes = null;
            ProcessParametersDic.Clear();
            ProcessParametersItems.Clear();
            FishVisible = false;
            FishNodes.Clear();
            StatusMessage = "正在解析参数";
            try
            {
                var result = await intelligentSchedulingService.ExecuteAsync(extractedRequest,
                    new Progress<string>(message =>
                    {
                        StatusMessage = message;
                        if (IsSolutionMode) SolutionStatus = message;
                    }));
                if (!result.IsSuccess)
                {
                    StatusMessage = result.ErrorMessage;
                    if (IsSolutionMode) SolutionStatus = StatusMessage;
                    MessageBox.Show(StatusMessage, "解析失败", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                TreeNodes = result.TreeNodes;
                if (IsSchedulingMode)
                {
                    plannedMakespan = result.Makespan;
                    PlannedDurationText = plannedMakespan is TimeSpan total
                        ? $"{(long)total.TotalHours:00}:{total.Minutes:00}:{total.Seconds:00}" : "不可用";
                    ProcessParametersDic = new Dictionary<int, ProcessParameters>(result.ProcessParametersDic);
                    ApplySchedulerParameters(result.SchedulerParameterModel);
                    LoadDataFromDictionary();
                }
                StatusMessage = "解析完成，请手动点击启动";
                if (IsSolutionMode) SolutionStatus = StatusMessage;
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                if (IsSolutionMode) SolutionStatus = StatusMessage;
                MessageBox.Show(ex.Message, "解析失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { SetParsing(false); }
        }

        public void LoadDataFromDictionary()
        {
            ProcessParametersItems.Clear();
            foreach (var item in ProcessParametersDic)
            {
                ProcessParametersItems.Add(new ProcessParameterItem
                {
                    SampleNumber = item.Key,
                    Parameters = item.Value
                });
            }
        }

        /// <summary>
        /// 应用调度器参数
        /// </summary>
        /// <param name="source">来源</param>
        private void ApplySchedulerParameters(SchedulerParameterModel source)
        {
            SchedulerParameterModel.num_of_glass = source.num_of_glass;
            SchedulerParameterModel.carrier_level = source.carrier_level;
            SchedulerParameterModel.tip_style_ul = source.tip_style_ul;
            SchedulerParameterModel.liquid_zone = source.liquid_zone;
            SchedulerParameterModel.coater_waiting_time = source.coater_waiting_time;
            SchedulerParameterModel.coating_time = source.coating_time;
            SchedulerParameterModel.heating_time = source.heating_time;
            SchedulerParameterModel.temperature = source.temperature;
            SchedulerParameterModel.liquidclass = source.liquidclass;
            SchedulerParameterModel.liquid_volume = source.liquid_volume;
            SchedulerParameterModel.VCD_time = source.VCD_time;
            SchedulerParameterModel.anneal_time_II = source.anneal_time_II;
            SchedulerParameterModel.tip_style_ul_II = source.tip_style_ul_II;
            SchedulerParameterModel.liquid_zone_II = source.liquid_zone_II;
            SchedulerParameterModel.liquid_volume_II = source.liquid_volume_II;

            SchedulerParameterModel.SpinCoterParams.Clear();
            foreach (var item in source.SpinCoterParams)
            {
                SchedulerParameterModel.SpinCoterParams.Add(item);
            }
        }

        /// <summary>
        /// 初始化设备
        /// </summary>
        private async Task InitDevice()
        {
            if (isInitializing || InitializationWaitDialog.IsRunning || IsResolving || isStarting)
            {
                return;
            }

            if (registerService.GetSystemStatus() is SystemStatus.Runing or SystemStatus.Pause)
            {
                MessageBox.Show("请先停止运行再初始化仪器", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            isInitializing = true;
            RaisePropertyChanged(nameof(CanRun));
            RaisePropertyChanged(nameof(CanEditSchedule));
            RaisePropertyChanged(nameof(CanImport));
            RaisePropertyChanged(nameof(CanResolve));
            try
            {
                var result = await InitializationWaitDialog.RunAsync("仪器初始化正在进行中，请稍候。", () => registerService.InitDevice().GetAwaiter().GetResult());
                if (result.IsSuccessful)
                {
                    MessageBox.Show("仪器初始化成功。", "初始化完成", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(result.Msg, "初始化失败", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "初始化失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                isInitializing = false;
                RaisePropertyChanged(nameof(CanRun));
                RaisePropertyChanged(nameof(CanEditSchedule));
                RaisePropertyChanged(nameof(CanImport));
                RaisePropertyChanged(nameof(CanResolve));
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
            else if (status is SystemStatus.None or SystemStatus.Stop) Run();
        }

        private void PauseScript()
        {
            if (registerService.GetSystemStatus() is SystemStatus.Runing)
            {
                registerService.PauseExecution();
            }
        }

        /// <summary>
        /// 继续脚本
        /// </summary>
        private void ContinueScript()
        {
            if (registerService.GetSystemStatus() is SystemStatus.Pause)
            {
                var result = registerService.TryContinueExecution();
                if (!result.IsSuccessful) MessageBox.Show(result.Msg, "异常恢复待确认", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// 停止脚本
        /// </summary>
        private void StopScript()
        {
            if (registerService.GetSystemStatus() is SystemStatus.Runing or SystemStatus.Pause)
            {
                registerService.StopExecution();
                StatusMessage = "执行已停止，流程未完成";
                if (IsSolutionMode) SolutionStatus = StatusMessage;
            }
        }

        /// <summary>
        /// 设置视图
        /// </summary>
        private void SettingsView()
        {
            if (DelegateCenterUI.CloseVerify?.Invoke() != false)
            {
                DelegateCenterUI.ChangeContent?.Invoke(new PersonalView());
            }
        }

        /// <summary>
        /// 退出登录视图
        /// </summary>
        private void LogoutView()
        {
            if (DelegateCenterUI.CloseVerify?.Invoke() != false)
            {
                DelegateCenterUI.ChangeContent?.Invoke(new LoginView());
            }
        }

        /// <summary>
        /// 运行
        /// </summary>
        private async void Run()
        {
            SystemStatus status = registerService.GetSystemStatus();
            if ((status is SystemStatus.None or SystemStatus.Stop) && CanRun)
            {
                try
                {
                    await PerformStart();
                }
                catch (Exception ex)
                {
                    StatusMessage = "启动失败：" + ex.Message;
                    if (IsSolutionMode) SolutionStatus = StatusMessage;
                    MessageBox.Show(StatusMessage, "启动失败", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            #region 执行时鱼骨图动画

            //int i = 0;
            //MyLogHelper.Script("Starting ");
            /////蓝饱#026795；淡#38ABDF
            ////黄饱#FFC000；淡#FFE080
            //foreach (var node in FishNodes)
            //{
            //    switch (i)
            //    {
            //        case 0:
            //            MyLogHelper.Script("Transfer the sample.1 to the spinconter");
            //            await Task.Delay(50);
            //            MyLogHelper.Script("Starting aspirate:sample.1");
            //            break;
            //        case 1:
            //            MyLogHelper.Script("Starting dispense:sample.1");
            //            await Task.Delay(50);
            //            break;
            //        case 2:
            //            MyLogHelper.Script("Waitting 10s:sample.1");
            //            await Task.Delay(50);
            //            break;
            //        case 3:
            //            MyLogHelper.Script("SpinCoatStart:sample.1");
            //            await Task.Delay(50);
            //            break;
            //        case 4:
            //            MyLogHelper.Script("Starting aspirate:sample.1");
            //            await Task.Delay(50);
            //            break;
            //        case 5:
            //            MyLogHelper.Script("Waitting 30s:sample.1");
            //            await Task.Delay(50);
            //            break;
            //        case 6:
            //            MyLogHelper.Script("Starting dispense:sample.1");
            //            await Task.Delay(50);
            //            break;
            //        case 7:
            //            MyLogHelper.Script("Starting VCD:sample.1");
            //            await Task.Delay(50);
            //            break;
            //        case 8:
            //            MyLogHelper.Script("Starting fristAnnealing:sample.1");
            //            await Task.Delay(50);
            //            break;
            //        case 9:
            //            MyLogHelper.Script("Starting secondAnnealing:sample.1");
            //            await Task.Delay(50);
            //            break;
            //    }
            //    node.ColorBrush = node.Index % 2 == 1 ? (Brush)new BrushConverter().ConvertFrom("#FFE080") : (Brush)new BrushConverter().ConvertFrom("#38ABDF");

            //    await Task.Delay(1000);
            //    node.ColorBrush = node.Index % 2 == 1 ? (Brush)new BrushConverter().ConvertFrom("#FFC000") : (Brush)new BrushConverter().ConvertFrom("#156082");
            //    i++;

            // }

            #endregion

        }
        #endregion

        #region 辅助函数

        /// <summary>
        /// 动画生成鱼骨图
        /// </summary>
        /// <returns></returns>
        public async Task AnimateFishboneSmoothAsync()
        {
            foreach (var node in FishNodes)
            {
                node.Opacity = 0;
                node.Scale = 0.8;
            }
            foreach (var node in FishNodes.OrderBy(n => n.Index))
            {
                await Task.Delay(300);

                await Application.Current.Dispatcher.InvokeAsync(async () =>
                {
                    await AnimateWithEasingAsync(node, SmoothEasingFunctions.SineEaseOut);
                });
            }
        }
        /// <summary>
        /// 动画辅助
        /// </summary>
        /// <param name="node"></param>
        /// <param name="easingFunction"></param>
        /// <returns></returns>
        private async Task AnimateWithEasingAsync(FishNode node, Func<double, double> easingFunction)
        {
            double duration = 0.8;
            int steps = 40;
            double stepDelay = duration / steps * 1000;

            for (int i = 0; i <= steps; i++)
            {
                double progress = (double)i / steps;
                double easedProgress = easingFunction(progress);

                node.Opacity = easedProgress;
                node.Scale = 0.8 + (easedProgress * 0.2);

                await Task.Delay((int)stepDelay);
            }
            node.Opacity = 1;
            node.Scale = 1;
        }

        /// <summary>
        /// 初始化节点
        /// </summary>
        private void InitFishNodes()
        {
            FishNodes.Clear();
            Tuple<List<string>, ProcessParameters> listarray = ProcessParametersDic[1].GetInstantiatedProperties();
            for (int i = 0; i < listarray.Item1.Count; i++)
            {
                foreach (var param in listarray.Item2.GetType().GetProperties())
                {
                    if (param.Name == listarray.Item1[i])
                    {
                        AddSubtitleFlashNode(param.Name, listarray.Item2, i);
                        Console.WriteLine($"{i}:{param.Name}");
                    }
                }
            }
        }
        /// <summary>
        /// 初始化鱼骨图节点
        /// </summary>
        /// <param name="processParameters">处理流程参数</param>
        private void InitFishNodes(ProcessParameters processParameters)
        {
            FishNodes.Clear();
            Tuple<List<string>, ProcessParameters> listarray = processParameters.GetInstantiatedProperties();
            for (int i = 0; i < listarray.Item1.Count; i++)
            {
                foreach (var param in listarray.Item2.GetType().GetProperties())
                {
                    if (param.Name == listarray.Item1[i])
                    {
                        AddSubtitleFlashNode(param.Name, listarray.Item2, i);
                        Debug.WriteLine($"{i}:{param.Name}");
                    }
                }
            }
        }
        /// <summary>
        /// 为节点加内容
        /// </summary>
        /// <param name="NodeName"></param>
        /// <param name="NodePara"></param>
        /// <param name="NodeIndex"></param>
        private void AddSubtitleFlashNode(string NodeName, ProcessParameters NodePara, int NodeIndex)
        {
            switch (NodeName)
            {
                case "FirstAspirate":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",

                        Subtitle = $"Aspirate Volum:{(NodePara.FirstAspirate).Volume}(uL)\nLiquid Class:PVK "
                    });
                    break;
                case "FirstDispense":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                        Subtitle = $"Aspirate Volum:{(NodePara.FirstDispense).Volume}(uL)\nLiquid Class:PVK "
                    });
                    break;
                case "SpinCoaterWait":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                        Subtitle = $"SpinCoaterWait:{NodePara.SpinCoaterWait}(Sec)"
                    });
                    break;
                case "SpinCoatStart":
                    FishNode SpinCoatStartFishNode = new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                    };
                    int i = 1;
                    foreach (var item in NodePara.SpinCoatStart.SpinCoterParams)
                    {
                        if (item.Time != 0 && item.Speed != 0 && item.Acc != 0)
                        {
                            SpinCoatStartFishNode.Subtitle += $"Step.{i} Speed:{item.Speed}(rpm/min) Time:{item.Time}(Sec) Acc:{item.Acc}(rpm/min²)\n";
                            i++;
                        }
                    }
                    FishNodes.Add(SpinCoatStartFishNode);
                    break;
                case "SecondAspirate":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                        Subtitle = $"Aspirate Volum:{(NodePara.SecondAspirate).Volume}(uL)\nLiquid Class:CB "
                    });
                    break;
                case "Dispense_On_SpinCoater_Time":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                        Subtitle = $"Dispense_On_SpinCoater_Time:{NodePara.Dispense_On_SpinCoater_Time}(Sec) "
                    });
                    break;
                case "Antisolvent_Dispense":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                        Subtitle = $"Aspirate Volum:{(NodePara.Antisolvent_Dispense).Volume}(uL)\nLiquid Class:CB "
                    });
                    break;
                case "VacuumFlash":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                        Subtitle = $"VCD Time:{(NodePara.VacuumFlash).Time}(Sec)\nVCD Pressure:{(NodePara.VacuumFlash).Pressure}(Pa)\nVCD Temperature:{(NodePara.VacuumFlash).Temperature}(℃)"
                    });
                    break;
                case "FristAnnealing":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                        Subtitle = $"Annealing Time:{NodePara.FristAnnealing.AnnealTime}(Sec)\nAnnealing Temperature:{NodePara.FristAnnealing.Temperature}(℃)"
                    });
                    break;
                case "SecondAnnealing":
                    FishNodes.Add(new FishNode
                    {
                        Index = NodeIndex + 1,
                        Title = $"{NodeName}",
                        IsUp = NodeIndex % 2 == 1,
                        BackGroudColor = NodeIndex % 2 == 1 ? "#156082" : "#FFC000",
                        Subtitle = $"Annealing Time:{NodePara.SecondAnnealing.AnnealTime}(Sec)\nAnnealing Temperature:{NodePara.SecondAnnealing.Temperature}(℃)"
                    });
                    break;
            }
        }


        /// <summary>
        /// 执行启动
        /// </summary>
        private async Task PerformStart()
        {
            if (!CanRun || registerService.GetSystemStatus() is not (SystemStatus.None or SystemStatus.Stop)) return;
            if (TreeNodes is null || TreeNodes.Count == 0)
            {
                MessageBox.Show("请先导入文件并完成解析", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!TreeHelper<TreeNodeBase>.IsCanExecuted(TreeNodes, out string validationMessage))
            {
                StatusMessage = "节点校验未通过，详细原因请查看日志";
                if (IsSolutionMode) SolutionStatus = StatusMessage;
                MessageBox.Show(validationMessage, "节点校验失败", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            TreeHelper<SubroutineModel>.RemoveTypeNodes(TreeNodes, out var filteredNodes, out var subroutineNodes);
            var code = CodeGenerator.GenerateCode(subroutineNodes) + CodeGenerator.GenerateCode(filteredNodes);
            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Execution failed，The script cannot be empty.", "Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            float temperature = 0;
            int speed = 0, duration = 0;
            if (IsSolutionMode)
            {
                if (!float.TryParse(ShakerTemperature, out temperature) || !float.IsFinite(temperature) || temperature < 0
                    || !int.TryParse(ShakerSpeed, out speed) || speed <= 0
                    || !int.TryParse(ShakerDuration, out duration) || duration <= 0)
                {
                    SolutionStatus = StatusMessage = "请填写有效振荡参数：温度为非负有限数值，转速和时长为正整数";
                    MessageBox.Show(StatusMessage, "参数无效", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            isStarting = true;
            RefreshOperationAvailability();
            try
            {
                if (IsSolutionMode)
                {
                    var readiness = registerService.CheckSolutionPreparationReadiness();
                    if (!readiness.IsSuccessful)
                    {
                        SolutionStatus = StatusMessage = readiness.Msg;
                        MessageBox.Show(StatusMessage, "配液流程尚未就绪", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    foreach (var stage in SolutionStages) stage.Status = "待执行";
                    solutionExecutionActive = true;
                    SolutionStatus = StatusMessage = "正在启动配液流程";
                    var result = await registerService.ExecuteSolutionPreparationAsync(code, temperature, speed, duration,
                        new Progress<int>(stage =>
                        {
                            for (int i = 0; i < SolutionStages.Count; i++)
                                SolutionStages[i].Status = i < stage ? "已完成" : i == stage ? "执行中" : "待执行";
                            if (stage >= 0 && stage < SolutionStages.Count)
                                SolutionStatus = StatusMessage = "正在执行：" + SolutionStages[stage].Title;
                        }));
                    solutionExecutionActive = false;
                    SolutionStatus = StatusMessage = result.IsSuccessful ? "配液流程执行完成" : result.Msg;
                    foreach (var stage in SolutionStages)
                    {
                        if (result.IsSuccessful) stage.Status = "已完成";
                        else if (stage.Status == "执行中") stage.Status = "未完成";
                    }
                    if (!result.IsSuccessful) MessageBox.Show(StatusMessage, "配液流程未完成", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    StatusMessage = "正在启动智能调度";
                    BeginEstimate();
                    registerService.StartExecution(code);
                }
            }
            catch (Exception ex)
            {
                if (IsSchedulingMode && (estimatePending || estimateActive)) EndEstimate("启动失败");
                StatusMessage = ex.Message;
                if (IsSolutionMode)
                {
                    SolutionStatus = StatusMessage;
                    foreach (var stage in SolutionStages)
                        if (stage.Status == "执行中") stage.Status = "未完成";
                }
                MessageBox.Show(ex.Message, "启动失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                solutionExecutionActive = false;
                isStarting = false;
                ExecutionStatus = registerService.GetSystemStatus();
                RefreshOperationAvailability();
            }

            #endregion

            #region 多余代码

            //private void SetSchedulerParameters(int volume, string liquidClass, string temperature,
            //                           string annealingTime, string labwareClass, string spinParameter, int maxSampleNumber)
            //{
            //    SchedulerParameterModel.num_of_glass = maxSampleNumber.ToString();
            //    SchedulerParameterModel.liquid_volume = volume.ToString();
            //    SchedulerParameterModel.temperature = temperature;
            //    SchedulerParameterModel.liquidclass = liquidClass;
            //    SchedulerParameterModel.heating_time = annealingTime;

            //    SchedulerParameterModel.tip_style_ul = volume switch
            //    {
            //        <= 50 => "50",
            //        <= 200 => "200",
            //        <= 1000 => "1000",
            //        _ => "200"
            //    };

            //    SchedulerParameterModel.liquid_zone = labwareClass switch
            //    {
            //        "96wellMicroplate" => "1",
            //        "6wellMicroplate" => "2",
            //        _ => "3"
            //    };

            //    SchedulerParameterModel.coater_waiting_time = "0";
            //    SchedulerParameterModel.carrier_level = maxSampleNumber % 8 == 0 ? (maxSampleNumber / 8).ToString() : (maxSampleNumber / 8 + 1).ToString();

            //    ProcessSpinParameters(spinParameter);
            //}

            //private void ProcessSpinParameters(string spinParameter)
            //{
            //    SchedulerParameterModel.SpinCoterParams.Clear();

            //    if (string.IsNullOrEmpty(spinParameter))
            //        return;

            //    var groups = spinParameter.Split(';', StringSplitOptions.RemoveEmptyEntries);

            //    foreach (var group in groups)
            //    {
            //        var parts = group.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            //        if (parts.Length == 3 &&
            //            int.TryParse(parts[0], out int speed) &&
            //            int.TryParse(parts[1], out int time) &&
            //            int.TryParse(parts[2], out int acc))
            //        {
            //            SchedulerParameterModel.SpinCoterParams.Add(new SpinCoterParam
            //            {
            //                Speed = speed,
            //                Time = time,
            //                Acc = acc
            //            });
            //        }
            //    }

            //    int existingCount = SchedulerParameterModel.SpinCoterParams.Count;
            //    for (int i = existingCount; i < 4; i++)
            //    {
            //        SchedulerParameterModel.SpinCoterParams.Add(new SpinCoterParam { Speed = 0, Time = 0, Acc = 0 });
            //    }

            //    if (SchedulerParameterModel.SpinCoterParams.Count > 0)
            //    {
            //        SchedulerParameterModel.coating_time = (SchedulerParameterModel.SpinCoterParams.Sum(x => x.Time) + 8).ToString();
            //    }
            //}


            //private int FindColumnIndex(ExcelWorksheet worksheet, string columnName)
            //{
            //    int colCount = worksheet.Dimension.Columns;

            //    for (int col = 1; col <= colCount; col++)
            //    {
            //        if (worksheet.Cells[1, col].Value != null &&
            //            worksheet.Cells[1, col].Value.ToString().Equals(columnName, StringComparison.OrdinalIgnoreCase))
            //        {
            //            return col;
            //        }
            //    }
            //    return -1; // 未找到
            //}

            #endregion

        }
        /// <summary>
        /// 打印日志
        /// </summary>
        /// <param name="list">列表</param>
        /// <param name="msg">消息</param>
        /// <param name="type">类型</param>
        private void PrintLog(ObservableCollection<LogItemModel> list, string msg, TipType type = TipType.None)
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(delegate
            {
                try
                {
                    if (list.Count > 300)
                    {
                        for (int i = 0; i < 150; i++)
                        {
                            list.RemoveAt(list.Count - 1);
                        }
                    }

                    string[] strings = msg.Split('\r');
                    var txt = DateTime.Now.ToString("yy-MM-dd HH:mm:ss:fff") + "-" + strings[0];
                    var logIteam = new LogItemModel
                    {
                        LogMsg = txt,
                        LogTyp = type
                    };
                    list.Insert(0, logIteam);
                }
                catch (Exception ex)
                {
                    //LogHelper.logSysErr.Error(ex);
                }
            }));
        }
        /// <summary>
        /// 日志已加载
        /// </summary>
        private void LogLoaded()
        {
            var logTabItemsSource = new Dictionary<string, IEnumerable<object>>();
            logTabItemsSource.Add("State Bar", StateLogs);


            LogTabItemsSource = logTabItemsSource;
            DelegateCenter.AddLog = (lotType, s, tipType) =>
            {
                switch (lotType)
                {
                    case LogType.Script:
                    case LogType.Device:
                    case LogType.Exception:
                    case LogType.System:
                        PrintLog(StateLogs, s, tipType);
                        break;

                }
            };

        }
    }
}
