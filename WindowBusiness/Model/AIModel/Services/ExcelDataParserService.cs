using AE.MatX.Model.Models.Command;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using static WindowBusiness.Model.AIModel.DetailedProcessParameterReader;

namespace WindowBusiness.Model.AIModel.Services
{
    /*****************************************************************************
    ///类名称:    ExcelDataParserService
    ///功能描述:  提供电子表格数据解析器服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供电子表格数据解析器服务的业务服务
    /// </summary>
    public class ExcelDataParserService : IExcelDataParserService
    {
        /// <summary>
        /// 解析处理流程参数
        /// </summary>
        /// <param name="excelResult">电子表格结果</param>
        /// <param name="processParametersDic">处理流程参数字典</param>
        public void ParseProcessParameters(List<SampleProcessData> excelResult, Dictionary<int, ProcessParameters> processParametersDic)
        {
            foreach (var sample in excelResult)
            {
                var processParameter = new ProcessParameters
                {
                    SpinCoatStart = new SpinCoatStartModel
                    {
                        SpinCoterParams = new ObservableCollection<SpinCoterParam>()
                    }
                };

                foreach (var step in sample.Steps)
                {
                    foreach (var param in step.Parameters)
                    {
                        try { ParseParameter(param.Key, param.Value, processParameter); }
                        catch (Exception ex) { throw new InvalidDataException($"Sample {sample.SampleNumber}, {param.Key}: {ex.Message}", ex); }
                    }
                }

                processParametersDic[sample.SampleNumber] = processParameter;
            }
        }

        /// <summary>
        /// 解析处理流程配置
        /// </summary>
        /// <param name="excelResult">电子表格结果</param>
        /// <param name="processParametersDic">处理流程参数字典</param>
        public void ParseProcessConfig(List<SampleProcessData> excelResult, Dictionary<int, ProcessParameters> processParametersDic)
        {
            if (!excelResult.Select(x => x.SampleNumber).ToHashSet().SetEquals(processParametersDic.Keys))
                throw new InvalidDataException("Process_Config and Process_Parameters Sample_Number mismatch");
            foreach (var sample in excelResult)
            {
                if (!processParametersDic.ContainsKey(sample.SampleNumber))
                {
                    continue;
                }

                foreach (var step in sample.Steps)
                {
                    foreach (var param in step.Parameters)
                    {
                        ParseConfigParameter(param.Key, param.Value, processParametersDic[sample.SampleNumber]);
                    }
                }
            }
        }

        /// <summary>
        /// 解析参数
        /// </summary>
        /// <param name="key">加密密钥</param>
        /// <param name="value">值</param>
        /// <param name="processParameter">处理流程参数</param>
        public List<LiquidPreparationParameter> ParseLiquidPreparation(List<SampleProcessData> excelResult)
        {
            var parameters = excelResult.ToDictionary(x => x.SampleNumber, _ => new ProcessParameters());
            ParseProcessConfig(excelResult, parameters);
            var result = new List<LiquidPreparationParameter>();
            var destinations = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var sample in parameters)
            {
                var parameter = sample.Value;
                destinations.Add(parameter.DestinationLabware.Trim());
                if (MapLabware(parameter.DestinationLabware) != "4ml 96-well Microplate" || destinations.Count > 1)
                    throw new InvalidDataException($"样品{sample.Key}: 配液仅支持单一96孔板目标，不支持多个目标器皿");
                if (parameter.DestinationWell < 1 || parameter.DestinationWell > 96)
                    throw new InvalidDataException($"样品{sample.Key}: 目标孔必须为1至96");
                foreach (var source in parameter.RecipeSources)
                {
                    if (source.Volume == 0) continue;
                    if (source.Volume < 0 || string.IsNullOrWhiteSpace(source.Labware) || source.Well < 1)
                        throw new InvalidDataException($"样品{sample.Key} 来源{source.Name}: 体积、来源器皿或来源孔无效");
                    string sourceLabware = MapLabware(source.Labware);
                    int wellCount = sourceLabware switch
                    {
                        "4ml 96-well Microplate" => 96,
                        "12-well Reagent Rack" => 12,
                        "6-well Reagent Rack" => 6,
                        _ => 0
                    };
                    if (wellCount == 0 || source.Well > wellCount)
                        throw new InvalidDataException($"样品{sample.Key} 来源{source.Name}: 来源器皿未支持或孔号超出已配置范围（1至{wellCount}）");
                    result.Add(new LiquidPreparationParameter
                    {
                        SourceLabware = sourceLabware, SourceWell = source.Well,
                        Volume = source.Volume, DestinationLabware = MapLabware(parameter.DestinationLabware),
                        DestinationWell = parameter.DestinationWell, DispenseHeight = parameter.DispenseHeight,
                        DispenseSpeed = parameter.DispenseSpeed
                    });
                }
            }
            return result;
        }

        private static void ParseParameter(string key, string value, ProcessParameters processParameter)
        {
            switch (key)
            {
                case "DispenseTime": processParameter.DispenseTime = int.Parse(value); break;
                case "CoverEnabled": processParameter.CoverEnabled = value == "Y"; break;
                case "VcdEnabled": processParameter.VcdEnabled = value == "Y"; break;
                case "AntisolventEnabled": processParameter.AntisolventEnabled = value == "Y"; break;
                case "FirstAnnealingEnabled": processParameter.FirstAnnealingEnabled = value == "Y"; break;
                case "SecondAnnealingEnabled": processParameter.SecondAnnealingEnabled = value == "Y"; break;
                case "Aspirate":
                    processParameter.FirstAspirate = new AspirateModel
                    {
                        Volume = int.Parse(value)
                    };
                    break;
                case "Dispense":
                    processParameter.FirstDispense = new DispenseModel
                    {
                        Volume = int.Parse(value)
                    };
                    break;
                case "SpinCoaterWait":
                    processParameter.SpinCoaterWait = int.Parse(value);
                    break;
                case string s when Regex.IsMatch(s, @"^SpinCoat\d+$"):
                    var spinParts = value.Split('_');
                    processParameter.SpinCoatStart.SpinCoterParams.Add(new SpinCoterParam
                    {
                        Speed = int.Parse(spinParts[0]),
                        Time = int.Parse(spinParts[1]),
                        Acc = int.Parse(spinParts[2])
                    });
                    break;
                case "Antisolvent_Aspirate":
                    processParameter.SecondAspirate = new AspirateModel
                    {
                        Volume = int.Parse(value)
                    };
                    break;
                case "Dispense_On_SpinCoater_Time":
                    processParameter.Dispense_On_SpinCoater_Time = int.Parse(value);
                    break;
                case "Antisolvent_Dispense":
                    processParameter.Antisolvent_Dispense = new DispenseModel
                    {
                        Volume = int.Parse(value)
                    };
                    break;
                case "VCD":
                    var vcdParts = value.Split('_');
                    processParameter.VacuumFlash = new VacuumFlashModel
                    {
                        Pressure = int.Parse(vcdParts[1]),
                        Time = int.Parse(vcdParts[0]),
                        Temperature = int.Parse(vcdParts[2])
                    };
                    break;
                case "Frist_Annealing0":
                    processParameter.FristAnnealing = new HotPlateModel
                    {
                        AnnealTime = int.Parse(value)
                    };
                    break;
                case "Frist_Annealing1":
                    if (processParameter.FristAnnealing != null)
                    {
                        processParameter.FristAnnealing.Temperature = int.Parse(value);
                    }
                    break;
                case "Second_Annealing0":
                    processParameter.SecondAnnealing = new HotPlateModel
                    {
                        AnnealTime = int.Parse(value)
                    };
                    break;
                case "Second_Annealing1":
                    if (processParameter.SecondAnnealing != null)
                    {
                        processParameter.SecondAnnealing.Temperature = int.Parse(value);
                    }
                    break;
            }
        }

        /// <summary>
        /// 解析配置参数
        /// </summary>
        /// <param name="key">加密密钥</param>
        /// <param name="value">值</param>
        /// <param name="processParameter">处理流程参数</param>
        private static void ParseConfigParameter(string key, string value, ProcessParameters processParameter)
        {
            if (key.StartsWith("Source:", StringComparison.Ordinal))
            {
                int end = key.LastIndexOf(':');
                string name = key.Substring(7, end - 7);
                var source = processParameter.RecipeSources.FirstOrDefault(x => x.Name == name);
                if (source == null)
                {
                    source = new ProcessParameters.RecipeSourceParameter { Name = name };
                    processParameter.RecipeSources.Add(source);
                }
                switch (key.Substring(end + 1))
                {
                    case "Labware": source.Labware = value; break;
                    case "Well": source.Well = int.Parse(value); break;
                    case "Volume": source.Volume = decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture); break;
                }
                return;
            }
            switch (key)
            {
                case "DestinationLabware": processParameter.DestinationLabware = value; break;
                case "DestinationWell": processParameter.DestinationWell = int.Parse(value); break;
                case "DispenseHeight": processParameter.DispenseHeight = decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture); break;
                case "DispenseSpeed": processParameter.DispenseSpeed = decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture); break;
                case "Aspirate0":
                    processParameter.AspirateLabwareName = value;
                    if (processParameter.FirstAspirate != null)
                    {
                        processParameter.FirstAspirate.LabWare = MapLabware(value);
                    }
                    break;
                case "Aspirate1":
                    if (processParameter.FirstAspirate != null)
                    {
                        processParameter.FirstAspirate.SelectWell = new Dictionary<int, int> { { int.Parse(value), 1 } };
                    }
                    break;
                case "Antisolvent_Aspirate0":
                    if (processParameter.SecondAspirate != null)
                    {
                        processParameter.SecondAspirate.LabWare = MapLabware(value);
                    }
                    break;
                case "Antisolvent_Aspirate1":
                    if (processParameter.SecondAspirate != null)
                    {
                        processParameter.SecondAspirate.SelectWell = new Dictionary<int, int> { { int.Parse(value), 1 } };
                    }
                    break;
            }
        }

        /// <summary>
        /// 映射实验器皿
        /// </summary>
        /// <param name="value">值</param>
        private static string MapLabware(string value)
        {
            return value switch
            {
                "96_Well_2ml_Microplate" => "4ml 96-well Microplate",
                "15_Well_4ml_Bottle" => "12-well Reagent Rack",
                "6_Well_20ml_Bottle" => "6-well Reagent Rack",
                _ => value
            };
        }
    }
}
