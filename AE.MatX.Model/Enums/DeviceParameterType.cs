namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    DeviceParameterType
    ///功能描述:  设备参数类型枚举（用于标识不同设备的配置参数）
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 设备参数类型枚举（用于标识不同设备的配置参数）
    /// </summary>
    public enum DeviceParameterType
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,

        // 移液机器臂处理参数

        /// <summary>
        /// 枪头偏移量
        /// </summary>
        LiquidTipOffset = 1,

        /// <summary>
        /// Y轴偏差
        /// </summary>
        LiquidDeviationY = 2,

        /// <summary>
        /// Z轴偏差
        /// </summary>
        LiquidDeviationZ = 3,

        /// <summary>
        /// G轴偏差
        /// </summary>
        LiquidDeviationG = 4,

        /// <summary>
        /// X轴加速度
        /// </summary>
        LiquidXAcceleration = 5,

        /// <summary>
        /// X轴减速度
        /// </summary>
        LiquidXDeceleration = 6,

        /// <summary>
        /// X轴最大行程
        /// </summary>
        LiquidMaxXAxis = 7,

        /// <summary>
        /// Y轴最大行程
        /// </summary>
        LiquidMaxYAxis = 8,

        /// <summary>
        /// Z轴最大行程
        /// </summary>
        LiquidMaxZAxis = 9,

        /// <summary>
        /// G轴最大行程
        /// </summary>
        LiquidMaxGAxis = 10,

        /// <summary>
        /// X轴最大速度
        /// </summary>
        LiquidMaxXSpeed = 11,

        /// <summary>
        /// Y轴最大速度
        /// </summary>
        LiquidMaxYSpeed = 12,

        /// <summary>
        /// Z轴最大速度
        /// </summary>
        LiquidMaxZSpeed = 13,

        /// <summary>
        /// G轴最大速度
        /// </summary>
        LiquidMaxGSpeed = 14,

        /// <summary>
        /// X轴速度
        /// </summary>
        LiquidXSpeed = 15,

        /// <summary>
        /// Y轴速度
        /// </summary>
        LiquidYSpeed = 16,

        /// <summary>
        /// Z轴速度
        /// </summary>
        LiquidZSpeed = 17,

        /// <summary>
        /// G轴速度
        /// </summary>
        LiquidGSpeed = 18,

        /// <summary>
        /// Z轴安全高度
        /// </summary>
        LiquidZSafe = 19,

        // 抓手机器臂参数

        /// <summary>
        /// X轴加速度
        /// </summary>
        GripperXAcceleration = 20,

        /// <summary>
        /// X轴减速度
        /// </summary>
        GripperXDeceleration = 21,

        /// <summary>
        /// X轴最大行程
        /// </summary>
        GripperMaxXAxis = 22,

        /// <summary>
        /// Y轴最大行程
        /// </summary>
        GripperMaxYAxis = 23,

        /// <summary>
        /// Z轴最大行程
        /// </summary>
        GripperMaxZAxis = 24,

        /// <summary>
        /// G轴最大行程
        /// </summary>
        GripperMaxGAxis = 25,

        /// <summary>
        /// R轴最大行程
        /// </summary>
        GripperMaxRAxis = 26,

        /// <summary>
        /// X轴最大速度
        /// </summary>
        GripperMaxXSpeed = 27,

        /// <summary>
        /// Y轴最大速度
        /// </summary>
        GripperMaxYSpeed = 28,

        /// <summary>
        /// Z轴最大速度
        /// </summary>
        GripperMaxZSpeed = 29,

        /// <summary>
        /// G轴最大速度
        /// </summary>
        GripperMaxGSpeed = 30,

        /// <summary>
        /// R轴最大速度
        /// </summary>
        GripperMaxRSpeed = 31,

        /// <summary>
        /// X轴速度
        /// </summary>
        GripperXSpeed = 32,

        /// <summary>
        /// Y轴速度
        /// </summary>
        GripperYSpeed = 33,

        /// <summary>
        /// Z轴速度
        /// </summary>
        GripperZSpeed = 34,

        /// <summary>
        /// G轴速度
        /// </summary>
        GripperGSpeed = 35,

        /// <summary>
        /// R轴速度
        /// </summary>
        GripperRSpeed = 36,

        /// <summary>
        /// X轴安全位置
        /// </summary>
        GripperXSafe = 37,

        /// <summary>
        /// Y轴安全位置
        /// </summary>
        GripperYSafe = 38,

        /// <summary>
        /// Z轴安全位置
        /// </summary>
        GripperZSafe = 39,

        /// <summary>
        /// G轴安全位置
        /// </summary>
        GripperGSafe = 40,

        /// <summary>
        /// R轴安全位置
        /// </summary>
        GripperRSafe = 41,

        // 气吹电缸参数

        /// <summary>
        /// 最大行程
        /// </summary>
        AirBlowingMaxAxis = 42,

        /// <summary>
        /// 最大速度
        /// </summary>
        AirBlowingMaxSpeed = 43,

        /// <summary>
        /// 当前速度
        /// </summary>
        AirBlowingSpeed = 44,

        /// <summary>
        /// 气吹电缸安全位置
        /// </summary>
        AirBlowingSafe = 45,
    }
}