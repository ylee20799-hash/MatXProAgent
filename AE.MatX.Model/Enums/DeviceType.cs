using System.ComponentModel;

namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    DeviceType
    ///功能描述:  定义设备类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义设备类型的可选取值
    /// </summary>
    public enum DeviceType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        None = 0,

        /// <summary>
        /// 封膜仪
        /// </summary>
        [Description("封膜仪")]
        SealingFilm = 1,

        /// <summary>
        /// 气吹
        /// </summary>
        [Description("气吹")]
        AirBlow = 2,

        /// <summary>
        /// 摄像拍照灯
        /// </summary>
        [Description("摄像拍照灯")]
        CameraLight = 3,

        /// <summary>
        /// 闪蒸仪
        /// </summary>
        [Description("闪蒸仪")]
        VCD = 4,

        /// <summary>
        /// 旋涂仪
        /// </summary>
        [Description("旋涂仪")]
        SpinCoater = 5,

        /// <summary>
        /// 真空泵
        /// </summary>
        [Description("氛围真空泵")]
        AtmoVacuumPump = 6,

        /// <summary>
        /// 旋涂仪侧吹
        /// </summary>
        [Description("旋涂仪侧吹")]
        SideBlown = 7,

        /// <summary>
        /// 周立功CAN设备
        /// </summary>
        [Description("周立功CAN设备")]
        ZlgCan = 8,
        /// <summary>
        /// PlcTcp
        /// </summary>
        [Description("PlcTcp")]
        PlcTcp = 9,
        /// <summary>
        /// PlcModbus
        /// </summary>
        [Description("PlcModbus")]
        PlcModbus = 10,
        /// <summary>
        /// Gripper
        /// </summary>
        [Description("Gripper")]
        Gripper = 11,
        /// <summary>
        /// Liquid
        /// </summary>
        [Description("Liquid")]
        Liquid = 12,

        /// <summary>
        /// 摄像头
        /// </summary>
        [Description("摄像头")]
        Camera = 13,

        /// <summary>
        /// 振荡器
        /// </summary>
        [Description("振荡器")]
        Oscillation = 14,

        /// <summary>
        /// 热台
        /// </summary>
        [Description("热台")]
        HeatStage = 15,

        /// <summary>
        /// 扫码器
        /// </summary>
        [Description("扫码器")]
        Decoder = 16,

        /// <summary>
        /// 温度计
        /// </summary>
        [Description("温度计")]
        Thermometer = 17,
    }
}
