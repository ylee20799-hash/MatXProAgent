using AE.MatX.Model;
using System.Windows;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Service.Register;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    NewScriptViewModel
    ///功能描述:  提供新建脚本视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供新建脚本视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class NewScriptViewModel : BindableBase
    {
        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;
        /// <summary>
        /// 初始化新建脚本视图模型的新实例
        /// </summary>
        /// <param name="registerService">注册服务</param>
        public NewScriptViewModel(IRegisterService registerService)
        {
            this.registerService = registerService;
            CreateCommand = new DelegateCommand<Window>(CreateScrip);
        }

        #region ����

        /// <summary>
        /// 获取或设置脚本类型
        /// </summary>
        private ScriptType ScriptType { get; set; } = ScriptType.SmallGlass;

        /// <summary>
        /// 保存脚本名称
        /// </summary>
        private string scriptName;
        /// <summary>
        /// 获取或设置脚本名称
        /// </summary>
        public string ScriptName
        {
            get { return scriptName; }
            set { SetProperty(ref scriptName, value); }

        }
        /// <summary>
        /// 保存小是否已勾选
        /// </summary>
        private bool smallIsChecked = true;
        /// <summary>
        /// 获取或设置小是否已勾选
        /// </summary>
        public bool SmallIsChecked
        {
            get { return smallIsChecked; }
            set
            {
                if (value)
                {
                    ScriptType = ScriptType.SmallGlass;
                }
                SetProperty(ref smallIsChecked, value);
            }
        }

        /// <summary>
        /// 保存大是否已勾选
        /// </summary>
        private bool largeIsChecked;
        /// <summary>
        /// 获取或设置大是否已勾选
        /// </summary>
        public bool LargeIsChecked
        {
            get { return largeIsChecked; }
            set
            {
                if (value)
                {
                    ScriptType = ScriptType.LargeGlass;
                }
                SetProperty(ref largeIsChecked, value);
            }
        }

        #endregion

        #region ����

        /// <summary>
        /// 获取或设置创建命令
        /// </summary>
        public ICommand CreateCommand { get; set; }

        #endregion

        #region ��Ҫ����

        /// <summary>
        /// 创建脚本
        /// </summary>
        /// <param name="window">窗口</param>
        private void CreateScrip(Window window)
        {
            if (string.IsNullOrWhiteSpace(ScriptName))
            {
                MessageBox.Show("The name cannot be left blank.");
                return;
            }
            if (ScriptName.Contains("*"))
            {
                MessageBox.Show("The name cannot contain *.");
                return;
            }
            List<string> nameList = DelegateCenterUI.GetScriptsName?.Invoke() ?? new List<string>();
            if (nameList.Contains(ScriptName))
            {
                MessageBox.Show("Script name cannot be duplicated.");
                return;
            }
            MethodResult<bool> result = registerService.ScriptManage.IsScriptNameSingle(ScriptName);
            if (!result.IsSuccessful)
            {
                MessageBox.Show(result.Msg);
                return;
            }
            if (!string.IsNullOrWhiteSpace(ScriptName) && ScriptType != ScriptType.None)
            {
                window.DialogResult = true;
                DelegateCenter.ScriptNewCallback?.Invoke(ScriptName, ScriptType);
            }
            else
            {
                MessageBox.Show("The scriptName cannot be empty.", "Failure", MessageBoxButton.OK,
                    MessageBoxImage.Stop);
            }

        }

        #endregion

    }
}
