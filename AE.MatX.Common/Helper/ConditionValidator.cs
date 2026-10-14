using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CSharp.Scripting;

namespace AE.MatX.Common.Helper
{
    /*****************************************************************************
    ///类名称:    ConditionValidator
    ///功能描述:  提供条件校验器的数据校验
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供条件校验器的数据校验
    /// </summary>
    public class ConditionValidator
    {

        /// <summary>
        /// 保存比较
        /// </summary>
        private static readonly string[] comparisons = new string[] { "==", "!=", "<", ">", "<=", ">=", "=" };

        #region 主要函数

        /// <summary>
        /// 判断是否有效条件条件
        /// </summary>
        /// <param name="condition">条件</param>
        public static bool IsValidIfCondition(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
            {
                return false;
            }

            try
            {
                string[] parts = Regex.Split(condition, @"[^a-zA-Z]+").Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
                foreach (var part in parts)
                {
                    condition = condition.Replace(part, "a");
                }
                string scriptCode = $@"
                    int a = 1;
                    bool result = {condition};
                    result";
                // 创建一个包含所有可能使用类型的脚本选项
                var options = ScriptOptions.Default
                    .WithImports("System")
                    .WithReferences(typeof(object).Assembly); // 添加基本程序集引用

                // 创建脚本并编译
                var script = CSharpScript.Create<bool>(scriptCode, options);
                var compilation = script.GetCompilation();

                // 检查编译错误
                var errors = compilation.GetDiagnostics()
                    .Where(d => d.Severity == DiagnosticSeverity.Error)
                    .ToList();

                if (errors.Any())
                {
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 判断是否有效字符串
        /// </summary>
        /// <param name="input">输入</param>
        public static bool IsValidString(string input)
        {
            // 正则表达式解释：
            // ^[a-zA-Z]   - 必须以字母开头
            // [a-zA-Z0-9_]* - 后面可以跟任意数量的字母、数字或下划线
            // $           - 字符串结束
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }
            return Regex.IsMatch(input, @"^[a-zA-Z][a-zA-Z0-9_]*$");
        }

        // 更简单的版本，使用脚本引擎
        /// <summary>
        /// 判断是否有效条件
        /// </summary>
        /// <param name="condition">条件</param>
        public static bool IsValidCondition(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
            {
                return false;
            }

            try
            {
                // 尝试将条件包装在一个if语句中并解析
                string code = $"if({condition}) {{ }}";

                // 使用Roslyn解析语法树
                var syntaxTree = CSharpSyntaxTree.ParseText(code);
                var compilation = CSharpCompilation.Create("Temp")
                    .AddReferences(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
                    .AddSyntaxTrees(syntaxTree);

                var semanticModel = compilation.GetSemanticModel(syntaxTree);

                // 获取if语句的条件表达式
                var ifStatement = syntaxTree.GetRoot().DescendantNodes()
                    .OfType<IfStatementSyntax>()
                    .FirstOrDefault();

                if (ifStatement == null)
                {
                    return false;
                }
                // 获取条件表达式的类型信息
                var typeInfo = semanticModel.GetTypeInfo(ifStatement.Condition);
                if (typeInfo.Type?.SpecialType == SpecialType.System_Boolean)
                {
                    string s = ifStatement.ToString();
                    if (!s.EndsWith($"{{ }}"))
                    {
                        return false;
                    }

                    string s1 = "";
                    if (s.StartsWith("if"))
                    {
                        s1 = s.Split(')').First();
                    }
                    else
                    {
                        var ss = s.Split(')');
                        s1 = ss[ss.Length - 2];
                    }
                    foreach (var comparison in comparisons)
                    {
                        if (s1.Trim().EndsWith(comparison))
                        {
                            return false;
                        }
                    }
                }
                // 检查类型是否为bool
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 判断是否有效整数表达式
        /// </summary>
        /// <param name="expression">表达式</param>
        public static bool IsValidIntExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return false;
            }

            try
            {
                // 替换所有标识符为统一变量名
                string[] parts = Regex.Split(expression, @"[^a-zA-Z_]+")
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToArray();

                foreach (var part in parts)
                {
                    expression = expression.Replace(part, "a");
                }

                // 构建脚本代码
                string scriptCode = $@"
            int a = 1;  // 提供默认整数值
            int result = {expression};  // 尝试将表达式赋值给int变量
            return result;";

                // 配置脚本选项
                var options = ScriptOptions.Default
                    .WithImports("System")
                    .WithReferences(typeof(object).Assembly);

                // 创建脚本并编译
                var script = CSharpScript.Create<int>(scriptCode, options);
                var compilation = script.GetCompilation();

                // 检查编译错误
                var errors = compilation.GetDiagnostics()
                    .Where(d => d.Severity == DiagnosticSeverity.Error)
                    .ToList();

                return !errors.Any();
            }
            catch
            {
                return false;
            }
        }

        #endregion

    }
}
