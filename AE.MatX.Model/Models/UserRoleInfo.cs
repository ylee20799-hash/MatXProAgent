using SqlSugar;
using AE.MatX.Model.Entities;

namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    UserRoleInfo
    ///功能描述:  封装用户角色信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装用户角色信息的数据及相关操作
    /// </summary>
    public class UserRoleInfo : RoleEntity
    {

        /// <summary>
        /// 用户Id
        /// </summary>
        [SugarColumn(Length = 64, ColumnDescription = "用户ID")]
        public string? UserId { get; set; }
    }
}
