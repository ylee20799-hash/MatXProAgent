using System.Windows;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Service.Register;
using AE.MatX.Common.DataCenter;
using Microsoft.Xaml.Behaviors.Core;
using System.Collections.ObjectModel;
using AE.MatX.Model.Entities.DeviceSettingEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel
{
    /*****************************************************************************
    ///类名称:    SelectBaseViewModel
    ///功能描述:  提供选择基类视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供选择基类视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class SelectBaseViewModel : LocationSetViewModel
    {

        /// <summary>
        /// 初始化选择基类视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        /// <param name="area">区域</param>
        public SelectBaseViewModel(IRegisterService _registerService, Area area) : base(_registerService)
        {
            ArmType = ArmType.Gripper;
            registerService.MainInitialize();
            SaveCommand = new DelegateCommand<object>(SaveButton);
            TransferCommand = new DelegateCommand<object>(TransferButton);
            SelectionChangedCommand = new ActionCommand(SelectionChanged);
            SubAreaData = new ObservableCollection<SubAreasEntity>(_registerService.DataCenter.GetSubAreas(area));
            LocationConfigModel.MoveZ1 = AppSession.Instance[0].CanContext.GripperZSafe;
            LocationConfigModel.MoveR1 = AppSession.Instance[0].CanContext.GripperRSafe;
            DoubleClickCallback = DoubleClick;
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
        /// 获取或设置子项区域数据
        /// </summary>
        public ObservableCollection<SubAreasEntity> SubAreaData { get; set; }
        /// <summary>
        /// 获取或设置区域位置小
        /// </summary>
        public ObservableCollection<AreaLocationModel> AreaLocationsSmall { get; set; } = new();
        /// <summary>
        /// 获取或设置区域位置大
        /// </summary>
        public ObservableCollection<AreaLocationModel> AreaLocationsLarge { get; set; } = new();
        /// <summary>
        /// 获取或设置小项
        /// </summary>
        public AreaLocationModel SmallItem { get; set; }
        /// <summary>
        /// 获取或设置大项
        /// </summary>
        public AreaLocationModel LargeItem { get; set; }
        /// <summary>
        /// 获取或设置双击点击回调
        /// </summary>
        public Action<object> DoubleClickCallback { get; set; }
        /// <summary>
        /// 获取或设置是否堆叠
        /// </summary>
        protected bool IsStacking { get; set; }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置保存命令
        /// </summary>
        public ICommand SaveCommand { get; set; }
        /// <summary>
        /// 获取或设置转运命令
        /// </summary>
        public ICommand TransferCommand { get; set; }
        /// <summary>
        /// 获取或设置选择已变更命令
        /// </summary>
        public ICommand SelectionChangedCommand { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 双击点击
        /// </summary>
        /// <param name="obj">对象</param>
        private void DoubleClick(object obj)
        {
            if (obj is AreaLocationModel areaLocationModel)
            {
                LocationConfigModel.MoveX = areaLocationModel.X;
                LocationConfigModel.MoveY = areaLocationModel.Y;
                LocationConfigModel.MoveZ2 = areaLocationModel.Z;
                LocationConfigModel.MoveG1 = areaLocationModel.G1;
                LocationConfigModel.MoveG2 = areaLocationModel.G2;
                LocationConfigModel.MoveR2 = areaLocationModel.R;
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
        /// 转运按钮
        /// </summary>
        /// <param name="obj">对象</param>
        private void TransferButton(object obj)
        {
            string typeName = obj.ToString();
            switch (typeName)
            {
                case "Small":
                    {
                        if (SmallItem is not null)
                        {
                            SmallItem.X = LocationConfigModel.MoveX;
                            SmallItem.Y = LocationConfigModel.MoveY;
                            SmallItem.Z = LocationConfigModel.MoveZ2;
                            SmallItem.G1 = LocationConfigModel.MoveG1;
                            SmallItem.G2 = LocationConfigModel.MoveG2;
                            SmallItem.R = LocationConfigModel.MoveR2;
                        }
                        break;
                    }
            }
        }

        /// <summary>
        /// 保存按钮
        /// </summary>
        /// <param name="obj">对象</param>
        private void SaveButton(object obj)
        {
            string typeName = obj.ToString();
            switch (typeName)
            {
                case "Small":
                    {
                        SaveData(LocationSubtype.GlassLittle, AreaLocationsSmall);
                        break;
                    }
            }
            MessageBox.Show("Success");
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="locationSubtype">位置子类型</param>
        /// <param name="list">列表</param>
        private void SaveData(LocationSubtype locationSubtype, ObservableCollection<AreaLocationModel> list)
        {
            LocationSubtype type = locationSubtype;
            List<SubAreaLocationInfo> locations = registerService.DataCenter.GetLocations(SubAreaText?.SubAreaId ?? 0);
            List<SubAreaLocationInfo> glass = locations.Where(l => l.type == (int)type).ToList();
            bool isInsert = false;
            foreach (var area in list)
            {
                SubAreaLocationInfo locationInfo = glass.FirstOrDefault(info => info.PositionIndex == area.Number);
                if (locationInfo is null)
                {
                    if (SubAreaText?.SubAreaId != 0)
                    {
                        registerService.DataCenter.AddLocations(type,
                            (int)area.Number, SubAreaText.SubAreaId, area.IsEnable ?? false);
                        isInsert = true;
                    }
                }
                else
                {
                    registerService.DataCenter.SetLocations(locationInfo.LocationId, area.IsEnable ?? false);
                }
            }
            if (isInsert)
            {
                glass = registerService.DataCenter.GetLocations(SubAreaText?.SubAreaId ?? 0).Where(l => l.type == (int)type).ToList();
            }
            foreach (var g in glass)
            {
                AreaLocationModel areaLocationModel = list.FirstOrDefault(a => a.Number == g.PositionIndex);
                if (areaLocationModel != null)
                {
                    CoordinatesEntity coordinatesEntity = new CoordinatesEntity();
                    coordinatesEntity.X = areaLocationModel.X;
                    coordinatesEntity.Y = areaLocationModel.Y;
                    coordinatesEntity.Z = areaLocationModel.Z;
                    coordinatesEntity.R = areaLocationModel.R;
                    coordinatesEntity.G1 = areaLocationModel.G1;
                    coordinatesEntity.G2 = areaLocationModel.G2;
                    registerService.DataCenter.SetCoordinates(g.LocationId, coordinatesEntity);
                }
            }
        }

        /// <summary>
        /// 设置位置
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        protected virtual void SetLocation(int subAreaId)
        {
            if (subAreaId > 0)
            {
                List<SubAreaLocationInfo> locations = registerService.DataCenter.GetLocations(subAreaId);
                List<SubAreaLocationInfo> glass = locations.Where(l => l.type == (int)LocationSubtype.GlassLittle).ToList();
                foreach (var g in glass)
                {
                    AreaLocationModel areaLocationModel = new AreaLocationModel()
                    {
                        X = g.X,
                        Y = g.Y,
                        Z = g.Z,
                        G1 = g.G1,
                        G2 = g.G2,
                        Number = g.PositionIndex,
                        R = g.R,
                        IsEnable = g.IsEnable,
                    };
                    AreaLocationsSmall.Add(areaLocationModel);
                }
            }
            for (int i = 0; i < 5; i++)
            {
                if (!AreaLocationsSmall.Any(a => a.Number == i + 1))
                {
                    AreaLocationsSmall.Add(new AreaLocationModel() { Number = i + 1 });
                }
            }
        }

        /// <summary>
        /// 初始化数据
        /// </summary>
        /// <param name="isInit">是否初始化</param>
        private void InitData(bool isInit = false)
        {
            AreaLocationsSmall.Clear();
            AreaLocationsLarge.Clear();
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
