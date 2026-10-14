namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    CanContext
    ///功能描述:  封装总线上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装总线上下文的数据及相关操作
    /// </summary>
    public class CanContext
    {

        /// <summary>
        /// 获取或设置参数比例
        /// </summary>
        public int P_Ratio { get; } = 12000;
        /// <summary>
        /// 获取或设置状态比例
        /// </summary>
        public int S_Ratio { get; } = 120000;

        #region Id 
        /// <summary>
        /// 移液y轴CanId
        /// </summary>
        public List<int> LiquidCanIdY { get; set; } = new List<int> { 10, 11, 12, 13, 14, 15, 16, 17 };

        /// <summary>
        /// 移液Z轴CanId
        /// </summary>
        public List<int> LiquidCanIdZ { get; set; } = new List<int> { 20, 21, 22, 23, 24, 25, 26, 27 };

        /// <summary>
        /// 移液G轴CanId
        /// </summary>
        public List<int> LiquidCanIdG { get; set; } = new List<int> { 30, 31, 32, 33, 34, 35, 36, 37 };

        /// <summary>
        /// 移液X轴CanId
        /// </summary>
        public int LiquidCanIdX { get; set; } = 1;

        /// <summary>
        /// 脱枪头ID
        /// </summary>
        public int ElectromagnetCanId { get; set; } = 60;

        /// <summary>
        /// 抓手y轴CanId
        /// </summary>
        public int GripperCanIdY { get; set; } = 40;

        /// <summary>
        /// 抓手Z轴CanId
        /// </summary>
        public int GripperCanIdZ { get; set; } = 42;

        /// <summary>
        /// 抓手G轴CanId
        /// </summary>
        public int GripperCanIdG { get; set; } = 41;

        /// <summary>
        /// 抓手R轴CanId
        /// </summary>
        public int GripperCanIdR { get; set; } = 43;

        /// <summary>
        /// 抓手X轴CanId
        /// </summary>
        public int GripperCanIdX { get; set; } = 2;

        /// <summary>
        /// 内部氛围灯CanId
        /// </summary>
        public int AmbientLightCanId { get; set; } = 60;

        /// <summary>
        /// 运行灯CanId
        /// </summary>
        public int BreathingLightCanId { get; set; } = 60;

        /// <summary>
        /// 蜂鸣器CanId
        /// </summary>
        public int BuzzerCanId { get; set; } = 60;
        /// <summary>
        /// 振荡器1CanId
        /// </summary>
        public List<int> OscillationCanIds { get; set; } = new List<int> { 59 };
        /// <summary>
        /// 气吹电缸CanId
        /// </summary>
        public List<int> AirBlowingMotorCanIds { get; set; } = new List<int> { 28, 29 };
        #endregion

        #region 参数

        #region 移液

        /// <summary>
        /// Y轴偏差
        /// </summary>
        public List<float> LiquidDeviationYs { get; set; } = new();
        /// <summary>
        /// Z轴偏差
        /// </summary>
        public List<float> LiquidDeviationZs { get; set; } = new();
        /// <summary>
        /// G轴偏差
        /// </summary>
        public List<float> LiquidDeviationGs { get; set; } = new();

        /// <summary>
        /// X轴最大行程
        /// </summary>
        public float LiquidMaxXAxis { get; set; }
        /// <summary>
        /// Y轴最大行程
        /// </summary>
        public float LiquidMaxYAxis { get; set; } = new();
        /// <summary>
        /// Z轴最大行程
        /// </summary>
        public float LiquidMaxZAxis { get; set; } = new();
        /// <summary>
        /// G轴最大行程
        /// </summary>
        public float LiquidMaxGAxis { get; set; } = new();
        /// <summary>
        /// X轴最大速度
        /// </summary>
        public float LiquidMaxXSpeed { get; set; }
        /// <summary>
        /// Y轴最大速度
        /// </summary>
        public float LiquidMaxYSpeed { get; set; } = new();
        /// <summary>
        /// Z轴最大速度
        /// </summary>
        public float LiquidMaxZSpeed { get; set; } = new();
        /// <summary>
        /// G轴最大速度
        /// </summary>
        public float LiquidMaxGSpeed { get; set; } = new();
        /// <summary>
        /// X轴速度
        /// </summary>
        public float LiquidXSpeed { get; set; }
        /// <summary>
        /// Y轴速度
        /// </summary>
        public float LiquidYSpeed { get; set; } = new();
        /// <summary>
        /// Z轴速度
        /// </summary>
        public float LiquidZSpeed { get; set; } = new();
        /// <summary>
        /// G轴速度
        /// </summary>
        public float LiquidGSpeed { get; set; } = new();

        /// <summary>
        /// Z轴安全高度
        /// </summary>
        public float LiquidZSafe { get; set; }
        /// <summary>
        /// 是否已配置Z轴安全高度
        /// </summary>
        public bool HasLiquidZSafe { get; set; }
        /// <summary>
        /// 枪头偏移量
        /// </summary>
        public int LiquidTipOffset { get; set; } = 9;
        /// <summary>
        /// 移液X轴加速度
        /// </summary>
        public int LiquidCanIdXAcceleration { get; set; } = 5;
        /// <summary>
        /// 移液X轴减速度
        /// </summary>
        public int LiquidCanIdXDeceleration { get; set; } = 5;

        #endregion

        #region 抓手


        /// <summary>
        /// X轴最大行程
        /// </summary>
        public float GripperMaxXAxis { get; set; } = 5;

        /// <summary>
        /// Y轴最大行程
        /// </summary>
        public float GripperMaxYAxis { get; set; } = 5;

        /// <summary>
        /// Z轴最大行程
        /// </summary>
        public float GripperMaxZAxis { get; set; } = 5;

        /// <summary>
        /// G轴最大行程
        /// </summary>
        public float GripperMaxGAxis { get; set; } = 5;

        /// <summary>
        /// R轴最大行程
        /// </summary>
        public float GripperMaxRAxis { get; set; } = 5;

        /// <summary>
        /// X轴最大速度
        /// </summary>
        public float GripperMaxXSpeed { get; set; }
        /// <summary>
        /// Y轴最大速度
        /// </summary>
        public float GripperMaxYSpeed { get; set; }
        /// <summary>
        /// Z轴最大速度
        /// </summary>
        public float GripperMaxZSpeed { get; set; }
        /// <summary>
        /// G轴最大速度
        /// </summary>
        public float GripperMaxGSpeed { get; set; }
        /// <summary>
        /// R轴最大速度
        /// </summary>
        public float GripperMaxRSpeed { get; set; }
        /// <summary>
        /// X轴移动速度
        /// </summary>
        public float GripperXSpeed { get; set; }
        /// <summary>
        /// Y轴移动速度
        /// </summary>
        public float GripperYSpeed { get; set; }
        /// <summary>
        /// G轴移动速度
        /// </summary>
        public float GripperGSpeed { get; set; }
        /// <summary>
        /// R轴移动速度
        /// </summary>
        public float GripperRSpeed { get; set; }
        /// <summary>
        /// Z轴移动速度
        /// </summary>
        public float GripperZSpeed { get; set; }
        /// <summary>
        /// X轴安全位置
        /// </summary>
        public float GripperXSafe { get; set; }
        /// <summary>
        /// Y轴安全位置
        /// </summary>
        public float GripperYSafe { get; set; }
        /// <summary>
        /// Z轴安全位置
        /// </summary>
        public float GripperZSafe { get; set; }
        /// <summary>
        /// 是否已配置Z轴安全位置
        /// </summary>
        public bool HasGripperZSafe { get; set; }
        /// <summary>
        /// G轴安全位置
        /// </summary>
        public float GripperGSafe { get; set; }
        /// <summary>
        /// R轴安全位置
        /// </summary>
        public float GripperRSafe { get; set; }


        /// <summary>
        /// 抓手X轴加速度
        /// </summary>
        public int GripperCanIdXAcceleration { get; set; } = 5;

        /// <summary>
        /// 抓手X轴减速度
        /// </summary>
        public int GripperCanIdXDeceleration { get; set; } = 5;

        #endregion


        #region 气吹电缸

        /// <summary>
        /// 最大行程
        /// </summary>
        public List<float> AirBlowingMaxAxis { get; set; } = new();
        /// <summary>
        /// 最大速度
        /// </summary>
        public List<float> AirBlowingMaxSpeeds { get; set; } = new();
        /// <summary>
        /// 当前速度
        /// </summary>
        public List<float> AirBlowingSpeeds { get; set; } = new();
        /// <summary>
        /// 安全位置
        /// </summary>
        public List<float> AirBlowingSafes { get; set; } = new();

        #endregion


        #endregion

    }
}
