using System.Collections.ObjectModel;

namespace WindowBusiness.Model.LabWareDropHelerModel
{
    /*****************************************************************************
    ///类名称:    PlateModel
    ///功能描述:  提供孔板模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供孔板模型的模型的数据与状态
    /// </summary>
    public class PlateModel : BindableBase
    {
        public int LayoutVersion { get; set; }

        public Dictionary<string, AE.MatX.Model.Models.WorkTableReference> CalibrationReferences { get; set; } = new();

        /// <summary>
        /// 保存名称
        /// </summary>
        private string name;
        /// <summary>
        /// 保存或提供名称
        /// </summary>
        public string Name
        {
            get => name;
            set => SetProperty(ref name, value);
        }
        /// <summary>
        /// 保存实验器皿模型
        /// </summary>
        private ObservableCollection<LabwareModel> labwareModels = new();

        /// <summary>
        /// 获取或设置实验器皿模型
        /// </summary>
        public ObservableCollection<LabwareModel> LabwareModels
        {
            get => labwareModels;
            set => SetProperty(ref labwareModels, value);
        }
    }
}
