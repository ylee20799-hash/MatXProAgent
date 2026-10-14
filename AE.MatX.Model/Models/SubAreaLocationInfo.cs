using SqlSugar;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    SubAreaLocationInfo
    ///功能描述:  封装子项区域位置信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装子项区域位置信息的数据及相关操作
    /// </summary>
    public class SubAreaLocationInfo : CoordinatesEntity
    {
        /// <summary>
        /// 获取或设置类型
        /// </summary>
        public int type { get; set; }
        /// <summary>
        /// 子区域ID
        /// </summary>
        [SugarColumn(ColumnDescription = "子区域ID")]
        public int SubAreaId { get; set; }

        /// <summary>
        /// 位置点索引
        /// </summary>
        [SugarColumn(ColumnDescription = "位置点索引")]
        public int PositionIndex { get; set; }
        /// <summary>
        /// 获取或设置是否启用
        /// </summary>
        public bool IsEnable { get; set; }
    }
}
