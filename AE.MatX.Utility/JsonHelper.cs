using System.Text;
using Newtonsoft.Json;

namespace AE.MatX.Utility
{
    /*****************************************************************************
    ///类名称:    JsonHelper
    ///功能描述:  提供结构化数据序列化辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供结构化数据序列化辅助工具的辅助操作
    /// </summary>
    public static class JsonHelper
    {
        /// <summary>
        /// 目标结构化数据
        /// </summary>
        /// <param name="Json">结构化数据</param>
        public static object ToJson(this string Json)
        {
            return Json == null ? null : JsonConvert.DeserializeObject(Json);
        }

        /// <summary>
        /// 压缩结构化数据
        /// </summary>
        /// <param name="json">结构化数据</param>
        public static string CompressJson(this string json)
        {
            var sb = new StringBuilder();
            using (var reader = new StringReader(json))
            {
                var ch = -1;
                var lastch = -1;
                var isQuoteStart = false;
                while ((ch = reader.Read()) > -1)
                {
                    if ((char)lastch != '\\' && (char)ch == '\"')
                    {
                        if (!isQuoteStart)
                            isQuoteStart = true;
                        else
                            isQuoteStart = false;
                    }

                    if (!char.IsWhiteSpace((char)ch) || isQuoteStart) sb.Append((char)ch);
                    lastch = ch;
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// 目标结构化数据
        /// </summary>
        /// <param name="obj">对象</param>
        /// <param name="IgnoreNull">忽略空</param>
        public static string ToJson(this object obj, bool IgnoreNull = true)
        {
            return SerializeObject(obj, IgnoreNull);
        }

        /// <summary>
        /// 映射新建对象
        /// </summary>
        /// <param name="obj">对象</param>
        public static TNew MapNewObject<T, TNew>(this T obj) where T : class, new() where TNew : class, new()
        {
            if (obj != null)
            {
                return obj.ToJson().JsonToObject<TNew>();
            }
            return null;
        }

        /// <summary>
        /// 对象转换为JSON字符串
        /// </summary>
        /// <typeparam name="T">要转换的类型</typeparam>
        /// <param name="t">要转换的对象</param>
        /// <returns></returns>
        public static string JsonToObject<T>(T t) where T : class, new()
        {
            return JsonConvert.SerializeObject(t);
        }

        /// <summary>
        /// 将对象序列化为JSON格式
        /// </summary>
        /// <param name="o">对象</param>
        /// <returns>json字符串</returns>
        public static string SerializeObject(object o, bool IgnoreNull = true)
        {
            var jSetting = new JsonSerializerSettings
            {
                NullValueHandling = IgnoreNull ? NullValueHandling.Ignore : NullValueHandling.Include
            };
            return JsonConvert.SerializeObject(o, jSetting);
        }

        /// <summary>
        ///     解析JSON字符串生成对象实体
        /// </summary>
        public static object DeserializeObject(this string Json)
        {
            return Json == null ? null : JsonConvert.DeserializeObject(Json);
        }

        /// <summary>
        ///解析JSON字符串生成对象实体
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="json">json字符串(eg.{"ID":"112","Name":"石子儿"})</param>
        /// <returns>对象实体</returns>
        public static T DeserializeObject<T>(this string json) where T : class
        {
            var serializer = new JsonSerializer();
            var sr = new StringReader(json);
            var o = serializer.Deserialize(new JsonTextReader(sr), typeof(T));
            var t = o as T;
            return t;
        }

        /// <summary>
        /// JSON格式转换为对象
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T JsonToObject<T>(this string serialize) where T : class, new()
        {
            try
            {
                T deserialize = JsonConvert.DeserializeObject<T>(serialize);
                return deserialize;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        /// <summary>
        /// 解析JSON数组生成对象实体集合
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="json">json数组字符串(eg.[{"ID":"112","Name":"石子儿"}])</param>
        /// <returns>对象实体集合</returns>
        public static List<T> DeserializeObjectList<T>(string json) where T : class
        {
            var serializer = new JsonSerializer();
            var sr = new StringReader(json);
            var o = serializer.Deserialize(new JsonTextReader(sr), typeof(List<T>));
            var list = o as List<T>;
            return list;
        }

        /// <summary>
        /// 反序列化JSON到给定的匿名对象.
        /// </summary>
        /// <typeparam name="T">匿名对象类型</typeparam>
        /// <param name="json">json字符串</param>
        /// <param name="anonymousTypeObject">匿名对象</param>
        /// <returns>匿名对象</returns>
        public static T DeserializeAnonymousType<T>(string json, T anonymousTypeObject)
        {
            var t = JsonConvert.DeserializeAnonymousType(json, anonymousTypeObject);
            return t;
        }

    }
}
