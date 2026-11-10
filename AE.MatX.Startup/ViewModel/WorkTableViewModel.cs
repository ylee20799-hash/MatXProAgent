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
                // The 3D worktable is optional. Load its large STL only when the user
                // first requests 3D so a model import failure does not block 2D startup.
                if (!Is3DMode && !_environmentInitialized && !Initialize_Environment())
                {
                    return;
                }

                Is3DMode = !Is3DMode;

            });
            basePath = Path.Combine(AppContext.BaseDirectory, "3D_Models");
            Model = new Model3DGroup();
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
        /// 保存几何模型
        /// </summary>
        Model3D geom = null;
        /// <summary>
        /// 保存关节
        /// </summary>
        List<Joint> joints = new();
        private bool _environmentInitialized;

        /// <summary>
        /// 保存切换关节
        /// </summary>
        bool switchingJoint = false;
        /// <summary>
        /// 保存是否动画播放
        /// </summary>
        bool isAnimating = false;

        /// <summary>
        /// 保存原有颜色
        /// </summary>
        Color oldColor = Colors.White;
        /// <summary>
        /// 保存原有选中模型
        /// </summary>
        GeometryModel3D oldSelectedModel = null;
        /// <summary>
        /// 保存基类路径
        /// </summary>
        string basePath = "";
        /// <summary>
        /// 保存可视化
        /// </summary>
        ModelVisual3D visual;
        /// <summary>
        /// 保存采样距离
        /// </summary>
        double SamplingDistance = 0.15;
        /// <summary>
        /// 保存距离阈值
        /// </summary>
        double DistanceThreshold = 20;

        /// <summary>
        /// 保存系数1
        /// </summary>
        Transform3DGroup F1;
        /// <summary>
        /// 保存系数2
        /// </summary>
        Transform3DGroup F2;
        /// <summary>
        /// 保存系数3
        /// </summary>
        Transform3DGroup F3;
        /// <summary>
        /// 保存系数4
        /// </summary>
        Transform3DGroup F4;
        /// <summary>
        /// 保存半径
        /// </summary>
        RotateTransform3D R;
        /// <summary>
        /// 保存对象
        /// </summary>
        TranslateTransform3D T;

        //���� stl �ļ���Ŀ¼
        /// <summary>
        /// 保存模型路径1
        /// </summary>
        private const string MODEL_PATH1 = "WorkTable2.stl";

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

        #region 3D

        /// <summary>
        /// 初始化环境
        /// </summary>
        private bool Initialize_Environment()
        {
            string fullName = Path.Combine(basePath, MODEL_PATH1);
            try
            {
                ModelImporter import = new ModelImporter();
                Model3DGroup link = import.Load(fullName);
                if (link.Children.Count == 0 || link.Children[0] is not GeometryModel3D geometry)
                {
                    throw new InvalidDataException("STL 文件中没有可显示的三角网格。");
                }

                var materialGroup = new MaterialGroup();
                Color cableColor = Colors.Gray;
                EmissiveMaterial emissMat = new EmissiveMaterial(new SolidColorBrush(Colors.White));
                DiffuseMaterial diffMat = new DiffuseMaterial(new SolidColorBrush(Colors.White));
                SpecularMaterial specMat = new SpecularMaterial(new SolidColorBrush(Colors.White), 200);
                materialGroup.Children.Add(emissMat);
                materialGroup.Children.Add(diffMat);
                materialGroup.Children.Add(specMat);
                geometry.Material = materialGroup;
                geometry.BackMaterial = materialGroup;

                var loadedJoints = new List<Joint> { new Joint(link) };
                var loadedModel = new Model3DGroup();
                loadedModel.Children.Add(link);
                changeModelColor(loadedJoints[0], cableColor);

                R = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), 90), new Point3D(0, 0, 0));
                loadedJoints[0].model.Transform = R;
                joints = loadedJoints;
                Model = loadedModel;
                _environmentInitialized = true;
                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show(
                    $"3D 工作台模型加载失败，2D 工作台仍可使用。\n\n文件：{fullName}\n异常：{e.GetType().Name}\n{e.Message}",
                    "3D 模型加载失败",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }
        }
        /// <summary>
        /// 变更模型颜色
        /// </summary>
        /// <param name="pJoint">参数关节</param>
        /// <param name="newColor">新建颜色</param>
        private Color changeModelColor(Joint pJoint, Color newColor)
        {
            Model3DGroup models = ((Model3DGroup)pJoint.model);
            return changeModelColor(models.Children[0] as GeometryModel3D, newColor);
        }

        /// <summary>
        /// 变更模型颜色
        /// </summary>
        /// <param name="pModel">参数模型</param>
        /// <param name="newColor">新建颜色</param>
        private Color changeModelColor(GeometryModel3D pModel, Color newColor)
        {
            if (pModel == null)
                return oldColor;
            Color previousColor = Colors.Black;
            MaterialGroup mg = (MaterialGroup)pModel.Material;
            if (mg.Children.Count > 0)
            {
                try
                {
                    previousColor = ((EmissiveMaterial)mg.Children[0]).Color;
                    ((EmissiveMaterial)mg.Children[0]).Color = newColor;
                    ((DiffuseMaterial)mg.Children[1]).Color = newColor;
                }
                catch (Exception exc)
                {
                    previousColor = oldColor;
                }
            }
            return previousColor;
        }

        #endregion
        #endregion

        #region 辅助函数


        #endregion
    }
}
