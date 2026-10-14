
using System.IO;
using System.Text;
using System.Windows;
using AE.MatX.Utility;
using AE.MatX.Startup.Test;
using AE.MatX.Startup.View;
using System.Globalization;
using AE.MatX.Common.Helper;
using AE.MatX.Startup.Utility;
using AE.MatX.Service.Register;
using System.Windows.Threading;
using AE.MatX.Common.DataCenter;
using AE.MatX.Startup.ViewModel;
using WindowBusiness.Interfaces;
using AE.MatX.Startup.View.DeviceSet;
using System.Runtime.InteropServices;
using AE.MatX.Startup.View.GRACommandsView;
using AE.MatX.Startup.View.PGACommandsView;
using WindowBusiness.Model.AIModel.Services;
using AE.MatX.Startup.View.LogicCommandsView;
using AE.MatX.Startup.View.DeviceCommandsView;
using AE.MatX.Startup.View.PersonalCenterView;
using AE.MatX.Startup.ViewModel.FormsViewModel;
using AE.MatX.Startup.View.DeviceSet.LiquidClass;
using AE.MatX.Startup.ViewModel.DeviceSetViewModel;
using AE.MatX.Startup.ViewModel.GRACommandsViewModel;
using AE.MatX.Startup.ViewModel.PGACommandsViewModel;
using AE.MatX.Startup.ViewModel.LogicCommandsViewModel;
using AE.MatX.Startup.ViewModel.DeviceCommandsViewModel;
using AE.MatX.Startup.ViewModel.DeviceSetViewModel.LiquidClassViewModel;

namespace AE.MatX.Startup;
/*****************************************************************************
///类名称:    App
///功能描述:  Interaction logic for App.xaml
///创建作者:  许飞龙
///创建时间:  2026-10-14
///修改描述:  补充代码注释
///修改作者:  许飞龙
///修改日期:  2026-10-14
///版权所有(c):四川高熵科技有限公司
*****************************************************************************/

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : PrismApplication
{
    #region 属性

    /// <summary>
    /// 保存互斥锁
    /// </summary>
    private Mutex mutex;
    /// <summary>
    /// 保存开关恢复
    /// </summary>
    public const int SW_RESTORE = 9;
    /// <summary>
    /// 查找窗口
    /// </summary>
    /// <param name="lpClassName">指针类别名称</param>
    /// <param name="lpWindowName">指针窗口名称</param>
    [DllImport("USER32.DLL", SetLastError = true, CharSet = CharSet.Auto)]
    public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
    /// <summary>
    /// 显示窗口
    /// </summary>
    /// <param name="hWnd">高度窗口</param>
    /// <param name="nCmdShow">数量命令显示</param>
    [DllImport("USER32.DLL")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    /// <summary>
    /// 设置前景窗口
    /// </summary>
    /// <param name="hWnd">高度窗口</param>
    [DllImport("USER32.DLL")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    #endregion

    /// <summary>
    /// 创建命令外壳
    /// </summary>
    protected override Window CreateShell()
    {
        return Container.Resolve<HomeWindow>();
        return Container.Resolve<TestCodeWindow>();
    }

    /// <summary>
    /// 注册类型
    /// </summary>
    /// <param name="containerRegistry">容器注册表</param>
    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        //containerRegistry.RegisterSingleton<ScriptEditViewModel>();
        containerRegistry.RegisterSingleton<ModeSelectionViewModel>();
        containerRegistry.RegisterSingleton<VariableManageViewModel>();
        containerRegistry.RegisterForNavigation<IfView, IfViewModel>();
        containerRegistry.RegisterForNavigation<MixView, MixViewModel>();
        containerRegistry.RegisterForNavigation<LoopView, LoopViewModel>();
        containerRegistry.RegisterForNavigation<ElseView, ElseViewModel>();
        containerRegistry.RegisterForNavigation<WaitView, WaitViewModel>();
        containerRegistry.RegisterForNavigation<GroupView, GroupViewModel>();
        containerRegistry.RegisterForNavigation<GetTipsView, GetTipsViewModel>();
        containerRegistry.RegisterForNavigation<DispenseView, DispenseViewModel>();
        containerRegistry.RegisterForNavigation<AspirateView, AspirateViewModel>();
        containerRegistry.RegisterForNavigation<UserInputView, UserInputViewModel>();
        containerRegistry.RegisterForNavigation<WaitDialogView, WaitDialogViewModel>();
        containerRegistry.RegisterForNavigation<AirBlowingView, AirBlowingViewModel>();
        containerRegistry.RegisterForNavigation<ScriptEditView, ScriptEditViewModel>();
        containerRegistry.RegisterForNavigation<StartTimerView, StartTimerViewModel>();
        containerRegistry.RegisterForNavigation<VacuumPumpView, VacuumPumpViewModel>();
        containerRegistry.RegisterForNavigation<VacuumFlashView, VacuumFlashViewModel>();
        containerRegistry.RegisterForNavigation<SetVariableView, SetVariableViewModel>();
        containerRegistry.RegisterForNavigation<WaitForTimerView, WaitForTimerViewModel>();
        containerRegistry.RegisterForNavigation<WaitForTimerDialogView, WaitForTimerDialogViewModel>();
        containerRegistry.RegisterForNavigation<AmbientLightView, AmbientLightViewModel>();
        containerRegistry.RegisterForNavigation<SideBlowView, SideBlowViewModel>();
        containerRegistry.RegisterForNavigation<SpinCoatStartView, SpinCoatStartViewModel>();
        containerRegistry.RegisterForNavigation<UserInputDialogView, UserInputDialogViewModel>();
        // containerRegistry.RegisterForNavigation<MainWindow, MainWindowViewModel>();
        containerRegistry.RegisterForNavigation<DeveloperHome, MainWindowViewModel>();
        containerRegistry.RegisterForNavigation<ScriptManagementView, ScriptManageViewModel>();
        containerRegistry.RegisterForNavigation<LocationSetView, LocationSetViewModel>();
        containerRegistry.RegisterForNavigation<PipettingView, PipettingBaseViewModel>();
        containerRegistry.RegisterForNavigation<WaitAreaLocationView, WaitAreaLocationViewModel>();
        containerRegistry.RegisterForNavigation<PreparationAreaView, PreparationAreaViewModel>();
        containerRegistry.RegisterForNavigation<TransitAreaView, TransitAreaViewModel>();
        containerRegistry.RegisterForNavigation<HotPlateAreaView, ViewModel.DeviceSetViewModel.HotPlateViewModel>();
        containerRegistry.RegisterForNavigation<HotPlate, HotPlateDeviceViewModel>();
        containerRegistry.RegisterForNavigation<SpinCoatView, SpinCoatViewModel>();
        containerRegistry.RegisterForNavigation<VcdView, VcdViewModel>();
        //containerRegistry.RegisterForNavigation<AspirationConfigView, AspirationConfigViewModel>();
        //containerRegistry.RegisterForNavigation<DispenseConfigView, DispenseConfigViewModel>();
        //containerRegistry.RegisterForNavigation<LiquidDefinitionView, LiquidDefinitionViewModel>();
        containerRegistry.RegisterForNavigation<NewLiquidClassView, NewLiquidClassViewModel>();
        containerRegistry.RegisterForNavigation<EditLiquidClassView, EditLiquidClassViewModel>();
        containerRegistry.RegisterForNavigation<TakePhotoView, TakePhotoViewModel>();
        containerRegistry.RegisterForNavigation<TipBoxAreaView, TipBoxAreaViewModel>();
        containerRegistry.RegisterForNavigation<DropCoatingHotPlateView, DropCoatingHotPlateViewModel>();
        containerRegistry.RegisterForNavigation<OrificePlateView, OrificePlateViewModel>();
        containerRegistry.RegisterForNavigation<SpinCoatPipettingView, SpinCoatPipettingViewModel>();
        containerRegistry.RegisterForNavigation<GarbageBoxView, GarbageBoxViewModel>();
        containerRegistry.RegisterForNavigation<TransferView, TransferViewModel>();
        containerRegistry.RegisterForNavigation<_3DWorktableView, WorkTableViewModel>();
        //containerRegistry.RegisterForNavigation<NineSixWellPlateView, NineSixWellPlateViewModel>();
        containerRegistry.RegisterForNavigation<LoginView, LoginViewModel>();
        containerRegistry.RegisterForNavigation<PersonalInformationView, PasswordChangeViewModel>();
        containerRegistry.RegisterForNavigation<OpenScript, OpenScriptViewModel>();
        containerRegistry.RegisterForNavigation<ModeSelectionView, ModeSelectionViewModel>();
        containerRegistry.RegisterForNavigation<NewScript, NewScriptViewModel>();
        containerRegistry.RegisterForNavigation<SaveAsScript, SaveAsScriptViewModel>();
        containerRegistry.RegisterForNavigation<UserManagementView, UserManageViewModel>();
        containerRegistry.RegisterForNavigation<UserEditView, UserEditViewModel>();
        containerRegistry.RegisterForNavigation<AIModelView, AIModelViewModel>();
        containerRegistry.RegisterSingleton<IExcelDataParserService, ExcelDataParserService>();
        containerRegistry.RegisterSingleton<ISchedulerParameterService, SchedulerParameterService>();
        containerRegistry.RegisterSingleton<ISchedulerFileService, SchedulerFileService>();
        containerRegistry.RegisterSingleton<IIntelligentSchedulingService, IntelligentSchedulingService>();
        containerRegistry.RegisterSingleton<IRegisterService, RegisterService>();
        containerRegistry.RegisterSingleton<IDragDropManager, DragDropManage>();
    }

    /// <summary>
    /// 检查应用程序互斥锁
    /// </summary>
    private void CheckApplicationMutex()
    {
        bool mutexResult;
        mutex = new Mutex(true, "AE.MatX.Startup", out mutexResult);

        //UI线程未捕获异常处理事件
        this.DispatcherUnhandledException += new DispatcherUnhandledExceptionEventHandler(App_DispatcherUnhandledException);
        //Task线程内未捕获异常处理事件
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        //非UI线程未捕获异常处理事件
        AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
        if (!mutexResult)
        {
            MessageBox.Show("MatX Is Already Running.", "MatX", MessageBoxButton.OK, MessageBoxImage.Information);
            IntPtr hWndPtr = FindWindow(null, "MatX");
            ShowWindow(hWndPtr, SW_RESTORE);
            SetForegroundWindow(hWndPtr);

            Environment.Exit(0);
        }
    }
    /// <summary>
    /// 处理启动事件
    /// </summary>
    /// <param name="e">事件的附加数据</param>
    protected override void OnStartup(StartupEventArgs e)
    {
        // 离线样式预览使用实际界面控件，不初始化数据库与设备服务
        if (e.Args.Contains("--style-preview"))
        {
            MainWindow = new ScriptStylePreviewWindow();
            MainWindow.Show();
            return;
        }
        base.OnStartup(e);
        // UI线程未处理异常
        DispatcherUnhandledException += App_DispatcherUnhandledException;

        // 非UI线程未处理异常
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

        // Task异步异常
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        CheckApplicationMutex();
        LanguageManager.RegisterResourceManager(AE.MatX.Startup.Resources.Resource1.ResourceManager);

        string language = ConfigHelper.GetConfigValue(AppSession.Instance.ConfigPath, "Language");
        switch (language.ToLower())
        {
            case "zh-cn":
                LanguageManager.ChangeLanguage(new CultureInfo("zh-CN"));
                //HandyControl.Tools.ConfigHelper.Instance.SetLang("zh");
                break;
            case "en-us":
                {
                    LanguageManager.ChangeLanguage(new CultureInfo("en-US"));
                    HandyControl.Tools.ConfigHelper.Instance.SetLang("en");
                    break;
                }
            default:
                LanguageManager.ChangeLanguage(new CultureInfo("en-US"));
                HandyControl.Tools.ConfigHelper.Instance.SetLang("en");
                break;
        }



    }
    //protected override void OnInitialized()
    //{
    //    var dig = Container.Resolve<IDialogService>();
    //    dig.ShowDialog("UserInputDialogView", callback =>
    //    {
    //        if (callback.Result == ButtonResult.OK)
    //        {
    //            string inPutName = callback.Parameters.GetValue<string>("inPutName");
    //            string inPutValue = callback.Parameters.GetValue<string>("inPutValue");
    //            base.OnInitialized();
    //        }
    //        else
    //        {
    //            App.Current.Shutdown();
    //            return;
    //        }
    //    });
    //}
    /// <summary>
    /// 应用程序调度器未处理异常
    /// </summary>
    /// <param name="sender">触发事件的对象</param>
    /// <param name="e">事件的附加数据</param>
    void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            LogWrite(e.Exception);
            MessageBox.Show($"{e.Exception.Message},For details, please refer to the log.", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            MyLogHelper.Error(e.Exception.ToString());
            e.Handled = true; //把Handled属性设为true，表示此异常已处理，程序可以继续运行，不会强制退出      
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }
    }

    /// <summary>
    /// 当前域未处理异常
    /// </summary>
    /// <param name="sender">触发事件的对象</param>
    /// <param name="e">事件的附加数据</param>
    void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
        {
            LogWrite(exception);
            MessageBox.Show($"{exception.Message},For details, please refer to the log.", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            MyLogHelper.Error(exception.ToString());
        }
        StringBuilder sbEx = new StringBuilder();
        if (e.IsTerminating)
        {
            sbEx.Append("非UI线程发生致命错误");
        }
        sbEx.Append("非UI线程异常：");
        if (e.ExceptionObject is Exception)
        {
            sbEx.Append(((Exception)e.ExceptionObject).Message);
        }
        else
        {
            sbEx.Append(e.ExceptionObject);
        }
    }

    /// <summary>
    /// 任务调度器未观察任务异常
    /// </summary>
    /// <param name="sender">触发事件的对象</param>
    /// <param name="e">事件的附加数据</param>
    void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
    {
        LogWrite(e.Exception);
            MessageBox.Show($"{e.Exception.Message},For details, please refer to the log.", "Error",
            MessageBoxButton.OK, MessageBoxImage.Error);
        MyLogHelper.Error(e.Exception.ToString());
        e.SetObserved();//设置该异常已察觉（这样处理后就不会引起程序崩溃）
    }

    /// <summary>
    /// 句柄异常
    /// </summary>
    /// <param name="ex">需要处理的异常</param>
    private static void HandleException(Exception ex)
    {
        //记录日志
        LogWrite(ex);
    }

    /// <summary>
    /// 保存日志写入锁定
    /// </summary>
    private static readonly ReaderWriterLockSlim LogWriteLock = new ReaderWriterLockSlim();
    /// <summary>
    /// 日志写入
    /// </summary>
    /// <param name="ex">需要处理的异常</param>
    public static void LogWrite(Exception ex)
    {
        if (!Directory.Exists("Logs"))
        {
            Directory.CreateDirectory("Logs");
        }
        var now = DateTime.Now;
        var logpath = @"Logs\" + now.Year + "" + now.Month + "" + now.Day + ".log";
        var log = "\r\n----------------------" + DateTime.Now + " --------------------------\r\n"
                  + ex.Message
                  + "\r\n"
                  + ex.InnerException
                  + "\r\n"
                  + ex.StackTrace
                  + "\r\n----------------------footer--------------------------\r\n";
        try
        {
            //设置读写锁为写入模式独占资源，其他写入请求需要等待本次写入结束之后才能继续写入
            LogWriteLock.EnterWriteLock();
            File.AppendAllText(logpath, log);
        }
        finally
        {
            //退出写入模式，释放资源占用
            LogWriteLock.ExitWriteLock();
        }
    }
}

