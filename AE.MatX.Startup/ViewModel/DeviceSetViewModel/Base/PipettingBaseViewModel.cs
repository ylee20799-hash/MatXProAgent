using System.Windows;
using AE.MatX.Model.Enums;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Service.Register;
using AE.MatX.Common.DataCenter;
using Microsoft.Xaml.Behaviors.Core;
using System.Collections.ObjectModel;
using AE.MatX.Model.Entities.DeviceSettingEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel
{
    /*****************************************************************************
    ///类名称:    PipettingBaseViewModel
    ///功能描述:  提供移液基类视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供移液基类视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class PipettingBaseViewModel : LocationSetViewModel
    {

        /// <summary>
        /// 初始化移液基类视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        /// <param name="area">区域</param>
        public PipettingBaseViewModel(IRegisterService _registerService, Area area) : base(_registerService)
        {
            PipettingConfigModel = new PipettingConfigModel();
            ArmType = ArmType.Liquid;
            SaveCommand = new DelegateCommand(SaveButton);
            SelectionChangedCommand = new ActionCommand(SelectionChanged);
            SetPipetting = new DelegateCommand<string>(SetPipettingCommand);
            MovePipetting = new DelegateCommand<string>(MovePipettingCommand);
            SubAreaData = new ObservableCollection<SubAreasEntity>(_registerService.DataCenter.GetSubAreas(area));
            LocationConfigModel.MoveZ1 = AppSession.Instance[0].CanContext.GripperZSafe;
            LocationConfigModel.MoveR1 = AppSession.Instance[0].CanContext.GripperRSafe;
            Tips.Add(0);
            InitData(true);
        }

        #region 属性

        /// <summary>
        /// 保存子项区域文本
        /// </summary>
        private SubAreasEntity _subAreaText;
        /// <summary>
        /// 获取或设置子项区域文本
        /// </summary>
        public SubAreasEntity SubAreaText
        {
            get => _subAreaText;
            set => SetProperty(ref _subAreaText, value);
        }
        /// <summary>
        /// 获取或设置移液配置模型
        /// </summary>
        public PipettingConfigModel PipettingConfigModel { get; set; }
        /// <summary>
        /// 获取或设置子项区域数据
        /// </summary>
        public ObservableCollection<SubAreasEntity> SubAreaData { get; set; }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置保存命令
        /// </summary>
        public ICommand SaveCommand { get; set; }
        /// <summary>
        /// 获取或设置选择已变更命令
        /// </summary>
        public ICommand SelectionChangedCommand { get; set; }
        /// <summary>
        /// 获取或设置设置移液
        /// </summary>
        public ICommand SetPipetting { get; set; }
        /// <summary>
        /// 获取或设置移动移液
        /// </summary>
        public ICommand MovePipetting { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 移动移液命令的执行逻辑
        /// </summary>
        /// <param name="locationType">位置类型</param>
        private void MovePipettingCommand(string locationType)
        {
            switch (locationType)
            {
                case "FirstXY":
                    var t = Task.Run(() =>
                    {
                        registerService.MoveArm(ArmType, ArmMoveLocation.X, PipettingConfigModel.FirstX, Tips);
                    });
                    registerService.MoveArm(ArmType, ArmMoveLocation.Y, PipettingConfigModel.FirstY, Tips);
                    t.Wait();
                    break;
                case "LastXY":
                    var t2 = Task.Run(() =>
                    {
                        registerService.MoveArm(ArmType, ArmMoveLocation.X, PipettingConfigModel.LastX, Tips);
                    });
                    registerService.MoveArm(ArmType, ArmMoveLocation.Y, PipettingConfigModel.LastY, Tips);
                    t2.Wait();
                    break;
                case "Z1":
                    registerService.MoveArm(ArmType, ArmMoveLocation.Z, PipettingConfigModel.Step1, Tips);
                    break;
                case "Z2":
                    if (PipettingConfigModel.Step2 is not null)
                    {
                        registerService.MoveArm(ArmType, ArmMoveLocation.Z, (float)PipettingConfigModel.Step2, Tips);
                    }
                    break;
                case "Z3":
                    if (PipettingConfigModel.Step3 is not null)
                    {
                        registerService.MoveArm(ArmType, ArmMoveLocation.Z, (float)PipettingConfigModel.Step3, Tips);
                    }
                    break;
            }
        }
        /// <summary>
        /// 设置移液命令的执行逻辑
        /// </summary>
        /// <param name="locationType">位置类型</param>
        private void SetPipettingCommand(string locationType)
        {
            switch (locationType)
            {
                case "FirstXY":
                    PipettingConfigModel.FirstX = LocationConfigModel.ActualX;
                    PipettingConfigModel.FirstY = LocationConfigModel.ActualY;
                    break;
                case "LastXY":
                    PipettingConfigModel.LastX = LocationConfigModel.ActualX;
                    PipettingConfigModel.LastY = LocationConfigModel.ActualY;
                    break;
                case "Z1":
                    PipettingConfigModel.Step1 = LocationConfigModel.ActualZ;
                    break;
                case "Z2":
                    PipettingConfigModel.Step2 = LocationConfigModel.ActualZ;
                    break;
                case "Z3":
                    PipettingConfigModel.Step3 = LocationConfigModel.ActualZ;
                    break;
            }
        }
        /// <summary>
        /// 选择已变更
        /// </summary>
        private void SelectionChanged()
        {
            InitData();
        }
        /// <summary>
        /// 保存按钮
        /// </summary>
        private void SaveButton()
        {
            if (Save())
            {
                MessageBox.Show("Success");
            }
        }
        /// <summary>
        /// 保存
        /// </summary>
        protected virtual bool Save()
        {
            PipettingCoordinateEntity coordinateEntity = new PipettingCoordinateEntity();
            coordinateEntity.X = PipettingConfigModel.FirstX;
            coordinateEntity.Y = PipettingConfigModel.FirstY;
            coordinateEntity.Z1 = PipettingConfigModel.Step1;
            coordinateEntity.Z2 = PipettingConfigModel.Step2;
            coordinateEntity.Z3 = PipettingConfigModel.Step3;
            if (SubAreaText?.SubAreaId is not null)
            {
                SubAreaParameterEntity subAreaParameter = registerService.DataCenter.GetSubAreaParameter((int)SubAreaText?.SubAreaId);
                if (subAreaParameter.ColumnCount > 1 && subAreaParameter.RowsCount > 1)
                {
                    subAreaParameter.ColumnSpacing = (float)Math.Round((PipettingConfigModel.LastX - PipettingConfigModel.FirstX) /
                                                                       (subAreaParameter.ColumnCount - 1), 2);
                    subAreaParameter.RowsSpacing = (float)Math.Round((PipettingConfigModel.LastY - PipettingConfigModel.FirstY) /
                                                                     (subAreaParameter.RowsCount - 1), 2);
                    registerService.DataCenter.SetSubAreaParameter(subAreaParameter);
                }
                registerService.DataCenter.SetPipettingLocations((int)SubAreaText?.SubAreaId, coordinateEntity);
            }
            return false;
        }
        /// <summary>
        /// 设置位置
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        protected virtual void SetLocation(int subAreaId)
        {
            if (subAreaId > 0)
            {
                SubAreaParameterEntity subAreaParameter = registerService.DataCenter.GetSubAreaParameter(subAreaId);
                PipettingCoordinateEntity pipettingCoordinateEntity = registerService.DataCenter.GetPipettingLocations(subAreaId);
                if (subAreaParameter is not null && pipettingCoordinateEntity is not null)
                {
                    PipettingConfigModel.FirstX = pipettingCoordinateEntity.X;
                    PipettingConfigModel.FirstY = pipettingCoordinateEntity.Y;
                    PipettingConfigModel.Step1 = pipettingCoordinateEntity.Z1;
                    PipettingConfigModel.Step2 = pipettingCoordinateEntity.Z2;
                    PipettingConfigModel.Step3 = pipettingCoordinateEntity.Z3;
                    subAreaParameter.GetXYFromPoint(subAreaParameter.ColumnCount * subAreaParameter.RowsCount, out float xOffset, out float yOffset);
                    PipettingConfigModel.LastX = (float)Math.Round((pipettingCoordinateEntity.X + xOffset), 2);
                    PipettingConfigModel.LastY = (float)Math.Round((pipettingCoordinateEntity.Y + yOffset), 2);
                }
            }
        }
        /// <summary>
        /// 初始化数据
        /// </summary>
        /// <param name="isInit">是否初始化</param>
        private void InitData(bool isInit = false)
        {
            int subAreaId = SubAreaText?.SubAreaId ?? 0;
            if (isInit)
            {
                subAreaId = SubAreaData.FirstOrDefault()?.SubAreaId ?? 0;
            }
            SetLocation(subAreaId);
        }

        #endregion

    }
}
