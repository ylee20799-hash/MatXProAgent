using System.Text;
using WindowBusiness.Model;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;
using WindowBusiness.Model.LogicCommandsModel;

namespace WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock
{
    /*****************************************************************************
    ///类名称:    LoopCodeBlock
    ///功能描述:  封装循环代码代码块的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装循环代码代码块的数据及相关操作
    /// </summary>
    public class LoopCodeBlock : ICodeBlock
    {

        /// <summary>
        /// 初始化循环代码代码块的新实例
        /// </summary>
        /// <param name="_children">子节点</param>
        public LoopCodeBlock(ObservableCollection<TreeNodeBase> _children)
        {
            children = _children;
        }

        #region 属性

        /// <summary>
        /// 获取或设置是否允许包含子节点
        /// </summary>
        public bool CanHaveChildren { get; set; }
        /// <summary>
        /// 保存子节点
        /// </summary>
        private readonly ObservableCollection<TreeNodeBase> children;

        #endregion

        #region 主要函数

        /// <summary>
        /// 根据树节点生成对应的脚本代码
        /// </summary>
        /// <param name="t">待处理的树节点对象</param>
        public string GenerateCode<T>(T t) where T : TreeNodeBase
        {
            if (t is LoopModel node)
            {
                if (CanHaveChildren)
                {
                    StringBuilder sb = new();
                    if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(node.VariableName))
                    {
                        sb.AppendLine($"for ({node.VariableName} = 1; {node.VariableName} <= {node.Iterations}; {node.VariableName}++)");
                        sb.AppendLine("{");
                        if (children.Any())
                            sb.Append("    " + CodeGenerator.GenerateCode(children).Replace("\n", "\n "));
                        sb.AppendLine("}");
                    }
                    else
                    {
                        sb.AppendLine($"for (int {node.VariableName} = 1; {node.VariableName} <= {node.Iterations}; {node.VariableName}++)");
                        sb.AppendLine("{");
                        if (children.Any())
                            sb.Append("    " + CodeGenerator.GenerateCode(children).Replace("\n", "\n "));
                        sb.AppendLine("}");
                    }
                    return sb.ToString();

                }
            }
            return null;
        }

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public ICodeBlock? Clone()
        {
            return MemberwiseClone() as ICodeBlock;
        }

        #endregion

    }
}
