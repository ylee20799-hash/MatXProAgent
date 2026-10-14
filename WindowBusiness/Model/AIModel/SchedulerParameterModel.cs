using System.Collections.Generic;
using AE.MatX.Model.Models.Command;
using System.Collections.ObjectModel;

namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    SchedulerParameterModel
    ///功能描述:  提供调度器参数模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供调度器参数模型的模型的数据与状态
    /// </summary>
    public class SchedulerParameterModel
    {
        /// <summary>
        /// 获取或设置数量所属玻璃
        /// </summary>
        public string num_of_glass { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置载具等级
        /// </summary>
        public string carrier_level { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置吸头样式无符号长整型
        /// </summary>
        public string tip_style_ul { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置液体区域
        /// </summary>
        public string liquid_zone { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置涂膜机等待时间
        /// </summary>
        public string coater_wait_time { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置涂膜时间
        /// </summary>
        public string coat_time { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置退火时间
        /// </summary>
        public string anneal_time { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置温度
        /// </summary>
        public string temperature { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置液体类别
        /// </summary>
        public string liquidclass { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置液体体积
        /// </summary>
        public string liquid_volume { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置真空干燥时间
        /// </summary>
        public string VCD_time { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置退火时间次级索引
        /// </summary>
        public string anneal_time_II { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置吸头样式无符号长整型次级索引
        /// </summary>
        public string tip_style_ul_II { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置液体区域次级索引
        /// </summary>
        public string liquid_zone_II { get; set; } = string.Empty;
        /// <summary>
        /// 获取或设置液体体积次级索引
        /// </summary>
        public string liquid_volume_II { get; set; } = string.Empty;

        /// <summary>
        /// 获取或设置涂膜机等待时间
        /// </summary>
        public string coater_waiting_time
        {
            get => coater_wait_time;
            set => coater_wait_time = value;
        }

        /// <summary>
        /// 获取或设置涂膜时间
        /// </summary>
        public string coating_time
        {
            get => coat_time;
            set => coat_time = value;
        }

        /// <summary>
        /// 获取或设置加热时间
        /// </summary>
        public string heating_time
        {
            get => anneal_time;
            set => anneal_time = value;
        }

        /// <summary>
        /// 获取或设置涂膜机等待索引
        /// </summary>
        public bool coater_wait_ind { get; set; }
        /// <summary>
        /// 获取或设置涂膜索引
        /// </summary>
        public bool coat_ind { get; set; }
        /// <summary>
        /// 获取或设置真空干燥布尔值
        /// </summary>
        public bool VCD_bool { get; set; } = true;
        /// <summary>
        /// 获取或设置真空干燥索引
        /// </summary>
        public bool VCD_ind { get; set; }
        /// <summary>
        /// 获取或设置退火索引
        /// </summary>
        public bool anneal_ind { get; set; }
        /// <summary>
        /// 获取或设置退火索引次级索引
        /// </summary>
        public bool anneal_ind_II { get; set; }
        /// <summary>
        /// 获取或设置退火布尔值
        /// </summary>
        public bool anneal_bool { get; set; }
        /// <summary>
        /// 获取或设置退火两次
        /// </summary>
        public bool anneal_twice { get; set; }
        /// <summary>
        /// 获取或设置反溶剂
        /// </summary>
        public bool antisolvent { get; set; }
        /// <summary>
        /// 获取或设置动态涂膜布尔值
        /// </summary>
        public bool dynamic_coating_bool { get; set; }

        /// <summary>
        /// 获取或设置索引等待时间
        /// </summary>
        public List<List<int>> ind_wait_time { get; set; } = new();
        /// <summary>
        /// 获取或设置索引涂膜时间
        /// </summary>
        public List<List<int>> ind_coat_time { get; set; } = new();
        /// <summary>
        /// 获取或设置索引真空干燥时间
        /// </summary>
        public List<List<int>> ind_VCD_time { get; set; } = new();
        /// <summary>
        /// 获取或设置索引退火时间
        /// </summary>
        public List<List<int>> ind_anneal_time { get; set; } = new();
        /// <summary>
        /// 获取或设置索引退火时间次级索引
        /// </summary>
        public List<List<int>> ind_anneal_time_II { get; set; } = new();
        /// <summary>
        /// 获取或设置索引液体体积
        /// </summary>
        public List<List<int>> ind_liquid_volume { get; set; } = new();
        /// <summary>
        /// 获取或设置索引液体体积次级索引
        /// </summary>
        public List<List<int>> ind_liquid_volume_II { get; set; } = new();
        /// <summary>
        /// 获取或设置索引反溶剂位置涂膜时间
        /// </summary>
        public List<List<int>> ind_antisolvent_at_coat_time { get; set; } = new();

        /// <summary>
        /// 获取或设置吸液体积按序列
        /// </summary>
        public Queue<int> AspirateVolumesBySequence { get; set; } = new();
        /// <summary>
        /// 获取或设置吸液实验器皿按序列
        /// </summary>
        public Queue<string> AspirateLabWareBySequence { get; set; } = new();
        /// <summary>
        /// 获取或设置吸液孔位按序列
        /// </summary>
        public Queue<int> AspirateWellBySequence { get; set; } = new();
        /// <summary>
        /// 获取或设置分液体积按序列
        /// </summary>
        public Queue<int> DispenseVolumesBySequence { get; set; } = new();
        /// <summary>
        /// 获取或设置旋涂涂膜机参数按序列
        /// </summary>
        public Queue<ObservableCollection<SpinCoterParam>> SpinCoterParamsBySequence { get; set; } = new();
        /// <summary>
        /// 获取或设置真空闪蒸按序列
        /// </summary>
        public Queue<VacuumFlashModel> VacuumFlashBySequence { get; set; } = new();
        /// <summary>
        /// 获取或设置旋涂涂膜机参数
        /// </summary>
        public ObservableCollection<SpinCoterParam> SpinCoterParams { get; set; } = new();
    }
}
