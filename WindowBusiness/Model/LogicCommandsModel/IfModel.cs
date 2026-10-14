using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    IfModel
    ///功能描述:  提供条件模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供条件模型的模型的数据与状态
    /// </summary>
    public class IfModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化条件模型的新实例
        /// </summary>
        public IfModel()
        {
            CanHaveChildren = true;
            CommandType = CommandsTypeEnum.If;
        }

        #region 委托功能

        /// <summary>
        /// 保存标签回调
        /// </summary>
        protected Action<string, string> TagCallback;

        #endregion

        #region 属性

        /// <summary>
        /// If判断条件
        /// </summary>

        private string comment = string.Empty;
        /// <summary>
        /// 获取或设置注释
        /// </summary>
        public string Comment
        {
            get => comment;
            set
            {
                TagCallback?.Invoke(value, Condition);
                SetProperty(ref comment, value.Replace("\"", ""));
            }
        }
        /// <summary>
        /// 保存条件
        /// </summary>
        private string condition = string.Empty;
        /// <summary>
        /// 获取或设置条件
        /// </summary>
        public string Condition
        {
            get => condition; set
            {
                TagCallback?.Invoke(Comment, value);
                SetProperty(ref condition, value.Replace("\"", ""));
            }
        }
        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new IfCodeBlock(Children);
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }


        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (string.IsNullOrWhiteSpace(Condition))
            {
                IsVerification = false;
                ErrorMsg = "Condition must not be empty";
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
