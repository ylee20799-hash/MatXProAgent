using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites
{
    /*****************************************************************************
    ///类名称:    LocationTypesEntity
    ///功能描述:  位置类型
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 位置类型
    /// </summary>
    [SugarTable("LocationTypes")]
    public class LocationTypesEntity
    {
        /// <summary>
        /// 位置类型ID
        /// </summary>
        [SugarColumn(ColumnDescription = "位置类型ID", IsPrimaryKey = true)]
        public int LocationTypeId { get; set; }

        /// <summary>
        /// 类型名
        /// </summary>
        [SugarColumn(ColumnDescription = "类型名", Length = 255)]
        public string TypeName { get; set; }

    }
}
