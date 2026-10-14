using SqlSugar;
using AE.MatX.Utility;
using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;
using System.Linq.Expressions;
using AE.MatX.DataAccess.Dal.IServices;

namespace AE.MatX.DataAccess.Dal.Services
{
    /*****************************************************************************
    ///类名称:    ScriptData
    ///功能描述:  封装脚本数据的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装脚本数据的数据及相关操作
    /// </summary>
    public class ScriptData : ServicesBase<ScriptEntity>, IScriptData
    {
        /// <summary>
        /// 获取脚本连接用户
        /// </summary>
        /// <param name="pageindex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <param name="pageCount">页面数量</param>
        /// <param name="count">数量</param>
        /// <param name="whereExpression">条件表达式</param>
        /// <param name="userWhereExpression">用户条件表达式</param>
        /// <param name="orderByExpression">顺序按表达式</param>
        /// <param name="isDesc">是否描述</param>
        public List<ScriptJoinUserInfo> GetScriptJoinUser(int pageindex, int pageSize, out int pageCount, out int count, Expression<Func<ScriptEntity, bool>> whereExpression, Expression<Func<UserEntity, bool>> userWhereExpression, Expression<Func<ScriptEntity, object>> orderByExpression = null, bool isDesc = false)
        {
            if (whereExpression is null)
            {
                whereExpression = entity => 1 == 1;
            }
            if (userWhereExpression is null)
            {
                userWhereExpression = entity => 1 == 1;
            }
            Expression<Func<ScriptEntity, UserEntity, bool>> combineExpressions = ExpressionHelper.CombineExpressions(whereExpression, userWhereExpression, "s", "u");
            var query = db.Client.Queryable<ScriptEntity, UserEntity>((s, u) => new object[]
                {
                    JoinType.Left, s.UserId == u.Id
                }).Where(combineExpressions);
            if (orderByExpression is not null)
            {
                query = query.OrderBy(orderByExpression, isDesc ? OrderByType.Desc : OrderByType.Asc);
            }
            count = CurrentDb.Count(whereExpression);
            // 5. ������ҳ��
            pageCount = (int)Math.Ceiling(count * 1.0 / pageSize);
            var newQuery = query.Select((s, u) => new ScriptJoinUserInfo()
            {
                Id = s.Id,
                ScriptName = s.ScriptName,
                UserName = u.UserName,
                CreateTime = s.CreateTime,
                UpdateTime = s.UpdateTime,
                Remark = s.Remark,
                ScriptType = s.ScriptType,
                ScriptContent = s.ScriptContent
            }).ToPageList(pageindex, pageSize);
            return newQuery;
        }
    }
}
