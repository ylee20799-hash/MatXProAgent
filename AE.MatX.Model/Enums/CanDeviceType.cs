namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    CanDeviceType
    ///功能描述:  CAN 总线设备类型枚举
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// CAN 总线设备类型枚举
    /// </summary>
    public enum CanDeviceType
    {
        /// <summary>
        /// 表示无选项
        /// </summary>
        None = 0,

        /// <summary>
        /// 抓手机器臂 X 轴
        /// </summary>
        GripperX = 1,

        /// <summary>
        /// 抓手机器臂 Y 轴
        /// </summary>
        GripperY = 2,

        /// <summary>
        /// 抓手机器臂 Z 轴
        /// </summary>
        GripperZ = 3,

        /// <summary>
        /// 抓手机器臂 G 轴
        /// </summary>
        GripperG = 4,

        /// <summary>
        /// 抓手机器臂 R 轴
        /// </summary>
        GripperR = 5,

        /// <summary>
        /// 移液机器臂 X 轴
        /// </summary>
        LiquidX = 6,

        /// <summary>
        /// 移液机器臂 Y 轴
        /// </summary>
        LiquidY = 7,

        /// <summary>
        /// 移液机器臂 Z 轴
        /// </summary>
        LiquidZ = 8,

        /// <summary>
        /// 移液机器臂 G 轴
        /// </summary>
        LiquidG = 9,

        /// <summary>
        /// 内部氛围灯
        /// </summary>
        AmbientLight = 10,

        /// <summary>
        /// 呼吸灯
        /// </summary>
        BreathingLight = 11,

        /// <summary>
        /// 蜂鸣器
        /// </summary>
        Buzzer = 12,

        /// <summary>
        /// 振荡器
        /// </summary>
        Oscillation = 13,

        /// <summary>
        /// 气吹电缸
        /// </summary>
        AirBlowingMotor = 14,

        /// <summary>
        /// 脱枪头
        /// </summary>
        Electromagnet = 15,
    }
}