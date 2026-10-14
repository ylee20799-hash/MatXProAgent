using AE.MatX.Model.Enums;
using AE.MatX.Model.Entities;
using AE.MatX.Model.Interface;

namespace AE.MatX.Model
{
    /// <summary>
    /// 定义切换实例函数
    /// </summary>
    /// <param name="instanceNumber">实例编号</param>
    public delegate bool SwitchInstanceFunc(InstanceNumber instanceNumber);
    /*****************************************************************************
    ///类名称:    DelegateCenter
    ///功能描述:  封装委托中心的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装委托中心的数据及相关操作
    /// </summary>
    public class DelegateCenter
    {
        #region Device

        /// <summary>
        /// 旋涂仪
        /// </summary>
        public static Action<string> SpinCoatStart = null;
        /// <summary>
        /// 气吹
        /// </summary>
        public static Action<string> AirBlowing = null;
        /// <summary>
        /// 环境光
        /// </summary>
        public static Action<string> AmbientLight = null;
        /// <summary>
        /// 真空泵
        /// </summary>
        public static Action<string> VacuumPump = null;
        /// <summary>
        /// 振荡器
        /// </summary>
        public static Action<string> Oscillator = null;
        /// <summary>
        /// 封膜仪参数设置
        /// </summary>
        public static Action<string> SealingFilmSetting = null;
        /// <summary>
        /// 封膜仪封膜
        /// </summary>
        public static Action<string> SealingFilmStart = null;
        /// <summary>
        /// 侧面气吹
        /// </summary>
        public static Action<string> SideBlowing = null;
        /// <summary>
        /// 相机
        /// </summary>
        public static Action<string> Camera = null;
        /// <summary>
        /// 闪蒸
        /// </summary>
        public static Action<string> VacuumFlashDoorDevice = null;

        #endregion

        #region GRA

        /// <summary>
        /// 转移
        /// </summary>
        public static Action<string, int, int> Transfer = null;
        /// <summary>
        /// 移动机械手
        /// </summary>
        public static Action<string> MoveArmGRA = null;
        /// <summary>
        /// 获取夹爪
        /// </summary>
        public static Action<string> GetFingers = null;
        /// <summary>
        /// 放夹爪
        /// </summary>
        public static Action<string> DropFingers = null;

        #endregion

        #region Logic

        /// <summary>
        /// 保存等待
        /// </summary>
        public static Action<int> Wait = null;
        /// <summary>
        /// 保存用户输入
        /// </summary>
        public static Action<string> UserInput = null;
        /// <summary>
        /// 保存等待用于计时器
        /// </summary>
        public static Action<int> WaitForTimer = null;
        /// <summary>
        /// 保存启动计时器
        /// </summary>
        public static Action<int, int> StartTimer = null;
        /// <summary>
        /// 保存启动应用程序
        /// </summary>
        public static Func<string, bool, Task<int>> StratApplication = null;

        #endregion

        #region PGA

        /// <summary>
        /// 取枪头
        /// </summary>
        public static Action<string> GetTips = null;
        /// <summary>
        /// 丢枪头
        /// </summary>
        public static Action<string> DropTips = null;
        /// <summary>
        /// 吸液
        /// </summary>
        public static Action<string, int> Aspirate = null;
        /// <summary>
        /// 分液
        /// </summary>
        public static Action<string, int> Dispense = null;
        /// <summary>
        /// 混合
        /// </summary>
        public static Action<string, int, int> Mix = null;
        /// <summary>
        /// 移动机械手
        /// </summary>
        public static Action<string> MoveArmPGA = null;

        #endregion

        /// <summary>
        /// 界面日志显示委托
        /// </summary>
        public static Action<LogType, string, TipType> AddLog;

        /// <summary>
        /// 保存液体设备初始化
        /// </summary>
        public static Action LiquidDeviceInit = null;
        /// <summary>
        /// 保存夹爪设备初始化
        /// </summary>
        public static Action GripperDeviceInit = null;

        /// <summary>
        /// 保存脚本新建回调
        /// </summary>
        public static Action<string, ScriptType> ScriptNewCallback = null;
        /// <summary>
        /// 保存脚本打开回调
        /// </summary>
        public static Action<ScriptEntity> ScriptOpenCallback = null;
        /// <summary>
        /// 保存脚本新建
        /// </summary>
        public static Action ScriptNew = null;
        /// <summary>
        /// 保存脚本打开
        /// </summary>
        public static Action ScriptOpen = null;
        /// <summary>
        /// 保存切换实例函数
        /// </summary>
        public static SwitchInstanceFunc SwitchInstanceFunc = null;
    }

    /// <summary>
    /// 定义连接关闭时的回调
    /// </summary>
    /// <param name="key">加密密钥</param>
    public delegate void ClosedCallback(string key);
    /// <summary>
    /// 定义连接成功时的回调
    /// </summary>
    /// <param name="key">加密密钥</param>
    public delegate void ConnectedCallback(string key);
    /// <summary>
    /// 定义接收数据时的回调
    /// </summary>
    /// <param name="key">加密密钥</param>
    /// <param name="data">数据</param>
    public delegate void ReceiveCallback(string key, byte[] data);
    /// <summary>
    /// 定义连接失败时的回调
    /// </summary>
    /// <param name="key">加密密钥</param>
    /// <param name="msg">消息</param>
    public delegate void ConnectFailedCallback(string key, string msg);
}
