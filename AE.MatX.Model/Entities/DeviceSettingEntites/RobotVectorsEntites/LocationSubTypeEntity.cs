using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites
{
    /*****************************************************************************
    ///类名称:    LocationSubTypeEntity
    ///功能描述:  位置子类型类型
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 位置子类型类型
    /// </summary>
    [SugarTable("LocationSubType")]
    public class LocationSubTypeEntity
    {
        /// <summary>
        /// ID
        /// </summary>
        [SugarColumn(ColumnDescription = "ID", IsPrimaryKey = true)]
        public int Id { get; set; }
        /// <summary>
        /// LocationSubTypeId
        /// </summary>
        [SugarColumn(ColumnDescription = "类型Id")]
        public int LocationSubTypeId { get; set; }

        /// <summary>
        /// 类型名
        /// </summary>
        [SugarColumn(ColumnDescription = "类型名", Length = 255)]
        public string Name { get; set; }

    }
}
