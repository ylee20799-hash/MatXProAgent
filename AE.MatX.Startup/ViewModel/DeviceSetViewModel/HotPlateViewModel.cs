using System.Windows;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using WindowBusiness.Model;
using AE.MatX.Service.Register;
using System.Collections.ObjectModel;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel
{
    /*****************************************************************************
    ///类名称:    HotPlateViewModel
    ///功能描述:  提供加热孔板视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供加热孔板视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class HotPlateViewModel : LocationBaseViewModel
    {

        /// <summary>
        /// 初始化加热孔板视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public HotPlateViewModel(IRegisterService _registerService) : base(_registerService, Area.HeatStage, false)
        {

        }

        #region 属性

        /// <summary>
        /// 计算间距
        /// </summary>
        /// <param name="subAreaParameter">子项区域参数</param>
        /// <param name="first">首项</param>
        /// <param name="end">结束</param>
        protected override SubAreaParameterEntity CalculationSpacing(SubAreaParameterEntity subAreaParameter, AreaLocationModel first, AreaLocationModel end)
        {
            var endX = end.X;
            if (end.X > first.X)
            {
                endX -= 9.9f;
            }
            else
            {
                endX += 9.9f;
            }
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
        /// 数组数据
        /// </summary>
        /// <param name="list">列表</param>
        protected override bool ArrayData(ObservableCollection<AreaLocationModel> list)
        {
            SubAreaParameterEntity subAreaParameter = registerService.DataCenter.GetSubAreaParameter(SubAreaText?.SubAreaId ?? 0);
            if (subAreaParameter != null)
            {
                if (list.Count == 2)
                {
                    AreaLocationModel first = list[0];
                    AreaLocationModel end = list[list.Count - 1];

                    // 1. 初始化间距参数（假设此方法会计算并填充 subAreaParameter 的 Spacing 字段）
                    CalculationSpacing(subAreaParameter, first, end);

                    int num;
                    if (IsStacking)
                    {
                        num = subAreaParameter.LayersCount;
                    }
                    else
                    {
                        // 这里的 ColumnCount 应该是单排的列数
                        num = subAreaParameter.ColumnCount * subAreaParameter.RowsCount;
                    }

                    list.Clear();

                    // 2. 确定每一排的列数 (按照你的示例 1,3,5,7 那么列数就是 4)
                    int columnsPerRow = subAreaParameter.ColumnCount;
                    float colSpacing = subAreaParameter.ColumnSpacing;
                    float rowSpacing = subAreaParameter.RowsSpacing;

                    for (int i = 0; i < num; i++)
                    {
                        // 处理第一个点
                        if (i == 0)
                        {
                            list.Add(first);
                            continue;
                        }
                        // 处理最后一个点
                        if (i == num - 1)
                        {
                            list.Add(end);
                            continue;
                        }

                        // --- 核心坐标偏移算法 ---

                        // 计算逻辑列索引 (1和2同列, 3和4同列...)
                        // i=0,1 -> col 0; i=2,3 -> col 1; i=4,5 -> col 2...
                        int logicalCol = (i / 2) % columnsPerRow;

                        // 计算逻辑行索引
                        // (i % 2) 决定是在当前两行组的“第一排”还是“第二排”
                        // (i / (columnsPerRow * 2)) * 2 决定当前处于第几个“两行组”
                        int logicalRow = (i % 2) + 2 * (i / (columnsPerRow * 2));

                        // 计算最终偏移量
                        float xOffset = logicalCol * colSpacing;
                        float yOffset = logicalRow * rowSpacing;

                        AreaLocationModel areaLocationModel = new AreaLocationModel()
                        {
                            G1 = first.G1,
                            G2 = first.G2,
                            Number = i + 1,
                            Z = first.Z,
                            R = first.R,
                            // 根据起点坐标加上计算出的偏移
                            X = (float)Math.Round(first.X + xOffset, 2),
                            Y = (float)Math.Round(first.Y + yOffset, 2)
                        };

                        list.Add(areaLocationModel);
                    }
                    return true;
                }
            }
            return false;
        }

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
                glass = locations.Where(l => l.type == (int)LocationSubtype.GlassBig).ToList();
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
                    AreaLocationsLarge.Add(areaLocationModel);
                }
            }
            SubAreaParameterEntity subAreaParameter = registerService.DataCenter.GetSubAreaParameter(subAreaId);
            if (AreaLocationsSmall.Count == 0)
            {
                AreaLocationsSmall.Add(new AreaLocationModel() { Number = 1 });
                AreaLocationsSmall.Add(new AreaLocationModel() { Number = subAreaParameter.ColumnCount * subAreaParameter.RowsCount });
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
                AreaLocationsLarge.Add(new AreaLocationModel() { Number = 2 });
            }
            ArrayGlassBigVisible = Visibility.Collapsed;
            RearrayGlassBigVisible = Visibility.Collapsed;
            SaveGlassBigVisible = Visibility.Visible;
        }

        #endregion

    }
}
