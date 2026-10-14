using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    ScriptSaveInfo
    ///功能描述:  封装脚本保存信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装脚本保存信息的数据及相关操作
    /// </summary>
    public class ScriptSaveInfo
    {
        /// <summary>
        /// 获取或设置脚本内容
        /// </summary>
        public string ScriptContent { get; set; }
        /// <summary>
        /// 获取或设置变量内容
        /// </summary>
        public string VariableContent { get; set; }
        /// <summary>
        /// 获取或设置脚本类型
        /// </summary>
        public ScriptType ScriptType { get; set; }
    }
}
