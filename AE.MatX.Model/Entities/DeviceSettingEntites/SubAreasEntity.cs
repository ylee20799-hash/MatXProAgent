using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites
{
    /*****************************************************************************
    ///类名称:    SubAreasEntity
    ///功能描述:  子区域
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 子区域
    /// </summary>
    [SugarTable("SubAreas")]
    public class SubAreasEntity
    {
        /// <summary>
        /// 子区域ID
        /// </summary>
        [SugarColumn(ColumnDescription = "子区域ID", IsPrimaryKey = true)]
        public int SubAreaId { get; set; }

        /// <summary>
        /// 区域类型ID
        /// </summary>
        [SugarColumn(ColumnDescription = "区域类型ID")]
        public int AreaTypeId { get; set; }

        /// <summary>
        /// 子区域名
        /// </summary>
        [SugarColumn(ColumnDescription = "子区域名", Length = 255)]
        public string SubAreaName { get; set; }

    }
}
