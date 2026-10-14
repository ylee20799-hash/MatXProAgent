using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors
{
    /*****************************************************************************
    ///类名称:    PipettingCoordinateEntity
    ///功能描述:  坐标表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 坐标表
    /// </summary>
    [SugarTable("PipettingCoordinate")]
    public class PipettingCoordinateEntity
    {

        /// <summary>
        /// 坐标点ID
        /// </summary>
        [SugarColumn(ColumnDescription = "坐标点ID", IsPrimaryKey = true, IsIdentity = true)]
        public int CoordinateId { get; set; }
        /// <summary>
        /// 子区域ID
        /// </summary>
        [SugarColumn(ColumnDescription = "子区域ID")]
        public int SubAreaId { get; set; }

        /// <summary>
        /// X坐标
        /// </summary>
        [SugarColumn(ColumnDescription = "X坐标")]
        public float X { get; set; }

        /// <summary>
        /// Y坐标
        /// </summary>
        [SugarColumn(ColumnDescription = "Y坐标")]
        public float Y { get; set; }

        /// <summary>
        /// Z1 运动位置1
        /// </summary>
        [SugarColumn(ColumnDescription = "Z1 运动位置1")]
        public float Z1 { get; set; }

        /// <summary>
        ///Z2 运动位置2
        /// </summary>
        [SugarColumn(ColumnDescription = "Z2 运动位置2", IsNullable = true)]
        public float? Z2 { get; set; }

        /// <summary>
        /// Z3 运动位置3
        /// </summary>
        [SugarColumn(ColumnDescription = "Z3 运动位置3", IsNullable = true)]
        public float? Z3 { get; set; }
    }
}
