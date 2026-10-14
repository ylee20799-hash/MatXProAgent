namespace WindowBusiness.Model.LabWareModel
{
    /*****************************************************************************
    ///类名称:    OneWellPlateModel
    ///功能描述:  提供一孔位孔板模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供一孔位孔板模型的模型的数据与状态
    /// </summary>
    public class OneWellPlateModel : WellPlateModel
    {
        /// <summary>
        /// 初始化一孔位孔板模型的新实例
        /// </summary>
        public OneWellPlateModel() 
        {
            Width = 80;
            Height = 80;
        }
    }
}
