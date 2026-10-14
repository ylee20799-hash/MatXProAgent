using AE.MatX.Model.Entities.DeviceSettingEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;

namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    LiquidContext
    ///功能描述:  封装液体上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装液体上下文的数据及相关操作
    /// </summary>
    public class LiquidContext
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
        /// 子区域参数
        /// </summary>
        public List<SubAreaParameterEntity> SubAreaParameters { get; set; } = new List<SubAreaParameterEntity>();

        /// <summary>
        /// 坐标
        /// </summary>
        public List<PipettingCoordinateEntity> Coordinates { get; set; } = new List<PipettingCoordinateEntity>();

    }
}
