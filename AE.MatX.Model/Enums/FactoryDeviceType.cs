using System.ComponentModel;

namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    FactoryDeviceType
    ///功能描述:  定义工厂设备类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义工厂设备类型的可选取值
    /// </summary>
    public enum FactoryDeviceType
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
        /// 气吹电缸
        /// </summary>
        [Description("气吹电缸")]
        AirBlowingMotor = 8,
        /// <summary>
        /// 内部氛围灯
        /// </summary>
        [Description("内部氛围灯")]
        AmbientLight = 9,
        /// <summary>
        /// 呼吸灯
        /// </summary>
        [Description("呼吸灯")]
        BreathingLight = 10,
        /// <summary>
        /// 蜂鸣
        /// </summary>
        [Description("蜂鸣")]
        Buzzer = 11,
        /// <summary>
        /// 抓手器械臂
        /// </summary>
        [Description("抓手器械臂")]
        Gripper = 12,
        /// <summary>
        /// 移液器械臂
        /// </summary>
        [Description("移液器械臂")]
        Liquid = 13,
        /// <summary>
        /// 振荡器
        /// </summary>
        [Description("振荡器")]
        Oscillation = 14,
        /// <summary>
        /// 相机
        /// </summary>
        [Description("相机")]
        Camera = 15,

    }
}
