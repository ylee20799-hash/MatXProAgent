using System.Text.RegularExpressions;

namespace AE.MatX.Utility
{
    /*****************************************************************************
    ///类名称:    ExpressionValidator
    ///功能描述:  提供表达式校验工具的数据校验
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供表达式校验工具的数据校验
    /// </summary>
    public class ExpressionValidator
    {
        // 严格定义各部分模式
        /// <summary>
        /// 保存变量模式
        /// </summary>
        private const string VariablePattern = @"[a-zA-Z_][a-zA-Z0-9_]*";
        /// <summary>
        /// 保存编号模式
        /// </summary>
        private const string NumberPattern = @"-?\d+(?:\.\d+)?";
        /// <summary>
        /// 保存操作符模式
        /// </summary>
        private const string OperatorPattern = @"[\+\-\*/%]|==|!=|<=|>=|<|>";

        // 组合成严格表达式模式（修复括号处理）
        /// <summary>
        /// 保存严格模式
        /// </summary>
        private static readonly string StrictPattern = $@"
        ^\s*
        (
            (\({VariablePattern}\)|\({NumberPattern}\))  # 带括号的变量或数字
            |({VariablePattern})      # 变量名
            |({NumberPattern})      # 数值
            |(\()                   # 开括号
        )
        (
            \s* 
            ({OperatorPattern})     # 运算符
            \s* 
            (
                ({VariablePattern}\)|{NumberPattern}\)) # 带括号的变量或数字
                |({VariablePattern})
                |({NumberPattern})
                |(\))               # 闭括号
            )
            \s*
        )*
        (
            (\))                   # 允许以闭括号结尾
            |\s*                   # 或仅空格
        )?$";

        /// <summary>
        /// 保存严格正则表达式
        /// </summary>
        private static readonly Regex StrictRegex = new Regex(StrictPattern,
            RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);

        /// <summary>
        /// 判断是否有效表达式
        /// </summary>
        /// <param name="input">输入</param>
        public static bool IsValidExpression(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            // 检查整体结构
            if (!StrictRegex.IsMatch(input))
                return false;

            // 检查括号平衡
            return HasBalancedParentheses(input);
        }

        /// <summary>
        /// 判断是否包含平衡圆括号
        /// </summary>
        /// <param name="input">输入</param>
        private static bool HasBalancedParentheses(string input)
        {
            int balance = 0;
            foreach (char c in input)
            {
                if (c == '(') balance++;
                if (c == ')') balance--;
                if (balance < 0) return false;
            }
            return balance == 0;
        }
    }
}
