using System.ComponentModel;

namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    VCDDeviceIdEnum
    ///功能描述:  定义真空干燥设备标识枚举的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义真空干燥设备标识枚举的可选取值
    /// </summary>
    public enum VCDDeviceIdEnum
    {
        /// <summary>
        /// 表示真空干燥1选项
        /// </summary>
        [Description("VCD1")]
        VCD1 = 1,
        /// <summary>
        /// 表示真空干燥2选项
        /// </summary>
        [Description("VCD2")]
        VCD2 = 2,
    }
}
