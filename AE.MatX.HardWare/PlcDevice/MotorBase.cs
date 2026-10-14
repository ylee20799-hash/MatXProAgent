using AE.MatX.Model;
using AE.MatX.Utility;
using System.Diagnostics;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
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
    public class MotorBase : IMotorBase, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 保存默认值移动超时时间毫秒
        /// </summary>
        protected const int DefaultMoveTimeoutMs = 30000;
        /// <summary>
        /// 保存前往回原点超时时间毫秒
        /// </summary>
        protected const int GoHomeTimeoutMs = 30000;
        /// <summary>
        /// 保存必需连续次数数量
        /// </summary>
        protected const int RequiredConsecutiveCount = 5;
        /// <summary>
        /// 保存位置容差
        /// </summary>
        protected const float PositionTolerance = 0.1f;
        /// <summary>
        /// 保存轮询间隔毫秒
        /// </summary>
        protected const int PollIntervalMs = 20;
        /// <summary>
        /// 保存吸头电机标识启动
        /// </summary>
        protected const int TipMotorIdStart = 20;
        /// <summary>
        /// 保存吸头电机标识结束
        /// </summary>
        protected const int TipMotorIdEnd = 27;
        /// <summary>
        /// 保存特殊电机标识1
        /// </summary>
        protected const int SpecialMotorId1 = 28;
        /// <summary>
        /// 保存特殊电机标识2
        /// </summary>
        protected const int SpecialMotorId2 = 29;
        /// <summary>
        /// 保存写入重试数量
        /// </summary>
        protected const int WriteRetryCount = 2;
        /// <summary>
        /// 保存位置超时时间重试数量
        /// </summary>
        protected const int PositionTimeoutRetryCount = 3;

        /// <summary>
        /// 保存纵向轴启用地址
        /// </summary>
        private const string YAxisEnableAddress = "DB31.DBX1050.0";
        /// <summary>
        /// 保存纵向轴速度地址
        /// </summary>
        private const string YAxisVelocityAddress = "DB31.DBD966";
        /// <summary>
        /// 保存纵向轴位置地址
        /// </summary>
        private const string YAxisPositionAddress = "DB31.DBD982";
        /// <summary>
        /// 保存纵向轴启动地址
        /// </summary>
        private const string YAxisStartAddress = "DB31.DBX960.2";
        /// <summary>
        /// 保存纵向轴前进电机标识
        /// </summary>
        private const int YAxisForwardMotorId = 10;
        /// <summary>
        /// 保存纵向轴反向电机标识
        /// </summary>
        private const int YAxisReverseMotorId = 17;

        /// <summary>
        /// 保存垂直方向轴启用地址
        /// </summary>
        private const string ZAxisEnableAddress = "DB31.DBX1050.1";
        /// <summary>
        /// 保存垂直方向轴速度地址
        /// </summary>
        private const string ZAxisVelocityAddress = "DB31.DBD996";
        /// <summary>
        /// 保存垂直方向轴位置地址
        /// </summary>
        private const string ZAxisPositionAddress = "DB31.DBD1012";
        /// <summary>
        /// 保存垂直方向轴启动地址
        /// </summary>
        private const string ZAxisStartAddress = "DB31.DBX990.2";
        /// <summary>
        /// 保存垂直方向轴引用电机标识
        /// </summary>
        private const int ZAxisReferenceMotorId = 20;

        /// <summary>
        /// 保存电磁铁地址
        /// </summary>
        private const string ElectromagnetAddress = "DB31.DBX37.3";

        /// <summary>
        /// 初始化电机基类的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        public MotorBase(int motorId)
        {
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SetPlcInstance(InstanceNumber.Instance1);
            MotorId = motorId;
        }

        /// <summary>
        /// 获取或设置电机标识
        /// </summary>
        public int MotorId { get; }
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
        /// 获取或设置是否吸头电机
        /// </summary>
        protected bool IsTipMotor => MotorId >= TipMotorIdStart && MotorId <= TipMotorIdEnd;
        /// <summary>
        /// 获取或设置是否特殊电机
        /// </summary>
        protected bool IsSpecialMotor => MotorId == SpecialMotorId1 || MotorId == SpecialMotorId2;

        /// <summary>
        /// 设置可编程控制器实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public void SetPlcInstance(InstanceNumber instanceNumber)
        {
            PlcServer = PlcServer.GetInstance(instanceNumber);
        }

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
        /// 切换制动
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public virtual MethodResult<bool> SwitchBrake(bool isOpen)
        {
            try
            {
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                MyLogHelper.Error($"[电机] 刹车控制异常 - MotorId: {MotorId}, 错误: {e}");
                return MethodResult<bool>.Fail($"刹车控制异常: {e.Message}");
            }
        }

        /// <summary>
        /// 切换电磁铁
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> SwitchElectromagnet(bool isOpen)
        {
            return S7.Send(ElectromagnetAddress, isOpen);
        }

        /// <summary>
        /// 功率关闭
        /// </summary>
        public virtual MethodResult<bool> PowerOff()
        {
            try
            {
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                MyLogHelper.Error($"[电机] 断电异常 - MotorId: {MotorId}, 错误: {e}");
                return MethodResult<bool>.Fail($"断电异常: {e.Message}");
            }
        }

        /// <summary>
        /// 搜索电机
        /// </summary>
        public virtual MethodResult<bool> SearchMotor()
        {
            try
            {
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                MyLogHelper.Error($"[电机] 查询异常 - MotorId: {MotorId}, 错误: {e}");
                return MethodResult<bool>.Fail($"查询异常: {e.Message}");
            }
        }

        /// <summary>
        /// 返回零点
        /// </summary>
        public virtual MethodResult<bool> ReturnZero()
        {
            try
            {
                var goHomeAddress = SiemensPLCS7DBHelper.GoHome(MotorId);
                if (string.IsNullOrEmpty(goHomeAddress))
                {
                    return MethodResult<bool>.Fail($"未找到电机{MotorId}的回零地址");
                }

                return S7.Send(goHomeAddress, true);
            }
            catch (Exception e)
            {
                MyLogHelper.Error($"[电机] 回零指令发送异常 - MotorId: {MotorId}, 错误: {e}");
                return MethodResult<bool>.Fail($"回零指令异常: {e.Message}");
            }
        }

        /// <summary>
        /// 判断是否返回零点
        /// </summary>
        public virtual MethodResult<bool> IsReturnZero()
        {
            try
            {
                var isHomeAddress = SiemensPLCS7DBHelper.GetIsHome(MotorId);
                if (string.IsNullOrEmpty(isHomeAddress))
                {
                    return MethodResult<bool>.Fail($"未找到电机{MotorId}的回零状态地址");
                }

                return S7.ReadBool(isHomeAddress);
            }
            catch (Exception e)
            {
                MyLogHelper.Error($"[电机] 查询回零状态异常 - MotorId: {MotorId}, 错误: {e}");
                return MethodResult<bool>.Fail($"查询回零状态异常: {e.Message}");
            }
        }

        /// <summary>
        /// 判断是否前往回原点
        /// </summary>
        public virtual MethodResult<bool> IsGoHome()
        {
            try
            {
                var isHomeAddress = SiemensPLCS7DBHelper.GetIsHome(MotorId);
                var goHomeAddress = SiemensPLCS7DBHelper.GoHome(MotorId);

                if (string.IsNullOrEmpty(isHomeAddress) || string.IsNullOrEmpty(goHomeAddress))
                {
                    return MethodResult<bool>.Fail($"未找到电机{MotorId}的回零相关地址");
                }

                var stopwatch = Stopwatch.StartNew();
                while (stopwatch.ElapsedMilliseconds < GoHomeTimeoutMs)
                {
                    Thread.Sleep(100);

                    var readResult = S7.ReadBool(isHomeAddress);
                    if (!readResult.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"回零状态读取失败: {readResult.Msg}");
                    }

                    if (readResult.Data)
                    {
                        S7.Send(goHomeAddress, false);
                        MyLogHelper.Info($"[电机] 回零完成 - MotorId: {MotorId}, 耗时: {stopwatch.ElapsedMilliseconds}ms");
                        return MethodResult<bool>.Success(true);
                    }
                }

                MyLogHelper.Warn($"[电机] 回零超时 - MotorId: {MotorId}");
                return MethodResult<bool>.Fail("回零超时");
            }
            catch (Exception e)
            {
                MyLogHelper.Error($"[电机] 等待回零异常 - MotorId: {MotorId}, 错误: {e}");
                return MethodResult<bool>.Fail($"等待回零异常: {e.Message}");
            }
        }

        /// <summary>
        /// 获取电机位置
        /// </summary>
        public virtual MethodResult<float> GetMotorPosition()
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
                MyLogHelper.Error($"[电机] 读取位置异常 - MotorId: {MotorId}, 错误: {e}");
                return MethodResult<float>.Fail($"读取位置异常: {e.Message}");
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
                var velocityAddress = SiemensPLCS7DBHelper.SetVelocity(MotorId);
                var positionAddress = SiemensPLCS7DBHelper.SetPosition(MotorId);
                var absPositionAddress = SiemensPLCS7DBHelper.AbsPosition(MotorId);

                if (float.IsNaN(position) || float.IsInfinity(position))
                {
                    return MethodResult<bool>.Fail($"目标位置无效: {position}");
                }

                if (string.IsNullOrEmpty(velocityAddress) || string.IsNullOrEmpty(positionAddress) || string.IsNullOrEmpty(absPositionAddress))
                {
                    return MethodResult<bool>.Fail($"未找到电机{MotorId}的运动控制地址");
                }

                MethodResult<bool>? lastTimeoutResult = null;
                for (var attempt = 0; attempt <= PositionTimeoutRetryCount; attempt++)
                {
                    var clearResult = S7.Send(absPositionAddress, false);
                    if (!clearResult.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"清除运动触发失败: {clearResult.Msg}");
                    }

                    var clearVerifyResult = EnsureBoolState(absPositionAddress, false);
                    if (!clearVerifyResult.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"清除运动触发校验失败: {clearVerifyResult.Msg}");
                    }

                    var velocityResult = S7.Send(velocityAddress, (int)velocity);
                    if (!velocityResult.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"速度设置失败: {velocityResult.Msg}");
                    }

                    var positionResult = S7.Send(positionAddress, position);
                    if (!positionResult.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"目标位置设置失败: {positionResult.Msg}");
                    }

                    var positionVerifyResult = EnsureFloatState(positionAddress, position);
                    if (!positionVerifyResult.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail($"目标位置校验失败: {positionVerifyResult.Msg}");
                    }

                    var startResult = S7.Send(absPositionAddress, true);
                    if (!startResult.IsSuccessful)
                    {
                        var startClearResult = ClearPositionTrigger(absPositionAddress, $"运动启动失败: {startResult.Msg}");
                        return startClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"运动启动失败: {startResult.Msg}")
                            : startClearResult;
                    }

                    var startVerifyResult = EnsureBoolState(absPositionAddress, true);
                    if (!startVerifyResult.IsSuccessful)
                    {
                        var startVerifyClearResult = ClearPositionTrigger(absPositionAddress, $"运动启动校验失败: {startVerifyResult.Msg}");
                        return startVerifyClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"运动启动校验失败: {startVerifyResult.Msg}")
                            : startVerifyClearResult;
                    }

                    if (IsSpecialMotor)
                    {
                        var stopResult = S7.Send(absPositionAddress, false);
                        if (!stopResult.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail($"清除运动触发失败: {stopResult.Msg}");
                        }

                        return MethodResult<bool>.Success();
                    }

                    var waitResult = WaitForPosition(absPositionAddress, position, DefaultMoveTimeoutMs);
                    if (waitResult.IsSuccessful || waitResult.Code != MotionErrorCodes.PositionTimeout)
                    {
                        return waitResult;
                    }

                    lastTimeoutResult = waitResult;
                    if (attempt < PositionTimeoutRetryCount)
                    {
                        MyLogHelper.Warn($"[电机] 位置到达超时，重试 - MotorId: {MotorId}, 目标: {position}, 重试次数: {attempt + 1}/{PositionTimeoutRetryCount}");
                    }
                }

                return lastTimeoutResult ?? MethodResult<bool>.Fail("未在规定时间内到达目标位置", MotionErrorCodes.PositionTimeout);
            }
            catch (Exception e)
            {
                var catchClearError = string.Empty;
                try
                {
                    var catchClearAddress = SiemensPLCS7DBHelper.AbsPosition(MotorId);
                    if (!string.IsNullOrEmpty(catchClearAddress))
                    {
                        var catchClearResult = ClearPositionTrigger(catchClearAddress, "移动异常");
                        if (!catchClearResult.IsSuccessful)
                        {
                            catchClearError = $"; {catchClearResult.Msg}";
                        }
                    }
                }
                catch
                {
                }

                MyLogHelper.Error($"[电机] X轴移动异常 - MotorId: {MotorId}, 目标: {position}, 速度: {velocity}, 错误: {e}");
                return MethodResult<bool>.Fail($"移动异常: {e.Message}{catchClearError}");
            }
        }

        /// <summary>
        /// 纵向移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public virtual MethodResult<bool> YMoveMotor(float position, short velocity)
        {
            try
            {
                var currentPositionAddress = SiemensPLCS7DBHelper.RealPosition(YAxisForwardMotorId);
                var currentPositionResult = S7.Read(currentPositionAddress);
                if (!currentPositionResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"读取Y轴当前位置失败: {currentPositionResult.Msg}");
                }

                if (float.IsNaN(position) || float.IsInfinity(position))
                {
                    return MethodResult<bool>.Fail($"目标位置无效: {position}");
                }

                var feedbackAddress = currentPositionResult.Data > position
                    ? SiemensPLCS7DBHelper.RealPosition(YAxisForwardMotorId)
                    : SiemensPLCS7DBHelper.RealPosition(YAxisReverseMotorId);

                MethodResult<bool>? lastTimeoutResult = null;
                for (var attempt = 0; attempt <= PositionTimeoutRetryCount; attempt++)
                {
                    var enableResult = S7.Send(YAxisEnableAddress, true);
                    if (!enableResult.IsSuccessful)
                    {
                        var enableClearResult = ClearAxisMotion(YAxisStartAddress, YAxisEnableAddress, $"Y轴同步使能失败: {enableResult.Msg}");
                        return enableClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Y轴同步使能失败: {enableResult.Msg}")
                            : enableClearResult;
                    }

                    var enableVerifyResult = EnsureBoolState(YAxisEnableAddress, true);
                    if (!enableVerifyResult.IsSuccessful)
                    {
                        var enableVerifyClearResult = ClearAxisMotion(YAxisStartAddress, YAxisEnableAddress, $"Y轴同步使能校验失败: {enableVerifyResult.Msg}");
                        return enableVerifyClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Y轴同步使能校验失败: {enableVerifyResult.Msg}")
                            : enableVerifyClearResult;
                    }

                    var velocityResult = S7.Send(YAxisVelocityAddress, (int)velocity);
                    if (!velocityResult.IsSuccessful)
                    {
                        var velocityClearResult = ClearAxisMotion(YAxisStartAddress, YAxisEnableAddress, $"Y轴速度设置失败: {velocityResult.Msg}");
                        return velocityClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Y轴速度设置失败: {velocityResult.Msg}")
                            : velocityClearResult;
                    }

                    var positionResult = S7.Send(YAxisPositionAddress, position);
                    if (!positionResult.IsSuccessful)
                    {
                        var positionClearResult = ClearAxisMotion(YAxisStartAddress, YAxisEnableAddress, $"Y轴目标位置设置失败: {positionResult.Msg}");
                        return positionClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Y轴目标位置设置失败: {positionResult.Msg}")
                            : positionClearResult;
                    }

                    var positionVerifyResult = EnsureFloatState(YAxisPositionAddress, position);
                    if (!positionVerifyResult.IsSuccessful)
                    {
                        var positionVerifyClearResult = ClearAxisMotion(YAxisStartAddress, YAxisEnableAddress, $"Y轴目标位置校验失败: {positionVerifyResult.Msg}");
                        return positionVerifyClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Y轴目标位置校验失败: {positionVerifyResult.Msg}")
                            : positionVerifyClearResult;
                    }

                    Thread.Sleep(5);
                    var startResult = S7.Send(YAxisStartAddress, true);
                    if (!startResult.IsSuccessful)
                    {
                        var startClearResult = ClearAxisMotion(YAxisStartAddress, YAxisEnableAddress, $"Y轴启动失败: {startResult.Msg}");
                        return startClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Y轴启动失败: {startResult.Msg}")
                            : startClearResult;
                    }

                    var startVerifyResult = EnsureBoolState(YAxisStartAddress, true);
                    if (!startVerifyResult.IsSuccessful)
                    {
                        var startClearResult = ClearAxisMotion(YAxisStartAddress, YAxisEnableAddress, $"Y轴启动校验失败: {startVerifyResult.Msg}");
                        return startClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Y轴启动校验失败: {startVerifyResult.Msg}")
                            : startClearResult;
                    }

                    var waitResult = WaitForAxisPosition(YAxisStartAddress, YAxisEnableAddress, feedbackAddress, position, DefaultMoveTimeoutMs);
                    if (waitResult.IsSuccessful || waitResult.Code != MotionErrorCodes.PositionTimeout)
                    {
                        return waitResult;
                    }

                    lastTimeoutResult = waitResult;
                    if (attempt < PositionTimeoutRetryCount)
                    {
                        MyLogHelper.Warn($"[电机] Y轴位置到达超时，重试 - 目标: {position}, 重试次数: {attempt + 1}/{PositionTimeoutRetryCount}");
                    }
                }

                return lastTimeoutResult ?? MethodResult<bool>.Fail("Y轴运动超时", MotionErrorCodes.PositionTimeout);
            }
            catch (Exception e)
            {
                try
                {
                    ClearAxisMotion(YAxisStartAddress, YAxisEnableAddress, "Y轴移动异常");
                }
                catch
                {
                }

                MyLogHelper.Error($"[电机] Y轴移动异常 - 目标: {position}, 速度: {velocity}, 错误: {e}");
                return MethodResult<bool>.Fail($"Y轴移动异常: {e.Message}");
            }
        }

        /// <summary>
        /// 垂直方向移动电机
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public virtual MethodResult<bool> ZMoveMotor(float position, short velocity)
        {
            try
            {
                MethodResult<bool>? lastTimeoutResult = null;
                for (var attempt = 0; attempt <= PositionTimeoutRetryCount; attempt++)
                {
                    if (float.IsNaN(position) || float.IsInfinity(position))
                    {
                        return MethodResult<bool>.Fail($"目标位置无效: {position}");
                    }

                    var enableResult = S7.Send(ZAxisEnableAddress, true);
                    if (!enableResult.IsSuccessful)
                    {
                        var enableClearResult = ClearAxisMotion(ZAxisStartAddress, ZAxisEnableAddress, $"Z轴同步使能失败: {enableResult.Msg}");
                        return enableClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Z轴同步使能失败: {enableResult.Msg}")
                            : enableClearResult;
                    }

                    var enableVerifyResult = EnsureBoolState(ZAxisEnableAddress, true);
                    if (!enableVerifyResult.IsSuccessful)
                    {
                        var enableVerifyClearResult = ClearAxisMotion(ZAxisStartAddress, ZAxisEnableAddress, $"Z轴同步使能校验失败: {enableVerifyResult.Msg}");
                        return enableVerifyClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Z轴同步使能校验失败: {enableVerifyResult.Msg}")
                            : enableVerifyClearResult;
                    }

                    var velocityResult = S7.Send(ZAxisVelocityAddress, (int)velocity);
                    if (!velocityResult.IsSuccessful)
                    {
                        var velocityClearResult = ClearAxisMotion(ZAxisStartAddress, ZAxisEnableAddress, $"Z轴速度设置失败: {velocityResult.Msg}");
                        return velocityClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Z轴速度设置失败: {velocityResult.Msg}")
                            : velocityClearResult;
                    }

                    var positionResult = S7.Send(ZAxisPositionAddress, position);
                    if (!positionResult.IsSuccessful)
                    {
                        var positionClearResult = ClearAxisMotion(ZAxisStartAddress, ZAxisEnableAddress, $"Z轴目标位置设置失败: {positionResult.Msg}");
                        return positionClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Z轴目标位置设置失败: {positionResult.Msg}")
                            : positionClearResult;
                    }

                    var positionVerifyResult = EnsureFloatState(ZAxisPositionAddress, position);
                    if (!positionVerifyResult.IsSuccessful)
                    {
                        var positionVerifyClearResult = ClearAxisMotion(ZAxisStartAddress, ZAxisEnableAddress, $"Z轴目标位置校验失败: {positionVerifyResult.Msg}");
                        return positionVerifyClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Z轴目标位置校验失败: {positionVerifyResult.Msg}")
                            : positionVerifyClearResult;
                    }

                    Thread.Sleep(5);
                    var startResult = S7.Send(ZAxisStartAddress, true);
                    if (!startResult.IsSuccessful)
                    {
                        var startClearResult = ClearAxisMotion(ZAxisStartAddress, ZAxisEnableAddress, $"Z轴启动失败: {startResult.Msg}");
                        return startClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Z轴启动失败: {startResult.Msg}")
                            : startClearResult;
                    }

                    var startVerifyResult = EnsureBoolState(ZAxisStartAddress, true);
                    if (!startVerifyResult.IsSuccessful)
                    {
                        var startClearResult = ClearAxisMotion(ZAxisStartAddress, ZAxisEnableAddress, $"Z轴启动校验失败: {startVerifyResult.Msg}");
                        return startClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"Z轴启动校验失败: {startVerifyResult.Msg}")
                            : startClearResult;
                    }

                    var waitResult = WaitForSyncZPositions(ZAxisStartAddress, ZAxisEnableAddress, position, DefaultMoveTimeoutMs);
                    if (waitResult.IsSuccessful || waitResult.Code != MotionErrorCodes.PositionTimeout)
                    {
                        return waitResult;
                    }

                    lastTimeoutResult = waitResult;
                    if (attempt < PositionTimeoutRetryCount)
                    {
                        MyLogHelper.Warn($"[电机] Z轴同步位置到达超时，重试 - 目标: {position}, 重试次数: {attempt + 1}/{PositionTimeoutRetryCount}");
                    }
                }

                return lastTimeoutResult ?? MethodResult<bool>.Fail("Z轴同步运动超时", MotionErrorCodes.PositionTimeout);
            }
            catch (Exception e)
            {
                try
                {
                    ClearAxisMotion(ZAxisStartAddress, ZAxisEnableAddress, "Z轴移动异常");
                }
                catch
                {
                }

                MyLogHelper.Error($"[电机] Z轴移动异常 - 目标: {position}, 速度: {velocity}, 错误: {e}");
                return MethodResult<bool>.Fail($"Z轴移动异常: {e.Message}");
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
                var tipCommand = SiemensPLCS7DBHelper.GetTipCommand(MotorId);
                var velocityAddress = SiemensPLCS7DBHelper.SetVelocity(MotorId);
                var positionAddress = SiemensPLCS7DBHelper.SetPosition(MotorId);
                var absPositionAddress = SiemensPLCS7DBHelper.AbsPosition(MotorId);

                if (tipCommand == null || string.IsNullOrEmpty(velocityAddress) || string.IsNullOrEmpty(positionAddress) || string.IsNullOrEmpty(absPositionAddress))
                {
                    return MethodResult<bool>.Fail($"未找到电机{MotorId}的吸头控制地址");
                }

                if (float.IsNaN(position) || float.IsInfinity(position))
                {
                    return MethodResult<bool>.Fail($"目标位置无效: {position}");
                }

                var tipCommandResult = S7.Send(tipCommand.Item1, true);
                if (!tipCommandResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"吸头命令发送失败: {tipCommandResult.Msg}");
                }

                var tipCommandVerifyResult = EnsureBoolState(tipCommand.Item1, true);
                if (!tipCommandVerifyResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"吸头命令校验失败: {tipCommandVerifyResult.Msg}");
                }

                var velocityResult = S7.Send(velocityAddress, (int)velocity);
                if (!velocityResult.IsSuccessful)
                {
                    var tipClearResult = ClearTipCommand(tipCommand.Item1, $"吸头速度设置失败: {velocityResult.Msg}");
                    return tipClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"吸头速度设置失败: {velocityResult.Msg}")
                        : tipClearResult;
                }

                var positionResult = S7.Send(positionAddress, position);
                if (!positionResult.IsSuccessful)
                {
                    var tipClearResult = ClearTipCommand(tipCommand.Item1, $"吸头目标位置设置失败: {positionResult.Msg}");
                    return tipClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"吸头目标位置设置失败: {positionResult.Msg}")
                        : tipClearResult;
                }

                var positionVerifyResult = EnsureFloatState(positionAddress, position);
                if (!positionVerifyResult.IsSuccessful)
                {
                    var tipClearResult = ClearTipCommand(tipCommand.Item1, $"吸头目标位置校验失败: {positionVerifyResult.Msg}");
                    return tipClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"吸头目标位置校验失败: {positionVerifyResult.Msg}")
                        : tipClearResult;
                }

                var startResult = S7.Send(absPositionAddress, true);
                if (!startResult.IsSuccessful)
                {
                    var tipClearResult = ClearTipCommand(tipCommand.Item1, $"吸头运动启动失败: {startResult.Msg}");
                    return tipClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"吸头运动启动失败: {startResult.Msg}")
                        : tipClearResult;
                }

                var startVerifyResult = EnsureBoolState(absPositionAddress, true);
                if (!startVerifyResult.IsSuccessful)
                {
                    var tipClearResult = ClearTipCommand(tipCommand.Item1, $"吸头运动启动校验失败: {startVerifyResult.Msg}");
                    return tipClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"吸头运动启动校验失败: {startVerifyResult.Msg}")
                        : tipClearResult;
                }

                Thread.Sleep(1000);

                var stopResult = S7.Send(absPositionAddress, false);
                if (!stopResult.IsSuccessful)
                {
                    var tipClearResult = ClearTipCommand(tipCommand.Item1, $"清除吸头运动触发失败: {stopResult.Msg}");
                    return tipClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"清除吸头运动触发失败: {stopResult.Msg}")
                        : tipClearResult;
                }

                var stopVerifyResult = EnsureBoolState(absPositionAddress, false);
                if (!stopVerifyResult.IsSuccessful)
                {
                    var tipClearResult = ClearTipCommand(tipCommand.Item1, $"清除吸头运动触发校验失败: {stopVerifyResult.Msg}");
                    return tipClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"清除吸头运动触发校验失败: {stopVerifyResult.Msg}")
                        : tipClearResult;
                }

                var tipCommandStopResult = S7.Send(tipCommand.Item1, false);
                if (!tipCommandStopResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"清除吸头命令失败: {tipCommandStopResult.Msg}");
                }

                var tipCommandStopVerifyResult = EnsureBoolState(tipCommand.Item1, false);
                if (!tipCommandStopVerifyResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"清除吸头命令校验失败: {tipCommandStopVerifyResult.Msg}");
                }

                MyLogHelper.Info($"[电机] 吸头移动完成 - MotorId: {MotorId}, 目标: {position}");
                return MethodResult<bool>.Success();
            }
            catch (Exception e)
            {
                var tipClearError = string.Empty;
                try
                {
                    var tipCommandForClear = SiemensPLCS7DBHelper.GetTipCommand(MotorId);
                    if (tipCommandForClear != null && !string.IsNullOrEmpty(tipCommandForClear.Item1))
                    {
                        var tipCatchClearResult = ClearTipCommand(tipCommandForClear.Item1, "吸头移动异常");
                        if (!tipCatchClearResult.IsSuccessful)
                        {
                            tipClearError = $"; {tipCatchClearResult.Msg}";
                        }
                    }
                }
                catch
                {
                }

                MyLogHelper.Error($"[电机] 吸头移动异常 - MotorId: {MotorId}, 错误: {e}");
                return MethodResult<bool>.Fail($"吸头移动异常: {e.Message}{tipClearError}");
            }
        }

        /// <summary>
        /// 等待用于位置
        /// </summary>
        /// <param name="absPositionAddress">绝对位置地址</param>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="timeoutMs">超时时间毫秒</param>
        protected MethodResult<bool> WaitForPosition(string absPositionAddress, float targetPosition, int timeoutMs)
        {
            var stopwatch = Stopwatch.StartNew();
            var consecutiveCount = 0;

            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                var positionResult = GetMotorPosition();
                if (positionResult.IsSuccessful && (float.IsNaN(positionResult.Data) || float.IsInfinity(positionResult.Data)))
                {
                    positionResult = MethodResult<float>.Fail($"位置反馈无效: {positionResult.Data}");
                }
                if (!positionResult.IsSuccessful)
                {
                    var readFailureClearResult = ClearPositionTrigger(absPositionAddress, $"读取位置失败: {positionResult.Msg}");
                    return readFailureClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"读取位置失败: {positionResult.Msg}")
                        : readFailureClearResult;
                }

                if (Math.Abs(positionResult.Data - targetPosition) < PositionTolerance)
                {
                    consecutiveCount++;
                    if (consecutiveCount >= RequiredConsecutiveCount)
                    {
                        var clearResult = ClearPositionTrigger(absPositionAddress, "位置已到达");
                        if (!clearResult.IsSuccessful)
                        {
                            return clearResult;
                        }

                        MyLogHelper.Info($"[电机] 位置到达 - MotorId: {MotorId}, 目标: {targetPosition}, 实际: {positionResult.Data}, 耗时: {stopwatch.ElapsedMilliseconds}ms");
                        return MethodResult<bool>.Success();
                    }
                }
                else
                {
                    consecutiveCount = 0;
                }

                Thread.Sleep(PollIntervalMs);
            }

            var timeoutClearResult = ClearPositionTrigger(absPositionAddress, "位置到达超时");
            if (!timeoutClearResult.IsSuccessful)
            {
                return timeoutClearResult;
            }

            MyLogHelper.Warn($"[电机] 位置到达超时 - MotorId: {MotorId}, 目标: {targetPosition}");
            return MethodResult<bool>.Fail("未在规定时间内到达目标位置", MotionErrorCodes.PositionTimeout);
        }

        /// <summary>
        /// 清空吸头命令的执行逻辑
        /// </summary>
        /// <param name="tipCommandAddress">吸头命令地址</param>
        /// <param name="reason">原因</param>
        private MethodResult<bool> ClearTipCommand(string tipCommandAddress, string reason)
        {
            var clearResult = S7.Send(tipCommandAddress, false);
            if (!clearResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"{reason}; 清除吸头命令失败: {clearResult.Msg}");
            }

            var clearVerifyResult = EnsureBoolState(tipCommandAddress, false);
            if (!clearVerifyResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"{reason}; 清除吸头命令校验失败: {clearVerifyResult.Msg}");
            }

            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 清空位置触发
        /// </summary>
        /// <param name="absPositionAddress">绝对位置地址</param>
        /// <param name="reason">原因</param>
        private MethodResult<bool> ClearPositionTrigger(string absPositionAddress, string reason)
        {
            var clearResult = S7.Send(absPositionAddress, false);
            if (!clearResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"{reason}; 清除运动触发失败: {clearResult.Msg}");
            }

            var clearVerifyResult = EnsureBoolState(absPositionAddress, false);
            if (!clearVerifyResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"{reason}; 清除运动触发校验失败: {clearVerifyResult.Msg}");
            }

            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 等待用于轴位置
        /// </summary>
        /// <param name="stopAddress">停止地址</param>
        /// <param name="enableAddress">启用地址</param>
        /// <param name="feedbackAddress">反馈地址</param>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="timeoutMs">超时时间毫秒</param>
        protected MethodResult<bool> WaitForAxisPosition(string stopAddress, string enableAddress, string feedbackAddress, float targetPosition, int timeoutMs)
        {
            var stopwatch = Stopwatch.StartNew();

            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                var positionResult = S7.Read(feedbackAddress);
                if (positionResult.IsSuccessful && (float.IsNaN(positionResult.Data) || float.IsInfinity(positionResult.Data)))
                {
                    positionResult = MethodResult<float>.Fail($"位置反馈无效: {positionResult.Data}");
                }
                if (!positionResult.IsSuccessful)
                {
                    var readFailureClearResult = ClearAxisMotion(stopAddress, enableAddress, $"轴位置读取失败: {positionResult.Msg}");
                    return readFailureClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"轴位置读取失败: {positionResult.Msg}")
                        : readFailureClearResult;
                }

                if (Math.Abs(positionResult.Data - targetPosition) < PositionTolerance)
                {
                    var clearResult = ClearAxisMotion(stopAddress, enableAddress, "轴位置已到达");
                    if (!clearResult.IsSuccessful)
                    {
                        return clearResult;
                    }

                    MyLogHelper.Info($"[电机] 轴位置到达 - 目标: {targetPosition}, 实际: {positionResult.Data}, 耗时: {stopwatch.ElapsedMilliseconds}ms");
                    return MethodResult<bool>.Success();
                }

                Thread.Sleep(PollIntervalMs);
            }

            var timeoutClearResult = ClearAxisMotion(stopAddress, enableAddress, "轴运动超时");
            if (!timeoutClearResult.IsSuccessful)
            {
                return timeoutClearResult;
            }

            MyLogHelper.Warn($"[电机] 轴位置到达超时 - 目标: {targetPosition}");
            return MethodResult<bool>.Fail("轴运动超时", MotionErrorCodes.PositionTimeout);
        }

        /// <summary>
        /// 等待用于同步垂直方向位置
        /// </summary>
        /// <param name="stopAddress">停止地址</param>
        /// <param name="enableAddress">启用地址</param>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="timeoutMs">超时时间毫秒</param>
        protected MethodResult<bool> WaitForSyncZPositions(string stopAddress, string enableAddress, float targetPosition, int timeoutMs)
        {
            var positionAddressList = new List<KeyValuePair<int, string>>();
            for (var motorId = TipMotorIdStart; motorId <= TipMotorIdEnd; motorId++)
            {
                string positionAddress;
                try
                {
                    positionAddress = SiemensPLCS7DBHelper.RealPosition(motorId);
                }
                catch (Exception e)
                {
                    MyLogHelper.Error($"[电机] 读取电机{motorId}的位置反馈地址异常: {e.Message}");
                    positionAddress = string.Empty;
                }

                if (string.IsNullOrEmpty(positionAddress))
                {
                    var addressFailureClearResult = ClearAxisMotion(stopAddress, enableAddress, $"未找到电机{motorId}的位置反馈地址");
                    return addressFailureClearResult.IsSuccessful
                        ? MethodResult<bool>.Fail($"未找到电机{motorId}的位置反馈地址")
                        : addressFailureClearResult;
                }

                positionAddressList.Add(new KeyValuePair<int, string>(motorId, positionAddress));
            }

            var stopwatch = Stopwatch.StartNew();

            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                var allReached = true;
                foreach (var positionAddress in positionAddressList)
                {
                    var positionResult = S7.Read(positionAddress.Value);
                    if (positionResult.IsSuccessful && (float.IsNaN(positionResult.Data) || float.IsInfinity(positionResult.Data)))
                    {
                        positionResult = MethodResult<float>.Fail($"位置反馈无效: {positionResult.Data}");
                    }
                    if (!positionResult.IsSuccessful)
                    {
                        var readFailureClearResult = ClearAxisMotion(stopAddress, enableAddress, $"电机{positionAddress.Key}位置读取失败: {positionResult.Msg}");
                        return readFailureClearResult.IsSuccessful
                            ? MethodResult<bool>.Fail($"电机{positionAddress.Key}位置读取失败: {positionResult.Msg}")
                            : readFailureClearResult;
                    }

                    if (Math.Abs(positionResult.Data - targetPosition) >= PositionTolerance)
                    {
                        // 本轮不提前退出，继续检查其余轴，避免掩盖其他轴的通信故障
                        allReached = false;
                    }
                }

                if (allReached)
                {
                    var clearResult = ClearAxisMotion(stopAddress, enableAddress, "Z轴同步位置已到达");
                    if (!clearResult.IsSuccessful)
                    {
                        return clearResult;
                    }

                    MyLogHelper.Info($"[电机] Z轴同步位置到达 - 目标: {targetPosition}, 耗时: {stopwatch.ElapsedMilliseconds}ms");
                    return MethodResult<bool>.Success();
                }

                Thread.Sleep(PollIntervalMs);
            }

            var timeoutClearResult = ClearAxisMotion(stopAddress, enableAddress, "Z轴同步运动超时");
            if (!timeoutClearResult.IsSuccessful)
            {
                return timeoutClearResult;
            }

            MyLogHelper.Warn($"[电机] Z轴同步运动超时 - 目标: {targetPosition}");
            return MethodResult<bool>.Fail("Z轴同步运动超时", MotionErrorCodes.PositionTimeout);
        }

        /// <summary>
        /// 清空轴运动
        /// </summary>
        /// <param name="stopAddress">停止地址</param>
        /// <param name="enableAddress">启用地址</param>
        /// <param name="reason">原因</param>
        private MethodResult<bool> ClearAxisMotion(string stopAddress, string enableAddress, string reason)
        {
            var errors = new List<string>();

            if (!string.IsNullOrEmpty(stopAddress))
            {
                var stopResult = S7.Send(stopAddress, false);
                if (!stopResult.IsSuccessful)
                {
                    errors.Add($"清除启动信号失败: {stopResult.Msg}");
                }
                else
                {
                    var stopVerifyResult = EnsureBoolState(stopAddress, false);
                    if (!stopVerifyResult.IsSuccessful)
                    {
                        errors.Add($"清除启动信号校验失败: {stopVerifyResult.Msg}");
                    }
                }
            }

            if (!string.IsNullOrEmpty(enableAddress))
            {
                var enableResult = S7.Send(enableAddress, false);
                if (!enableResult.IsSuccessful)
                {
                    errors.Add($"关闭同步使能失败: {enableResult.Msg}");
                }
                else
                {
                    var enableVerifyResult = EnsureBoolState(enableAddress, false);
                    if (!enableVerifyResult.IsSuccessful)
                    {
                        errors.Add($"关闭同步使能校验失败: {enableVerifyResult.Msg}");
                    }
                }
            }

            if (errors.Count > 0)
            {
                return MethodResult<bool>.Fail($"{reason}; {string.Join("; ", errors)}");
            }

            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 确保布尔值状态
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="expectedValue">预期值</param>
        protected MethodResult<bool> EnsureBoolState(string address, bool expectedValue)
        {
            var lastError = string.Empty;
            for (var i = 0; i < WriteRetryCount; i++)
            {
                var readResult = S7.ReadBool(address);
                if (!readResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"写入校验失败: {address} 读取失败: {readResult.Msg}");
                }

                if (readResult.Data == expectedValue)
                {
                    return MethodResult<bool>.Success(true);
                }

                lastError = $"{address} 期望值: {expectedValue}, 实际值: {readResult.Data}";

                var writeResult = S7.Send(address, expectedValue);
                if (!writeResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"写入校验失败: {address} 写入失败: {writeResult.Msg}");
                }
            }

            var finalReadResult = S7.ReadBool(address);
            if (!finalReadResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"写入校验失败: {address} 读取失败: {finalReadResult.Msg}");
            }

            if (finalReadResult.Data == expectedValue)
            {
                return MethodResult<bool>.Success(true);
            }

            return MethodResult<bool>.Fail($"写入校验失败: {lastError}");
        }

        /// <summary>
        /// 确保浮点数状态
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="expectedValue">预期值</param>
        protected MethodResult<bool> EnsureFloatState(string address, float expectedValue)
        {
            if (float.IsNaN(expectedValue) || float.IsInfinity(expectedValue))
            {
                return MethodResult<bool>.Fail($"写入校验失败: {address} 期望值无效: {expectedValue}");
            }

            var lastError = string.Empty;
            for (var i = 0; i < WriteRetryCount; i++)
            {
                var readResult = S7.Read(address);
                if (!readResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"写入校验失败: {address} 读取失败: {readResult.Msg}");
                }

                if (Math.Abs(readResult.Data - expectedValue) < PositionTolerance)
                {
                    return MethodResult<bool>.Success(true);
                }

                lastError = $"{address} 期望值: {expectedValue}, 实际值: {readResult.Data}";

                var writeResult = S7.Send(address, expectedValue);
                if (!writeResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"写入校验失败: {address} 写入失败: {writeResult.Msg}");
                }
            }

            var finalReadResult = S7.Read(address);
            if (!finalReadResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"写入校验失败: {address} 读取失败: {finalReadResult.Msg}");
            }

            if (Math.Abs(finalReadResult.Data - expectedValue) < PositionTolerance)
            {
                return MethodResult<bool>.Success(true);
            }

            return MethodResult<bool>.Fail($"写入校验失败: {lastError}");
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
    }
}
