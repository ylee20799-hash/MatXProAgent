using System.Collections.ObjectModel;

namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    ScriptContext
    ///功能描述:  封装脚本上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装脚本上下文的数据及相关操作
    /// </summary>
    public class ScriptContext
    {
        //public ObservableCollection<string> TaskNames { get; set; } = new();
        /// <summary>
        /// 获取或设置任务名称
        /// </summary>
        public ObservableCollection<string> TaskNames { get; set; } = new();
        /// <summary>
        /// 获取或设置时间名称
        /// </summary>
        public ObservableCollection<string> TimeNames { get; set; } = new();
        /// <summary>
        /// 获取或设置变量名称
        /// </summary>
        public ObservableCollection<string> VariableNames { get; set; } = new();
        /// <summary>
        /// 获取或设置全局变量名称
        /// </summary>
        public ObservableCollection<string> GlobalVariableNames { get; set; } = new();
    }
}
