using System.Linq.Expressions;

namespace AE.MatX.Utility
{
    /*****************************************************************************
    ///类名称:    ExpressionHelper
    ///功能描述:  提供表达式处理辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供表达式处理辅助工具的辅助操作
    /// </summary>
    public static class ExpressionHelper
    {
        /// <summary>
        /// 创建条件查询类型Lambda
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lambdaFieldInfos"></param>
        /// <returns></returns>
        public static Expression<Func<T, bool>> CreateWhereLambda<T>(LambdaFieldInfo lambdaFieldInfos)
        {
            Expression<Func<T, bool>> whereLambda = null;
            //创建实体参数
            ParameterExpression demo = Expression.Parameter(typeof(T), "info");
            MemberExpression demo_name = Expression.Property(demo, lambdaFieldInfos.LambdaFieldName);
            ConstantExpression value = Expression.Constant(lambdaFieldInfos.CompareFieldValue);
            BinaryExpression greaterThen = Expression.MakeBinary(lambdaFieldInfos.ExpressionType, demo_name, value);
            whereLambda = Expression.Lambda<Func<T, bool>>(greaterThen, demo);
            return whereLambda;
        }
        /// <summary>
        /// 创建排序lambda
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lambdaFieldInfos"></param>
        /// <returns></returns>
        public static Expression<Func<T, object>> CreateOrderLambda<T>(LambdaFieldInfo lambdaFieldInfos)
        {
            Expression<Func<T, object>> whereLambda = null;
            //创建实体参数
            ParameterExpression demo = Expression.Parameter(typeof(T), "info");
            MemberExpression demo_name = Expression.Property(demo, lambdaFieldInfos.LambdaFieldName);
            whereLambda = Expression.Lambda<Func<T, object>>(Expression.Convert(demo_name, typeof(object)), demo);
            return whereLambda;
        }
        /// <summary>
        /// 创建条件匿名函数
        /// </summary>
        /// <param name="lambdaFieldInfos">匿名函数字段信息</param>
        public static Expression<Func<T, bool>> CreateWhereLambda<T>(IList<LambdaFieldInfo> lambdaFieldInfos)
        {
            Expression<Func<T, bool>> whereLambda = null;
            ParameterExpression demo = Expression.Parameter(typeof(T), "info");
            //创建实体参数
            for (int i = 0; i < lambdaFieldInfos.Count; i++)
            {
                if (i == 0)
                {
                    MemberExpression demo_name = Expression.Property(demo, lambdaFieldInfos[i].LambdaFieldName);
                    ConstantExpression value = Expression.Constant(lambdaFieldInfos[i].CompareFieldValue);
                    BinaryExpression greaterThen = Expression.MakeBinary(lambdaFieldInfos[i].ExpressionType, demo_name, value);
                    whereLambda = Expression.Lambda<Func<T, bool>>(greaterThen, demo);
                }
                else
                {
                    whereLambda = WhereLambdaSplice(whereLambda, lambdaFieldInfos[i]);
                }
            }
            return whereLambda;
        }
        /// <summary>
        /// 创建条件匿名函数
        /// </summary>
        /// <param name="lambdaFieldInfos">匿名函数字段信息</param>
        public static Expression<Func<T, bool>> CreateWhereLambda<T>(IList<LambdaBodyInfo<T, bool>> lambdaFieldInfos)
        {
            Expression<Func<T, bool>> whereLambda = null;
            //创建实体参数
            for (int i = 0; i < lambdaFieldInfos.Count; i++)
            {
                if (i == 0)
                {
                    whereLambda = Expression.Lambda<Func<T, bool>>(lambdaFieldInfos[i].Lambda.Body, lambdaFieldInfos[i].Lambda.Parameters);
                    //whereLambda = lambdaFieldInfos[0].Lambda;
                }
                else
                {
                    whereLambda = WhereLambdaBodySplice(whereLambda, lambdaFieldInfos[i]);
                }
            }
            return whereLambda;
        }
        /// <summary>
        /// 与
        /// </summary>
        /// <param name="first">首项</param>
        /// <param name="second">第二项</param>
        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> first, Expression<Func<T, bool>> second)
        {
            LambdaBodyInfo<T, bool> bodyInfo = new LambdaBodyInfo<T, bool>()
            {
                Lambda = second,
                LambdaSpliceType = LambdaSpliceType.AndAlso
            };
            return WhereLambdaBodySplice<T, bool>(second, bodyInfo);
        }
        /// <summary>
        /// 或
        /// </summary>
        /// <param name="first">首项</param>
        /// <param name="second">第二项</param>
        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> first, Expression<Func<T, bool>> second)
        {
            LambdaBodyInfo<T, bool> bodyInfo = new LambdaBodyInfo<T, bool>()
            {
                Lambda = second,
                LambdaSpliceType = LambdaSpliceType.OrElse
            };
            return WhereLambdaBodySplice<T, bool>(second, bodyInfo);
        }
        /// <summary>
        /// 拼接条件查询类型Lambda
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expression"></param>
        /// <param name="lambdaFieldInfos"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Expression<Func<T, bool>> WhereLambdaSplice<T>(Expression<Func<T, bool>> expression, LambdaFieldInfo lambdaFieldInfos)
        {
            Expression<Func<T, bool>> whereLambda = null;
            ParameterExpression demo = expression.Parameters[0];
            MemberExpression demo_name = Expression.Property(demo, lambdaFieldInfos.LambdaFieldName);
            ConstantExpression value = Expression.Constant(lambdaFieldInfos.CompareFieldValue);
            BinaryExpression right = Expression.MakeBinary(lambdaFieldInfos.ExpressionType, demo_name, value);
            //创建实体参数
            BinaryExpression greaterThen = Expression.MakeBinary((ExpressionType)lambdaFieldInfos.LambdaSpliceType, expression.Body, right);
            whereLambda = Expression.Lambda<Func<T, bool>>(greaterThen, demo);
            return whereLambda;
        }
        /// <summary>
        /// 根据Body拼接lambda
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expression"></param>
        /// <param name="lambdaFieldInfos"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Expression<Func<T, R>> WhereLambdaBodySplice<T, R>(Expression<Func<T, R>> expression, LambdaBodyInfo<T, R> lambdaFieldInfos)
        {
            var parameter = Expression.Parameter(typeof(T));

            var leftVisitor = new ReplaceExpressionVisitor(expression.Parameters[0], parameter);
            var left = leftVisitor.Visit(expression.Body);

            var rightVisitor = new ReplaceExpressionVisitor(lambdaFieldInfos.Lambda.Parameters[0], parameter);
            var right = rightVisitor.Visit(lambdaFieldInfos.Lambda.Body);

            return Expression.Lambda<Func<T, R>>(Expression.MakeBinary((ExpressionType)lambdaFieldInfos.LambdaSpliceType, left, right), parameter);

        }
        /// <summary>
        /// 合并表达式
        /// </summary>
        /// <param name="t1Expression">对象1表达式</param>
        /// <param name="t2Expression">对象2表达式</param>
        /// <param name="t1Name">对象1名称</param>
        /// <param name="t2Name">对象2名称</param>
        public static Expression<Func<T1, T2, bool>> CombineExpressions<T1, T2>(
            Expression<Func<T1, bool>> t1Expression,
            Expression<Func<T2, bool>> t2Expression, string t1Name, string t2Name)
        {
            // 创建新的参数
            ParameterExpression scriptParam = Expression.Parameter(typeof(T1), t1Name);
            ParameterExpression userParam = Expression.Parameter(typeof(T2), t2Name);

            // 替换原始表达式中的参数
            var scriptBody = ExpressionReplacer.Replace(t1Expression.Body, t1Expression.Parameters[0], scriptParam);
            var userBody = ExpressionReplacer.Replace(t2Expression.Body, t2Expression.Parameters[0], userParam);

            // 使用 AND 操作符合并两个表达式
            var combinedBody = Expression.AndAlso(scriptBody, userBody);

            // 创建新的 lambda 表达式
            return Expression.Lambda<Func<T1, T2, bool>>(combinedBody, scriptParam, userParam);
        }

        // 表达式参数替换器
        /*****************************************************************************
        ///类名称:    ExpressionReplacer
        ///功能描述:  封装表达式替换器的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装表达式替换器的数据及相关操作
        /// </summary>
        public class ExpressionReplacer : ExpressionVisitor
        {
            /// <summary>
            /// 保存原有值
            /// </summary>
            private readonly Expression _oldValue;
            /// <summary>
            /// 保存新建值
            /// </summary>
            private readonly Expression _newValue;

            /// <summary>
            /// 初始化表达式替换器的新实例
            /// </summary>
            /// <param name="oldValue">原有值</param>
            /// <param name="newValue">新建值</param>
            private ExpressionReplacer(Expression oldValue, Expression newValue)
            {
                _oldValue = oldValue;
                _newValue = newValue;
            }

            /// <summary>
            /// 替换
            /// </summary>
            /// <param name="expression">表达式</param>
            /// <param name="oldValue">原有值</param>
            /// <param name="newValue">新建值</param>
            public static Expression Replace(Expression expression, Expression oldValue, Expression newValue)
            {
                return new ExpressionReplacer(oldValue, newValue).Visit(expression);
            }

            /// <summary>
            /// 访问
            /// </summary>
            /// <param name="node">节点</param>
            public override Expression Visit(Expression node)
            {
                return node == _oldValue ? _newValue : base.Visit(node);
            }
        }
    }
    /*****************************************************************************
    ///类名称:    LambdaFieldInfo
    ///功能描述:  Lambda字段比较实体
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// Lambda字段比较实体
    /// </summary>
    public class LambdaFieldInfo
    {
        /// <summary>
        /// Lambda字段名
        /// </summary>
        public string LambdaFieldName { get; set; }
        /// <summary>
        /// 比较字段值 只可以是基元类型
        /// </summary>
        public object CompareFieldValue { get; set; }
        /// <summary>
        /// 表达式比较类型
        /// </summary>
        public ExpressionType ExpressionType { get; set; } = ExpressionType.Equal;
        /// <summary>
        /// 拼接类型
        /// </summary>
        public LambdaSpliceType LambdaSpliceType { get; set; } = LambdaSpliceType.AndAlso;

    }
    /*****************************************************************************
    ///类名称:    LambdaBodyInfo
    ///功能描述:  LambdaBody实体
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// LambdaBody实体
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="R"></typeparam>
    public class LambdaBodyInfo<T, R>
    {
        /// <summary>
        /// Lambda字段名
        /// </summary>
        public Expression<Func<T, R>> Lambda { get; set; }
        /// <summary>
        /// 拼接类型
        /// </summary>
        public LambdaSpliceType LambdaSpliceType { get; set; } = LambdaSpliceType.AndAlso;

    }
    /*****************************************************************************
    ///类名称:    LambdaSpliceType
    ///功能描述:  定义匿名函数拼接类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义匿名函数拼接类型的可选取值
    /// </summary>
    public enum LambdaSpliceType
    {
        /// <summary>
        /// 表示与附加选项
        /// </summary>
        AndAlso = 3,
        /// <summary>
        /// 表示或其他选项
        /// </summary>
        OrElse = 37,
    }
    /*****************************************************************************
    ///类名称:    ReplaceExpressionVisitor
    ///功能描述:  封装替换表达式访问器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装替换表达式访问器的数据及相关操作
    /// </summary>
    public class ReplaceExpressionVisitor : ExpressionVisitor
    {
        /// <summary>
        /// 保存原有值
        /// </summary>
        private readonly Expression _oldValue;
        /// <summary>
        /// 保存新建值
        /// </summary>
        private readonly Expression _newValue;

        /// <summary>
        /// 初始化替换表达式访问器的新实例
        /// </summary>
        /// <param name="oldValue">原有值</param>
        /// <param name="newValue">新建值</param>
        public ReplaceExpressionVisitor(Expression oldValue, Expression newValue)
        {
            _oldValue = oldValue;
            _newValue = newValue;
        }

        /// <summary>
        /// 访问
        /// </summary>
        /// <param name="node">节点</param>
        public override Expression Visit(Expression node)
        {
            if (node == _oldValue)
                return _newValue;
            return base.Visit(node);
        }
    }
}
