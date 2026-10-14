using AE.MatX.Model.Models;
using AE.MatX.Model.Interface;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
{
    /*****************************************************************************
    ///类名称:    AirBlowingMotorDevice
    ///功能描述:  提供气体吹气电机设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供气体吹气电机设备的设备控制与状态
    /// </summary>
    public class AirBlowingMotorDevice : MotorBase, IAirBlowingMotorDevice
    {

        /// <summary>
        /// 初始化气体吹气电机设备的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        /// <param name="maxAxis">最大轴</param>
        /// <param name="maxSpeed">最大速度</param>
        public AirBlowingMotorDevice(int motorId, float maxAxis, short maxSpeed) : base(motorId)
        {
            MaxAxis = maxAxis;
            MaxSpeed = maxSpeed;
        }

        #region 属性

        /// <summary>
        /// 获取或设置最大轴
        /// </summary>
        public float MaxAxis { get; }

        /// <summary>
        /// 获取或设置最大速度
        /// </summary>
        public short MaxSpeed { get; }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public override MethodResult<bool> MoveMotor(float position, short velocity)
        {
            if (MaxAxis < position)
            {
                return MethodResult<bool>.Fail($"移动失败，超出安全高度");
            }
            if (MaxSpeed < velocity)
            {
                velocity = MaxSpeed;
            }
            return base.MoveMotor(position, velocity);
        }

        #endregion

    }
}
