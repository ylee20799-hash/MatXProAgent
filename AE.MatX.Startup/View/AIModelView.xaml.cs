using System.Windows;
using WindowBusiness.Model;
using HandyControl.Controls;
using System.Windows.Controls;
using System.Windows.Threading;

namespace AE.MatX.Startup.View
{
    /*****************************************************************************
    ///类名称:    AIModelView
    ///功能描述:  RecipeView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// RecipeView.xaml 的交互逻辑
    /// </summary>
    public partial class AIModelView : UserControl
    {

        /*****************************************************************************
        ///类名称:    ItemModel
        ///功能描述:  提供项模型的模型的数据与状态
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 提供项模型的模型的数据与状态
        /// </summary>
        public class ItemModel
        {
            /// <summary>
            /// 获取或设置编号
            /// </summary>
            public int Number { get; set; }
            /// <summary>
            /// 获取或设置显示文本
            /// </summary>
            public string DisplayText => $"第 {Number} 行";
        }


        /// <summary>
        /// 初始化智能调度模型视图的新实例
        /// </summary>
        public AIModelView()
        {
            InitializeComponent();

        }

        /// <summary>
        /// 列表框选择已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (listBox.SelectedItem is ItemModel item)
            //{
            //    textBlock.Text = $"第 {item.Number} 行";
            //}
        }

        /// <summary>
        /// 菜单项响应点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            DelegateCenterUI.ChangeContent(UiCache.CacheContentSelect);
        }

        /// <summary>
        /// 切换按钮点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
        //    DispatcherTimer timer = new DispatcherTimer();
        //    timer.Interval = TimeSpan.FromMilliseconds(30); // 每30ms移动一次
        //    timer.Tick += (s, e) =>
        //    {
        //        // 每次移动2个单位
        //        if (myScrollViewer.HorizontalOffset < myScrollViewer.ScrollableWidth)
        //        {
        //            myScrollViewer.ScrollToHorizontalOffset(myScrollViewer.HorizontalOffset + 2.5);
        //        }
        //        else
        //        {
        //            timer.Stop(); // 到头了就停止
        //        }
        //    };
        //    timer.Start();
        //}

        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    DispatcherTimer timer = new DispatcherTimer();
        //    DispatcherTimer timer1 = new DispatcherTimer();
        //    timer1.Interval = TimeSpan.FromMilliseconds(30); // 每30ms移动一次
        //    timer1.Tick += (s, e) =>
        //    {
        //        // 每次移动2个单位
        //        if (myScrollViewer.HorizontalOffset <= myScrollViewer.ScrollableWidth)
        //        {
        //            myScrollViewer.ScrollToHorizontalOffset(myScrollViewer.HorizontalOffset - 10);
        //        }
        //         if (myScrollViewer.HorizontalOffset <= 5)
        //        {
        //            timer1.Stop();
                   
        //        }
        //    };
        //    timer.Interval = TimeSpan.FromMilliseconds(30); // 每30ms移动一次
        //    timer.Tick += (s, e) =>
        //    {
        //        // 每次移动2个单位
        //        if (myScrollViewer.HorizontalOffset < myScrollViewer.ScrollableWidth)
        //        {
        //            myScrollViewer.ScrollToHorizontalOffset(myScrollViewer.HorizontalOffset + 5);
        //        }
        //        else
        //        {
        //            timer.Stop();
        //            if (!timer.IsEnabled)
        //            {
        //                Thread.Sleep(500);
        //                timer1.Start();
        //            }
        //        }
        //    };
        //    timer.Start();
          
               
            
           
        }
    }
}
