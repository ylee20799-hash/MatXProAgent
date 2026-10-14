using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    ILineMotorBase
    ///功能描述:  定义行电机基类接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义行电机基类接口的操作约定
    /// </summary>
    public interface ILineMotorBase : ICanDeviceBase
    {
        /// <summary>
        /// 加速度
        /// </summary>
        public int Acceleration { get; }
        /// <summary>
        /// 减速度
        /// </summary>
        public int Deceleration { get; }
        /// <summary>
        /// 停止
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> MotorStop();
        /// <summary>
        /// 电机返回零点
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> ReturnZero();
        /// <summary>
        /// 获取电机位置
        /// </summary>
        /// <returns></returns>
        //public MethodResult<float> GetMotorPosition();
        public MethodResult<float> GetMotorPosition(int maxRetries = 3, int retryDelayMs = 100);
        /// <summary>
        /// 移动电机
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> GripMoveMotor(float position, short velocity);
        /// <summary>
        /// 前往回原点
        /// </summary>
        public MethodResult<bool> GoHome();
        /// <summary>
        /// 液体移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> LiquidMoveMotor(float position, short velocity);
        /// <summary>
        /// 获取电机字节
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        byte[] GetMotorByte(float position, int velocity);
    }
}
