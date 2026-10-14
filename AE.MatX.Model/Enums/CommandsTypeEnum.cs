using System.ComponentModel;

namespace WindowBusiness.Enums
{
    /*****************************************************************************
    ///类名称:    CommandsTypeEnum
    ///功能描述:  定义命令类型枚举的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义命令类型枚举的可选取值
    /// </summary>
    public enum CommandsTypeEnum
    {

        #region 逻辑指令

        /// <summary>
        /// 表示条件选项
        /// </summary>
        [Description("If")]
        If,
        /// <summary>
        /// 表示其他选项
        /// </summary>
        [Description("Else")]
        Else,
        /// <summary>
        /// 表示分组选项
        /// </summary>
        [Description("Group")]
        Group,
        /// <summary>
        /// 表示循环选项
        /// </summary>
        [Description("Loop")]
        Loop,
        /// <summary>
        /// 表示用户输入选项
        /// </summary>
        [Description("User Input")]
        UserInput,
        /// <summary>
        /// 表示设置变量选项
        /// </summary>
        [Description("Set Variable")]
        SetVariable,
        /// <summary>
        /// 表示启动计时器选项
        /// </summary>
        [Description("Start Timer")]
        StartTimer,
        /// <summary>
        /// 表示等待用于计时器选项
        /// </summary>
        [Description("Wait For Timer")]
        WaitForTimer,
        /// <summary>
        /// 表示等待选项
        /// </summary>
        [Description("Wait")]
        Wait,
        /// <summary>
        /// 表示启动应用程序选项
        /// </summary>
        [Description("Start Application")]
        StartApplication,
        /// <summary>
        /// 表示子程序选项
        /// </summary>
        [Description("Subroutine")]
        Subroutine,
        /// <summary>
        /// 表示子程序执行选项
        /// </summary>
        [Description("SubroutineExecute")]
        SubroutineExecute,
        /// <summary>
        /// 表示用户输入对话框选项
        /// </summary>
        [Description("UserInputDialog")]
        UserInputDialog,

        #endregion

        #region 抓手机械臂指令

        /// <summary>
        /// 表示转运选项
        /// </summary>
        [Description("Transfer")]
        Transfer,
        /// <summary>
        /// 表示图形移动机械臂选项
        /// </summary>
        [Description("GRAMove Arm")]
        GRAMoveArm,
        /// <summary>
        /// 表示获取夹指选项
        /// </summary>
        [Description("Get Fingers")]
        GetFingers,
        /// <summary>
        /// 表示释放夹指选项
        /// </summary>
        [Description("Drop Fingers")]
        DropFingers,

        #endregion

        #region 抓手机械臂指令

        /// <summary>
        /// 表示获取吸头选项
        /// </summary>
        [Description("Get Tips")]
        GetTips,
        /// <summary>
        /// 表示丢弃吸头选项
        /// </summary>
        [Description("Drop Tips")]
        DropTips,
        /// <summary>
        /// 表示吸液选项
        /// </summary>
        [Description("Aspirate")]
        Aspirate,
        /// <summary>
        /// 表示分液选项
        /// </summary>
        [Description("Dispense")]
        Dispense,
        /// <summary>
        /// 表示混匀选项
        /// </summary>
        [Description("Mix")]
        Mix,
        /// <summary>
        /// 表示移液机械臂移动机械臂选项
        /// </summary>
        [Description("PRAMove Arm")]
        PRAMoveArm,

        #endregion

        #region 设备指令

        /// <summary>
        /// 表示旋涂涂膜选项
        /// </summary>
        [Description("SpinCoat")]
        SpinCoat,
        /// <summary>
        /// 表示环境光源选项
        /// </summary>
        [Description("AmbientLight")]
        AmbientLight,
        /// <summary>
        /// 表示相机选项
        /// </summary>
        [Description("Camera")]
        Camera,
        /// <summary>
        /// 表示振荡器选项
        /// </summary>
        [Description("Shaker")]
        Shaker,
        /// <summary>
        /// 表示封膜膜设置选项
        /// </summary>
        [Description("Sealing FilmSetting")]
        SealingFilmSetting,
        /// <summary>
        /// 表示封膜膜启动选项
        /// </summary>
        [Description("Sealing FilmSStart")]
        SealingFilmStart,
        /// <summary>
        /// 表示气体吹气选项
        /// </summary>
        [Description("Air Blow")]
        AirBlow,
        /// <summary>
        /// 表示真空泵选项
        /// </summary>
        [Description("Vacuum Pump")]
        VacuumPump,
        /// <summary>
        /// 表示侧向吹气选项
        /// </summary>
        [Description("SideBlowning")]
        SideBlowning,
        /// <summary>
        /// 表示真空闪蒸选项
        /// </summary>
        [Description("VacuumFlash")]
        VacuumFlash,
        /// <summary>
        /// 表示加热孔板选项
        /// </summary>
        [Description("HotPlate")]
        HotPlate
        #endregion

    }
}
