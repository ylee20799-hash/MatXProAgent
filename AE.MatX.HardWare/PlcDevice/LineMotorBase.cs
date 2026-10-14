using System;
using AE.MatX.Model;
using AE.MatX.Utility;
using System.Diagnostics;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.Model.Entities.PLC;
using AE.MatX.HardwareCommunicate.PLC.Models;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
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
    public class LineMotorBase : ILineMotorBase, IPlcDevice, IMultipleInstance
    {
        /// <summary>
        /// 保存前往回原点超时时间毫秒
        /// </summary>
        private const int GoHomeTimeoutMs = 30000;
        /// <summary>
        /// 保存移动超时时间毫秒
        /// </summary>
        private const int MoveTimeoutMs = 30000;
        /// <summary>
        /// 保存必需连续次数数量
        /// </summary>
        private const int RequiredConsecutiveCount = 5;
        /// <summary>
        /// 保存位置容差
        /// </summary>
        private const float PositionTolerance = 0.1f;
        /// <summary>
        /// 保存轮询间隔毫秒
        /// </summary>
        private const int PollIntervalMs = 10;
        /// <summary>
        /// 保存写入重试数量
        /// </summary>
        private const int WriteRetryCount = 2;

        /// <summary>
        /// 初始化行电机基类的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        public LineMotorBase(int motorId)
        {
            MotorId = motorId;
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SetPlcInstance(InstanceNumber.Instance1);
        }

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
        /// <summary>
        /// 获取或设置可编程控制器服务器
        /// </summary>
        public PlcServer PlcServer { get; set; }
        /// <summary>
        /// 获取或设置是否多个实例
        /// </summary>
        public bool IsMultipleInstance { get; private set; }
        /// <summary>
        /// 获取或设置状态7
        /// </summary>
        protected SiemensPlCS7Communicate S7 => PlcServer?.SiemensPlCS7;

        /// <summary>
        /// 切换实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public bool SwitchInstance(InstanceNumber instanceNumber)
        {
            SetPlcInstance(instanceNumber);
            IsMultipleInstance = true;
            ReleaseAction();
            return true;
        }

        /// <summary>
        /// 释放动作
        /// </summary>
        public void ReleaseAction()
        {
            try
            {
                DelegateCenter.SwitchInstanceFunc -= SwitchInstance;
            }
            catch
            {
            }
        }

        /// <summary>
        /// 电机停止
        /// </summary>
        public MethodResult<bool> MotorStop()
        {
            try
            {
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
            try
            {
                var realPositionAddress = SiemensPLCS7DBHelper.RealPosition(MotorId);
                if (string.IsNullOrEmpty(realPositionAddress))
                {
                    return MethodResult<float>.Fail($"未找到电机{MotorId}的位置地址");
                }

                return S7.Read(realPositionAddress);
            }
            catch (Exception e)
            {
                return MethodResult<float>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 前往回原点
        /// </summary>
        public MethodResult<bool> GoHome()
        {
            try
            {
                var goHomeAddress = SiemensPLCS7DBHelper.GoHome(MotorId);
                var isHomeAddress = SiemensPLCS7DBHelper.GetIsHome(MotorId);
                if (string.IsNullOrEmpty(goHomeAddress) || string.IsNullOrEmpty(isHomeAddress))
                {
                    return MethodResult<bool>.Fail($"未找到电机{MotorId}的回零相关地址");
                }

                var sendResult = S7.Send(goHomeAddress, true);
                if (!sendResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail(sendResult.Msg);
                }

                var stopwatch = Stopwatch.StartNew();
                while (stopwatch.ElapsedMilliseconds < GoHomeTimeoutMs)
                {
                    Thread.Sleep(100);
                    var isReturnZero = S7.ReadBool(isHomeAddress);
                    if (!isReturnZero.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"回零状态读取失败: {isReturnZero.Msg}");
                    }

                    if (isReturnZero.Data)
                    {
                        S7.Send(goHomeAddress, false);
                        return MethodResult<bool>.Success(true);
                    }
                }

                return MethodResult<bool>.Fail("回零超时");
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
                var velocityAddress = SiemensPLCS7DBHelper.SetVelocity(MotorId);
                var positionAddress = SiemensPLCS7DBHelper.SetPosition(MotorId);
                var absPositionAddress = SiemensPLCS7DBHelper.AbsPosition(MotorId);
                if (string.IsNullOrEmpty(velocityAddress) || string.IsNullOrEmpty(positionAddress) || string.IsNullOrEmpty(absPositionAddress))
                {
                    return MethodResult<bool>.Fail($"未找到电机{MotorId}的运动控制地址");
                }

                EnsureBoolState(absPositionAddress, false);
                S7.Send(velocityAddress, (int)velocity);
                S7.Send(positionAddress, position);
                EnsureFloatState(positionAddress, position);
                S7.Send(absPositionAddress, true);
                EnsureBoolState(absPositionAddress, true);

                if (MotorId == 28 || MotorId == 29)
                {
                    return MethodResult<bool>.Success();
                }

                return WaitForPosition(position, MoveTimeoutMs);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"移动过程中发生错误: {e.Message}");
            }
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
                var velocityAddress = SiemensPLCS7DBHelper.SetVelocity(MotorId);
                var positionAddress = SiemensPLCS7DBHelper.SetPosition(MotorId);
                var absPositionAddress = SiemensPLCS7DBHelper.AbsPosition(MotorId);
                if (string.IsNullOrEmpty(velocityAddress) || string.IsNullOrEmpty(positionAddress) || string.IsNullOrEmpty(absPositionAddress))
                {
                    return MethodResult<bool>.Fail($"未找到电机{MotorId}的运动控制地址");
                }

                EnsureBoolState(absPositionAddress, false);
                S7.Send(velocityAddress, (int)velocity);
                S7.Send(positionAddress, position);
                EnsureFloatState(positionAddress, position);
                S7.Send(absPositionAddress, true);
                EnsureBoolState(absPositionAddress, true);

                if (MotorId == 28 || MotorId == 29)
                {
                    return MethodResult<bool>.Success();
                }

                return WaitForPosition(position, MoveTimeoutMs);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"移动过程中发生错误: {e.Message}");
            }
        }

        /// <summary>
        /// 获取电机字节
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public byte[] GetMotorByte(float position, int velocity)
        {
            return ByteHelper.HexStrToByte($"{((short)MotorId).ToByte(false).ToHexStr()} {position.ToByte(false).ToHexStr()} {velocity.ToByte(false).ToHexStr()}");
        }

        /// <summary>
        /// 等待用于位置
        /// </summary>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="timeoutMs">超时时间毫秒</param>
        private MethodResult<bool> WaitForPosition(float targetPosition, int timeoutMs)
        {
            var timer = Stopwatch.StartNew();
            var absPositionAddress = SiemensPLCS7DBHelper.AbsPosition(MotorId);
            var consecutiveInPositionCount = 0;

            while (timer.ElapsedMilliseconds < timeoutMs)
            {
                var positionResult = GetMotorPosition();
                if (positionResult.IsSuccessful)
                {
                    if (Math.Abs(positionResult.Data - targetPosition) < PositionTolerance)
                    {
                        consecutiveInPositionCount++;
                        if (consecutiveInPositionCount >= RequiredConsecutiveCount)
                        {
                            S7.Send(absPositionAddress, false);
                            EnsureBoolState(absPositionAddress, false);
                            return MethodResult<bool>.Success();
                        }
                    }
                    else
                    {
                        consecutiveInPositionCount = 0;
                    }
                }

                Thread.Sleep(PollIntervalMs);
            }

            return MethodResult<bool>.Fail("未在规定时间内到位");
        }

        /// <summary>
        /// 确保布尔值状态
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="expectedValue">预期值</param>
        private void EnsureBoolState(string address, bool expectedValue)
        {
            for (var i = 0; i < WriteRetryCount; i++)
            {
                var result = S7.ReadBool(address);
                if (result.IsSuccessful && result.Data == expectedValue)
                {
                    return;
                }

                S7.Send(address, expectedValue);
            }
        }

        /// <summary>
        /// 确保浮点数状态
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="expectedValue">预期值</param>
        private void EnsureFloatState(string address, float expectedValue)
        {
            for (var i = 0; i < WriteRetryCount; i++)
            {
                var result = S7.Read(address);
                if (result.IsSuccessful && Math.Abs(result.Data - expectedValue) < PositionTolerance)
                {
                    return;
                }

                S7.Send(address, expectedValue);
            }
        }

        /// <summary>
        /// 设置可编程控制器实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public void SetPlcInstance(InstanceNumber instanceNumber)
        {
            PlcServer = PlcServer.GetInstance(instanceNumber);
        }
    }
}
