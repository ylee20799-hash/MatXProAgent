#define NotTestConsole
using AE.MatX.Model;
using AE.MatX.Utility;
using System.Diagnostics;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using System.Globalization;
using WindowBusiness.Enums;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Entities;
using AE.MatX.Common.DataCenter;
using AE.MatX.Service.DataService;
using AE.MatX.Model.Models.Command;
using AE.MatX.Service.DeviceService;
using System.Text.RegularExpressions;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.DataAccess.Dal.IServices;

namespace AE.MatX.Service.Register
{
    /*****************************************************************************
    ///类名称:    RegisterService
    ///功能描述:  提供注册服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供注册服务的业务服务
    /// </summary>
    public class RegisterService : IRegisterService
    {
        /// <summary>
        /// 初始化注册服务的新实例
        /// </summary>
        public RegisterService()
        {
            deviceServer = new DeviceServer();
            communicateService = CommunicateService.Instance;
            codeExecutor = new();
            UserPermissions = UserPermissions.GetInstance();
            ScriptManage = ScriptManage.GetInstance();
        }

        #region 属性

        /// <summary>
        /// 获取或设置数据中心
        /// </summary>
        public DataCenter DataCenter => DataCenter.GetInstance();
        /// <summary>
        /// 获取或设置脚本管理
        /// </summary>
        public ScriptManage ScriptManage { get; private set; }
        /// <summary>
        /// 获取或设置用户权限
        /// </summary>
        public UserPermissions UserPermissions { get; private set; }
        /// <summary>
        /// 通知启动执行回调事件的订阅者
        /// </summary>
        public event ScriptStatusChangeCallback? StartExecutionCallback;
        /// <summary>
        /// 通知停止执行回调事件的订阅者
        /// </summary>
        public event ScriptStatusChangeCallback? StopExecutionCallback;
        /// <summary>
        /// 通知暂停执行回调事件的订阅者
        /// </summary>
        public event ScriptStatusChangeCallback? PauseExecutionCallback;
        /// <summary>
        /// 通知继续执行回调事件的订阅者
        /// </summary>
        public event ScriptStatusChangeCallback? ContinueExecutionCallback;
        /// <summary>
        /// 通知执行上方回调事件的订阅者
        /// </summary>
        public event ScriptStatusChangeCallback? ExecutionOverCallback;
        /// <summary>
        /// 节点通过运行门禁后通知其Uid。
        /// </summary>
        public event Action<string>? NodeExecuting;
        /// <summary>
        /// 当前执行结束时通知成功状态及具体结果。
        /// </summary>
        public event Action<bool, string>? ExecutionFinished;
        /// <summary>
        /// 保存代码执行器
        /// </summary>
        private CodeExecutorHelper codeExecutor;
        /// <summary>
        /// 保存设备中心
        /// </summary>
        private DeviceCenter deviceCenter;

        /// <summary>
        /// 保存设备服务器
        /// </summary>
        private readonly IDeviceServer deviceServer;

        /// <summary>
        /// 保存通信服务
        /// </summary>
        private readonly ICommunicateService communicateService;
        /// <summary>
        /// 保存夹爪操作锁定
        /// </summary>
        private readonly SemaphoreSlim gripperOperationLock = new SemaphoreSlim(1, 1);
        /// <summary>
        /// 保存时间域补偿锁定
        /// </summary>
        private readonly object _temporalCompensationLock = new();
        /// <summary>
        /// 保存气体吹气执行数量
        /// </summary>
        private int _airBlowingExecutionCount;
        /// <summary>
        /// 保存吸液执行数量
        /// </summary>
        private int _aspirateExecutionCount;
        /// <summary>
        /// 保存分液执行数量
        /// </summary>
        private int _dispenseExecutionCount;
        /// <summary>
        /// 保存吸液第二项阶段执行数量
        /// </summary>
        private int _aspirateSecondStageExecutionCount;
        /// <summary>
        /// 保存分液第二项阶段执行数量
        /// </summary>
        private int _dispenseSecondStageExecutionCount;
        /// <summary>
        /// 保存旋涂涂膜激活数量
        /// </summary>
        private int _spinCoatActiveCount;
        /// <summary>
        /// 保存封膜膜执行数量
        /// </summary>
        private int _sealingFilmExecutionCount;
        /// <summary>
        /// 保存时间域参数缓存
        /// </summary>
        private TemporalParameterCache _temporalParameterCache;
        /// <summary>
        /// 保存时间域参数末项写入时间协调世界时
        /// </summary>
        private DateTime _temporalParameterLastWriteTimeUtc;
        #endregion

        #region 辅助函数

        /// <summary>
        /// 采集夹爪操作作用域
        /// </summary>
        private IDisposable AcquireGripperOperationScope()
        {
            gripperOperationLock.Wait();
            return new GripperOperationScope(gripperOperationLock);
        }

        /// <summary>
        /// 尝试采集夹爪操作作用域
        /// </summary>
        private IDisposable? TryAcquireGripperOperationScope()
        {
            return gripperOperationLock.Wait(0) ? new GripperOperationScope(gripperOperationLock) : null;
        }

        /// <summary>
        /// 重置时间域补偿计数器
        /// </summary>
        private void ResetTemporalCompensationCounters()
        {
            lock (_temporalCompensationLock)
            {
                _airBlowingExecutionCount = 0;
                _aspirateExecutionCount = 0;
                _dispenseExecutionCount = 0;
                _aspirateSecondStageExecutionCount = 0;
                _dispenseSecondStageExecutionCount = 0;
                _spinCoatActiveCount = 0;
                _sealingFilmExecutionCount = 0;
            }
        }

        /// <summary>
        /// 获取顺序时间域秒
        /// </summary>
        /// <param name="parameterName">参数名称</param>
        private double? GetSequentialTemporalSeconds(string parameterName)
        {
            lock (_temporalCompensationLock)
            {
                int zeroBasedIndex;
                switch (parameterName)
                {
                    case "ind_air_purge_time":
                        zeroBasedIndex = _airBlowingExecutionCount++;
                        break;
                    case "ind_aspirate_time":
                        zeroBasedIndex = _aspirateExecutionCount++;
                        break;
                    case "ind_dispense_time":
                        zeroBasedIndex = _dispenseExecutionCount++;
                        break;
                    case "ind_aspirate_time_II":
                        zeroBasedIndex = _aspirateSecondStageExecutionCount++;
                        break;
                    case "ind_dispense_time_II":
                        zeroBasedIndex = _dispenseSecondStageExecutionCount++;
                        break;
                    default:
                        return null;
                }

                return GetTemporalParameterCache().TryGetTwoDimensionalValueFromBottom(parameterName, zeroBasedIndex / 8, zeroBasedIndex % 8, out double seconds)
                    ? seconds
                    : null;
            }
        }

        /// <summary>
        /// 判断是否时间域补偿已启用
        /// </summary>
        private bool IsTemporalCompensationEnabled()
        {
            lock (_temporalCompensationLock)
            {
                return GetTemporalParameterCache().IsEnabled;
            }
        }

        /// <summary>
        /// 判断是否内部旋涂涂膜周期
        /// </summary>
        private bool IsInSpinCoatCycle()
        {
            lock (_temporalCompensationLock)
            {
                return _spinCoatActiveCount > 0;
            }
        }

        /// <summary>
        /// 进入旋涂涂膜周期
        /// </summary>
        private void EnterSpinCoatCycle()
        {
            lock (_temporalCompensationLock)
            {
                _spinCoatActiveCount++;
            }
        }

        /// <summary>
        /// 退出旋涂涂膜周期
        /// </summary>
        private void ExitSpinCoatCycle()
        {
            lock (_temporalCompensationLock)
            {
                if (_spinCoatActiveCount > 0)
                {
                    _spinCoatActiveCount--;
                }
            }
        }

        /// <summary>
        /// 获取吸液时间域秒
        /// </summary>
        private double? GetAspirateTemporalSeconds()
        {
            return GetSequentialTemporalSeconds(IsInSpinCoatCycle() ? "ind_aspirate_time_II" : "ind_aspirate_time");
        }

        /// <summary>
        /// 获取分液时间域秒
        /// </summary>
        private double? GetDispenseTemporalSeconds()
        {
            return GetSequentialTemporalSeconds(IsInSpinCoatCycle() ? "ind_dispense_time_II" : "ind_dispense_time");
        }

        /// <summary>
        /// 获取获取吸头时间域秒
        /// </summary>
        /// <param name="tipCount">吸头数量</param>
        private double? GetGetTipsTemporalSeconds(int tipCount)
        {
            lock (_temporalCompensationLock)
            {
                return GetTemporalParameterCache().TryGetTipTime(tipCount, out double seconds)
                    ? seconds
                    : null;
            }
        }

        /// <summary>
        /// 获取释放吸头时间域秒
        /// </summary>
        private double? GetDropTipsTemporalSeconds()
        {
            lock (_temporalCompensationLock)
            {
                return GetTemporalParameterCache().TryGetOneDimensionalValue("drop_tips_time", 0, out double seconds)
                    ? seconds
                    : null;
            }
        }

        /// <summary>
        /// 获取封膜膜时间域秒
        /// </summary>
        private double? GetSealingFilmTemporalSeconds()
        {
            lock (_temporalCompensationLock)
            {
                int fromEnd = _sealingFilmExecutionCount++;
                return GetTemporalParameterCache().TryGetOneDimensionalValueFromEnd("ind_film_time", fromEnd, out double seconds)
                    ? seconds
                    : null;
            }
        }

        /// <summary>
        /// 获取转运时间域秒
        /// </summary>
        /// <param name="transferModel">转运模型</param>
        /// <param name="pickUpPoint">抓取抬起点</param>
        /// <param name="placeMentPoint">放置处理点</param>
        private double? GetTransferTemporalSeconds(TransferModel transferModel, int pickUpPoint, int placeMentPoint)
        {
            var cache = GetTemporalParameterCache();
            string pickUpPosition = transferModel.PickUpPosition ?? string.Empty;
            string placeMentPosition = transferModel.PlaceMentPosition ?? string.Empty;

            if (TryGetPositionNumber(pickUpPosition, "WaitArea", out int waitAreaNumber)
                && waitAreaNumber is >= 1 and <= 4
                && string.Equals(placeMentPosition, "SpinCoat1", StringComparison.OrdinalIgnoreCase))
            {
                return cache.TryGetTwoDimensionalValueFromBottom("ind_put_glass_in_coater_time", waitAreaNumber - 1, pickUpPoint - 1, out double seconds)
                    ? seconds
                    : null;
            }

            if (string.Equals(pickUpPosition, "SpinCoat1", StringComparison.OrdinalIgnoreCase)
                && TryGetPositionNumber(placeMentPosition, "VCD", out _))
            {
                return cache.TryGetOneDimensionalValue("put_glass_in_VCD_time", 0, out double seconds)
                    ? seconds
                    : null;
            }

            if (TryGetPositionNumber(pickUpPosition, "VCD", out _)
                && TryGetHeatStageLogicalRow(placeMentPosition, placeMentPoint, out int annealerRow, out int annealerCol))
            {
                return cache.TryGetTwoDimensionalValueFromBottom("ind_put_glass_in_annealer_time", annealerRow, annealerCol, out double seconds)
                    ? seconds
                    : null;
            }

            if (TryGetHeatStageLogicalRow(pickUpPosition, pickUpPoint, out int carrierRow, out int carrierCol)
                && TryGetPositionNumber(placeMentPosition, "WaitArea", out _))
            {
                return cache.TryGetTwoDimensionalValueFromBottom("ind_put_glass_in_carrier_time", carrierRow, carrierCol, out double seconds)
                    ? seconds
                    : null;
            }

            if (string.Equals(pickUpPosition, "SpinCoat1", StringComparison.OrdinalIgnoreCase)
                && TryGetHeatStageLogicalRow(placeMentPosition, placeMentPoint, out int coaterToAnnealerRow, out int coaterToAnnealerCol))
            {
                return cache.TryGetTwoDimensionalValueFromBottom("ind_put_glass_from_coater_to_annealer_time", coaterToAnnealerRow, coaterToAnnealerCol, out double seconds)
                    ? seconds
                    : null;
            }

            // SpinCoat1 -> WaitArea1..4（按目标等待区序号/目标孔位）
            if (string.Equals(pickUpPosition, "SpinCoat1", StringComparison.OrdinalIgnoreCase)
                && TryGetPositionNumber(placeMentPosition, "WaitArea", out int coaterToCarrierWaitArea)
                && coaterToCarrierWaitArea is >= 1 and <= 4)
            {
                return cache.TryGetTwoDimensionalValueFromBottom("ind_put_glass_from_coater_to_carrier_time", coaterToCarrierWaitArea - 1, placeMentPoint - 1, out double seconds)
                    ? seconds
                    : null;
            }

            // VCD -> WaitArea1..4（按目标等待区序号/目标孔位）
            if (TryGetPositionNumber(pickUpPosition, "VCD", out _)
                && TryGetPositionNumber(placeMentPosition, "WaitArea", out int vcdToCarrierWaitArea)
                && vcdToCarrierWaitArea is >= 1 and <= 4)
            {
                return cache.TryGetTwoDimensionalValueFromBottom("ind_put_glass_from_VCD_to_carrier_time", vcdToCarrierWaitArea - 1, placeMentPoint - 1, out double seconds)
                    ? seconds
                    : null;
            }

            // HeatStage -> HeatStage（N != M）标量
            if (TryGetPositionNumber(pickUpPosition, "HeatStage", out int heatFrom)
                && heatFrom is >= 1 and <= 2
                && pickUpPoint is >= 1 and <= 16
                && TryGetPositionNumber(placeMentPosition, "HeatStage", out int heatTo)
                && heatTo is >= 1 and <= 2
                && placeMentPoint is >= 1 and <= 16
                && heatFrom != heatTo)
            {
                return cache.TryGetOneDimensionalValue("put_glass_in_annealer_time_II", 0, out double seconds)
                    ? seconds
                    : null;
            }

            return null;
        }

        /// <summary>
        /// 补偿时间域持续时间
        /// </summary>
        /// <param name="actionName">动作名称</param>
        /// <param name="uid">唯一标识</param>
        /// <param name="stopwatch">秒表</param>
        /// <param name="expectedSeconds">预期秒</param>
        private bool CompensateTemporalDuration(string actionName, string uid, Stopwatch stopwatch, double? expectedSeconds)
        {
            if (!IsTemporalCompensationEnabled())
            {
                return true;
            }

            if (!expectedSeconds.HasValue || expectedSeconds.Value <= 0)
            {
                return true;
            }

            TimeSpan expectedDuration = TimeSpan.FromSeconds(expectedSeconds.Value);
            TimeSpan elapsed = stopwatch.Elapsed;
            TimeSpan remaining = expectedDuration - elapsed;
            if (remaining <= TimeSpan.Zero)
            {
                MyLogHelper.Script($"{actionName}耗时{elapsed.TotalSeconds:0.00}s超过或等于配置时间{expectedDuration.TotalSeconds:0.00}s，不进行补偿");
                return true;
            }

            if (remaining.TotalMilliseconds < 50)
            {
                return true;
            }

            MyLogHelper.Script($"{actionName}配置时间{expectedDuration.TotalSeconds:0.00}s，实际耗时{elapsed.TotalSeconds:0.00}s，补偿{remaining.TotalSeconds:0.00}s");
            return WaitTemporalCompensation(uid, remaining);
        }

        /// <summary>
        /// 等待时间域补偿
        /// </summary>
        /// <param name="uid">唯一标识</param>
        /// <param name="remaining">剩余</param>
        private bool WaitTemporalCompensation(string uid, TimeSpan remaining)
        {
            while (remaining > TimeSpan.Zero)
            {
                SystemStatus systemStatus = AppSession.Instance[0].SystemStatus;
                if (systemStatus == SystemStatus.Stop)
                {
                    return false;
                }

                if (systemStatus == SystemStatus.Pause)
                {
                    if (!IsRun(uid))
                    {
                        return false;
                    }
                    continue;
                }

                TimeSpan sleepTime = remaining > TimeSpan.FromMilliseconds(100) ? TimeSpan.FromMilliseconds(100) : remaining;
                Thread.Sleep(sleepTime);
                remaining -= sleepTime;
            }

            return true;
        }

        /// <summary>
        /// 获取时间域参数缓存
        /// </summary>
        private TemporalParameterCache GetTemporalParameterCache()
        {
            lock (_temporalCompensationLock)
            {
                string configPath = Path.Combine(AppContext.BaseDirectory, "MatX-Scheduler", "equipment_temporal_parameters.lua");
                DateTime lastWriteTimeUtc = File.Exists(configPath) ? File.GetLastWriteTimeUtc(configPath) : DateTime.MinValue;

                if (_temporalParameterCache == null || _temporalParameterLastWriteTimeUtc != lastWriteTimeUtc)
                {
                    _temporalParameterCache = TemporalParameterCache.Load(configPath);
                    _temporalParameterLastWriteTimeUtc = lastWriteTimeUtc;
                }
                return _temporalParameterCache;
            }
        }

        /// <summary>
        /// 尝试获取位置编号
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="prefix">前缀</param>
        /// <param name="number">编号</param>
        private static bool TryGetPositionNumber(string position, string prefix, out int number)
        {
            number = 0;
            if (string.IsNullOrWhiteSpace(position) || !position.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return int.TryParse(position.AsSpan(prefix.Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out number);
        }

        /// <summary>
        /// 尝试获取加热阶段逻辑行
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="point">点</param>
        /// <param name="logicalRowFromBottom">逻辑行来源底部</param>
        /// <param name="col">列</param>
        private static bool TryGetHeatStageLogicalRow(string position, int point, out int logicalRowFromBottom, out int col)
        {
            logicalRowFromBottom = 0;
            col = 0;
            if (!TryGetPositionNumber(position, "HeatStage", out int heatStageNumber)
                || heatStageNumber is < 1 or > 2
                || point is < 1 or > 16)
            {
                return false;
            }

            int pointIndex = point - 1;
            logicalRowFromBottom = (heatStageNumber - 1) * 2 + pointIndex / 8;
            col = pointIndex % 8;
            return true;
        }

        /*****************************************************************************
        ///类名称:    TemporalParameterCache
        ///功能描述:  封装时间域参数缓存的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装时间域参数缓存的数据及相关操作
        /// </summary>
        private sealed class TemporalParameterCache
        {
            /// <summary>
            /// 保存一维度值
            /// </summary>
            private readonly Dictionary<string, List<double>> _oneDimensionalValues = new(StringComparer.OrdinalIgnoreCase);
            /// <summary>
            /// 保存二维度值
            /// </summary>
            private readonly Dictionary<string, List<List<double>>> _twoDimensionalValues = new(StringComparer.OrdinalIgnoreCase);
            /// <summary>
            /// 保存吸头次数
            /// </summary>
            private readonly Dictionary<int, double> _tipTimes = new();

            /// <summary>
            /// 获取或设置是否已启用
            /// </summary>
            public bool IsEnabled { get; private set; } = true;

            /// <summary>
            /// 加载
            /// </summary>
            /// <param name="configPath">配置路径</param>
            public static TemporalParameterCache Load(string configPath)
            {
                var cache = new TemporalParameterCache();
                if (!File.Exists(configPath))
                {
                    return cache;
                }

                string content = StripLuaComments(File.ReadAllText(configPath));

                // AI_Scheduling 开关；未配置默认保持参考兼容（true）
                if (TryGetBooleanValue(content, "AI_Scheduling", out bool schedulingEnabled))
                {
                    cache.IsEnabled = schedulingEnabled;
                }

                cache.LoadScalarValues(content, "put_glass_in_VCD_time");
                cache.LoadScalarValues(content, "drop_tips_time");
                cache.LoadTipTimes(content);
                cache.LoadScalarValues(content, "put_glass_in_annealer_time_II");
                cache.LoadScalarValues(content, "ind_film_time");

                cache.LoadTwoDimensionalValues(content, "ind_air_purge_time");
                cache.LoadTwoDimensionalValues(content, "ind_aspirate_time");
                cache.LoadTwoDimensionalValues(content, "ind_dispense_time");
                cache.LoadTwoDimensionalValues(content, "ind_aspirate_time_II");
                cache.LoadTwoDimensionalValues(content, "ind_dispense_time_II");
                cache.LoadTwoDimensionalValues(content, "ind_put_glass_in_coater_time");
                cache.LoadTwoDimensionalValues(content, "ind_put_glass_in_annealer_time");
                cache.LoadTwoDimensionalValues(content, "ind_put_glass_in_carrier_time");
                cache.LoadTwoDimensionalValues(content, "ind_put_glass_from_coater_to_annealer_time");
                cache.LoadTwoDimensionalValues(content, "ind_put_glass_from_coater_to_carrier_time");
                cache.LoadTwoDimensionalValues(content, "ind_put_glass_from_VCD_to_carrier_time");
                return cache;
            }

            /// <summary>
            /// 尝试获取一维度值
            /// </summary>
            /// <param name="name">名称</param>
            /// <param name="index">索引</param>
            /// <param name="value">值</param>
            public bool TryGetOneDimensionalValue(string name, int index, out double value)
            {
                value = 0;
                if (!_oneDimensionalValues.TryGetValue(name, out var values) || index < 0 || index >= values.Count)
                {
                    return false;
                }

                value = values[index];
                return double.IsFinite(value) && value >= 0;
            }

            /// <summary>
            /// 尝试获取吸头时间
            /// </summary>
            /// <param name="tipCount">吸头数量</param>
            /// <param name="seconds">秒</param>
            public bool TryGetTipTime(int tipCount, out double seconds)
            {
                seconds = 0;
                if (!_tipTimes.TryGetValue(tipCount, out seconds))
                {
                    return false;
                }
                return double.IsFinite(seconds) && seconds >= 0;
            }

            /// <summary>
            /// 尝试获取一维度值来源结束
            /// </summary>
            /// <param name="name">名称</param>
            /// <param name="offsetFromEnd">偏移量来源结束</param>
            /// <param name="value">值</param>
            public bool TryGetOneDimensionalValueFromEnd(string name, int offsetFromEnd, out double value)
            {
                value = 0;
                if (!_oneDimensionalValues.TryGetValue(name, out var values) || values.Count == 0)
                {
                    return false;
                }

                int index = values.Count - 1 - offsetFromEnd;
                if (index < 0)
                {
                    return false;
                }

                value = values[index];
                return double.IsFinite(value) && value >= 0;
            }

            /// <summary>
            /// 尝试获取二维度值来源底部
            /// </summary>
            /// <param name="name">名称</param>
            /// <param name="logicalRowFromBottom">逻辑行来源底部</param>
            /// <param name="col">列</param>
            /// <param name="value">值</param>
            public bool TryGetTwoDimensionalValueFromBottom(string name, int logicalRowFromBottom, int col, out double value)
            {
                value = 0;
                if (!_twoDimensionalValues.TryGetValue(name, out var rows))
                {
                    return false;
                }

                int row = rows.Count - 1 - logicalRowFromBottom;
                if (row < 0 || row >= rows.Count || col < 0 || col >= rows[row].Count)
                {
                    return false;
                }

                value = rows[row][col];
                return double.IsFinite(value) && value >= 0;
            }

            /// <summary>
            /// 条带脚本语言注释
            /// </summary>
            /// <param name="content">内容</param>
            private static string StripLuaComments(string content)
            {
                return Regex.Replace(content, @"--[^\r\n]*", string.Empty);
            }

            /// <summary>
            /// 尝试获取布尔值值
            /// </summary>
            /// <param name="content">内容</param>
            /// <param name="name">名称</param>
            /// <param name="value">值</param>
            private static bool TryGetBooleanValue(string content, string name, out bool value)
            {
                value = false;
                Match assignmentMatch = Regex.Match(content, $@"\b{Regex.Escape(name)}\s*=\s*(?<value>[^\r\n]+)");
                if (!assignmentMatch.Success)
                {
                    return false;
                }

                string token = assignmentMatch.Groups["value"].Value.Trim();
                if (bool.TryParse(token, out bool parsed))
                {
                    value = parsed;
                    return true;
                }
                if (token == "1")
                {
                    value = true;
                    return true;
                }
                if (token == "0")
                {
                    value = false;
                    return true;
                }
                return false;
            }

            /// <summary>
            /// 加载标量值
            /// </summary>
            /// <param name="content">内容</param>
            /// <param name="name">名称</param>
            private void LoadScalarValues(string content, string name)
            {
                string block = ExtractTableBlock(content, name);
                string source;
                if (!string.IsNullOrWhiteSpace(block))
                {
                    // 支持 { ... } 表块的多行读取
                    source = block;
                }
                else
                {
                    Match assignmentMatch = Regex.Match(content, $@"\b{Regex.Escape(name)}\s*=\s*(?<value>[^\r\n]+)");
                    if (!assignmentMatch.Success)
                    {
                        return;
                    }
                    source = assignmentMatch.Groups["value"].Value;
                }

                var values = ParseNumberList(source);
                if (values.Count > 0)
                {
                    _oneDimensionalValues[name] = values;
                }
            }

            /// <summary>
            /// 加载吸头次数
            /// </summary>
            /// <param name="content">内容</param>
            private void LoadTipTimes(string content)
            {
                string block = ExtractTableBlock(content, "get_tips_times");
                if (string.IsNullOrWhiteSpace(block))
                {
                    return;
                }

                // 专用正则：解析 [整数] = 数值，直接以取头数量为键，不依赖列表顺序/缺键
                foreach (Match match in Regex.Matches(block, @"\[(?<key>\d+)\]\s*=\s*(?<value>-?\d+(?:\.\d+)?)"))
                {
                    if (int.TryParse(match.Groups["key"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int tipCount)
                        && tipCount > 0
                        && double.TryParse(match.Groups["value"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds)
                        && double.IsFinite(seconds)
                        && seconds >= 0)
                    {
                        _tipTimes[tipCount] = seconds;
                    }
                }
            }

            /// <summary>
            /// 加载二维度值
            /// </summary>
            /// <param name="content">内容</param>
            /// <param name="name">名称</param>
            private void LoadTwoDimensionalValues(string content, string name)
            {
                string block = ExtractTableBlock(content, name);
                if (string.IsNullOrWhiteSpace(block))
                {
                    return;
                }

                var rows = new List<List<double>>();
                foreach (Match rowMatch in Regex.Matches(block, @"\{(?<row>[^{}]*)\}"))
                {
                    var row = ParseNumberList(rowMatch.Groups["row"].Value);
                    if (row.Count > 0)
                    {
                        rows.Add(row);
                    }
                }

                if (rows.Count > 0)
                {
                    _twoDimensionalValues[name] = rows;
                }
            }

            /// <summary>
            /// 提取表格代码块
            /// </summary>
            /// <param name="content">内容</param>
            /// <param name="name">名称</param>
            private static string ExtractTableBlock(string content, string name)
            {
                Match assignmentMatch = Regex.Match(content, $@"\b{Regex.Escape(name)}\s*=\s*\{{");
                if (!assignmentMatch.Success)
                {
                    return string.Empty;
                }

                int startIndex = assignmentMatch.Index + assignmentMatch.Value.LastIndexOf('{');
                int depth = 0;
                for (int i = startIndex; i < content.Length; i++)
                {
                    if (content[i] == '{')
                    {
                        depth++;
                    }
                    else if (content[i] == '}')
                    {
                        depth--;
                        if (depth == 0)
                        {
                            return content.Substring(startIndex, i - startIndex + 1);
                        }
                    }
                }

                return string.Empty;
            }

            /// <summary>
            /// 解析编号列表
            /// </summary>
            /// <param name="value">值</param>
            private static List<double> ParseNumberList(string value)
            {
                var values = new List<double>();
                foreach (Match match in Regex.Matches(value, @"-?\d+(?:\.\d+)?"))
                {
                    if (double.TryParse(match.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
                        && double.IsFinite(number))
                    {
                        values.Add(number);
                    }
                }

                return values;
            }
        }

        /// <summary>
        /// 重置变量
        /// </summary>
        private void ResetVariable()
        {
            AppSession.Instance[0].ScriptContext.VariableNames.Clear();
            foreach (var global in AppSession.Instance[0].ScriptContext.GlobalVariableNames)
            {
                AppSession.Instance[0].ScriptContext.VariableNames.Add(global);
            }
        }

        /// <summary>
        /// 运行错误
        /// </summary>
        /// <param name="msg">消息</param>
        public event Action<ActionRecoveryRequest>? ActionRecoveryRequested;
        private readonly List<ActionRecoveryRequest> actionRecoveryRequests = new();
        private readonly AsyncLocal<string?> currentNodeUid = new();

        public IReadOnlyList<ActionRecoveryRequest> GetPendingActionRecoveries()
        {
            lock (executionStateLock) return actionRecoveryRequests.ToArray();
        }

        private void PublishRecovery(ActionRecoveryRequest request)
        {
            var handlers = ActionRecoveryRequested;
            if (handlers == null) return;
            foreach (Action<ActionRecoveryRequest> handler in handlers.GetInvocationList())
            {
                try { handler(request); }
                catch (Exception error) { MyLogHelper.Script("异常窗口通知失败，保持暂停:" + error, LoggerTypeEnum.Error); }
            }
        }

        private bool ConfirmActionSkip(ActionRecoveryRequest request)
        {
            bool resumed;
            lock (executionStateLock)
            {
                if (!request.CanSkip || request.Completion.IsCompleted || request.ExecutionGeneration != executionGeneration
                    || AppSession.Instance[0].SystemStatus != SystemStatus.Pause
                    || deviceCenter?.CollisionAvoidanceManager.HasRecoveryBlock == true
                    || !actionRecoveryRequests.Remove(request)) return false;
                resumed = actionRecoveryRequests.Count == 0;
                if (resumed) AppSession.Instance[0].SystemStatus = SystemStatus.Runing;
                request.Complete(true);
            }
            MyLogHelper.Script($"人工确认跳过节点 {request.NodeUid}，不会重试：{request.Error}", LoggerTypeEnum.Warning);
            if (resumed)
            {
                try { ContinueExecutionCallback?.Invoke(SystemStatus.Runing); }
                catch (Exception error) { MyLogHelper.Script("继续通知失败:" + error, LoggerTypeEnum.Error); }
            }
            return true;
        }

        private void RunError(string msg, bool canSkip = true)
        {
            ActionRecoveryRequest request;
            lock (executionStateLock)
            {
                var execution = currentExecution.Value;
                if (execution == null || execution.Generation != executionGeneration || AppSession.Instance[0].SystemStatus == SystemStatus.Stop) return;
                execution.Error = string.IsNullOrEmpty(execution.Error) ? msg : execution.Error + Environment.NewLine + msg;
                request = new ActionRecoveryRequest(execution.Generation, currentNodeUid.Value ?? string.Empty, msg, canSkip && deviceCenter?.CollisionAvoidanceManager.HasRecoveryBlock != true, ConfirmActionSkip);
                actionRecoveryRequests.Add(request);
                AppSession.Instance[0].SystemStatus = SystemStatus.Pause;
            }
            try { PauseExecutionCallback?.Invoke(SystemStatus.Pause); }
            catch (Exception error) { MyLogHelper.Script(error.ToString(), LoggerTypeEnum.Error); }
            MyLogHelper.Script(msg, LoggerTypeEnum.Error);
            PublishRecovery(request);
            if (request.Completion.GetAwaiter().GetResult())
            {
                while (AppSession.Instance[0].SystemStatus == SystemStatus.Pause && request.ExecutionGeneration == Interlocked.Read(ref executionGeneration)) Thread.Sleep(100);
            }
        }

        /// <summary>
        /// Z轴到位容差
        /// </summary>
        private const float ZPositionTolerance = 0.1f;

        /// <summary>
        /// 直接移轴移液Z轴到位超时(10001)时，仅将真实未到位的Z轴回撤至安全高度
        /// </summary>
        private MethodResult<bool> RetractLiquidZIfTimeout(MethodResult<bool> result, HashSet<int> tipIndexList, float position, short velocity)
        {
            if (result.IsSuccessful || result.Code != MotionErrorCodes.PositionTimeout)
            {
                /* 非到位超时或成功的结果原样返回 */
                return result;
            }
            /* 到位超时后需要复核，待复核轴集合与目标位置必须先有效，否则按非超时失败返回 */
            if (tipIndexList == null || tipIndexList.Count == 0)
            {
                return MethodResult<bool>.Fail("Z轴到位超时(10001)，未指定待复核的Z轴");
            }
            if (!float.IsFinite(position))
            {
                return MethodResult<bool>.Fail($"Z轴到位超时(10001)，目标位置无效:{position}");
            }
            List<int> notReached = new();
            foreach (var canId in tipIndexList)
            {
                var positionResult = deviceCenter.LiquidDevice.GetZAxis(canId);
                if (!positionResult.IsSuccessful || positionResult.Data == null || !positionResult.Data.TryGetValue(canId, out float currentPosition) || !float.IsFinite(currentPosition))
                {
                    /* 读失败/缺字典key/非有限反馈一律失败，不得当作未到位后继续自动回撤 */
                    return MethodResult<bool>.Fail($"Z轴到位超时，读取{canId}当前位置失败");
                }
                if (Math.Abs(currentPosition - position) >= ZPositionTolerance)
                {
                    notReached.Add(canId);
                }
            }
            if (notReached.Count == 0)
            {
                /* 复核后实际已全部到位，按正常成功处理 */
                return MethodResult<bool>.Success(true, "Z轴到位超时，复核位置已到位");
            }
            if (!AppSession.Instance[0].CanContext.HasLiquidZSafe || !float.IsFinite(AppSession.Instance[0].CanContext.LiquidZSafe))
            {
                return MethodResult<bool>.Fail("未配置移液Z轴安全高度，无法回撤");
            }
            float safeHeight = AppSession.Instance[0].CanContext.LiquidZSafe;
            foreach (var canId in notReached)
            {
                /* 回撤直接调用底层ZAxis，失败即失败，不再递归恢复 */
                deviceCenter.CollisionAvoidanceManager.ThrowIfBusinessInvalid();
                var retractResult = deviceCenter.LiquidDevice.ZAxis(new HashSet<int> { canId }, safeHeight, velocity);
                if (!retractResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"Z轴回撤安全高度失败:{canId},{retractResult.Msg}", retractResult.Code);
                }
            }
            MyLogHelper.Device($"直接移轴Z轴到位超时，未到位轴已回撤至安全高度:{string.Join(",", notReached)}", "Liquid", LoggerTypeEnum.Warning);
            return MethodResult<bool>.Success(true, $"Z轴未到位已回撤至安全高度:{string.Join(",", notReached)}", MotionErrorCodes.RetractedToSafeHeight);
        }

        /// <summary>
        /// 直接移轴抓手Z轴到位超时(10001)时回撤至安全位置
        /// </summary>
        private MethodResult<bool> RetractGripperZIfTimeout(MethodResult<bool> result, float position, short velocity)
        {
            if (result.IsSuccessful || result.Code != MotionErrorCodes.PositionTimeout)
            {
                /* 非到位超时或成功的结果原样返回 */
                return result;
            }
            var positionResult = deviceCenter.GripperDevice.GetZAxis();
            if (!positionResult.IsSuccessful || !float.IsFinite(positionResult.Data))
            {
                return MethodResult<bool>.Fail($"Z轴到位超时，读取抓手当前位置失败,{positionResult.Msg}");
            }
            if (Math.Abs(positionResult.Data - position) < ZPositionTolerance)
            {
                /* 复核后实际已到位，按正常成功处理 */
                return MethodResult<bool>.Success(true, "Z轴到位超时，复核位置已到位");
            }
            if (!AppSession.Instance[0].CanContext.HasGripperZSafe || !float.IsFinite(AppSession.Instance[0].CanContext.GripperZSafe))
            {
                return MethodResult<bool>.Fail("未配置抓手Z轴安全位置，无法回撤");
            }
            /* 回撤直接调用底层ZAxis，失败即失败，不再递归恢复 */
            deviceCenter.CollisionAvoidanceManager.ThrowIfBusinessInvalid();
            var retractResult = deviceCenter.GripperDevice.ZAxis(AppSession.Instance[0].CanContext.GripperZSafe, velocity);
            if (!retractResult.IsSuccessful)
            {
                return MethodResult<bool>.Fail($"抓手Z轴回撤安全位置失败,{retractResult.Msg}", retractResult.Code);
            }
            MyLogHelper.Device($"直接移轴抓手Z轴到位超时，已回撤至安全位置:{AppSession.Instance[0].CanContext.GripperZSafe}", "Gripper", LoggerTypeEnum.Warning);
            return MethodResult<bool>.Success(true, "抓手Z轴未到位已回撤至安全位置", MotionErrorCodes.RetractedToSafeHeight);
        }

        /// <summary>
        /// 委托初始化
        /// </summary>
        private void DelegateInit()
        {
            DelegateCenter.SpinCoatStart = (json) =>
            {
                try
                {

                    SpinCoatStartModel spinCoatStartModel = json.JsonToObject<SpinCoatStartModel>();
                    Debug.WriteLine(spinCoatStartModel.SelectSpinCoatId);
                    if (IsRun(spinCoatStartModel.Uid))
                    {
                        MyLogHelper.Script($"旋涂仪启动：设备 {spinCoatStartModel.SelectSpinCoatId}，参数 [{string.Join("; ", spinCoatStartModel.SpinCoterParams.Select(p => $"{p.Stage}(转速:{p.Speed},时间:{p.Time},加速度:{p.Acc})"))}]");
                        var ps = spinCoatStartModel.SpinCoterParams;
                        EnterSpinCoatCycle();
                        try
                        {
                            MethodResult<bool> result = deviceCenter.SpinCoaterDevice.SpinCoaterStart(ps.Select(p => p.Speed).ToArray(),
                                ps.Select(p => p.Time).ToArray(),
                                ps.Select(p => p.Acc).ToArray(),
                                spinCoatStartModel.SelectSpinCoatId);
                            if (!result.IsSuccessful)
                            {
                                RunError("旋涂仪启动失败" + result.Msg);
                                return;
                            }
                        }
                        finally
                        {
                            ExitSpinCoatCycle();
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("旋涂仪启动异常" + e.ToString());
                }
            };
            DelegateCenter.LiquidDeviceInit = () =>
            {
                MyLogHelper.Info($"移液机械臂开始执行初始化");
                Task<MethodResult<bool>> task = deviceCenter.LiquidService.LiquidServiceInit();
                task.Wait();
                var result = task.Result;
                if (!result.IsSuccessful)
                {
                    RunError("移液机械臂初始化失败" + result.Msg);
                    return;
                }
            };
            DelegateCenter.GripperDeviceInit = () =>
            {
                MyLogHelper.Info($"移液机械臂开始执行初始化");
                Task<MethodResult<bool>> task = deviceCenter.GripperService.GripperServiceInit();
                task.Wait();
                var result = task.Result;
                if (!result.IsSuccessful)
                {
                    RunError("抓手机械臂初始化失败" + result.Msg);
                    return;
                }
            };
            DelegateCenter.AmbientLight = (json) =>
            {
                try
                {

                    AmbientLightModel ambientLightModel = json.JsonToObject<AmbientLightModel>();
                    Debug.WriteLine(ambientLightModel.IsOpen);
                    if (IsRun(ambientLightModel.Uid))
                    {
                        MyLogHelper.Script($"氛围灯执行：{(ambientLightModel.IsOpen ? "开启" : "关闭")}");
                        MethodResult<bool> result = deviceCenter.AmbientLightDevice.Switch(ambientLightModel.IsOpen);
                        if (!result.IsSuccessful)
                        {
                            MyLogHelper.Error("氛围灯打开失败" + result.Msg);
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("氛围灯启动异常" + e.ToString());
                }
            };
            DelegateCenter.Camera = (json) =>
            {//todo MoveArm
                try
                {

                    string fixedJson = json.Replace(@"\", @"\\");
                    CameraModel cameraModel = fixedJson.JsonToObject<CameraModel>();
                    Debug.WriteLine(cameraModel.Path);
                    if (IsRun(cameraModel.Uid))
                    {
                        MyLogHelper.Script($"相机拍照开始执行，路径：{cameraModel.Path}");
                        MethodResult<bool> result = deviceCenter.CameraDevice.TakePhoto(cameraModel.Path);
                        if (!result.IsSuccessful)
                        {
                            MyLogHelper.Error("拍照失败" + result.Msg);
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("相机异常" + e.ToString());
                }

            };
            DelegateCenter.Oscillator = (json) =>
            {
                try
                {

                    ShakerModel shakerModel = json.JsonToObject<ShakerModel>();
                    Debug.WriteLine(shakerModel.Temperature);
                    //if (IsRun(shakerModel.Uid))
                    //{
                    //    IOscillationDevice device = deviceCenter.OscillationController[0];
                    //    MethodResult<bool> result = device.Clamping();
                    //    if (!result.IsSuccessful)
                    //    {
                    //        RunError("振荡器夹爪夹紧失败" + result.Msg);
                    //        return;
                    //    }
                    //    result = device.StartHeat(shakerModel.Temperature);
                    //    if (!result.IsSuccessful)
                    //    {
                    //        RunError("振荡器加热失败" + result.Msg);
                    //        return;
                    //    }
                    //    result = device.Open(shakerModel.Frequency);
                    //    if (!result.IsSuccessful)
                    //    {
                    //        RunError("振荡器打开失败" + result.Msg);
                    //        return;
                    //    }
                    //    Thread.Sleep(shakerModel.ShakerTime * 1000);
                    //    result = device.Release();
                    //    if (!result.IsSuccessful)
                    //    {
                    //        RunError("振荡器夹爪松开失败" + result.Msg);
                    //        return;
                    //    }
                    //    result = device.StopHeat();
                    //    if (!result.IsSuccessful)
                    //    {
                    //        RunError("振荡器停止加热失败" + result.Msg);
                    //        return;
                    //    }
                    //    result = device.Stop();
                    //    if (!result.IsSuccessful)
                    //    {
                    //        RunError("振荡器关闭失败" + result.Msg);
                    //        return;
                    //    }
                    //}
                }
                catch (Exception e)
                {
                    RunError("振荡器异常" + e.ToString());
                }
            };
            DelegateCenter.SealingFilmSetting = (json) =>
            {
                try
                {

                    SealingFilmSettingModel sealingFilmSettingModel = json.JsonToObject<SealingFilmSettingModel>();

                    if (IsRun(sealingFilmSettingModel.Uid))
                    {
                        MyLogHelper.Script($"封膜参数设置：温度 {sealingFilmSettingModel.SealingTemp}，时间 {sealingFilmSettingModel.SealingTime}");
                        MethodResult<bool> result = deviceCenter.SealingFilmDevice.SealingFilmSetting(
                            sealingFilmSettingModel.SealingTime,
                            sealingFilmSettingModel.SealingTemp);
                        if (!result.IsSuccessful)
                        {
                            RunError("设置参数失败" + result.Msg);
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("封膜仪异常" + e.ToString());
                }
            };
            DelegateCenter.SealingFilmStart = (json) =>
            {
                try
                {

                    SealingFilmStartModel sealingFilmStartModel = json.JsonToObject<SealingFilmStartModel>();
                    if (IsRun(sealingFilmStartModel.Uid))
                    {
                        MyLogHelper.Script("封膜仪开始执行");
                        double? expectedTemporalSeconds = GetSealingFilmTemporalSeconds();
                        Stopwatch stopwatch = Stopwatch.StartNew();
                        MethodResult<bool> result = deviceCenter.SealingFilmDevice.SealingFilmStart();
                        if (!result.IsSuccessful)
                        {
                            RunError("封膜失败" + result.Msg);
                            return;
                        }
                        if (!CompensateTemporalDuration("封膜", sealingFilmStartModel.Uid, stopwatch, expectedTemporalSeconds))
                        {
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("封膜仪异常" + e.ToString());
                }
            };
            DelegateCenter.AirBlowing = (json) =>
            {
                try
                {

                    AirBlowModel airBlowModel = json.JsonToObject<AirBlowModel>();
                    if (IsRun(airBlowModel.Uid))
                    {
                        MyLogHelper.Script($"气吹执行：气吹位 {airBlowModel.SelectAirBlow}，时长 {airBlowModel.BlowTime}");
                        double? expectedTemporalSeconds = GetSequentialTemporalSeconds("ind_air_purge_time");
                        Stopwatch stopwatch = Stopwatch.StartNew();
                        Task<MethodResult<bool>> task = deviceCenter.LiquidService.AirBlowMoveArmExecute();
                        task.Wait();
                        MethodResult<bool> result = task.Result;
                        if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                        {
                            MyLogHelper.Script("气吹未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤:" + result.Msg, LoggerTypeEnum.Warning);
                            return;
                        }
                        if (!result.IsSuccessful)
                        {
                            RunError("吹气失败" + result.Msg);
                            return;
                        }
                        task = deviceCenter.AirBlowingMotorController.AirBlowMotorMove(airBlowModel.SelectAirBlow, airBlowModel.BlowTime);
                        task.Wait();
                        result = task.Result;
                        if (!result.IsSuccessful)
                        {
                            RunError("吹气失败" + result.Msg);
                            return;
                        }
                        if (!CompensateTemporalDuration("气吹", airBlowModel.Uid, stopwatch, expectedTemporalSeconds))
                        {
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("吹气异常" + e.ToString());
                }
            };
            DelegateCenter.SideBlowing = (json) =>
            {
                try
                {

                    SideBlowModel blowModel = json.JsonToObject<SideBlowModel>();
                    if (IsRun(blowModel.Uid))
                    {
                        MyLogHelper.Script($"测吹执行：开启，通道 {blowModel.SelectSideBlow}");
                        MethodResult<bool> result = deviceCenter.SideBlowningDevice.Switch(true, (int)blowModel.SelectSideBlow);
                        if (!result.IsSuccessful)
                        {
                            RunError("侧吹失败" + result.Msg);
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("侧吹异常" + e.ToString());
                }
            };
            DelegateCenter.VacuumPump = (json) =>
            {
                try
                {

                    VacuumPumpModel vacuumPumpModel = json.JsonToObject<VacuumPumpModel>();
                    if (IsRun(vacuumPumpModel.Uid))
                    {
                        MyLogHelper.Script($"真空泵执行：编号 {vacuumPumpModel.SelectVacuumPumpId}，{(vacuumPumpModel.IsOpen ? "开启" : "关闭")}");
                        MethodResult<bool> result = deviceCenter.VacuumPumpDevice.VacuumPumpSwitch(vacuumPumpModel.IsOpen,
                            vacuumPumpModel.SelectVacuumPumpId);
                        if (!result.IsSuccessful)
                        {
                            RunError("真空泵开关失败" + result.Msg);
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("真空泵异常" + e.ToString());
                }
            };
            DelegateCenter.VacuumFlashDoorDevice = (json) =>
            {
                try
                {

                    VacuumFlashModel vacuumFlashModel = json.JsonToObject<VacuumFlashModel>();

                    if (IsRun(vacuumFlashModel.Uid))
                    {
                        MyLogHelper.Script($"闪蒸执行：设备 {vacuumFlashModel.SelectVCDId}，时间 {vacuumFlashModel.Time}，压力 {vacuumFlashModel.Pressure}");
                        Task<MethodResult<bool>> task = deviceCenter.VacuumFlashDevice.VacuumFlashExecute(vacuumFlashModel.SelectVCDId, vacuumFlashModel.Time, vacuumFlashModel.Pressure);
                        task.Wait();
                        MethodResult<bool> result = task.Result;
                        if (!result.IsSuccessful)
                        {
                            RunError("吹气失败" + result.Msg);
                            return;
                        }
                        //MethodResult<bool> result = deviceCenter.VacuumFlashDevice.VacuumFlashDoorSwitch(vacuumFlashModel.IsOpenDoor, vacuumFlashModel.CVDDeviceId.ID);
                        //MethodResult<bool> result = deviceCenter.VacuumFlashDevice.VacuumFlashDoorSwitch(true, 1);
                        // result = deviceCenter.VacuumFlashDevice.VacuumFlashDoorSwitch(true, 2);
                    }
                }
                catch (Exception e)
                {
                    RunError("闪蒸异常" + e.ToString());
                }
            };
            DelegateCenter.Transfer = (json, pickUpPoint, placeMentPoint) =>
            {
                try
                {
                    TransferModel transferModel = json.JsonToObject<TransferModel>();

                    if (IsRun(transferModel.Uid))
                    {
                        MyLogHelper.Script($"[Transfer] 抓取：{transferModel.PickUpPosition} / 点位 {pickUpPoint} / {transferModel.PickUpTypeId?.Name}；放置：{transferModel.PlaceMentPosition} / 点位 {placeMentPoint} / {transferModel.PlacementTypeId?.Name}");
                        using (AcquireGripperOperationScope())
                        {
                            if (!IsRun(transferModel.Uid)) return;
                            double? expectedTemporalSeconds = GetTransferTemporalSeconds(transferModel, pickUpPoint, placeMentPoint);
                            Stopwatch transferStopwatch = Stopwatch.StartNew();
                            Task<MethodResult<bool>> task = deviceCenter.GripperService.TransferExecute(transferModel.PickUpPosition,
                                transferModel.PickUpTypeId.Name,
                                pickUpPoint,
                                transferModel.PlaceMentPosition,
                                transferModel.PlacementTypeId.Name,
                                placeMentPoint);
                            task.Wait();
                            MethodResult<bool> result = task.Result;
                            if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                            {
                                MyLogHelper.Script("抓手转移未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤:" + result.Msg, LoggerTypeEnum.Warning);
                                return;
                            }
                            if (!result.IsSuccessful)
                            {
                                RunError("抓手转移物体失败" + result.Msg);
                                return;
                            }
                            if (!CompensateTemporalDuration("抓手转移", transferModel.Uid, transferStopwatch, expectedTemporalSeconds))
                            {
                                return;
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("抓手转移异常" + e.ToString());
                }
            };
            DelegateCenter.MoveArmGRA = (json) =>
            {
                try
                {

                    GRAMoveArmModel graMoveArmModel = json.JsonToObject<GRAMoveArmModel>();
                    if (IsRun(graMoveArmModel.Uid))
                    {
                        MyLogHelper.Script($"抓手机械臂移动：目标位置 {graMoveArmModel.LabWareName}");
                        Task<MethodResult<bool>> task = deviceCenter.GripperService.MoveArmExecute(graMoveArmModel.LabWareName);
                        task.Wait();
                        MethodResult<bool> result = task.Result;
                        if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                        {
                            MyLogHelper.Script("抓手移动未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤:" + result.Msg, LoggerTypeEnum.Warning);
                            return;
                        }
                        if (!result.IsSuccessful)
                        {
                            RunError("抓手移动失败" + result.Msg);
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("抓手移动异常" + e.ToString());
                }
            };
            DelegateCenter.GetFingers = (json) =>
            {
                try
                {

                    GetFingersModel getFingersModel = json.JsonToObject<GetFingersModel>();
                    if (IsRun(getFingersModel.Uid))
                    {
                        MyLogHelper.Script($"获取夹爪：类型 {getFingersModel.GripperType}");
                        Task<MethodResult<bool>> task = deviceCenter.GripperService.GetFingersExecute(getFingersModel.GripperType);
                        task.Wait();
                        MethodResult<bool> result = task.Result;
                        if (!result.IsSuccessful)
                        {
                            RunError("取夹爪失败" + result.Msg);
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("取夹爪异常" + e.ToString());
                }
            };
            DelegateCenter.DropFingers = (json) =>
            {
                try
                {

                    BaseModel baseModel = json.JsonToObject<BaseModel>();

                    if (IsRun(baseModel.Uid))
                    {
                        MyLogHelper.Script("放置夹爪");
                        Task<MethodResult<bool>> task = deviceCenter.GripperService.DropFingersExecute();
                        task.Wait();
                        MethodResult<bool> result = task.Result;
                        if (!result.IsSuccessful)
                        {
                            RunError("放夹爪失败" + result.Msg);
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("放夹爪异常" + e.ToString());
                }

            };
            DelegateCenter.GetTips = (json) =>
            {
                try
                {

                    GetTipsModel getTips = json.JsonToObject<GetTipsModel>();
                    if (IsRun(getTips.Uid))
                    {
                        MyLogHelper.Script($"获取吸头：通道 [{string.Join(",", getTips.SelectTips)}]，类型 {getTips.TipTypeId?.Name}");
                        double? expectedTemporalSeconds = GetGetTipsTemporalSeconds(getTips.SelectTips.Count);
                        Stopwatch getTipsStopwatch = Stopwatch.StartNew();
                        foreach (var tip in getTips.SelectTips)
                        {
                            //if (!(AppSession.Instance[0].TipsClassInfo[tip].TipTypeEnum == (TipTypeEnum)getTips.TipTypeId.ID))
                            //{
                            AppSession.Instance[0].TipsClassInfo[tip] = new TipClassInfo { TipTypeEnum = (TipTypeEnum)getTips.TipTypeId.ID };
                            //}
                        }
                        Task<MethodResult<bool>> task = deviceCenter.LiquidService.GetTipExecute(getTips.SelectTips,
                            getTips.TipTypeId.Name);
                        task.Wait();
                        var result = task.Result;
                        if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                        {
                            MyLogHelper.Script("取枪头未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤:" + result.Msg, LoggerTypeEnum.Warning);
                            return;
                        }
                        if (!result.IsSuccessful)
                        {
                            RunError("取枪头失败" + result.Msg);
                            return;
                        }
                        if (!CompensateTemporalDuration("取枪头", getTips.Uid, getTipsStopwatch, expectedTemporalSeconds))
                        {
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("取枪头异常" + e.ToString());
                }
            };
            DelegateCenter.Aspirate = (json, wellOffset) =>
            {
                try
                {

                    AspirateModel aspirateModel = json.JsonToObject<AspirateModel>();
                    if (IsRun(aspirateModel.Uid))
                    {
                        MyLogHelper.Script($"吸液：容器 {aspirateModel.LabWare}，液体 {aspirateModel.LiquidClass}，通道 [{string.Join(",", aspirateModel.SelectTips)}]，孔位 [{string.Join(",", aspirateModel.SelectWell.Select(w => $"{w.Key}×{w.Value}"))}]，模式 {aspirateModel.CurrentMode}，体积 {(aspirateModel.CurrentMode == InputMode.Single ? aspirateModel.Volume.ToString() : string.Join(",", aspirateModel.Volumes))}，偏移 {wellOffset}");
                        double? expectedTemporalSeconds = GetAspirateTemporalSeconds();
                        Stopwatch aspirateStopwatch = Stopwatch.StartNew();
                        Task<MethodResult<bool>> task = deviceCenter.LiquidService.AspirateExecute(aspirateModel.LabWare,
                            aspirateModel.LiquidClass,
                            aspirateModel.SelectTips,
                            aspirateModel.Volumes,
                            aspirateModel.Volume,
                            aspirateModel.SelectWell,
                            wellOffset,
                            aspirateModel.CurrentMode);
                        task.Wait();
                        var result = task.Result;
                        if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                        {
                            MyLogHelper.Script("吸液未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤:" + result.Msg, LoggerTypeEnum.Warning);
                            return;
                        }
                        if (!result.IsSuccessful)
                        {
                            RunError("吸液失败" + result.Msg);
                            return;
                        }
                        if (!CompensateTemporalDuration("吸液", aspirateModel.Uid, aspirateStopwatch, expectedTemporalSeconds))
                        {
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("吸液异常" + e.ToString());
                }
            };
            DelegateCenter.Dispense = (json, wellOffset) =>
            {
                try
                {


                    DispenseModel dispenseModel = json.JsonToObject<DispenseModel>();
                    if (IsRun(dispenseModel.Uid))
                    {
                        MyLogHelper.Script($"分液：容器 {dispenseModel.LabWare}，液体 {dispenseModel.LiquidClass}，通道 [{string.Join(",", dispenseModel.SelectTips)}]，孔位 [{string.Join(",", dispenseModel.SelectWell.Select(w => $"{w.Key}×{w.Value}"))}]，模式 {dispenseModel.CurrentMode}，体积 {(dispenseModel.CurrentMode == InputMode.Single ? dispenseModel.Volume.ToString() : string.Join(",", dispenseModel.Volumes))}，偏移 {wellOffset}");
                        double? expectedTemporalSeconds = GetDispenseTemporalSeconds();
                        Stopwatch dispenseStopwatch = Stopwatch.StartNew();
                        Task<MethodResult<bool>> task = deviceCenter.LiquidService.DispenseExecute(dispenseModel.LabWare,
                            dispenseModel.LiquidClass,
                            dispenseModel.SelectTips,
                            dispenseModel.Volumes,
                            dispenseModel.Volume,
                            dispenseModel.SelectWell,
                            wellOffset,
                            dispenseModel.CurrentMode);
                        task.Wait();
                        var result = task.Result;
                        if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                        {
                            MyLogHelper.Script("分液未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤:" + result.Msg, LoggerTypeEnum.Warning);
                            return;
                        }
                        if (!result.IsSuccessful)
                        {
                            RunError("分液失败" + result.Msg);
                            return;
                        }
                        if (!CompensateTemporalDuration("分液", dispenseModel.Uid, dispenseStopwatch, expectedTemporalSeconds))
                        {
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("分液异常" + e.ToString());
                }
            };
            DelegateCenter.Mix = (json, wellOffset, mixCount) =>
            {
                try
                {

                    MixModel mixModel = json.JsonToObject<MixModel>();
                    if (IsRun(mixModel.Uid))
                    {
                        MyLogHelper.Script($"混合：容器 {mixModel.LabWare}，液体 {mixModel.LiquidClass}，通道 [{string.Join(",", mixModel.TipChannels)}]，孔位 [{string.Join(",", mixModel.SelectWell.Select(w => $"{w.Key}×{w.Value}"))}]，模式 {mixModel.CurrentMode}，体积 {(mixModel.CurrentMode == InputMode.Single ? mixModel.Volume.ToString() : string.Join(",", mixModel.Volumes))}，偏移 {wellOffset}，次数 {mixCount}");
                        Task<MethodResult<bool>> task = deviceCenter.LiquidService.MixExecute(mixModel.LabWare,
                            mixModel.LiquidClass,
                            mixModel.TipChannels,
                            mixModel.Volumes,
                            mixModel.Volume,
                            mixModel.SelectWell,
                            wellOffset,
                            mixModel.CurrentMode,
                            mixCount);
                        task.Wait();
                        var result = task.Result;
                        if (!result.IsSuccessful)
                        {
                            RunError("润洗失败" + result.Msg);
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("润洗异常" + e.ToString());
                }
            };
            DelegateCenter.MoveArmPGA = (json) =>
            {
                try
                {

                    PRAMoveArmModel praMoveArmModel = json.JsonToObject<PRAMoveArmModel>();
                    if (IsRun(praMoveArmModel.Uid))
                    {
                        MyLogHelper.Script($"移液机械臂移动：目标位置 {praMoveArmModel.LabWareName}");
                        Task<MethodResult<bool>> task = deviceCenter.LiquidService.MoveArmExecute(praMoveArmModel.LabWareName);
                        task.Wait();
                        var result = task.Result;
                        if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                        {
                            MyLogHelper.Script("移动移液机械臂未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤:" + result.Msg, LoggerTypeEnum.Warning);
                            return;
                        }
                        if (!result.IsSuccessful)
                        {
                            RunError("移动移液机械臂失败" + result.Msg);
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("移动移液机械臂异常" + e.ToString());
                }
            };
            DelegateCenter.DropTips = (json) =>
            {
                try
                {
                    AppSession.Instance[0].TipsClassInfo.Clear();

                    BaseModel baseModel = json.JsonToObject<BaseModel>();
                    if (IsRun(baseModel.Uid))
                    {
                        MyLogHelper.Script("丢弃吸头");
                        double? expectedTemporalSeconds = GetDropTipsTemporalSeconds();
                        Stopwatch dropTipsStopwatch = Stopwatch.StartNew();
                        Task<MethodResult<bool>> task = deviceCenter.LiquidService.DropTipExecute();
                        task.Wait();
                        var result = task.Result;
                        if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                        {
                            MyLogHelper.Script("丢枪头未到位Z轴已回撤至安全高度，跳过当前动作剩余步骤:" + result.Msg, LoggerTypeEnum.Warning);
                            return;
                        }
                        if (!result.IsSuccessful)
                        {
                            RunError("丢枪头失败" + result.Msg);
                            return;
                        }
                        if (!CompensateTemporalDuration("丢枪头", baseModel.Uid, dropTipsStopwatch, expectedTemporalSeconds))
                        {
                            return;
                        }
                    }
                }
                catch (Exception e)
                {
                    RunError("丢枪头异常" + e.ToString());
                }
            };
        }
        /// <summary>
        /// 设备初始化
        /// </summary>
        private MethodResult<bool> DeviceInit()
        {
            AppSession.Instance.DeviceContext.CommunicateDeviceList = deviceServer.GetCommunicateDeviceInfos();
            AppSession.Instance.DeviceContext.PlcDeviceList = deviceServer.GetList(d=>d.ConnectionType == 4);
            AppSession.Instance.DeviceContext.SerialDeviceList = deviceServer.GetSerialDeviceInfos();
            AppSession.Instance.DeviceContext.CanDeviceList = deviceServer.GetCanDeviceInfos();
            if (!communicationInitialized)
            {
                var communicationResult = communicateService.DeviceInitialize();
                if (!communicationResult.IsSuccessful)
                {
                    return MethodResult<bool>.Fail($"通信设备初始化失败: {communicationResult.Msg}", communicationResult.Code);
                }
                communicationInitialized = true;
            }
#if NotTestConsole
            deviceCenter = DeviceCenter.GetInstance();
            deviceCenter.CollisionAvoidanceManager.SetGripperOperationScope(AcquireGripperOperationScope, TryAcquireGripperOperationScope);
#endif
            return MethodResult<bool>.Success(true);
        }
        /// <summary>
        /// 判断是否运行
        /// </summary>
        /// <param name="uid">唯一标识</param>
        private bool IsRun(string uid)
        {
            while (AppSession.Instance[0].SystemStatus == SystemStatus.Pause || AppSession.Instance[0].SystemStatus == SystemStatus.Stop)
            {
                if (currentExecution.Value != null && currentExecution.Value.Generation != Interlocked.Read(ref executionGeneration)) return false;
                if (AppSession.Instance[0].SystemStatus == SystemStatus.Stop)
                {
                    return false;
                }
                Thread.Sleep(1000);
            }
            lock (executionStateLock)
            {
                if (currentExecution.Value != null && currentExecution.Value.Generation != executionGeneration) return false;
                if (AppSession.Instance[0].SystemStatus == SystemStatus.Stop) return false;
                BackDisplay(uid);
                if (currentExecution.Value != null && currentExecution.Value.Generation != executionGeneration) return false;
                if (AppSession.Instance[0].SystemStatus == SystemStatus.Stop) return false;
            }
            // 同步通知可能暂停或停止当前任务，等待后再检查，不重复发送节点通知。
            while (AppSession.Instance[0].SystemStatus == SystemStatus.Pause)
            {
                if (currentExecution.Value != null && currentExecution.Value.Generation != Interlocked.Read(ref executionGeneration)) return false;
                Thread.Sleep(1000);
            }
            lock (executionStateLock)
            {
                return (currentExecution.Value == null || currentExecution.Value.Generation == executionGeneration)
                    && AppSession.Instance[0].SystemStatus != SystemStatus.Stop;
            }
        }

        /// <summary>
        /// 返回显示
        /// </summary>
        /// <param name="uid">唯一标识</param>
        private void BackDisplay(string uid)
        {
            NodeExecuting?.Invoke(uid);
        }

        /// <summary>
        /// 保存错误日志日期时间字典
        /// </summary>
        private Dictionary<string, DateTime[]> errorLogDateTimeDict = new();
        /// <summary>
        /// 位置显示错误日志
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="key">加密密钥</param>
        private void LocationShowErrorLog(string msg, string key)
        {
            if (errorLogDateTimeDict.Count > 100)
            {
                errorLogDateTimeDict.Clear();
            }
            if (!errorLogDateTimeDict.Keys.Contains(key + msg))
            {
                errorLogDateTimeDict.Add(key + msg, new DateTime[] { DateTime.MinValue, DateTime.MinValue });
            }
            if (errorLogDateTimeDict[key + msg][1] < DateTime.Now.AddSeconds(-5))
            {
                DelegateCenter.AddLog?.Invoke(LogType.System, $"[{key}]:{msg}", TipType.Vigilant);
                errorLogDateTimeDict[key + msg][1] = DateTime.Now;
            }
            if (errorLogDateTimeDict[key + msg][0] < DateTime.Now.AddSeconds(-60))
            {
                MyLogHelper.Device(msg, key, LoggerTypeEnum.Error, false);
                errorLogDateTimeDict[key + msg][0] = DateTime.Now;
            }
        }
        #endregion

        #region 主方法

        /// <summary>
        /// 主流程初始化
        /// </summary>
        public void MainInitialize()
        {
            // Page constructors need local data only; device connection stays in the background.
            _ = DataCenter;
            _ = MainInitializeAsync();
        }

        private static readonly SemaphoreSlim initializationLock = new(1, 1);
        private static bool communicationInitialized;
        private bool initialized;

        public async Task<MethodResult<bool>> MainInitializeAsync()
        {
            await initializationLock.WaitAsync().ConfigureAwait(false);
            try
            {
                if (initialized) return MethodResult<bool>.Success(true);
                return await Task.Run(() =>
                {
                    string stage = "数据中心";
                        _ = DataCenter;
                        stage = "脚本委托";
                        DelegateInit();
                        stage = "设备及PLC";
                       DeviceInit();
                        initialized = true;
                        return MethodResult<bool>.Success(true);
                }).ConfigureAwait(false);
            }
            finally
            {
                initializationLock.Release();
            }
        }          
        private readonly object executionStateLock = new();
        private long executionGeneration;
        private readonly AsyncLocal<ExecutionState?> currentExecution = new();

        private sealed class ExecutionState
        {
            public long Generation { get; init; }
            public string Error { get; set; } = string.Empty;
        }

        /// <summary>
        /// 仅检查集成缺口，不连接或驱动设备。
        /// </summary>
        public MethodResult<bool> CheckSolutionPreparationReadiness()
        {
            return MethodResult<bool>.Fail("配液流程未就绪：准备阶段GetFingersExecute/DropFingersExecute尚未实现；"
                + "封膜仪缺少开机接口（SealingFilmStart仅为封膜动作，不能替代开机）；"
                + "缺少配液位、封膜位、振荡位之间经确认的转运位置、孔位及耗材类型；"
                + "振荡硬件协议尚未核验，执行代码保持禁用；分液高度和速度目前仅提取，尚未接入设备执行。未执行任何设备动作。");
        }

        /// <summary>
        /// 阶段0准备、1配液、2封膜、3振荡、4完成；缺口补齐前禁止执行任何阶段动作。
        /// </summary>
        public Task<MethodResult<bool>> ExecuteSolutionPreparationAsync(string dispensingCode, float temperature, int speed, int duration, IProgress<int> progress)
        {
            var readiness = CheckSolutionPreparationReadiness();
            progress?.Report(0);
            if (!readiness.IsSuccessful) return Task.FromResult(readiness);

            // 即使预检日后调整，也必须先实现并核验完整编排，不能仅执行移液脚本冒充成功。
            return Task.FromResult(MethodResult<bool>.Fail("完整配液阶段编排尚未接通：准备、配液、转运、封膜及振荡需全部实现并核验后方可执行。"));
        }

        /// <summary>
        /// 启动执行
        /// </summary>
        /// <param name="code">代码</param>
        public void StartExecution(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                ExecutionFinished?.Invoke(false, "执行代码为空");
                return;
            }
            ResetTemporalCompensationCounters();
            MyLogHelper.Script($"开始执行", LoggerTypeEnum.Success);
            MyLogHelper.Script($"*********************************代码首部*********************************", LoggerTypeEnum.Info, false);
            MyLogHelper.Script(code, LoggerTypeEnum.Info, false);
            MyLogHelper.Script($"*********************************代码尾部*********************************", LoggerTypeEnum.Info, false);
            long generation;
            AE.MatX.Model.Models.WorkTableLayoutSnapshot layout;
            lock (executionStateLock)
            {
                lock (AppSession.Instance[0].WorkTableSyncRoot)
                {
                    generation = ++executionGeneration;
                    layout = AppSession.Instance[0].WorkTableLayout;
                    AppSession.Instance[0].SystemStatus = SystemStatus.Runing;
                }
                StartExecutionCallback?.Invoke(AppSession.Instance[0].SystemStatus);
            }
            Task.Run((async () =>
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                var execution = new ExecutionState { Generation = generation };
                currentExecution.Value = execution;
                AppSession.Instance[0].ExecutionWorkTableLayout.Value = layout;
                actionRecoveryRequests.Clear();
                bool success = false;
                string message = "执行未完成";
                try
                {
                    var e = await codeExecutor.ExecuteAsync(code);
                    success = e.IsSuccess && string.IsNullOrEmpty(execution.Error);
                    message = !string.IsNullOrEmpty(execution.Error) ? execution.Error
                        : e.IsSuccess ? "执行结束" : $"执行失败,{e.Errors.ToJson()}";
                    MyLogHelper.Script(message, success ? LoggerTypeEnum.Info : LoggerTypeEnum.Error);
                }
                catch (Exception ex)
                {
                    message = $"执行失败,{ex.Message}";
                    MyLogHelper.Script(message, LoggerTypeEnum.Error);
                }
                finally
                {
                    stopwatch.Stop();
                    lock (executionStateLock)
                    {
                        // 已停止或已开始新任务时，旧任务不能清理变量或覆盖新任务状态。
                        if (generation == executionGeneration)
                        {
                            try
                            {
                                ResetVariable();
                            }
                            catch (Exception ex)
                            {
                                success = false;
                                message += $"；清理变量失败,{ex.Message}";
                            }
                            finally
                            {
                                AppSession.Instance[0].SystemStatus = SystemStatus.Stop;
                                try
                                {
                                    ExecutionOverCallback?.Invoke(AppSession.Instance[0].SystemStatus);
                                }
                                finally
                                {
                                    ExecutionFinished?.Invoke(success, message);
                                }
                            }
                        }
                    }
                    MyLogHelper.Script($"当前步骤运行时间：{stopwatch.Elapsed.TotalSeconds.ToString("0.00")}");
                }
            }));
        }

        /// <summary>
        /// 停止执行
        /// </summary>
        public void StopExecution()
        {
            MyLogHelper.Script("终止执行", LoggerTypeEnum.Success);
            deviceCenter?.CollisionAvoidanceManager.InvalidatePendingMoves();
            lock (executionStateLock)
            {
                ++executionGeneration;
                foreach (var request in actionRecoveryRequests) request.Complete(false);
                actionRecoveryRequests.Clear();
                codeExecutor.StopExecute();
                AppSession.Instance[0].SystemStatus = SystemStatus.Stop;
                StopExecutionCallback?.Invoke(AppSession.Instance[0].SystemStatus);
                ResetVariable();
            }
        }
        /// <summary>
        /// 暂停执行
        /// </summary>
        public void PauseExecution()
        {
            MyLogHelper.Script("暂停执行", LoggerTypeEnum.Success);
            AppSession.Instance[0].SystemStatus = SystemStatus.Pause;
            PauseExecutionCallback?.Invoke(AppSession.Instance[0].SystemStatus);
        }
        /// <summary>
        /// 继续执行
        /// </summary>
        public void ContinueExecution()
        {
            if (AppSession.Instance[0].SystemStatus != SystemStatus.Pause) return;
            lock (executionStateLock)
            {
                if (actionRecoveryRequests.Count > 0)
                {
                    foreach (var request in actionRecoveryRequests.ToArray()) PublishRecovery(request);
                    return;
                }
                MyLogHelper.Script("继续执行", LoggerTypeEnum.Success);
                AppSession.Instance[0].SystemStatus = SystemStatus.Runing;
            }
            ContinueExecutionCallback?.Invoke(AppSession.Instance[0].SystemStatus);
        }

        public MethodResult<bool> TryContinueExecution()
        {
            lock (executionStateLock)
            {
                if (actionRecoveryRequests.Count > 0)
                    return MethodResult<bool>.Fail("存在待人工确认的异常恢复请求，请在恢复窗口确认后继续");
            }
            ContinueExecution();
            return MethodResult<bool>.Success();
        }
        private readonly SemaphoreSlim _moveArmSemaphore = new SemaphoreSlim(1, 1);
        /// <summary>
        /// 保存索引
        /// </summary>
        int i = 0;
        private readonly SemaphoreSlim axisEnableLock = new SemaphoreSlim(1, 1);

        public async Task<MethodResult<bool>> SetGripperAxisEnabled(ArmMoveLocation axis, bool enabled)
        {
            await axisEnableLock.WaitAsync();
            try
            {
                if (axis != ArmMoveLocation.Y && axis != ArmMoveLocation.R && axis != ArmMoveLocation.G)
                {
                    return MethodResult<bool>.Fail("仅支持抓手Y、R、G轴使能切换");
                }
                if (AppSession.Instance[0].IsArmMove)
                {
                    return MethodResult<bool>.Fail("机械臂运动中，不能切换使能");
                }
                if (deviceCenter?.GripperDevice == null)
                {
                    return MethodResult<bool>.Fail("抓手机械臂未初始化");
                }

                return await deviceCenter.CollisionAvoidanceManager.ExecuteBusinessAsync(ArmType.Gripper,
                    () => Task.Run(() =>
                    {
                        deviceCenter.CollisionAvoidanceManager.ThrowIfBusinessInvalid();
                        return deviceCenter.GripperDevice.SetAxisEnabled(axis, enabled);
                    }));
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"抓手{axis}轴使能切换失败: {e.Message}");
            }
            finally
            {
                axisEnableLock.Release();
            }
        }

        /// <summary>
        /// 移动机械臂
        /// </summary>
        /// <param name="armType">机械臂类型</param>
        /// <param name="armMoveLocation">机械臂移动位置</param>
        /// <param name="value">值</param>
        /// <param name="tips">吸头</param>
        public async void MoveArm(ArmType armType, ArmMoveLocation armMoveLocation, float value, HashSet<int> tips = null)
        {
            if (!await _moveArmSemaphore.WaitAsync(0)) return;
            try
            {
                AppSession.Instance[0].IsArmMove = true;
                bool failed = false;
                var outcome = await deviceCenter.CollisionAvoidanceManager.ExecuteBusinessAsync(armType, async () =>
                {
                    await Task.Run(() =>
                    {
                        deviceCenter.CollisionAvoidanceManager.ThrowIfBusinessInvalid();
                        switch (armType)
                        {
                            case ArmType.Gripper:
                                {
                                    switch (armMoveLocation)
                                    {
                                        case ArmMoveLocation.X:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                MethodResult<bool> result = deviceCenter.CollisionAvoidanceManager.CheckCollisionRisk(deviceCenter.LiquidDevice, deviceCenter.GripperDevice, armType, value, deviceCenter.LiquidDevice.XAxis, deviceCenter.GripperDevice.XAxis);
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device($"设备X轴移动失败:{result.Msg}", "Gripper", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Gripper]:设备X轴移动失败{result.Msg}", TipType.Vigilant);
                                                }
                                                break;
                                            }
                                        case ArmMoveLocation.Y:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                MethodResult<bool> result = deviceCenter.GripperDevice.YAxis(value,
                                                   (short)AppSession.Instance[0].CanContext.GripperYSpeed);
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device($"设备Y轴移动失败:{result.Msg}", "Gripper", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Gripper]:设备Y轴移动失败{result.Msg}", TipType.Vigilant);
                                                }

                                                break;
                                            }

                                        case ArmMoveLocation.Z:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                MethodResult<bool> result = deviceCenter.GripperDevice.ZAxis(value,
                                                   (short)AppSession.Instance[0].CanContext.GripperZSpeed);
                                                result = RetractGripperZIfTimeout(result, value, (short)AppSession.Instance[0].CanContext.GripperZSpeed);
                                                if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                                                {
                                                    MyLogHelper.Device($"设备Z轴未到位，已回撤至安全位置，跳过后续步骤:{result.Msg}", "Gripper", LoggerTypeEnum.Warning, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Gripper]:设备Z轴未到位已回撤至安全位置，跳过后续步骤", TipType.Vigilant);
                                                    break;
                                                }
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device($"设备Z轴移动失败:{result.Msg}", "Gripper", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Gripper]:设备Z轴移动失败{result.Msg}", TipType.Vigilant);
                                                }

                                                break;
                                            }

                                        case ArmMoveLocation.R:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                MethodResult<bool> result = deviceCenter.GripperDevice.RAxis(value,
                                                   (short)AppSession.Instance[0].CanContext.GripperRSpeed);
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device($"设备R轴移动失败:{result.Msg}", "Gripper", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Gripper]:设备R轴移动失败{result.Msg}", TipType.Vigilant);
                                                }

                                                break;
                                            }
                                        case ArmMoveLocation.G:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                MethodResult<bool> result = deviceCenter.GripperDevice.GAxis(value,
                                                   (short)AppSession.Instance[0].CanContext.GripperGSpeed);
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device($"设备G轴移动失败:{result.Msg}", "Gripper", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Gripper]:设备G轴移动失败{result.Msg}", TipType.Vigilant);
                                                }

                                                break;
                                            }
                                    }
                                }
                                break;
                            case ArmType.Liquid:
                                {
                                    if (tips == null && armMoveLocation != ArmMoveLocation.X)
                                    {
                                        return;
                                    }

                                    switch (armMoveLocation)
                                    {
                                        case ArmMoveLocation.X:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                MethodResult<bool> result = deviceCenter.CollisionAvoidanceManager.CheckCollisionRisk(deviceCenter.LiquidDevice, deviceCenter.GripperDevice, armType, value, deviceCenter.LiquidDevice.XAxis, deviceCenter.GripperDevice.XAxis);
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device($"设备X轴移动失败:{result.Msg}", "Liquid", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Liquid]:设备X轴移动失败{result.Msg}", TipType.Vigilant);
                                                }

                                                break;
                                            }
                                        case ArmMoveLocation.Y:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                HashSet<int> tipIndexList = new();
                                                foreach (var tip in tips)
                                                {
                                                    if (AppSession.Instance[0].CanContext.LiquidCanIdY.Count > tip)
                                                    {
                                                        tipIndexList.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[tip]);
                                                    }
                                                }

                                                MethodResult<bool> result = deviceCenter.LiquidDevice.YTogAxis(tipIndexList, value,
                                                   (short)AppSession.Instance[0].CanContext.LiquidYSpeed);
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device($"设备Y轴移动失败:{result.Msg}", "Liquid", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Liquid]:设备Y轴移动失败{result.Msg}", TipType.Vigilant);
                                                }

                                                break;
                                            }

                                        case ArmMoveLocation.Z:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                HashSet<int> tipIndexList = new();
                                                foreach (var tip in tips)
                                                {
                                                    if (AppSession.Instance[0].CanContext.LiquidCanIdZ.Count > tip)
                                                    {
                                                        tipIndexList.Add(AppSession.Instance[0].CanContext.LiquidCanIdZ[tip]);
                                                    }
                                                }
                                                short zSpeed = (short)AppSession.Instance[0].CanContext.LiquidZSpeed;
                                                /* 先填充tipIndexList再判断通道数量选择同步或分组Z移动 */
                                                MethodResult<bool> result = tipIndexList.Count == 8
                                                    ? deviceCenter.LiquidDevice.ZTogAxis(tipIndexList, value, zSpeed)
                                                    : deviceCenter.LiquidDevice.ZAxis(tipIndexList, value, zSpeed);
                                                result = RetractLiquidZIfTimeout(result, tipIndexList, value, zSpeed);
                                                if (result.Code == MotionErrorCodes.RetractedToSafeHeight)
                                                {
                                                    MyLogHelper.Device($"设备Z轴未到位，已回撤至安全高度，跳过后续步骤:{result.Msg}", "Liquid", LoggerTypeEnum.Warning, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Liquid]:设备Z轴未到位已回撤至安全高度，跳过后续步骤", TipType.Vigilant);
                                                    break;
                                                }
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device( $"设备Z轴移动失败:{result.Msg}", "Liquid", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Liquid]:设备Z轴移动失败{result.Msg}", TipType.Vigilant);

                                                }


                                                break;
                                            }
                                        case ArmMoveLocation.G:
                                            {
                                                AppSession.Instance[0].IsArmMove = true;
                                                HashSet<int> tipIndexList = new();
                                                foreach (var tip in tips)
                                                {
                                                    if (AppSession.Instance[0].CanContext.LiquidCanIdG.Count > tip)
                                                    {
                                                        tipIndexList.Add(AppSession.Instance[0].CanContext.LiquidCanIdG[tip]);
                                                    }
                                                }

                                                MethodResult<bool> result = deviceCenter.LiquidDevice.GAxis(tipIndexList, value,
                                                   (short)AppSession.Instance[0].CanContext.LiquidGSpeed);
                                                if (!result.IsSuccessful)
                                                {
                                                    failed = true;
                                                    MyLogHelper.Device($"设备G轴移动失败:{result.Msg}", "Liquid", LoggerTypeEnum.Error, false);
                                                    DelegateCenter.AddLog?.Invoke(LogType.System, $"[Liquid]:设备G轴移动失败{result.Msg}", TipType.Vigilant);
                                                }

                                                break;
                                            }
                                    }
                                }
                                break;
                        }
                    });
                    return failed ? MethodResult<bool>.Fail("手动运动失败，请确认设备状态并重新初始化") : MethodResult<bool>.Success();
                });
                if (!outcome.IsSuccessful)
                    MyLogHelper.Script(outcome.Msg, LoggerTypeEnum.Error);
            }
            catch (Exception exception)
            {
                MyLogHelper.Script($"手动运动异常：{exception.Message}", LoggerTypeEnum.Error);
            }
            finally
            {
                AppSession.Instance[0].IsArmMove = false;
                _moveArmSemaphore.Release();
            }
        }
        /// <summary>
        /// 保存脚本
        /// </summary>
        /// <param name="id">标识</param>
        /// <param name="scriptName">脚本名称</param>
        /// <param name="scriptType">脚本类型</param>
        /// <param name="content">内容</param>
        public MethodResult<ScriptEntity> SaveScript(string id, string scriptName, ScriptType scriptType, ScriptSaveInfo content)
        {
            int.TryParse(id, out int scriptId);
            ScriptEntity script = ScriptManage.GetScript(scriptId);
            if (script is null)
            {
                return ScriptManage.AddScriptData(scriptName, scriptType, content.ToJson());
            }
            else
            {
                script.ScriptContent = content.ToJson();
                MethodResult<bool> result = ScriptManage.UpdateScriptData(script);
                if (!result.IsSuccessful)
                {
                    return MethodResult<ScriptEntity>.Fail(result.Msg);
                }
                return MethodResult<ScriptEntity>.Success(script);
            }
        }

        /// <summary>
        /// 保存作为脚本
        /// </summary>
        /// <param name="scriptName">脚本名称</param>
        /// <param name="scriptType">脚本类型</param>
        /// <param name="content">内容</param>
        public MethodResult<ScriptEntity> SaveAsScript(string scriptName, ScriptType scriptType, ScriptSaveInfo content)
        {
            return ScriptManage.AddScriptData(scriptName, scriptType, content.ToJson());
        }

        /// <summary>
        /// 导入脚本
        /// </summary>
        /// <param name="path">路径</param>
        public MethodResult<ScriptSaveInfo> ImportScript(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    return MethodResult<ScriptSaveInfo>.Fail("脚本导入路径为空");
                }

                if (!File.Exists(path))
                {
                    return MethodResult<ScriptSaveInfo>.Fail($"脚本文件不存在: {path}");
                }
                string content = File.ReadAllText(path);
                ScriptSaveInfo scriptSaveInfo = content.JsonToObject<ScriptSaveInfo>();
                return MethodResult<ScriptSaveInfo>.Success(scriptSaveInfo);
            }
            catch (Exception ex)
            {
                return MethodResult<ScriptSaveInfo>.Fail($"导入脚本文件失败: {ex}");
            }
        }

        /// <summary>
        /// 导出脚本
        /// </summary>
        /// <param name="path">路径</param>
        /// <param name="content">内容</param>
        public MethodResult<bool> ExportScript(string path, ScriptSaveInfo content)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    return MethodResult<bool>.Fail("脚本导出路径为空");
                }
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                File.WriteAllText(path, content.ToJson());
                return MethodResult<bool>.Success();
            }
            catch (Exception ex)
            {
                MyLogHelper.Script($"导出脚本文件失败: {ex}", LoggerTypeEnum.Error);
                return MethodResult<bool>.Fail($"导出脚本文件失败: {ex}");
            }
        }
        /// <summary>
        /// 位置显示
        /// </summary>
        /// <param name="armType">机械臂类型</param>
        /// <param name="callback">回调</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        /// <param name="tipIndex">吸头索引</param>
        public void LocationShow(ArmType armType, Action<ArmLocationModel> callback, CancellationToken cancellationToken, int tipIndex = 0)
        {
            Task.Run(async () =>
           {
               while (!cancellationToken.IsCancellationRequested)
               {
                   if (deviceCenter == null)
                   {
                       await Task.Delay(100).ConfigureAwait(false);
                       continue;
                   }
                   if (AppSession.Instance[0].IsArmMove)
                   {
                       Thread.Sleep(10);
                       continue;
                   }
                   try
                   {
                       ArmLocationModel armLocation = new ArmLocationModel();
                       switch (armType)
                       {
                           case ArmType.Gripper:
                               {
                                   MethodResult<float> result = deviceCenter.GripperDevice.GetXAxis();

                                   if (!result.IsSuccessful)
                                   {
                                       LocationShowErrorLog($"获取X轴位置失败:{result.Msg}", "Gripper");
                                   }
                                   else
                                   {
                                       armLocation.X = result.Data;
                                   }

                                   result = deviceCenter.GripperDevice.GetYAxis();
                                   if (!result.IsSuccessful)
                                   {
                                       LocationShowErrorLog($"获取Y轴位置失败:{result.Msg}", "Gripper");
                                   }
                                   else
                                   {
                                       armLocation.Y = result.Data;
                                   }

                                   result = deviceCenter.GripperDevice.GetZAxis();
                                   if (!result.IsSuccessful)
                                   {
                                       LocationShowErrorLog($"获取Z轴位置失败:{result.Msg}", "Gripper");
                                   }
                                   else
                                   {
                                       armLocation.Z = result.Data;
                                   }

                                   result = deviceCenter.GripperDevice.GetRAxis();
                                   if (!result.IsSuccessful)
                                   {
                                       LocationShowErrorLog($"获取R轴位置失败:{result.Msg}", "Gripper");
                                   }
                                   else
                                   {
                                       armLocation.R = result.Data;
                                   }

                                   result = deviceCenter.GripperDevice.GetGAxis();
                                   if (!result.IsSuccessful)
                                   {
                                       LocationShowErrorLog($"获取G轴位置失败:{result.Msg}", "Gripper");
                                   }
                                   else
                                   {
                                       armLocation.G = result.Data;
                                   }
                               }
                               break;
                           case ArmType.Liquid:
                               {
                                   MethodResult<float> result = deviceCenter.LiquidDevice.GetXAxis();
                                   if (!result.IsSuccessful)
                                   {
                                       LocationShowErrorLog($"获取X轴位置失败:{result.Msg}", "Liquid");
                                   }
                                   else
                                   {
                                       armLocation.X = result.Data;
                                   }

                                   if (AppSession.Instance[0].CanContext.LiquidCanIdY.Count > tipIndex + 1)
                                   {
                                       MethodResult<Dictionary<int, float>> yAxis =
                                           deviceCenter.LiquidDevice.GetYAxis(AppSession.Instance[0].CanContext
                                               .LiquidCanIdY[tipIndex]);
                                       if (!yAxis.IsSuccessful)
                                       {
                                           LocationShowErrorLog($"获取Y轴位置失败:{result.Msg}", "Liquid");
                                       }
                                       else
                                       {
                                           armLocation.Y =
                                               yAxis.Data[AppSession.Instance[0].CanContext.LiquidCanIdY[tipIndex]];
                                       }
                                   }

                                   if (AppSession.Instance[0].CanContext.LiquidCanIdZ.Count > tipIndex + 1)
                                   {
                                       MethodResult<Dictionary<int, float>> zAxis =
                                           deviceCenter.LiquidDevice.GetZAxis(AppSession.Instance[0].CanContext
                                               .LiquidCanIdZ[tipIndex]);
                                       if (!zAxis.IsSuccessful)
                                       {
                                           LocationShowErrorLog($"获取Z轴位置失败:{result.Msg}", "Liquid");
                                       }
                                       else
                                       {
                                           armLocation.Z =
                                               zAxis.Data[AppSession.Instance[0].CanContext.LiquidCanIdZ[tipIndex]];
                                       }
                                   }

                                   if (AppSession.Instance[0].CanContext.LiquidCanIdG.Count > tipIndex + 1)
                                   {
                                       MethodResult<Dictionary<int, float>> gAxis =
                                           deviceCenter.LiquidDevice.GetGAxis(AppSession.Instance[0].CanContext
                                               .LiquidCanIdG[tipIndex]);
                                       if (!gAxis.IsSuccessful)
                                       {
                                           LocationShowErrorLog($"获取G轴位置失败:{result.Msg}", "Liquid");
                                       }
                                       else
                                       {
                                           armLocation.G =
                                               gAxis.Data[AppSession.Instance[0].CanContext.LiquidCanIdG[tipIndex]];
                                       }
                                   }

                                   break;
                               }
                       }

                       callback?.Invoke(armLocation);
                   }
                   catch (Exception e)
                   {
                       MyLogHelper.Error(e.ToString());
                   }
                   finally
                   {
                       try
                       {
                           await Task.Delay(1000, cancellationToken);
                       }
                       catch
                       {

                       }
                   }
               }
           }, cancellationToken);
        }

        /// <summary>
        /// 获取系统状态
        /// </summary>
        public SystemStatus GetSystemStatus()
        {
            return AppSession.Instance[0].SystemStatus;
        }

        /// <summary>
        /// 初始化设备
        /// </summary>
        public async Task<MethodResult<bool>> InitDevice()
        {
            var initializationResult = await MainInitializeAsync().ConfigureAwait(false);
            if (!initializationResult.IsSuccessful)
            {
                return initializationResult;
            }
            var result = await deviceCenter.LiquidService.InitDeviceExecute();
            if (!result.IsSuccessful)
            {
                return MethodResult<bool>.Fail(result.Msg);
            }
            return MethodResult<bool>.Success();
        }

        /*****************************************************************************
        ///类名称:    GripperOperationScope
        ///功能描述:  封装夹爪操作作用域的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装夹爪操作作用域的数据及相关操作
        /// </summary>
        private sealed class GripperOperationScope : IDisposable
        {
            /// <summary>
            /// 保存信号量
            /// </summary>
            private readonly SemaphoreSlim semaphore;
            /// <summary>
            /// 保存已释放
            /// </summary>
            private bool disposed;

            /// <summary>
            /// 初始化夹爪操作作用域的新实例
            /// </summary>
            /// <param name="semaphore">信号量</param>
            public GripperOperationScope(SemaphoreSlim semaphore)
            {
                this.semaphore = semaphore;
            }

            /// <summary>
            /// 释放对象占用的资源
            /// </summary>
            public void Dispose()
            {
                if (disposed)
                {
                    return;
                }

                disposed = true;
                semaphore.Release();
            }
        }
        #endregion
    }
}