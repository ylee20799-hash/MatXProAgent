using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.GRACommandsModel
{
    /*****************************************************************************
    ///类名称:    GRAMoveArmModel
    ///功能描述:  提供图形移动机械臂模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供图形移动机械臂模型的模型的数据与状态
    /// </summary>
    public class GRAMoveArmModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化图形移动机械臂模型的新实例
        /// </summary>
        public GRAMoveArmModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.GRAMoveArm;
        }

        #region 属性

        /// <summary>
        /// 移动的位置
        /// </summary>
        private string labWareName = string.Empty;
        /// <summary>
        /// 获取或设置实验器皿名称
        /// </summary>
        public string LabWareName { get => labWareName; set => SetProperty(ref labWareName, value); }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new GRAMoveArmBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (string.IsNullOrWhiteSpace(LabWareName))
            {
                IsVerification = false;
                ErrorMsg = "LabWareName must not be empty";
                return;
            }
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

    }
}
