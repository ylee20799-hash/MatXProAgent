using AE.MatX.Utility;
using System.Diagnostics;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DeviceHelper;

namespace AE.MatX.HardWare.CanDevice
{
    /*****************************************************************************
    ///类名称:    MotorBase
    ///功能描述:  封装电机基类的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装电机基类的数据及相关操作
    /// </summary>
    public class MotorBase : IMotorBase
    {

        /// <summary>
        /// 初始化电机基类的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        public MotorBase(int motorId)
        {
            CanService.Init();
            MotorId = motorId;
        }

        #region 属性
        /// <summary>
        /// 保存锁定
        /// </summary>
        private readonly static object _lock=new object();
        /// <summary>
        /// 获取或设置电机标识
        /// </summary>
        public int MotorId { get; }

        #endregion

        #region 主要方法

        /// <summary>
        /// 切换制动
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public virtual MethodResult<bool> SwitchBrake(bool isOpen)
        {
            try
            {
                var bytes = CanMessageHelper.SwitchBrake(MotorId, out int frameId, isOpen);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 判断是否返回零点
        /// </summary>
        public virtual MethodResult<bool> IsReturnZero()
        {
            try
            {
                var bytes = CanMessageHelper.IsReturnZero(MotorId, out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                var receive = CanService.Instance.GetReceive(MotorId.ToString("X2"));
                if (receive == null)
                {
                    return MethodResult<bool>.Fail($"接收超时");
                }
                var hexStr = receive.ToHexStr();
                if (hexStr.StartsWith("00 0D 01"))
                {
                    return MethodResult<bool>.Success(true);
                }
                else if (hexStr.StartsWith("00 0D 00"))
                {
                    return MethodResult<bool>.Success(false);
                }
                return MethodResult<bool>.Fail($"接收到未知状态");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 判断是否前往回原点
        /// </summary>
        public virtual MethodResult<bool> IsGoHome()
        {

            try
            {
                Stopwatch timer = Stopwatch.StartNew();
                int delayms = 30000;
                byte[]? receive;
                string hexStr;
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    receive = CanService.Instance.GetReceive((MotorId).ToString("X2"));
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("02 00 00"))
                    {
                        Debug.Write(11111111);
                        return MethodResult<bool>.Success();
                    }
                    else if (hexStr.StartsWith("60 00 00"))
                    {
                        continue;

                    }
                    else { return MethodResult<bool>.Fail($"回零失败"); }
                }
                return MethodResult<bool>.Fail();
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 功率关闭
        /// </summary>
        public virtual MethodResult<bool> PowerOff()
        {
            try
            {
                var bytes = CanMessageHelper.PowerOff(MotorId, out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 返回零点
        /// </summary>
        public virtual MethodResult<bool> ReturnZero()
        {
            try
            {
                var bytes = CanMessageHelper.ReturnZero(MotorId, out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取电机位置
        /// </summary>
        public virtual MethodResult<float> GetMotorPosition()
        {
           
                try
                {
                    var bytes = CanMessageHelper.GetPosition(MotorId, out int frameId);
                    CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                    var receive = CanService.Instance.GetReceive(MotorId.ToString("X2"), 1000);
                    if (receive == null)
                    {
                        return MethodResult<float>.Fail($"接收超时");
                    }
                    var hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("10 00"))
                    {
                        float p = ByteHelper.ByteArrayToFloat(receive.SubArray(2, 4));

                        return MethodResult<float>.Success(p);
                    }
                    return MethodResult<float>.Fail($"接收到未知状态");
                }
                catch (Exception e)
                {
                    return MethodResult<float>.Fail($"{e}");
                }
            
            
        }
      
        /// <summary>
        /// 移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public virtual MethodResult<bool> MoveMotor(float position, short velocity)
        {
            try
            {
                try
                {
                    var bytes = CanMessageHelper.SetPosition(MotorId, out int frameId, position, velocity);
                    CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                    var ackReceived = WaitForAck(MotorId.ToString("X2"), 30000, "60 00 00 00");
                    if (!ackReceived)
                    {
                        return MethodResult<bool>.Fail("未收到设备确认响应");
                    }
                    if(MotorId==28||MotorId==29)
                    {
                        return MethodResult<bool>.Success();
                    }
                    // 等待位置到达
                    return WaitForPosition(position, 30000);
                }
                catch (Exception e)
                {
                    return MethodResult<bool>.Fail($"移动过程中发生错误: {e.Message}");
                }
                
            }
            catch (Exception e)
            {

                throw;
            }
        }

        /// <summary>
        /// 等待用于应答
        /// </summary>
        /// <param name="hexKey">十六进制键</param>
        /// <param name="timeoutMs">超时时间毫秒</param>
        /// <param name="expectedAck">预期应答</param>
        private bool WaitForAck(string hexKey, int timeoutMs, string expectedAck)
        {
            Stopwatch timer = Stopwatch.StartNew();
            while (timer.ElapsedMilliseconds < timeoutMs)
            {
                var receive = CanService.Instance.GetReceive(hexKey, 100);
                if (receive != null)
                {
                    string hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith(expectedAck))
                    {
                        return true;
                    }
                }
                Thread.Sleep(3);
            }
            return false;
        }

        /// <summary>
        /// 等待用于位置
        /// </summary>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="timeoutMs">超时时间毫秒</param>
        private MethodResult<bool> WaitForPosition(float targetPosition, int timeoutMs)
        {
            Stopwatch timer = Stopwatch.StartNew();
            int consecutiveInPositionCount = 0;
            const int REQUIRED_CONSECUTIVE_COUNT = 5;

            while (timer.ElapsedMilliseconds < timeoutMs)
            {
                var positionResult = GetMotorPosition();
                if (positionResult.IsSuccessful)
                {
                    if (Math.Abs(positionResult.Data - targetPosition) < 0.1)
                    {
                        consecutiveInPositionCount++;
                        if (consecutiveInPositionCount >= REQUIRED_CONSECUTIVE_COUNT)
                        {
                            return MethodResult<bool>.Success();
                        }
                    }
                    else
                    {
                        consecutiveInPositionCount = 0;
                    }
                }
                Thread.Sleep(10);
            }
            return MethodResult<bool>.Fail("未在规定时间内到位");
        }

        /// <summary>
        /// 搜索电机
        /// </summary>
        public virtual MethodResult<bool> SearchMotor()
        {
            try
            {
                var bytes = CanMessageHelper.SearchMotor(MotorId, out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                var receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"));
                if (receive == null)
                {
                    return MethodResult<bool>.Fail($"接收超时");
                }
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取吸头移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> GetTipMoveMotor(float position, short velocity)
        {
            try
            {
                var bytes = CanMessageHelper.SetPosition(MotorId, out int frameId, position, velocity);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                Stopwatch timer = Stopwatch.StartNew();
                int delayms = 30000;
                byte[]? receive;
                string hexStr;
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("60 00 00 00"))
                    {
                        return MethodResult<bool>.Success();
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"回零失败");
                    }
                }
                return MethodResult<bool>.Fail($"回零失败");

            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"回零失败");
            }
        }

        /// <summary>
        /// 获取电机字节
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public byte[] GetMotorByte(float position, int velocity)
        {
            return new byte[8];
        }

        /// <summary>
        /// 切换电磁铁
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> SwitchElectromagnet(bool isOpen)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 垂直方向移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> ZMoveMotor(float position, short velocity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 纵向移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> YMoveMotor(float position, short velocity)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region 辅助方法




        #endregion

    }
}
