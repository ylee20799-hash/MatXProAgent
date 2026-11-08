using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using AE.MatX.Model.Models.Command;
using WindowBusiness.Model.LogicCommandsModel;

namespace WindowBusiness.Model.AIModel
{
            
    /*****************************************************************************
    ///类名称:    ProcessParameters
    ///功能描述:  封装处理流程参数的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装处理流程参数的数据及相关操作
    /// </summary>
    public class ProcessParameters:BindableBase
    {

        /// <summary>
        /// 保存首项吸液
        /// </summary>
        private AspirateModel firstAspirate;
        /// <summary>
        /// 获取或设置首项吸液
        /// </summary>
        public AspirateModel FirstAspirate
        {
            get => firstAspirate;
            set => SetProperty(ref firstAspirate, value);
        }

        /// <summary>
        /// 保存首项分液
        /// </summary>
        private DispenseModel firstDispense;
        /// <summary>
        /// 获取或设置首项分液
        /// </summary>
        public DispenseModel FirstDispense
        {
            get => firstDispense;
            set => SetProperty(ref firstDispense, value);
        }

        /// <summary>
        /// 保存旋涂涂膜机等待
        /// </summary>
        private int spinCoaterWait;
        /// <summary>
        /// 获取或设置旋涂涂膜机等待
        /// </summary>
        public int SpinCoaterWait
        {
            get => spinCoaterWait;
            set => SetProperty(ref spinCoaterWait, value);
        }

        /// <summary>
        /// 保存旋涂涂膜启动
        /// </summary>
        private SpinCoatStartModel spinCoatStart;
        /// <summary>
        /// 获取或设置旋涂涂膜启动
        /// </summary>
        public SpinCoatStartModel SpinCoatStart
        {
            get => spinCoatStart;
            set => SetProperty(ref spinCoatStart, value);
        }

        /// <summary>
        /// 保存第二项吸液
        /// </summary>
        private AspirateModel secondAspirate;
        /// <summary>
        /// 获取或设置第二项吸液
        /// </summary>
        public AspirateModel SecondAspirate
        {
            get => secondAspirate;
            set => SetProperty(ref secondAspirate, value);
        }

        /// <summary>
        /// 保存分液响应旋涂涂膜机时间
        /// </summary>
        private int dispense_On_SpinCoater_Time; 
        /// <summary>
        /// 获取或设置分液响应旋涂涂膜机时间
        /// </summary>
        public int Dispense_On_SpinCoater_Time
        {
            get => dispense_On_SpinCoater_Time;
            set => SetProperty(ref dispense_On_SpinCoater_Time, value);
        }

        /// <summary>
        /// 保存反溶剂分液
        /// </summary>
        private DispenseModel antisolvent_Dispense;
        /// <summary>
        /// 获取或设置反溶剂分液
        /// </summary>
        public DispenseModel Antisolvent_Dispense //Antisolvent_Dispense
        {
            get => antisolvent_Dispense;
            set => SetProperty(ref antisolvent_Dispense, value);
        }

        /// <summary>
        /// 保存真空闪蒸
        /// </summary>
        private VacuumFlashModel vacuumFlash;
        /// <summary>
        /// 获取或设置真空闪蒸
        /// </summary>
        public VacuumFlashModel VacuumFlash
        {
            get => vacuumFlash;
            set => SetProperty(ref vacuumFlash, value);
        }

        /// <summary>
        /// 保存首项退火
        /// </summary>
        private HotPlateModel fristAnnealing;
        /// <summary>
        /// 获取或设置首项退火
        /// </summary>
        public HotPlateModel FristAnnealing
        {
            get => fristAnnealing;
            set => SetProperty(ref fristAnnealing, value);
        }

        /// <summary>
        /// 保存第二项退火
        /// </summary>
        private HotPlateModel secondAnnealing;
        /// <summary>
        /// 获取或设置第二项退火
        /// </summary>
        public HotPlateModel SecondAnnealing
        {
            get => secondAnnealing;
            set => SetProperty(ref secondAnnealing, value);
        }

        /// <summary>
        /// 保存新版 Excel 模板参数，不改变执行逻辑
        /// </summary>
        public int DispenseTime { get; set; }
        public bool CoverEnabled { get; set; }
        public bool VcdEnabled { get; set; }
        public bool AntisolventEnabled { get; set; }
        public bool FirstAnnealingEnabled { get; set; }
        public bool SecondAnnealingEnabled { get; set; }
        public decimal DispenseHeight { get; set; }
        public decimal DispenseSpeed { get; set; }
        public string AspirateLabwareName { get; set; } = string.Empty;
        public string DestinationLabware { get; set; } = string.Empty;
        public int DestinationWell { get; set; }
        public List<RecipeSourceParameter> RecipeSources { get; set; } = new();

        public class RecipeSourceParameter
        {
            public string Name { get; set; } = string.Empty;
            public string Labware { get; set; } = string.Empty;
            public int Well { get; set; }
            public decimal Volume { get; set; }
        }

        /// <summary>
        /// 获取已实例化属性
        /// </summary>
        public Tuple< List<string>, ProcessParameters> GetInstantiatedProperties()
        {
            int count = 0; var instantiated = new List<string>();
            var instantiatedParameters = new ProcessParameters();
            if (FirstAspirate != null)
            {
                instantiatedParameters.FirstAspirate = FirstAspirate; instantiated.Add(nameof(FirstAspirate));
            }
            if (FirstDispense != null)
            {
                instantiatedParameters.FirstDispense = FirstDispense; instantiated.Add(nameof(FirstDispense));
            }
            if (SpinCoaterWait != 0)
            {
                instantiatedParameters.SpinCoaterWait = SpinCoaterWait; instantiated.Add(nameof(SpinCoaterWait));
            }
            if (SpinCoatStart != null)
            {
                instantiatedParameters.SpinCoatStart = SpinCoatStart; instantiated.Add(nameof(SpinCoatStart));
            }
            if (SecondAspirate != null)
            {
                instantiatedParameters.SecondAspirate = SecondAspirate; instantiated.Add(nameof(SecondAspirate));
            }
            if (Dispense_On_SpinCoater_Time != 0)
            {
                instantiatedParameters.Dispense_On_SpinCoater_Time = Dispense_On_SpinCoater_Time; instantiated.Add(nameof(Dispense_On_SpinCoater_Time));
            }
            if (Antisolvent_Dispense!= null)
            {
                instantiatedParameters.Antisolvent_Dispense = Antisolvent_Dispense; instantiated.Add(nameof(Antisolvent_Dispense));
            }
            if (VacuumFlash != null)
            {
                instantiatedParameters.VacuumFlash = VacuumFlash; instantiated.Add(nameof(VacuumFlash));
            }
            if (FristAnnealing != null)
            {
                instantiatedParameters.FristAnnealing = FristAnnealing; instantiated.Add(nameof(FristAnnealing));
            }
            if (SecondAnnealing != null)
            {
                instantiatedParameters.SecondAnnealing = SecondAnnealing; instantiated.Add(nameof(SecondAnnealing));
            }
            return Tuple.Create(instantiated, instantiatedParameters);
        }
    }
}
