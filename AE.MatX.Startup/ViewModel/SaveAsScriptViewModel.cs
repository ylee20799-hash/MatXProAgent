using System.IO;
using AE.MatX.Model;
using System.Windows;
using AE.MatX.Model.Enums;
using System.Windows.Input;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    SaveAsScriptViewModel
    ///功能描述:  提供保存作为脚本视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供保存作为脚本视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class SaveAsScriptViewModel : BindableBase
    {
        /// <summary>
        /// 保存脚本名称
        /// </summary>
        private string scriptName = string.Empty;
        /// <summary>
        /// 保存当前脚本类型
        /// </summary>
        private ScriptType currentScriptType = ScriptType.None;

        /// <summary>
        /// 初始化保存作为脚本视图模型的新实例
        /// </summary>
        public SaveAsScriptViewModel()
        {
            ConfirmCommand = new DelegateCommand<Window>(Confirm);
        }

        /// <summary>
        /// 获取或设置确认命令
        /// </summary>
        public ICommand ConfirmCommand { get; }

        /// <summary>
        /// 获取或设置脚本名称
        /// </summary>
        public string ScriptName
        {
            get => scriptName;
            set => SetProperty(ref scriptName, value);
        }

        /// <summary>
        /// 获取或设置当前脚本类型
        /// </summary>
        public ScriptType CurrentScriptType
        {
            get => currentScriptType;
            set
            {
                if (SetProperty(ref currentScriptType, value))
                {
                    RaisePropertyChanged(nameof(ScriptTypeText));
                }
            }
        }

        /// <summary>
        /// 获取或设置脚本类型文本
        /// </summary>
        public string ScriptTypeText => CurrentScriptType switch
        {
            ScriptType.SmallGlass => "Small Glass Worktable",
            ScriptType.LargeGlass => "Large Glass Worktable",
            _ => CurrentScriptType.ToString()
        };

        /// <summary>
        /// 确认
        /// </summary>
        /// <param name="window">窗口</param>
        private void Confirm(Window window)
        {
            string trimmedName = ScriptName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedName))
            {
                MessageBox.Show("脚本名称不能为空");
                return;
            }

            if (trimmedName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show("脚本名称包含非法字符");
                return;
            }

            ScriptName = trimmedName;
            window.DialogResult = true;
        }
    }
}
