using System.Windows;
using System.Diagnostics;
using AE.MatX.Model.Enums;
using System.Windows.Data;
using System.Windows.Media;
using WindowBusiness.Model;
using System.Windows.Controls;

namespace AE.MatX.WpfLibrary
{
    /*****************************************************************************
    ///类名称:    LogPartView
    ///功能描述:  LogPartView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// LogPartView.xaml 的交互逻辑
    /// </summary>
    public partial class LogPartView : UserControl
    {
        /// <summary>
        /// 初始化日志部分视图的新实例
        /// </summary>
        public LogPartView()
        {
            InitializeComponent();
            InitializeTabItems();
        }

        /// <summary>
        /// 保存选项卡项来源属性
        /// </summary>
        public static readonly DependencyProperty TabItemsSourceProperty =
            DependencyProperty.Register("TabItemsSource", typeof(Dictionary<string, IEnumerable<object>>), typeof(LogPartView),
                new PropertyMetadata(null, OnTabItemsSourceChanged));
        /// <summary>
        /// 保存选中索引属性
        /// </summary>
        public static readonly DependencyProperty SelectedIndexProperty =
            DependencyProperty.Register("SelectedIndex", typeof(int), typeof(LogPartView), new PropertyMetadata(-1));

        /// <summary>
        /// 获取或设置选中索引
        /// </summary>
        public int SelectedIndex
        {
            get { return (int)GetValue(SelectedIndexProperty); }
            set { SetValue(SelectedIndexProperty, value); }
        }
        /// <summary>
        /// 保存字体大小索引属性
        /// </summary>
        public static readonly DependencyProperty FontSizeIndexProperty =
            DependencyProperty.Register("FontSizeIndex", typeof(int), typeof(LogPartView), new PropertyMetadata(12));

        /// <summary>
        /// 获取或设置字体大小索引
        /// </summary>
        public int FontSizeIndex
        {
            get { return (int)GetValue(FontSizeIndexProperty); }
            set { SetValue(FontSizeIndexProperty, value); }
        }
        /// <summary>
        /// 获取或设置选项卡项来源
        /// </summary>
        public Dictionary<string, IEnumerable<object>> TabItemsSource
        {
            get => (Dictionary<string, IEnumerable<object>>)GetValue(TabItemsSourceProperty);
            set => SetValue(TabItemsSourceProperty, value);
        }

        /// <summary>
        /// 处理选项卡项来源已变更事件
        /// </summary>
        /// <param name="d">数据</param>
        /// <param name="e">事件的附加数据</param>
        private static void OnTabItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var mainWindow = d as LogPartView;
            if (mainWindow != null)
            {
                mainWindow.InitializeTabItems();
            }
        }

        /// <summary>
        /// 初始化选项卡项
        /// </summary>
        private void InitializeTabItems()
        {
            //var tabControl = new TabControl();

            TabControl_.SetBinding(TabControl.SelectedIndexProperty, new Binding("SelectedIndex") { Mode = BindingMode.TwoWay });
            if (TabItemsSource != null)
            {
                foreach (var entry in TabItemsSource)
                {
                    var tabItem = new TabItem
                    {
                        FontSize = FontSizeIndex,
                        Header = entry.Key,
                        Content = CreateScrollViewerWithItemsControl(entry.Value)
                    };
                    tabItem.Style = (Style)Application.Current.FindResource("LogTabItemStyle");
                    var scrollViewer = (ScrollViewer)tabItem.Content;
                    scrollViewer.CanContentScroll = true;
                    scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
                    scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;

                    TabControl_.Items.Add(tabItem);
                }

                TabControl_.SelectedIndex = 0;
            }

            //this.Content = tabControl;
        }

        /// <summary>
        /// 创建滚动查看器包含项控件
        /// </summary>
        /// <param name="itemsSource">项来源</param>
        private UIElement CreateScrollViewerWithItemsControl(IEnumerable<object> itemsSource)
        {
            var scrollViewer = new ScrollViewer();

            var itemsControl = new ItemsControl
            {
                HorizontalContentAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                ItemsSource = itemsSource
            };

            var stackPanelFactory = new FrameworkElementFactory(typeof(StackPanel));
            stackPanelFactory.SetValue(StackPanel.OrientationProperty, Orientation.Vertical);

            var dataTemplate = new DataTemplate
            {
                DataType = typeof(LogItemModel)
            };

            var textBoxFactory = new FrameworkElementFactory(typeof(TextBox));
            textBoxFactory.Name = "txt";
            textBoxFactory.SetValue(TextBox.NameProperty, "txt");
            textBoxFactory.SetValue(TextBox.MarginProperty, new Thickness(0, 2, 0, -12));
            textBoxFactory.SetValue(TextBox.BackgroundProperty, Brushes.Transparent);
            textBoxFactory.SetValue(TextBox.HeightProperty, 12.0);
            textBoxFactory.SetValue(TextBox.BorderThicknessProperty, new Thickness(0));
            textBoxFactory.SetValue(TextBox.FontSizeProperty, 12.0);
            textBoxFactory.SetValue(TextBox.ForegroundProperty, Brushes.DarkGray);
            textBoxFactory.SetValue(TextBox.IsReadOnlyProperty, true);
            textBoxFactory.SetBinding(TextBox.TextProperty, new Binding("LogMsg") { Mode = BindingMode.OneWay });
            var triggers = new List<TriggerBase>();
            var setter = new Setter(TextBox.ForegroundProperty, Brushes.Black);
            setter.TargetName = textBoxFactory.Name;
            var setter1 = new Setter(TextBox.ForegroundProperty, Brushes.Green);
            setter1.TargetName = textBoxFactory.Name;
            var setter2 = new Setter(TextBox.ForegroundProperty, Brushes.Red);
            setter2.TargetName = textBoxFactory.Name;
            triggers.Add(new DataTrigger
            {
                Binding = new Binding("LogTyp"),
                Value = TipType.None,
                Setters = { setter }
            });
            triggers.Add(new DataTrigger
            {
                Binding = new Binding("LogTyp"),
                Value = TipType.Friendly,
                Setters = { setter1 }
            });
            triggers.Add(new DataTrigger
            {
                Binding = new Binding("LogTyp"),
                Value = TipType.Vigilant,
                Setters = { setter2 }
            });

            // 将触发器添加到 DataTemplate
            foreach (var trigger in triggers)
            {
                dataTemplate.Triggers.Add(trigger);
            }

            dataTemplate.VisualTree = textBoxFactory;

            itemsControl.ItemTemplate = dataTemplate;

            scrollViewer.Content = itemsControl;

            return scrollViewer;
        }
    }
}
