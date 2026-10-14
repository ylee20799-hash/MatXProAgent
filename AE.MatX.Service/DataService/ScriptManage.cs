using AE.MatX.Utility;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Entities;
using System.Linq.Expressions;
using AE.MatX.Common.DataCenter;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.DataAccess.Dal.IServices;

namespace AE.MatX.Service.DataService
{
    /*****************************************************************************
    ///类名称:    ScriptManage
    ///功能描述:  封装脚本管理的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装脚本管理的数据及相关操作
    /// </summary>
    public class ScriptManage
    {
        /// <summary>
        /// 保存用户
        /// </summary>
        private readonly IUser user;
        /// <summary>
        /// 保存脚本数据
        /// </summary>
        private readonly IScriptData scriptData;
        /// <summary>
        /// 初始化脚本管理的新实例
        /// </summary>
        internal ScriptManage()
        {
            user = new User();
            scriptData = new ScriptData();
        }
        /// <summary>
        /// 保存实例
        /// </summary>
        private static ScriptManage Instance;
        /// <summary>
        /// 获取实例
        /// </summary>
        public static ScriptManage GetInstance()
        {
            if (Instance == null)
            {
                Instance = new ScriptManage();
            }
            return Instance;
        }
        /// <summary>
        /// 添加脚本数据
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="scriptType">脚本类型</param>
        /// <param name="content">内容</param>
        public MethodResult<ScriptEntity> AddScriptData(string name, ScriptType scriptType, string content)
        {
            MethodResult<bool> result = IsScriptNameSingle(name, AppSession.Instance.CurrentlyUser.Id);
            if (!result.IsSuccessful)
            {
                return MethodResult<ScriptEntity>.Fail("对象已存在");
            }
            ScriptEntity scriptEntity = new ScriptEntity();
            scriptEntity.ScriptType = scriptType;
            scriptEntity.ScriptContent = content;
            scriptEntity.ScriptName = name;
            scriptEntity.UserId = AppSession.Instance.CurrentlyUser.Id;
            scriptEntity = scriptData.InsertToEntity(scriptEntity);
            return MethodResult<ScriptEntity>.Success(scriptEntity);
        }

        /// <summary>
        /// 获取脚本
        /// </summary>
        /// <param name="id">标识</param>
        public ScriptEntity GetScript(int id)
        {
            List<ScriptEntity> scriptEntities = scriptData.GetList(i => i.Id == id && i.UserId == AppSession.Instance.CurrentlyUser.Id);
            if (scriptEntities.Any())
            {
                return scriptEntities.First();
            }
            return null;
        }
        /// <summary>
        /// 获取页面脚本数据
        /// </summary>
        /// <param name="pageindex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <param name="pageCount">页面数量</param>
        /// <param name="count">数量</param>
        /// <param name="name">名称</param>
        /// <param name="scriptType">脚本类型</param>
        /// <param name="userName">用户名称</param>
        public List<ScriptJoinUserInfo> GetPageScriptData(int pageindex, int pageSize, out int pageCount, out int count, string name = "", ScriptType scriptType = ScriptType.None, string userName = "")
        {
            Expression<Func<ScriptEntity, bool>> whereLambda = null;
            List<LambdaBodyInfo<ScriptEntity, bool>> lambdaBodyInfos = new List<LambdaBodyInfo<ScriptEntity, bool>>();
            if (!AppSession.Instance.CurrentlyRoles.Any(r => r.RoleName == RoleType.Administrator.ToString()))
            {
                lambdaBodyInfos.Add(new LambdaBodyInfo<ScriptEntity, bool>
                {
                    Lambda = info => info.UserId == AppSession.Instance.CurrentlyUser.Id
                });
            }
            if (!string.IsNullOrWhiteSpace(name))
            {
                lambdaBodyInfos.Add(new LambdaBodyInfo<ScriptEntity, bool>
                {
                    Lambda = info => info.ScriptName.Contains(name)
                });
            }
            switch (scriptType)
            {
                case ScriptType.SmallGlass:
                case ScriptType.LargeGlass:
                    lambdaBodyInfos.Add(new LambdaBodyInfo<ScriptEntity, bool>
                    {
                        Lambda = info => info.ScriptType == scriptType
                    });
                    break;
            }
            if (lambdaBodyInfos.Count > 0)
            {
                whereLambda = ExpressionHelper.CreateWhereLambda(lambdaBodyInfos);
            }

            Expression<Func<UserEntity, bool>> userWhereExpression = null;
            if (!string.IsNullOrWhiteSpace(userName))
            {
                userWhereExpression = entity => entity.UserName.Contains(userName);
            }
            return scriptData.GetScriptJoinUser(pageindex, pageSize, out pageCount, out count, whereLambda, userWhereExpression, (s) => s.UpdateTime, true);
        }
        /// <summary>
        /// 重命名脚本数据
        /// </summary>
        /// <param name="scriptEntity">脚本实体</param>
        public MethodResult<bool> RenameScriptData(ScriptEntity scriptEntity)
        {
            ScriptEntity firstModel = scriptData.GetFirstModel(s => s.Id == scriptEntity.Id);
            if (firstModel is null) { return MethodResult<bool>.Fail("Failed to rename,The script does not exist."); }

            MethodResult<bool> result = IsScriptNameSingle(scriptEntity.ScriptName, AppSession.Instance.CurrentlyUser.Id);
            if (!result.IsSuccessful)
            {
                return result;
            }
            firstModel.ScriptName = scriptEntity.ScriptName;
            return MethodResult<bool>.Success(scriptData.Update(firstModel));
        }
        /// <summary>
        /// 更新脚本数据
        /// </summary>
        /// <param name="scriptEntity">脚本实体</param>
        public MethodResult<bool> UpdateScriptData(ScriptEntity scriptEntity)
        {
            ScriptEntity script = GetScript(scriptEntity.Id);
            if (script == null)
            {
                return MethodResult<bool>.Fail("The script does not exist.");
            }
            if (script.ScriptName != scriptEntity.ScriptName)
            {
                return MethodResult<bool>.Fail("Script name cannot be duplicated.");
            }
            return MethodResult<bool>.Success(scriptData.Update(scriptEntity));
        }
        /// <summary>
        /// 删除脚本数据
        /// </summary>
        /// <param name="id">标识</param>
        public MethodResult<bool> DeleteScriptData(int id)
        {
            ScriptEntity firstModel = scriptData.GetFirstModel(s => s.Id == id);
            if (firstModel is null) { return MethodResult<bool>.Fail("The script does not exist."); }

            string sql =
                @$"INSERT INTO `matx`.`script` (`Id`, `UserId`, `ScriptName`, `ScriptType`, `ScriptContent`, `CreateTime`, `UpdateTime`, `Remark`) VALUES ({firstModel.Id}, '{firstModel.UserId}', '{firstModel.ScriptName}', {(int)firstModel.ScriptType}, '{firstModel.ScriptContent}', '{firstModel.CreateTime}', '{firstModel.UpdateTime}', '{firstModel.Remark}');";
            MyLogHelper.Script($"删除脚本：{sql}", LoggerTypeEnum.Warning, false);
            if (scriptData.Delete(firstModel))
            {
                return MethodResult<bool>.Success(true);
            }
            else
            {
                return MethodResult<bool>.Fail("删除失败");
            }
        }

        /// <summary>
        /// 判断是否脚本名称单个
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="userId">用户标识</param>
        public MethodResult<bool> IsScriptNameSingle(string name, string userId = "")
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                userId = AppSession.Instance.CurrentlyUser.Id;
            }
            if (scriptData.GetFirstModel(i =>
                    i.UserId == userId &&
                    i.ScriptName == name) is not null)
            {
                return MethodResult<bool>.Fail("Script name cannot be duplicated.");
            }
            return MethodResult<bool>.Success(true);
        }
    }
}
