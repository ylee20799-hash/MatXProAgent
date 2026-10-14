using Microsoft.Win32;
using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock;

namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    StartApplicationModel
    ///功能描述:  提供启动应用程序模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供启动应用程序模型的模型的数据与状态
    /// </summary>
    public class StartApplicationModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化启动应用程序模型的新实例
        /// </summary>
        public StartApplicationModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.StartApplication;
        }

        #region 属性

        /// <summary>
        /// exe文件路径
        /// </summary>
        private string applicationPath = string.Empty;
        /// <summary>
        /// 获取或设置应用程序路径
        /// </summary>
        public string ApplicationPath { get => applicationPath; set => SetProperty(ref applicationPath, value); }
        /// <summary>
        /// 是否等待应用程序退出
        /// </summary>
        private bool isWaitForExit;
        /// <summary>
        /// 获取或设置是否等待用于退出
        /// </summary>
        public bool IsWaitForExit { get => isWaitForExit; set => SetProperty(ref isWaitForExit, value); }
        /// <summary>
        /// 是否有返回值
        /// </summary>
        private bool isHaveReturnValue;
        /// <summary>
        /// 获取或设置是否包含返回值
        /// </summary>
        public bool IsHaveReturnValue { get => isHaveReturnValue; set => SetProperty(ref isHaveReturnValue, value); }
        /// <summary>
        /// exe中的返回值
        /// </summary>
        private string exeReturnValue = string.Empty;
        /// <summary>
        /// 获取或设置执行返回值
        /// </summary>
        public string ExeReturnValue { get => exeReturnValue; set => SetProperty(ref exeReturnValue, value); }


        #endregion

        #region 命令

        /// <summary>
        /// 保存浏览命令
        /// </summary>
        private DelegateCommand _browsetCommand;
        /// <summary>
        /// 获取或设置浏览命令
        /// </summary>
        public DelegateCommand BrowseCommand
        {
            get
            {
                if (_browsetCommand == null)
                    _browsetCommand = new DelegateCommand(Browse);
                return _browsetCommand;
            }
        }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 浏览
        /// </summary>
        private void Browse()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "可执行文件 (*.exe)|*.exe",
                Title = "选择一个 EXE 文件"
            };
            if (dialog.ShowDialog() == true)
            {
                ApplicationPath = dialog.FileName;
            }
        }
        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new StartApplicationCodeBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {

            if (string.IsNullOrWhiteSpace(ApplicationPath))
            {
                IsVerification = false;
                ErrorMsg = "ApplicationPath must not be empty";
                return;
            }
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

    }
}
