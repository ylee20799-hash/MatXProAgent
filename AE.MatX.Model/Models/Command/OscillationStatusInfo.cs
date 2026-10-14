namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    OscillationStatusInfo
    ///功能描述:  封装振荡状态信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装振荡状态信息的数据及相关操作
    /// </summary>
    public class OscillationStatusInfo : BaseModel
    {
        /// <summary>
        /// 当前温度(4位浮点数)
        /// </summary>
        public float CurrentTemperature { get; set; }

        /// <summary>
        /// 夹紧状态(1位)
        /// </summary>
        public ClampStatus ClampStatus { get; set; }

        /// <summary>
        /// 运行状态(1位)
        /// </summary>
        public RunStatus RunStatus { get; set; }

        /// <summary>
        /// 加热状态(1位)
        /// </summary>
        public HeatingStatus HeatingStatus { get; set; }

        /// <summary>
        /// 速度(4位浮点数)
        /// </summary>
        public float Speed { get; set; }

        /// <summary>
        /// 获取状态摘要信息
        /// </summary>
        public string GetStatusSummary()
        {
            return $"温度: {CurrentTemperature}℃ | " +
                   $"夹紧: {ClampStatus} | " +
                   $"运行: {RunStatus} | " +
                   $"加热: {HeatingStatus} | " +
                   $"速度: {Speed}";
        }
    }
    // 生产状态枚举
    /*****************************************************************************
    ///类名称:    ClampStatus
    ///功能描述:  定义限制状态的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义限制状态的可选取值
    /// </summary>
    public enum ClampStatus
    {
        /// <summary>
        /// 松开状态
        /// </summary>
        Released = 0,

        /// <summary>
        /// 夹紧状态
        /// </summary>
        Clamped = 1
    }

    /*****************************************************************************
    ///类名称:    RunStatus
    ///功能描述:  定义运行状态的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义运行状态的可选取值
    /// </summary>
    public enum RunStatus
    {
        /// <summary>
        /// 停止状态
        /// </summary>
        Stopped = 0,

        /// <summary>
        /// 运行中
        /// </summary>
        Running = 1,

        /// <summary>
        /// 正在停止中
        /// </summary>
        Stopping = 2
    }

    /*****************************************************************************
    ///类名称:    HeatingStatus
    ///功能描述:  定义加热状态的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义加热状态的可选取值
    /// </summary>
    public enum HeatingStatus
    {
        /// <summary>
        /// 停止加热
        /// </summary>
        Stopped = 0,

        /// <summary>
        /// 加热中
        /// </summary>
        Heating = 1
    }
}
