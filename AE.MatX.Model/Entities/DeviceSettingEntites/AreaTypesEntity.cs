using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Entities.DeviceSettingEntites
{
    /*****************************************************************************
    ///类名称:    AreaTypesEntity
    ///功能描述:  区域类型表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    ///  区域类型表
    /// </summary>
    [SugarTable("AreaTypes")]
    public class AreaTypesEntity
    {
        /// <summary>
        /// 区域类型ID
        /// </summary>
        [SugarColumn(ColumnDescription = "区域类型ID", IsPrimaryKey = true)]
        public int AreaTypeId { get; set; }

        /// <summary>
        /// 区域类型名
        /// </summary>
        [SugarColumn(ColumnDescription = "区域类型名", Length = 255)]
        public string AreaName { get; set; }
        /// <summary>
        /// 区域类型
        /// </summary>
        [SugarColumn(ColumnDescription = "区域类型", DefaultValue = "0")]
        public AreaTyp Type { get; set; }

    }
}
