using WindowBusiness.Model;
using AE.MatX.Common.Helper;
using WindowBusiness.Utillity;

namespace AE.MatX.Startup.ViewModel.LogicCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    WaitForTimerDialogViewModel
    ///功能描述:  提供等待用于计时器对话框视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供等待用于计时器对话框视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class WaitForTimerDialogViewModel : BindableBase, IDialogAware
    {
        /// <summary>
        /// 初始化等待用于计时器对话框视图模型的新实例
        /// </summary>
        public WaitForTimerDialogViewModel()
        {
            // EventAggregatorContainer.Instance1.GetEvent<WaitForTimerEvent>().Subscribe(RemainingChanged);
        }
        #region 属性
        /// <summary>
        /// 保存取消令牌来源
        /// </summary>
        private CancellationTokenSource _cancellationTokenSource;
        /// <summary>
        /// 保存是否已关闭
        /// </summary>
        private bool _isClosed = false;
        /// <summary>
        /// 获取或设置请求关闭
        /// </summary>
        public DialogCloseListener RequestClose { get; }

        /// <summary>
        /// 计时器ID
        /// </summary>
        private int timerId;
        /// <summary>
        /// 获取或设置计时器标识
        /// </summary>
        public int TimerId { get => timerId; set => SetProperty(ref timerId, value); }

        /// <summary>
        /// 计时器倒计时
        /// </summary>
        private double remaining;
        /// <summary>
        /// 获取或设置剩余
        /// </summary>
        public double Remaining { get => remaining; set => SetProperty(ref remaining, value); }

        #endregion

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
            userInfo.Add("timerId", TimerId);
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
            EventAggregatorContainer.Instance1.GetEvent<WaitForTimerEvent>().Unsubscribe(RemainingChanged);
        }

        /// <summary>
        /// 处理对话框已打开事件
        /// </summary>
        /// <param name="parameters">参数</param>
        public void OnDialogOpened(IDialogParameters parameters)
        {
            EventAggregatorContainer.Instance1.GetEvent<WaitForTimerEvent>().Subscribe(RemainingChanged);
            TimerId = parameters.GetValue<int>("timerId");
            TimerManager.WaitForTime(TimerId);

        }

        /// <summary>
        /// 剩余已变更
        /// </summary>
        /// <param name="obj">对象</param>
        private void RemainingChanged(double obj)
        {
            Remaining = obj;
            if (Remaining <= 0.1)
            {
                MyLogHelper.Script($"计时器模块OK");
                RequestClose.Invoke(new DialogResult(ButtonResult.OK));
            }
        }
    }
}
