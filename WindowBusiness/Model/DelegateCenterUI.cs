using AE.MatX.Model.Models;
using Infragistics.DragDrop;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    DelegateCenterUI
    ///功能描述:  封装委托中心界面的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装委托中心界面的数据及相关操作
    /// </summary>
    public class DelegateCenterUI
    {

        #region 委托声明

        /// <summary>
        /// 保存导入脚本
        /// </summary>
        public static Action<string> ImportScript;
        /// <summary>
        /// 保存变更内容
        /// </summary>
        public static Action<UserControl> ChangeContent;
        /// <summary>
        /// 保存是否显示脚本
        /// </summary>
        public static Action<bool> IsShowScript;
        /// <summary>
        /// 保存变更个人内容
        /// </summary>
        public static Action<UserControl> ChangePersonalContent;
        /// <summary>
        /// 保存保存脚本
        /// </summary>
        public static Action SaveScript;
        /// <summary>
        /// 保存获取脚本名称
        /// </summary>
        public static Func<List<string>> GetScriptsName;
        /// <summary>
        /// 保存关闭验证
        /// </summary>
        public static Func<bool> CloseVerify;
        /// <summary>
        /// 保存左侧释放
        /// </summary>
        public static Action<DropEventArgs> LeftDrop;
        /// <summary>
        /// 保存左侧释放上方
        /// </summary>
        public static Action<DragDropMoveEventArgs> LeftDropOver;
        /// <summary>
        /// 保存右侧释放
        /// </summary>
        public static Action<DropEventArgs> RightDrop;
        /// <summary>
        /// 保存右侧释放上方
        /// </summary>
        public static Action<DragDropMoveEventArgs> RightDropOver;
        /// <summary>
        /// 保存检查保存
        /// </summary>
        public static Action CheckSave;
        /// <summary>
        /// 保存刷新任务名称
        /// </summary>
        public static Action RefreshTaskNames;
        /// <summary>
        /// 保存刷新时间参数名称
        /// </summary>
        public static Action RefreshTimekNames;
        /// <summary>
        /// 保存刷新变量模型
        /// </summary>
        public static Action RefreshVariableModel;
        /// <summary>
        /// 保存脚本启动执行
        /// </summary>
        public static Action ScriptStartExecute;
        /// <summary>
        /// 保存删除
        /// </summary>
        public static Action<TreeNodeBase> Delete;
        /// <summary>
        /// 保存抬起移动
        /// </summary>
        public static Action<TreeNodeBase> UpMove;
        /// <summary>
        /// 保存复制节点
        /// </summary>
        public static Action<TreeNodeBase> CopyNode;
        /// <summary>
        /// 保存按下移动
        /// </summary>
        public static Action<TreeNodeBase> DownMove;
        /// <summary>
        /// 保存粘贴节点
        /// </summary>
        public static Action<TreeNodeBase> PasteNode;
        /// <summary>
        /// 保存撤销
        /// </summary>
        public static Action Revoke;
        /// <summary>
        /// 保存查找等级
        /// </summary>
        public static Func<TreeNodeBase, int> FindLevel;
        /// <summary>
        /// 保存脚本加载
        /// </summary>
        public static Action<ScriptSaveInfo> ScriptLoad;
        /// <summary>
        /// 保存变量加载
        /// </summary>
        public static Action<ScriptSaveInfo> VariableLoad;

        /// <summary>
        /// 保存获取变量
        /// </summary>
        public static Func<ObservableCollection<VariableModel>> GetVariable;

        /// <summary>
        /// 变量保存回调
        /// </summary>
        public static VariableSaveCallback VariableSaveCallback = null;
        /// <summary>
        /// 脚本保存回调
        /// </summary>
        public static ScriptSaveCallback ScriptSaveCallback = null;

        #endregion

    }

    #region 委托声明

    /// <summary>
    /// 定义变量保存回调
    /// </summary>
    public delegate string VariableSaveCallback();
    /// <summary>
    /// 定义脚本保存回调
    /// </summary>
    public delegate string ScriptSaveCallback();

    #endregion

}
