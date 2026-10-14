using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Service.Register;
using AE.MatX.Startup.View.PersonalCenterView;

namespace AE.MatX.Startup.ViewModel.FormsViewModel
{
    /*****************************************************************************
    ///类名称:    UserAddViewModel
    ///功能描述:  提供用户添加视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供用户添加视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class UserAddViewModel : BindableBase
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;
        /// <summary>
        /// 初始化用户添加视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public UserAddViewModel(IRegisterService _registerService)
        {
            registerService = _registerService;
            SaveCommand = new DelegateCommand(Save);
            CancelCommand = new DelegateCommand(Cancel);
        }

        #region 命令
        /// <summary>
        /// 获取或设置取消命令
        /// </summary>
        public ICommand CancelCommand { get; }
        /// <summary>
        /// 获取或设置保存命令
        /// </summary>
        public ICommand SaveCommand { get; }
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

        #region 主要函数

        /// <summary>
        /// 判断取消
        /// </summary>
        private void Cancel()
        {
            DelegateCenterUI.ChangePersonalContent?.Invoke(new UserManagementView());
        }

        /// <summary>
        /// 保存
        /// </summary>
        private void Save()
        {
            if (string.IsNullOrEmpty(UserName))
            {
                ErrorMsg = "Please enter your new userName";
                return;
            }
            if (string.IsNullOrEmpty(ConfirmPassword))
            {
                ErrorMsg = "Please enter your confirm password";
                return;
            }
            if (string.IsNullOrEmpty(NewPassword))
            {
                ErrorMsg = "Please enter your new password";
                return;
            }

            if (NewPassword != ConfirmPassword)
            {
                ErrorMsg = "Passwords do not match";
                return;
            }
            MethodResult<bool> result = registerService.UserPermissions.AddUser(UserName, NewPassword, RoleType.General);
            if (result.IsSuccessful)
            {
                DelegateCenterUI.ChangePersonalContent?.Invoke(new UserManagementView());
            }
            else
            {
                ErrorMsg = result.Msg;
            }
        }

        #endregion

    }
}
