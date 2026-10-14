using AE.MatX.Utility;
using System.Diagnostics;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;

namespace AE.MatX.HardWare.CanDevice
{
    /*****************************************************************************
    ///类名称:    LineMotorBase
    ///功能描述:  封装行电机基类的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装行电机基类的数据及相关操作
    /// </summary>
    public class LineMotorBase : ILineMotorBase
    {

        /// <summary>
        /// 初始化行电机基类的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        /// <param name="acceleration">加速度</param>
        /// <param name="deceleration">减速度</param>
        public LineMotorBase(int motorId, int acceleration, int deceleration)
        {
            MotorId = motorId;
            Acceleration = acceleration;
            Deceleration = deceleration;
            CanService.Init();
        }

        #region 属性
        /// <summary>
        /// 保存锁定
        /// </summary>
        private readonly static object _lock = new object();
        /// <summary>
        /// 获取或设置电机标识
        /// </summary>
        public int MotorId { get; }
        /// <summary>
        /// 获取或设置加速度
        /// </summary>
        public int Acceleration { get; }
        /// <summary>
        /// 获取或设置减速度
        /// </summary>
        public int Deceleration { get; }


        #endregion

        #region 主要方法

        /// <summary>
        /// 电机停止
        /// </summary>
        public MethodResult<bool> MotorStop()
        {
            try
            {
                var bytes = CanMessageHelper.LineStop(MotorId, out int frameId);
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
        public MethodResult<bool> ReturnZero()
        {
            try
            {
                var commands = CanMessageHelper.LineOriginPosition(MotorId);
                foreach (var command in commands)
                {
                    foreach (var setposition in command.SetpositionBytes)
                    {
                        CanService.Instance.CanDevice.Send(setposition.bytes, setposition.frameId.ToString());
                    }
                    Thread.Sleep(command.SleepTime);
                }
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
        /// <param name="maxRetries">最大重试</param>
        /// <param name="retryDelayMs">重试延时毫秒</param>
        public MethodResult<float> GetMotorPosition(int maxRetries = 3, int retryDelayMs = 100)
        {
            while (true)
            {
                if (!AppSession.Instance[0].GripXAixsIsMove && MotorId == 2 || !AppSession.Instance[0].LiquidXAixsIsMove && MotorId == 1)
                {
                    try
                    {
                        var bytes = CanMessageHelper.LineGetPosition(MotorId, out int frameId);
                        CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                        var receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                        if (receive == null)
                        {
                            return MethodResult<float>.Fail($"接收超时");
                        }
                        var hexStr = receive.ToHexStr();
                        if (hexStr.StartsWith("43 64 60 00"))
                        {
                            int p = ByteHelper.BitToInt32(receive.SubArray(4, 4));

                            return MethodResult<float>.Success(p / (float)AppSession.Instance[0].CanContext.P_Ratio);
                        }
                        return MethodResult<float>.Fail($"接收到未知状态");
                    }
                    catch (Exception e)
                    {
                        return MethodResult<float>.Fail($"{e}");
                    }
                }
            }
            //int retryCount = 0;

            //while (retryCount < maxRetries)
            //{
            //    try
            //    {
            //        var bytes = CanMessageHelper.LineGetPosition(MotorId, out int frameId);
            //        CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
            //        var receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);

            //        if (receive == null)
            //        {
            //            retryCount++;
            //            if (retryCount < maxRetries)
            //            {
            //                Thread.Sleep(retryDelayMs); 
            //                continue; 
            //            }
            //            return MethodResult<float>.Fail($"接收超时，重试{maxRetries}次后失败");
            //        }

            //        var hexStr = receive.ToHexStr();
            //        if (hexStr.StartsWith("43 64 60 00"))
            //        {
            //            int p = ByteHelper.BitToInt32(receive.SubArray(4, 4));
            //            return MethodResult<float>.Success(p / (float)AppSession.Instance[0].CanContext.P_Ratio);
            //        }
            //        else
            //        {
            //            retryCount++;
            //            if (retryCount < maxRetries)
            //            {
            //                Thread.Sleep(retryDelayMs);
            //                continue;
            //            }
            //            return MethodResult<float>.Fail($"接收到未知状态，重试{maxRetries}次后失败");
            //        }
            //    }
            //    catch (Exception e)
            //    {
            //        retryCount++;
            //        if (retryCount < maxRetries)
            //        {
            //            Thread.Sleep(retryDelayMs);
            //            continue;
            //        }
            //        return MethodResult<float>.Fail($"异常：{e}，重试{maxRetries}次后失败");
            //    }
            //}

            //return MethodResult<float>.Fail($"未知错误，重试{maxRetries}次后失败");
        }
        //public MethodResult<float> GetMotorPosition()
        //{
        //    lock (_lock)
        //    {
        //        try
        //        {
        //            var bytes = CanMessageHelper.LineGetPosition(MotorId, out int frameId);
        //            CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
        //            var receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
        //            if (receive == null)
        //            {
        //                return MethodResult<float>.Fail($"接收超时");
        //            }
        //            var hexStr = receive.ToHexStr();
        //            if (hexStr.StartsWith("43 64 60 00"))
        //            {
        //                int p = ByteHelper.BitToInt32(receive.SubArray(4, 4));

        //                return MethodResult<float>.Success(p / (float)AppSession.Instance[0].CanContext.P_Ratio);
        //            }
        //            return MethodResult<float>.Fail($"接收到未知状态");
        //        }
        //        catch (Exception e)
        //        {
        //            return MethodResult<float>.Fail($"{e}");
        //        }
        //    }

        //}

        /// <summary>
        /// 前往回原点
        /// </summary>
        public MethodResult<bool> GoHome()
        {
            try
            {
                Stopwatch timer = Stopwatch.StartNew();
                int delayms = 30000;
                byte[]? receive;
                string hexStr;
                var commands = CanMessageHelper.LineGoHome(MotorId);
                CanService.Instance.CanDevice.Send(commands[0].bytes, commands[0].frameId.ToString());
                Thread.Sleep(500);

                CanService.Instance.CanDevice.Send(commands[1].bytes, commands[1].frameId.ToString());
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("4F 61 60 00"))
                    {
                        break;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"回零失败");
                    }
                }

                CanService.Instance.CanDevice.Send(commands[2].bytes, commands[2].frameId.ToString());
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("60 60 60 00"))
                    {
                        break;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"回零失败");
                    }
                }
                CanService.Instance.CanDevice.Send(commands[3].bytes, commands[3].frameId.ToString());
                timer = Stopwatch.StartNew();
                receive = null;
                hexStr = string.Empty;
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("60 40 60 00"))
                    {
                        break;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"回零失败");
                    }
                }
                CanService.Instance.CanDevice.Send(commands[4].bytes, commands[4].frameId.ToString());
                timer = Stopwatch.StartNew();
                receive = null;
                hexStr = string.Empty;
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("60 40 60 00"))
                    {
                        break;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"回零失败");
                    }
                }
                Thread.Sleep(1000);
                CanService.Instance.CanDevice.Send(commands[5].bytes, commands[5].frameId.ToString());
                timer = Stopwatch.StartNew();
                receive = null;
                hexStr = string.Empty;
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("60 40 60 00"))
                    {
                        break;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"回零失败");
                    }
                }
                Thread.Sleep(5000);
                CanService.Instance.CanDevice.Send(commands[6].bytes, commands[6].frameId.ToString());
                timer = Stopwatch.StartNew();
                receive = null;
                hexStr = string.Empty;
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("60 98 60 00"))
                    {
                        break;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"回零失败");
                    }
                }
                CanService.Instance.CanDevice.Send(commands[7].bytes, commands[7].frameId.ToString());
                timer = Stopwatch.StartNew();
                receive = null;
                hexStr = string.Empty;
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("60 40 60 00"))
                    {
                        break;
                    }
                    else
                    {
                        return MethodResult<bool>.Fail($"回零失败");
                    }
                }

                timer = Stopwatch.StartNew();
                receive = null;
                hexStr = string.Empty;
                while (!(timer.ElapsedMilliseconds > delayms))
                {
                    CanService.Instance.CanDevice.Send(commands[8].bytes, commands[8].frameId.ToString());
                    Thread.Sleep(3);
                    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                    if (receive == null)
                    {
                        continue;
                    }
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("4F 90 20 00 18"))
                    {
                        return MethodResult<bool>.Success(true);
                    }
                    else
                    {
                        continue;
                    }
                }
                return MethodResult<bool>.Fail($"回零失败");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }
        /// <summary>
        /// 液体移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> LiquidMoveMotor(float position, short velocity)
        {
            try
            {
                AppSession.Instance[0].LiquidXAixsIsMove = true;
                Stopwatch timer = Stopwatch.StartNew();
                int delayms = 30000;
                byte[]? receive;
                string hexStr;
                var commands = CanMessageHelper.LineSetPosition(MotorId, position, velocity, Acceleration, Deceleration);
                CanService.Instance.CanDevice.Send(commands[0].bytes, commands[0].frameId.ToString());
                Thread.Sleep(50);

                CanService.Instance.CanDevice.Send(commands[1].bytes, commands[1].frameId.ToString());
                var ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "4F 61 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"1走位失败");
                }
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("4F 61 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"1走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[2].bytes, commands[2].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 60 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"2走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 60 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"2走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[3].bytes, commands[3].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "4B 41 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"3走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("4B 41 60 00"))
                //    {
                //        break;
                //    }
                //    else
                //    {
                //        return MethodResult<bool>.Fail($"3走位失败");
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"3走位失败");
                //}

                CanService.Instance.CanDevice.Send(commands[4].bytes, commands[4].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 40 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"4走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 40 60 00"))
                //    {
                //        break;
                //    }                  
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"4走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[5].bytes, commands[5].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 40 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"5走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 40 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"5走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[6].bytes, commands[6].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 40 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"6走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 40 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"6走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[7].bytes, commands[7].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 7A 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"6走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 7A 60 00"))
                //    {
                //        //60 40 60
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"7走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[8].bytes, commands[8].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 81 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"7走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{

                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 81 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"8走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[9].bytes, commands[9].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 83 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"7走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{

                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 83 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"9走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[10].bytes, commands[10].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 84 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"7走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{

                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 84 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"10走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[11].bytes, commands[11].frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 40 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"7走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{

                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 40 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"11走位失败");
                //}
                AppSession.Instance[0].LiquidXAixsIsMove = false;
                return WaitForPosition(position, 30000);
                //MethodResult<float> method;
                //int consecutiveInPositionCount = 0;
                //int requiredConsecutiveCount = 10;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    method = GetMotorPosition();
                //    if (method.IsSuccessful)
                //    {
                //        if (Math.Abs(method.Data - position) <
                //               0.1)
                //        {
                //            consecutiveInPositionCount++; // 到位，计数器加1
                //            if (consecutiveInPositionCount >= requiredConsecutiveCount)
                //            {
                //                return MethodResult<bool>.Success();
                //            }
                //        }
                //        else
                //        {
                //            consecutiveInPositionCount = 0;
                //        }
                //    }
                //}
                //return MethodResult<bool>.Fail($"走位失败");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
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
        /// 夹持移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> GripMoveMotor(float position, short velocity)
        {

            try
            {
                AppSession.Instance[0].GripXAixsIsMove = true;
                var commands = CanMessageHelper.LineSetPosition1(MotorId, out int frameId, position, velocity, Acceleration, Deceleration);

                Stopwatch timer = Stopwatch.StartNew();
                //int delayms = 30000;
                //byte[]? receive;
                //string hexStr;

                CanService.Instance.CanDevice.Send(commands[0], frameId.ToString());
                var ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "4F 61 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"1走位失败");
                }

                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("4F 61 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"1走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[1], frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "4B 41 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"2走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("4B 41 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"2走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[2], frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 7A 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"3走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 7A 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"3走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[3], frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 81 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"4走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 81 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"4走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[4], frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 83 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"5走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 83 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"5走位失败");
                //}
                CanService.Instance.CanDevice.Send(commands[5], frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 84 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"6走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 84 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"6走位失败");
                //}

                CanService.Instance.CanDevice.Send(commands[6], frameId.ToString());
                ackReceived = WaitForAck((MotorId + 0x580).ToString("X2"), 30000, "60 40 60 00");
                if (!ackReceived)
                {
                    return MethodResult<bool>.Fail($"7走位失败");
                }
                //timer = Stopwatch.StartNew();
                //receive = null;
                //hexStr = string.Empty;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    receive = CanService.Instance.GetReceive((MotorId + 0x580).ToString("X2"), 1000);
                //    if (receive == null)
                //    {
                //        continue;
                //    }
                //    hexStr = receive.ToHexStr();
                //    if (hexStr.StartsWith("60 40 60 00"))
                //    {
                //        break;
                //    }
                //}
                //if (timer.ElapsedMilliseconds > delayms)
                //{
                //    return MethodResult<bool>.Fail($"7走位失败");
                //}
                AppSession.Instance[0].GripXAixsIsMove = false;
                return WaitForPosition(position, 30000);
                //AppSession.Instance[0].GripXAixsIsMove = false;
                //MethodResult<float> method;
                //int consecutiveInPositionCount = 0;
                //int requiredConsecutiveCount = 10;
                //while (!(timer.ElapsedMilliseconds > delayms))
                //{
                //    Thread.Sleep(3);
                //    method = GetMotorPosition();
                //    if (method.IsSuccessful)
                //    {
                //        if (Math.Abs(method.Data - position) <
                //               0.1)
                //        {
                //            consecutiveInPositionCount++; // 到位，计数器加1
                //            if (consecutiveInPositionCount >= requiredConsecutiveCount)
                //            {
                //                return MethodResult<bool>.Success();
                //            }
                //        }
                //        else
                //        {
                //            consecutiveInPositionCount = 0;
                //        }
                //    }
                //}

                //return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }


        #endregion

        #region 辅助方法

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
                    hexStr = receive.ToHexStr();
                    if (hexStr.StartsWith("60 83 60 00"))
                    {
                        break;
                    }
                }
                if (timer.ElapsedMilliseconds > timeoutMs)
                {
                    return false;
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


        #endregion

    }
}
