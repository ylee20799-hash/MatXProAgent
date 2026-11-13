using System.IO;
using System.Windows;
using AE.MatX.Utility;
using System.Numerics;
using HelixToolkit.Wpf;
using AE.MatX.Startup.View;
using System.Windows.Input;
using System.Windows.Media;
using WindowBusiness.Model;
using Infragistics.DragDrop;
using AE.MatX.Model.Entities;
using System.Windows.Controls;
using WindowBusiness.Utillity;
using AE.MatX.Service.Register;
using AE.MatX.Startup.Utility;
using AE.MatX.Common.DataCenter;
using System.Windows.Media.Media3D;
using System.Collections.ObjectModel;
using AE.MatX.Model.Enums;
using WorkTableLayoutSnapshot = AE.MatX.Model.Models.WorkTableLayoutSnapshot;
using System.Windows.Media.Animation;
using WindowBusiness.Model.LabWareDropHelerModel;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    WorkTableViewModel
    ///功能描述:  提供工作表格视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供工作表格视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class WorkTableViewModel : BindableBase
    {
        /// <summary>
        /// 保存注册服务
        /// </summary>
        private IRegisterService registerService;
        /// <summary>
        /// 初始化工作表格视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public WorkTableViewModel(IRegisterService _registerService)
        {
            registerService = _registerService;
            Plates = new();
            InitializePlates();
            DoubleCommand = new DelegateCommand<MouseButtonEventArgs>(HandleDoubleClick);
            Toggle3DModeCommand = new DelegateCommand(() =>
            {
                // 3D台面是可选的，首次进入3D时才加载模型，加载失败不影响2D台面使用
                if (!Is3DMode && !_environmentInitialized && !Initialize_Environment())
                {
                    return;
                }

                Is3DMode = !Is3DMode;

            });
            DropFromSideCommand = new DelegateCommand<DropEventArgs>(LawareFromSideDrop);
            DropInWorkTableCommand = new DelegateCommand<DropEventArgs>(LawareInWorkTableDrop);
            SaveWorkTableCommand = new DelegateCommand(SaveWorkTable);
            RepairCalibrationReferencesCommand = new DelegateCommand(RepairCalibrationReferences);
            MouseLeaveCommand = new DelegateCommand<MouseEventArgs>(MouseLeaveLabware);
            DeleteLabwareCommand=new DelegateCommand<LabwareModel>(DeleteLabware);
        }

        #region 属性
        /// <summary>
        /// 保存模型
        /// </summary>
        private Model3DGroup model;
        /// <summary>
        /// 获取或设置模型
        /// </summary>
        public Model3DGroup Model
        {
            get => model;
            set => SetProperty(ref model, value);
        }

        /// <summary>
        /// 保存3D环境是否已初始化
        /// </summary>
        private bool _environmentInitialized;
        /// <summary>
        /// 保存是否3数据模式
        /// </summary>
        private bool is3DMode;
        /// <summary>
        /// 获取或设置是否3数据模式
        /// </summary>
        public bool Is3DMode
        {
            get { return is3DMode; }
            set { SetProperty(ref is3DMode, value); }
        }

        /// <summary>
        /// 保存工作台模型
        /// </summary>
        private Model3DGroup worktableModel;
        /// <summary>
        /// 获取或设置工作台模型
        /// </summary>
        public Model3DGroup WorktableModel
        {
            get { return worktableModel; }
            set { SetProperty(ref worktableModel, value); }
        }

        /// <summary>
        /// 保存孔板
        /// </summary>
        private ObservableCollection<WindowBusiness.Model.LabWareDropHelerModel.PlateModel> plates;
        /// <summary>
        /// 获取或设置孔板
        /// </summary>
        public ObservableCollection<WindowBusiness.Model.LabWareDropHelerModel.PlateModel> Plates
        {
            get { return plates; }
            set { SetProperty(ref plates, value); }
        }

        #endregion
        //private Border TargetBorder = null;
        /// <summary>
        /// 保存是否面板打开
        /// </summary>
        private bool _isPanelOpen = false;
        #region 命令
        /// <summary>
        /// 获取或设置鼠标离开命令
        /// </summary>
        public ICommand MouseLeaveCommand { get; set; }
        /// <summary>
        /// 获取或设置双击命令
        /// </summary>
        public ICommand DoubleCommand { get; set; }
        /// <summary>
        /// 获取或设置切换3数据模式命令
        /// </summary>
        public ICommand Toggle3DModeCommand { get; set; }
        /// <summary>
        /// 获取或设置释放来源侧向命令
        /// </summary>
        public ICommand DropFromSideCommand { get; set; }
        /// <summary>
        /// 获取或设置释放内部工作表格命令
        /// </summary>
        public ICommand DropInWorkTableCommand { get; set; }
        /// <summary>
        /// 获取或设置保存工作表格命令
        /// </summary>
        public ICommand SaveWorkTableCommand { get; set; }
        /// <summary>
        /// 获取或设置修正原标定参考命令
        /// </summary>
        public ICommand RepairCalibrationReferencesCommand { get; set; }
        /// <summary>
        /// 获取或设置删除实验器皿命令
        /// </summary>
        public ICommand DeleteLabwareCommand { get; set; }
        #endregion

        #region 主要函数

        /// <summary>
        /// 删除实验器皿
        /// </summary>
        /// <param name="args">事件参数</param>
        private void DeleteLabware(LabwareModel args)
        {
            if (args == null || !IsTipBox(args.Type)
                || !TryFindLabware(args, out int plateIndex, out int labwareIndex) || plateIndex != 0)
            {
                return;
            }
            if (!CanEditWorkTable()) return;

            Plates[plateIndex].LabwareModels[labwareIndex] = new LabwareModel
            {
                Type = "Default",
                Position = labwareIndex
            };
        }

        /// <summary>
        /// 鼠标离开实验器皿
        /// </summary>
        /// <param name="args">事件参数</param>
        private void MouseLeaveLabware(MouseEventArgs args)
        {
            Border border = args.Source as Border;
            border.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#409CEC"));
        }

        /// <summary>
        /// 初始化孔板
        /// </summary>
        private void InitializePlates()
        {
            try
            {
                var workTableData = registerService.DataCenter.GetWorkTableData(ScriptType.SmallGlass)?.WorkTableData;
                if (string.IsNullOrWhiteSpace(workTableData))
                {
                    Plates = new ObservableCollection<PlateModel>();
                    MessageBox.Show("工作台布局为空，请先配置台面。", "工作台加载失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var draft = JsonHelper.DeserializeObject<ObservableCollection<PlateModel>>(workTableData);
                if (draft == null || draft.Count == 0 || draft.Any(plate => plate == null || plate.LabwareModels == null
                    || plate.LabwareModels.Any(item => item == null)))
                {
                    throw new InvalidOperationException("工作台布局数据无效。");
                }
                Plates = draft;
                if (draft[0].LayoutVersion is 0 or 1)
                {
                    MessageBox.Show("旧参考可能把隐藏集合当成物理轨道，请点击修正标定参考逐项指定原绝对标定对应的物理槽位，保存后生效",
                        "请修正标定参考", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                Plates = new ObservableCollection<PlateModel>();
                MessageBox.Show($"工作台布局加载失败：{ex.Message}", "工作台加载失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 修正原绝对标定对应的物理参考槽位，仅更新草稿
        /// </summary>
        private void RepairCalibrationReferences()
        {
            if (!CanEditWorkTable()) return;

            try
            {
                var runtimePlates = JsonHelper.DeserializeObject<ObservableCollection<AE.MatX.Model.Models.PlateModel>>(
                    JsonHelper.SerializeObject(Plates));
                if (runtimePlates == null || runtimePlates.Count < 2
                    || runtimePlates.Any(plate => plate == null || plate.LabwareModels == null
                        || plate.LabwareModels.Any(item => item == null)))
                    throw new InvalidOperationException("工作台布局不完整或存在无效槽位。");

                var types = runtimePlates.SelectMany(plate => plate.LabwareModels)
                    .Where(item => WorkTableLayoutSnapshot.IsMovable(item.Type)).Select(item => item.Type)
                    .Concat(runtimePlates.Where(plate => plate.CalibrationReferences != null)
                        .SelectMany(plate => plate.CalibrationReferences.Keys))
                    .Concat(new[] { "50µL", "200µL", "1000µL" }).Distinct(StringComparer.Ordinal).OrderBy(type => type, StringComparer.Ordinal).ToList();
                var dialog = new Window
                {
                    Title = "修正标定参考",
                    Width = 680,
                    Height = 500,
                    MinWidth = 560,
                    MinHeight = 300,
                    Owner = Application.Current?.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                var panel = new DockPanel { Margin = new Thickness(16) };
                var explanation = new TextBlock
                {
                    Text = "填写原绝对标定坐标对应的位置，不是本次拖动后的位置；不会修改耗材当前位置或原标定坐标；保存台面后生效",
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 16)
                };
                DockPanel.SetDock(explanation, Dock.Top);
                panel.Children.Add(explanation);
                var buttons = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 16, 0, 0)
                };
                var confirmButton = new Button { Content = "确定", Width = 80, IsDefault = true };
                var cancelButton = new Button { Content = "取消", Width = 80, Margin = new Thickness(12, 0, 0, 0), IsCancel = true };
                buttons.Children.Add(confirmButton);
                buttons.Children.Add(cancelButton);
                DockPanel.SetDock(buttons, Dock.Bottom);
                panel.Children.Add(buttons);
                var rows = new StackPanel();
                panel.Children.Add(new ScrollViewer
                {
                    Content = rows,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
                });
                dialog.Content = panel;
                var selections = new List<(string Type, ComboBox Lane, ComboBox Position)>();
                foreach (var type in types)
                {
                    var row = new Grid { Margin = new Thickness(0, 0, 0, 12) };
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
                    row.Children.Add(new TextBlock { Text = type, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) });
                    var laneBox = new ComboBox
                    {
                        ItemsSource = new[] { "活动板1", "活动板2" },
                        ToolTip = "原物理轨道",
                        Margin = new Thickness(0, 0, 12, 0)
                    };
                    var positionBox = new ComboBox { ToolTip = "原物理槽号（从1开始）" };
                    Grid.SetColumn(laneBox, 1);
                    Grid.SetColumn(positionBox, 2);
                    row.Children.Add(laneBox);
                    row.Children.Add(positionBox);
                    laneBox.SelectionChanged += (_, _) =>
                    {
                        positionBox.SelectedIndex = -1;
                        positionBox.ItemsSource = laneBox.SelectedIndex < 0 ? null
                            : Enumerable.Range(1, laneBox.SelectedIndex == 0 ? runtimePlates[0].LabwareModels.Count : 5).ToList();
                        positionBox.SelectedIndex = -1;
                    };
                    if (runtimePlates[0].LayoutVersion == WorkTableLayoutSnapshot.CurrentVersion
                        && runtimePlates[0].CalibrationReferences != null
                        && runtimePlates[0].CalibrationReferences.TryGetValue(type, out var reference)
                        && reference != null && reference.Lane is 0 or 1 && reference.Position >= 0
                        && reference.Position < (reference.Lane == 0 ? runtimePlates[0].LabwareModels.Count : 5))
                    {
                        laneBox.SelectedIndex = reference.Lane;
                        positionBox.SelectedIndex = reference.Position;
                    }
                    selections.Add((type, laneBox, positionBox));
                    rows.Children.Add(row);
                }

                Dictionary<string, AE.MatX.Model.Models.WorkTableReference> confirmedReferences = null;
                confirmButton.Click += (_, _) =>
                {
                    if (selections.Any(selection => selection.Lane.SelectedIndex < 0 || selection.Position.SelectedIndex < 0))
                    {
                        MessageBox.Show(dialog, "请为每种耗材明确选择原物理轨道和槽号。", "参考未填写完整", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (MessageBox.Show(dialog, "是否已逐项确认这些槽位对应原绝对标定坐标，而不是耗材当前位置？\n确认后仅更新草稿，保存台面后生效。",
                        "确认原标定参考", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                        return;
                    confirmedReferences = selections.ToDictionary(selection => selection.Type,
                        selection => new AE.MatX.Model.Models.WorkTableReference
                        {
                            Lane = selection.Lane.SelectedIndex,
                            Position = (int)selection.Position.SelectedItem - 1
                        }, StringComparer.Ordinal);
                    dialog.DialogResult = true;
                };
                if (dialog.ShowDialog() != true || !CanEditWorkTable()) return;

                WorkTableLayoutSnapshot.PrepareLegacyLayout(runtimePlates, confirmedReferences);
                _ = new WorkTableLayoutSnapshot(runtimePlates);
                var repairedDraft = JsonHelper.DeserializeObject<ObservableCollection<PlateModel>>(JsonHelper.SerializeObject(runtimePlates));
                if (repairedDraft == null || repairedDraft.Count == 0)
                    throw new InvalidOperationException("修正后的台面草稿无效。");
                Plates = repairedDraft;
                MessageBox.Show("标定参考已修正到草稿，请保存台面后生效。", "修正完成", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"标定参考修正失败，原草稿已保留：{ex.Message}", "修正失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 保存工作表格
        /// </summary>
        private void SaveWorkTable()
        {
            if (!CanEditWorkTable())
            {
                return;
            }

            try
            {
                var workTableEntity = new WorkTableEntites
                {
                    WorkTableData = JsonHelper.SerializeObject(Plates),
                    WorkbenchType = ScriptType.SmallGlass
                };
                if (!registerService.DataCenter.UpdateWorkTable(workTableEntity))
                {
                    MessageBox.Show("工作台保存失败，请确认设备已停止且没有正在执行的操作。", "保存失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                InitializePlates();
                MessageBox.Show("工作台保存成功。", "保存成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"工作台保存失败：{ex.Message}", "保存失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 实验器皿来源侧向释放
        /// </summary>
        /// <param name="args">事件参数</param>
        private void LawareFromSideDrop(DropEventArgs args)
        {
            if (!CanEditWorkTable()) return;
            if (args?.DragSource is not FrameworkElement dragSource
                || ResolveDropLabware(args, args.DropTarget) is not LabwareModel target || target.Type != "Default"
                || !TryFindLabware(target, out int plateIndex, out int labwareIndex))
            {
                MessageBox.Show("没有识别到活动板上的空槽，请对准活动板1的空槽松开。",
                    "无法放置枪头盒", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (plateIndex != 0 || target.Type != "Default")
            {
                MessageBox.Show("只能把枪头盒放到活动板1的空槽；活动板2和已有耗材固定。",
                    "无法放置枪头盒", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (FindTipType(dragSource) is not string type || !IsTipBox(type))
            {
                MessageBox.Show("只能从侧栏拖入 50µL、200µL 或 1000µL 枪头盒。",
                    "无法放置枪头盒", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Plates[0].CalibrationReferences?.ContainsKey(type) != true)
            {
                MessageBox.Show($"枪头盒 {type} 还没有原标定参考槽位。请先点击“修正标定参考”为该类型指定槽位，再保存并拖入。",
                    "无法放置枪头盒", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Plates[0].LabwareModels[labwareIndex] = new LabwareModel
            {
                Type = type,
                Position = labwareIndex,
                LabwareInstanceId = Guid.NewGuid().ToString("N")
            };
        }
        /// <summary>
        /// 实验器皿内部工作表格释放
        /// </summary>
        /// <param name="args">事件参数</param>
        private void LawareInWorkTableDrop(DropEventArgs args)
        {
            if (!CanEditWorkTable())
            {
                return;
            }

            if (args?.DragSource is not FrameworkElement dragSource
                || args.DropTarget is not UIElement dropTarget
                || dragSource.DataContext is not LabwareModel source || ResolveDropLabware(args, dropTarget) is not LabwareModel target
                || ReferenceEquals(source, target) || !IsTipBox(source.Type) || target.Type != "Default"
                || !TryFindLabware(source, out int sourcePlateIndex, out int sourceIndex) || sourcePlateIndex != 0
                || !TryFindLabware(target, out int targetPlateIndex, out int targetIndex) || targetPlateIndex != 0)
            {
                return;
            }

            source.Position = targetIndex;
            Plates[sourcePlateIndex].LabwareModels[sourceIndex] = new LabwareModel { Type = "Default", Position = sourceIndex };
            Plates[targetPlateIndex].LabwareModels[targetIndex] = source;
        }
        /// <summary>
        /// 句柄双击点击
        /// </summary>
        /// <param name="args">事件参数</param>
        private void HandleDoubleClick(MouseButtonEventArgs args)
        {
            Border border = args.Source as Border;
            border.BorderBrush = Brushes.Green;
            EventAggregatorContainer.Instance3.GetEvent<MouseButtonEvent>()
                            .Publish(args);
        }

        /// <summary>
        /// 初始化3D环境，首次进入3D模式时调用
        /// </summary>
        private bool Initialize_Environment()
        {
            // 台面模型由进程级缓存提供，多个页面共享同一份已冻结的模型
            Model3DGroup cachedModel = WorkTableModelCache.GetWorkTableModel();
            if (cachedModel == null)
            {
                MessageBox.Show("3D工作台模型加载失败，2D工作台仍可使用。", "3D模型加载失败",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            Model = cachedModel;
            _environmentInitialized = true;
            return true;
        }

        #endregion

        #region 辅助函数

        private static LabwareModel ResolveDropLabware(DropEventArgs args, UIElement dropTarget)
        {
            var labware = FindLabwareContext(dropTarget);
            if (labware != null) return labware;

            if (dropTarget != null && dropTarget.InputHitTest(Mouse.GetPosition(dropTarget)) is DependencyObject hit)
            {
                labware = FindLabwareContext(hit);
                if (labware != null) return labware;
            }

            if (args?.DropTargetElements != null)
            {
                foreach (var element in args.DropTargetElements)
                {
                    labware = FindLabwareContext(element);
                    if (labware != null) return labware;
                }
            }

            return null;
        }

        private static LabwareModel FindLabwareContext(DependencyObject element)
        {
            while (element != null)
            {
                if (element is FrameworkElement frameworkElement && frameworkElement.DataContext is LabwareModel labware)
                    return labware;
                element = VisualTreeHelper.GetParent(element);
            }
            return null;
        }

        private static string FindTipType(DependencyObject element)
        {
            while (element != null)
            {
                if (element is FrameworkElement frameworkElement)
                {
                    if (frameworkElement.ToolTip is string type && IsTipBox(type)) return type;
                    if (frameworkElement.Name is "FiftyTipBox" or "TwoHunTipBox" or "OneThTipBox")
                        return frameworkElement.Name switch { "FiftyTipBox" => "50µL", "TwoHunTipBox" => "200µL", _ => "1000µL" };
                }
                element = VisualTreeHelper.GetParent(element);
            }
            return null;
        }

        private static bool IsTipBox(string type) => type is "50µL" or "200µL" or "1000µL";

        private bool CanEditWorkTable()
        {
            var context = AppSession.Instance[0];
            lock (context.WorkTableSyncRoot)
            {
                if (registerService.GetSystemStatus() is SystemStatus.None or SystemStatus.Stop
                    && context.WorkTableActiveOperations == 0)
                {
                    return true;
                }
            }

            MessageBox.Show("仅在设备未运行或已停止时允许编辑和保存工作台。", "工作台不可编辑", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        private bool TryFindLabware(LabwareModel labware, out int plateIndex, out int labwareIndex)
        {
            plateIndex = -1;
            labwareIndex = -1;
            if (labware == null || Plates == null)
            {
                return false;
            }

            for (int i = 0; i < Plates.Count; i++)
            {
                var slots = Plates[i]?.LabwareModels;
                if (slots == null)
                {
                    continue;
                }

                for (int j = 0; j < slots.Count; j++)
                {
                    if (ReferenceEquals(slots[j], labware))
                    {
                        plateIndex = i;
                        labwareIndex = j;
                        return true;
                    }
                }
            }
            return false;
        }

        #endregion
    }
}
