using AE.MatX.Model.Enums;
using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    SubroutineExecuteModel
    ///功能描述:  提供子程序执行模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供子程序执行模型的模型的数据与状态
    /// </summary>
    public class SubroutineExecuteModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化子程序执行模型的新实例
        /// </summary>
        public SubroutineExecuteModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.SubroutineExecute;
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

        private SubroutineType subroutineType = SubroutineType.None;
        /// <summary>
        /// 获取或设置子程序类型
        /// </summary>
        public SubroutineType SubroutineType
        {
            get => subroutineType;
            set
            {
                TagCallback?.Invoke(value.ToString(), TaskName);
                SetProperty(ref subroutineType, value);
            }
        }
        /// <summary>
        /// 保存名称
        /// </summary>
        private string name = string.Empty;
        /// <summary>
        /// 获取或设置任务名称
        /// </summary>
        public string TaskName
        {
            get => name; set
            {
                TagCallback?.Invoke(value, SubroutineType.ToString());
                SetProperty(ref name, value);
            }
        }
        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new SubroutineExecuteBlock(Children);
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (string.IsNullOrWhiteSpace(TaskName))
            {
                IsVerification = false;
                ErrorMsg = "TaskName must not be empty";
                return;
            }
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

    }
}
