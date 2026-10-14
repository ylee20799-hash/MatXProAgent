using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.LiquidClassEntites
{
    /*****************************************************************************
    ///类名称:    LiquidCoefficientEntity
    ///功能描述:  液体系数配置
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 液体系数配置
    /// </summary>
    [SugarTable("LiquidCoefficients")]
    public class LiquidCoefficientEntity
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        [SugarColumn(ColumnDescription = "配置ID", IsPrimaryKey = true, IsIdentity = true)]
        public int ConfigId { get; set; }

        /// <summary>
        /// 液体ID
        /// </summary>
        [SugarColumn(ColumnDescription = "液体ID", IsNullable = false)]
        public int LiquidId { get; set; }

        /// <summary>
        /// 是否统一系数
        /// </summary>
        [SugarColumn(ColumnDescription = "是否统一系数", DefaultValue = "1")]
        public bool IsUnified { get; set; } = true;

        /// <summary>
        /// 统一系数值
        /// </summary>
        [SugarColumn(ColumnDescription = "统一系数值", IsNullable = true)]
        public float? UnifiedValue { get; set; }

        // 通道独立系数
        /// <summary>
        /// 获取或设置通道1
        /// </summary>
        [SugarColumn(ColumnDescription = "通道1系数", IsNullable = true)]
        public float? Ch1 { get; set; }

        /// <summary>
        /// 获取或设置通道2
        /// </summary>
        [SugarColumn(ColumnDescription = "通道2系数", IsNullable = true)]
        public float? Ch2 { get; set; }

        /// <summary>
        /// 获取或设置通道3
        /// </summary>
        [SugarColumn(ColumnDescription = "通道3系数", IsNullable = true)]
        public float? Ch3 { get; set; }

        /// <summary>
        /// 获取或设置通道4
        /// </summary>
        [SugarColumn(ColumnDescription = "通道4系数", IsNullable = true)]
        public float? Ch4 { get; set; }

        /// <summary>
        /// 获取或设置通道5
        /// </summary>
        [SugarColumn(ColumnDescription = "通道5系数", IsNullable = true)]
        public float? Ch5 { get; set; }

        /// <summary>
        /// 获取或设置通道6
        /// </summary>
        [SugarColumn(ColumnDescription = "通道6系数", IsNullable = true)]
        public float? Ch6 { get; set; }

        /// <summary>
        /// 获取或设置通道7
        /// </summary>
        [SugarColumn(ColumnDescription = "通道7系数", IsNullable = true)]
        public float? Ch7 { get; set; }

        /// <summary>
        /// 获取或设置通道8
        /// </summary>
        [SugarColumn(ColumnDescription = "通道8系数", IsNullable = true)]
        public float? Ch8 { get; set; }
    }

}
