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
            for (int i = 0; i < Plates.Count; i++)
            {
                var plate = Plates[i];
                int labwareIndex = plate.LabwareModels.IndexOf(args);
                if (labwareIndex >= 0)
                {
                    Plates[i].LabwareModels[labwareIndex] = (new LabwareModel { Type = "Default", Position = labwareIndex });
                }
            }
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
            var workTableData = registerService.DataCenter.GetWorkTableData(MatX.Model.Enums.ScriptType.SmallGlass).WorkTableData;

            if (string.IsNullOrEmpty(workTableData))
            {
                Plates = new ObservableCollection<PlateModel>();

                return;
            }

            try
            {
                Plates = JsonHelper.DeserializeObject<ObservableCollection<PlateModel>>(workTableData)
                        ?? new ObservableCollection<PlateModel>();
                MoveThirdLaneLabware();
                EnsureFiveSecondLaneSlots();
                var currentLayout = JsonHelper.SerializeObject(Plates);
                AppSession.Instance[0].PlateModels = currentLayout.JsonToObject<ObservableCollection<AE.MatX.Model.Models.PlateModel>>();
            }
            catch (Exception ex)
            {
                Plates = new ObservableCollection<PlateModel>();
            }
        }

        /// <summary>
        /// Moves the three labware types from the removed third lane into their new slots.
        /// Displaced slot contents remain in the serialized legacy collection.
        /// </summary>
        private void MoveThirdLaneLabware()
        {
            if (Plates.Count < 3)
            {
                return;
            }

            MoveLabware("200ul", Plates[0], 0);
            MoveLabware("6-well Reagent Rack", Plates[1], 1);
            MoveLabware("12-well Reagent Rack", Plates[1], 2);
        }

        /// <summary>
        /// Keeps five second-lane slots after the Image station moves to the far-right lane.
        /// </summary>
        private void EnsureFiveSecondLaneSlots()
        {
            if (Plates.Count < 2)
            {
                return;
            }

            var secondLane = Plates[1].LabwareModels;
            if (secondLane.Count < 5)
            {
                while (secondLane.Count < 5)
                {
                    secondLane.Add(new LabwareModel { Type = "Default", Position = secondLane.Count });
                }
                return;
            }

            if (secondLane.Count == 5)
            {
                return;
            }

            for (int i = secondLane.Count - 1; i >= 0; i--)
            {
                if (secondLane[i].Type != "Default")
                {
                    continue;
                }

                secondLane.RemoveAt(i);
                for (int position = i; position < secondLane.Count; position++)
                {
                    secondLane[position].Position = position;
                }
                return;
            }
        }

        private void MoveLabware(string type, PlateModel targetPlate, int targetPosition)
        {
            var sourcePlate = Plates[2];
            if (targetPlate.LabwareModels.Count <= targetPosition)
            {
                return;
            }

            var currentTarget = targetPlate.LabwareModels[targetPosition];
            if (currentTarget.Type == type)
            {
                return;
            }

            int sourcePosition = -1;
            for (int i = 0; i < sourcePlate.LabwareModels.Count; i++)
            {
                if (sourcePlate.LabwareModels[i].Type == type)
                {
                    sourcePosition = i;
                    break;
                }
            }

            if (sourcePosition < 0)
            {
                return;
            }

            var movedLabware = sourcePlate.LabwareModels[sourcePosition];
            sourcePlate.LabwareModels[sourcePosition] = currentTarget;
            currentTarget.Position = sourcePosition;
            targetPlate.LabwareModels[targetPosition] = movedLabware;
            movedLabware.Position = targetPosition;
        }

        /// <summary>
        /// 保存工作表格
        /// </summary>
        private void SaveWorkTable()
        {
            var workTableData = registerService.DataCenter.GetWorkTableData(MatX.Model.Enums.ScriptType.SmallGlass);
            var txt = JsonHelper.SerializeObject(Plates);
            var workTableEntity = new WorkTableEntites();
            workTableEntity.WorkTableData = txt;
            workTableEntity.WorkbenchType = MatX.Model.Enums.ScriptType.SmallGlass;
            workTableEntity.Id = workTableData.Id;
            bool issuccess = registerService.DataCenter.UpdateWorkTable(workTableEntity);
            AppSession.Instance[0].PlateModels = txt.JsonToObject<ObservableCollection<AE.MatX.Model.Models.PlateModel>>();
        }

        /// <summary>
        /// 实验器皿来源侧向释放
        /// </summary>
        /// <param name="args">事件参数</param>
        private void LawareFromSideDrop(DropEventArgs args)
        {
            Border dragSource = args.DragSource as Border;
            Border dropTarget = args.DropTarget as Border;
            var labwareModel = dropTarget.DataContext as LabwareModel;
            int plateIndex = -1;
            int labwareIndex = -1;

            for (int i = 0; i < Plates.Count; i++)
            {
                var plate = Plates[i];
                labwareIndex = plate.LabwareModels.IndexOf(labwareModel);
                if (labwareIndex != -1)
                {
                    plateIndex = i;
                    break;
                }
            }
            Plates[plateIndex].LabwareModels[labwareModel.Position] = (new LabwareModel { Type = dragSource.ToolTip.ToString(), Position = labwareModel.Position });
        }
        /// <summary>
        /// 实验器皿内部工作表格释放
        /// </summary>
        /// <param name="args">事件参数</param>
        private void LawareInWorkTableDrop(DropEventArgs args)
        {
            Border dragSource = args.DragSource as Border;
            Border dropTarget = args.DropTarget as Border;
            var labwareModelSource = dragSource.DataContext as LabwareModel;
            var labwareModelTarget = dropTarget.DataContext as LabwareModel;

            int plateSourceIndex = -1;
            int labwareSourceIndex = -1;
            int plateTargetIndex = -1;
            int labwareTargetIndex = -1;
            for (int i = 0; i < Plates.Count; i++)
            {
                var plate = Plates[i];
                labwareSourceIndex = plate.LabwareModels.IndexOf(labwareModelSource);
                if (labwareSourceIndex != -1)
                {
                    plateSourceIndex = i;
                    break;
                }
            }
            Plates[plateSourceIndex].LabwareModels[labwareModelSource.Position] = (new LabwareModel { Type = "Default", Position = labwareModelSource.Position });
            for (int i = 0; i < Plates.Count; i++)
            {
                var plate = Plates[i];
                labwareTargetIndex = plate.LabwareModels.IndexOf(labwareModelTarget);
                if (labwareTargetIndex != -1)
                {
                    plateTargetIndex = i;
                    break;
                }
            }

            Plates[plateTargetIndex].LabwareModels[labwareModelTarget.Position] = (new LabwareModel { Type = labwareModelSource.Type, Position = labwareModelTarget.Position });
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

        #endregion
    }
}
