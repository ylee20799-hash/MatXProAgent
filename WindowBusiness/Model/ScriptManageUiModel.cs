using System.Windows;
using AE.MatX.Model.Enums;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    ScriptManageUiModel
    ///功能描述:  提供脚本管理界面模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供脚本管理界面模型的模型的数据与状态
    /// </summary>
    public class ScriptManageUiModel : BindableBase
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
        /// 保存脚本名称
        /// </summary>
        private string _scriptName;
        /// <summary>
        /// 保存工作类型
        /// </summary>
        private ScriptType _workType;
        /// <summary>
        /// 保存重命名
        /// </summary>
        private string rename = "";

        /// <summary>
        /// 重命名字符串
        /// </summary>
        public string Rename
        {
            get => rename;
            set => SetProperty(ref rename, value);
        }
        /// <summary>
        /// 保存操作可见性
        /// </summary>
        private Visibility operateVisibility = Visibility.Visible;

        /// <summary>
        /// 操作模块是否显示
        /// </summary>
        public Visibility OperateVisibility
        {
            get => operateVisibility;
            set => SetProperty(ref operateVisibility, value);
        }
        /// <summary>
        /// 保存编辑器可见性
        /// </summary>
        private Visibility editorVisibility = Visibility.Collapsed;

        /// <summary>
        /// 编辑模块是否显示
        /// </summary>
        public Visibility EditorVisibility
        {
            get => editorVisibility;
            set => SetProperty(ref editorVisibility, value);
        }

        /// <summary>
        /// 编号
        /// </summary>
        public int Number
        {
            get { return _number; }
            set { SetProperty(ref _number, value); }
        }

        /// <summary>
        /// 用户名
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
        /// 脚本名称
        /// </summary>
        public string ScriptName
        {
            get { return _scriptName; }
            set { SetProperty(ref _scriptName, value); }
        }
        /// <summary>
        /// 脚本类型
        /// </summary>
        public ScriptType WorkType
        {
            get { return _workType; }
            set { SetProperty(ref _workType, value); }
        }
        /// <summary>
        /// 保存或提供标识
        /// </summary>
        public int Id { get; set; }

        #endregion

    }
}
