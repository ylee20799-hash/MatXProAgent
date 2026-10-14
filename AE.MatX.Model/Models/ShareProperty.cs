namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    ShareProperty
    ///功能描述:  封装共享属性的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装共享属性的数据及相关操作
    /// </summary>
    public class ShareProperty
    {
        /// <summary>
        /// 初始化共享属性的新实例
        /// </summary>
        public ShareProperty()
        {
        }
        /// <summary>
        /// 获取或设置数据接口
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 保存或提供名称
        /// </summary>
        public string Name { get; set; }

    }
}
