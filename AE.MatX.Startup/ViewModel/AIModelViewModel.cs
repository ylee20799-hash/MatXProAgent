using System.Text;
using AE.MatX.Model;
using System.Windows;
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
            ImportCommand = new DelegateCommand(ImportExcel);
            ResolutionCommand = new DelegateCommand(Resolution);
            RunCommand = new DelegateCommand(Run);
            InitCommand = new AsyncDelegateCommand(InitDevice);
            PauseCommand = new DelegateCommand(PauseScript);
            ContinueCommand = new DelegateCommand(ContinueScript);
            StopCommand = new DelegateCommand(StopScript);
            SettingsCommand = new DelegateCommand(SettingsView);
            LogoutCommand = new DelegateCommand(LogoutView);
            SchedulerParameterModel = new SchedulerParameterModel();
            FishNodes = new();
            ItemClickCommand = new DelegateCommand<ProcessParameterItem>(GeneFishboneDiagram);
        }



        #region 属性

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
        /// <summary>
        /// 获取或设置运行命令
        /// </summary>
        public ICommand RunCommand { get; set; }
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
        /// <summary>
        /// 生成鱼骨图示意图
        /// </summary>
        /// <param name="item">项</param>
        private async void GeneFishboneDiagram(ProcessParameterItem item)
        {
            InitFishNodes(item.Parameters);
            FishVisible = true;
            await AnimateFishboneSmoothAsync();
        }
        /// <summary>
        /// 导入电子表格
        /// </summary>
        private void ImportExcel()
        {
            var dialog = new OpenFileDialog();
            dialog.Title = "选择Excel文件";
            dialog.Filter = "Excel文件|*.xlsx;*.xls";
            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                ExcelPath = dialog.FileName;
            }
        }

        /// <summary>
        /// 分辨率
        /// </summary>
        private async void Resolution()
        {
            var result = await intelligentSchedulingService.ExecuteAsync(new IntelligentSchedulingRequest
            {
                ExcelPath = ExcelPath
            });

            if (!result.IsSuccess)
            {
                MessageBox.Show(result.ErrorMessage, "Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ProcessParametersDic = result.ProcessParametersDic;
            TreeNodes = result.TreeNodes;
            ApplySchedulerParameters(result.SchedulerParameterModel);
            LoadDataFromDictionary();

            MessageBox.Show("调度解析完成");
        }
        /// <summary>
        /// 加载数据来源字典
        /// </summary>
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
            if (registerService.GetSystemStatus() is SystemStatus.Runing or SystemStatus.Pause)
            {
                MessageBox.Show("请先停止运行再初始化仪器", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var result = await Task.Run(() => registerService.InitDevice());
                if (!result.IsSuccessful)
                {
                    MessageBox.Show(result.Msg, "初始化失败", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "初始化失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 暂停脚本
        /// </summary>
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
                registerService.ContinueExecution();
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
            if (status is SystemStatus.None or SystemStatus.Stop)
            {
                PerformStart();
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
        private void PerformStart()
        {
            if (TreeNodes is null || TreeNodes.Count == 0)
            {
                MessageBox.Show("请先导入文件并完成调度解析", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool canExecuted = TreeHelper<TreeNodeBase>.IsCanExecuted(TreeNodes);
            if (canExecuted)
            {
                TreeHelper<SubroutineModel>.RemoveTypeNodes(TreeNodes,
                     out var filteredNodes,
                     out var subroutineNodes);
                StringBuilder sb = new StringBuilder();
                ObservableCollection<VariableModel> variableLList = null;
                sb.Append(CodeGenerator.GenerateCode(subroutineNodes));
                var d = sb.Append(CodeGenerator.GenerateCode(filteredNodes));
                if (string.IsNullOrWhiteSpace(sb.ToString()))
                {
                    MessageBox.Show("Execution failed，The script cannot be empty.", "Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                registerService.StartExecution(sb.ToString());
            }
            else
            {
                MessageBox.Show("校验未通过，请检查脚本是否填写正确", "Failure", MessageBoxButton.OK, MessageBoxImage.Error);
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
