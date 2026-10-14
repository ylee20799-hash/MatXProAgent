using AE.MatX.Model.Enums;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    UserManageUiModel
    ///功能描述:  提供用户管理界面模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供用户管理界面模型的模型的数据与状态
    /// </summary>
    public class UserManageUiModel : BindableBase
    {

        #region 属性

        /// <summary>
        /// 保存编号
        /// </summary>
        private int _number;
        /// <summary>
        /// 保存用户名称
        /// </summary>
        private string _userName;
        /// <summary>
        /// 保存创建时间
        /// </summary>
        private DateTime? _createTime;
        /// <summary>
        /// 保存更新时间
        /// </summary>
        private DateTime? _updateTime;
        /// <summary>
        /// 保存角色
        /// </summary>
        private RoleType _role;
        /// <summary>
        /// 保存密码
        /// </summary>
        private string _password = "**********";
        /// <summary>
        /// 获取或设置用户编号
        /// </summary>
        public int Number
        {
            get { return _number; }
            set { SetProperty(ref _number, value); }
        }

        /// <summary>
        /// 获取或设置用户名
        /// </summary>
        public string UserName
        {
            get { return _userName; }
            set
            {
                SetProperty(ref _userName, value);
            }
        }

        /// <summary>
        /// 获取或设置创建时间
        /// </summary>
        public DateTime? CreateTime
        {
            get { return _createTime; }
            set { SetProperty(ref _createTime, value); }
        }

        /// <summary>
        /// 获取或设置更新时间
        /// </summary>
        public DateTime? UpdateTime
        {
            get { return _updateTime; }
            set { SetProperty(ref _updateTime, value); }
        }

        /// <summary>
        /// 获取或设置用户角色
        /// </summary>
        public RoleType Role
        {
            get { return _role; }
            set { SetProperty(ref _role, value); }
        }

        /// <summary>
        /// 获取或设置密码（界面显示为掩码形式）
        /// </summary>
        public string Password
        {
            get { return _password; }
            set { SetProperty(ref _password, value); }
        }
        /// <summary>
        /// 保存或提供标识
        /// </summary>
        public string Id { get; set; }

        #endregion

    }
}
