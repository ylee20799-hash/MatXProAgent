using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    DeviceFactoryEntity
    ///功能描述:  网络通信表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 网络通信表
    /// </summary>
    [SugarTable("DeviceFactory")]
    public class DeviceFactoryEntity
    {
        /// <summary>
        /// 设备类型
        /// </summary>
        [SugarColumn(ColumnDescription = "0.无|1.封膜仪|2.气吹|3.摄像拍照灯|4.闪蒸仪|5.旋涂仪|6.氛围真空泵|7.旋涂仪侧吹|8.气吹电缸|9.内部氛围灯|10.呼吸灯|11.蜂鸣|12.抓手器械臂|13.移液器械臂|14.振荡器|15.相机")]
        public FactoryDeviceType DeviceType { get; set; }

        /// <summary>
        /// 模块    
        /// </summary>
        [SugarColumn(ColumnDescription = "模块键", Length = 50)]
        public string ModuleKey { get; set; }
        /// <summary>
        /// 索引
        /// </summary>
        [SugarColumn(ColumnDescription = "索引,主要用于同一类型多个设备使用，0为缺省时的配置", DefaultValue = "0")]
        public int Index { get; set; }
    }
}
