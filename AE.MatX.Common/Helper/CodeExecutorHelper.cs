using AE.MatX.Model;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.CodeAnalysis.CSharp.Scripting;

namespace AE.MatX.Common.Helper
{
    /*****************************************************************************
    ///类名称:    CodeExecutorHelper
    ///功能描述:  提供代码执行器辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供代码执行器辅助工具的辅助操作
    /// </summary>
    public class CodeExecutorHelper
    {
        /// <summary>
        /// 保存脚本选项
        /// </summary>
        private ScriptOptions _scriptOptions;
        /// <summary>
        /// 保存取消令牌源
        /// </summary>
        private CancellationTokenSource cts;
        /// <summary>
        /// 初始化代码执行器辅助工具的新实例
        /// </summary>
        public CodeExecutorHelper()
        {
            //_scriptOptions = scriptOptions;
            // 配置脚本选项
            _scriptOptions = ScriptOptions.Default
                .WithReferences(
                    typeof(System.Object).Assembly,    // mscorlib
                    typeof(System.Console).Assembly,  // System.Console
                    typeof(System.Linq.Enumerable).Assembly,// System.Linq
                    typeof(Enumerable).Assembly,// System.Linq
                    typeof(Task).Assembly,// System.Linq
                    typeof(Thread).Assembly,
                // WindowBusiness.CodeGenerator
                typeof(DelegateCenter).Assembly // System.Linq
                                                //typeof(Your.Device.Namespace.DeviceManager).Assembly  // 你的设备管理程序集
                )
                .WithImports(
                    "System",
                    "System.Collections.Generic",
                    "System.Linq",
                    "AE.MatX.Model",
                    "System.Threading.Tasks",
                    "System.Threading",
                    "System.Diagnostics");
        }

        #region 主要函数

        /// <summary>
        /// 执行异步
        /// </summary>
        /// <param name="generatedCode">已生成代码</param>
        public async Task<ExecutionResult> ExecuteAsync(string generatedCode)
        {
            try
            {
                // 提取Execute方法体
                //var methodBody = ExtractExecuteMethodBody(generatedCode);
                cts = new CancellationTokenSource();
                //创建脚本
                var script = CSharpScript.Create(generatedCode, _scriptOptions, globalsType: typeof(ScriptGlobals));

                // 运行脚本
                var globals = new ScriptGlobals { CancellationToken = cts.Token };
                await script.RunAsync(globals);
                return new ExecutionResult { IsSuccess = true };
            }
            catch (CompilationErrorException ex)
            {
                return new ExecutionResult
                {
                    IsSuccess = false,
                    Errors = ex.Diagnostics.Select(d => d.ToString()).ToArray()
                };
            }
            catch (Exception ex)
            {
                return new ExecutionResult
                {
                    IsSuccess = false,
                    Errors = new[] { ex.Message }
                };
            }
        }

        /// <summary>
        /// 停止执行
        /// </summary>
        public void StopExecute()
        {
            cts?.Cancel();
        }

        #endregion

    }

    #region 辅助类

    /*****************************************************************************
    ///类名称:    ScriptGlobals
    ///功能描述:  封装脚本全局变量的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装脚本全局变量的数据及相关操作
    /// </summary>
    public class ScriptGlobals
    {
        /// <summary>
        /// 获取或设置取消令牌
        /// </summary>
        public CancellationToken CancellationToken { get; set; }
    }

    /*****************************************************************************
    ///类名称:    ExecutionResult
    ///功能描述:  封装执行结果的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装执行结果的数据及相关操作
    /// </summary>
    public class ExecutionResult
    {
        /// <summary>
        /// 获取或设置是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 获取或设置错误
        /// </summary>
        public string[] Errors { get; set; }
    }

    #endregion

}
