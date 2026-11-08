using AE.MatX.Model.Models;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;

namespace AE.MatX.HardWare.CanDevice
{
    /*****************************************************************************
    ///类名称:    GripperDevice
    ///功能描述:  提供夹爪设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供夹爪设备的设备控制与状态
    /// </summary>
    public class GripperDevice : IGripperDevice
    {

        /// <summary>
        /// 初始化夹爪设备的新实例
        /// </summary>
        public GripperDevice()
        {
            // 轴行程限制
            MaxXAxis = AppSession.Instance[0].CanContext.GripperMaxXAxis;
            MaxYAxis = AppSession.Instance[0].CanContext.GripperMaxYAxis;
            MaxZAxis = AppSession.Instance[0].CanContext.GripperMaxZAxis;
            MaxRAxis = AppSession.Instance[0].CanContext.GripperMaxRAxis;
            MaxGAxis = AppSession.Instance[0].CanContext.GripperMaxGAxis;

            // 轴速度限制
            MaxXSpeed = (short)AppSession.Instance[0].CanContext.GripperMaxXSpeed;
            MaxYSpeed = (short)AppSession.Instance[0].CanContext.GripperMaxYSpeed;
            MaxZSpeed = (short)AppSession.Instance[0].CanContext.GripperMaxZSpeed;
            MaxGSpeed = (short)AppSession.Instance[0].CanContext.GripperMaxGSpeed;
            MaxRSpeed = (short)AppSession.Instance[0].CanContext.GripperMaxRSpeed;

            // 初始化
            XAxisCan = new LineMotorBase(AppSession.Instance[0].CanContext.GripperCanIdX,
                AppSession.Instance[0].CanContext.GripperCanIdXAcceleration,
                AppSession.Instance[0].CanContext.GripperCanIdXDeceleration);
            YAxisCan = new MotorBase(AppSession.Instance[0].CanContext.GripperCanIdY);
            ZAxisCan = new MotorBase(AppSession.Instance[0].CanContext.GripperCanIdZ);
            RAxisCan = new MotorBase(AppSession.Instance[0].CanContext.GripperCanIdR);
            GAxisCan = new MotorBase(AppSession.Instance[0].CanContext.GripperCanIdG);
            CanService.Init();
        }

        #region 属性
        /// <summary>
        /// 获取或设置最大横向轴
        /// </summary>
        public float MaxXAxis { get; }
        /// <summary>
        /// 获取或设置最大纵向轴
        /// </summary>
        public float MaxYAxis { get; }
        /// <summary>
        /// 获取或设置最大垂直方向轴
        /// </summary>
        public float MaxZAxis { get; }
        /// <summary>
        /// 获取或设置最大半径轴
        /// </summary>
        public float MaxRAxis { get; }
        /// <summary>
        /// 获取或设置最大增益轴
        /// </summary>
        public float MaxGAxis { get; }
        /// <summary>
        /// 获取或设置最大横向速度
        /// </summary>
        public short MaxXSpeed { get; }
        /// <summary>
        /// 获取或设置最大纵向速度
        /// </summary>
        public short MaxYSpeed { get; }
        /// <summary>
        /// 获取或设置最大垂直方向速度
        /// </summary>
        public short MaxZSpeed { get; }
        /// <summary>
        /// 获取或设置最大增益速度
        /// </summary>
        public short MaxGSpeed { get; }
        /// <summary>
        /// 获取或设置最大半径速度
        /// </summary>
        public short MaxRSpeed { get; }
        /// <summary>
        /// 获取或设置横向轴总线
        /// </summary>
        public ILineMotorBase XAxisCan { get; }
        /// <summary>
        /// 获取或设置纵向轴总线
        /// </summary>
        public IMotorBase YAxisCan { get; }
        /// <summary>
        /// 获取或设置垂直方向轴总线
        /// </summary>
        public IMotorBase ZAxisCan { get; }
        /// <summary>
        /// 获取或设置半径轴总线
        /// </summary>
        public IMotorBase RAxisCan { get; }
        /// <summary>
        /// 获取或设置增益轴总线
        /// </summary>
        public IMotorBase GAxisCan { get; }

        /// <summary>
        /// 保存横向轴位置
        /// </summary>
        private float? xAxisPosition = null;
        /// <summary>
        /// 保存纵向轴位置
        /// </summary>
        private float? yAxisPosition = null;
        /// <summary>
        /// 保存垂直方向轴位置
        /// </summary>
        private float? zAxisPosition = null;
        /// <summary>
        /// 保存半径轴位置
        /// </summary>
        private float? rAxisPosition = null;
        /// <summary>
        /// 保存增益轴位置
        /// </summary>
        private float? gAxisPosition = null;
        #endregion

        #region 主要方法

        /// <summary>
        /// 横向轴
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> XAxis(float position, short velocity)
        {
            try
            {
                if (MaxXAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxXSpeed < velocity)
                {
                    velocity = MaxXSpeed;
                }
                //if (xAxisPosition == null)
                //{
                //    MethodResult<float> result = GetXAxis();
                //    if (result.IsSuccessful)
                //    {
                //        xAxisPosition = result.Data;
                //    }
                //    else
                //    {
                //        return MethodResult<bool>.Fail("X获取位置失败");
                //    }
                //}
                MethodResult<bool> motor = XAxisCan.GripMoveMotor(position, velocity);
                //if (motor.IsSuccessful)
                //{
                //    var gap = Math.Abs(position - xAxisPosition ?? 0);
                //    var speed = gap / velocity;
                //    Thread.Sleep((int)(speed * 1000));
                //    xAxisPosition = position;
                //}
                return motor;
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 纵向轴
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> YAxis(float position, short velocity)
        {
            try
            {
                if (MaxYAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxYSpeed < velocity)
                {
                    velocity = MaxYSpeed;
                }
                MethodResult<bool> motor = YAxisCan.MoveMotor(position, velocity);
                return motor;
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 垂直方向轴
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> ZAxis(float position, short velocity)
        {
            try
            {
                if (MaxZAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxZSpeed < velocity)
                {
                    velocity = MaxZSpeed;
                }
                MethodResult<bool> motor = ZAxisCan.MoveMotor(position, velocity);
                return motor;
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 半径轴
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> RAxis(float position, short velocity)
        {
            try
            {
                if (MaxRAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxRSpeed < velocity)
                {
                    velocity = MaxRSpeed;
                }
                MethodResult<bool> motor = RAxisCan.MoveMotor(position, velocity);
                return motor;
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 增益轴
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> GAxis(float position, short velocity)
        {
            try
            {
                if (MaxGAxis < position)
                {
                    return MethodResult<bool>.Fail($"移动失败，超出安全高度");
                }
                if (MaxGSpeed < velocity)
                {
                    velocity = MaxGSpeed;
                }
                MethodResult<bool> motor = GAxisCan.MoveMotor(position, velocity);
                return motor;
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取横向轴
        /// </summary>
        public MethodResult<float> GetXAxis()
        {
            try
            {
                MethodResult<float> result = XAxisCan.GetMotorPosition();
                return result;
            }
            catch (Exception e)
            {
                return MethodResult<float>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取纵向轴
        /// </summary>
        public MethodResult<float> GetYAxis()
        {
            try
            {
                MethodResult<float> result = YAxisCan.GetMotorPosition();
                return result;
            }
            catch (Exception e)
            {
                return MethodResult<float>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取垂直方向轴
        /// </summary>
        public MethodResult<float> GetZAxis()
        {
            try
            {
                MethodResult<float> result = ZAxisCan.GetMotorPosition();
                return result;
            }
            catch (Exception e)
            {
                return MethodResult<float>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取半径轴
        /// </summary>
        public MethodResult<float> GetRAxis()
        {
            try
            {
                MethodResult<float> result = RAxisCan.GetMotorPosition();
                return result;
            }
            catch (Exception e)
            {
                return MethodResult<float>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取增益轴
        /// </summary>
        public MethodResult<float> GetGAxis()
        {
            try
            {
                MethodResult<float> result = GAxisCan.GetMotorPosition();
                return result;
            }
            catch (Exception e)
            {
                return MethodResult<float>.Fail($"{e}");
            }
        }
        /// <summary>
        /// 夹爪初始化
        /// </summary>
        public MethodResult<bool> GripperInit()
        {
            try
            {
                MethodResult<bool> resultX = ZAxisCan.ReturnZero();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{ZAxisCan.MotorId}恢复原点失败;");
                }
                resultX = ZAxisCan.IsGoHome();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{ZAxisCan.MotorId}恢复原点失败;");
                }
                MethodResult<bool> motor = ZAxisCan.MoveMotor(10, 100);
                if (!motor.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{ZAxisCan.MotorId}移动失败;");
                }
                resultX = YAxisCan.ReturnZero();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{YAxisCan.MotorId}恢复原点失败;");
                }
                resultX = YAxisCan.IsGoHome();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{YAxisCan.MotorId}恢复原点失败;");
                }
                motor = YAxisCan.MoveMotor(200, 50);
                if (!motor.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{YAxisCan.MotorId}移动失败;");
                }
                resultX = GAxisCan.ReturnZero();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{GAxisCan.MotorId}恢复原点失败;");
                }
                resultX = GAxisCan.IsGoHome();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{GAxisCan.MotorId}恢复原点失败;");
                }
                resultX = RAxisCan.ReturnZero();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{RAxisCan.MotorId}恢复原点失败;");
                }
                resultX = RAxisCan.IsGoHome();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{RAxisCan.MotorId}恢复原点失败;");
                }
                resultX = XAxisCan.GoHome();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{XAxisCan.MotorId}恢复原点失败;");
                }
                motor = XAxisCan.GripMoveMotor(1250, 200);
                if (!motor.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"X轴移动失败:{motor.Msg}");
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 恢复原点
        /// </summary>
        public MethodResult<bool> RestoreOrigin()
        {
            try
            {
                MethodResult<bool> resultX = XAxisCan.ReturnZero();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{XAxisCan.MotorId}恢复原点失败;");
                }
                MethodResult<bool> result = YAxisCan.ReturnZero();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{YAxisCan.MotorId}恢复原点失败;");
                }
                result = ZAxisCan.ReturnZero();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{ZAxisCan.MotorId}恢复原点失败;");
                }
                result = RAxisCan.ReturnZero();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{RAxisCan.MotorId}恢复原点失败;");
                }
                result = GAxisCan.ReturnZero();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{GAxisCan.MotorId}恢复原点失败;");
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }

        }

        /// <summary>
        /// 判断是否恢复原点
        /// </summary>
        public MethodResult<bool> IsRestoreOrigin()
        {
            try
            {
                MethodResult<float> resultX = XAxisCan.GetMotorPosition();
                if (!resultX.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{XAxisCan.MotorId}停止失败;");
                }
                if (resultX.Data > 0)
                {
                    return MethodResult<bool>.Success(false);
                }
                MethodResult<bool> result = YAxisCan.IsReturnZero();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{YAxisCan.MotorId}查询失败;");
                }
                if (!result.Data)
                {
                    return MethodResult<bool>.Success(false);
                }
                result = ZAxisCan.IsReturnZero();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{ZAxisCan.MotorId}查询失败;");
                }
                if (!result.Data)
                {
                    return MethodResult<bool>.Success(false);
                }
                result = RAxisCan.IsReturnZero();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{RAxisCan.MotorId}查询失败;");
                }
                if (!result.Data)
                {
                    return MethodResult<bool>.Success(false);
                }
                result = GAxisCan.IsReturnZero();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{GAxisCan.MotorId}查询失败;");
                }
                if (!result.Data)
                {
                    return MethodResult<bool>.Success(false);
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 垂直方向轴切换制动
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> ZAxisSwitchBrake(bool isOpen)
        {
            try
            {
                MethodResult<bool> result = ZAxisCan.SwitchBrake(isOpen);
                return result;
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        public MethodResult<bool> SetAxisEnabled(AE.MatX.Model.Enums.ArmMoveLocation axis, bool enabled)
        {
            return MethodResult<bool>.Fail("CAN抓手暂不支持单轴使能切换");
        }

        /// <summary>
        /// 功率关闭
        /// </summary>
        public MethodResult<bool> PowerOff()
        {
            try
            {
                MethodResult<bool> result = XAxisCan.MotorStop();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{XAxisCan.MotorId}停止失败;");
                }
                result = YAxisCan.PowerOff();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{YAxisCan.MotorId}断电失败;");
                }
                result = ZAxisCan.PowerOff();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{ZAxisCan.MotorId}断电失败;");
                }
                result = RAxisCan.PowerOff();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{RAxisCan.MotorId}断电失败;");
                }
                result = GAxisCan.PowerOff();
                if (!result.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"{GAxisCan.MotorId}断电失败;");
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }


        #endregion

        #region 辅助方法




        #endregion
    }
}
