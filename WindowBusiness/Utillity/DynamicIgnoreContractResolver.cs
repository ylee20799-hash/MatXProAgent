using Newtonsoft.Json;
using System.Reflection;
using WindowBusiness.Model;
using Newtonsoft.Json.Serialization;

namespace WindowBusiness.Utillity
{
    /*****************************************************************************
    ///类名称:    DynamicIgnoreContractResolver
    ///功能描述:  封装动态忽略约定解析器的数据及动态忽略约定解析器操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装动态忽略约定解析器的数据及动态忽略约定解析器操作
    /// </summary>
    public class DynamicIgnoreContractResolver : DefaultContractResolver
    {

        /// <summary>
        /// 创建属性
        /// </summary>
        /// <param name="member">成员</param>
        /// <param name="memberSerialization">成员序列化</param>
        protected override JsonProperty CreateProperty(
            MemberInfo member,
            MemberSerialization memberSerialization)
        {
            var property = base.CreateProperty(member, memberSerialization);

            if (member.Name == nameof(TreeNodeBase.Children))
            {
                property.ShouldSerialize = s_ =>
                {
                    // 动态决定是否序列化
                    return ((TreeNodeBase)s_).ShouldSerializeChildren;
                };
            }
            return property;

        }

    }
}
