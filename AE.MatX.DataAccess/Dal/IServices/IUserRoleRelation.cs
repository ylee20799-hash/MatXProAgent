using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;

namespace AE.MatX.DataAccess.Dal.IServices
{
    /*****************************************************************************
    ///类名称:    IUserRoleRelation
    ///功能描述:  定义用户角色关系接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义用户角色关系接口的操作约定
    /// </summary>
    public interface IUserRoleRelation : IServicesBase<UserRoleRelationEntity>
    {
        /// <summary>
        /// 获取角色
        /// </summary>
        /// <param name="userEntities">用户实体</param>
        Dictionary<UserEntity, List<UserRoleInfo>> GetRoles(List<UserEntity> userEntities);
    }
}
