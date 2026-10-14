using SqlSugar;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    UserRoleRelationEntity
    ///功能描述:  用户角色关系表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 用户角色关系表
    /// </summary>
    [SugarTable("UserRoleRelation")]
    public class UserRoleRelationEntity
    {
        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        [SugarColumn(Length = 64, ColumnDescription = "用户ID")]
        public string? UserId { get; set; }
        /// <summary>
        /// 角色id
        /// </summary>
        [SugarColumn(Length = 64, ColumnDescription = "角色ID")]
        public string? RoleId { get; set; }
    }
}
