using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;
using System.Linq.Expressions;

namespace AE.MatX.DataAccess.Dal.IServices
{
    /*****************************************************************************
    ///类名称:    IScriptData
    ///功能描述:  定义脚本数据接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义脚本数据接口的操作约定
    /// </summary>
    public interface IScriptData : IServicesBase<ScriptEntity>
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
        public List<ScriptJoinUserInfo> GetScriptJoinUser(int pageindex, int pageSize, out int pageCount, out int count,
            Expression<Func<ScriptEntity, bool>> whereExpression,
            Expression<Func<UserEntity, bool>> userWhereExpression,
            Expression<Func<ScriptEntity, object>> orderByExpression = null, bool isDesc = false);


    }
}
