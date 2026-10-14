using AE.MatX.Model.Entities.DeviceSettingEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    GripperContext
    ///功能描述:  封装夹爪上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装夹爪上下文的数据及相关操作
    /// </summary>
    public class GripperContext
    {

        /// <summary>
        /// 区域类型集合
        /// </summary>
        public List<AreaTypesEntity> AreaTypes { get; set; } = new List<AreaTypesEntity>();

        /// <summary>
        /// 子区域
        /// </summary>
        public List<SubAreasEntity> SubAreas { get; set; } = new List<SubAreasEntity>();

        /// <summary>
        /// 位置点
        /// </summary>
        public List<LocationsEntity> Locations { get; set; } = new List<LocationsEntity>();


        /// <summary>
        /// 坐标
        /// </summary>
        public List<CoordinatesEntity> Coordinates { get; set; } = new List<CoordinatesEntity>();

        /// <summary>
        /// 位置类型
        /// </summary>
        public List<LocationTypesEntity> LocationTypes { get; set; } = new List<LocationTypesEntity>();

    }
}
