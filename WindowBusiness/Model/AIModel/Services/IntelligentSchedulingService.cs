using WindowBusiness.Model;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;

namespace WindowBusiness.Model.AIModel.Services
{
    public class IntelligentSchedulingService : IIntelligentSchedulingService
    {
        private readonly ISchedulerFileService schedulerFileService;
        private readonly ISchedulerParameterService schedulerParameterService;
        private readonly IExcelDataParserService excelDataParserService;

        public IntelligentSchedulingService(ISchedulerFileService schedulerFileService,
            ISchedulerParameterService schedulerParameterService, IExcelDataParserService excelDataParserService)
        {
            this.schedulerFileService = schedulerFileService;
            this.schedulerParameterService = schedulerParameterService;
            this.excelDataParserService = excelDataParserService;
        }

        public Task<IntelligentSchedulingResult> ExtractAsync(IntelligentSchedulingRequest request)
        {
            return Task.Run(() =>
            {
                if (request == null) return CreateFailedResult("请求不能为空");
                if (!Enum.IsDefined(typeof(ExcelRequestMode), request.Mode)) return CreateFailedResult("请求模式无效");
                if (string.IsNullOrWhiteSpace(request.ExcelPath)) return CreateFailedResult("请先选择Excel文件");
                if (!File.Exists(request.ExcelPath)) return CreateFailedResult($"Excel文件不存在: {request.ExcelPath}");
                try
                {
                    var reader = new DetailedProcessParameterReader();
                    var result = new IntelligentSchedulingResult { Mode = request.Mode };
                    if (request.Mode == ExcelRequestMode.LiquidPreparation)
                    {
                        result.RecipeParameters = excelDataParserService.ParseLiquidPreparation(reader.ReadLiquidPreparationConfig(request.ExcelPath));
                        if (result.RecipeParameters.Count == 0) return CreateFailedResult("未从Excel中解析到非零体积配液参数");
                    }
                    else
                    {
                        excelDataParserService.ParseProcessParameters(reader.ReadDetailedProcessParameters(request.ExcelPath, "Process_Parameters"), result.ProcessParametersDic);
                        excelDataParserService.ParseProcessConfig(reader.ReadDetailedProcessParameters(request.ExcelPath, "Process_Config"), result.ProcessParametersDic);
                        if (result.ProcessParametersDic.Count == 0) return CreateFailedResult("未从Excel中解析到有效的工艺参数");
                    }
                    result.IsSuccess = true;
                    return result;
                }
                catch (Exception ex) { return CreateFailedResult($"Excel提取失败: {ex.Message}"); }
            });
        }

        // 兼容旧调用；分离导入的调用方应直接传入 ExtractAsync 的结果。
        public async Task<IntelligentSchedulingResult> ExecuteAsync(IntelligentSchedulingRequest request)
        {
            var extracted = await ExtractAsync(request).ConfigureAwait(false);
            return extracted.IsSuccess ? await ExecuteAsync(extracted).ConfigureAwait(false) : extracted;
        }

        public Task<IntelligentSchedulingResult> ExecuteAsync(IntelligentSchedulingResult extracted, IProgress<string>? progress = null)
        {
            return Task.Run(async () =>
            {
                if (extracted == null || !extracted.IsSuccess) return CreateFailedResult("请先成功提取Excel参数");
                try
                {
                    if (extracted.Mode == ExcelRequestMode.LiquidPreparation)
                    {
                        progress?.Report("操作树生成");
                        var recipes = extracted.RecipeParameters.Where(x => x.Volume != 0).Select(x => new RecipeParameter
                        {
                            SourceLabware = x.SourceLabware, SourceWell = x.SourceWell, Volum = x.Volume,
                            DestinationLabware = x.DestinationLabware, DestinationWell = x.DestinationWell,
                            DispenseHeight = x.DispenseHeight, DispenseSpeed = x.DispenseSpeed
                        }).ToList();
                        if (recipes.Count == 0) return CreateFailedResult("没有有效的配液参数");
                        if (recipes.Select(x => x.DestinationLabware).Distinct(StringComparer.OrdinalIgnoreCase).Count() != 1
                            || recipes.Any(x => x.DestinationLabware != "4ml 96-well Microplate" || x.DestinationWell < 1 || x.DestinationWell > 96
                                || string.IsNullOrWhiteSpace(x.SourceLabware) || x.SourceWell < 1 || x.Volum < 0 || x.DispenseHeight < 0 || x.DispenseSpeed < 0))
                            return CreateFailedResult("配液参数无效：要求单一96孔板目标、有效来源孔和目标孔以及非负体积/高度/速度");
                        IAiController controller = new AiController(extracted.SchedulerParameterModel);
                        ObservableCollection<TreeNodeBase> nodes = new();
                        foreach (var batch in recipes.Chunk(8))
                        {
                            if (!controller.ExecuteRecipeEvent(batch.ToList(), out nodes))
                                return CreateFailedResult("配液操作树生成失败");
                        }
                        extracted.TreeNodes = nodes;
                        progress?.Report("配液节点已生成；分液高度/速度尚未接入执行，完整设备流程未就绪");
                        return extracted;
                    }
                    if (extracted.Mode != ExcelRequestMode.IntelligentScheduling) return CreateFailedResult("请求模式无效");
                    if (extracted.ProcessParametersDic.Count == 0) return CreateFailedResult("工艺参数不能为空");
                    progress?.Report("输入生成");
                    var parameters = new SchedulerParameterModel();
                    schedulerParameterService.SetSchedulerParameters(extracted.ProcessParametersDic, parameters);
                    progress?.Report("调度计算");
                    var processResult = await schedulerFileService.ProcessSchedulerAsync(parameters).ConfigureAwait(false);
                    if (!processResult.IsSuccess)
                        return CreateFailedResult(string.IsNullOrWhiteSpace(processResult.ErrorMessage) ? "智能调度执行失败" : processResult.ErrorMessage);
                    progress?.Report("输出解析");
                    var scheduling = schedulerFileService.ParseSchedulingOutput();
                    if (scheduling == null) return CreateFailedResult("调度结果解析失败，请检查调度输出文件");
                    progress?.Report("操作树生成");
                    var scheduler = new Scheduler(scheduling, new AiController(parameters));
                    var treeNodes = scheduler.ExecuteSchedule(parameters);
                    return new IntelligentSchedulingResult
                    {
                        IsSuccess = true, Mode = extracted.Mode, ProcessParametersDic = extracted.ProcessParametersDic,
                        Makespan = processResult.Makespan,
                        SchedulerParameterModel = parameters, SchedulingModel = scheduling, TreeNodes = treeNodes
                    };
                }
                catch (Exception ex) { return CreateFailedResult($"执行异常: {ex.Message}"); }
            });
        }

        private static IntelligentSchedulingResult CreateFailedResult(string errorMessage)
        {
            return new IntelligentSchedulingResult { IsSuccess = false, ErrorMessage = errorMessage };
        }
    }
}
