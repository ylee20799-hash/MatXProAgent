using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites
{
    /*****************************************************************************
    ///类名称:    LocationsEntity
    ///功能描述:  位置点
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 位置点
    /// </summary>
    [SugarTable("Locations")]
    public class LocationsEntity
    {

        /// <summary>
        /// 位置点ID
        /// </summary>
        [SugarColumn(ColumnDescription = "位置点ID", IsPrimaryKey = true, IsIdentity = true)]
        public int LocationId { get; set; }

        /// <summary>
        /// 子区域ID
        /// </summary>
        [SugarColumn(ColumnDescription = "子区域ID")]
        public int SubAreaId { get; set; }

        /// <summary>
        /// 位置类型ID
        /// </summary>
        [SugarColumn(ColumnDescription = "位置类型ID")]
        public int LocationTypeId { get; set; }

        /// <summary>
        /// 位置点索引
        /// </summary>
        [SugarColumn(ColumnDescription = "位置点索引")]
        public int PositionIndex { get; set; }
        /// <summary>
        /// 是否使能（只在旋涂/闪蒸等个别设备用到）
        /// </summary>
        [SugarColumn(ColumnDescription = "是否使能（只在旋涂/闪蒸等个别设备用到）")]
        public bool IsEnable { get; set; }

    }
}
