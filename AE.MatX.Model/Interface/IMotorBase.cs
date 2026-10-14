using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IMotorBase
    ///功能描述:  定义电机基类接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义电机基类接口的操作约定
    /// </summary>
    public interface IMotorBase : ICanDeviceBase
    {
        /// <summary>
        /// 电机刹车开关
        /// </summary>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public MethodResult<bool> SwitchBrake(bool isOpen);
        /// <summary>
        /// 判断电机是否返回零点
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> IsReturnZero();
        /// <summary>
        /// 电机断电
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> PowerOff();
        /// <summary>
        /// 电机返回零点
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> ReturnZero();
        /// <summary>
        /// 获取电机位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<float> GetMotorPosition();
        /// <summary>
        /// 移动电机
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> MoveMotor(float position, short velocity);
        /// <summary>
        /// 查询电机
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> SearchMotor();
        /// <summary>
        /// 是否回零
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> IsGoHome();

        /// <summary>
        /// 获取枪头的ZMove
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> GetTipMoveMotor(float position, short velocity);
        /// <summary>
        /// 切换电磁铁
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> SwitchElectromagnet(bool isOpen);
        /// <summary>
        /// 获取电机字节
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        byte[] GetMotorByte(float position, int velocity);
        /// <summary>
        /// 垂直方向移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public  MethodResult<bool> ZMoveMotor(float position, short velocity);
        /// <summary>
        /// 纵向移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> YMoveMotor(float position, short velocity);
    }
}
