using SqlSugar;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    BaseEntity
    ///功能描述:  封装基类实体的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装基类实体的数据及相关操作
    /// </summary>
    public class BaseEntity
    {
        /// <summary>
        /// 初始化基类实体的新实例
        /// </summary>
        public BaseEntity()
        {
            UpdateTime = DateTime.Now;
            CreateTime = CreateTime ?? UpdateTime;
        }

        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>
        /// 获取或设置创建时间
        /// </summary>
        [SugarColumn(ColumnDescription = "创建时间", SerializeDateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 获取或设置更新时间
        /// </summary>
        [SugarColumn(ColumnDescription = "更新时间", SerializeDateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff", UpdateServerTime = true)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 保存或提供备注
        /// </summary>
        [SugarColumn(ColumnDescription = "备注", IsNullable = true)]
        public string? Remark { get; set; }
    }

}
