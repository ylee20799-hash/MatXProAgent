using System.Windows;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Model.Entities;
using AE.MatX.Service.Register;
using AE.MatX.Common.DataCenter;
using System.Collections.ObjectModel;
using MessageBox = System.Windows.MessageBox;

namespace AE.MatX.Startup.ViewModel.FormsViewModel
{
    /*****************************************************************************
    ///类名称:    ScriptManageViewModel
    ///功能描述:  提供脚本管理视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供脚本管理视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class ScriptManageViewModel : BindableBase
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        protected readonly IRegisterService registerService;

        /// <summary>
        /// 初始化脚本管理视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public ScriptManageViewModel(IRegisterService _registerService)
        {
            WorkTypes = new ObservableCollection<WorkBoxModel>()
            {
                new WorkBoxModel()
                {
                    Text = "---All---",
                    ScriptType = ScriptType.None
                },
                new WorkBoxModel()
                {
                    Text = "SmallGlass",
                    ScriptType = ScriptType.SmallGlass
                },
                new WorkBoxModel()
                {
                    Text = "LargeGlass",
                    ScriptType = ScriptType.LargeGlass
                }
            };
            registerService = _registerService;
            PageUpdatedCommand = new DelegateCommand(PageUpdated);
            ClearCommand = new DelegateCommand(Clear);
            SearchCommand = new DelegateCommand(Search);
            DeleteCommand = new DelegateCommand(Delete);
            RenameCommand = new DelegateCommand(Rename);
            RenameSaveCommand = new DelegateCommand(RenameSave);
            RenameCancelCommand = new DelegateCommand(RenameCancel);
            if (AppSession.Instance.CurrentlyRoles.Any(r => r.RoleName == RoleType.Administrator.ToString()))
            {
                AdminVisibility = Visibility.Visible;
            }
            DataRefresh();
        }

        #region 属性

        /// <summary>
        /// 保存数据项
        /// </summary>
        private ScriptManageUiModel dataItem = new();
        /// <summary>
        /// 获取或设置数据项
        /// </summary>
        public ScriptManageUiModel DataItem
        {
            get => dataItem;
            set => SetProperty(ref dataItem, value);
        }

        /// <summary>
        /// 保存数据列表
        /// </summary>
        private ObservableCollection<ScriptManageUiModel> dataList = new();
        /// <summary>
        /// 获取或设置数据列表
        /// </summary>
        public ObservableCollection<ScriptManageUiModel> DataList
        {
            get => dataList;
            set => SetProperty(ref dataList, value);
        }

        /// <summary>
        /// 保存脚本名称
        /// </summary>
        private string scriptName;
        /// <summary>
        /// 获取或设置脚本名称
        /// </summary>
        public string ScriptName
        {
            get => scriptName;
            set => SetProperty(ref scriptName, value);
        }

        /// <summary>
        /// 保存脚本类型
        /// </summary>
        private ScriptType scriptType;
        /// <summary>
        /// 获取或设置脚本类型
        /// </summary>
        public ScriptType ScriptType
        {
            get => scriptType;
            set => SetProperty(ref scriptType, value);
        }

        /// <summary>
        /// 保存作者名称
        /// </summary>
        private string authorName;
        /// <summary>
        /// 获取或设置作者名称
        /// </summary>
        public string AuthorName
        {
            get => authorName;
            set => SetProperty(ref authorName, value);
        }

        /// <summary>
        /// 保存工作类型
        /// </summary>
        private ObservableCollection<WorkBoxModel> workTypes;
        /// <summary>
        /// 获取或设置工作类型
        /// </summary>
        public ObservableCollection<WorkBoxModel> WorkTypes
        {
            get => workTypes;
            set => SetProperty(ref workTypes, value);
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
        /// 保存管理员可见性
        /// </summary>
        private Visibility adminVisibility = Visibility.Collapsed;
        /// <summary>
        /// 显示管理员权限控件
        /// </summary>
        public Visibility AdminVisibility
        {
            get => adminVisibility;
            set => SetProperty(ref adminVisibility, value);
        }
        /// <summary>
        /// 获取或设置脚本名称搜索
        /// </summary>
        private string ScriptNameSearch { get; set; }
        /// <summary>
        /// 获取或设置脚本类型搜索
        /// </summary>
        private ScriptType ScriptTypeSearch { get; set; }
        /// <summary>
        /// 获取或设置作者名称搜索
        /// </summary>
        private string AuthorNameSearch { get; set; }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置搜索命令
        /// </summary>
        public ICommand SearchCommand { get; }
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
        /// <summary>
        /// 获取或设置重命名命令
        /// </summary>
        public ICommand RenameCommand { get; }
        /// <summary>
        /// 获取或设置重命名保存命令
        /// </summary>
        public ICommand RenameSaveCommand { get; }
        /// <summary>
        /// 获取或设置重命名取消命令
        /// </summary>
        public ICommand RenameCancelCommand { get; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 重命名取消
        /// </summary>
        private void RenameCancel()
        {
            DataItem.Rename = "";
            DataItem.EditorVisibility = Visibility.Collapsed;
            DataItem.OperateVisibility = Visibility.Visible;
        }

        /// <summary>
        /// 重命名保存
        /// </summary>
        private void RenameSave()
        {
            if (DataItem.Rename == DataItem.ScriptName)
            {
                DataItem.EditorVisibility = Visibility.Collapsed;
                DataItem.OperateVisibility = Visibility.Visible;
                return;
            }
            if (DataItem.Rename.Contains("*"))
            {
                MessageBox.Show("The name cannot contain *.");
                return;
            }
            ScriptEntity scriptEntity = new ScriptEntity()
            {
                Id = DataItem.Id,
                ScriptName = DataItem.Rename
            };
            MethodResult<bool> result = registerService.ScriptManage.RenameScriptData(scriptEntity);
            if (!result.IsSuccessful)
            {
                MessageBox.Show(result.Msg);
                return;
            }
            else
            {
                DataItem.ScriptName = DataItem.Rename;
            }

            DataItem.EditorVisibility = Visibility.Collapsed;
            DataItem.OperateVisibility = Visibility.Visible;
        }

        /// <summary>
        /// 重命名
        /// </summary>
        private void Rename()
        {
            DataItem.EditorVisibility = Visibility.Visible;
            DataItem.OperateVisibility = Visibility.Collapsed;
        }

        /// <summary>
        /// 删除
        /// </summary>
        private void Delete()
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete it?", "enquiry",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                MethodResult<bool> methodResult = registerService.ScriptManage.DeleteScriptData(DataItem?.Id ?? 0);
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
            ScriptNameSearch = ScriptName;
            ScriptTypeSearch = ScriptType;
            AuthorNameSearch = AuthorName;
            DataRefresh();
        }

        /// <summary>
        /// 清空
        /// </summary>
        private void Clear()
        {
            ScriptName = "";
            ScriptType = ScriptType.None;
            AuthorName = "";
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
            List<ScriptJoinUserInfo> scriptJoinUserInfos = registerService.ScriptManage.GetPageScriptData(
                PageModel.PageIndex, PageModel.PageSize, out int pageCount,
                out int count, ScriptNameSearch, ScriptTypeSearch, AuthorNameSearch);
            PageModel.PageCount = pageCount;
            PageModel.Total = count;
            DataList.Clear();
            int i = PageModel.StartIndex;
            foreach (var scriptJoinUserInfo in scriptJoinUserInfos)
            {
                ScriptManageUiModel scriptManageUiModel = new ScriptManageUiModel()
                {
                    Number = i++,
                    CreateTime = scriptJoinUserInfo.CreateTime,
                    UpdateTime = scriptJoinUserInfo.UpdateTime,
                    UserName = scriptJoinUserInfo.UserName,
                    Id = scriptJoinUserInfo.Id,
                    ScriptName = scriptJoinUserInfo.ScriptName,
                    WorkType = scriptJoinUserInfo.ScriptType
                };
                DataList.Add(scriptManageUiModel);
            }
        }

        #endregion

        #region 辅助类

        /*****************************************************************************
        ///类名称:    WorkBoxModel
        ///功能描述:  提供工作框模型的模型的数据与状态
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 提供工作框模型的模型的数据与状态
        /// </summary>
        public class WorkBoxModel : BindableBase
        {
            /// <summary>
            /// 保存文本
            /// </summary>
            private string text;

            /// <summary>
            /// 获取或设置文本
            /// </summary>
            public string Text
            {
                get => text;
                set => SetProperty(ref text, value);
            }

            /// <summary>
            /// 保存脚本类型
            /// </summary>
            private ScriptType scriptType;

            /// <summary>
            /// 获取或设置脚本类型
            /// </summary>
            public ScriptType ScriptType
            {
                get => scriptType;
                set => SetProperty(ref scriptType, value);
            }
        }

        #endregion

    }
}
