using System.Linq.Expressions;

namespace AE.MatX.DataAccess.Dal.Services
{
    /*****************************************************************************
    ///类名称:    OrderInfo
    ///功能描述:  封装顺序信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装顺序信息的数据及相关操作
    /// </summary>
    public class OrderInfo<T>
    {
        /// <summary>
        /// 获取或设置是否描述
        /// </summary>
        public bool IsDesc { get; set; } = false;
        /// <summary>
        /// 获取或设置顺序匿名函数
        /// </summary>
        public Expression<Func<T, object>> OrderLambda { get; set; }
    }
}
