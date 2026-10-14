using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    SetVariableModel
    ///功能描述:  提供设置变量模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供设置变量模型的模型的数据与状态
    /// </summary>
    public class SetVariableModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化设置变量模型的新实例
        /// </summary>
        public SetVariableModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.SetVariable;
        }

        #region 委托功能

        /// <summary>
        /// 保存标签回调
        /// </summary>
        protected Action<string, string> TagCallback;

        #endregion

        #region 属性
        /// <summary>
        /// 定义变量名
        /// </summary>
        private string variableName = string.Empty;
        /// <summary>
        /// 获取或设置变量名称
        /// </summary>
        public string VariableName
        {
            get => variableName;
            set
            {
                if (SetProperty(ref variableName, value))
                {
                   TagCallback?.Invoke(value, VariableValue);
                    UpdateVariableModels();
                }
            }
        }
        /// <summary>
        /// 定义变量值
        /// </summary>
        private string variableValue = string.Empty;
        /// <summary>
        /// 获取或设置变量值
        /// </summary>
        public string VariableValue
        {
            get => variableValue;
            set
            {
                
                if (SetProperty(ref variableValue, value))
                {
                    TagCallback?.Invoke(VariableName, value);
                    UpdateVariableModels();
                }
            }
        }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new SetVariableCodeBlock();
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (string.IsNullOrWhiteSpace(VariableName))
            {
                IsVerification = false;
                ErrorMsg = "VariableName must not be empty";
                return;
            }
            if (!int.TryParse(VariableValue, out _))
            {
                IsVerification = false;
                ErrorMsg = "VariableValue format error";
                return;
            }
            if (string.IsNullOrWhiteSpace(VariableValue))
            {
                IsVerification = false;
                ErrorMsg = "VariableValue must not be empty";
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
            if(string.IsNullOrWhiteSpace(VariableName))
                return;
            if (string.IsNullOrWhiteSpace(VariableValue))
                return;
            
                DelegateCenterUI.RefreshVariableModel.Invoke();
            
        }
        #endregion

    }
}
