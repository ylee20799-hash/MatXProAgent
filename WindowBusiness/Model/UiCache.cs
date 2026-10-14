using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    UiCache
    ///功能描述:  封装界面缓存的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装界面缓存的数据及相关操作
    /// </summary>
    public class UiCache
    {

        #region 属性

        /// <summary>
        /// 获取或设置错误消息
        /// </summary>
        public static ObservableCollection<string> ErrorMsg { get; set; } = new ObservableCollection<string>() { };
        /// <summary>
        /// 获取或设置缓存内容
        /// </summary>
        public static UserControl CacheContent { get; set; }
        /// <summary>
        /// 获取或设置缓存内容选择
        /// </summary>
        public static UserControl CacheContentSelect { get; set; }

        #endregion

    }
}
