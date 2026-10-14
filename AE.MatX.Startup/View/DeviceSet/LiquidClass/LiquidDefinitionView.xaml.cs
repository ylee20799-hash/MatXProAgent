using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.View.DeviceSet.LiquidClass
{
    /*****************************************************************************
    ///类名称:    LiquidDefinitionView
    ///功能描述:  LiquidDefinitionView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// LiquidDefinitionView.xaml 的交互逻辑
    /// </summary>
    public partial class LiquidDefinitionView : UserControl
    {
        /// <summary>
        /// 初始化液体定义视图的新实例
        /// </summary>
        public LiquidDefinitionView()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 保存液体名称属性
        /// </summary>
        public static readonly DependencyProperty LiquidNameProperty =
    DependencyProperty.Register(nameof(LiquidName), typeof(string), typeof(LiquidDefinitionView), new PropertyMetadata(string.Empty));
        /// <summary>
        /// 获取或设置液体名称
        /// </summary>
        public string LiquidName
        {
            get => (string)GetValue(LiquidNameProperty);
            set => SetValue(LiquidNameProperty, value);
        }

        /// <summary>
        /// 保存按钮内容属性
        /// </summary>
        public static readonly DependencyProperty ButtonContentProperty =
   DependencyProperty.Register(nameof(ButtonContent), typeof(string), typeof(LiquidDefinitionView), new PropertyMetadata(string.Empty));
        /// <summary>
        /// 获取或设置按钮内容
        /// </summary>
        public string ButtonContent
        {
            get => (string)GetValue(ButtonContentProperty);
            set => SetValue(ButtonContentProperty, value);
        }
        /// <summary>
        /// 保存当前模式属性
        /// </summary>
        public static readonly DependencyProperty CurrentModeProperty =
            DependencyProperty.Register(nameof(CurrentMode), typeof(AE.MatX.Model.Enums.InputMode), typeof(LiquidDefinitionView), new PropertyMetadata(default(AE.MatX.Model.Enums.InputMode)));

        /// <summary>
        /// 获取或设置当前模式
        /// </summary>
        public AE.MatX.Model.Enums.InputMode CurrentMode
        {
            get => (AE.MatX.Model.Enums.InputMode)GetValue(CurrentModeProperty);
            set => SetValue(CurrentModeProperty, value);
        }

        /// <summary>
        /// 保存定义属性
        /// </summary>
        public static readonly DependencyProperty DefinitionProperty =
            DependencyProperty.Register(nameof(Definition), typeof(float), typeof(LiquidDefinitionView), new PropertyMetadata(0f));
        /// <summary>
        /// 获取或设置定义
        /// </summary>
        public float Definition
        {
            get => (float)GetValue(DefinitionProperty);
            set => SetValue(DefinitionProperty, value);
        }

        /// <summary>
        /// 保存定义属性
        /// </summary>
        public static readonly DependencyProperty DefinitionsProperty =
            DependencyProperty.Register(nameof(Definitions), typeof(ObservableCollection<float>), typeof(LiquidDefinitionView), new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置定义
        /// </summary>
        public ObservableCollection<float> Definitions
        {
            get => (ObservableCollection<float>)GetValue(DefinitionsProperty);
            set => SetValue(DefinitionsProperty, value);
        }

        /// <summary>
        /// 保存重命名命令属性
        /// </summary>
        public static readonly DependencyProperty RenameCommandProperty =
            DependencyProperty.Register(
                nameof(RenameCommand),
                typeof(ICommand),
                typeof(LiquidDefinitionView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置重命名命令
        /// </summary>
        public ICommand RenameCommand
        {
            get { return (ICommand)GetValue(RenameCommandProperty); }
            set { SetValue(RenameCommandProperty, value); }
        }

        /// <summary>
        /// 保存添加命令属性
        /// </summary>
        public static readonly DependencyProperty AddCommandProperty =
            DependencyProperty.Register(
                nameof(AddCommand),
                typeof(ICommand),
                typeof(LiquidDefinitionView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置添加命令
        /// </summary>
        public ICommand AddCommand
        {
            get { return (ICommand)GetValue(AddCommandProperty); }
            set { SetValue(AddCommandProperty, value); }
        }
    }
}
