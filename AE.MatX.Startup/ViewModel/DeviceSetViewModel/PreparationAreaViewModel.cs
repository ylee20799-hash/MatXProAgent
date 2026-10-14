using System.Windows;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using WindowBusiness.Model;
using AE.MatX.Service.Register;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel
{
    /*****************************************************************************
    ///类名称:    PreparationAreaViewModel
    ///功能描述:  提供准备区域视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供准备区域视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class PreparationAreaViewModel : LocationBaseViewModel
    {

        /// <summary>
        /// 初始化准备区域视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public PreparationAreaViewModel(IRegisterService _registerService) : base(_registerService, Area.PreparationArea, true)
        {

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

        #endregion

    }
}
