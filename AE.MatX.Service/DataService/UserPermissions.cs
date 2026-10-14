using AE.MatX.Utility;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;
using System.Linq.Expressions;
using AE.MatX.Common.DataCenter;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.DataAccess.Dal.IServices;

namespace AE.MatX.Service.DataService
{
    /*****************************************************************************
    ///类名称:    UserPermissions
    ///功能描述:  封装用户权限的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装用户权限的数据及相关操作
    /// </summary>
    public class UserPermissions
    {
        /// <summary>
        /// 保存角色
        /// </summary>
        private readonly IRole role;
        /// <summary>
        /// 保存用户
        /// </summary>
        private readonly IUser user;
        /// <summary>
        /// 保存用户角色关系
        /// </summary>
        private readonly IUserRoleRelation userRoleRelation;
        /// <summary>
        /// 初始化用户权限的新实例
        /// </summary>
        internal UserPermissions()
        {
            role = new Role();
            user = new User();
            userRoleRelation = new UserRoleRelation();
        }
        /// <summary>
        /// 保存实例
        /// </summary>
        private static UserPermissions Instance;
        /// <summary>
        /// 获取实例
        /// </summary>
        public static UserPermissions GetInstance()
        {
            if (Instance == null)
            {
                Instance = new UserPermissions();
            }
            return Instance;
        }
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns>登录成功返回当前用户的角色组</returns>
        public MethodResult<List<RoleEntity>> Login(string userName, string password)
        {
            List<UserEntity> userEntities = user.GetList(u => u.UserName == userName && u.Password == MD5Helper.MD5_32(password) && u.Status == UserStatus.Normal);
            if (userEntities.Any())
            {
                List<UserRoleRelationEntity> relationEntities = userRoleRelation.GetList(u => u.UserId == userEntities[0].Id);
                if (relationEntities.Any())
                {
                    List<RoleEntity> roleEntities = role.GetList(r => relationEntities.Select(r => r.RoleId).Contains(r.Id));
                    if (roleEntities.Any())
                    {
                        SetSystemUser(userEntities[0]);
                        SetSystemRole(roleEntities);
                        return MethodResult<List<RoleEntity>>.Success(roleEntities);
                    }
                    else
                    {
                        return MethodResult<List<RoleEntity>>.Fail("Insufficient permissions.");
                    }
                }
                else
                {
                    return MethodResult<List<RoleEntity>>.Fail("Insufficient permissions.");
                }
            }
            else
            {
                return MethodResult<List<RoleEntity>>.Fail("Username or password is incorrect.");
            }
        }
        /// <summary>
        /// 添加角色
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public MethodResult<bool> AddRole(string roleName)
        {
            List<RoleEntity> roleEntities = role.GetList(info => info.RoleName == roleName);
            if (roleEntities.Any())
            {
                return MethodResult<bool>.Fail("角色已存在");
            }
            RoleEntity roleEntity = new RoleEntity();
            roleEntity.RoleName = roleName;
            role.Insert(roleEntity);
            return MethodResult<bool>.Success(true);
        }
        /// <summary>
        /// 添加用户
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public MethodResult<bool> AddUser(string userName, string password, RoleType roleName)
        {
            try
            {
                //TODO:测试阶段注释
                if (!AppSession.Instance.CurrentlyRoles?.Any(r => r.RoleName == "Administrator") ?? true)
                {
                    return MethodResult<bool>.Fail("Insufficient permissions.");
                }
                List<RoleEntity> roleEntities = role.GetList(info => info.RoleName == roleName.ToString());
                if (!roleEntities.Any())
                {
                    return MethodResult<bool>.Fail("角色不存在");
                }
                List<UserEntity> userEntities = user.GetList(u => u.UserName == userName && u.Status == UserStatus.Normal);
                if (userEntities.Any())
                {
                    return MethodResult<bool>.Fail("用户已存在");
                }
                UserEntity userEntity = new UserEntity();
                userEntity.UserName = userName;
                userEntity.Password = MD5Helper.MD5_32(password);
                user.Insert(userEntity);
                UserRoleRelationEntity userRoleRelationEntity = new UserRoleRelationEntity();
                userRoleRelationEntity.UserId = userEntity.Id;
                userRoleRelationEntity.RoleId = roleEntities.First().Id;
                userRoleRelation.Insert(userRoleRelationEntity);
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail(e.ToString());
            }
        }

        /// <summary>
        /// 获取用户按标识
        /// </summary>
        /// <param name="id">标识</param>
        public MethodResult<UserEntity> GetUserById(string id)
        {
            UserEntity firstModel = user.GetFirstModel(u => u.Id == id);
            if (firstModel is not null)
            {
                return MethodResult<UserEntity>.Success(firstModel);
            }
            return MethodResult<UserEntity>.Fail();
        }
        /// <summary>
        /// 分页获取用户列表
        /// </summary>
        /// <param name="pageindex"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageCount"></param>
        /// <param name="count"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public MethodResult<List<UserEntity>> GetPageUserList(int pageindex, int pageSize, out int pageCount, out int count, string name = "")
        {
            if (!AppSession.Instance.CurrentlyRoles?.Any(r => r.RoleName == RoleType.Administrator.ToString()) ?? true)
            {
                pageCount = 0;
                count = 0;
                return MethodResult<List<UserEntity>>.Fail("Insufficient permissions.");
            }
            Expression<Func<UserEntity, bool>> whereLambda = null;
            List<LambdaBodyInfo<UserEntity, bool>> lambdaBodyInfos = new List<LambdaBodyInfo<UserEntity, bool>>();
            lambdaBodyInfos.Add(new LambdaBodyInfo<UserEntity, bool>
            {
                Lambda = info => info.Status == UserStatus.Normal
            });
            if (!string.IsNullOrWhiteSpace(name))
            {
                lambdaBodyInfos.Add(new LambdaBodyInfo<UserEntity, bool>
                {
                    Lambda = info => info.UserName.Contains(name)
                });
            }
            if (lambdaBodyInfos.Count > 0)
            {
                whereLambda = ExpressionHelper.CreateWhereLambda(lambdaBodyInfos);
            }
            List<UserEntity> pageList = user.GetPageList(pageindex, pageSize, out pageCount, out count, whereLambda, (s) => s.UpdateTime, true);
            return MethodResult<List<UserEntity>>.Success(pageList);
        }
        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public MethodResult<bool> DeleteUser(string userId)
        {
            if (!AppSession.Instance.CurrentlyRoles?.Any(r => r.RoleName == RoleType.Administrator.ToString()) ?? true)
            {
                return MethodResult<bool>.Fail("Insufficient permissions.");
            }
            UserEntity userEntity = user.GetFirstModel(u => u.Id == userId);
            if (userEntity == null)
            {
                return MethodResult<bool>.Fail("The user does not exist.");
            }
            userEntity.Status = UserStatus.Delete;
            user.Update(userEntity);
            return MethodResult<bool>.Success(true);
        }
        /// <summary>
        /// 更改当前用户密码
        /// </summary>
        /// <param name="sourcePassword"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public MethodResult<bool> UpdatePasswordCurrently(string sourcePassword, string newPassword)
        {
            UserEntity userEntity = user.GetFirstModel(u => u.Id == AppSession.Instance.CurrentlyUser.Id && u.Status == UserStatus.Normal);
            if (userEntity == null)
            {
                return MethodResult<bool>.Fail("The user does not exist.");
            }
            if (userEntity.Password != MD5Helper.MD5_32(sourcePassword))
            {
                return MethodResult<bool>.Fail("Password incorrect");
            }
            userEntity.Password = MD5Helper.MD5_32(newPassword);
            user.Update(userEntity);
            AppSession.Instance.CurrentlyUser = userEntity;
            return MethodResult<bool>.Success(true);
        }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <param name="editorUser"></param>
        /// <returns></returns>
        public MethodResult<bool> UpdateUser(UserEntity editorUser)
        {
            if (!AppSession.Instance.CurrentlyRoles?.Any(r => r.RoleName == RoleType.Administrator.ToString()) ?? true)
            {
                return MethodResult<bool>.Fail("Insufficient permissions.");
            }
            UserEntity userEntity = user.GetFirstModel(u => u.Id == editorUser.Id && u.Status == UserStatus.Normal);
            if (userEntity == null)
            {
                return MethodResult<bool>.Fail("The user does not exist.");
            }
            userEntity.UserName = editorUser.UserName;
            userEntity.Password = MD5Helper.MD5_32(editorUser.Password);
            user.Update(userEntity);
            return MethodResult<bool>.Success(true);
        }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <param name="editorUser"></param>
        /// <returns></returns>
        public MethodResult<bool> UpdateUserName(UserEntity editorUser)
        {
            if (!AppSession.Instance.CurrentlyRoles?.Any(r => r.RoleName == RoleType.Administrator.ToString()) ?? true)
            {
                return MethodResult<bool>.Fail("Insufficient permissions.");
            }
            UserEntity userEntity = user.GetFirstModel(u => u.Id == editorUser.Id && u.Status == UserStatus.Normal);
            if (userEntity == null)
            {
                return MethodResult<bool>.Fail("The user does not exist.");
            }
            userEntity.UserName = editorUser.UserName;
            user.Update(userEntity);
            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 获取角色按用户
        /// </summary>
        /// <param name="users">用户</param>
        public MethodResult<Dictionary<UserEntity, List<UserRoleInfo>>> GetRoleByUser(List<UserEntity> users)
        {
            try
            {
                return MethodResult<Dictionary<UserEntity, List<UserRoleInfo>>>.Success(userRoleRelation.GetRoles(users));
            }
            catch (Exception e)
            {
                return MethodResult<Dictionary<UserEntity, List<UserRoleInfo>>>.Fail(e.ToString());
            }
        }
        /// <summary>
        /// 设置系统用户
        /// </summary>
        /// <param name="user">用户</param>
        public void SetSystemUser(UserEntity user)
        {
            AppSession.Instance.CurrentlyUser = user;
        }
        /// <summary>
        /// 设置系统角色
        /// </summary>
        /// <param name="roles">角色</param>
        public void SetSystemRole(List<RoleEntity> roles)
        {
            AppSession.Instance.CurrentlyRoles = roles;
        }
    }
}
