using System.Windows;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using WindowBusiness.Model;
using AE.MatX.Service.Register;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel
{
    /*****************************************************************************
    ///类名称:    WaitAreaLocationViewModel
    ///功能描述:  提供等待区域位置视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供等待区域位置视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class WaitAreaLocationViewModel : LocationBaseViewModel
    {

        /// <summary>
        /// 初始化等待区域位置视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public WaitAreaLocationViewModel(IRegisterService _registerService) : base(_registerService, Area.WaitArea, false)
        {
            ArmType = ArmType.Gripper;
        }

        #region 主要函数

        /// <summary>
        /// 设置位置
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        protected override void SetLocation(int subAreaId)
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
                        R = g.R
                    };
                    AreaLocationsSmall.Add(areaLocationModel);
                }
                var l = locations.Where(l => l.type == (int)LocationSubtype.GlassBig).FirstOrDefault();
                if (l != null)
                {
                    AreaLocationsLarge.Add(new AreaLocationModel()
                    {
                        X = l.X,
                        Y = l.Y,
                        Z = l.Z,
                        G1 = l.G1,
                        G2 = l.G2,
                        Number = l.PositionIndex,
                        R = l.R
                    });
                }
                l = locations.Where(l => l.type == (int)LocationSubtype.CarrierLittle).FirstOrDefault();
                if (l != null)
                {
                    AreaLocationsSmallRack.Add(new AreaLocationModel()
                    {
                        X = l.X,
                        Y = l.Y,
                        Z = l.Z,
                        G1 = l.G1,
                        G2 = l.G2,
                        Number = l.PositionIndex,
                        R = l.R
                    });
                }
                l = locations.Where(l => l.type == (int)LocationSubtype.CarrierBig).FirstOrDefault();
                if (l != null)
                {
                    AreaLocationsSmallRack.Add(new AreaLocationModel()
                    {
                        X = l.X,
                        Y = l.Y,
                        Z = l.Z,
                        G1 = l.G1,
                        G2 = l.G2,
                        Number = l.PositionIndex,
                        R = l.R
                    });
                }
            }
            if (AreaLocationsSmall.Count == 0)
            {
                SubAreaParameterEntity subArea = registerService.DataCenter.GetSubAreaParameter(subAreaId);
                AreaLocationsSmall.Add(new AreaLocationModel() { Number = 1 });
                AreaLocationsSmall.Add(new AreaLocationModel() { Number = subArea.RowsCount * subArea.ColumnCount });
                ArrayGlassVisible = Visibility.Visible;
                RearrayGlassVisible = Visibility.Collapsed;
                SaveGlassVisible = Visibility.Collapsed;
            }
            else
            {
                ArrayGlassVisible = Visibility.Collapsed;
                RearrayGlassVisible = Visibility.Visible;
                SaveGlassVisible = Visibility.Visible;
            }
            if (AreaLocationsLarge.Count == 0)
            {
                AreaLocationsLarge.Add(new AreaLocationModel() { Number = 1 });
            }
            if (AreaLocationsSmallRack.Count == 0)
            {
                AreaLocationsSmallRack.Add(new AreaLocationModel() { Number = 1 });
            }
            if (AreaLocationsLargeRack.Count == 0)
            {
                AreaLocationsLargeRack.Add(new AreaLocationModel() { Number = 1 });
            }
        }

        #endregion

    }
}
