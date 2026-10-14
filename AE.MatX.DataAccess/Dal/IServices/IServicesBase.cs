using SqlSugar;
using System.Linq.Expressions;
using AE.MatX.DataAccess.Dal.Services;

namespace AE.MatX.DataAccess.Dal.IServices
{
    /*****************************************************************************
    ///类名称:    IServicesBase
    ///功能描述:  定义服务基类接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义服务基类接口的操作约定
    /// </summary>
    public interface IServicesBase<T>
    {

        /// <summary>
        /// 获取页面列表
        /// </summary>
        /// <param name="pageindex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <param name="pageCount">页面数量</param>
        /// <param name="count">数量</param>
        /// <param name="whereExpression">条件表达式</param>
        /// <param name="orderByExpression">顺序按表达式</param>
        /// <param name="isDesc">是否描述</param>
        List<T> GetPageList(int pageindex, int pageSize, out int pageCount, out int count,
            Expression<Func<T, bool>> whereExpression, Expression<Func<T, object>> orderByExpression = null,
            bool isDesc = false);

        /// <summary>
        /// 获取页面列表
        /// </summary>
        /// <param name="pageindex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <param name="pageCount">页面数量</param>
        /// <param name="count">数量</param>
        /// <param name="whereLambda">条件匿名函数</param>
        /// <param name="orderInfos">顺序信息</param>
        /// <param name="selectFieldLambda">选择字段匿名函数</param>
        List<T> GetPageList(int pageindex, int pageSize, out int pageCount, out int count,
            Expression<Func<T, bool>> whereLambda = null, List<OrderInfo<T>> orderInfos = null,
            Expression<Func<T, T>> selectFieldLambda = null);
        /// <summary>
        /// 求和
        /// </summary>
        /// <param name="whereExpression"></param>
        /// <param name="sumExpression"></param>
        /// <returns></returns>
        int GetSum(Expression<Func<T, bool>> whereExpression, Expression<System.Func<T, int>> sumExpression);
        /// <summary>
        /// 统计数量
        /// </summary>
        int Count(Expression<Func<T, bool>> whereExpression);
        /// <summary>
        /// 获取前n条数据
        /// </summary>
        /// <param name="whereExpression"></param>
        /// <param name="limit"></param>
        /// <param name="orderInfo"></param>
        /// <returns></returns>
        List<T> GetTopList(Expression<Func<T, bool>> whereExpression, int limit, OrderInfo<T> orderInfo = null);
        /// <summary>
        /// 根据sql查询
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="p"></param>
        /// <returns></returns>
        List<T> SqlQuery(string sql, object p = null);
        /// <summary>
        /// 插入或者更新
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        bool InsertOrUpdate(T t);
        /// <summary>
        /// 插入或者更新
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        bool InsertOrUpdate(List<T> t);

        /// <summary>
        /// 插入目标实体
        /// </summary>
        /// <param name="obj">对象</param>
        T InsertToEntity(T obj);
        /// <summary>
        /// 可插入
        /// </summary>
        /// <param name="obj">对象</param>
        long Insertable(T obj);
        /// <summary>
        /// 返回第一行数据
        /// </summary>
        /// <returns></returns>
        T GetFirstModel();

        /// <summary>
        /// 获取所有
        /// </summary>
        /// <returns></returns>
        List<T> GetList();

        /// <summary>
        /// 根据表达式查询
        /// </summary>
        /// <returns></returns>
        List<T> GetList(Expression<Func<T, bool>> whereExpression);

        /// <summary>
        /// 根据表达式查询分页
        /// </summary>
        /// <returns></returns>
        List<T> GetPageList(Expression<Func<T, bool>> whereExpression, PageModel pageModel);

        /// <summary>
        /// 根据表达式查询分页并排序
        /// </summary>
        /// <param name="whereExpression">it</param>
        /// <param name="pageModel"></param>
        /// <param name="orderByExpression">it=>it.id或者it=>new{it.id,it.name}</param>
        /// <param name="orderByType">OrderByType.Desc</param>
        /// <returns></returns>
        List<T> GetPageList(Expression<Func<T, bool>> whereExpression, PageModel pageModel, Expression<Func<T, object>> orderByExpression = null, OrderByType orderByType = OrderByType.Asc);

        /// <summary>
        /// 根据主键查询
        /// </summary>
        /// <returns></returns>
        List<T> GetById(dynamic id);

        /// <summary>
        /// 根据主键删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Delete(dynamic id);

        /// <summary>
        /// 根据实体删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Delete(T data);

        /// <summary>
        /// 根据主键删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Delete(dynamic[] ids);

        /// <summary>
        /// 根据表达式删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Delete(Expression<Func<T, bool>> whereExpression);


        /// <summary>
        /// 根据实体更新，实体需要有主键
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Update(T obj);

        /// <summary>
        ///批量更新
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Update(List<T> objs);

        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Insert(T obj);
        /// <summary>
        /// 批量
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Insert(List<T> objs);

        /// <summary>
        /// 获取首项模型
        /// </summary>
        /// <param name="whereExpression">条件表达式</param>
        T GetFirstModel(Expression<Func<T, bool>> whereExpression);
    }

}
