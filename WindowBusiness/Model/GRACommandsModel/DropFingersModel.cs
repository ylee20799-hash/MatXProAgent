using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.GRACommandsModel
{
    /*****************************************************************************
    ///类名称:    DropFingersModel
    ///功能描述:  提供释放夹指模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供释放夹指模型的模型的数据与状态
    /// </summary>
    public class DropFingersModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化释放夹指模型的新实例
        /// </summary>
        public DropFingersModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.DropFingers;
        }

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new DropFingersBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {

        }

        #endregion

    }
}
