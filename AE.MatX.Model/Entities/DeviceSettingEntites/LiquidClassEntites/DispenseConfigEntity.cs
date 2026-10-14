using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.LiquidClassEntites
{
    /*****************************************************************************
    ///类名称:    DispenseConfigEntity
    ///功能描述:  分液参数配置
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 分液参数配置
    /// </summary>
    [SugarTable("DispenseConfigs")]
    public class DispenseConfigEntity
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
        /// 分液速度(µL/s)
        /// </summary>
        [SugarColumn(ColumnDescription = "分液速度(µL/s)", IsNullable = false)]
        public int Speed { get; set; }

        /// <summary>
        /// 延时(ms)
        /// </summary>
        [SugarColumn(ColumnDescription = "延时(ms)", DefaultValue = "0")]
        public int Delay { get; set; } = 0;

        /// <summary>
        /// 后置空气体积(µL)
        /// </summary>
        [SugarColumn(ColumnDescription = "后置空气体积(µL)", IsNullable = false)]
        public int TrailingAirgap { get; set; }

        /// <summary>
        /// 是否开启液面检测
        /// </summary>
        [SugarColumn(ColumnDescription = "是否开启液面检测", DefaultValue = "0")]
        public bool EnableDetection { get; set; } = false;

        /// <summary>
        /// 检测开始位置(mm)
        /// </summary>
        [SugarColumn(ColumnDescription = "检测开始位置(mm)", IsNullable = true)]
        public string? DetectionStartPositiont { get; set; }

        /// <summary>
        /// 检测速度(mm/s)
        /// </summary>
        [SugarColumn(ColumnDescription = "检测速度(mm/s)", IsNullable = true)]
        public int DetectionSpeed { get; set; }

        /// <summary>
        /// 检测阈值(%)
        /// </summary>
        [SugarColumn(ColumnDescription = "检测阈值(%)", IsNullable = true)]
        public float? DetectionThreshold { get; set; }

        /// <summary>
        /// 缩回位置偏移(mm)
        /// </summary>
        [SugarColumn(ColumnDescription = "缩回位置偏移(mm)", DefaultValue = "0.0")]
        public double RetractOffset { get; set; }
    }
}
