using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    WaitModel
    ///功能描述:  提供等待模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供等待模型的模型的数据与状态
    /// </summary>
    public class WaitModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化等待模型的新实例
        /// </summary>
        public WaitModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.Wait;
        }

        #region 委托功能

        /// <summary>
        /// 保存标签回调
        /// </summary>
        protected Action<int> TagCallback;

        #endregion

        #region 属性

        /// <summary>
        /// 等待时长
        /// </summary>
        private int remaining;
        /// <summary>
        /// 获取或设置剩余
        /// </summary>
        public int Remaining
        {
            get => remaining;
            set
            {
                TagCallback?.Invoke(value);
                SetProperty(ref remaining, value);
            }
        }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new WaitCodeBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (Remaining <= 0)
            {
                IsVerification = false;
                ErrorMsg = "Remaining must  be greater than 0";
                return;
            }
            ErrorMsg = "";
            IsVerification = true;

        }

        #endregion

    }
}
