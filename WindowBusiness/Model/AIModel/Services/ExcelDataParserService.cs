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
                        ParseParameter(param.Key, param.Value, processParameter);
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
        private static void ParseParameter(string key, string value, ProcessParameters processParameter)
        {
            switch (key)
            {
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
            switch (key)
            {
                case "Aspirate0":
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
