using System.ComponentModel;

namespace WindowBusiness.Enums
{
    /*****************************************************************************
    ///类名称:    SpinCoaterDeviceIdEnum
    ///功能描述:  定义旋涂涂膜机设备标识枚举的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义旋涂涂膜机设备标识枚举的可选取值
    /// </summary>
    public enum SpinCoaterDeviceIdEnum
    {
        /// <summary>
        /// 表示旋涂涂膜机1选项
        /// </summary>
        [Description("SpinCoater1")]
        SpinCoater1 = 1,
        /// <summary>
        /// 表示旋涂涂膜机2选项
        /// </summary>
        [Description("SpinCoater2")]
        SpinCoater2 = 2,
    }
}
