namespace AE.MatX.Startup.ViewModel.LogicCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    UserInputDialogViewModel
    ///功能描述:  提供用户输入对话框视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供用户输入对话框视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class UserInputDialogViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 初始化用户输入对话框视图模型的新实例
        /// </summary>
        public UserInputDialogViewModel()
        { }

        #region 属性

        /// <summary>
        /// 获取或设置请求关闭
        /// </summary>
        public DialogCloseListener RequestClose { get; }

        /// <summary>
        /// 用户输入变量名
        /// </summary>
        private string inPutName = string.Empty;
        /// <summary>
        /// 获取或设置内部放入名称
        /// </summary>
        public string InPutName { get => inPutName; set => SetProperty(ref inPutName, value); }

        /// <summary>
        /// 存储用户输入的值
        /// </summary>
        private string inPutValue = string.Empty;
        /// <summary>
        /// 获取或设置内部放入值
        /// </summary>
        public string InPutValue { get => inPutValue; set => SetProperty(ref inPutValue, value); }

        #endregion

        #region 命令

        /// <summary>
        /// 取消按钮
        /// </summary>
        private DelegateCommand cancelCommand;
        /// <summary>
        /// 获取或设置取消命令
        /// </summary>
        public DelegateCommand CancelCommand
        {
            get
            {
                if (cancelCommand == null)
                    cancelCommand = new DelegateCommand(CancelDialog);
                return cancelCommand;
            }
        }
        /// <summary>
        /// 同意按钮
        /// </summary>
        private DelegateCommand confirmCommand;
        /// <summary>
        /// 获取或设置确认命令
        /// </summary>
        public DelegateCommand ConfirmCommand
        {
            get
            {
                if (confirmCommand == null)
                    confirmCommand = new DelegateCommand(ConfirmDialog);
                return confirmCommand;
            }
        }

        #endregion

        #region 主要函数

        /// <summary>
        /// 判断取消对话框
        /// </summary>
        private void CancelDialog()
        {
            RequestClose.Invoke(new DialogResult(ButtonResult.Cancel));
        }
        /// <summary>
        /// 确认对话框
        /// </summary>
        private void ConfirmDialog()
        {
            DialogParameters userInfo = new DialogParameters();
            userInfo.Add("inPutName", InPutName);
            userInfo.Add("inPutValue", InPutValue);
            RequestClose.Invoke(userInfo, ButtonResult.OK);
        }
        /// <summary>
        /// 判断总线关闭对话框
        /// </summary>
        public bool CanCloseDialog()
        {
            return true;
        }

        /// <summary>
        /// 处理对话框已关闭事件
        /// </summary>
        public void OnDialogClosed()
        {
            //throw new NotImplementedException();
        }

        /// <summary>
        /// 处理对话框已打开事件
        /// </summary>
        /// <param name="parameters">参数</param>
        public void OnDialogOpened(IDialogParameters parameters)
        {
            InPutName = parameters.GetValue<string>("inPutName");
        }

        /// <summary>
        /// 显示消息
        /// </summary>
        /// <param name="obj">对象</param>
        private void ShowNews(string obj)
        {
            InPutName = obj;
        }

        #endregion

    }
}
