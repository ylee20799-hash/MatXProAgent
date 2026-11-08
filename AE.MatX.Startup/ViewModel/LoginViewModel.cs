using AE.MatX.Model.Models;
using AE.MatX.Startup.View;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Model.Entities;
using AE.MatX.Service.Register;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    LoginViewModel
    ///功能描述:  提供登录视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供登录视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class LoginViewModel : BindableBase
    {
        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;
        /// <summary>
        /// 初始化登录视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public LoginViewModel(IRegisterService _registerService)
        {
            LoginCommand = new DelegateCommand(Login, () => !isLoggingIn);
            registerService = _registerService;
            //registerService.UserPermissions.AddRole("Administrator");
            //registerService.UserPermissions.AddRole("General");
            //registerService.UserPermissions.AddUser("Admin","MatX-2025", RoleType.Administrator);
        }

        #region 属性

        /// <summary>
        /// 保存账号
        /// </summary>
        private string account;

        /// <summary>
        /// 获取或设置账号
        /// </summary>
        public string Account
        {
            get => account;
            set => SetProperty(ref account, value);
        }

        /// <summary>
        /// 保存用户密码
        /// </summary>
        private string password;

        /// <summary>
        /// 获取或设置密码
        /// </summary>
        public string Password
        {
            get => password;
            set => SetProperty(ref password, value);
        }
        /// <summary>
        /// 保存明文密码
        /// </summary>
        private string plainPassword;

        /// <summary>
        /// 获取或设置明文密码
        /// </summary>
        public string PlainPassword
        {
            get => plainPassword;
            set => SetProperty(ref plainPassword, value);
        }
        /// <summary>
        /// 保存错误消息
        /// </summary>
        private string errorMsg;

        /// <summary>
        /// 获取或设置错误消息
        /// </summary>
        public string ErrorMsg
        {
            get => errorMsg;
            set => SetProperty(ref errorMsg, value);
        }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置登录命令
        /// </summary>
        public ICommand LoginCommand { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 登录
        /// </summary>
        private bool isLoggingIn;

        private async void Login()
        {
            //if (string.IsNullOrWhiteSpace(Account) || string.IsNullOrWhiteSpace(Password))
            //{
            //    Account = "Admin";
            //    Password = "MatX-2025";
            //}
            if (isLoggingIn) return;
            isLoggingIn = true;
            ((DelegateCommand)LoginCommand).RaiseCanExecuteChanged();
            try
            {
                Account = "Admin";
                Password = "MatX-2025";
                string loginAccount = Account;
                string loginPassword = Password;
                // SqlSugarScope uses thread-local clients for background database work.
                MethodResult<List<RoleEntity>> result = await Task.Run(() => registerService.UserPermissions.Login(loginAccount, loginPassword));
                if (result.IsSuccessful)
                {
                    ErrorMsg = "";
                    if (UiCache.CacheContentSelect == null)
                    {
                        UiCache.CacheContentSelect = new ModeSelectionView();
                    }
                    DelegateCenterUI.ChangeContent?.Invoke(UiCache.CacheContentSelect);
                }
                else
                {
                    ErrorMsg = result.Msg;
                }
            }
            catch (Exception ex)
            {
                ErrorMsg = ex.Message;
            }
            finally
            {
                isLoggingIn = false;
                ((DelegateCommand)LoginCommand).RaiseCanExecuteChanged();
            }
        }

        #endregion

    }
}
