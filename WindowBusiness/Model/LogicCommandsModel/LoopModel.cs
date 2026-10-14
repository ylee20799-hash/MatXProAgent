using WindowBusiness.Enums;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    LoopModel
    ///功能描述:  提供循环模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供循环模型的模型的数据与状态
    /// </summary>
    public class LoopModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化循环模型的新实例
        /// </summary>
        public LoopModel()
        {
            CanHaveChildren = true;
            CommandType = CommandsTypeEnum.Loop;
        }

        #region 委托功能

        /// <summary>
        /// 保存标签回调
        /// </summary>
        protected Action<string> TagCallback;

        #endregion

        #region 属性

        /// <summary>
        /// 保存注释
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
                TagCallback?.Invoke(value);
                SetProperty(ref comment, value.Replace("\"", ""));
            }
        }

        /// <summary>
        /// 循环次数
        /// </summary>
        private string iterations = string.Empty;
        /// <summary>
        /// 获取或设置密钥派生的迭代次数
        /// </summary>
        public string Iterations 
        { 
            get => iterations;
            //set => SetProperty(ref iterations, value); 
            set
            {
                if (SetProperty(ref iterations, value))
                {
                    UpdateVariableModels();
                }
            }
        }

        /// <summary>
        /// 循环变量名
        /// </summary>
        private string? variableName;
        /// <summary>
        /// 获取或设置变量名称
        /// </summary>
        public string? VariableName 
        { 
            get =>  variableName; 
            //set => SetProperty(ref variableName, value); 
            set
            {
                if(SetProperty(ref variableName, value))
                {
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
            ICodeBlock codeBlock = new LoopCodeBlock(Children);
            codeBlock.CanHaveChildren = CanHaveChildren;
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
            if (string.IsNullOrWhiteSpace(Iterations))
            {
                IsVerification = false;
                ErrorMsg = "Iterations must not be empty";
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
            if (string.IsNullOrWhiteSpace(VariableName))
                return;
            if (string.IsNullOrWhiteSpace(Iterations))
                return;
            DelegateCenterUI.RefreshVariableModel.Invoke();
        }
        #endregion

    }
}
