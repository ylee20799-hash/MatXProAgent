using System.Windows;
using AE.MatX.Model.Models;
using System.Windows.Input;
using AE.MatX.Service.Register;
using AE.MatX.Common.DataCenter;

namespace AE.MatX.Startup.ViewModel.FormsViewModel
{
    /*****************************************************************************
    ///类名称:    PasswordChangeViewModel
    ///功能描述:  提供密码变更视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供密码变更视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class PasswordChangeViewModel : BindableBase
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;

        /// <summary>
        /// 初始化密码变更视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public PasswordChangeViewModel(IRegisterService _registerService)
        {
            registerService = _registerService;
            ClearCommand = new DelegateCommand(Clear);
            SaveCommand = new DelegateCommand(Save);
            UserName = AppSession.Instance.CurrentlyUser.UserName;
        }

        #region 命令

        /// <summary>
        /// 获取或设置保存命令
        /// </summary>
        public ICommand SaveCommand { get; }
        /// <summary>
        /// 获取或设置清空命令
        /// </summary>
        public ICommand ClearCommand { get; }

        #endregion

        #region 属性

        /// <summary>
        /// 保存用户名称
        /// </summary>
        private string userName;
        /// <summary>
        /// 获取或设置用户名称
        /// </summary>
        public string UserName
        {
            get => userName;
            set => SetProperty(ref userName, value);
        }

        /// <summary>
        /// 保存当前密码
        /// </summary>
        private string currentPassword;
        /// <summary>
        /// 获取或设置当前密码
        /// </summary>
        public string CurrentPassword
        {
            get => currentPassword;
            set => SetProperty(ref currentPassword, value);
        }

        /// <summary>
        /// 保存新建密码
        /// </summary>
        private string newPassword;
        /// <summary>
        /// 获取或设置新建密码
        /// </summary>
        public string NewPassword
        {
            get => newPassword;
            set => SetProperty(ref newPassword, value);
        }

        /// <summary>
        /// 保存确认密码
        /// </summary>
        private string confirmPassword;
        /// <summary>
        /// 获取或设置确认密码
        /// </summary>
        public string ConfirmPassword
        {
            get => confirmPassword;
            set => SetProperty(ref confirmPassword, value);
        }

        /// <summary>
        /// 保存当前密码错误
        /// </summary>
        private string currentPasswordError;
        /// <summary>
        /// 获取或设置当前密码错误
        /// </summary>
        public string CurrentPasswordError
        {
            get => currentPasswordError;
            set => SetProperty(ref currentPasswordError, value);
        }

        /// <summary>
        /// 保存新建密码错误
        /// </summary>
        private string newPasswordError;
        /// <summary>
        /// 获取或设置新建密码错误
        /// </summary>
        public string NewPasswordError
        {
            get => newPasswordError;
            set => SetProperty(ref newPasswordError, value);
        }

        /// <summary>
        /// 保存确认密码错误
        /// </summary>
        private string confirmPasswordError;
        /// <summary>
        /// 获取或设置确认密码错误
        /// </summary>
        public string ConfirmPasswordError
        {
            get => confirmPasswordError;
            set => SetProperty(ref confirmPasswordError, value);
        }

        #endregion

        #region 主要函数

        /// <summary>
        /// 保存
        /// </summary>
        private void Save()
        {
            if (string.IsNullOrEmpty(CurrentPassword))
            {
                CurrentPasswordError = "Please enter your current password";
                return;
            }
            if (string.IsNullOrEmpty(ConfirmPassword))
            {
                CurrentPasswordError = "Please enter your confirm password";
                return;
            }
            if (string.IsNullOrEmpty(NewPassword))
            {
                NewPasswordError = "Please enter your new password";
                return;
            }
            if (NewPassword != ConfirmPassword)
            {
                ConfirmPasswordError = "Passwords do not match";
                return;
            }
            MethodResult<bool> result = registerService.UserPermissions.UpdatePasswordCurrently(CurrentPassword, NewPassword);
            if (result.IsSuccessful)
            {
                MessageBox.Show("Success");
                Clear();
            }
            else
            {
                ConfirmPasswordError = result.Msg;
                Clear();
            }
        }

        /// <summary>
        /// 清空
        /// </summary>
        private void Clear()
        {
            CurrentPassword = "";
            NewPassword = "";
            ConfirmPassword = "";
            ConfirmPasswordError = "";
            NewPasswordError = "";
            CurrentPasswordError = "";
        }

        #endregion

    }
}
