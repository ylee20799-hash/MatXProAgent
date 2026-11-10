using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.LiquidClassEntites
{
    /*****************************************************************************
    ///类名称:    LiquidEntity
    ///功能描述:  液体定义
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 液体定义
    /// </summary>
    [SugarTable("Liquids")]
    public class LiquidEntity
    {/// <summary>
     /// 液体ID
     /// </summary>
        [SugarColumn(ColumnDescription = "液体ID", IsPrimaryKey = true, IsIdentity = true)]
        public int LiquidId { get; set; }

        /// <summary>
        /// 液体名称
        /// </summary>
        [SugarColumn(ColumnDescription = "液体名称", Length = 255, IsNullable = false)]
        public string Name { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        // DateTime is initialized by the entity; avoid SqlSugar emitting
        // DEFAULT (CURRENT_TIMESTAMP), which older MySQL versions reject.
        [SugarColumn(ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
