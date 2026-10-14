using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    WorkTableEntites
    ///功能描述:  工作台面表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 工作台面表
    /// </summary>
    [SugarTable("WorkTable")]
    public class WorkTableEntites
    {

        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>
        /// 工作台类型（1-大工作台，2-小工作台）
        /// </summary>
        [SugarColumn(ColumnDescription = "工作台类型", IsNullable = false)]
        public ScriptType WorkbenchType { get; set; }

        /// <summary>
        /// 工作台配置数据（JSON序列化存储）
        /// </summary>
        [SugarColumn(ColumnDataType = "text", ColumnDescription = "工作台配置数据")]
        public string WorkTableData { get; set; }
    }
}
