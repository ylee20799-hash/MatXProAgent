using Newtonsoft.Json;
using WindowBusiness.Model;
using WindowBusiness.Utillity;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    ScriptHelper
    ///功能描述:  脚本帮助类
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 脚本帮助类
    /// </summary>
    public class ScriptHelper
    {

        /// <summary>
        /// 保存脚本目标结构化数据
        /// </summary>
        /// <param name="scripts">脚本</param>
        public static string SaveScriptToJson(ObservableCollection<TreeNodeBase> scripts)
        {
            TreeHelper<TreeNodeBase>.SetJsonIgnore(scripts, true);
            var settings = new JsonSerializerSettings
            {
                // 确保没有自定义 ContractResolver 覆盖逻辑
                ContractResolver = new DynamicIgnoreContractResolver()
            };
            string json = JsonConvert.SerializeObject(scripts, settings);
            TreeHelper<TreeNodeBase>.SetJsonIgnore(scripts, false);
            return json;
        }

        /// <summary>
        /// 加载结构化数据脚本
        /// </summary>
        /// <param name="scriptsJson">脚本结构化数据</param>
        public static ObservableCollection<TreeNodeBase> LoadJsonScript(string scriptsJson)
        {
            var settings = new JsonSerializerSettings
            {
                Converters = { new LogicCommandConverter() },
                TypeNameHandling = TypeNameHandling.None // 禁用默认的类型处理
            };
            return JsonConvert.DeserializeObject<ObservableCollection<TreeNodeBase>>(scriptsJson, settings);
        }

    }
}
