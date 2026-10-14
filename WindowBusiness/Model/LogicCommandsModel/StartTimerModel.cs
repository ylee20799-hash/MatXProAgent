using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    StartTimerModel
    ///功能描述:  提供启动计时器模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供启动计时器模型的模型的数据与状态
    /// </summary>
    public class StartTimerModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化启动计时器模型的新实例
        /// </summary>
        public StartTimerModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.StartTimer;
        }

        #region 委托功能

        /// <summary>
        /// 保存标签回调
        /// </summary>
        protected Action<string, int> TagCallback;

        #endregion

        #region 属性

        /// <summary>
        /// 计时器编号
        /// </summary>
        private string timerId = string.Empty;
        /// <summary>
        /// 获取或设置计时器标识
        /// </summary>
        public string TimerId
        {
            get => timerId;
            set
            {
                TagCallback?.Invoke(value, TimerInterval);
                SetProperty(ref timerId, value);
                DelegateCenterUI.RefreshTimekNames?.Invoke();
            }
        }
        /// <summary>
        /// 计时器时间
        /// </summary>
        private int timerTime;
        /// <summary>
        /// 获取或设置计时器间隔
        /// </summary>
        public int TimerInterval
        {
            get => timerTime;
            set
            {
                TagCallback?.Invoke(TimerId, value);
                SetProperty(ref timerTime, value);
            }
        }
        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new StartTimerCodeBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (string.IsNullOrWhiteSpace(TimerId))
            {
                IsVerification = false;
                ErrorMsg = "TimerId must not be empty";
                return;
            }
            if (TimerInterval <= 0)
            {
                IsVerification = false;
                ErrorMsg = "TimerInterval must  be greater than 0";
                return;
            }
            if (IsHasError)
            {
                IsVerification = false;
                return;
            }
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

    }
}
