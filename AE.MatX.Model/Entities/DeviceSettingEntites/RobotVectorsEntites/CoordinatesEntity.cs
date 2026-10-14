using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites
{
    /*****************************************************************************
    ///类名称:    CoordinatesEntity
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
    [SugarTable("Coordinates")]
    public class CoordinatesEntity
    {

        /// <summary>
        /// 坐标点ID
        /// </summary>
        [SugarColumn(ColumnDescription = "坐标点ID", IsPrimaryKey = true, IsIdentity = true)]
        public int CoordinateId { get; set; }

        /// <summary>
        /// 位置点ID
        /// </summary>
        [SugarColumn(ColumnDescription = "位置点ID")]
        public int LocationId { get; set; }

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
        /// Z坐标
        /// </summary>
        [SugarColumn(ColumnDescription = "Z坐标")]
        public float Z { get; set; }

        /// <summary>
        /// R坐标
        /// </summary>
        [SugarColumn(ColumnDescription = "R坐标")]
        public float R { get; set; }

        /// <summary>
        /// G坐标
        /// </summary>
        [SugarColumn(ColumnDescription = "G坐标")]
        public float G1 { get; set; }

        /// <summary>
        /// G坐标
        /// </summary>
        [SugarColumn(ColumnDescription = "G坐标")]
        public float G2 { get; set; }
    }
}
