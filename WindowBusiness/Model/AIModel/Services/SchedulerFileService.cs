using System.Linq;
using System.Text;
using System.Diagnostics;
using System.ComponentModel;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace WindowBusiness.Model.AIModel.Services
{
    /*****************************************************************************
    ///类名称:    SchedulerFileService
    ///功能描述:  提供调度器文件服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供调度器文件服务的业务服务
    /// </summary>
    public class SchedulerFileService : ISchedulerFileService
    {
        /*****************************************************************************
        ///类名称:    FilePaths
        ///功能描述:  封装文件路径的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装文件路径的数据及相关操作
        /// </summary>
        private static class FilePaths
        {
            /// <summary>
            /// 保存调度器目录
            /// </summary>
            public static readonly string SchedulerDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MatX-Scheduler");
            /// <summary>
            /// 保存参数脚本语言
            /// </summary>
            public static readonly string ParametersLua = SchedulerDirectory + @"\process_parameters.lua";
            /// <summary>
            /// 保存调度器执行
            /// </summary>
            public static readonly string SchedulerExe = SchedulerDirectory + @"\MatX-Scheduler.exe";
            /// <summary>
            /// 保存调度输出
            /// </summary>
            public static readonly string SchedulingOutput = SchedulerDirectory + @"\outputs\Scheduling_String.gen";
        }

        /// <summary>
        /// 保存调度器超时时间
        /// </summary>
        private static readonly TimeSpan SchedulerTimeout = TimeSpan.FromMinutes(5);
        /// <summary>
        /// 保存移液完成计划
        /// </summary>
        private IReadOnlyList<PipsCompletionPlan> _pipsCompletionPlans = Array.Empty<PipsCompletionPlan>();

        /// <summary>
        /// 处理流程调度器异步
        /// </summary>
        /// <param name="parameters">参数</param>
        public async Task<SchedulerProcessResult> ProcessSchedulerAsync(SchedulerParameterModel parameters)
        {
            if (!ValidateFileExists(FilePaths.ParametersLua))
            {
                return CreateFailedResult("参数文件不存在");
            }

            if (!ValidateFileExists(FilePaths.SchedulerExe))
            {
                return CreateFailedResult("调度器程序不存在");
            }

            try
            {
                TryClearSchedulingOutput();
                TryUpdateLuaParameters(parameters);
                return await TryStartSchedulerAsync();
            }
            catch (Exception ex)
            {
                return CreateFailedResult($"处理调度文件时发生错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 解析调度输出
        /// </summary>
        public SchedulingModel ParseSchedulingOutput()
        {
            if (!ValidateFileExists(FilePaths.SchedulingOutput))
            {
                return null;
            }

            try
            {
                string schedulerPath = File.ReadAllText(FilePaths.SchedulingOutput);
                return ParseSchedulingModel(schedulerPath);
            }
            catch (IOException)
            {
            }
            catch (Exception)
            {
            }

            return null;
        }

        /// <summary>
        /// 应用脚本语言参数
        /// </summary>
        /// <param name="luaContent">脚本语言内容</param>
        /// <param name="parameters">参数</param>
        internal string ApplyLuaParameters(string luaContent, SchedulerParameterModel parameters)
        {
            var modifiedContent = luaContent;
            modifiedContent = ReplaceSectionValue(modifiedContent, "device_configure_parameters", "num_of_glass", parameters.num_of_glass);
            modifiedContent = ReplaceSectionValue(modifiedContent, "device_configure_parameters", "carrier_level", parameters.carrier_level);
            modifiedContent = ReplaceSectionValue(modifiedContent, "device_configure_parameters", "tip_style_ul", parameters.tip_style_ul);
            modifiedContent = ReplaceSectionValue(modifiedContent, "device_configure_parameters", "liquid_zone", parameters.liquid_zone);
            modifiedContent = ReplaceMatrixValue(modifiedContent, "device_configure_parameters", "ind_liquid_volume", parameters.ind_liquid_volume);
            modifiedContent = ReplaceMatrixValue(modifiedContent, "device_configure_parameters", "ind_liquid_volume_II", parameters.ind_liquid_volume_II);

            modifiedContent = ReplaceSectionValue(modifiedContent, "bool_assignments", "anneal_bool", parameters.anneal_bool ? "true" : "false");
            modifiedContent = ReplaceSectionValue(modifiedContent, "bool_assignments", "anneal_twice", parameters.anneal_twice ? "true" : "false");
            modifiedContent = ReplaceSectionValue(modifiedContent, "bool_assignments", "antisolvent", parameters.antisolvent ? "true" : "false");
            modifiedContent = ReplaceSectionValue(modifiedContent, "bool_assignments", "dynamic_coating_bool", parameters.dynamic_coating_bool ? "true" : "false");
            modifiedContent = ReplaceSectionValue(modifiedContent, "bool_assignments", "VCD_bool", parameters.VCD_bool ? "true" : "false");
            modifiedContent = ReplaceMatrixValue(modifiedContent, "process_temporal_parameters", "ind_wait_time", parameters.ind_wait_time);
            modifiedContent = ReplaceMatrixValue(modifiedContent, "process_temporal_parameters", "ind_coat_time", parameters.ind_coat_time);
            modifiedContent = ReplaceMatrixValue(modifiedContent, "process_temporal_parameters", "ind_VCD_time", parameters.ind_VCD_time);
            modifiedContent = ReplaceMatrixValue(modifiedContent, "process_temporal_parameters", "ind_anneal_time", parameters.ind_anneal_time);
            modifiedContent = ReplaceMatrixValue(modifiedContent, "process_temporal_parameters", "ind_anneal_time_II", parameters.ind_anneal_time_II);

            modifiedContent = ReplaceMatrixValue(modifiedContent, "process_temporal_parameters", "ind_antisolvent_at_coat_time", parameters.ind_antisolvent_at_coat_time);

            if (!string.IsNullOrWhiteSpace(parameters.tip_style_ul_II))
            {
                modifiedContent = ReplaceSectionValue(modifiedContent, "device_configure_parameters", "tip_style_ul_II", parameters.tip_style_ul_II);
            }

            if (!string.IsNullOrWhiteSpace(parameters.liquid_zone_II))
            {
                modifiedContent = ReplaceSectionValue(modifiedContent, "device_configure_parameters", "liquid_zone_II", parameters.liquid_zone_II);
            }

            return modifiedContent;
        }

        /// <summary>
        /// 解析调度模型
        /// </summary>
        /// <param name="content">内容</param>
        internal SchedulingModel ParseSchedulingModel(string content)
        {
            var model = new SchedulingModel
            {
                Alphabet = new List<string>(),
                Transitions = new List<StateTransition>(),
                InitialState = 1,
                MarkedState = 1
            };

            int transitionIndex = 0;
            int lineIndex = 0;
            var lines = content.Split('\n');
            model.PipsCompletionPlans = BuildPipsCompletionPlans(lines);
            _pipsCompletionPlans = model.PipsCompletionPlans;
            model.WftTranPlans = BuildWftTranPlans(lines);
            model.VcdTransPlans = BuildVcdTransPlans(lines);
            model.CoatAnnealTimerPlans = BuildCoatAnnealTimerPlans(lines);
            bool inAlphabetSection = false;
            bool inTransRelSection = false;

            for (int a = lineIndex; a < lines.Length; a++)
            {
                a = lineIndex;
                var line = lines[a];
                var trimmedLine = line.Trim();

                if (TryParseInitialState(trimmedLine, out var initialState))
                {
                    model.InitialState = initialState;
                }

                if (trimmedLine == "<Alphabet>")
                {
                    inAlphabetSection = true;
                    lineIndex++;
                    continue;
                }
                else if (trimmedLine == "</Alphabet>")
                {
                    inAlphabetSection = false;
                    lineIndex++;
                    continue;
                }
                else if (trimmedLine == "<TransRel>")
                {
                    inTransRelSection = true;
                    lineIndex++;
                    continue;
                }
                else if (trimmedLine == "</TransRel>")
                {
                    inTransRelSection = false;
                    lineIndex++;
                    continue;
                }

                if (inAlphabetSection && !string.IsNullOrWhiteSpace(trimmedLine))
                {
                    var events = trimmedLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    model.Alphabet.AddRange(events);
                }
                else if (inTransRelSection && !string.IsNullOrWhiteSpace(trimmedLine))
                {
                    ProcessTransitionLine(lines, ref lineIndex, ref transitionIndex, model);
                }
                lineIndex++;
            }

            NormalizeCoatWaitBeforePipAsp(model, lines);
            BindWftTranPlanTransitionStates(lines, model.WftTranPlans, model.Transitions);
            BindVcdTransPlanTransitionStates(lines, model.VcdTransPlans, model.Transitions);
            BindCoatAnnealTimerPlanTransitionStates(lines, model.CoatAnnealTimerPlans, model.Transitions);
            model.MarkedState = transitionIndex + 1;
            return model;
        }

        /// <summary>
        /// 归一化涂膜等待之前移液吸液
        /// </summary>
        /// <param name="model">模型</param>
        /// <param name="lines">行</param>
        private static void NormalizeCoatWaitBeforePipAsp(SchedulingModel model, string[] lines)
        {
            var actualWaitsByCoatEvent = BuildActualCoatWaitsBeforePipAsp(lines);
            var normalizedEvents = new List<string>();
            for (var index = 0; index < model.Transitions.Count; index++)
            {
                var eventName = model.Transitions[index].Event;
                normalizedEvents.Add(eventName);

                if (!IsCoatStartEvent(eventName) || !TryDequeueActualCoatWait(actualWaitsByCoatEvent, eventName, out var actualWaitTime))
                {
                    continue;
                }

                var cursor = index + 1;
                while (cursor < model.Transitions.Count)
                {
                    var nextEvent = model.Transitions[cursor].Event;
                    if (nextEvent.Contains("Time_1_second")
                        || IsWaitTimeEvent(nextEvent)
                        || IsTransferFromAnnealFnEvent(nextEvent))
                    {
                        cursor++;
                        continue;
                    }

                    break;
                }

                if (actualWaitTime > 0
                    && cursor < model.Transitions.Count
                    && IsAspStartEvent(model.Transitions[cursor].Event))
                {
                    normalizedEvents.Add($"WaitTime_{actualWaitTime}");
                    index = cursor - 1;
                }
            }

            model.Transitions.Clear();
            var transitionIndex = 0;
            foreach (var eventName in normalizedEvents)
            {
                AddTransition(model, ref transitionIndex, eventName);
            }
        }

        /// <summary>
        /// 构建实际涂膜等待之前移液吸液
        /// </summary>
        /// <param name="lines">行</param>
        private static Dictionary<string, Queue<int>> BuildActualCoatWaitsBeforePipAsp(string[] lines)
        {
            var waitsByCoatEvent = new Dictionary<string, Queue<int>>(StringComparer.OrdinalIgnoreCase);
            for (var index = 0; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName)
                    || !IsCoatStartEvent(eventName)
                    || !TryGetActualCoatWaitBeforePipAsp(lines, index, out var waitTime))
                {
                    continue;
                }

                if (!waitsByCoatEvent.TryGetValue(eventName, out var waits))
                {
                    waits = new Queue<int>();
                    waitsByCoatEvent[eventName] = waits;
                }

                waits.Enqueue(waitTime);
            }

            return waitsByCoatEvent;
        }

        /// <summary>
        /// 尝试获取实际涂膜等待之前移液吸液
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="coatLineIndex">涂膜行索引</param>
        /// <param name="waitTime">等待时间</param>
        private static bool TryGetActualCoatWaitBeforePipAsp(string[] lines, int coatLineIndex, out int waitTime)
        {
            waitTime = 0;
            for (var index = coatLineIndex + 1; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName))
                {
                    continue;
                }

                if (eventName.Contains("Time_1_second"))
                {
                    waitTime++;
                    continue;
                }

                if (IsTransferFromAnnealFnEvent(eventName))
                {
                    continue;
                }

                return waitTime > 0 && IsAspStartEvent(eventName);
            }

            return false;
        }

        /// <summary>
        /// 尝试出队实际涂膜等待
        /// </summary>
        /// <param name="waitsByCoatEvent">等待按涂膜事件</param>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="waitTime">等待时间</param>
        private static bool TryDequeueActualCoatWait(Dictionary<string, Queue<int>> waitsByCoatEvent, string eventName, out int waitTime)
        {
            waitTime = 0;
            if (!waitsByCoatEvent.TryGetValue(eventName, out var waits) || waits.Count == 0)
            {
                return false;
            }

            waitTime = waits.Dequeue();
            return true;
        }

        /// <summary>
        /// 判断是否等待时间事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsWaitTimeEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^WaitTime_\d+$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 验证文件是否存在
        /// </summary>
        /// <param name="filePath">文件路径</param>
        private static bool ValidateFileExists(string filePath)
        {
            return File.Exists(filePath);
        }

        /// <summary>
        /// 尝试更新脚本语言参数
        /// </summary>
        /// <param name="parameters">参数</param>
        private void TryUpdateLuaParameters(SchedulerParameterModel parameters)
        {
            string luaContent = File.ReadAllText(FilePaths.ParametersLua);
            string modifiedContent = ApplyLuaParameters(luaContent, parameters);
            File.WriteAllText(FilePaths.ParametersLua, modifiedContent, Encoding.UTF8);
        }

        /// <summary>
        /// 尝试清空调度输出
        /// </summary>
        private void TryClearSchedulingOutput()
        {
            if (File.Exists(FilePaths.SchedulingOutput))
            {
                File.Delete(FilePaths.SchedulingOutput);
            }
        }

        /// <summary>
        /// 尝试启动调度器异步
        /// </summary>
        private async Task<SchedulerProcessResult> TryStartSchedulerAsync()
        {
            DateTime startedAt = DateTime.UtcNow;

            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = FilePaths.SchedulerExe,
                    UseShellExecute = false,
                    WorkingDirectory = Path.GetDirectoryName(FilePaths.SchedulerExe),
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process == null)
                {
                    return CreateFailedResult("无法启动调度器进程");
                }

                Task<string> stdoutTask = process.StandardOutput.ReadToEndAsync();
                Task<string> stderrTask = process.StandardError.ReadToEndAsync();
                Task waitForExitTask = process.WaitForExitAsync();
                Task finishedTask = await Task.WhenAny(waitForExitTask, Task.Delay(SchedulerTimeout));

                if (finishedTask != waitForExitTask)
                {
                    try
                    {
                        process.Kill(true);
                    }
                    catch
                    {
                    }

                    return CreateFailedResult("调度器执行超时");
                }

                string stdout = await stdoutTask;
                string stderr = await stderrTask;
                bool outputUpdated = File.Exists(FilePaths.SchedulingOutput) && File.GetLastWriteTimeUtc(FilePaths.SchedulingOutput) >= startedAt;
                bool success = process.ExitCode == 0 && outputUpdated;

                return new SchedulerProcessResult
                {
                    IsSuccess = success,
                    ExitCode = process.ExitCode,
                    OutputUpdated = outputUpdated,
                    StandardOutput = stdout,
                    StandardError = stderr,
                    ErrorMessage = success
                        ? string.Empty
                        : outputUpdated
                            ? $"调度器执行失败，退出码: {process.ExitCode}"
                            : "调度器未生成新的输出文件"
                };
            }
            catch (Win32Exception ex)
            {
                return CreateFailedResult($"启动调度器失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 替换区段值
        /// </summary>
        /// <param name="content">内容</param>
        /// <param name="sectionName">区段名称</param>
        /// <param name="key">加密密钥</param>
        /// <param name="value">值</param>
        private static string ReplaceSectionValue(string content, string sectionName, string key, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return content;
            }

            var (sectionOpenBraceIndex, sectionCloseBraceIndex) = GetLuaSectionRange(content, sectionName);
            string section = content.Substring(sectionOpenBraceIndex + 1, sectionCloseBraceIndex - sectionOpenBraceIndex - 1);
            string pattern = $@"(^\s*{Regex.Escape(key)}\s*=\s*)(-?\d+(\.\d+)?|true|false|""[^""]*"")";
            var match = Regex.Match(section, pattern, RegexOptions.Multiline);
            if (!match.Success)
            {
                throw new InvalidOperationException($"Lua参数缺失或格式错误: {sectionName}.{key}");
            }

            int valueIndex = sectionOpenBraceIndex + 1 + match.Groups[2].Index;
            return content.Substring(0, valueIndex) + value + content.Substring(valueIndex + match.Groups[2].Length);
        }

        /// <summary>
        /// 替换矩阵值
        /// </summary>
        /// <param name="content">内容</param>
        /// <param name="sectionName">区段名称</param>
        /// <param name="key">加密密钥</param>
        /// <param name="matrix">矩阵</param>
        private static string ReplaceMatrixValue(string content, string sectionName, string key, List<List<int>> matrix)
        {
            if (matrix == null || matrix.Count == 0)
            {
                return content;
            }

            var (sectionOpenBraceIndex, sectionCloseBraceIndex) = GetLuaSectionRange(content, sectionName);
            string section = content.Substring(sectionOpenBraceIndex + 1, sectionCloseBraceIndex - sectionOpenBraceIndex - 1);
            var match = Regex.Match(section, $@"^\s*{Regex.Escape(key)}\s*=\s*\{{", RegexOptions.Multiline);
            if (!match.Success)
            {
                throw new InvalidOperationException($"Lua参数缺失或格式错误: {sectionName}.{key}");
            }

            int matrixOpenBraceIndex = sectionOpenBraceIndex + 1 + match.Index + match.Length - 1;

            int matrixCloseBraceIndex = FindMatchingBrace(content, matrixOpenBraceIndex);
            if (matrixCloseBraceIndex < 0 || matrixCloseBraceIndex >= sectionCloseBraceIndex)
            {
                throw new InvalidOperationException($"Lua矩阵格式错误: {sectionName}.{key}");
            }

            string formattedMatrix = FormatLuaMatrix(matrix);
            return content.Substring(0, matrixOpenBraceIndex)
                + formattedMatrix
                + content.Substring(matrixCloseBraceIndex + 1);
        }

        /// <summary>
        /// 获取脚本语言区段范围
        /// </summary>
        /// <param name="content">内容</param>
        /// <param name="sectionName">区段名称</param>
        private static (int OpenBraceIndex, int CloseBraceIndex) GetLuaSectionRange(string content, string sectionName)
        {
            var match = Regex.Match(content, $@"^\s*{Regex.Escape(sectionName)}\s*=\s*\{{", RegexOptions.Multiline);
            if (!match.Success)
            {
                throw new InvalidOperationException($"Lua参数区段不存在: {sectionName}");
            }

            int openBraceIndex = match.Index + match.Length - 1;
            int closeBraceIndex = FindMatchingBrace(content, openBraceIndex);
            if (closeBraceIndex < 0)
            {
                throw new InvalidOperationException($"Lua参数区段格式错误: {sectionName}");
            }

            return (openBraceIndex, closeBraceIndex);
        }

        /// <summary>
        /// 格式脚本语言矩阵
        /// </summary>
        /// <param name="matrix">矩阵</param>
        private static string FormatLuaMatrix(List<List<int>> matrix)
        {
            var builder = new StringBuilder();
            builder.AppendLine("{");

            for (int i = 0; i < matrix.Count; i++)
            {
                string row = string.Join(", ", matrix[i]);
                string suffix = i == matrix.Count - 1 ? string.Empty : ",";
                builder.Append("            { ");
                builder.Append(row);
                builder.Append(" }");
                builder.Append(suffix);
                builder.AppendLine();
            }

            builder.Append("        }");
            return builder.ToString();
        }

        /// <summary>
        /// 查找匹配大括号
        /// </summary>
        /// <param name="content">内容</param>
        /// <param name="openBraceIndex">打开大括号索引</param>
        private static int FindMatchingBrace(string content, int openBraceIndex)
        {
            int depth = 0;

            for (int i = openBraceIndex; i < content.Length; i++)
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
                        return i;
                    }
                }
            }

            return -1;
        }

        /// <summary>
        /// 尝试解析初始状态
        /// </summary>
        /// <param name="trimmedLine">已裁剪行</param>
        /// <param name="initialState">初始状态</param>
        private static bool TryParseInitialState(string trimmedLine, out int initialState)
        {
            var match = Regex.Match(trimmedLine, @"Init/Marked:\s*(\d+)\s*/\s*(\d+)");
            if (match.Success && int.TryParse(match.Groups[1].Value, out initialState))
            {
                return true;
            }

            initialState = 1;
            return false;
        }

        /// <summary>
        /// 创建失败结果
        /// </summary>
        /// <param name="errorMessage">错误消息</param>
        private static SchedulerProcessResult CreateFailedResult(string errorMessage)
        {
            return new SchedulerProcessResult
            {
                IsSuccess = false,
                ErrorMessage = errorMessage
            };
        }

        /// <summary>
        /// 构建移液完成计划
        /// </summary>
        /// <param name="lines">行</param>
        private static List<PipsCompletionPlan> BuildPipsCompletionPlans(string[] lines)
        {
            var plans = new List<PipsCompletionPlan>();
            var pendingPipsStarts = new Queue<(int State, string Event)>();

            foreach (var line in lines)
            {
                if (!TryGetEventName(line, out var eventName) || !TryGetCurrentState(line, out var currentState))
                {
                    continue;
                }

                if (IsPipsStartEvent(eventName))
                {
                    pendingPipsStarts.Enqueue((currentState, eventName));
                    continue;
                }

                if (!IsPipsCompletionEvent(eventName) || pendingPipsStarts.Count == 0)
                {
                    continue;
                }

                var pipsStart = pendingPipsStarts.Dequeue();
                plans.Add(new PipsCompletionPlan
                {
                    PipsStartOriginalState = pipsStart.State,
                    PipsStartEvent = pipsStart.Event,
                    CompletionOriginalState = currentState,
                    CompletionEvent = eventName
                });
            }

            return plans;
        }

        /// <summary>
        /// 构建退火等待转运计划
        /// </summary>
        /// <param name="lines">行</param>
        private List<WftTranPlan> BuildWftTranPlans(string[] lines)
        {
            var plans = new List<WftTranPlan>();
            var consumedTransfers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int index = 0; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var anchorEvent))
                {
                    continue;
                }

                if (IsCoatStartEvent(anchorEvent)
                    && TryCreateCoatWftTranPlan(lines, index, anchorEvent, consumedTransfers, out var coatPlan))
                {
                    plans.Add(coatPlan);
                    consumedTransfers.Add(coatPlan.TransferEvent);
                    continue;
                }

                if (!IsWftTranAnchorEvent(anchorEvent))
                {
                    continue;
                }

                if (!TryFindOuterScopeFnIndex(lines, index, anchorEvent, out var anchorFnIndex))
                {
                    continue;
                }

                if (!TryFindAnnealFnForWftTranAnchor(lines, index, anchorFnIndex, out var annealFnEvent, out var annealFnOriginalState))
                {
                    continue;
                }

                var anchorOriginalState = TryGetCurrentState(lines[index], out var parsedAnchorState) ? parsedAnchorState : 0;
                TryCreateWftTranPlan(lines, anchorOriginalState, anchorEvent, annealFnEvent, annealFnOriginalState, consumedTransfers, out var plan);

                if (plan != null)
                {
                    plans.Add(plan);
                    consumedTransfers.Add(plan.TransferEvent);
                }
            }

            return plans;
        }

        /// <summary>
        /// 尝试创建涂膜退火等待转运计划
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="coatIndex">涂膜索引</param>
        /// <param name="coatEvent">涂膜事件</param>
        /// <param name="consumedTransfers">已处理转运</param>
        /// <param name="plan">计划</param>
        private bool TryCreateCoatWftTranPlan(string[] lines, int coatIndex, string coatEvent, HashSet<string> consumedTransfers, out WftTranPlan plan)
        {
            plan = null;
            var coatFnIndex = TryFindMatchingFnIndex(lines, coatIndex, coatEvent, out var matchedCoatFnIndex)
                ? matchedCoatFnIndex
                : FindOpenCoatWftTranScopeEndIndex(lines, coatIndex + 1);

            if (coatFnIndex <= coatIndex
                || !TryFindAnnealFnInsideScope(lines, coatIndex + 1, coatFnIndex, out var annealFnEvent, out var annealFnOriginalState)
                || !TryGetCurrentState(lines[coatIndex], out var coatOriginalState)
                || !TryCreateWftTranPlan(lines, coatOriginalState, coatEvent, annealFnEvent, annealFnOriginalState, consumedTransfers, out var createdPlan)
                || !TryFindLineIndexByOriginalState(lines, createdPlan.TransferOriginalState, out var transferIndex)
                || !TryFindPipAspAfterTransferInsideScope(lines, transferIndex + 1, coatFnIndex, out var pipAspEvent, out var pipAspOriginalState))
            {
                return false;
            }

            createdPlan.StartsAfterCoatStart = true;
            createdPlan.FirstPipAspEvent = pipAspEvent;
            createdPlan.FirstPipAspOriginalState = pipAspOriginalState;
            plan = createdPlan;
            return true;
        }

        /// <summary>
        /// 查找打开涂膜退火等待转运作用域结束索引
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        private static int FindOpenCoatWftTranScopeEndIndex(string[] lines, int startIndex)
        {
            for (int index = startIndex; index < lines.Length; index++)
            {
                if (TryGetEventName(lines[index], out var eventName)
                    && Regex.IsMatch(eventName, @"^Drop_.*_fn$", RegexOptions.IgnoreCase))
                {
                    return index;
                }
            }

            return lines.Length;
        }

        /// <summary>
        /// 尝试查找移液吸液之后转运内部作用域
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="pipAspEvent">移液吸液事件</param>
        /// <param name="pipAspOriginalState">移液吸液原始状态</param>
        private static bool TryFindPipAspAfterTransferInsideScope(string[] lines, int startIndex, int endIndex, out string pipAspEvent, out int pipAspOriginalState)
        {
            for (int index = startIndex; index < endIndex; index++)
            {
                if (TryGetEventName(lines[index], out var eventName) && IsAspStartEvent(eventName))
                {
                    pipAspEvent = eventName;
                    pipAspOriginalState = TryGetCurrentState(lines[index], out var currentState) ? currentState : 0;
                    return true;
                }
            }

            pipAspEvent = string.Empty;
            pipAspOriginalState = 0;
            return false;
        }

        /// <summary>
        /// 构建涂膜退火计时器计划
        /// </summary>
        /// <param name="lines">行</param>
        private static List<CoatAnnealTimerPlan> BuildCoatAnnealTimerPlans(string[] lines)
        {
            var plans = new List<CoatAnnealTimerPlan>();

            for (int coatFnIndex = 0; coatFnIndex < lines.Length; coatFnIndex++)
            {
                if (!TryGetEventName(lines[coatFnIndex], out var coatFnEvent)
                    || !Regex.IsMatch(coatFnEvent, @"^Coat_\d+_fn$", RegexOptions.IgnoreCase)
                    || !TryFindVcdToAnnealTransferFnInZeroTimeWindow(lines, coatFnIndex + 1, out var transferFnIndex, out var transferFnEvent, out var annealDestination)
                    || !TryFindAnnealTimerInZeroTimeWindow(lines, transferFnIndex + 1, annealDestination, out var annealTimerEvent, out var annealTimerOriginalState))
                {
                    continue;
                }

                plans.Add(new CoatAnnealTimerPlan
                {
                    CoatFnOriginalState = TryGetCurrentState(lines[coatFnIndex], out var coatFnOriginalState) ? coatFnOriginalState : 0,
                    TransferFnOriginalState = TryGetCurrentState(lines[transferFnIndex], out var transferFnOriginalState) ? transferFnOriginalState : 0,
                    AnnealTimerOriginalState = annealTimerOriginalState,
                    CoatFnEvent = coatFnEvent,
                    TransferFnEvent = transferFnEvent,
                    AnnealTimerEvent = annealTimerEvent
                });
            }

            return plans;
        }

        /// <summary>
        /// 尝试查找真空干燥目标退火转运完成阶段内部零点时间窗口
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="transferFnIndex">转运完成阶段索引</param>
        /// <param name="transferFnEvent">转运完成阶段的事件名称</param>
        /// <param name="annealDestination">退火目标</param>
        private static bool TryFindVcdToAnnealTransferFnInZeroTimeWindow(string[] lines, int startIndex, out int transferFnIndex, out string transferFnEvent, out string annealDestination)
        {
            for (int index = startIndex; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName))
                {
                    continue;
                }

                var match = Regex.Match(eventName, @"^Transfer_Glass_from_VCD_.*_to_(Anneal_Z_\d+_L_\d+_P_\d+)_fn$", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    transferFnIndex = index;
                    transferFnEvent = eventName;
                    annealDestination = match.Groups[1].Value;
                    return true;
                }

                if (!IsCoatAnnealTimerZeroTimeEvent(eventName))
                {
                    break;
                }
            }

            transferFnIndex = -1;
            transferFnEvent = string.Empty;
            annealDestination = string.Empty;
            return false;
        }

        /// <summary>
        /// 尝试查找退火计时器内部零点时间窗口
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="annealDestination">退火目标</param>
        /// <param name="annealTimerEvent">退火计时器事件</param>
        /// <param name="annealTimerOriginalState">退火计时器原始状态</param>
        private static bool TryFindAnnealTimerInZeroTimeWindow(string[] lines, int startIndex, string annealDestination, out string annealTimerEvent, out int annealTimerOriginalState)
        {
            var expectedAnnealTimerEvent = $"Anneal_in_{annealDestination}";
            for (int index = startIndex; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName))
                {
                    continue;
                }

                if (string.Equals(eventName, expectedAnnealTimerEvent, StringComparison.OrdinalIgnoreCase))
                {
                    annealTimerEvent = eventName;
                    annealTimerOriginalState = TryGetCurrentState(lines[index], out var currentState) ? currentState : 0;
                    return true;
                }

                if (!IsCoatAnnealTimerZeroTimeEvent(eventName))
                {
                    break;
                }
            }

            annealTimerEvent = string.Empty;
            annealTimerOriginalState = 0;
            return false;
        }

        /// <summary>
        /// 判断是否涂膜退火计时器零点时间事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsCoatAnnealTimerZeroTimeEvent(string eventName)
        {
            return eventName.EndsWith("_fn", StringComparison.OrdinalIgnoreCase)
                && !Regex.IsMatch(eventName, @"^Coat_\d+_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 构建真空干燥转运计划
        /// </summary>
        /// <param name="lines">行</param>
        private List<VcdTransPlan> BuildVcdTransPlans(string[] lines)
        {
            var plans = new List<VcdTransPlan>();
            var consumedTransferStates = new HashSet<int>();

            for (int index = 0; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var anchorEvent) || !IsVcdTransAnchorEvent(anchorEvent))
                {
                    continue;
                }

                if (!TryFindOuterScopeFnIndex(lines, index, anchorEvent, out var anchorFnIndex))
                {
                    continue;
                }

                var anchorOriginalState = TryGetCurrentState(lines[index], out var parsedAnchorState) ? parsedAnchorState : 0;
                if (TryCreateVcdTransPlan(lines, anchorOriginalState, anchorEvent, index + 1, anchorFnIndex, consumedTransferStates, out var plan))
                {
                    plans.Add(plan);
                    consumedTransferStates.Add(plan.TransferOriginalState);
                }
            }

            return plans;
        }

        /// <summary>
        /// 尝试创建真空干燥转运计划
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="anchorOriginalState">锚点原始状态</param>
        /// <param name="anchorEvent">锚点事件</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="consumedTransferStates">已处理转运状态</param>
        /// <param name="plan">计划</param>
        private static bool TryCreateVcdTransPlan(string[] lines, int anchorOriginalState, string anchorEvent, int startIndex, int endIndex, HashSet<int> consumedTransferStates, out VcdTransPlan? plan)
        {
            plan = null;

            for (int index = startIndex; index < endIndex; index++)
            {
                if (!TryGetEventName(lines[index], out var vcdFnEvent) || !IsVcdFnEvent(vcdFnEvent))
                {
                    continue;
                }

                if (!TryFindTransferFromVcdInZeroTimeWindow(lines, index + 1, consumedTransferStates, out var transferEvent, out var transferOriginalState))
                {
                    continue;
                }

                var transferFnEvent = transferEvent + "_fn";
                if (!TryFindEventAfter(lines, index + 1, transferFnEvent, out var transferFnOriginalState))
                {
                    continue;
                }

                plan = new VcdTransPlan
                {
                    AnchorOriginalState = anchorOriginalState,
                    VcdFnOriginalState = TryGetCurrentState(lines[index], out var vcdFnOriginalState) ? vcdFnOriginalState : 0,
                    TransferOriginalState = transferOriginalState,
                    TransferFnOriginalState = transferFnOriginalState,
                    AnchorEvent = anchorEvent,
                    VcdFnEvent = vcdFnEvent,
                    TransferEvent = transferEvent,
                    TransferFnEvent = transferFnEvent
                };
                return true;
            }

            return false;
        }

        /// <summary>
        /// 尝试查找转运来源真空干燥内部零点时间窗口
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="consumedTransferStates">已处理转运状态</param>
        /// <param name="transferEvent">转运事件</param>
        /// <param name="transferOriginalState">转运原始状态</param>
        private static bool TryFindTransferFromVcdInZeroTimeWindow(string[] lines, int startIndex, HashSet<int> consumedTransferStates, out string transferEvent, out int transferOriginalState)
        {
            for (int index = startIndex; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName))
                {
                    continue;
                }

                if (IsTransferFromVcdStartEvent(eventName))
                {
                    transferOriginalState = TryGetCurrentState(lines[index], out var currentState) ? currentState : 0;
                    if (consumedTransferStates.Contains(transferOriginalState))
                    {
                        break;
                    }

                    transferEvent = eventName;
                    return true;
                }

                if (eventName.Contains("Time_1_second") || Regex.IsMatch(eventName, @"^WaitTime_\d+$", RegexOptions.IgnoreCase) || !IsVcdTransZeroTimeEvent(eventName))
                {
                    break;
                }
            }

            transferEvent = string.Empty;
            transferOriginalState = 0;
            return false;
        }

        /// <summary>
        /// 尝试查找转运来源退火内部零点时间窗口
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="allowedAnchorIndex">允许锚点索引</param>
        /// <param name="annealSource">退火来源</param>
        /// <param name="consumedTransfers">已处理转运</param>
        /// <param name="transferEvent">转运事件</param>
        /// <param name="transferOriginalState">转运原始状态</param>
        /// <param name="transferIndex">转运索引</param>
        private static bool TryFindTransferFromAnnealInZeroTimeWindow(string[] lines, int startIndex, int allowedAnchorIndex, string annealSource, HashSet<string> consumedTransfers, out string transferEvent, out int transferOriginalState, out int transferIndex)
        {
            for (int index = startIndex; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName))
                {
                    continue;
                }

                if (IsMatchingAnnealTransferStart(eventName, annealSource))
                {
                    if (consumedTransfers.Contains(eventName))
                    {
                        break;
                    }

                    transferEvent = eventName;
                    transferOriginalState = TryGetCurrentState(lines[index], out var currentState) ? currentState : 0;
                    transferIndex = index;
                    return true;
                }

                if (index == allowedAnchorIndex && IsWftTranAnchorEvent(eventName))
                {
                    continue;
                }

                if (eventName.Contains("Time_1_second") || Regex.IsMatch(eventName, @"^WaitTime_\d+$", RegexOptions.IgnoreCase) || !IsWftTranZeroTimeEvent(eventName))
                {
                    break;
                }
            }

            transferEvent = string.Empty;
            transferOriginalState = 0;
            transferIndex = -1;
            return false;
        }

        /// <summary>
        /// 尝试创建退火等待转运计划
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="anchorOriginalState">锚点原始状态</param>
        /// <param name="anchorEvent">锚点事件</param>
        /// <param name="annealFnEvent">退火完成阶段事件</param>
        /// <param name="annealFnOriginalState">退火完成阶段原始状态</param>
        /// <param name="consumedTransfers">已处理转运</param>
        /// <param name="plan">计划</param>
        private bool TryCreateWftTranPlan(string[] lines, int anchorOriginalState, string anchorEvent, string annealFnEvent, int annealFnOriginalState, HashSet<string> consumedTransfers, out WftTranPlan? plan)
        {
            plan = null;
            var annealSource = GetAnnealSourceFromFn(annealFnEvent);
            if (string.IsNullOrEmpty(annealSource)
                || !TryFindLineIndexByOriginalState(lines, annealFnOriginalState, out var annealFnIndex)
                || !TryFindLineIndexByOriginalState(lines, anchorOriginalState, out var anchorIndex)
                || !TryFindTransferFromAnnealInZeroTimeWindow(lines, annealFnIndex + 1, anchorIndex, annealSource, consumedTransfers, out var transferEvent, out var transferOriginalState, out var transferIndex))
            {
                return false;
            }

            var transferFnEvent = transferEvent + "_fn";
            if (!TryFindEventAfter(lines, transferIndex + 1, transferFnEvent, out var transferFnOriginalState))
            {
                return false;
            }

            plan = new WftTranPlan
            {
                AnchorOriginalState = anchorOriginalState,
                AnnealFnOriginalState = annealFnOriginalState,
                TransferOriginalState = transferOriginalState,
                TransferFnOriginalState = transferFnOriginalState,
                AnchorEvent = anchorEvent,
                AnnealFnEvent = annealFnEvent,
                TransferEvent = transferEvent,
                TransferFnEvent = transferFnEvent
            };
            return true;
        }

        /// <summary>
        /// 尝试查找退火完成阶段用于退火等待转运锚点
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="anchorIndex">锚点索引</param>
        /// <param name="anchorFnIndex">锚点完成阶段索引</param>
        /// <param name="annealFnEvent">退火完成阶段事件</param>
        /// <param name="annealFnOriginalState">退火完成阶段原始状态</param>
        private static bool TryFindAnnealFnForWftTranAnchor(string[] lines, int anchorIndex, int anchorFnIndex, out string annealFnEvent, out int annealFnOriginalState)
        {
            return TryFindAnnealFnInsideScope(lines, anchorIndex + 1, anchorFnIndex, out annealFnEvent, out annealFnOriginalState)
                || TryFindAnnealFnBeforeAnchorInZeroTimeWindow(lines, anchorIndex, out annealFnEvent, out annealFnOriginalState);
        }

        /// <summary>
        /// 尝试查找退火完成阶段内部作用域
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="annealFnEvent">退火完成阶段事件</param>
        /// <param name="annealFnOriginalState">退火完成阶段原始状态</param>
        private static bool TryFindAnnealFnInsideScope(string[] lines, int startIndex, int endIndex, out string annealFnEvent, out int annealFnOriginalState)
        {
            for (int index = startIndex; index < endIndex; index++)
            {
                if (TryGetEventName(lines[index], out var eventName) && IsAnnealWaitFnEvent(eventName))
                {
                    annealFnEvent = eventName;
                    annealFnOriginalState = TryGetCurrentState(lines[index], out var currentState) ? currentState : 0;
                    return true;
                }
            }

            annealFnEvent = string.Empty;
            annealFnOriginalState = 0;
            return false;
        }

        /// <summary>
        /// 尝试查找退火完成阶段之前锚点内部零点时间窗口
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="anchorIndex">锚点索引</param>
        /// <param name="annealFnEvent">退火完成阶段事件</param>
        /// <param name="annealFnOriginalState">退火完成阶段原始状态</param>
        private static bool TryFindAnnealFnBeforeAnchorInZeroTimeWindow(string[] lines, int anchorIndex, out string annealFnEvent, out int annealFnOriginalState)
        {
            for (int index = anchorIndex - 1; index >= 0; index--)
            {
                if (!TryGetEventName(lines[index], out var eventName))
                {
                    continue;
                }

                if (IsAnnealWaitFnEvent(eventName))
                {
                    annealFnEvent = eventName;
                    annealFnOriginalState = TryGetCurrentState(lines[index], out var currentState) ? currentState : 0;
                    return true;
                }

                if (eventName.Contains("Time_1_second")
                    || Regex.IsMatch(eventName, @"^WaitTime_\d+$", RegexOptions.IgnoreCase)
                    || !IsWftTranAnchorBeforeZeroTimeEvent(eventName))
                {
                    break;
                }
            }

            annealFnEvent = string.Empty;
            annealFnOriginalState = 0;
            return false;
        }

        /// <summary>
        /// 查找下一项有效事件索引
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        private static int FindNextEffectiveEventIndex(string[] lines, int startIndex)
        {
            for (int index = startIndex; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName) || eventName.Contains("Time_1_second"))
                {
                    continue;
                }

                return index;
            }

            return -1;
        }

        /// <summary>
        /// 获取退火来源来源完成阶段
        /// </summary>
        /// <param name="annealFnEvent">退火完成阶段事件</param>
        private static string GetAnnealSourceFromFn(string annealFnEvent)
        {
            var match = Regex.Match(annealFnEvent, @"^Anneal_in_(Anneal_Z_\d+_L_\d+_P_\d+)_fn$", RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value : string.Empty;
        }

        /// <summary>
        /// 判断是否匹配退火转运启动
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="annealSource">退火来源</param>
        private static bool IsMatchingAnnealTransferStart(string eventName, string annealSource)
        {
            return Regex.IsMatch(eventName, $@"^Transfer_Glass_from_{Regex.Escape(annealSource)}_to_.*(?<!_fn)$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 尝试查找事件之后
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="targetEvent">目标事件</param>
        /// <param name="originalState">原始状态</param>
        private static bool TryFindEventAfter(string[] lines, int startIndex, string targetEvent, out int originalState)
        {
            for (int index = startIndex; index < lines.Length; index++)
            {
                if (TryGetEventName(lines[index], out var eventName) && string.Equals(eventName, targetEvent, StringComparison.OrdinalIgnoreCase))
                {
                    originalState = TryGetCurrentState(lines[index], out var currentState) ? currentState : 0;
                    return true;
                }
            }

            originalState = 0;
            return false;
        }

        /// <summary>
        /// 绑定退火等待转运计划状态转换状态
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="plans">计划</param>
        /// <param name="transitions">状态转换</param>
        private static void BindWftTranPlanTransitionStates(string[] lines, List<WftTranPlan> plans, List<StateTransition> transitions)
        {
            foreach (var plan in plans)
            {
                plan.AnchorTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.AnchorOriginalState, plan.AnchorEvent);
                plan.AnnealFnTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.AnnealFnOriginalState, plan.AnnealFnEvent);
                plan.TransferTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.TransferOriginalState, plan.TransferEvent);
                plan.TransferFnTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.TransferFnOriginalState, plan.TransferFnEvent);
            }
        }

        /// <summary>
        /// 绑定真空干燥转运计划状态转换状态
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="plans">计划</param>
        /// <param name="transitions">状态转换</param>
        private static void BindVcdTransPlanTransitionStates(string[] lines, List<VcdTransPlan> plans, List<StateTransition> transitions)
        {
            foreach (var plan in plans)
            {
                plan.AnchorTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.AnchorOriginalState, plan.AnchorEvent);
                plan.VcdFnTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.VcdFnOriginalState, plan.VcdFnEvent);
                plan.TransferTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.TransferOriginalState, plan.TransferEvent);
                plan.TransferFnTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.TransferFnOriginalState, plan.TransferFnEvent);
            }
        }

        /// <summary>
        /// 绑定涂膜退火计时器计划状态转换状态
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="plans">计划</param>
        /// <param name="transitions">状态转换</param>
        private static void BindCoatAnnealTimerPlanTransitionStates(string[] lines, List<CoatAnnealTimerPlan> plans, List<StateTransition> transitions)
        {
            foreach (var plan in plans)
            {
                plan.CoatFnTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.CoatFnOriginalState, plan.CoatFnEvent);
                plan.TransferFnTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.TransferFnOriginalState, plan.TransferFnEvent);
                plan.AnnealTimerTransitionState = ResolveTransitionStateByOriginalOccurrence(lines, transitions, plan.AnnealTimerOriginalState, plan.AnnealTimerEvent);
            }
        }

        /// <summary>
        /// 解析状态转换状态按原始出现次数
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="transitions">状态转换</param>
        /// <param name="originalState">原始状态</param>
        /// <param name="eventName">待执行的事件名称</param>
        private static int ResolveTransitionStateByOriginalOccurrence(string[] lines, List<StateTransition> transitions, int originalState, string eventName)
        {
            if (originalState <= 0 || string.IsNullOrWhiteSpace(eventName))
            {
                return 0;
            }

            int originalOccurrence = 0;
            foreach (var line in lines)
            {
                if (!TryGetEventName(line, out var lineEventName)
                    || !string.Equals(lineEventName, eventName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                originalOccurrence++;
                if (TryGetCurrentState(line, out var currentState) && currentState == originalState)
                {
                    break;
                }
            }

            if (originalOccurrence <= 0)
            {
                return 0;
            }

            int transitionOccurrence = 0;
            foreach (var transition in transitions)
            {
                if (!string.Equals(transition.Event, eventName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                transitionOccurrence++;
                if (transitionOccurrence == originalOccurrence)
                {
                    return transition.CurrentState;
                }
            }

            return 0;
        }

        /// <summary>
        /// 判断是否退火等待转运锚点事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsWftTranAnchorEvent(string eventName)
        {
            return IsAspStartEvent(eventName)
                || IsDispStartEvent(eventName)
                || Regex.IsMatch(eventName, @"^AirPurge_\d+$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Drop_tips$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否真空干燥转运锚点事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsVcdTransAnchorEvent(string eventName)
        {
            return IsAspStartEvent(eventName)
                || IsDispStartEvent(eventName)
                || Regex.IsMatch(eventName, @"^AirPurge_\d+$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Drop_tips$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否真空干燥完成阶段事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsVcdFnEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^VCD_\d+_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否转运来源真空干燥启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsTransferFromVcdStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Transfer_Glass_from_VCD_.*(?<!_fn)$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否真空干燥转运零点时间事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsVcdTransZeroTimeEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^AirPurge_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Liquid_Asp_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Pip_.*(Asp|Disp).*(?<!_fn)$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Pip_.*(Asp|Disp).*_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Coat_\d+$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Coat_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^VCD_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Drop_tips(_fn)?$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Transfer_Glass_.*_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否退火等待转运零点时间事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsWftTranZeroTimeEvent(string eventName)
        {
            return IsVcdTransZeroTimeEvent(eventName)
                || IsAnnealWaitFnEvent(eventName)
                || Regex.IsMatch(eventName, @"^Transfer_Glass_.*_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否退火等待转运锚点之前零点时间事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsWftTranAnchorBeforeZeroTimeEvent(string eventName)
        {
            return IsAnnealWaitFnEvent(eventName)
                || Regex.IsMatch(eventName, @"^Transfer_Glass_.*_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^AirPurge_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Liquid_Asp_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Pip_.*(Asp|Disp).*_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Coat_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^VCD_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Get_tips(_II)?_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^Drop_tips_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否吸液启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsAspStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Pip_.*Asp.*(?<!_fn)$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否分液启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsDispStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Pip_.*Disp.*(?<!_fn)$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 处理流程状态转换行
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        private void ProcessTransitionLine(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model)
        {
            var trimmedLine = lines[lineIndex].Trim();
            var parts = trimmedLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3 ||
                !int.TryParse(parts[0], out _) ||
                !int.TryParse(parts[^1], out _))
            {
                return;
            }

            string eventName = string.Join(" ", parts[1..^1]);

            if (IsWftTranTransferFnEventAtLine(model.WftTranPlans, lines, lineIndex, eventName))
            {
                return;
            }

            if (IsCoatStartEvent(eventName))
            {
                ProcessCoatEvent(lines, ref lineIndex, ref transitionIndex, model, eventName);
                return;
            }

            if (TryProcessAnnealStartEvent(lines, ref lineIndex, ref transitionIndex, model, eventName))
            {
                return;
            }

            if (TryProcessAirPurgeEvent(lines, ref lineIndex, ref transitionIndex, model, eventName))
            {
                return;
            }
            else if (Regex.IsMatch(eventName, @"^Transfer_.*(?<!fn)$"))
            {
                ProcessTransferEvent(lines, ref lineIndex, ref transitionIndex, model, eventName);
            }
            else if (eventName == "Drop_tips")
            {
                ProcessDropTipsEvent(lines, ref lineIndex, ref transitionIndex, model, eventName);
            }
            else if (Regex.IsMatch(eventName, @"^(Coat|VCD)_\d+$"))
            {
                ProcessCoatEvent(lines, ref lineIndex, ref transitionIndex, model, eventName);
            }
            else if (ShouldKeepEvent(eventName) || ShouldKeepNestedAsyncFnEvent(lines, lineIndex, eventName))
            {
                AddTransition(model, ref transitionIndex, eventName);
            }
        }

        /// <summary>
        /// 尝试处理流程退火启动事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool TryProcessAnnealStartEvent(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model, string eventName)
        {
            if (!IsAnnealTimerStartEvent(eventName))
            {
                return false;
            }

            AddTransition(model, ref transitionIndex, eventName);

            int timeCount = 0;
            for (int index = lineIndex + 1; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var nextEventName))
                {
                    continue;
                }

                if (nextEventName.Contains("Time_1_second"))
                {
                    timeCount++;
                    continue;
                }

                if (timeCount > 0 && IsTransferStartEvent(nextEventName))
                {
                    AddTransition(model, ref transitionIndex, $"WaitTime_{timeCount}");
                    lineIndex = index - 1;
                }

                break;
            }

            return true;
        }

        /// <summary>
        /// 尝试处理流程气体吹扫事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="eventName">待执行的事件名称</param>
        private bool TryProcessAirPurgeEvent(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model, string eventName)
        {
            if (!Regex.IsMatch(eventName, @"^AirPurge_\d+$", RegexOptions.IgnoreCase)
                || !TryFindMatchingFnIndex(lines, lineIndex, eventName, out var matchingFnIndex))
            {
                return false;
            }

            var effectiveEvents = new List<string>();

            for (int index = lineIndex + 1; index < matchingFnIndex; index++)
            {
                if (!TryGetEventName(lines[index], out var innerEventName)
                    || innerEventName.Contains("Time_1_second"))
                {
                    continue;
                }

                if (ShouldKeepEvent(innerEventName) || ShouldKeepNestedAsyncFnEvent(lines, index, innerEventName))
                {
                    effectiveEvents.Add(innerEventName);
                }
            }

            if (!effectiveEvents.Any(IsAnnealWaitFnEvent))
            {
                return false;
            }

            AddTransition(model, ref transitionIndex, eventName);

            foreach (var effectiveEvent in effectiveEvents)
            {
                AddTransition(model, ref transitionIndex, effectiveEvent);
            }

            AddTransition(model, ref transitionIndex, eventName + "_fn");
            lineIndex = matchingFnIndex;
            return true;
        }

        /// <summary>
        /// 处理流程转运事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="eventName">待执行的事件名称</param>
        private void ProcessTransferEvent(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model, string eventName)
        {
            int matchingFnIndex = FindMatchingFnIndex(lines, lineIndex, eventName);
            var carryInCompletionIndices = FindCarryInPipsCompletionIndices(lines, lineIndex, matchingFnIndex);

            foreach (var completionIndex in carryInCompletionIndices.OrderBy(x => x))
            {
                if (TryGetEventName(lines[completionIndex], out var completionEvent))
                {
                    AddTransition(model, ref transitionIndex, completionEvent);
                }
            }

            AddTransition(model, ref transitionIndex, eventName);
            AddPairedInnerEvents(lines, lineIndex + 1, matchingFnIndex, ref transitionIndex, model, carryInCompletionIndices);

            if (ShouldAppendNestedAsyncWaitEvent(lines, lineIndex, eventName))
            {
                AddTransition(model, ref transitionIndex, eventName + "_fn");
            }

            lineIndex = matchingFnIndex;
        }

        /// <summary>
        /// 查找搬运内部移液完成索引
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="transferStartIndex">转运启动索引</param>
        /// <param name="transferFnIndex">转运完成阶段索引</param>
        private HashSet<int> FindCarryInPipsCompletionIndices(string[] lines, int transferStartIndex, int transferFnIndex)
        {
            var result = new HashSet<int>();
            for (int index = transferStartIndex + 1; index < transferFnIndex; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName)
                    || !IsPipsCompletionEvent(eventName)
                    || !TryGetPipsCompletionPlanByFnLine(lines, index, out var plan)
                    || !TryFindLineIndexByOriginalState(lines, plan.PipsStartOriginalState, out var pipsStartIndex)
                    || pipsStartIndex >= transferStartIndex
                    || !IsPipsStartInsideCompletedPriorTransfer(lines, pipsStartIndex, transferStartIndex))
                {
                    continue;
                }

                result.Add(index);
            }

            return result;
        }

        /// <summary>
        /// 判断是否移液启动内部已完成先前转运
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="pipsStartIndex">移液启动索引</param>
        /// <param name="currentTransferStartIndex">当前转运启动索引</param>
        private static bool IsPipsStartInsideCompletedPriorTransfer(string[] lines, int pipsStartIndex, int currentTransferStartIndex)
        {
            for (int index = pipsStartIndex - 1; index >= 0; index--)
            {
                if (!TryGetEventName(lines[index], out var eventName)
                    || !Regex.IsMatch(eventName, @"^Transfer_.*(?<!_fn)$", RegexOptions.IgnoreCase))
                {
                    continue;
                }

                if (TryFindMatchingFnIndex(lines, index, eventName, out var transferFnIndex)
                    && transferFnIndex > pipsStartIndex
                    && transferFnIndex < currentTransferStartIndex)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 处理流程释放吸头事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="eventName">待执行的事件名称</param>
        private void ProcessDropTipsEvent(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model, string eventName)
        {
            ProcessPairedEvent(lines, ref lineIndex, ref transitionIndex, model, eventName);
        }

        /// <summary>
        /// 处理流程成对事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="appendMatchingFnEvent">追加匹配完成阶段事件</param>
        private void ProcessPairedEvent(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model, string eventName, bool appendMatchingFnEvent = false)
        {
            AddTransition(model, ref transitionIndex, eventName);

            int matchingFnIndex = FindMatchingFnIndex(lines, lineIndex, eventName);
            AddPairedInnerEvents(lines, lineIndex + 1, matchingFnIndex, ref transitionIndex, model);

            if (appendMatchingFnEvent)
            {
                AddTransition(model, ref transitionIndex, eventName + "_fn");
            }

            lineIndex = matchingFnIndex;
        }

        /// <summary>
        /// 查找匹配完成阶段索引
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        private static int FindMatchingFnIndex(string[] lines, int startIndex, string eventName)
        {
            string matchingFnEventName = eventName + "_fn";

            for (int index = startIndex + 1; index < lines.Length; index++)
            {
                if (TryGetEventName(lines[index], out var innerEventName) && innerEventName == matchingFnEventName)
                {
                    return index;
                }
            }

            throw new InvalidDataException($"未找到与 {eventName} 对应的结束事件 {matchingFnEventName}");
        }

        /// <summary>
        /// 添加成对内部事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="excludedIndices">排除索引</param>
        private void AddPairedInnerEvents(string[] lines, int startIndex, int endIndex, ref int transitionIndex, SchedulingModel model, HashSet<int>? excludedIndices = null)
        {
            var timeEvents = new List<string>();
            var effectiveEvents = new List<string>();
            var deferredScopeCompletionEvents = new List<string>();

            for (int index = startIndex; index < endIndex; index++)
            {
                if (excludedIndices?.Contains(index) == true || !TryGetEventName(lines[index], out var innerEventName))
                {
                    continue;
                }

                if (innerEventName.Contains("Time_1_second"))
                {
                    timeEvents.Add(innerEventName);
                    continue;
                }

                if (IsWftTranTransferFnEventAtLine(model.WftTranPlans, lines, index, innerEventName))
                {
                    continue;
                }

                if (IsCoatOrVcdFnEvent(innerEventName))
                {
                    deferredScopeCompletionEvents.Add(innerEventName);
                    continue;
                }

                if (ShouldKeepEvent(innerEventName) || ShouldKeepNestedAsyncFnEvent(lines, index, innerEventName))
                {
                    effectiveEvents.Add(innerEventName);
                }
            }

            var eventsToAdd = effectiveEvents.Count > 0 ? new List<string>(effectiveEvents) : new List<string>(timeEvents);
            eventsToAdd.AddRange(deferredScopeCompletionEvents);

            foreach (var eventName in eventsToAdd)
            {
                transitionIndex++;
                model.Transitions.Add(new StateTransition
                {
                    CurrentState = transitionIndex,
                    Event = eventName,
                    NextState = transitionIndex + 1
                });
            }
        }

        /// <summary>
        /// 判断是否涂膜或真空干燥完成阶段事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsCoatOrVcdFnEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Coat_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^VCD_\d+_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否退火等待完成阶段事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsAnnealWaitFnEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否退火计时器启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsAnnealTimerStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否转运启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsTransferStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Transfer_(Glass|Carrier)_.*(?<!_fn)$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否移液启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsPipsStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Pips_.*Get.*tips$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否移液完成事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsPipsCompletionEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Get_tips(_II)?_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 尝试获取移液完成计划按完成阶段行
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="fnLineIndex">完成阶段行索引</param>
        /// <param name="plan">计划</param>
        private bool TryGetPipsCompletionPlanByFnLine(string[] lines, int fnLineIndex, out PipsCompletionPlan plan)
        {
            plan = null;
            if (!TryGetEventName(lines[fnLineIndex], out var eventName)
                || !TryGetCurrentState(lines[fnLineIndex], out var currentState))
            {
                return false;
            }

            plan = _pipsCompletionPlans.FirstOrDefault(x => x.CompletionOriginalState == currentState
                && string.Equals(x.CompletionEvent, eventName, StringComparison.OrdinalIgnoreCase));
            return plan != null;
        }

        /// <summary>
        /// 尝试查找行索引按原始状态
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="originalState">原始状态</param>
        /// <param name="lineIndex">行索引</param>
        private static bool TryFindLineIndexByOriginalState(string[] lines, int originalState, out int lineIndex)
        {
            for (int index = 0; index < lines.Length; index++)
            {
                if (TryGetCurrentState(lines[index], out var currentState) && currentState == originalState)
                {
                    lineIndex = index;
                    return true;
                }
            }

            lineIndex = -1;
            return false;
        }

        /// <summary>
        /// 尝试获取事件名称
        /// </summary>
        /// <param name="line">行</param>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool TryGetEventName(string line, out string eventName)
        {
            var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3 || !int.TryParse(parts[0], out _) || !int.TryParse(parts[^1], out _))
            {
                eventName = string.Empty;
                return false;
            }

            eventName = string.Join(" ", parts[1..^1]);
            return true;
        }

        /// <summary>
        /// 尝试获取当前状态
        /// </summary>
        /// <param name="line">行</param>
        /// <param name="currentState">当前状态</param>
        private static bool TryGetCurrentState(string line, out int currentState)
        {
            var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3 && int.TryParse(parts[0], out currentState))
            {
                return true;
            }

            currentState = 0;
            return false;
        }

        /// <summary>
        /// 添加状态转换
        /// </summary>
        /// <param name="model">模型</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        private static void AddTransition(SchedulingModel model, ref int transitionIndex, string eventName)
        {
            transitionIndex++;
            model.Transitions.Add(new StateTransition
            {
                CurrentState = transitionIndex,
                Event = eventName,
                NextState = transitionIndex + 1
            });
        }

        /// <summary>
        /// 是否需要保持事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool ShouldKeepEvent(string eventName)
        {
            return !eventName.Contains("fn")
                || Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+_fn$")
                || Regex.IsMatch(eventName, @"^Coat_\d+_fn$")
                || Regex.IsMatch(eventName, @"^VCD_\d+_fn$")
                || Regex.IsMatch(eventName, @"^Film_fn$");
        }

        /// <summary>
        /// 是否需要追加嵌套异步等待事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="eventLineIndex">事件行索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        private bool ShouldAppendNestedAsyncWaitEvent(string[] lines, int eventLineIndex, string eventName)
        {
            if (!IsAsyncEventWithWait(eventName))
            {
                return false;
            }

            for (int index = eventLineIndex - 1; index >= 0; index--)
            {
                if (!TryGetEventName(lines[index], out var outerEventName) || !IsPotentialOuterEventStart(outerEventName))
                {
                    continue;
                }

                if (!TryFindOuterScopeFnIndex(lines, index, outerEventName, out var outerFnIndex) || outerFnIndex <= eventLineIndex)
                {
                    continue;
                }

                if (!IsCoatVcdAnnealScope(outerEventName))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 是否需要保持嵌套异步完成阶段事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="fnLineIndex">完成阶段行索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        private bool ShouldKeepNestedAsyncFnEvent(string[] lines, int fnLineIndex, string eventName)
        {
            if (!TryGetAsyncWaitTypeByFnEvent(eventName, out var asyncType))
            {
                return false;
            }

            if (IsPipsCompletionEvent(eventName))
            {
                if (!TryGetPipsCompletionPlanByFnLine(lines, fnLineIndex, out var plan)
                    || !TryFindLineIndexByOriginalState(lines, plan.PipsStartOriginalState, out var pipsStartIndex))
                {
                    return false;
                }

                return ShouldAppendNestedAsyncWaitEvent(lines, pipsStartIndex, plan.PipsStartEvent)
                    || IsNestedInsideTransferScope(lines, pipsStartIndex);
            }

            if (!TryFindMatchingAsyncStartIndex(lines, fnLineIndex, asyncType, eventName, out var startIndex, out var startEventName))
            {
                return false;
            }

            return ShouldAppendNestedAsyncWaitEvent(lines, startIndex, startEventName)
                || IsNestedInsideTransferScope(lines, startIndex);
        }

        /// <summary>
        /// 判断是否嵌套内部转运作用域
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="eventLineIndex">事件行索引</param>
        private static bool IsNestedInsideTransferScope(string[] lines, int eventLineIndex)
        {
            for (int index = eventLineIndex - 1; index >= 0; index--)
            {
                if (!TryGetEventName(lines[index], out var outerEventName)
                    || !Regex.IsMatch(outerEventName, @"^Transfer_.*$", RegexOptions.IgnoreCase))
                {
                    continue;
                }

                if (TryFindMatchingFnIndex(lines, index, outerEventName, out var outerFnIndex)
                    && outerFnIndex > eventLineIndex)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 判断是否潜在外部事件启动
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsPotentialOuterEventStart(string eventName)
        {
            return !eventName.Contains("fn")
                && !eventName.Contains("Time_1_second")
                && !Regex.IsMatch(eventName, @"^Transfer_.*$");
        }

        /// <summary>
        /// 判断是否异步事件包含等待
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsAsyncEventWithWait(string eventName)
        {
            return GetAsyncWaitTypeByStartEvent(eventName) != null;
        }

        /// <summary>
        /// 判断是否涂膜真空干燥退火作用域
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsCoatVcdAnnealScope(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Coat_\d+$")
                || Regex.IsMatch(eventName, @"^VCD_\d+$")
                || Regex.IsMatch(eventName, @"^Anneal_in_Anneal_Z_\d+_L_\d+_P_\d+$");
        }

        /// <summary>
        /// 判断是否涂膜结束事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsCoatEndEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Coat_\d+_fn$", RegexOptions.IgnoreCase)
                || Regex.IsMatch(eventName, @"^VCD_\d+_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 尝试查找匹配完成阶段索引
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="matchingFnIndex">匹配完成阶段索引</param>
        private static bool TryFindMatchingFnIndex(string[] lines, int startIndex, string eventName, out int matchingFnIndex)
        {
            string matchingFnEventName = eventName + "_fn";

            for (int index = startIndex + 1; index < lines.Length; index++)
            {
                if (TryGetEventName(lines[index], out var innerEventName) && innerEventName == matchingFnEventName)
                {
                    matchingFnIndex = index;
                    return true;
                }
            }

            matchingFnIndex = -1;
            return false;
        }

        /// <summary>
        /// 尝试查找外部作用域完成阶段索引
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="matchingFnIndex">匹配完成阶段索引</param>
        private bool TryFindOuterScopeFnIndex(string[] lines, int startIndex, string eventName, out int matchingFnIndex)
        {
            if (TryFindMatchingFnIndex(lines, startIndex, eventName, out matchingFnIndex))
            {
                return true;
            }

            if (!TryGetAsyncWaitTypeByStartEvent(eventName, out var asyncType))
            {
                matchingFnIndex = -1;
                return false;
            }

            if (string.Equals(asyncType, "Pips", StringComparison.OrdinalIgnoreCase)
                && TryGetCurrentState(lines[startIndex], out var pipsStartState))
            {
                var plan = _pipsCompletionPlans.FirstOrDefault(x => x.PipsStartOriginalState == pipsStartState
                    && string.Equals(x.PipsStartEvent, eventName, StringComparison.OrdinalIgnoreCase));
                if (plan != null && TryFindLineIndexByOriginalState(lines, plan.CompletionOriginalState, out matchingFnIndex))
                {
                    return true;
                }

                matchingFnIndex = -1;
                return false;
            }

            for (int index = startIndex + 1; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var innerEventName))
                {
                    continue;
                }

                if (TryGetAsyncWaitTypeByFnEvent(innerEventName, out var fnAsyncType)
                    && string.Equals(fnAsyncType, asyncType, StringComparison.OrdinalIgnoreCase)
                    && DoesAsyncStartMatchFnEvent(eventName, asyncType, innerEventName))
                {
                    matchingFnIndex = index;
                    return true;
                }
            }

            matchingFnIndex = -1;
            return false;
        }

        /// <summary>
        /// 获取异步等待类型按启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static string? GetAsyncWaitTypeByStartEvent(string eventName)
        {
            return TryGetAsyncWaitTypeByStartEvent(eventName, out var asyncType) ? asyncType : null;
        }

        /// <summary>
        /// 尝试获取异步等待类型按启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="asyncType">异步类型</param>
        private static bool TryGetAsyncWaitTypeByStartEvent(string eventName, out string asyncType)
        {
            asyncType = string.Empty;

            if (eventName.StartsWith("Transfer_Glass", StringComparison.OrdinalIgnoreCase)) asyncType = "Transfer_Glass";
            else if (eventName.StartsWith("Transfer_Carrier", StringComparison.OrdinalIgnoreCase)) asyncType = "Transfer_Carrier";
            else if (Regex.IsMatch(eventName, @"^Pips_.*Get.*tips$", RegexOptions.IgnoreCase)) asyncType = "Pips";
            else if (eventName.Contains("Asp", StringComparison.OrdinalIgnoreCase)) asyncType = "Asp";
            else if (eventName.StartsWith("Drop", StringComparison.OrdinalIgnoreCase)) asyncType = "Drop";
            else if (eventName.Contains("Disp", StringComparison.OrdinalIgnoreCase)) asyncType = "Disp";
            else if (eventName.StartsWith("AirPurge", StringComparison.OrdinalIgnoreCase)) asyncType = "AirPurge";
            else if (eventName.StartsWith("Film", StringComparison.OrdinalIgnoreCase)) asyncType = "Film";

            return !string.IsNullOrEmpty(asyncType);
        }

        /// <summary>
        /// 尝试获取异步等待类型按完成阶段事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="asyncType">异步类型</param>
        private static bool TryGetAsyncWaitTypeByFnEvent(string eventName, out string asyncType)
        {
            asyncType = string.Empty;

            if (Regex.IsMatch(eventName, @"^(Transfer_Glass|Transfer_Carrier)_.*_fn$", RegexOptions.IgnoreCase))
            {
                asyncType = eventName.StartsWith("Transfer_Glass", StringComparison.OrdinalIgnoreCase)
                    ? "Transfer_Glass"
                    : "Transfer_Carrier";
                return true;
            }

            if (IsPipsCompletionEvent(eventName))
            {
                asyncType = "Pips";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Liquid_Asp_fn$", RegexOptions.IgnoreCase))
            {
                asyncType = "Asp";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Drop.*_fn$", RegexOptions.IgnoreCase))
            {
                asyncType = "Drop";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Pip_.*Disp.*_fn$", RegexOptions.IgnoreCase))
            {
                asyncType = "Disp";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^AirPurge.*_fn$", RegexOptions.IgnoreCase))
            {
                asyncType = "AirPurge";
                return true;
            }

            if (Regex.IsMatch(eventName, @"^Film.*_fn$", RegexOptions.IgnoreCase))
            {
                asyncType = "Film";
                return true;
            }

            return false;
        }

        /// <summary>
        /// 是否异步启动匹配完成阶段事件
        /// </summary>
        /// <param name="startEventName">启动事件名称</param>
        /// <param name="asyncType">异步类型</param>
        /// <param name="fnEventName">完成阶段事件名称</param>
        private static bool DoesAsyncStartMatchFnEvent(string startEventName, string asyncType, string fnEventName)
        {
            return asyncType switch
            {
                "Transfer_Glass" or "Transfer_Carrier" => string.Equals(startEventName + "_fn", fnEventName, StringComparison.OrdinalIgnoreCase),
                "Pips" => DoesPipsStartMatchFnEvent(startEventName, fnEventName),
                "Asp" => startEventName.Contains("Asp", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(fnEventName, "Liquid_Asp_fn", StringComparison.OrdinalIgnoreCase),
                "Drop" => startEventName.StartsWith("Drop", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(startEventName + "_fn", fnEventName, StringComparison.OrdinalIgnoreCase),
                "Disp" => startEventName.Contains("Disp", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(startEventName + "_fn", fnEventName, StringComparison.OrdinalIgnoreCase),
                "AirPurge" => startEventName.StartsWith("AirPurge", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(startEventName + "_fn", fnEventName, StringComparison.OrdinalIgnoreCase),
                "Film" => startEventName.StartsWith("Film", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(startEventName + "_fn", fnEventName, StringComparison.OrdinalIgnoreCase),
                _ => false
            };
        }

        /// <summary>
        /// 是否移液启动匹配完成阶段事件
        /// </summary>
        /// <param name="startEventName">启动事件名称</param>
        /// <param name="fnEventName">完成阶段事件名称</param>
        private static bool DoesPipsStartMatchFnEvent(string startEventName, string fnEventName)
        {
            return IsPipsStartEvent(startEventName) && IsPipsCompletionEvent(fnEventName);
        }

        /// <summary>
        /// 尝试查找匹配异步启动索引
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="fnLineIndex">完成阶段行索引</param>
        /// <param name="asyncType">异步类型</param>
        /// <param name="fnEventName">完成阶段事件名称</param>
        /// <param name="matchingStartIndex">匹配启动索引</param>
        /// <param name="matchingStartEvent">匹配启动事件</param>
        private static bool TryFindMatchingAsyncStartIndex(string[] lines, int fnLineIndex, string asyncType, string fnEventName, out int matchingStartIndex, out string matchingStartEvent)
        {
            for (int index = fnLineIndex - 1; index >= 0; index--)
            {
                if (!TryGetEventName(lines[index], out var innerEventName))
                {
                    continue;
                }

                if (GetAsyncWaitTypeByStartEvent(innerEventName) != asyncType)
                {
                    continue;
                }

                if (DoesAsyncStartMatchFnEvent(innerEventName, asyncType, fnEventName))
                {
                    matchingStartIndex = index;
                    matchingStartEvent = innerEventName;
                    return true;
                }
            }

            matchingStartIndex = -1;
            matchingStartEvent = string.Empty;
            return false;
        }

        /// <summary>
        /// 处理流程涂膜事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="eventName">待执行的事件名称</param>
        private void ProcessCoatEvent(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model, string eventName)
        {
            AddTransition(model, ref transitionIndex, eventName);

            var wftTranPlan = FindCoatWftTranPlan(model.WftTranPlans, lines, lineIndex, eventName);
            if (!TryFindMatchingFnIndex(lines, lineIndex, eventName, out var matchingFnIndex))
            {
                if (wftTranPlan == null)
                {
                    AddFirstWaitTimeBeforeNextEffectiveEvent(lines, ref lineIndex, ref transitionIndex, model);
                    return;
                }

                matchingFnIndex = FindOpenCoatWftTranScopeEndIndex(lines, lineIndex + 1);
                AddCoatScopedInnerEvents(lines, lineIndex + 1, matchingFnIndex, ref transitionIndex, model, wftTranPlan);
                lineIndex = matchingFnIndex;
                return;
            }

            AddCoatScopedInnerEvents(lines, lineIndex + 1, matchingFnIndex, ref transitionIndex, model, wftTranPlan);
            AddTransition(model, ref transitionIndex, eventName + "_fn");

            lineIndex = matchingFnIndex;
            TryAppendAdjacentVcdTransferFnAfterScope(lines, ref lineIndex, ref transitionIndex, model);
        }

        /// <summary>
        /// 尝试追加相邻真空干燥转运完成阶段之后作用域
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        private static void TryAppendAdjacentVcdTransferFnAfterScope(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model)
        {
            for (int index = lineIndex + 1; index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var eventName))
                {
                    continue;
                }

                if (eventName.Contains("Time_1_second"))
                {
                    return;
                }

                if (IsTransferFromVcdFnEvent(eventName))
                {
                    AddTransition(model, ref transitionIndex, eventName);
                    lineIndex = index;
                }

                return;
            }
        }

        /// <summary>
        /// 添加首项等待时间之前下一项有效事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="lineIndex">行索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        private static void AddFirstWaitTimeBeforeNextEffectiveEvent(string[] lines, ref int lineIndex, ref int transitionIndex, SchedulingModel model)
        {
            int waitTime = 0;
            for (int index = lineIndex + 1; index < lineIndex + 50 && index < lines.Length; index++)
            {
                if (!TryGetEventName(lines[index], out var innerEventName))
                {
                    continue;
                }

                if (innerEventName.Contains("Time_1_second"))
                {
                    waitTime++;
                    continue;
                }

                if (IsWftTranTransferFnEventAtLine(model.WftTranPlans, lines, index, innerEventName)
                    || IsTransferFromAnnealFnEvent(innerEventName))
                {
                    continue;
                }

                if (waitTime <= 0)
                {
                    return;
                }

                AddTransition(model, ref transitionIndex, $"WaitTime_{waitTime}");
                lineIndex = index - 1;
                return;
            }
        }

        /// <summary>
        /// 查找涂膜退火等待转运计划
        /// </summary>
        /// <param name="plans">计划</param>
        /// <param name="lines">行</param>
        /// <param name="coatLineIndex">涂膜行索引</param>
        /// <param name="coatEvent">涂膜事件</param>
        private static WftTranPlan? FindCoatWftTranPlan(List<WftTranPlan> plans, string[] lines, int coatLineIndex, string coatEvent)
        {
            if (!TryGetCurrentState(lines[coatLineIndex], out var coatOriginalState))
            {
                return null;
            }

            return plans.FirstOrDefault(x => x.StartsAfterCoatStart
                && x.AnchorOriginalState == coatOriginalState
                && string.Equals(x.AnchorEvent, coatEvent, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 添加涂膜作用域内部事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="wftTranPlan">退火等待转运计划</param>
        private void AddCoatScopedInnerEvents(string[] lines, int startIndex, int endIndex, ref int transitionIndex, SchedulingModel model, WftTranPlan? wftTranPlan)
        {
            int pendingTimeCount = 0;

            for (int index = startIndex; index < endIndex; index++)
            {
                if (!TryGetEventName(lines[index], out var innerEventName))
                {
                    continue;
                }

                if (innerEventName.Contains("Time_1_second"))
                {
                    pendingTimeCount++;
                    continue;
                }

                if (IsWftTranTransferFnEventAtLine(model.WftTranPlans, lines, index, innerEventName)
                    || IsTransferFromAnnealFnEvent(innerEventName))
                {
                    continue;
                }

                if (IsCoatWftTranConsumedEvent(lines, index, innerEventName, wftTranPlan))
                {
                    continue;
                }

                if (TryAddCoatNestedScopedEvent(lines, ref index, endIndex, ref pendingTimeCount, ref transitionIndex, model, innerEventName, wftTranPlan))
                {
                    continue;
                }

                if (ShouldKeepEvent(innerEventName) || ShouldKeepNestedAsyncFnEvent(lines, index, innerEventName))
                {
                    AddPendingWaitTimeIfNeeded(model, ref transitionIndex, ref pendingTimeCount);
                    AddTransition(model, ref transitionIndex, innerEventName);
                    continue;
                }

                pendingTimeCount = 0;
            }
        }

        /// <summary>
        /// 判断是否退火等待转运转运完成阶段事件位置行
        /// </summary>
        /// <param name="plans">计划</param>
        /// <param name="lines">行</param>
        /// <param name="index">索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsWftTranTransferFnEventAtLine(IEnumerable<WftTranPlan> plans, string[] lines, int index, string eventName)
        {
            if (!TryGetCurrentState(lines[index], out var currentState))
            {
                return false;
            }

            return plans.Any(x => x.TransferFnOriginalState == currentState
                && string.Equals(x.TransferFnEvent, eventName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 判断是否涂膜退火等待转运已处理事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="index">索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="wftTranPlan">退火等待转运计划</param>
        private static bool IsCoatWftTranConsumedEvent(string[] lines, int index, string eventName, WftTranPlan? wftTranPlan)
        {
            if (wftTranPlan == null || !TryGetCurrentState(lines[index], out var currentState))
            {
                return false;
            }

            return (currentState == wftTranPlan.AnnealFnOriginalState && string.Equals(eventName, wftTranPlan.AnnealFnEvent, StringComparison.OrdinalIgnoreCase))
                || (currentState == wftTranPlan.TransferOriginalState && string.Equals(eventName, wftTranPlan.TransferEvent, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 尝试添加涂膜嵌套作用域事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="index">索引</param>
        /// <param name="scopeEndIndex">作用域结束索引</param>
        /// <param name="pendingTimeCount">待处理时间数量</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="wftTranPlan">退火等待转运计划</param>
        private bool TryAddCoatNestedScopedEvent(string[] lines, ref int index, int scopeEndIndex, ref int pendingTimeCount, ref int transitionIndex, SchedulingModel model, string eventName, WftTranPlan? wftTranPlan)
        {
            if (Regex.IsMatch(eventName, @"^Transfer_.*(?<!_fn)$", RegexOptions.IgnoreCase))
            {
                AddPendingWaitTimeIfNeeded(model, ref transitionIndex, ref pendingTimeCount);
                AddTransition(model, ref transitionIndex, eventName);

                if (TryFindMatchingFnIndexBefore(lines, index, scopeEndIndex, eventName, out var transferFnIndex))
                {
                    AddNestedScopedInnerEventsWithTimeBarrier(lines, index + 1, transferFnIndex, ref transitionIndex, model, skipTimeBeforeFirstPips: true);

                    if (ShouldAppendNestedAsyncWaitEvent(lines, index, eventName))
                    {
                        AddTransition(model, ref transitionIndex, eventName + "_fn");
                    }

                    index = transferFnIndex;
                }

                return true;
            }

            if (Regex.IsMatch(eventName, @"^AirPurge_\d+$", RegexOptions.IgnoreCase))
            {
                AddPendingWaitTimeIfNeeded(model, ref transitionIndex, ref pendingTimeCount);
                AddTransition(model, ref transitionIndex, eventName);

                if (TryFindMatchingFnIndexBefore(lines, index, scopeEndIndex, eventName, out var airPurgeFnIndex))
                {
                    AddNestedScopedInnerEventsWithTimeBarrier(lines, index + 1, airPurgeFnIndex, ref transitionIndex, model);

                    if (ShouldAppendNestedAsyncWaitEvent(lines, index, eventName))
                    {
                        AddTransition(model, ref transitionIndex, eventName + "_fn");
                    }

                    index = airPurgeFnIndex;
                }

                return true;
            }

            if (eventName.StartsWith("Drop", StringComparison.OrdinalIgnoreCase))
            {
                AddPendingWaitTimeIfNeeded(model, ref transitionIndex, ref pendingTimeCount);
                AddTransition(model, ref transitionIndex, eventName);

                if (TryFindMatchingFnIndexBefore(lines, index, scopeEndIndex, eventName, out var dropFnIndex))
                {
                    if (ShouldAppendNestedAsyncWaitEvent(lines, index, eventName))
                    {
                        AddTransition(model, ref transitionIndex, eventName + "_fn");
                    }

                    index = dropFnIndex;
                }

                return true;
            }

            if (string.Equals(eventName, "Film", StringComparison.OrdinalIgnoreCase))
            {
                AddPendingWaitTimeIfNeeded(model, ref transitionIndex, ref pendingTimeCount);
                AddTransition(model, ref transitionIndex, eventName);

                if (TryFindMatchingFnIndexBefore(lines, index, scopeEndIndex, eventName, out var filmFnIndex))
                {
                    AddInternalTimeEvents(lines, index + 1, filmFnIndex, ref transitionIndex, model);
                    index = filmFnIndex;
                }

                return true;
            }

            if (IsAspStartEvent(eventName))
            {
                AddPendingWaitTimeIfNeeded(model, ref transitionIndex, ref pendingTimeCount);
                AddTransition(model, ref transitionIndex, eventName);

                if (TryFindLiquidAspFnIndex(lines, index, out var aspFnIndex))
                {
                    AddInternalTimeAndWftTranEvents(lines, index + 1, aspFnIndex, ref transitionIndex, model, wftTranPlan);
                    index = aspFnIndex;
                }

                return true;
            }

            if (IsDispStartEvent(eventName))
            {
                AddPendingWaitTimeIfNeeded(model, ref transitionIndex, ref pendingTimeCount);
                AddTransition(model, ref transitionIndex, eventName);

                if (TryFindMatchingFnIndex(lines, index, eventName, out var dispFnIndex))
                {
                    AddInternalTimeAndWftTranEvents(lines, index + 1, dispFnIndex, ref transitionIndex, model, wftTranPlan);
                    index = dispFnIndex;
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// 添加嵌套作用域内部事件包含时间屏障
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="skipTimeBeforeFirstPips">跳过时间之前首项移液</param>
        private void AddNestedScopedInnerEventsWithTimeBarrier(string[] lines, int startIndex, int endIndex, ref int transitionIndex, SchedulingModel model, bool skipTimeBeforeFirstPips = false)
        {
            var pendingTimeEvents = 0;
            var hasSeenPips = false;

            for (int index = startIndex; index < endIndex; index++)
            {
                if (!TryGetEventName(lines[index], out var innerEventName))
                {
                    continue;
                }

                if (innerEventName.Contains("Time_1_second"))
                {
                    if (skipTimeBeforeFirstPips && !hasSeenPips)
                    {
                        pendingTimeEvents++;
                        continue;
                    }

                    AddTransition(model, ref transitionIndex, innerEventName);
                    continue;
                }

                if (IsCoatEndEvent(innerEventName)
                    || IsWftTranTransferFnEventAtLine(model.WftTranPlans, lines, index, innerEventName))
                {
                    continue;
                }

                var shouldKeepEvent = ShouldKeepEvent(innerEventName) || ShouldKeepNestedAsyncFnEvent(lines, index, innerEventName);
                if (!shouldKeepEvent)
                {
                    if (skipTimeBeforeFirstPips && !hasSeenPips)
                    {
                        pendingTimeEvents = 0;
                    }

                    continue;
                }

                var isPipsStartEvent = IsPipsStartEvent(innerEventName);
                if (skipTimeBeforeFirstPips && !hasSeenPips && !isPipsStartEvent)
                {
                    AddPendingTimeEvents(model, ref transitionIndex, ref pendingTimeEvents);
                }

                AddTransition(model, ref transitionIndex, innerEventName);

                if (isPipsStartEvent)
                {
                    pendingTimeEvents = 0;
                    hasSeenPips = true;
                }
            }

            AddPendingTimeEvents(model, ref transitionIndex, ref pendingTimeEvents);
        }

        /// <summary>
        /// 添加内部时间事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        private static void AddInternalTimeEvents(string[] lines, int startIndex, int endIndex, ref int transitionIndex, SchedulingModel model)
        {
            for (int index = startIndex; index < endIndex; index++)
            {
                if (TryGetEventName(lines[index], out var innerEventName)
                    && innerEventName.Contains("Time_1_second"))
                {
                    AddTransition(model, ref transitionIndex, innerEventName);
                }
            }
        }

        /// <summary>
        /// 添加内部时间与退火等待转运事件
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="model">模型</param>
        /// <param name="wftTranPlan">退火等待转运计划</param>
        private static void AddInternalTimeAndWftTranEvents(string[] lines, int startIndex, int endIndex, ref int transitionIndex, SchedulingModel model, WftTranPlan? wftTranPlan)
        {
            var skipTimeAfterSpecialTransferFn = false;

            for (int index = startIndex; index < endIndex; index++)
            {
                if (!TryGetEventName(lines[index], out var innerEventName))
                {
                    continue;
                }

                if (IsWftTranTransferFnEventAtLine(model.WftTranPlans, lines, index, innerEventName))
                {
                    skipTimeAfterSpecialTransferFn = true;
                    continue;
                }

                if (innerEventName.Contains("Time_1_second"))
                {
                    if (!skipTimeAfterSpecialTransferFn)
                    {
                        AddTransition(model, ref transitionIndex, innerEventName);
                    }

                    continue;
                }

                if (IsWftTranInnerEvent(innerEventName)
                    || IsAnnealTimerStartEvent(innerEventName))
                {
                    AddTransition(model, ref transitionIndex, innerEventName);
                }
            }
        }

        /// <summary>
        /// 判断是否退火等待转运内部事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsWftTranInnerEvent(string eventName)
        {
            return IsAnnealWaitFnEvent(eventName) || IsTransferFromAnnealStartEvent(eventName);
        }

        /// <summary>
        /// 判断是否转运来源退火启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsTransferFromAnnealStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Transfer_Glass_from_Anneal_.*(?<!_fn)$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否转运来源退火完成阶段事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsTransferFromAnnealFnEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Transfer_Glass_from_Anneal_.*_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否涂膜启动事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsCoatStartEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Coat_\d+$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 判断是否转运来源真空干燥完成阶段事件
        /// </summary>
        /// <param name="eventName">待执行的事件名称</param>
        private static bool IsTransferFromVcdFnEvent(string eventName)
        {
            return Regex.IsMatch(eventName, @"^Transfer_Glass_from_VCD_.*_fn$", RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// 添加待处理时间事件
        /// </summary>
        /// <param name="model">模型</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="pendingTimeEvents">待处理时间事件</param>
        private static void AddPendingTimeEvents(SchedulingModel model, ref int transitionIndex, ref int pendingTimeEvents)
        {
            while (pendingTimeEvents > 0)
            {
                AddTransition(model, ref transitionIndex, "Time_1_second");
                pendingTimeEvents--;
            }
        }

        /// <summary>
        /// 尝试查找匹配完成阶段索引之前
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="endIndex">结束索引</param>
        /// <param name="eventName">待执行的事件名称</param>
        /// <param name="matchingFnIndex">匹配完成阶段索引</param>
        private static bool TryFindMatchingFnIndexBefore(string[] lines, int startIndex, int endIndex, string eventName, out int matchingFnIndex)
        {
            var expectedFnEvent = eventName + "_fn";
            for (int index = startIndex + 1; index < endIndex && index < lines.Length; index++)
            {
                if (TryGetEventName(lines[index], out var innerEventName)
                    && string.Equals(innerEventName, expectedFnEvent, StringComparison.OrdinalIgnoreCase))
                {
                    matchingFnIndex = index;
                    return true;
                }
            }

            matchingFnIndex = -1;
            return false;
        }

        /// <summary>
        /// 尝试查找液体吸液完成阶段索引
        /// </summary>
        /// <param name="lines">行</param>
        /// <param name="startIndex">启动索引</param>
        /// <param name="matchingFnIndex">匹配完成阶段索引</param>
        private static bool TryFindLiquidAspFnIndex(string[] lines, int startIndex, out int matchingFnIndex)
        {
            for (int index = startIndex + 1; index < lines.Length; index++)
            {
                if (TryGetEventName(lines[index], out var innerEventName)
                    && string.Equals(innerEventName, "Liquid_Asp_fn", StringComparison.OrdinalIgnoreCase))
                {
                    matchingFnIndex = index;
                    return true;
                }
            }

            matchingFnIndex = -1;
            return false;
        }

        /// <summary>
        /// 添加待处理等待时间条件所需
        /// </summary>
        /// <param name="model">模型</param>
        /// <param name="transitionIndex">状态转换索引</param>
        /// <param name="pendingTimeCount">待处理时间数量</param>
        private static void AddPendingWaitTimeIfNeeded(SchedulingModel model, ref int transitionIndex, ref int pendingTimeCount)
        {
            if (pendingTimeCount <= 0)
            {
                return;
            }

            AddTransition(model, ref transitionIndex, $"WaitTime_{pendingTimeCount}");
            pendingTimeCount = 0;
        }
    }
}
