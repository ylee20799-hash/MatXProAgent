using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    SubroutineModel
    ///功能描述:  提供子程序模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供子程序模型的模型的数据与状态
    /// </summary>
    public class SubroutineModel : TreeNodeBase
    {

        /// <summary>
        /// 保存标签回调
        /// </summary>
        protected Action<string, string> TagCallback;
        #region 辅助函数

        /// <summary>
        /// 初始化子程序模型的新实例
        /// </summary>
        public SubroutineModel()
        {
            CanHaveChildren = true;
            CommandType = CommandsTypeEnum.Subroutine;
        }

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
                TagCallback?.Invoke(value, Name);
                SetProperty(ref comment, value.Replace("\"", ""));
            }
        }
        /// <summary>
        /// 保存名称
        /// </summary>
        private string name = string.Empty;
        /// <summary>
        /// 保存或提供名称
        /// </summary>
        public string Name
        {
            get => name; set
            {
                TagCallback?.Invoke(Comment, value);
                SetProperty(ref name, value.Replace("\"", ""));
                DelegateCenterUI.RefreshTaskNames?.Invoke();
            }
        }
        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new SubroutineCodeBlock(Children);
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }


        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                IsVerification = false;
                ErrorMsg = "Name must not be empty";
                return;
            }
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

        #endregion

    }
}
