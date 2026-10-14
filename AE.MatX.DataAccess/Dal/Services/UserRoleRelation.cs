using SqlSugar;
using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;
using AE.MatX.DataAccess.Dal.IServices;

namespace AE.MatX.DataAccess.Dal.Services
{
    /*****************************************************************************
    ///类名称:    UserRoleRelation
    ///功能描述:  封装用户角色关系的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装用户角色关系的数据及相关操作
    /// </summary>
    public class UserRoleRelation : ServicesBase<UserRoleRelationEntity>, IUserRoleRelation
    {
        /// <summary>
        /// 获取角色
        /// </summary>
        /// <param name="userEntities">用户实体</param>
        public Dictionary<UserEntity, List<UserRoleInfo>> GetRoles(List<UserEntity> userEntities)
        {
            Dictionary<UserEntity, List<UserRoleInfo>> userRoles = new Dictionary<UserEntity, List<UserRoleInfo>>();
            var uIds = userEntities.Select(u => u.Id);
            var query = db.Client.Queryable<UserRoleRelationEntity, RoleEntity>((u, o) => new object[]
                {
                    JoinType.Inner, u.RoleId == o.Id
                }).Where((u, o) => uIds.Contains(u.UserId))
                .Select((u, o) => new UserRoleInfo()
                {
                    Id = u.Id.ToString(),
                    UserId = u.UserId,
                    CreateTime = o.CreateTime,
                    RoleName = o.RoleName,
                    UpdateTime = o.UpdateTime
                }).ToList();
            var groupBy = query.GroupBy(u => u.UserId);
            foreach (var key in groupBy)
            {
                userRoles.Add(userEntities.First(u => u.Id == key.Key), key.ToList());
            }
            return userRoles;
        }
    }
}
