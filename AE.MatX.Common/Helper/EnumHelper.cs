using System.Reflection;
using AE.MatX.Model.Models;
using System.Globalization;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AE.MatX.Common.Helper
{
    /*****************************************************************************
    ///类名称:    EnumHelper
    ///功能描述:  The enum helper.
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// The enum helper.
    /// </summary>
    public static class EnumHelper
    {
        /// <summary>
        /// Descriptions the.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>A string.</returns>
        public static string Description(this Enum value)
        {
            var attributes = value.GetType().GetField(value.ToString())!.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (attributes.Any())
                return (attributes.First() as DescriptionAttribute)!.Description;

            TextInfo ti = CultureInfo.CurrentCulture.TextInfo;
            return ti.ToTitleCase(ti.ToLower(value.ToString().Replace("_", " ")));
        }

        /// <summary>
        /// Gets the all values and descriptions.
        /// </summary>
        /// <param name="t">The t.</param>
        /// <returns>A list of ValueDescriptions.</returns>
        public static IEnumerable<ValueDescription> GetAllValuesAndDescriptions(Type t)
        {
            if (!t.IsEnum)
                throw new ArgumentException($"{nameof(t)} must be an enum type");
            return Enum.GetValues(t).Cast<Enum>().Select((e) => new ValueDescription() { Value = e, Description = EnumMetadataDisplay(e) }).ToList();
        }

        /// <summary>
        /// 获取枚举项上设置的显示文字
        /// </summary>
        /// <param name="value">被扩展对象</param>
        public static string EnumMetadataDisplay(Enum value)
        {
            string name = Enum.GetName(value.GetType(), value)!;
            if (string.IsNullOrEmpty(name))
                return value.ToString();
            var attribute = value.GetType().GetField(name)!.GetCustomAttributes(
                 typeof(DisplayAttribute), false)
                 .Cast<DisplayAttribute>()
                 .FirstOrDefault();
            if (attribute != null)
                return attribute.Name;

            return value.ToString();
        }

        /// <summary>
        /// Tos the enum.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>A T.</returns>
        public static T ToEnum<T>(this string name)
        {
            return (T)Enum.Parse(typeof(T), name);
        }

        //根据值获取枚举方法
        /// <summary>
        /// Gets the enum by value.
        /// </summary>
        /// <param name="enumType">The enum type.</param>
        /// <param name="value">The value.</param>
        /// <returns>An Enum.</returns>
        public static Enum GetEnumByValue(Type enumType, string value)
        {
            return Enum.Parse(enumType, value) as Enum;
        }

    }
    /*****************************************************************************
    ///类名称:    ValueDescription
    ///功能描述:  The value description.
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// The value description.
    /// </summary>
    public class ValueDescription
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        public Enum Value { get; set; }
        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }
    }
    /*****************************************************************************
    ///类名称:    CommonEnumTool
    ///功能描述:  The common enum tool.
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// The common enum tool.
    /// </summary>
    public class CommonEnumTool
    {
        /// <summary>
        /// 根据枚举值类型获取枚举信息List
        /// </summary>
        /// <returns></returns>
        public static List<ShareProperty> GetListFromEnum<T>()
        {
            //反射 循环 获取数据
            Type t = typeof(T);
            List<ShareProperty> itemList = new List<ShareProperty>();
            FieldInfo[] fieldInfos = t.GetFields();
            foreach (var item in fieldInfos)
            {
                //不是枚举字段不处理
                if (item.FieldType.IsEnum)
                {
                    //名称可以直接获取
                    ShareProperty itemInfo = new ShareProperty()
                    {
                        Name = item.Name
                    };
                    //获取值
                    itemInfo.ID = (int)t.InvokeMember(item.Name, BindingFlags.GetField, null, null, null)!;
                    //获取注解
                    Type typeDescription = typeof(DescriptionAttribute);
                    DescriptionAttribute arr = item.GetCustomAttributes(typeDescription, true).FirstOrDefault() as DescriptionAttribute;
                    itemInfo.Name = arr?.Description ?? "";

                    itemList.Add(itemInfo);
                }
            }
            return itemList;
        }

        /// <summary>
        /// 根据枚举值获取枚举Description
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="val"></param>
        /// <returns></returns>
        public static string GetEnumDescriptionFromValue<T>(T val)
        {
            Type t = typeof(T);
            MemberInfo[] field = t.GetMember(val.ToString());
            object[] attrs = field?.FirstOrDefault().GetCustomAttributes(typeof(DescriptionAttribute), true)!;
            string description = ((DescriptionAttribute)attrs.FirstOrDefault()!).Description;
            return description;
        }
    }
}
