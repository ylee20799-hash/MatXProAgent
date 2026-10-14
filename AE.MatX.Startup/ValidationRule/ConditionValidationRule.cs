using System.Globalization;
using WindowBusiness.Model;
using AE.MatX.Common.Helper;
using Microsoft.CodeAnalysis;
using System.Windows.Controls;
using AE.MatX.Common.DataCenter;
using System.Text.RegularExpressions;

namespace AE.MatX.Startup.ValidationRule
{
    /*****************************************************************************
    ///类名称:    ConditionValidationRule
    ///功能描述:  封装条件验证规则的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装条件验证规则的数据及相关操作
    /// </summary>
    public class ConditionValidationRule : System.Windows.Controls.ValidationRule
    {

        #region 属性

        /// <summary>
        /// 获取或设置所属用户
        /// </summary>
        public UserControl Owner { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 验证
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="cultureInfo">区域与语言设置信息</param>
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string condition = value as string;
            TreeNodeBase treeNode = null;
            if (Owner.DataContext is TreeNodeBase)
            {
                treeNode = Owner.DataContext as TreeNodeBase;
            }
            if (string.IsNullOrWhiteSpace(condition))
            {
                if (treeNode is not null)
                {
                    treeNode.IsHasError = true;
                    treeNode.ErrorMsg = "请输入条件表达式";
                }
                return new ValidationResult(false, "请输入条件表达式");
            }
            try
            {
                bool isValidIfCondition = ConditionValidator.IsValidIfCondition(condition);
                // 检查是否为bool类型
                if (!isValidIfCondition)
                {
                    if (treeNode is not null)
                    {
                        treeNode.IsHasError = true;
                        treeNode.ErrorMsg = "条件表达式必须返回布尔值(true/false)";
                    }
                    return new ValidationResult(false, "条件表达式必须返回布尔值(true/false)");
                }
                string[] parts = Regex.Split(condition, @"[^a-zA-Z]+").Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
                foreach (var part in parts)
                {
                    if (!double.TryParse(part, out _))
                    {
                        if (!AppSession.Instance[0].ScriptContext.VariableNames.Contains(part))
                        {
                            if (treeNode is not null)
                            {
                                treeNode.IsHasError = true;
                                treeNode.ErrorMsg = "变量不存在";
                            }
                            return new ValidationResult(false, "变量不存在");
                        }
                    }
                }
                if (treeNode is not null)
                {
                    treeNode.IsHasError = false;
                    treeNode.ErrorMsg = "";
                }
                return ValidationResult.ValidResult;
            }
            catch (Exception ex)
            {
                if (treeNode is not null)
                {
                    treeNode.IsHasError = true;
                    treeNode.ErrorMsg = $"无效的条件表达式: {ex.Message}";
                }
                return new ValidationResult(false, $"无效的条件表达式: {ex.Message}");
            }
        }

        #endregion

    }
}
