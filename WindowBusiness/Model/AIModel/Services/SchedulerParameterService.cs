using System.Linq;
using System.Collections.Generic;
using AE.MatX.Model.Models.Command;
using System.Collections.ObjectModel;

namespace WindowBusiness.Model.AIModel.Services
{
    /*****************************************************************************
    ///类名称:    SchedulerParameterService
    ///功能描述:  提供调度器参数服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供调度器参数服务的业务服务
    /// </summary>
    public class SchedulerParameterService : ISchedulerParameterService
    {
        /// <summary>
        /// 保存旋涂涂膜调度偏移量秒
        /// </summary>
        private const int SpinCoatScheduleOffsetSeconds = 7;
        /// <summary>
        /// 保存真空干燥调度偏移量秒
        /// </summary>
        private const int VcdScheduleOffsetSeconds = 10;

        /// <summary>
        /// 设置调度器参数
        /// </summary>
        /// <param name="processParameters">处理流程参数</param>
        /// <param name="schedulerModel">调度器模型</param>
        public void SetSchedulerParameters(Dictionary<int, ProcessParameters> processParameters, SchedulerParameterModel schedulerModel)
        {
            if (processParameters == null || processParameters.Count == 0)
                throw new InvalidDataException("未提供有效的样品参数");
            if (processParameters.Count > 480)
                throw new InvalidDataException("最多支持5个载架，共60层、480片样品");
            if (!processParameters.Keys.OrderBy(x => x).SequenceEqual(Enumerable.Range(1, processParameters.Count)))
                throw new InvalidDataException("Sample_Number 必须从1开始连续，不允许缺号");

            var firstParam = processParameters[1];

            schedulerModel.num_of_glass = processParameters.Count.ToString();
            schedulerModel.liquid_volume = firstParam.FirstAspirate?.Volume.ToString() ?? "0";
            schedulerModel.liquidclass = "PVK";
            schedulerModel.tip_style_ul = GetTipStyle(firstParam.FirstAspirate?.Volume ?? 0);
            schedulerModel.liquid_zone = GetLiquidZone(firstParam.FirstAspirate?.LabWare);
            schedulerModel.carrier_level = CalculateCarrierLevel(processParameters.Count);

            schedulerModel.tip_style_ul_II = GetTipStyle(firstParam.SecondAspirate?.Volume ?? 0);
            schedulerModel.liquid_zone_II = GetLiquidZone(firstParam.SecondAspirate?.LabWare);
            schedulerModel.liquid_volume_II = firstParam.SecondAspirate?.Volume.ToString() ?? string.Empty;

            UpdateSpinCoaterWait(schedulerModel, processParameters);
            UpdateSpinCoatTiming(schedulerModel, processParameters);
            UpdateVcdTiming(schedulerModel, processParameters);
            UpdateAnnealTiming(schedulerModel, processParameters);
            UpdateVolumeSequences(schedulerModel, processParameters);
            UpdateLuaProcessParameters(schedulerModel, processParameters);
            UpdateAspirateConfigSequences(schedulerModel, processParameters);
            UpdateSpinCoatSequences(schedulerModel, processParameters);
            UpdateVcdSequences(schedulerModel, processParameters);
            UpdateSpinCoterParams(schedulerModel, firstParam.SpinCoatStart);
        }

        /// <summary>
        /// 获取吸头样式
        /// </summary>
        /// <param name="volume">体积</param>
        private static string GetTipStyle(int volume)
        {
            return volume switch
            {
                <= 50 => "50",
                <= 200 => "200",
                <= 1000 => "1000",
                _ => "200"
            };
        }

        /// <summary>
        /// 获取液体区域
        /// </summary>
        /// <param name="labWare">实验器皿</param>
        private static string GetLiquidZone(string labWare)
        {
            return labWare switch
            {
                "4ml 96-well Microplate" => "1",
                "6-well Reagent Rack" => "2",
                _ => "3"
            };
        }

        /// <summary>
        /// 计算涂膜时间
        /// </summary>
        /// <param name="spinCoatStart">旋涂涂膜启动</param>
        private static int CalculateCoatingTime(SpinCoatStartModel spinCoatStart)
        {
            return spinCoatStart?.SpinCoterParams?.Sum(param => (int)param.Time) ?? 0;
        }

        /// <summary>
        /// 计算已调度涂膜时间
        /// </summary>
        /// <param name="spinCoatStart">旋涂涂膜启动</param>
        private static int CalculateScheduledCoatingTime(SpinCoatStartModel spinCoatStart)
        {
            int coatingTime = CalculateCoatingTime(spinCoatStart);
            return coatingTime > 0 ? coatingTime + SpinCoatScheduleOffsetSeconds : 0;
        }

        /// <summary>
        /// 计算已调度真空干燥时间
        /// </summary>
        /// <param name="vacuumFlash">真空闪蒸</param>
        private static int CalculateScheduledVcdTime(VacuumFlashModel vacuumFlash)
        {
            int vcdTime = vacuumFlash?.Time ?? 0;
            return vcdTime > 0 ? vcdTime + VcdScheduleOffsetSeconds : 0;
        }

        /// <summary>
        /// 更新旋涂涂膜时序
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateSpinCoatTiming(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            var orderedSpinCoats = processParameters.OrderBy(x => x.Key).Select(x => x.Value.SpinCoatStart).ToList();
            var totalTimes = orderedSpinCoats.Select(CalculateScheduledCoatingTime).ToList();
            bool isUniform = AreSpinCoatParamsUniform(orderedSpinCoats);

            schedulerModel.coat_ind = !isUniform;
            schedulerModel.coat_time = isUniform ? totalTimes.FirstOrDefault().ToString() : "0";
            schedulerModel.ind_coat_time = BuildMatrix(totalTimes);
        }

        /// <summary>
        /// 是否旋涂涂膜参数一致
        /// </summary>
        /// <param name="spinCoats">旋涂涂膜</param>
        private static bool AreSpinCoatParamsUniform(List<SpinCoatStartModel> spinCoats)
        {
            if (spinCoats.Count <= 1)
            {
                return true;
            }

            var first = spinCoats[0]?.SpinCoterParams ?? new ObservableCollection<SpinCoterParam>();
            foreach (var spinCoat in spinCoats.Skip(1))
            {
                var current = spinCoat?.SpinCoterParams ?? new ObservableCollection<SpinCoterParam>();
                if (first.Count != current.Count)
                {
                    return false;
                }

                for (int i = 0; i < first.Count; i++)
                {
                    if (first[i].Speed != current[i].Speed || first[i].Time != current[i].Time || first[i].Acc != current[i].Acc)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 计算载具等级
        /// </summary>
        /// <param name="count">数量</param>
        private static string CalculateCarrierLevel(int count)
        {
            return count % 8 == 0 ? (count / 8).ToString() : (count / 8 + 1).ToString();
        }

        /// <summary>
        /// 更新体积序列
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateVolumeSequences(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            schedulerModel.AspirateVolumesBySequence = new Queue<int>(processParameters.OrderBy(x => x.Key).Select(x => x.Value.FirstAspirate?.Volume ?? 0));
            schedulerModel.DispenseVolumesBySequence = new Queue<int>(processParameters.OrderBy(x => x.Key).Select(x => x.Value.FirstDispense?.Volume ?? 0));
        }

        /// <summary>
        /// 更新脚本语言处理流程参数
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateLuaProcessParameters(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            var orderedParameters = processParameters.OrderBy(x => x.Key).Select(x => x.Value).ToList();
            schedulerModel.ind_liquid_volume = BuildMatrix(orderedParameters.Select(x => x.FirstAspirate?.Volume ?? 0).ToList());
            schedulerModel.ind_liquid_volume_II = BuildMatrix(orderedParameters.Select(x => x.SecondAspirate?.Volume ?? 0).ToList());
            schedulerModel.anneal_bool = orderedParameters.Any(x => HasAnnealValue(x.FristAnnealing) || HasAnnealValue(x.SecondAnnealing));
            schedulerModel.anneal_twice = orderedParameters.Any(x => HasAnnealValue(x.SecondAnnealing));
            schedulerModel.antisolvent = orderedParameters.Any(x => HasAntisolventValue(x));
            schedulerModel.dynamic_coating_bool = orderedParameters.Any(x => x.DispenseTime > 0);
            schedulerModel.ind_antisolvent_at_coat_time = BuildMatrix(orderedParameters
                .Select(x => HasAntisolventValue(x) ? x.Dispense_On_SpinCoater_Time : 0).ToList());
        }

        /// <summary>
        /// 判断是否包含反溶剂值
        /// </summary>
        /// <param name="parameters">参数</param>
        private static bool HasAntisolventValue(ProcessParameters parameters)
        {
            return parameters.AntisolventEnabled || parameters.DispenseTime > 0;
        }

        /// <summary>
        /// 更新吸液配置序列
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateAspirateConfigSequences(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            schedulerModel.AspirateLabWareBySequence = new Queue<string>(processParameters
                .OrderBy(x => x.Key)
                .Select(x => x.Value.FirstAspirate?.LabWare ?? string.Empty));

            schedulerModel.AspirateWellBySequence = new Queue<int>(processParameters
                .OrderBy(x => x.Key)
                .Select(x => GetSelectedWell(x.Value.FirstAspirate)));
        }

        /// <summary>
        /// 更新旋涂涂膜机等待
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateSpinCoaterWait(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            var orderedWaitTimes = processParameters.OrderBy(x => x.Key).Select(x => x.Value.SpinCoaterWait).ToList();
            bool hasAnyWait = orderedWaitTimes.Any(wait => wait > 0);
            bool isUniform = orderedWaitTimes.Distinct().Count() <= 1;

            schedulerModel.coater_wait_ind = hasAnyWait && !isUniform;
            schedulerModel.coater_wait_time = schedulerModel.coater_wait_ind ? "0" : orderedWaitTimes.FirstOrDefault().ToString();
            schedulerModel.ind_wait_time = BuildMatrix(orderedWaitTimes);
        }

        /// <summary>
        /// 更新真空干燥时序
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateVcdTiming(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            var orderedVacuumFlash = processParameters.OrderBy(x => x.Key).Select(x => x.Value.VacuumFlash).ToList();
            var vcdTimes = orderedVacuumFlash.Select(CalculateScheduledVcdTime).ToList();
            bool hasAnyVcd = orderedVacuumFlash.Any(HasVacuumFlashValue);
            bool isUniform = AreVacuumFlashUniform(orderedVacuumFlash);

            schedulerModel.VCD_bool = hasAnyVcd;
            schedulerModel.VCD_ind = hasAnyVcd && !isUniform;
            schedulerModel.VCD_time = schedulerModel.VCD_ind ? "0" : vcdTimes.FirstOrDefault().ToString();
            schedulerModel.ind_VCD_time = BuildMatrix(vcdTimes);
        }

        /// <summary>
        /// 更新退火时序
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateAnnealTiming(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            var orderedFirstAnneal = processParameters.OrderBy(x => x.Key).Select(x => x.Value.FristAnnealing).ToList();
            var orderedSecondAnneal = processParameters.OrderBy(x => x.Key).Select(x => x.Value.SecondAnnealing).ToList();
            var firstAnnealTimes = orderedFirstAnneal.Select(x => x?.AnnealTime ?? 0).ToList();
            var secondAnnealTimes = orderedSecondAnneal.Select(x => x?.AnnealTime ?? 0).ToList();
            bool hasAnyFirstAnneal = orderedFirstAnneal.Any(HasAnnealValue);
            bool hasAnySecondAnneal = orderedSecondAnneal.Any(HasAnnealValue);
            bool isFirstAnnealUniform = AreAnnealUniform(orderedFirstAnneal);
            bool isSecondAnnealUniform = AreAnnealUniform(orderedSecondAnneal);

            schedulerModel.anneal_ind = hasAnyFirstAnneal && !isFirstAnnealUniform;
            schedulerModel.anneal_time = schedulerModel.anneal_ind ? "0" : firstAnnealTimes.FirstOrDefault().ToString();
            schedulerModel.ind_anneal_time = BuildMatrix(firstAnnealTimes);

            schedulerModel.anneal_ind_II = hasAnySecondAnneal && !isSecondAnnealUniform;
            schedulerModel.anneal_time_II = schedulerModel.anneal_ind_II ? "0" : secondAnnealTimes.FirstOrDefault().ToString();
            schedulerModel.ind_anneal_time_II = BuildMatrix(secondAnnealTimes);
        }

        /// <summary>
        /// 构建矩阵
        /// </summary>
        /// <param name="values">值</param>
        private static List<List<int>> BuildMatrix(List<int> values)
        {
            var matrix = new List<List<int>>();
            int levelCount = values.Count == 0 ? 1 : (values.Count + 7) / 8;

            for (int level = 0; level < levelCount; level++)
            {
                var row = new List<int>();
                for (int position = 0; position < 8; position++)
                {
                    int sampleIndex = level * 8 + position;
                    row.Add(sampleIndex < values.Count ? values[sampleIndex] : 0);
                }
                matrix.Add(row);
            }

            return matrix;
        }

        /// <summary>
        /// 更新旋涂涂膜序列
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateSpinCoatSequences(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            schedulerModel.SpinCoterParamsBySequence = new Queue<ObservableCollection<SpinCoterParam>>(processParameters.OrderBy(x => x.Key).Select(x => CloneSpinCoterParams(x.Value.SpinCoatStart?.SpinCoterParams)));
        }

        /// <summary>
        /// 更新真空干燥序列
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="processParameters">处理流程参数</param>
        private static void UpdateVcdSequences(SchedulerParameterModel schedulerModel, Dictionary<int, ProcessParameters> processParameters)
        {
            schedulerModel.VacuumFlashBySequence = new Queue<VacuumFlashModel>(processParameters.OrderBy(x => x.Key).Select(x => CloneVacuumFlash(x.Value.VacuumFlash)));
        }

        /// <summary>
        /// 更新旋涂涂膜机参数
        /// </summary>
        /// <param name="schedulerModel">调度器模型</param>
        /// <param name="spinCoatStart">旋涂涂膜启动</param>
        private static void UpdateSpinCoterParams(SchedulerParameterModel schedulerModel, SpinCoatStartModel spinCoatStart)
        {
            schedulerModel.SpinCoterParams = CloneSpinCoterParams(spinCoatStart?.SpinCoterParams);
        }

        /// <summary>
        /// 获取选中孔位
        /// </summary>
        /// <param name="aspirateModel">吸液模型</param>
        private static int GetSelectedWell(AspirateModel aspirateModel)
        {
            if (aspirateModel?.SelectWell == null || aspirateModel.SelectWell.Count == 0)
            {
                return 0;
            }

            return aspirateModel.SelectWell.Keys.OrderBy(x => x).First();
        }

        /// <summary>
        /// 判断是否包含真空闪蒸值
        /// </summary>
        /// <param name="vacuumFlash">真空闪蒸</param>
        private static bool HasVacuumFlashValue(VacuumFlashModel vacuumFlash)
        {
            return vacuumFlash != null && (vacuumFlash.Time > 0 || vacuumFlash.Pressure > 0 || vacuumFlash.Temperature > 0);
        }

        /// <summary>
        /// 是否真空闪蒸一致
        /// </summary>
        /// <param name="vacuumFlashModels">真空闪蒸模型</param>
        private static bool AreVacuumFlashUniform(List<VacuumFlashModel> vacuumFlashModels)
        {
            if (vacuumFlashModels.Count <= 1)
            {
                return true;
            }

            var first = vacuumFlashModels[0];
            for (int i = 1; i < vacuumFlashModels.Count; i++)
            {
                var current = vacuumFlashModels[i];
                if ((first?.Time ?? 0) != (current?.Time ?? 0) || (first?.Pressure ?? 0) != (current?.Pressure ?? 0) || (first?.Temperature ?? 0) != (current?.Temperature ?? 0))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 判断是否包含退火值
        /// </summary>
        /// <param name="anneal">退火</param>
        private static bool HasAnnealValue(HotPlateModel anneal)
        {
            return anneal != null && (anneal.AnnealTime > 0 || anneal.Temperature > 0);
        }

        /// <summary>
        /// 是否退火一致
        /// </summary>
        /// <param name="annealModels">退火模型</param>
        private static bool AreAnnealUniform(List<HotPlateModel> annealModels)
        {
            if (annealModels.Count <= 1)
            {
                return true;
            }

            var first = annealModels[0];
            for (int i = 1; i < annealModels.Count; i++)
            {
                var current = annealModels[i];
                if ((first?.AnnealTime ?? 0) != (current?.AnnealTime ?? 0) || (first?.Temperature ?? 0) != (current?.Temperature ?? 0))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 克隆旋涂涂膜机参数
        /// </summary>
        /// <param name="source">来源</param>
        private static ObservableCollection<SpinCoterParam> CloneSpinCoterParams(IEnumerable<SpinCoterParam> source)
        {
            var result = new ObservableCollection<SpinCoterParam>();
            if (source == null)
            {
                return result;
            }

            foreach (var param in source)
            {
                result.Add(new SpinCoterParam
                {
                    Speed = param.Speed,
                    Time = param.Time,
                    Acc = param.Acc
                });
            }

            return result;
        }

        /// <summary>
        /// 克隆真空闪蒸
        /// </summary>
        /// <param name="source">来源</param>
        private static VacuumFlashModel CloneVacuumFlash(VacuumFlashModel source)
        {
            if (source == null)
            {
                return null;
            }

            return new VacuumFlashModel
            {
                SelectVCDId = source.SelectVCDId,
                Time = source.Time,
                Pressure = source.Pressure,
                Temperature = source.Temperature,
                IsOpenDoor = source.IsOpenDoor
            };
        }
    }
}
