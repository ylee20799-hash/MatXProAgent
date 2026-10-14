using System.Collections.ObjectModel;

namespace AE.MatX.Model.Models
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
    public class PlateModel 
    {
       
        /// <summary>
        /// 保存或提供名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置实验器皿模型
        /// </summary>
        public ObservableCollection<LabwareModel> LabwareModels { get; set; }

    }
}
