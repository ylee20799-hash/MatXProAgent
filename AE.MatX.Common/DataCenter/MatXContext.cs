using SqlSugar;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using System.Collections.ObjectModel;

namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    MatXContext
    ///功能描述:  封装材料横向上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装材料横向上下文的数据及相关操作
    /// </summary>
    public class MatXContext
    {

        /// <summary>
        /// 保存系统状态
        /// </summary>
        public SystemStatus SystemStatus = SystemStatus.None;
        /// <summary>
        /// 获取或设置当前脚本唯一标识
        /// </summary>
        public string CurrentScripUid { get; set; } = "";
        /// <summary>
        /// 获取或设置总线上下文
        /// </summary>
        public CanContext CanContext { get; } = new CanContext();

        /// <summary>
        /// 获取或设置空脚本内容
        /// </summary>
        public string EmptyScriptContent { set; get; } = "{\"ScriptContent\":\"[]\",\"VariableContent\":\"[]\",\"ScriptType\":#TypeValue}";

        /// <summary>
        /// 获取或设置脚本上下文
        /// </summary>
        public ScriptContext ScriptContext
        {
            get
            {
                if (ScriptContextDictionary.Keys.Contains(CurrentScripUid))
                {
                    return ScriptContextDictionary[CurrentScripUid];
                }
                return new ScriptContext();
            }
        }
       // public ObservableCollection<PlateModel>
        /// <summary>
        /// 获取或设置脚本上下文字典
        /// </summary>
        public Dictionary<string, ScriptContext> ScriptContextDictionary { get; } = new();
        /// <summary>
        /// 获取或设置液体上下文
        /// </summary>
        public LiquidContext LiquidContext { get; } = new LiquidContext();
        /// <summary>
        /// 获取或设置夹爪上下文
        /// </summary>
        public GripperContext GripperContext { get; } = new GripperContext();
        /// <summary>
        /// 获取或设置可编程控制器7数据库上下文
        /// </summary>
        public PLCS7DBContext PLCS7DBContext { get; } = new PLCS7DBContext();
        /// <summary>
        /// 获取或设置液体类别上下文
        /// </summary>
        public LiquidClassContext LiquidClassContext { get; } = new LiquidClassContext();
        /// <summary>
        /// 保存吸头类别信息
        /// </summary>
        public Dictionary<int,TipClassInfo> TipsClassInfo=new Dictionary<int, TipClassInfo>();
        /// <summary>
        /// 获取或设置孔板模型
        /// </summary>
        public ObservableCollection<PlateModel> PlateModels { get; set; } = new ObservableCollection<PlateModel>();

        public object WorkTableSyncRoot { get; } = new();
        public int WorkTableActiveOperations { get; set; }
        private WorkTableLayoutSnapshot workTableLayout = WorkTableLayoutSnapshot.Empty;
        public AsyncLocal<WorkTableLayoutSnapshot> ExecutionWorkTableLayout { get; } = new();
        public WorkTableLayoutSnapshot WorkTableLayout
        {
            get => ExecutionWorkTableLayout.Value ?? Volatile.Read(ref workTableLayout);
            set => Volatile.Write(ref workTableLayout, value);
        }
        /// <summary>
        /// 获取或设置是否机械臂移动
        /// </summary>
        public bool IsArmMove { get; set; } = false;
        /// <summary>
        /// 获取或设置液体横向轴是否移动
        /// </summary>
        public bool LiquidXAixsIsMove { get; set; } = false;
        /// <summary>
        /// 获取或设置夹持横向轴是否移动
        /// </summary>
        public bool GripXAixsIsMove { get; set; } = false;
    }
}
