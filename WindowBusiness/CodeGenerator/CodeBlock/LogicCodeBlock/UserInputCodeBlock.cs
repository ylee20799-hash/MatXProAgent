using System.Text;
using AE.MatX.Model;
using WindowBusiness.Model;
using WindowBusiness.Utillity;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Interfaces;
using WindowBusiness.Model.LogicCommandsModel;

namespace WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock
{
    /*****************************************************************************
    ///类名称:    UserInputCodeBlock
    ///功能描述:  封装用户输入代码代码块的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装用户输入代码代码块的数据及相关操作
    /// </summary>
    public class UserInputCodeBlock : ICodeBlock
    {

        #region 属性

        /// <summary>
        /// 获取或设置是否允许包含子节点
        /// </summary>
        public bool CanHaveChildren { get; set; }

        #endregion

        #region 辅助函数    


        /// <summary>
        /// 根据树节点生成对应的脚本代码
        /// </summary>
        /// <param name="t">待处理的树节点对象</param>
        public string GenerateCode<T>(T t) where T : TreeNodeBase
        {
            if (t is UserInputModel node)
            {
                EventAggregatorContainer.Instance
                             .GetEvent<UserInputEvent>()
                             .Subscribe((string obj) => node.InPutValue = obj);
                DelegateCenter.UserInput(node.InPutName);
                StringBuilder sb = new();
                if (int.TryParse(node.InPutValue, out int intValue))
                {
                    if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(node.InPutName))
                    {
                        sb.AppendLine($"{node.InPutName} = {intValue};");
                    }
                    else
                    {
                        sb.AppendLine($"int {node.InPutName} = {intValue};");
                        AppSession.Instance[0].ScriptContext.VariableNames.Add(node.InPutName);
                    }
                }
                else if (double.TryParse(node.InPutValue, out double doubleValue))
                {
                    if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(node.InPutName))
                    {
                        sb.AppendLine($"{node.InPutName} = {doubleValue};");
                    }
                    else
                    {
                        sb.AppendLine($"double {node.InPutName} = {doubleValue};");
                        AppSession.Instance[0].ScriptContext.VariableNames.Add(node.InPutName);
                    }
                }
                else
                {
                    if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(node.InPutName))
                    {
                        sb.AppendLine($"{node.InPutName} = \"{node.InPutValue}\";");
                    }
                    else
                    {
                        sb.AppendLine($"string {node.InPutName} = \"{node.InPutValue}\";");
                        AppSession.Instance[0].ScriptContext.VariableNames.Add(node.InPutName);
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
