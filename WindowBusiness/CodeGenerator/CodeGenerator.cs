using System.Text;
using WindowBusiness.Model;

namespace WindowBusiness.CodeGenerator
{
    /*****************************************************************************
    ///类名称:    CodeGenerator
    ///功能描述:  封装代码生成器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装代码生成器的数据及相关操作
    /// </summary>
    public class CodeGenerator
    {

        #region 辅助函数

        /// <summary>
        /// 根据树节点生成对应的脚本代码
        /// </summary>
        /// <param name="treeNodeBases">树形节点基类</param>
        public static string GenerateCode(IEnumerable<TreeNodeBase> treeNodeBases)
        {
            var builder = new StringBuilder();
            foreach (var treeNode in treeNodeBases)
            {
                var code = treeNode.GetCodeBlock()?.GenerateCode(treeNode);
                if (code == null) continue;
                if (treeNode.CanHaveChildren == false)
                {
                    builder.AppendLine("\tCancellationToken.ThrowIfCancellationRequested();");
                }
                foreach (var line in code.Split('\n'))
                {
                    builder.Replace("\r", "");
                    builder.Replace("\n", "");
                    builder.AppendLine(line);
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// 获取变量代码
        /// </summary>
        /// <param name="variables">变量</param>
        public static string GetVariableCode(IEnumerable<VariableModel> variables)
        {
            var builder = new StringBuilder();
            foreach (var variable in variables)
            {
                switch (variable.Type)
                {
                    case VariableType.Int:
                        if(string.IsNullOrEmpty(variable.Value))
                        { 
                            builder.AppendLine($"int {variable.Name};");
                        }
                        else
                        {
                            builder.AppendLine($"int {variable.Name} = {variable.Value};");
                        }
                        break;
                    case VariableType.Double:
                        break;
                    case VariableType.String:
                        break;
                    case VariableType.Bool:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return builder.ToString();
        }
        #endregion

    }
}
