using System.IO;
using AE.MatX.Startup.Helper;
using AE.MatX.Model;
using System.Windows;
using AE.MatX.Utility;
using Microsoft.Win32;
using HandyControl.Data;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Startup.View;
using System.Windows.Input;
using WindowBusiness.Model;
using Infragistics.DragDrop;
using AE.MatX.Model.Entities;
using AE.MatX.Startup.Utility;
using System.Windows.Controls;
using System.Windows.Media;

using AE.MatX.Service.Register;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Interfaces;
using AE.MatX.Startup.View.DeviceSet;
using System.Collections.ObjectModel;
using MessageBox = System.Windows.MessageBox;
using AE.MatX.Startup.View.PersonalCenterView;
using TabItem = HandyControl.Controls.TabItem;
using AE.MatX.Startup.View.DeviceSet.LiquidClass;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    MainWindowViewModel
    ///功能描述:  提供主流程窗口视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供主流程窗口视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class MainWindowViewModel : BindableBase
    {

        /// <summary>
        /// 保存脚本文件扩展
        /// </summary>
        private const string ScriptFileExtension = "matx";
        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;
        private bool isInitializing;
       
        /// <summary>
        /// 初始化主流程窗口视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public MainWindowViewModel(IRegisterService _registerService)
        {
            LogLoaded();
            registerService = _registerService;
            
            ImportCommand = new DelegateCommand(ImportScript);
            InitCommand = new AsyncDelegateCommand(InitDevice);
            ExportCommand = new DelegateCommand(ExportScript);
            RunCommand = new DelegateCommand(RunScript);
            PauseCommand = new DelegateCommand(PauseScript);
            ContinueCommand = new DelegateCommand(ContinueScript);
            StopCommand = new DelegateCommand(StopScript);
            ReturnViewCommand = new DelegateCommand(ReturnView);
            SaveAsCommand = new DelegateCommand(ScriptSaveAs);
            SaveCommand = new DelegateCommand(ScriptSave);
            NewCommand = new DelegateCommand(ScriptNew);
            OpenCommand = new DelegateCommand(ScriptOpen);
            SettingsCommand = new DelegateCommand(SettingsView);
            LogoutCommand = new DelegateCommand(LogoutView);
            DeviceSetCommand = new DelegateCommand<Tuple<string, Area>>(DeviceSet);
            SelectionChangedCommand = new DelegateCommand<SelectionChangedEventArgs>(SelectionChanged);
            DragDropCommand = new DelegateCommand<DropEventArgs>(Drop);
            DragOverCommand = new DelegateCommand<DragDropMoveEventArgs>(DropOver);
            //AddTabItem<ScriptEditView>("Script",true);
            DelegateCenter.ScriptNew = ScriptNew;
            DelegateCenter.ScriptOpen = ScriptOpen;
            DelegateCenter.ScriptNewCallback = ScriptNewCallback;
            DelegateCenter.ScriptOpenCallback = ScriptOpenCallback;
            DelegateCenterUI.ImportScript = Import;
            DelegateCenterUI.SaveScript = ScriptSave;
            DelegateCenterUI.GetScriptsName = GetScriptsName;
            DelegateCenterUI.CloseVerify = ReturnCheck;
            DelegateCenterUI.IsShowScript = IsShowScript;
            // 全局入口只负责路由，不能捕获某个脚本页面的实例。
            DelegateCenterUI.LeftDrop = Drop;
            DelegateCenterUI.LeftDropOver = DropOver;
            DelegateCenterUI.RightDrop = e =>
            {
                if (CanInteractWithScript)
                {
                    GetDropScriptViewModel(e.DropTarget)?.RightDrop(e);
                }
            };
            DelegateCenterUI.RightDropOver = e =>
            {
                if (CanInteractWithScript)
                {
                    GetDropScriptViewModel(e.DropTarget)?.RightDropOver(e);
                }
            };
        }

        /// <summary>
        /// 释放
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        private void Drop(DropEventArgs e)
        {
            if (CanInteractWithScript)
            {
                GetDropScriptViewModel(e.DropTarget)?.LeftDrop(e);
            }
        }
        /// <summary>
        /// 释放上方
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        private void DropOver(DragDropMoveEventArgs e)
        {
            if (CanInteractWithScript)
            {
                GetDropScriptViewModel(e.DropTarget)?.LeftDropOver(e);
            }
        }
        /// <summary>
        /// 根据拖放目标所属页面查找脚本实例，避免多页签之间串用拖拽状态。
        /// </summary>
        private static ScriptEditViewModel? GetDropScriptViewModel(DependencyObject? target)
        {
            while (target != null)
            {
                if (target is ScriptEditView scriptView)
                {
                    return scriptView.DataContext as ScriptEditViewModel;
                }
                target = VisualTreeHelper.GetParent(target);
            }
            return null;
        }

        private bool CanInteractWithScript => !isInitializing && !InitializationWaitDialog.IsRunning
            && registerService.GetSystemStatus() is not (SystemStatus.Runing or SystemStatus.Pause);

        #region 属性
        /// <summary>
        /// 保存选项卡
        /// </summary>
        private ObservableCollection<HandyControl.Controls.TabItem> _tabs = new();
        /// <summary>
        /// 保存选中选项卡
        /// </summary>
        private HandyControl.Controls.TabItem _selectedTab;

        /// <summary>
        /// 获取或设置选项卡
        /// </summary>
        public ObservableCollection<HandyControl.Controls.TabItem> Tabs
        {
            get => _tabs;
            set => SetProperty(ref _tabs, value);
        }
        /// <summary>
        /// 获取或设置选中选项卡
        /// </summary>
        public HandyControl.Controls.TabItem SelectedTab
        {
            get => _selectedTab;
            set
            {
                SetProperty(ref _selectedTab, value);
            }
        }

        /// <summary>
        /// 获取或设置前侧选中选项卡
        /// </summary>
        private HandyControl.Controls.TabItem FrontSelectedTab { get; set; }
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
            set
            {
                SetProperty(ref scriptEntity, value);
            }
        }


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
        /// 保存欢迎可见性
        /// </summary>
        private Visibility welcomeVisibility = Visibility.Visible;
        /// <summary>
        /// 获取或设置欢迎可见性
        /// </summary>
        public Visibility WelcomeVisibility
        {
            get => welcomeVisibility;
            set
            {
                SetProperty(ref welcomeVisibility, value);
            }
        }
        /// <summary>
        /// 保存脚本可见性
        /// </summary>
        private Visibility scriptVisibility = Visibility.Collapsed;
        /// <summary>
        /// 获取或设置脚本可见性
        /// </summary>
        public Visibility ScriptVisibility
        {
            get => scriptVisibility;
            set
            {
                SetProperty(ref scriptVisibility, value);
            }
        }
        #region 日志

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
        public ObservableCollection<LogItemModel> ScriptLogs { get; set; } = new ObservableCollection<LogItemModel>();
        /// <summary>
        ///     设备日志
        /// </summary>
        public ObservableCollection<LogItemModel> DeviceLogs { get; set; } = new ObservableCollection<LogItemModel>();
        /// <summary>
        ///     错误日志
        /// </summary>
        public ObservableCollection<LogItemModel> ErrorLogs { get; set; } = new ObservableCollection<LogItemModel>();
        /// <summary>
        ///     系统日志
        /// </summary>
        public ObservableCollection<LogItemModel> SystemLogs { get; set; } = new ObservableCollection<LogItemModel>();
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
            logTabItemsSource.Add("Script Log", ScriptLogs);
            logTabItemsSource.Add("Device Log", DeviceLogs);
            logTabItemsSource.Add("Exception Log", ErrorLogs);
            logTabItemsSource.Add("System Log", SystemLogs);

            LogTabItemsSource = logTabItemsSource;
            DelegateCenter.AddLog = (lotType, s, tipType) =>
            {
                switch (lotType)
                {
                    case LogType.Script:
                        PrintLog(ScriptLogs, s, tipType);
                        break;
                    case LogType.Device:
                        PrintLog(DeviceLogs, s, tipType);
                        break;
                    case LogType.Exception:
                        PrintLog(ErrorLogs, s, tipType);
                        break;
                    case LogType.System:
                        PrintLog(SystemLogs, s, tipType);
                        break;
                }
            };
            foreach (var msg in UiCache.ErrorMsg)
            {
                PrintLog(ErrorLogs, msg, TipType.Vigilant);
            }
        }

        #endregion

        #endregion

        #region 命令
        /// <summary>
        /// 获取或设置拖拽释放命令
        /// </summary>
        public ICommand DragDropCommand { get; set; }
        /// <summary>
        /// 获取或设置拖拽上方命令
        /// </summary>
        public ICommand DragOverCommand { get; set; }
        /// <summary>
        /// 获取或设置新建命令
        /// </summary>
        public ICommand NewCommand { get; set; }
        /// <summary>
        /// 获取或设置打开命令
        /// </summary>
        public ICommand OpenCommand { get; set; }
        /// <summary>
        /// 获取或设置保存命令
        /// </summary>
        public ICommand SaveCommand { get; set; }
        /// <summary>
        /// 获取或设置保存作为命令
        /// </summary>
        public ICommand SaveAsCommand { get; set; }
        /// <summary>
        /// 获取或设置导入命令
        /// </summary>
        public ICommand ImportCommand { get; set; }
        /// <summary>
        /// 获取或设置初始化命令
        /// </summary>
        public IAsyncCommand InitCommand { get; set; }
        /// <summary>
        /// 获取或设置导出命令
        /// </summary>
        public ICommand ExportCommand { get; set; }
        /// <summary>
        /// 获取或设置运行命令
        /// </summary>
        public ICommand RunCommand { get; set; }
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
        /// 获取或设置设备设置命令
        /// </summary>
        public ICommand DeviceSetCommand { get; set; }
        /// <summary>
        /// 获取或设置返回视图命令
        /// </summary>
        public ICommand ReturnViewCommand { get; set; }
        /// <summary>
        /// 获取或设置选择已变更命令
        /// </summary>
        public ICommand SelectionChangedCommand { get; set; }
        /// <summary>
        /// 获取或设置设置命令
        /// </summary>
        public ICommand SettingsCommand { get; set; }
        /// <summary>
        /// 获取或设置退出登录命令
        /// </summary>
        public ICommand LogoutCommand { get; set; }
        /// <summary>
        /// 设备设置
        /// </summary>
        /// <param name="tuple">元组</param>
        private void DeviceSet(Tuple<string, Area> tuple)
        {
            //Area area = (Area)obj;
            switch (tuple.Item2)
            {
                case Area.WaitArea:
                    AddDeviceSet<WaitAreaLocationView>(tuple.Item1);
                    break;
                case Area.PreparationArea:
                    AddDeviceSet<PreparationAreaView>(tuple.Item1);
                    break;
                case Area.TransitArea:
                    AddDeviceSet<TransitAreaView>(tuple.Item1);
                    break;
                case Area.HeatStage:
                    AddDeviceSet<HotPlateAreaView>(tuple.Item1);
                    break;
                case Area.SpinCoat:
                    AddDeviceSet<SpinCoatView>(tuple.Item1 + "(RV)");
                    break;
                case Area.TakePhoto:
                    AddDeviceSet<TakePhotoView>(tuple.Item1);
                    break;
                case Area.VCD:
                    AddDeviceSet<VcdView>(tuple.Item1);
                    break;
                case Area.TipBoxes:
                    break;
                case Area.Well96Microplate:
                    break;
                case Area.TipBoxesLiquid:
                    AddDeviceSet<TipBoxAreaView>(tuple.Item1);
                    break;
                case Area.OrificePlate:
                    AddDeviceSet<OrificePlateView>(tuple.Item1);
                    break;
                case Area.SpinCoatLiquid:
                    AddDeviceSet<SpinCoatPipettingView>(tuple.Item1 + "(PP)");
                    break;
                case Area.GarbageBoxs:
                    AddDeviceSet<GarbageBoxView>(tuple.Item1);
                    break;
                case Area.HotPlateLiquid:
                    AddDeviceSet<DropCoatingHotPlateView>(tuple.Item1);
                    break;
                case Area.New:
                    AddDeviceSet<NewLiquidClassView>(tuple.Item1);
                    break;
                case Area.Edit:
                    AddDeviceSet<EditLiquidClassView>(tuple.Item1);
                    break;
            }
        }
        /// <summary>
        /// 导出脚本
        /// </summary>
        private void ExportScript()
        {

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = $"{ScriptFileExtension.ToUpper()} (*.{ScriptFileExtension})|*.{ScriptFileExtension}",
                Title = $"导出{ScriptFileExtension}文件",
                FileName = $"Script.{ScriptFileExtension}",
                DefaultExt = $".{ScriptFileExtension}",
                OverwritePrompt = true,
                AddExtension = true
            };

            // 显示对话框并处理结果
            if (saveFileDialog.ShowDialog() == true)
            {
                ScriptSaveInfo saveInfo = GetScriptSaveInfo();
                MethodResult<bool> result = registerService.ExportScript(saveFileDialog.FileName, saveInfo);
                if (result.IsSuccessful)
                {
                    MessageBox.Show("Success");
                }
            }
        }
        /// <summary>
        /// 选择已变更
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        private void SelectionChanged(SelectionChangedEventArgs e)
        {
            if (SelectedTab is not null)
            {
                if (registerService.GetSystemStatus() is SystemStatus.Runing or SystemStatus.Pause)
                {
                    var tabControl = (e.Source as HandyControl.Controls.TabControl);
                    if (tabControl.SelectedItem != FrontSelectedTab)
                    {
                        tabControl.SelectedItem = FrontSelectedTab;
                    }
                    return;
                }
                if (SelectedTab.Content is ScriptEditView script)
                {
                    if (script.DataContext is ScriptEditViewModel scriptEditViewModel)
                    {
                        AppSession.Instance[0].CurrentScripUid = scriptEditViewModel.Uid;
                        ScriptEntity = scriptEditViewModel.ScriptEntity;
                    }
                }
            }
            FrontSelectedTab = SelectedTab;
        }

        /// <summary>
        /// 判断是否全部保存
        /// </summary>
        private bool IsAllSave()
        {
            IEnumerable<TabItem> items = Tabs.Where(item => item.Content is ScriptEditView);
            foreach (var item in items)
            {
                var sv = item.Content as ScriptEditView;
                if (sv.DataContext is ScriptEditViewModel scriptEditViewModel)
                {
                    if (scriptEditViewModel.IsSave == false)
                    {
                        return false;
                    }
                }
            }
            return true;
        }


        /// <summary>
        /// 退出登录视图
        /// </summary>
        private void LogoutView()
        {
            if (ReturnCheck())
            {
                DelegateCenterUI.ChangeContent(new LoginView());
            }
        }

        /// <summary>
        /// 设置视图
        /// </summary>
        private void SettingsView()
        {
            if (ReturnCheck())
            {
                DelegateCenterUI.ChangeContent(new PersonalView());
            }
        }

        /// <summary>
        /// 判断是否显示脚本
        /// </summary>
        /// <param name="obj">对象</param>
        private void IsShowScript(bool obj)
        {
            if (obj)
            {
                ScriptVisibility = Visibility.Visible;
                WelcomeVisibility = Visibility.Collapsed;
            }
            else
            {
                ScriptVisibility = Visibility.Collapsed;
                WelcomeVisibility = Visibility.Visible;
            }
        }
        /// <summary>
        /// 返回检查
        /// </summary>
        private bool ReturnCheck()
        {
            if (!IsAllSave())
            {
                IEnumerable<TabItem> items = Tabs.Where(item => item.Content is ScriptEditView);
                foreach (var item in items.ToList())
                {
                    SelectedTab = item;
                    ExitStatus status = ScriptTabItemClosing(item);
                    switch (status)
                    {
                        case ExitStatus.Yes:
                        case ExitStatus.No:
                            Tabs.Remove(item);
                            break;
                        case ExitStatus.Cancel:
                            return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 获取脚本名称
        /// </summary>
        private List<string> GetScriptsName()
        {
            var tabItem = Tabs.Where(t =>
            {
                if (t.Content is ScriptEditView scriptEditView)
                {
                    if (scriptEditView.DataContext is ScriptEditViewModel scriptEditViewModel)
                    {
                        return true;
                    }
                }
                return false;
            }).Select(t => t.Header.ToString().Replace("*", "")).ToList();
            return tabItem;
        }

        /// <summary>
        /// 返回视图
        /// </summary>
        private void ReturnView()
        {
            if (ReturnCheck())
            {
                DelegateCenterUI.ChangeContent(UiCache.CacheContentSelect);
            }

        }

        /// <summary>
        /// 导入脚本
        /// </summary>
        private void ImportScript()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = $"{ScriptFileExtension.ToUpper()} (*.{ScriptFileExtension})|*.{ScriptFileExtension}",
                Title = $"选择要导入的{ScriptFileExtension.ToUpper()}文件",
                DefaultExt = $".{ScriptFileExtension}",
                Multiselect = false,
                CheckFileExists = true,
                CheckPathExists = true
            };
            if (openFileDialog.ShowDialog() == true)
            {
                Import(openFileDialog.FileName);
            }
        }

        /// <summary>
        /// 导入
        /// </summary>
        /// <param name="filePath">文件路径</param>
        private void Import(string filePath)
        {
            MethodResult<ScriptSaveInfo> result = registerService.ImportScript(filePath);
            if (result.IsSuccessful)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                ScriptNewCallback(fileName, result.Data.ScriptType);
                DelegateCenterUI.ScriptLoad?.Invoke(result.Data);
                DelegateCenterUI.VariableLoad?.Invoke(result.Data);
                ScriptEntity.ScriptContent = AppSession.Instance[0].EmptyScriptContent;
                DelegateCenterUI.CheckSave?.Invoke();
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
        /// 暂停脚本
        /// </summary>
        private void PauseScript()
        {
            SystemStatus status = registerService.GetSystemStatus();
            if (status is SystemStatus.Runing)
            {
                registerService.PauseExecution();
            }
        }

        /// <summary>
        /// 运行脚本
        /// </summary>
        private void RunScript()
        {
            if (isInitializing || InitializationWaitDialog.IsRunning)
            {
                return;
            }

            SystemStatus status = registerService.GetSystemStatus();
            if (status is SystemStatus.None or SystemStatus.Stop)
            {
                DelegateCenterUI.ScriptStartExecute?.Invoke();
            }
        }
        /// <summary>
        /// 初始化设备
        /// </summary>
        private async Task InitDevice()
        {
            if (isInitializing || InitializationWaitDialog.IsRunning)
            {
                return;
            }

            if (registerService.GetSystemStatus() is SystemStatus.Runing or SystemStatus.Pause)
            {
                MessageBox.Show("请先停止运行再初始化仪器", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            isInitializing = true;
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
            }
        }

        /// <summary>
        /// 脚本打开
        /// </summary>
        private void ScriptOpen()
        {
            OpenScript openScript = new OpenScript();
            openScript.ShowDialog();
            if (Tabs.Count > 0)
            {
                IsShowScript(true);
            }
        }

        /// <summary>
        /// 脚本新建
        /// </summary>
        private void ScriptNew()
        {
            NewScript newScript = new NewScript();
            newScript.ShowDialog();
            if (Tabs.Count > 0)
            {
                IsShowScript(true);
            }
        }

        /// <summary>
        /// 脚本保存
        /// </summary>
        private void ScriptSave()
        {
            ScriptSaveInfo saveInfo = GetScriptSaveInfo();
            var result = registerService.SaveScript(ScriptEntity.Id.ToString(), ScriptEntity.ScriptName, ScriptEntity.ScriptType, saveInfo);
            if (!result.IsSuccessful)
            {
                MessageBox.Show(result.Msg);
                return;
            }
            ScriptEntity.ScriptContent = saveInfo.ToJson();
            ScriptEntity.Id = result.Data.Id;
            DelegateCenterUI.CheckSave?.Invoke();
        }

        /// <summary>
        /// 脚本保存作为
        /// </summary>
        private void ScriptSaveAs()
        {
            if (ScriptEntity is null)
            {
                return;
            }

            SaveAsScript saveAsScript = new SaveAsScript();
            if (saveAsScript.DataContext is SaveAsScriptViewModel saveAsScriptViewModel)
            {
                saveAsScriptViewModel.ScriptName = ScriptEntity.ScriptName;
                saveAsScriptViewModel.CurrentScriptType = ScriptEntity.ScriptType;
            }

            if (saveAsScript.ShowDialog() != true)
            {
                return;
            }

            if (saveAsScript.DataContext is not SaveAsScriptViewModel dialogViewModel)
            {
                return;
            }

            ScriptSaveInfo saveInfo = GetScriptSaveInfo();
            MethodResult<ScriptEntity> result = registerService.SaveAsScript(dialogViewModel.ScriptName, ScriptEntity.ScriptType, saveInfo);
            if (!result.IsSuccessful || result.Data is null)
            {
                string message = result.Msg == "对象已存在" ? "脚本名称已存在" : result.Msg;
                MessageBox.Show(string.IsNullOrWhiteSpace(message) ? "另存为失败" : message);
                return;
            }

            result.Data.ScriptContent = saveInfo.ToJson();
            ScriptEntity = result.Data;

            if (SelectedTab?.Content is ScriptEditView scriptEditView && scriptEditView.DataContext is ScriptEditViewModel scriptEditViewModel)
            {
                scriptEditViewModel.SetScriptEntity(result.Data);
                if (scriptEditViewModel.TabItem is not null)
                {
                    scriptEditViewModel.TabItem.Header = result.Data.ScriptName;
                }
            }

            DelegateCenterUI.CheckSave?.Invoke();
        }
        #endregion

        #region 辅助函数

        /// <summary>
        /// 脚本打开回调
        /// </summary>
        /// <param name="entity">实体</param>
        private void ScriptOpenCallback(ScriptEntity entity)
        {
            var first = Tabs.Where(t =>
                    t.Content is ScriptEditView && (t.Content as ScriptEditView).DataContext is ScriptEditViewModel)
                .FirstOrDefault(t =>
                    ((t.Content as ScriptEditView).DataContext as ScriptEditViewModel).ScriptEntity.Id == entity.Id);

            if (first is not null)
            {
                SelectedTab = first;
                return;
            }
            HandyControl.Controls.TabItem addTabItem = AddTabItem<ScriptEditView>(entity.ScriptName, true);
            if (addTabItem is not null)
            {
                if (addTabItem.Content is ScriptEditView scriptEditView)
                {
                    if (scriptEditView.DataContext is ScriptEditViewModel scriptEditViewModel)
                    {
                        scriptEditViewModel.SetScriptEntity(entity);
                        this.ScriptEntity = entity;
                        ScriptSaveInfo saveInfo = entity.ScriptContent.JsonToObject<ScriptSaveInfo>();
                        DelegateCenterUI.ScriptLoad?.Invoke(saveInfo);
                        DelegateCenterUI.VariableLoad?.Invoke(saveInfo);
                        DelegateCenterUI.CheckSave?.Invoke();
                    }
                }
            }
        }

        /// <summary>
        /// 脚本新建回调
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="scriptType">脚本类型</param>
        private void ScriptNewCallback(string name, ScriptType scriptType)
        {
            ScriptEntity scriptEntity = new ScriptEntity();
            scriptEntity.ScriptName = name;
            scriptEntity.ScriptType = scriptType;
            scriptEntity.ScriptContent = "";
            HandyControl.Controls.TabItem addTabItem = AddTabItem<ScriptEditView>(name, true);
            if (addTabItem is not null)
            {
                if (addTabItem.Content is ScriptEditView scriptEditView)
                {
                    if (scriptEditView.DataContext is ScriptEditViewModel scriptEditViewModel)
                    {
                        scriptEditViewModel.SetScriptEntity(scriptEntity);
                        this.ScriptEntity = scriptEntity;
                    }
                }
            }
        }

        /// <summary>
        /// 获取脚本保存信息
        /// </summary>
        private ScriptSaveInfo GetScriptSaveInfo()
        {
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
            return saveInfo;
        }
        /// <summary>
        /// 添加设备设置
        /// </summary>
        /// <param name="header">标题头</param>
        private void AddDeviceSet<T>(string header) where T : UserControl, new()
        {
            foreach (var tab in Tabs)
            {
                if (tab.Content.GetType().FullName == typeof(T).FullName)
                {
                    SelectedTab = tab;
                    return;
                }
            }
            AddTabItem<T>(header);
        }

        /// <summary>
        /// 空选项卡显示
        /// </summary>
        private void NullTabsShow()
        {
            if (Tabs.Count == 1)
            {
                IsShowScript(false);
            }
        }
        /// <summary>
        /// 选项卡项响应关闭中
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void TabItem_OnClosing(object? sender, EventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to close it?", "Inquiry", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
            {
                (e as CancelRoutedEventArgs).Cancel = true; // 阻止 TabItem 关闭
            }

            NullTabsShow();
        }
        /// <summary>
        /// 脚本选项卡项响应关闭中
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ScriptTabItem_OnClosing(object? sender, EventArgs e)
        {
            if (sender is HandyControl.Controls.TabItem tabItem)
            {
                if (tabItem.Content is ScriptEditView scriptEditView)
                {
                    if (scriptEditView.DataContext is ScriptEditViewModel scriptEditViewModel)
                    {
                        scriptEditViewModel.IsCheckSaveCommand.Execute(null);
                        if (!scriptEditViewModel.IsSave)
                        {
                            MessageBoxResult resultSave = MessageBox.Show($"Do you want to save the '{tabItem.Header}'?", "Inquiry", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
                            if (resultSave == MessageBoxResult.Yes)
                            {
                                ScriptSave();
                                NullTabsShow();
                                return;
                            }
                            else if (resultSave == MessageBoxResult.No)
                            {
                                NullTabsShow();
                                return;
                            }
                        }
                        else
                        {
                            NullTabsShow();
                            return;
                        }
                    }
                }
            }
            (e as CancelRoutedEventArgs).Cancel = true;
        }
        /// <summary>
        /// 脚本选项卡项关闭中
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        private ExitStatus ScriptTabItemClosing(object? sender)
        {
            if (sender is HandyControl.Controls.TabItem tabItem)
            {
                if (tabItem.Content is ScriptEditView scriptEditView)
                {
                    if (scriptEditView.DataContext is ScriptEditViewModel scriptEditViewModel)
                    {
                        scriptEditViewModel.IsCheckSaveCommand.Execute(null);
                        if (!scriptEditViewModel.IsSave)
                        {
                            MessageBoxResult resultSave = MessageBox.Show($"Do you want to save the '{tabItem.Header}'?", "Inquiry", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
                            if (resultSave == MessageBoxResult.Yes)
                            {
                                AppSession.Instance[0].CurrentScripUid = scriptEditViewModel.Uid;
                                ScriptSave();
                                return ExitStatus.Yes;
                            }
                            else if (resultSave == MessageBoxResult.No)
                            {
                                return ExitStatus.No;
                            }
                        }
                        else
                        {
                            return ExitStatus.Yes;
                        }
                    }
                }
            }

            return ExitStatus.Cancel;
        }

        /// <summary>
        /// 添加选项卡项
        /// </summary>
        /// <param name="header">标题头</param>
        /// <param name="isScript">是否脚本</param>
        /// <param name="scriptUid">脚本唯一标识</param>
        private HandyControl.Controls.TabItem AddTabItem<T>(string header, bool isScript,
            string scriptUid) where T : UserControl, new()
        {
            HandyControl.Controls.TabItem tabItem = new HandyControl.Controls.TabItem();
            tabItem.Header = header;
            tabItem.MaxWidth = 150;
            if (isScript)
            {
                tabItem.Closing += ScriptTabItem_OnClosing;
            }
            else
            {
                tabItem.Closing += TabItem_OnClosing;
            }

            tabItem.Content = new T()
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch
            };
            tabItem.DataContext = header;
            if (tabItem.Content is ScriptEditView scriptEditView)
            {
                if (scriptEditView.DataContext is ScriptEditViewModel scriptEditViewModel)
                {
                    scriptEditViewModel.TabItem = tabItem;
                    scriptEditViewModel.SetUid(scriptUid);
                }

                int count = Tabs.Count(item => item.Content is ScriptEditView);
                if (count >= 5)
                {
                    MessageBox.Show("The maximum number of script should not exceed five.");
                    return null;
                }
            }
            if (FrontSelectedTab == null)
            {
                FrontSelectedTab = tabItem;
            }
            Tabs.Add(tabItem);
            if (Tabs.Count > 0)
            {
                IsShowScript(true);
            }
            SelectedTab = tabItem;
            return tabItem;
        }

        /// <summary>
        /// 添加选项卡项
        /// </summary>
        /// <param name="header">标题头</param>
        /// <param name="isScript">是否脚本</param>
        private HandyControl.Controls.TabItem AddTabItem<T>(string header, bool isScript = false) where T : UserControl, new()
        {
            return AddTabItem<T>(header, isScript, "");
        }

        //public void StartDrag(IDragInfo dragInfo)
        //{
        //    if (dragInfo.SourceItem is Button button)
        //    {
        //        // 设置拖拽数据为 Button 的 DataContext
        //        dragInfo.Data = button.DataContext;
        //        dragInfo.Effects = DragDropEffects.Copy | DragDropEffects.Move;
        //    }
        //}

        //public bool CanStartDrag(IDragInfo dragInfo)
        //{
        //    return true;
        //}

        //public void Dropped(IDropInfo dropInfo)
        //{

        //}

        //public void DragDropOperationFinished(DragDropEffects operationResult, IDragInfo dragInfo)
        //{

        //}

        //public void DragCancelled()
        //{

        //}

        /// <summary>
        /// 尝试捕获已发生异常
        /// </summary>
        /// <param name="exception">异常</param>
        public bool TryCatchOccurredException(Exception exception)
        {
            return true;
        }

        #endregion

    }
}
