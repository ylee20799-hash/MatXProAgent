using SqlSugar;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    RoleEntity
    ///功能描述:  角色表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 角色表
    /// </summary>
    [SugarTable("Role")]
    public class RoleEntity
    {
        /// <summary>
        /// 初始化角色实体的新实例
        /// </summary>
        public RoleEntity()
        {
            Id = Guid.NewGuid().ToString().Replace("-", "");
            UpdateTime = DateTime.Now;
            CreateTime = CreateTime ?? UpdateTime;
        }

        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, Length = 64, ColumnDescription = "ID")]
        public string Id { get; set; }
        /// <summary>
        /// 获取或设置角色名称
        /// </summary>
        [SugarColumn(Length = 55, ColumnDescription = "角色名")]
        public string RoleName { get; set; }

        /// <summary>
        /// 获取或设置创建时间
        /// </summary>
        [SugarColumn(ColumnDescription = "创建时间", SerializeDateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 获取或设置更新时间
        /// </summary>
        [SugarColumn(ColumnDescription = "更新时间", SerializeDateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff")]
        public DateTime? UpdateTime { get; set; }


    }
}
