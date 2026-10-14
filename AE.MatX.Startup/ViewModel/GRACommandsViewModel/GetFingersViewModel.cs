using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Startup.Library;
using System.Windows.Controls;
using WindowBusiness.Utillity;
using WindowBusiness.Model.GRACommandsModel;

namespace AE.MatX.Startup.ViewModel.GRACommandsViewModel
{
    /*****************************************************************************
    ///类名称:    GetFingersViewModel
    ///功能描述:  提供获取夹指视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供获取夹指视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class GetFingersViewModel : GetFingersModel
    {

        /// <summary>
        /// 初始化获取夹指视图模型的新实例
        /// </summary>
        public GetFingersViewModel()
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
        public InputField FocusTextBox { get; set; }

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
            FocusTextBox = param as InputField;
        }

        /// <summary>
        /// 丢失文本框焦点
        /// </summary>
        /// <param name="param">参数</param>
        private void LostTextBoxFocus(object param)
        {
            FocusTextBox = param as InputField;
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
                FocusTextBox.Text = component.ToolTip?.ToString() ?? "未知组件";
                FocusTextBox = null;
            }
        }

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var model = base.Clone<GetFingersViewModel>();
            return model;
        }

        #endregion

    }
}
