using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    UserInputModel
    ///功能描述:  提供用户输入模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供用户输入模型的模型的数据与状态
    /// </summary>
    public class UserInputModel : TreeNodeBase
    {
        /// <summary>
        /// 保存标签回调
        /// </summary>
        protected Action<string> TagCallback;
        /// <summary>
        /// 初始化用户输入模型的新实例
        /// </summary>
        public UserInputModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.UserInput;
        }

        #region 属性

        /// <summary>
        /// 用户输入变量名
        /// </summary>
        private string inPutName = string.Empty;
        /// <summary>
        /// 获取或设置内部放入名称
        /// </summary>
        public string InPutName
        {
            get => inPutName;
            set
            {
                TagCallback?.Invoke(value);
                if(SetProperty(ref inPutName, value.Replace("\"", "")))
                {
                    UpdateVariableModels();
                }
            }
        }

        /// <summary>
        /// 存储用户输入的值
        /// </summary>
        private string inPutValue = string.Empty;
        /// <summary>
        /// 获取或设置内部放入值
        /// </summary>
        public string InPutValue 
        { 
            get => inPutValue; 
            //set => SetProperty(ref inPutValue, value); 
            set
            {
                if (SetProperty(ref inPutValue, value))
                {
                    UpdateVariableModels();
                }
            }
        }
        //DelegateCenterUI.RefreshVariableModel.Invoke();
        #endregion   

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new UserInputCodeBlock();
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (string.IsNullOrWhiteSpace(InPutName))
            {
                IsVerification = false;
                ErrorMsg = "InPutName must not be empty";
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

        /// <summary>
        /// 更新变量模型
        /// </summary>
        private void UpdateVariableModels()
        {
           if (string.IsNullOrWhiteSpace(InPutName))
                return;
           if (string.IsNullOrWhiteSpace(InPutValue))
                return;
            DelegateCenterUI.RefreshVariableModel.Invoke();
        }

        #endregion

    }
}
