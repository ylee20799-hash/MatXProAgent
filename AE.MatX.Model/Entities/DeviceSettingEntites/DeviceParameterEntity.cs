using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.DeviceSettingEntites
{
    /*****************************************************************************
    ///类名称:    DeviceParameterEntity
    ///功能描述:  设备表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 设备表
    /// </summary>
    [SugarTable("DeviceParameter")]
    public class DeviceParameterEntity
    {
        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        /// <summary>
        /// 参数类型
        /// </summary>
        [SugarColumn(ColumnDescription = "参数类型")]
        public DeviceParameterType Type { get; set; }
        /// <summary>
        /// 参数值
        /// </summary>
        [SugarColumn(ColumnDescription = "参数值")]
        public float Value { get; set; }
        /// <summary>
        /// 相同类型的参数的索引
        /// </summary>
        [SugarColumn(ColumnDescription = "相同类型的参数的索引", DefaultValue = "0")]
        public int Index { get; set; }
        /// <summary>
        /// 保存或提供备注
        /// </summary>
        [SugarColumn(ColumnDescription = "备注", IsNullable = true)]
        public string? Remark { get; set; }
    }
}
