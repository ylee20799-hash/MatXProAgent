namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    LabwareModel
    ///功能描述:  提供实验器皿模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供实验器皿模型的模型的数据与状态
    /// </summary>
    public class LabwareModel
    {
        /// <summary>
        /// 保存或提供类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 获取或设置工具吸头
        /// </summary>
        public string ToolTip { get; set; }
        /// <summary>
        /// 获取或设置位置
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// 保存或提供名称
        /// </summary>
        public string Name { get; set; }

        public string LabwareInstanceId { get; set; }
    }
}
