using System.Text;
using WindowBusiness.Model;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Interfaces;
using WindowBusiness.Model.LogicCommandsModel;

namespace WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock
{
    /*****************************************************************************
    ///类名称:    SetVariableCodeBlock
    ///功能描述:  封装设置变量代码代码块的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设置变量代码代码块的数据及相关操作
    /// </summary>
    public class SetVariableCodeBlock : ICodeBlock
    {

        #region 属性

        /// <summary>
        /// 获取或设置是否允许包含子节点
        /// </summary>
        public bool CanHaveChildren { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 根据树节点生成对应的脚本代码
        /// </summary>
        /// <param name="t">待处理的树节点对象</param>
        public string GenerateCode<T>(T t) where T : TreeNodeBase
        {
            if (t is SetVariableModel node)
            {
                StringBuilder sb = new();
                if (int.TryParse(node.VariableValue, out int intValue))
                {
                    if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(node.VariableName))
                    {
                        sb.AppendLine($"{node.VariableName} = {intValue};");
                    }
                    else
                    {
                        sb.AppendLine($"int {node.VariableName} = {intValue};");
                        AppSession.Instance[0].ScriptContext.VariableNames.Add(node.VariableName);
                    }
                }
                else if (double.TryParse(node.VariableValue, out double doubleValue))
                {
                    if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(node.VariableName))
                    {
                        sb.AppendLine($"{node.VariableName} = {doubleValue};");
                    }
                    else
                    {
                        sb.AppendLine($"double {node.VariableName} = {doubleValue};");
                        AppSession.Instance[0].ScriptContext.VariableNames.Add(node.VariableName);
                    }
                }
                else
                {
                    if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(node.VariableName))
                    {
                        sb.AppendLine($"{node.VariableName} = \"{node.VariableValue}\";");
                    }
                    else
                    {
                        sb.AppendLine($"string {node.VariableName} = \"{node.VariableValue}\";");
                        AppSession.Instance[0].ScriptContext.VariableNames.Add(node.VariableName);
                    }
                }
                return sb.ToString();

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
