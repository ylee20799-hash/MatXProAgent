using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    ScriptEntity
    ///功能描述:  脚本表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 脚本表
    /// </summary>
    [SugarTable("Script")]
    public class ScriptEntity : BaseEntity
    {
        /// <summary>
        /// 用户id
        /// </summary>
        [SugarColumn(ColumnDescription = "用户id")]
        public string UserId { get; set; }
        /// <summary>
        /// 脚本名称
        /// </summary>
        [SugarColumn(ColumnDescription = "脚本名称", Length = 50)]
        public string? ScriptName { get; set; }
        /// <summary>
        /// 脚本类型
        /// 1. 小玻璃
        /// 2. 大玻璃
        /// </summary>
        [SugarColumn(ColumnDescription = "1.小玻璃 2.大玻璃")]
        public ScriptType ScriptType { get; set; }
        /// <summary>
        /// 脚本内容
        /// </summary>
        [SugarColumn(ColumnDescription = "脚本内容", ColumnDataType = "longtext")]
        public string? ScriptContent { get; set; }
    }
}
