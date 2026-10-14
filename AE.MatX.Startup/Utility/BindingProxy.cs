using System.Windows;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    BindingProxy
    ///功能描述:  封装绑定代理的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装绑定代理的数据及相关操作
    /// </summary>
    public class BindingProxy: Freezable
    {
        /// <summary>
        /// 创建实例核心
        /// </summary>
        protected override Freezable CreateInstanceCore() => new BindingProxy();

        /// <summary>
        /// 获取或设置数据
        /// </summary>
        public object Data
        {
            get => GetValue(DataProperty);
            set => SetValue(DataProperty, value);
        }

        /// <summary>
        /// 保存数据属性
        /// </summary>
        public static readonly DependencyProperty DataProperty =
            DependencyProperty.Register(nameof(Data), typeof(object), typeof(BindingProxy), new PropertyMetadata(null));
    }
}
