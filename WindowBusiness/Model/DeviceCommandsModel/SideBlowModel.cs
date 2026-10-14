using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.DeviceCommandsModel
{
    /*****************************************************************************
    ///类名称:    SideBlowModel
    ///功能描述:  提供侧向吹气模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供侧向吹气模型的模型的数据与状态
    /// </summary>
    public class SideBlowModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化侧向吹气模型的新实例
        /// </summary>
        public SideBlowModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.SideBlowning;
        }

        #region 属性

        /// <summary>
        /// 气吹Id
        /// </summary>
        private int selectSideBlow;
        /// <summary>
        /// 获取或设置选择侧向吹气
        /// </summary>
        public int SelectSideBlow { get => selectSideBlow; set => SetProperty(ref selectSideBlow, value); }

        /// <summary>
        /// 流量
        /// </summary>
        private int flow;
        /// <summary>
        /// 获取或设置流程
        /// </summary>
        public int Flow { get => flow; set => SetProperty(ref flow, value); }

        #endregion

        #region 主要函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new SideBlowningCodeBlock();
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
