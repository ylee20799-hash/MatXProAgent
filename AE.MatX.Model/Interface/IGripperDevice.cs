using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IGripperDevice
    ///功能描述:  抓手机械臂
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 抓手机械臂
    /// </summary>
    public interface IGripperDevice : IDeviceBuildBase
    {
        /// <summary>
        /// 获取或设置最大横向轴
        /// </summary>
        float MaxXAxis { get; }
        /// <summary>
        /// 获取或设置最大纵向轴
        /// </summary>
        float MaxYAxis { get; }
        /// <summary>
        /// 获取或设置最大垂直方向轴
        /// </summary>
        float MaxZAxis { get; }
        /// <summary>
        /// 获取或设置最大半径轴
        /// </summary>
        float MaxRAxis { get; }
        /// <summary>
        /// 获取或设置最大增益轴
        /// </summary>
        float MaxGAxis { get; }
        /// <summary>
        /// 获取或设置最大横向速度
        /// </summary>
        short MaxXSpeed { get; }
        /// <summary>
        /// 获取或设置最大纵向速度
        /// </summary>
        short MaxYSpeed { get; }
        /// <summary>
        /// 获取或设置最大垂直方向速度
        /// </summary>
        short MaxZSpeed { get; }
        /// <summary>
        /// 获取或设置最大增益速度
        /// </summary>
        short MaxGSpeed { get; }
        /// <summary>
        /// 获取或设置最大半径速度
        /// </summary>
        short MaxRSpeed { get; }

        /// <summary>
        /// 获取或设置纵向轴总线
        /// </summary>
        IMotorBase YAxisCan { get; }
        /// <summary>
        /// 获取或设置垂直方向轴总线
        /// </summary>
        IMotorBase ZAxisCan { get; }
        /// <summary>
        /// 获取或设置半径轴总线
        /// </summary>
        IMotorBase RAxisCan { get; }
        /// <summary>
        /// 获取或设置增益轴总线
        /// </summary>
        IMotorBase GAxisCan { get; }
        /// <summary>
        /// 获取或设置横向轴总线
        /// </summary>
        ILineMotorBase XAxisCan { get; }

        /// <summary>
        /// X轴移动
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> XAxis(float position, short velocity);
        /// <summary>
        /// Y轴移动
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> YAxis(float position, short velocity);
        /// <summary>
        /// Z轴移动
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> ZAxis(float position, short velocity);
        /// <summary>
        /// R轴移动
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> RAxis(float position, short velocity);
        /// <summary>
        /// G轴移动
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> GAxis(float position, short velocity);
        /// <summary>
        /// 获取X轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<float> GetXAxis();
        /// <summary>
        /// 获取Y轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<float> GetYAxis();
        /// <summary>
        /// 获取Z轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<float> GetZAxis();
        /// <summary>
        /// 获取R轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<float> GetRAxis();
        /// <summary>
        /// 获取G轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<float> GetGAxis();
        /// <summary>
        /// 恢复原点
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> RestoreOrigin();
        /// <summary>
        /// 判断是否恢复原点
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> IsRestoreOrigin();
        /// <summary>
        /// Z轴刹车
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> ZAxisSwitchBrake(bool isOpen);
        /// <summary>
        /// 断电
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> PowerOff();

        /// <summary>
        /// 设置抓手Y、R、G轴使能状态。
        /// </summary>
        public MethodResult<bool> SetAxisEnabled(AE.MatX.Model.Enums.ArmMoveLocation axis, bool enabled);
        /// <summary>
        /// 抓手机械臂初始化
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> GripperInit();
    }
}
