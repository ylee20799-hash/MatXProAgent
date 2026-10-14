using System;
using System.Windows;
using System.Globalization;
using System.Windows.Media;
using System.Windows.Controls;
using AE.MatX.Startup.Utility;
using AE.MatX.Startup.View.LogicCommandsView;
using AE.MatX.Startup.ViewModel.LogicCommandsViewModel;

namespace AE.MatX.Startup.View
{
    /*****************************************************************************
    ///类名称:    ScriptStylePreviewWindow
    ///功能描述:  使用实际命令控件展示离线脚本编辑样式，供数据库不可用时检查界面
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  增加独立样式预览入口
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    public class ScriptStylePreviewWindow : Window
    {
        /// <summary>
        /// 初始化预览窗口并加载实际命令视图
        /// </summary>
        public ScriptStylePreviewWindow()
        {
            WindowBusiness.Model.DelegateCenterUI.RefreshVariableModel += () => { };
            Title = "MatX · 脚本编辑样式预览（离线）";
            Width = 1360;
            Height = 900;
            MinWidth = 1000;
            MinHeight = 600;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Brush("#F4F7FC");
            FontFamily = new FontFamily("Microsoft YaHei UI");
            LanguageManager.RegisterResourceManager(AE.MatX.Startup.Resources.Resource1.ResourceManager);
            LanguageManager.ChangeLanguage(new CultureInfo("zh-CN"));
            var layout = new Grid();
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
            layout.ColumnDefinitions.Add(new ColumnDefinition());
            var navigation = new StackPanel();
            AddCategory(navigation, "Program", "#527CC6", new[] { "If", "Else", "Group", "Loop", "User Input", "Set Variable", "Start Timer", "Wait For Timer", "Wait", "Start Application", "Subroutine", "Subroutine Execute" });
            AddCategory(navigation, "GRA", "#168D7D", new[] { "Transfer", "Move Arm", "Get Fingers", "Gripper Switch", "Drop Fingers" });
            AddCategory(navigation, "RRA", "#B8791F", new[] { "Get Tips", "Drop Tips", "Aspirate", "Dispense", "Mix", "Move Arm" });
            AddCategory(navigation, "Device", "#7861C7", new[] { "Spin Coat Start", "Light", "Camera", "Hot Plate", "Shaker", "Sealing Film", "Air Blow", "Side Blow", "Vacuum Pump", "VCD" });
            layout.Children.Add(new ScrollViewer { Content = navigation, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            var editor = new StackPanel { Margin = new Thickness(20) };
            editor.Children.Add(new TextBlock { Text = "脚本编辑 · 样式预览", FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = Brush("#344E55"), Margin = new Thickness(0, 0, 0, 18) });
            editor.Children.Add(new TextBlock { Text = "离线预览：可检查输入与展开效果，不执行设备操作", Foreground = Brush("#687A94"), Margin = new Thickness(0, 0, 0, 14) });
            editor.Children.Add(new GroupView { DataContext = new GroupViewModel { Number = 1, Comment = "双机械臂并行：涂膜 / 真空干燥 / 退火" } });
            editor.Children.Add(new UserInputView { DataContext = new UserInputViewModel { Number = 2, InPutName = "载架层数", ExpanderTag = "用户输入载架层数（默认4层）" } });
            editor.Children.Add(new SetVariableView { DataContext = new SetVariableViewModel { Number = 3, VariableName = "吸液起始孔位", VariableValue = "A1" } });
            editor.Children.Add(new LoopView { DataContext = new LoopViewModel { Number = 4, Comment = "按载架层从上到下处理", VariableName = "层号", Iterations = "4" } });
            var scroll = new ScrollViewer { Content = editor, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto };
            Grid.SetColumn(scroll, 1);
            layout.Children.Add(scroll);
            Content = layout;
        }

        /// <summary>
        /// 创建分类标题和命令图标列表
        /// </summary>
        private void AddCategory(StackPanel panel, string title, string color, string[] commands)
        {
            panel.Children.Add(new Border { Height = 24, Background = Brush("#FFD16A"), Child = new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } });
            foreach (var command in commands)
                panel.Children.Add(new Button { Content = command, Tag = "◇", Foreground = Brush(color), Style = (Style)FindResource("NavigationButtonStyle"), IsEnabled = false });
        }

        /// <summary>
        /// 根据颜色值创建界面画刷
        /// </summary>
        private static Brush Brush(string color) => (Brush)new BrushConverter().ConvertFromString(color);
    }
}
