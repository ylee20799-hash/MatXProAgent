using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.GRACommandsModel
{
    /*****************************************************************************
    ///类名称:    GetFingersModel
    ///功能描述:  提供获取夹指模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供获取夹指模型的模型的数据与状态
    /// </summary>
    public class GetFingersModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化获取夹指模型的新实例
        /// </summary>
        public GetFingersModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.GetFingers;
        }

        #region 属性

        /// <summary>
        /// 抓手类型
        /// </summary>
        private string gripperType = string.Empty;
        /// <summary>
        /// 获取或设置夹爪类型
        /// </summary>
        public string GripperType { get => gripperType; set => SetProperty(ref gripperType, value); }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new GetFingersBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (string.IsNullOrWhiteSpace(GripperType))
            {
                IsVerification = false;
                ErrorMsg = "GripperType must not be empty";
                return;
            }
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

    }
}
