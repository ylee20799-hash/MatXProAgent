using WindowBusiness.Model;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;

namespace WindowBusiness.Model.AIModel.Services
{
    /*****************************************************************************
    ///类名称:    IntelligentSchedulingService
    ///功能描述:  提供智能调度服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供智能调度服务的业务服务
    /// </summary>
    public class IntelligentSchedulingService : IIntelligentSchedulingService
    {
        /// <summary>
        /// 保存调度器文件服务
        /// </summary>
        private readonly ISchedulerFileService schedulerFileService;
        /// <summary>
        /// 保存调度器参数服务
        /// </summary>
        private readonly ISchedulerParameterService schedulerParameterService;
        /// <summary>
        /// 保存电子表格数据解析器服务
        /// </summary>
        private readonly IExcelDataParserService excelDataParserService;

        /// <summary>
        /// 初始化智能调度服务的新实例
        /// </summary>
        /// <param name="schedulerFileService">调度器文件服务</param>
        /// <param name="schedulerParameterService">调度器参数服务</param>
        /// <param name="excelDataParserService">电子表格数据解析器服务</param>
        public IntelligentSchedulingService(
            ISchedulerFileService schedulerFileService,
            ISchedulerParameterService schedulerParameterService,
            IExcelDataParserService excelDataParserService)
        {
            this.schedulerFileService = schedulerFileService;
            this.schedulerParameterService = schedulerParameterService;
            this.excelDataParserService = excelDataParserService;
        }

        /// <summary>
        /// 执行异步
        /// </summary>
        /// <param name="request">请求</param>
        public async Task<IntelligentSchedulingResult> ExecuteAsync(IntelligentSchedulingRequest request)
        {
            if (request == null)
            {
                return CreateFailedResult("智能调度请求不能为空");
            }

            if (string.IsNullOrWhiteSpace(request.ExcelPath))
            {
                return CreateFailedResult("请先选择Excel文件");
            }

            if (!File.Exists(request.ExcelPath))
            {
                return CreateFailedResult($"Excel文件不存在: {request.ExcelPath}");
            }

            try
            {
                var reader = new DetailedProcessParameterReader();
                var processParametersDic = new Dictionary<int, ProcessParameters>();
                var schedulerParameterModel = new SchedulerParameterModel();

                var processResults = reader.ReadDetailedProcessParameters(request.ExcelPath, "Process_Parameters");
                excelDataParserService.ParseProcessParameters(processResults, processParametersDic);

                var configResults = reader.ReadDetailedProcessParameters(request.ExcelPath, "Process_Config");
                excelDataParserService.ParseProcessConfig(configResults, processParametersDic);

                if (processParametersDic.Count == 0)
                {
                    return CreateFailedResult("未从Excel中解析到有效的工艺参数");
                }

                schedulerParameterService.SetSchedulerParameters(processParametersDic, schedulerParameterModel);

                var schedulerProcessResult = await schedulerFileService.ProcessSchedulerAsync(schedulerParameterModel);
                if (!schedulerProcessResult.IsSuccess)
                {
                    return CreateFailedResult(string.IsNullOrWhiteSpace(schedulerProcessResult.ErrorMessage)
                        ? "智能调度执行失败，请检查调度器和参数文件是否可用"
                        : schedulerProcessResult.ErrorMessage);
                }

                var schedulingModel = schedulerFileService.ParseSchedulingOutput();
                if (schedulingModel == null)
                {
                    return CreateFailedResult("调度结果解析失败，请检查调度输出文件");
                }

                IAiController equipmentController = new AiController(schedulerParameterModel);
                var scheduler = new Scheduler(schedulingModel, equipmentController);
                var treeNodes = scheduler.ExecuteSchedule(schedulerParameterModel);

                return new IntelligentSchedulingResult
                {
                    IsSuccess = true,
                    ProcessParametersDic = processParametersDic,
                    SchedulerParameterModel = schedulerParameterModel,
                    SchedulingModel = schedulingModel,
                    TreeNodes = treeNodes
                };
            }
            catch (Exception ex)
            {
                return CreateFailedResult($"智能调度执行异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 创建失败结果
        /// </summary>
        /// <param name="errorMessage">错误消息</param>
        /// <param name="treeNodes">生成的操作树节点集合</param>
        private static IntelligentSchedulingResult CreateFailedResult(string errorMessage, ObservableCollection<TreeNodeBase> treeNodes = null)
        {
            return new IntelligentSchedulingResult
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                TreeNodes = treeNodes ?? new ObservableCollection<TreeNodeBase>()
            };
        }
    }
}
