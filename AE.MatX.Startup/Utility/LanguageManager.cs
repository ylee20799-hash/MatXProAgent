using System.Resources;
using System.Globalization;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    LanguageManager
    ///功能描述:  封装语言管理器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装语言管理器的数据及相关操作
    /// </summary>
    public static class LanguageManager
    {

        /// <summary>
        /// 保存资源管理器
        /// </summary>
        private static readonly Dictionary<string, ResourceManager> _resourceManagers = new();

        /// <summary>
        /// 获取或设置当前区域与语言设置
        /// </summary>
        public static CultureInfo CurrentCulture { get; private set; } = CultureInfo.CurrentCulture;

        // 注册资源管理器
        /// <summary>
        /// 注册资源管理器
        /// </summary>
        /// <param name="resourceManager">资源管理器</param>
        public static void RegisterResourceManager(ResourceManager resourceManager)
        {
            var baseName = resourceManager.BaseName;
            if (!_resourceManagers.ContainsKey(baseName))
            {
                _resourceManagers.Add(baseName, resourceManager);
            }
        }

        // 切换语言
        /// <summary>
        /// 变更语言
        /// </summary>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public static void ChangeLanguage(CultureInfo culture)
        {
            if (culture == null || culture.Equals(CurrentCulture)) return;

            CurrentCulture = culture;
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            // 通知所有绑定更新
            OnLanguageChanged?.Invoke(null, EventArgs.Empty);
        }

        // 获取本地化字符串
        /// <summary>
        /// 获取字符串
        /// </summary>
        /// <param name="resourceKey">资源键</param>
        /// <param name="resourceBaseName">资源基类名称</param>
        public static string GetString(string resourceKey, string resourceBaseName)
        {
            if (_resourceManagers.TryGetValue(resourceBaseName, out var resourceManager))
            {
                return resourceManager.GetString(resourceKey, CurrentCulture) ?? $"#{resourceKey}#";
            }
            return $"#{resourceKey}#";
        }

        // 语言变更事件
        /// <summary>
        /// 通知响应语言已变更事件的订阅者
        /// </summary>
        public static event EventHandler OnLanguageChanged;

    }
}
