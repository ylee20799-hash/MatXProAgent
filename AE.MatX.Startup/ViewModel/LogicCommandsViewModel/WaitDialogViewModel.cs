using WindowBusiness.Model;
using WindowBusiness.Utillity;

namespace AE.MatX.Startup.ViewModel.LogicCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    WaitDialogViewModel
    ///功能描述:  提供等待对话框视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供等待对话框视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class WaitDialogViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 初始化等待对话框视图模型的新实例
        /// </summary>
        public WaitDialogViewModel()
        {
            // EventAggregatorContainer.Instance1.GetEvent<WaitTimerEvent>().Subscribe(RemainingChanged);
        }

        #region 属性

        /// <summary>
        /// 获取或设置请求关闭
        /// </summary>
        public DialogCloseListener RequestClose { get; }

        /// <summary>
        /// 计时器倒计时
        /// </summary>
        private double remaining;
        /// <summary>
        /// 获取或设置剩余
        /// </summary>
        public double Remaining { get => remaining; set => SetProperty(ref remaining, value); }

        /// <summary>
        /// 保存等待时间
        /// </summary>
        public int waitTime;
        /// <summary>
        /// 获取或设置等待时间
        /// </summary>
        public int WaitTime { get => waitTime; set => SetProperty(ref waitTime, value); }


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
            userInfo.Add("remaining", Remaining);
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
            EventAggregatorContainer.Instance1.GetEvent<WaitTimerEvent>().Unsubscribe(RemainingChanged);
        }

        /// <summary>
        /// 处理对话框已打开事件
        /// </summary>
        /// <param name="parameters">参数</param>
        public void OnDialogOpened(IDialogParameters parameters)
        {
            WaitTime = parameters.GetValue<int>("waitTime");
            EventAggregatorContainer.Instance1.GetEvent<WaitTimerEvent>().Subscribe(RemainingChanged);
            TimerManager.Wait(WaitTime);
        }

        /// <summary>
        /// 剩余已变更
        /// </summary>
        /// <param name="obj">对象</param>
        private void RemainingChanged(double obj)
        {
            Remaining = obj;
            if (Remaining <= 0)
            {
                RequestClose.Invoke(ButtonResult.OK);
            }
        }

        #endregion

    }
}
