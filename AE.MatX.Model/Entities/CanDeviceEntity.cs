using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    CanDeviceEntity
    ///功能描述:  CAN设备配置
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// CAN设备配置
    /// </summary>
    [SugarTable("CanDevice")]
    public class CanDeviceEntity
    {
        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        /// <summary>
        /// Can设备ID
        /// </summary>
        [SugarColumn(ColumnDescription = "Can设备ID")]
        public int CanDeviceId { get; set; }

        /// <summary>
        /// CanID
        /// </summary>
        [SugarColumn(ColumnDescription = "CanID")]
        public int CanId { get; set; }
        /// <summary>
        /// CAN设备类型（对应 CanDeviceType 枚举）
        /// 1. 抓手机器臂 X 轴
        /// 2. 抓手机器臂 Y 轴
        /// 3. 抓手机器臂 Z 轴
        /// 4. 抓手机器臂 G 轴
        /// 5. 抓手机器臂 R 轴
        /// 6. 移液机器臂 X 轴
        /// 7. 移液机器臂 Y 轴
        /// 8. 移液机器臂 Z 轴
        /// 9. 移液机器臂 G 轴
        /// 10. 内部氛围灯
        /// 11. 呼吸灯
        /// 12. 蜂鸣器
        /// 13. 振荡器
        /// 14. 气吹电缸
        /// </summary>
        [SugarColumn(ColumnDescription = "1.抓手机器臂X轴 2.抓手机器臂Y轴 3.抓手机器臂Z轴 4.抓手机器臂G轴 5.抓手机器臂R轴 6.移液机器臂X轴 7.移液机器臂Y轴 8.移液机器臂Z轴 9.移液机器臂G轴 10.内部氛围灯 11.呼吸灯 12.蜂鸣器 13.振荡器 14.气吹电缸")]
        public CanDeviceType CanDeviceType { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [SugarColumn(ColumnDescription = "设备名称")]
        public string? DeviceName { get; set; }

        /// <summary>
        /// 设备索引，用于相同类型多个设备的排序
        /// </summary>
        [SugarColumn(ColumnDescription = "设备索引，用于相同类型多个设备的排序", DefaultValue = "0")]
        public int Index { get; set; }
    }
}
