using System.Windows;
using System.Reflection;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    ViewModelLocator
    ///功能描述:  封装视图模型定位器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装视图模型定位器的数据及相关操作
    /// </summary>
    public static class ViewModelLocator
    {

        /// <summary>
        /// 获取自动绑定视图模型
        /// </summary>
        /// <param name="obj">对象</param>
        public static bool GetAutoBindViewModel(DependencyObject obj)
        {
            return (bool)obj.GetValue(AutoBindViewModelProperty);
        }

        /// <summary>
        /// 设置自动绑定视图模型
        /// </summary>
        /// <param name="obj">对象</param>
        /// <param name="value">值</param>
        public static void SetAutoBindViewModel(DependencyObject obj, bool value)
        {
            obj.SetValue(AutoBindViewModelProperty, value);
        }

        /// <summary>
        /// 保存自动绑定视图模型属性
        /// </summary>
        public static readonly DependencyProperty AutoBindViewModelProperty =
            DependencyProperty.RegisterAttached("AutoBindViewModel", typeof(bool), typeof(ViewModelLocator),
                new PropertyMetadata(false, OnAutoBindViewModelChanged));

        /// <summary>
        /// 处理自动绑定视图模型已变更事件
        /// </summary>
        /// <param name="d">数据</param>
        /// <param name="e">事件的附加数据</param>
        private static void OnAutoBindViewModelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element && (bool)e.NewValue)
            {
                var viewType = element.GetType();
                var viewModelType = Assembly.GetExecutingAssembly().GetTypes()
                    .FirstOrDefault(t => t.Name == $"{viewType.Name}ViewModel" || t.Name == $"{viewType.Name}Model");
                if (viewModelType != null)
                {
                    if (element.DataContext is not null)
                        element.DataContext = Activator.CreateInstance(viewModelType);
                }
            }
        }

    }
}
