namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    ArmLocationModel
    ///功能描述:  提供机械臂位置模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供机械臂位置模型的模型的数据与状态
    /// </summary>
    public class ArmLocationModel
    {
        /// <summary>
        /// 获取或设置横向
        /// </summary>
        public float X { get; set; }
        /// <summary>
        /// 获取或设置纵向
        /// </summary>
        public float Y { get; set; }
        /// <summary>
        /// 获取或设置垂直方向
        /// </summary>
        public float Z { get; set; }
        /// <summary>
        /// 获取或设置半径
        /// </summary>
        public float R { get; set; }
        /// <summary>
        /// 获取或设置增益
        /// </summary>
        public float G { get; set; }
    }
}
