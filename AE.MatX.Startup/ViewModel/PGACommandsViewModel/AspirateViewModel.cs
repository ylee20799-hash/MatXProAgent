using System.Windows;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Startup.Library;
using System.Windows.Controls;
using WindowBusiness.Utillity;
using System.Collections.ObjectModel;
using System.Collections.ObjectModel;
using WindowBusiness.Model.PGACommandsModel;
using WindowBusiness.Model.PGACommandsModel;

namespace AE.MatX.Startup.ViewModel.PGACommandsViewModel
{
    /*****************************************************************************
    ///类名称:    AspirateViewModel
    ///功能描述:  提供吸液视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供吸液视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class AspirateViewModel : AspirateModel
    {

        /// <summary>
        /// 初始化吸液视图模型的新实例
        /// </summary>
        public AspirateViewModel()
        {
            TextBoxFocusCommand = new DelegateCommand<object>(OnTextBoxFocus);
            LostTextBoxFocusCommand = new DelegateCommand<object>(LostTextBoxFocus);
            EventAggregatorContainer.Instance3.GetEvent<MouseButtonEvent>()
                           .Subscribe(Exe4);
        }
      
        #region 属性

        /// <summary>
        /// 获取或设置焦点文本框
        /// </summary>
        public ComboBoxField FocusTextBox { get; set; }



        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置文本框焦点命令
        /// </summary>
        public ICommand TextBoxFocusCommand { get; set; }
        /// <summary>
        /// 获取或设置丢失文本框焦点命令
        /// </summary>
        public ICommand LostTextBoxFocusCommand { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 处理文本框焦点事件
        /// </summary>
        /// <param name="param">参数</param>
        private void OnTextBoxFocus(object param)
        {
            FocusTextBox = param as ComboBoxField;
        }

        /// <summary>
        /// 丢失文本框焦点
        /// </summary>
        /// <param name="param">参数</param>
        private void LostTextBoxFocus(object param)
        {
            FocusTextBox = param as ComboBoxField;
            FocusTextBox = null;
        }

        /// <summary>
        /// 执行4
        /// </summary>
        /// <param name="args">事件参数</param>
        private void Exe4(MouseButtonEventArgs args)
        {
            var component = args.Source as Border;
            if (component != null && FocusTextBox != null)
            {
                FocusTextBox.ComboBoxText = component.ToolTip?.ToString() ?? "未知组件";
            }
        }

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var GroupModel = base.Clone<AspirateViewModel>();
            GroupModel.MouseLeftCommand=new DelegateCommand<object>(GroupModel.MouseLeftButtonDownExe);
            GroupModel.SelectTipCommand = new DelegateCommand(GroupModel.UpdateTip);
            GroupModel.MouseRightCommand = new DelegateCommand<object>(GroupModel.MouseRightButtonDownExe);
            GroupModel.LoadUICommand = new DelegateCommand(GroupModel.Loaded);
            GroupModel.SelectTipCommand = new DelegateCommand(GroupModel.UpdateTip);
            GroupModel.SelectWell=new Dictionary<int, int>();
            GroupModel.SelectTips = new HashSet<int>();
            foreach (var selewell in SelectWell)
            {
                GroupModel.SelectWell[selewell.Key] = selewell.Value;
            }
            foreach (var select in SelectTips)
            {
                GroupModel.SelectTips.Add(select);
            }
            return GroupModel;
        }

        #endregion

    }
}
