using System.Windows;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Model.Entities;
using AE.MatX.Service.Register;
using System.Collections.ObjectModel;
using AE.MatX.Startup.View.PersonalCenterView;
using MessageBox = HandyControl.Controls.MessageBox;

namespace AE.MatX.Startup.ViewModel.FormsViewModel
{
    /*****************************************************************************
    ///类名称:    UserManageViewModel
    ///功能描述:  提供用户管理视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供用户管理视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class UserManageViewModel : BindableBase
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;
        /// <summary>
        /// 初始化用户管理视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public UserManageViewModel(IRegisterService _registerService)
        {
            //LoginCommand = new DelegateCommand(Login);
            registerService = _registerService;
            PageUpdatedCommand = new DelegateCommand(PageUpdated);
            ClearCommand = new DelegateCommand(Clear);
            SearchCommand = new DelegateCommand(Search);
            DeleteCommand = new DelegateCommand(Delete);
            ChangeCommand = new DelegateCommand(Change);
            AddCommand = new DelegateCommand(Add);
            DataRefresh();
        }

        #region 属性

        /// <summary>
        /// 保存数据项
        /// </summary>
        private UserManageUiModel dataItem = new();
        /// <summary>
        /// 获取或设置数据项
        /// </summary>
        public UserManageUiModel DataItem
        {
            get => dataItem;
            set => SetProperty(ref dataItem, value);
        }

        /// <summary>
        /// 保存数据列表
        /// </summary>
        private ObservableCollection<UserManageUiModel> dataList = new();
        /// <summary>
        /// 获取或设置数据列表
        /// </summary>
        public ObservableCollection<UserManageUiModel> DataList
        {
            get => dataList;
            set => SetProperty(ref dataList, value);
        }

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
        /// 保存页面模型
        /// </summary>
        private PageModel pageModel = new PageModel();
        /// <summary>
        /// 获取或设置页面模型
        /// </summary>
        public PageModel PageModel
        {
            get => pageModel;
            set => SetProperty(ref pageModel, value);
        }

        /// <summary>
        /// 获取或设置用户名称搜索
        /// </summary>
        private string UserNameSearch { get; set; }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置搜索命令
        /// </summary>
        public ICommand SearchCommand { get; }
        /// <summary>
        /// 获取或设置变更命令
        /// </summary>
        public ICommand ChangeCommand { get; }
        /// <summary>
        /// 获取或设置添加命令
        /// </summary>
        public ICommand AddCommand { get; }
        /// <summary>
        /// 获取或设置删除命令
        /// </summary>
        public ICommand DeleteCommand { get; }
        /// <summary>
        /// 获取或设置清空命令
        /// </summary>
        public ICommand ClearCommand { get; }
        /// <summary>
        /// 获取或设置页面已更新命令
        /// </summary>
        public ICommand PageUpdatedCommand { get; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 添加
        /// </summary>
        private void Add()
        {
            //TODO:跳转到新增界面
            //DelegateCenterUI.ChangePersonalContent?.Invoke(UserAddView);
        }

        /// <summary>
        /// 变更
        /// </summary>
        private void Change()
        {
            UserEditView userEditView = new UserEditView();
            if (userEditView.DataContext is UserEditViewModel userEditViewModel)
            {
                MethodResult<UserEntity> userResult = registerService.UserPermissions.GetUserById(DataItem.Id);
                if (userResult.IsSuccessful)
                {
                    userEditViewModel.SetUser(userResult.Data);
                    DelegateCenterUI.ChangePersonalContent?.Invoke(userEditView);
                }
            }
        }

        /// <summary>
        /// 删除
        /// </summary>
        private void Delete()
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete it?", "enquiry", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                MethodResult<bool> methodResult = registerService.UserPermissions.DeleteUser(DataItem?.Id);
                if (!methodResult.IsSuccessful)
                {
                    MessageBox.Show($"error:{methodResult.Msg}");
                }
                DataRefresh();
            }
        }

        /// <summary>
        /// 搜索
        /// </summary>
        private void Search()
        {
            UserNameSearch = UserName;
            DataRefresh();
        }

        /// <summary>
        /// 清空
        /// </summary>
        private void Clear()
        {
            UserName = "";
            Search();
        }

        /// <summary>
        /// 页面已更新
        /// </summary>
        private void PageUpdated()
        {
            DataRefresh();
        }

        /// <summary>
        /// 数据刷新
        /// </summary>
        private void DataRefresh()
        {
            var result = registerService.UserPermissions.GetPageUserList(PageModel.PageIndex, PageModel.PageSize, out int pageCount,
                out int count, UserNameSearch);
            if (result.IsSuccessful)
            {
                PageModel.PageCount = pageCount;
                PageModel.Total = count;
                var roleByUserResult = registerService.UserPermissions.GetRoleByUser(result.Data);
                if (roleByUserResult.IsSuccessful)
                {
                    DataList.Clear();
                    int i = PageModel.StartIndex;
                    foreach (var item in roleByUserResult.Data)
                    {
                        UserManageUiModel userManageUiModel = new UserManageUiModel()
                        {
                            Number = i++,
                            CreateTime = item.Key.CreateTime,
                            UpdateTime = item.Key.UpdateTime,
                            UserName = item.Key.UserName,
                            Id = item.Key.Id
                        };
                        if (item.Value.Any(u => u.RoleName == RoleType.Administrator.ToString()))
                        {
                            userManageUiModel.Role = RoleType.Administrator;
                        }
                        else
                        {
                            userManageUiModel.Role = RoleType.General;
                        }
                        DataList.Add(userManageUiModel);
                    }
                }
            }
            else
            {
                MessageBox.Show($"error:{result.Msg}");
            }
        }

        #endregion

    }
}
