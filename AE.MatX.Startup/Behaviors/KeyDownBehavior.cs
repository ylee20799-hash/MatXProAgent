using System.Windows;
using System.Windows.Input;
using HandyControl.Interactivity;

namespace AE.MatX.Startup.Behaviors
{
    /*****************************************************************************
    ///类名称:    KeyDownBehavior
    ///功能描述:  封装键按下行为的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装键按下行为的数据及相关操作
    /// </summary>
    public class KeyDownBehavior : Behavior<UIElement>
    {

        #region 属性

        /// <summary>
        /// 获取或设置命令键按下
        /// </summary>
        public ICommand CommandKeyDown
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        /// <summary>
        /// 保存命令属性
        /// </summary>
        public static readonly DependencyProperty CommandProperty =
           DependencyProperty.Register(
               "CommandKeyDown",
               typeof(ICommand),
               typeof(KeyDownBehavior));

        #endregion

        #region 主要函数

        /// <summary>
        /// 处理附加事件
        /// </summary>
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.KeyDown += OnKeyDown;
        }

        /// <summary>
        /// 处理分离事件
        /// </summary>
        protected override void OnDetaching()
        {
            AssociatedObject.KeyDown -= OnKeyDown;
            base.OnDetaching();
        }

        /// <summary>
        /// 处理键按下事件
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (CommandKeyDown?.CanExecute(e) == true)
            {
                CommandKeyDown.Execute(new KeyPressEventArgs(e.Key, Keyboard.Modifiers));
                e.Handled = true;
            }
        }

        #endregion

    }

    #region 辅助类

    /*****************************************************************************
    ///类名称:    KeyPressEventArgs
    ///功能描述:  封装键按下事件事件参数的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装键按下事件事件参数的数据及相关操作
    /// </summary>
    public class KeyPressEventArgs
    {

        /// <summary>
        /// 获取或设置键
        /// </summary>
        public Key Key { get; }
        /// <summary>
        /// 获取或设置修饰键
        /// </summary>
        public ModifierKeys Modifiers { get; }

        /// <summary>
        /// 初始化键按下事件事件参数的新实例
        /// </summary>
        /// <param name="key">加密密钥</param>
        /// <param name="modifiers">修饰键</param>
        public KeyPressEventArgs(Key key, ModifierKeys modifiers)
        {
            Key = key;
            Modifiers = modifiers;
        }

    }

    #endregion

}
