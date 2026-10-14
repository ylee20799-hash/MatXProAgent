using SqlSugar;
using System.Linq.Expressions;
using AE.MatX.DataAccess.Dal.IServices;

namespace AE.MatX.DataAccess.Dal.Services
{
    /*****************************************************************************
    ///类名称:    ServicesBase
    ///功能描述:  封装服务基类的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装服务基类的数据及相关操作
    /// </summary>
    public class ServicesBase<T> : IServicesBase<T> where T : class, new()
    {
        /// <summary>
        /// 保存数据库
        /// </summary>
        protected DbContext db;
        /// <summary>
        /// 获取或设置数据库访问
        /// </summary>
        protected IAdo ado
        {
            get
            {
                return db.Client.Ado;
            }
        }

        /// <summary>
        /// 获取或设置当前数据库
        /// </summary>
        public SimpleClient<T> CurrentDb
        {
            get
            {
                return db.Client.GetSimpleClient<T>();
            }
        }

        /// <summary>
        /// 初始化服务基类的新实例
        /// </summary>
        public ServicesBase()
        {
            db = new DbContext();
        }
        
        /// <summary>
        /// 数量
        /// </summary>
        /// <param name="whereExpression">条件表达式</param>
        public int Count(Expression<Func<T, bool>> whereExpression)
        {
            return CurrentDb.Count(whereExpression);
        }

        /// <summary>
        /// 返回第一行数据
        /// </summary>
        /// <returns></returns>
        public T GetFirstModel()
        {
            try
            {
                return CurrentDb.GetList().FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 返回第一行数据
        /// </summary>
        /// <returns></returns>
        public T GetFirstModel(Expression<Func<T, bool>> whereExpression)
        {
            try
            {
                return CurrentDb.GetList(whereExpression).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取求和
        /// </summary>
        /// <param name="whereExpression">条件表达式</param>
        /// <param name="sumExpression">求和表达式</param>
        public int GetSum(Expression<Func<T, bool>> whereExpression, Expression<System.Func<T, int>> sumExpression)
        {
            return db.Client.Queryable<T>().Where(whereExpression).Sum(sumExpression);
        }

        /// <summary>
        /// 获取所有
        /// </summary>
        /// <returns></returns>
        public virtual List<T> GetList()
        {
            return CurrentDb.GetList();
        }

        /// <summary>
        /// 获取前N条数据
        /// </summary>
        /// <returns></returns>
        public virtual List<T> GetTopList(Expression<Func<T, bool>> whereExpression, int limit, OrderInfo<T> orderInfo = null)
        {
            ISugarQueryable<T> sugarQueryable = db.Client.Queryable<T>().Where(whereExpression).Take(limit);
            if (orderInfo != null)
            {
                if (orderInfo.IsDesc)
                {
                    sugarQueryable = sugarQueryable.OrderByDescending(orderInfo.OrderLambda);
                }
                else
                {
                    sugarQueryable = sugarQueryable.OrderBy(orderInfo.OrderLambda);
                }
            }
            return sugarQueryable.ToList();
        }

        /// <summary>
        /// 根据表达式查询
        /// </summary>
        /// <returns></returns>
        public virtual List<T> GetList(Expression<Func<T, bool>> whereExpression)
        {
            if (whereExpression == null)
            {
                return CurrentDb.GetList();
            }
            return CurrentDb.GetList(whereExpression);
        }

        /// <summary>
        /// 根据表达式查询分页
        /// </summary>
        /// <returns></returns>
        public virtual List<T> GetPageList(Expression<Func<T, bool>> whereExpression, PageModel pageModel)
        {
            return CurrentDb.GetPageList(whereExpression, pageModel);
        }

        /// <summary>
        /// 根据表达式查询分页并排序
        /// </summary>
        /// <param name="whereExpression">it</param>
        /// <param name="pageModel"></param>
        /// <param name="orderByExpression">it=>it.id或者it=>new{it.id,it.name}</param>
        /// <param name="orderByType">OrderByType.Desc</param>
        /// <returns></returns>
        public virtual List<T> GetPageList(Expression<Func<T, bool>> whereExpression, PageModel pageModel, Expression<Func<T, object>> orderByExpression = null, OrderByType orderByType = OrderByType.Asc)
        {
            return CurrentDb.GetPageList(whereExpression, pageModel, orderByExpression, orderByType);
        }
        /// <summary>
        /// 根据表达式查询分页并排序
        /// </summary>
        /// <param name="whereExpression">it</param>
        /// <param name="pageModel"></param>
        /// <param name="orderByExpression">it=>it.id或者it=>new{it.id,it.name}</param>
        /// <param name="orderByType">OrderByType.Desc</param>
        /// <returns></returns>
        public virtual List<T> GetPageList(int pageindex, int pageSize, out int pageCount, out int count, Expression<Func<T, bool>> whereExpression, Expression<Func<T, object>> orderByExpression = null, bool isDesc = false)
        {
            PageModel pageModel = new PageModel()
            {
                PageIndex = pageindex,
                PageSize = pageSize,
            };
            if (whereExpression == null)
            {
                whereExpression = arg => 1 == 1;
            }
            count = CurrentDb.Count(whereExpression);
            // 5. 计算总页数
            pageCount = (int)Math.Ceiling(count * 1.0 / pageSize);
            OrderByType orderByType = OrderByType.Asc;
            if (isDesc)
            {
                orderByType = OrderByType.Desc;
            }
            return CurrentDb.GetPageList(whereExpression, pageModel, orderByExpression, orderByType);
        }
        /// <summary>
        /// 根据表达式查询分页并排序
        /// </summary>
        /// <param name="whereExpression">it</param>
        /// <param name="pageModel"></param>
        /// <param name="orderByExpression">it=>it.id或者it=>new{it.id,it.name}</param>
        /// <param name="orderByType">OrderByType.Desc</param>
        /// <returns></returns>
        public virtual List<T> GetPageList(int pageindex, int pageSize, out int pageCount, out int count, Expression<Func<T, bool>> whereLambda = null, List<OrderInfo<T>> orderInfos = null, Expression<Func<T, T>> selectFieldLambda = null)
        {
            var iq = db.Client.Queryable<T>();
            //过滤到不想要的数据
            if (whereLambda != null) iq = iq.Where(whereLambda);
            //排序
            if (orderInfos != null && orderInfos.Any())
            {
                for (int i = 0; i < orderInfos.Count; i++)
                {
                    if (i == 0)
                    {
                        if (orderInfos[i].IsDesc)
                        {
                            iq = iq.OrderByDescending(orderInfos[i].OrderLambda);
                        }
                        else
                        {
                            iq = iq.OrderBy(orderInfos[i].OrderLambda);
                        }
                    }
                    else
                    {
                        if (orderInfos[i].IsDesc)
                        {
                            iq = iq.OrderBy(orderInfos[i].OrderLambda, OrderByType.Desc);
                        }
                        else
                        {
                            iq = iq.OrderBy(orderInfos[i].OrderLambda, OrderByType.Asc);
                        }
                    }
                }

            }
            //查询字段
            if (selectFieldLambda != null)
            {
                iq = iq.Select(selectFieldLambda);
            }
            count = iq.Count();
            // 4. 分页查询
            var result = iq.ToPageList(pageindex, pageSize);

            // 5. 计算总页数
            pageCount = (int)Math.Ceiling(count * 1.0 / pageSize);

            return result.ToList();
        }
        /// <summary>
        /// 插入或更新
        /// </summary>
        /// <param name="t">待处理的树节点对象</param>
        public virtual bool InsertOrUpdate(T t)
        {
            return CurrentDb.InsertOrUpdate(t);
        }
        /// <summary>
        /// 插入或更新
        /// </summary>
        /// <param name="t">待处理的树节点对象</param>
        public virtual bool InsertOrUpdate(List<T> t)
        {
            return CurrentDb.InsertOrUpdate(t);
        }
        /// <summary>
        /// 根据主键查询
        /// </summary>
        /// <returns></returns>
        public virtual List<T> GetById(dynamic id)
        {
            return CurrentDb.GetById(id);
        }

        /// <summary>
        /// 根据主键删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Delete(dynamic id)
        {
            return CurrentDb.DeleteById(id);
        }

        /// <summary>
        /// 根据实体删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Delete(T data)
        {
            if (data == null)
            {
                Console.WriteLine(string.Format("要删除的实体对象不能为空值！"));
            }
            return CurrentDb.Delete(data);
        }

        /// <summary>
        /// 根据主键删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Delete(dynamic[] ids)
        {
            if (ids.Count() <= 0)
            {
                Console.WriteLine(string.Format("要删除的主键ids不能为空值！"));
            }
            return CurrentDb.AsDeleteable().In(ids).ExecuteCommand() > 0;
        }

        /// <summary>
        /// 根据表达式删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Delete(Expression<Func<T, bool>> whereExpression)
        {
            return CurrentDb.Delete(whereExpression);
        }

        /// <summary>
        /// 根据实体更新，实体需要有主键
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Update(T obj)
        {
            if (obj == null)
            {
                Console.WriteLine(string.Format("要更新的实体不能为空，必须带上主键！"));
            }
            return CurrentDb.Update(obj);
        }

        /// <summary>
        ///批量更新
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Update(List<T> objs)
        {
            if (objs.Count <= 0)
            {
                Console.WriteLine(string.Format("要批量更新的实体不能为空，必须带上主键！"));
            }
            return CurrentDb.UpdateRange(objs);
        }
        /// <summary>
        /// 插入数据并获取自增ID
        /// </summary>
        /// <param name="obj">要插入的实体对象</param>
        /// <returns>插入成功的实体（包含自增ID）</returns>
        public virtual T InsertToEntity(T obj)
        {
            try
            {
                // 插入数据并返回自增ID
                var result = db.Client.Insertable(obj).ExecuteReturnEntity();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"插入数据失败: {ex.Message}", ex);
            }
        }
        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Insert(T obj)
        {
            return CurrentDb.Insert(obj);
        }

        /// <summary>
        /// 插入并返回ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual long Insertable(T obj)
        {
            return db.Client.Insertable(obj).ExecuteReturnBigIdentity();
        }

        /// <summary>
        /// 数据库查询查询
        /// </summary>
        /// <param name="sql">数据库查询</param>
        /// <param name="p">参数</param>
        public virtual List<T> SqlQuery(string sql, object p = null)
        {
            List<T> sqlQuerySingle = db.Client.Ado.SqlQuery<T>(sql, p);
            return sqlQuerySingle;
        }

        /// <summary>
        /// 批量
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual bool Insert(List<T> objs)
        {
            return CurrentDb.InsertRange(objs);
        }

        /// <summary>
        /// 返回抬起数据基类
        /// </summary>
        /// <param name="dbType">数据库类型</param>
        public bool BackUpDataBase(DbType dbType)
        {
            throw new NotImplementedException();
        }

    }
}
