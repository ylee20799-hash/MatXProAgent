using System.Text;
using AE.MatX.Model;
using System.Diagnostics;
using WindowBusiness.Model;
using WindowBusiness.Interfaces;
using WindowBusiness.Model.LogicCommandsModel;

namespace WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock
{
    /*****************************************************************************
    ///类名称:    StartApplicationCodeBlock
    ///功能描述:  封装启动应用程序代码代码块的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装启动应用程序代码代码块的数据及相关操作
    /// </summary>
    public class StartApplicationCodeBlock : ICodeBlock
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
            DelegateCenter.StratApplication = async (exePath, IsHaveReturnValue) =>
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = exePath,
                        Arguments = "/output=detailed",
                        RedirectStandardOutput = false,
                        RedirectStandardError = false,
                        UseShellExecute = false,
                        CreateNoWindow = false
                    },
                    EnableRaisingEvents = true,
                };
                if (IsHaveReturnValue)
                {
                    process.Start();
                    await Task.Run(() => process.WaitForExit());
                    int returnValue = process.ExitCode;
                    return -1;
                }
                else
                {
                    process.Start();
                    await Task.Run(() => process.WaitForExit());
                    return -1;
                }
            };
            if (t is StartApplicationModel node)
            {
                StringBuilder sb = new();
                if (node.IsWaitForExit)
                {
                    if (node.IsHaveReturnValue)
                    {
                        sb.AppendLine($"int {node.ExeReturnValue} = await DelegateCenter.StratApplication(@\"{node.ApplicationPath}\",{node.IsHaveReturnValue.ToString().ToLower()});");
                        return sb.ToString();
                    }
                    else
                    {
                        sb.AppendLine($"  await DelegateCenter.StratApplication(@\"{node.ApplicationPath}\",{node.IsHaveReturnValue.ToString().ToLower()});");
                        return sb.ToString();
                    }
                }
                else
                {
                    sb.AppendLine($"DelegateCenter.StratApplication(@\"{node.ApplicationPath}\",{node.IsHaveReturnValue.ToString().ToLower()});");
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
