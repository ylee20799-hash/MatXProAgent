using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{

    /*****************************************************************************
    ///类名称:    GroupModel
    ///功能描述:  提供分组模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供分组模型的模型的数据与状态
    /// </summary>
    public class GroupModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化分组模型的新实例
        /// </summary>
        public GroupModel()
        {
            CanHaveChildren = true;
            CommandType = Enums.CommandsTypeEnum.Group;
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

        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new GroupCodeBlock(Children);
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
