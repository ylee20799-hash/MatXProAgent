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
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel
{
    /*****************************************************************************
    ///类名称:    LocationBaseViewModel
    ///功能描述:  提供位置基类视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供位置基类视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class LocationBaseViewModel : LocationSetViewModel
    {

        /// <summary>
        /// 初始化位置基类视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        /// <param name="area">区域</param>
        /// <param name="isStacking">是否堆叠</param>
        public LocationBaseViewModel(IRegisterService _registerService, Area area, bool isStacking) : base(_registerService)
        {
            ArmType = ArmType.Gripper;
            ArrayCommand = new DelegateCommand<object>(ArrayButton);
            RearrayCommand = new DelegateCommand<object>(RearrayButton);
            SaveCommand = new DelegateCommand<object>(SaveButton);
            TransferCommand = new DelegateCommand<object>(TransferButton);
            SelectionChangedCommand = new ActionCommand(SelectionChanged);
            SubAreaData = new ObservableCollection<SubAreasEntity>(_registerService.DataCenter.GetSubAreas(area));
            LocationConfigModel.MoveZ1 = AppSession.Instance[0].CanContext.GripperZSafe;
            LocationConfigModel.MoveR1 = AppSession.Instance[0].CanContext.GripperRSafe;
            IsStacking = isStacking;
            DoubleClickCallback = DoubleClick;
            InitData(true);
        }

        #region 属性

        /// <summary>
        /// 保存数组可见状态
        /// </summary>
        private Visibility _arrayVisible;
        /// <summary>
        /// 获取或设置数组可见状态
        /// </summary>
        public Visibility ArrayVisible
        {
            get => _arrayVisible;
            set => SetProperty(ref _arrayVisible, value);
        }

        /// <summary>
        /// 保存重新排列可见状态
        /// </summary>
        private Visibility _rearrayVisible = Visibility.Collapsed;
        /// <summary>
        /// 获取或设置重新排列可见状态
        /// </summary>
        public Visibility RearrayVisible
        {
            get => _rearrayVisible;
            set => SetProperty(ref _rearrayVisible, value);
        }

        /// <summary>
        /// 保存保存可见状态
        /// </summary>
        private Visibility _saveVisible;
        /// <summary>
        /// 获取或设置保存可见状态
        /// </summary>
        public Visibility SaveVisible
        {
            get => _saveVisible;
            set => SetProperty(ref _saveVisible, value);
        }

        /// <summary>
        /// 保存转运可见状态
        /// </summary>
        private Visibility _transferVisible;
        /// <summary>
        /// 获取或设置转运可见状态
        /// </summary>
        public Visibility TransferVisible
        {
            get => _transferVisible;
            set => SetProperty(ref _transferVisible, value);
        }

        /// <summary>
        /// 保存数组玻璃大端可见状态
        /// </summary>
        private Visibility _arrayGlassBigVisible;
        /// <summary>
        /// 获取或设置数组玻璃大端可见状态
        /// </summary>
        public Visibility ArrayGlassBigVisible
        {
            get => _arrayGlassBigVisible;
            set => SetProperty(ref _arrayGlassBigVisible, value);
        }

        /// <summary>
        /// 保存重新排列玻璃大端可见状态
        /// </summary>
        private Visibility _rearrayGlassBigVisible = Visibility.Collapsed;
        /// <summary>
        /// 获取或设置重新排列玻璃大端可见状态
        /// </summary>
        public Visibility RearrayGlassBigVisible
        {
            get => _rearrayGlassBigVisible;
            set => SetProperty(ref _rearrayGlassBigVisible, value);
        }

        /// <summary>
        /// 保存保存玻璃大端可见状态
        /// </summary>
        private Visibility _saveGlassBigVisible;
        /// <summary>
        /// 获取或设置保存玻璃大端可见状态
        /// </summary>
        public Visibility SaveGlassBigVisible
        {
            get => _saveGlassBigVisible;
            set => SetProperty(ref _saveGlassBigVisible, value);
        }

        /// <summary>
        /// 保存转运玻璃大端可见状态
        /// </summary>
        private Visibility _transferGlassBigVisible;
        /// <summary>
        /// 获取或设置转运玻璃大端可见状态
        /// </summary>
        public Visibility TransferGlassBigVisible
        {
            get => _transferGlassBigVisible;
            set => SetProperty(ref _transferGlassBigVisible, value);
        }
        /// <summary>
        /// 保存数组玻璃可见状态
        /// </summary>
        private Visibility _arrayGlassVisible;
        /// <summary>
        /// 获取或设置数组玻璃可见状态
        /// </summary>
        public Visibility ArrayGlassVisible
        {
            get => _arrayGlassVisible;
            set => SetProperty(ref _arrayGlassVisible, value);
        }

        /// <summary>
        /// 保存重新排列玻璃可见状态
        /// </summary>
        private Visibility _rearrayGlassVisible = Visibility.Collapsed;
        /// <summary>
        /// 获取或设置重新排列玻璃可见状态
        /// </summary>
        public Visibility RearrayGlassVisible
        {
            get => _rearrayGlassVisible;
            set => SetProperty(ref _rearrayGlassVisible, value);
        }

        /// <summary>
        /// 保存保存玻璃可见状态
        /// </summary>
        private Visibility _saveGlassVisible;
        /// <summary>
        /// 获取或设置保存玻璃可见状态
        /// </summary>
        public Visibility SaveGlassVisible
        {
            get => _saveGlassVisible;
            set => SetProperty(ref _saveGlassVisible, value);
        }

        /// <summary>
        /// 保存转运玻璃可见状态
        /// </summary>
        private Visibility _transferGlassVisible;
        /// <summary>
        /// 获取或设置转运玻璃可见状态
        /// </summary>
        public Visibility TransferGlassVisible
        {
            get => _transferGlassVisible;
            set => SetProperty(ref _transferGlassVisible, value);
        }

        /// <summary>
        /// 保存数组大可见状态
        /// </summary>
        private Visibility _arrayLargeVisible;
        /// <summary>
        /// 获取或设置数组大可见状态
        /// </summary>
        public Visibility ArrayLargeVisible
        {
            get => _arrayLargeVisible;
            set => SetProperty(ref _arrayLargeVisible, value);
        }

        /// <summary>
        /// 保存重新排列大可见状态
        /// </summary>
        private Visibility _rearrayLargeVisible = Visibility.Collapsed;
        /// <summary>
        /// 获取或设置重新排列大可见状态
        /// </summary>
        public Visibility RearrayLargeVisible
        {
            get => _rearrayLargeVisible;
            set => SetProperty(ref _rearrayLargeVisible, value);
        }

        /// <summary>
        /// 保存保存大可见状态
        /// </summary>
        private Visibility _saveLargeVisible;
        /// <summary>
        /// 获取或设置保存大可见状态
        /// </summary>
        public Visibility SaveLargeVisible
        {
            get => _saveLargeVisible;
            set => SetProperty(ref _saveLargeVisible, value);
        }

        /// <summary>
        /// 保存转运大可见状态
        /// </summary>
        private Visibility _transferLargeVisible;
        /// <summary>
        /// 获取或设置转运大可见状态
        /// </summary>
        public Visibility TransferLargeVisible
        {
            get => _transferLargeVisible;
            set => SetProperty(ref _transferLargeVisible, value);
        }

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
        /// 获取或设置是否堆叠
        /// </summary>
        protected bool IsStacking { get; set; }
        /// <summary>
        /// 获取或设置小项
        /// </summary>
        public AreaLocationModel SmallItem { get; set; }
        /// <summary>
        /// 获取或设置大项
        /// </summary>
        public AreaLocationModel LargeItem { get; set; }
        /// <summary>
        /// 获取或设置小吸头架项
        /// </summary>
        public AreaLocationModel SmallRackItem { get; set; }
        /// <summary>
        /// 获取或设置大吸头架项
        /// </summary>
        public AreaLocationModel LargeRackItem { get; set; }
        /// <summary>
        /// 获取或设置双击点击回调
        /// </summary>
        public Action<object> DoubleClickCallback { get; set; }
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
        /// 获取或设置区域位置小吸头架
        /// </summary>
        public ObservableCollection<AreaLocationModel> AreaLocationsSmallRack { get; set; } = new();
        /// <summary>
        /// 获取或设置区域位置大吸头架
        /// </summary>
        public ObservableCollection<AreaLocationModel> AreaLocationsLargeRack { get; set; } = new();

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置数组命令
        /// </summary>
        public ICommand ArrayCommand { get; set; }
        /// <summary>
        /// 获取或设置重新排列命令
        /// </summary>
        public ICommand RearrayCommand { get; set; }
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
                case "Large":
                    {
                        if (LargeItem is not null)
                        {
                            LargeItem.X = LocationConfigModel.MoveX;
                            LargeItem.Y = LocationConfigModel.MoveY;
                            LargeItem.Z = LocationConfigModel.MoveZ2;
                            LargeItem.G1 = LocationConfigModel.MoveG1;
                            LargeItem.G2 = LocationConfigModel.MoveG2;
                            LargeItem.R = LocationConfigModel.MoveR2;
                        }
                        break;
                    }
                case "SmallRack":
                    {
                        if (SmallRackItem is not null)
                        {
                            SmallRackItem.X = LocationConfigModel.MoveX;
                            SmallRackItem.Y = LocationConfigModel.MoveY;
                            SmallRackItem.Z = LocationConfigModel.MoveZ2;
                            SmallRackItem.G1 = LocationConfigModel.MoveG1;
                            SmallRackItem.G2 = LocationConfigModel.MoveG2;
                            SmallRackItem.R = LocationConfigModel.MoveR2;
                        }
                        break;
                    }
                case "LargeRack":
                    {
                        if (LargeRackItem is not null)
                        {
                            LargeRackItem.X = LocationConfigModel.MoveX;
                            LargeRackItem.Y = LocationConfigModel.MoveY;
                            LargeRackItem.Z = LocationConfigModel.MoveZ2;
                            LargeRackItem.G1 = LocationConfigModel.MoveG1;
                            LargeRackItem.G2 = LocationConfigModel.MoveG2;
                            LargeRackItem.R = LocationConfigModel.MoveR2;
                        }
                        break;
                    }
            }
        }

        /// <summary>
        /// 重新排列按钮
        /// </summary>
        /// <param name="obj">对象</param>
        private void RearrayButton(object obj)
        {
            string typeName = obj.ToString();
            switch (typeName)
            {
                case "Small":
                    {
                        ReArrayData(AreaLocationsSmall);
                        ArrayGlassVisible = Visibility.Visible;
                        RearrayGlassVisible = Visibility.Collapsed;
                        SaveGlassVisible = Visibility.Collapsed;
                        break;
                    }
                case "Large":
                    {
                        ReArrayData(AreaLocationsLarge);
                        ArrayGlassBigVisible = Visibility.Visible;
                        RearrayGlassBigVisible = Visibility.Collapsed;
                        SaveGlassBigVisible = Visibility.Collapsed;
                        break;
                    }
                case "SmallRack":
                    {
                        ReArrayData(AreaLocationsSmallRack);
                        ArrayVisible = Visibility.Visible;
                        RearrayVisible = Visibility.Collapsed;
                        SaveVisible = Visibility.Collapsed;
                        break;
                    }
                case "LargeRack":
                    {
                        ReArrayData(AreaLocationsLargeRack);
                        ArrayLargeVisible = Visibility.Visible;
                        RearrayLargeVisible = Visibility.Collapsed;
                        SaveLargeVisible = Visibility.Collapsed;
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
            string str = obj.ToString();
            string[] strings = str.Split(',');
            string typeName = strings[0];
            bool isArray = false;
            if (strings.Length > 1)
            {
                bool.TryParse(strings[1], out isArray);
            }
            switch (typeName)
            {
                case "Small":
                    {
                        if (isArray)
                        {
                            SaveDataArray(LocationSubtype.GlassLittle, AreaLocationsSmall);
                        }
                        else
                        {
                            SaveData(LocationSubtype.GlassLittle, AreaLocationsSmall);
                        }
                        break;
                    }
                case "Large":
                    {
                        if (isArray)
                        {
                            SaveDataArray(LocationSubtype.GlassBig, AreaLocationsLarge);
                        }
                        else
                        {
                            SaveData(LocationSubtype.GlassBig, AreaLocationsLarge);
                        }
                        break;
                    }
                case "SmallRack":
                    {
                        if (isArray)
                        {
                            SaveDataArray(LocationSubtype.CarrierLittle, AreaLocationsSmallRack);
                        }
                        else
                        {
                            SaveData(LocationSubtype.CarrierLittle, AreaLocationsSmallRack);
                        }
                        break;
                    }
                case "LargeRack":
                    {
                        if (isArray)
                        {
                            SaveDataArray(LocationSubtype.CarrierBig, AreaLocationsLargeRack);
                        }
                        else
                        {
                            SaveData(LocationSubtype.CarrierBig, AreaLocationsLargeRack);
                        }
                        break;
                    }

            }
            MessageBox.Show("Success");
        }

        /// <summary>
        /// 数组按钮
        /// </summary>
        /// <param name="obj">对象</param>
        private void ArrayButton(object obj)
        {
            string typeName = obj.ToString();
            switch (typeName)
            {
                case "Small":
                    {
                        if (ArrayData(AreaLocationsSmall))
                        {
                            ArrayGlassVisible = Visibility.Collapsed;
                            RearrayGlassVisible = Visibility.Visible;
                            SaveGlassVisible = Visibility.Visible;
                        }
                        break;
                    }
                case "Large":
                    {
                        if (ArrayData(AreaLocationsLarge))
                        {
                            ArrayGlassBigVisible = Visibility.Collapsed;
                            RearrayGlassBigVisible = Visibility.Visible;
                            SaveGlassBigVisible = Visibility.Visible;
                        }
                        break;
                    }
                case "SmallRack":
                    {
                        if (ArrayData(AreaLocationsSmallRack))
                        {
                            ArrayVisible = Visibility.Collapsed;
                            RearrayVisible = Visibility.Visible;
                            SaveVisible = Visibility.Visible;
                        }
                        break;
                    }
                case "LargeRack":
                    {
                        if (ArrayData(AreaLocationsLargeRack))
                        {
                            ArrayLargeVisible = Visibility.Collapsed;
                            RearrayLargeVisible = Visibility.Visible;
                            SaveLargeVisible = Visibility.Visible;
                        }
                        break;
                    }
            }
        }

        /// <summary>
        /// 重新数组数据
        /// </summary>
        /// <param name="list">列表</param>
        private void ReArrayData(ObservableCollection<AreaLocationModel> list)
        {
            if (list.Count >= 2)
            {
                AreaLocationModel first = list[0];
                AreaLocationModel end = list[list.Count - 1];
                list.Clear();
                list.Add(first);
                list.Add(end);
            }
            else
            {
                SubAreaParameterEntity subArea = registerService.DataCenter.GetSubAreaParameter(SubAreaText?.SubAreaId ?? 0);
                list.Clear();
                list.Add(new AreaLocationModel() { Number = 1 });
                list.Add(new AreaLocationModel() { Number = subArea.LayersCount });
            }

        }

        /// <summary>
        /// 数组数据
        /// </summary>
        /// <param name="list">列表</param>
        protected virtual bool ArrayData(ObservableCollection<AreaLocationModel> list)
        {
            SubAreaParameterEntity subAreaParameter = registerService.DataCenter.GetSubAreaParameter(SubAreaText?.SubAreaId ?? 0);
            if (subAreaParameter != null)
            {
                if (list.Count == 2)
                {
                    AreaLocationModel first = list[0];
                    AreaLocationModel end = list[list.Count - 1];
                    CalculationSpacing(subAreaParameter, first, end);
                    int num;
                    if (IsStacking)
                    {
                        num = subAreaParameter.LayersCount;
                    }
                    else
                    {
                        num = subAreaParameter.ColumnCount * subAreaParameter.RowsCount;
                    }
                    list.Clear();
                    for (int i = 0; i < num; i++)
                    {
                        if (i == 0)
                        {
                            list.Add(first);
                        }
                        else if (i == num - 1)
                        {
                            list.Add(end);
                        }
                        else
                        {
                            AreaLocationModel areaLocationModel = new AreaLocationModel()
                            {
                                G1 = first.G1,
                                G2 = first.G2,
                                Number = i + 1,
                                X = first.X,
                                Y = first.Y,
                                Z = first.Z,
                                R = first.R
                            };
                            if (IsStacking)
                            {
                                subAreaParameter.GetZFromPoint(i + 1, out float zOffset);
                                areaLocationModel.Z = (float)Math.Round(first.Z + zOffset, 2);
                            }
                            else
                            {
                                subAreaParameter.GetXYFromPoint(i + 1, out float xOffset, out float yOffset);
                                areaLocationModel.X = (float)Math.Round(first.X + xOffset, 2);
                                areaLocationModel.Y = (float)Math.Round(first.Y + yOffset, 2);
                            }
                            list.Add(areaLocationModel);
                        }
                    }
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 计算间距
        /// </summary>
        /// <param name="subAreaParameter">子项区域参数</param>
        /// <param name="first">首项</param>
        /// <param name="end">结束</param>
        protected virtual SubAreaParameterEntity CalculationSpacing(SubAreaParameterEntity subAreaParameter, AreaLocationModel first, AreaLocationModel end)
        {
            if (IsStacking)
            {
                subAreaParameter.LayerSpacing = (float)Math.Round(Math.Abs(end.Z - first.Z) / (subAreaParameter.LayersCount - 1), 2);
            }
            else
            {
                var columnSpacing = (float)Math.Round((end.X - first.X) / (subAreaParameter.ColumnCount - 1), 2);
                var rowSpacing = (float)Math.Round((end.Y - first.Y) / (subAreaParameter.RowsCount - 1), 2);
                subAreaParameter.ColumnSpacing = columnSpacing;
                subAreaParameter.RowsSpacing = rowSpacing;
            }
            return subAreaParameter;
        }

        /// <summary>
        /// 保存数据数组
        /// </summary>
        /// <param name="locationSubtype">位置子类型</param>
        /// <param name="list">列表</param>
        private void SaveDataArray(LocationSubtype locationSubtype, ObservableCollection<AreaLocationModel> list)
        {
            SubAreaParameterEntity subAreaParameter = registerService.DataCenter.GetSubAreaParameter(SubAreaText?.SubAreaId ?? 0);
            int num = subAreaParameter.LayersCount;
            if (!IsStacking)
            {
                num = subAreaParameter.ColumnCount * subAreaParameter.RowsCount;
            }
            if (list.Count == num)
            {
                SaveData(locationSubtype, list);
                AreaLocationModel first = list[0];
                AreaLocationModel end = list[list.Count - 1];
                CalculationSpacing(subAreaParameter, first, end);
                registerService.DataCenter.SetSubAreaParameter(subAreaParameter);
            }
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
                if (!glass.Any(info => info.PositionIndex == area.Number))
                {
                    if (SubAreaText?.SubAreaId != 0)
                    {
                        registerService.DataCenter.AddLocations(type,
                            (int)area.Number, SubAreaText.SubAreaId);
                        isInsert = true;
                    }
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
                List<SubAreaLocationInfo> glass = locations.Where(l => l.type == (int)LocationSubtype.CarrierLittle).ToList();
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
                        R = g.R
                    };
                    AreaLocationsSmallRack.Add(areaLocationModel);
                }
                glass = locations.Where(l => l.type == (int)LocationSubtype.CarrierBig).ToList();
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
                        R = g.R
                    };
                    AreaLocationsLargeRack.Add(areaLocationModel);
                }
            }
            SubAreaParameterEntity subAreaParameter = registerService.DataCenter.GetSubAreaParameter(subAreaId);
            if (AreaLocationsSmallRack.Count == 0)
            {
                AreaLocationsSmallRack.Add(new AreaLocationModel() { Number = 1 });
                AreaLocationsSmallRack.Add(new AreaLocationModel() { Number = subAreaParameter.LayersCount });
                ArrayVisible = Visibility.Visible;
                RearrayVisible = Visibility.Collapsed;
                SaveVisible = Visibility.Collapsed;
            }
            else
            {
                ArrayVisible = Visibility.Collapsed;
                RearrayVisible = Visibility.Visible;
                SaveVisible = Visibility.Visible;
            }
            if (AreaLocationsLargeRack.Count == 0)
            {
                AreaLocationsLargeRack.Add(new AreaLocationModel() { Number = 1 });
                AreaLocationsLargeRack.Add(new AreaLocationModel() { Number = subAreaParameter.LayersCount });
                ArrayLargeVisible = Visibility.Visible;
                RearrayLargeVisible = Visibility.Collapsed;
                SaveLargeVisible = Visibility.Collapsed;
            }
            else
            {
                ArrayLargeVisible = Visibility.Collapsed;
                RearrayLargeVisible = Visibility.Visible;
                SaveLargeVisible = Visibility.Visible;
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
            AreaLocationsSmallRack.Clear();
            AreaLocationsLargeRack.Clear();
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
