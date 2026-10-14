namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    DefineType
    ///功能描述:  定义定义类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义定义类型的可选取值
    /// </summary>
    public enum DefineType
    {
        /// <summary>
        /// 表示类型总线选项
        /// </summary>
        TYPE_CAN = 0,
        /// <summary>
        /// 表示类型灵活数据速率总线选项
        /// </summary>
        TYPE_CANFD = 1,
        /// <summary>
        /// 表示周立功总线云端选项
        /// </summary>
        ZCAN_CLOUD = 46,
        /// <summary>
        /// 表示周立功总线通用串行总线适配器1选项
        /// </summary>
        ZCAN_USBCAN1 = 3,
        /// <summary>
        /// 表示周立功总线通用串行总线适配器2选项
        /// </summary>
        ZCAN_USBCAN2 = 4,
        /// <summary>
        /// 表示周立功总线以太网数据报总线选项
        /// </summary>
        ZCAN_CANETUDP = 12,
        /// <summary>
        /// 表示周立功总线以太网总线适配器选项
        /// </summary>
        ZCAN_CANETTCP = 17,
        /// <summary>
        /// 表示周立功总线通用串行总线适配器事件参数无符号参数选项
        /// </summary>
        ZCAN_USBCAN_E_U = 20,
        /// <summary>
        /// 表示周立功总线计算机接口参数9110索引选项
        /// </summary>
        ZCAN_PCIe_9110I = 28,
        /// <summary>
        /// 表示周立功总线通用串行总线适配器2事件参数无符号参数选项
        /// </summary>
        ZCAN_USBCAN_2E_U = 21,
        /// <summary>
        /// 表示周立功总线无线总线适配器传输控制协议选项
        /// </summary>
        ZCAN_CANWIFI_TCP = 25,
        /// <summary>
        /// 表示周立功总线灵活数据速率总线适配器200无符号参数选项
        /// </summary>
        ZCAN_USBCANFD_200U = 41,
        /// <summary>
        /// 表示周立功总线灵活数据速率总线适配器最小选项
        /// </summary>
        ZCAN_USBCANFD_MINI = 43,
        /// <summary>
        /// 表示周立功总线灵活数据速率总线适配器100无符号参数选项
        /// </summary>
        ZCAN_USBCANFD_100U = 42,
        /// <summary>
        /// 表示周立功总线高速扩展总线适配器100无符号参数选项
        /// </summary>
        ZCAN_PCIECANFD_100U = 38,
        /// <summary>
        /// 表示周立功总线高速扩展总线适配器200无符号参数选项
        /// </summary>
        ZCAN_PCIECANFD_200U = 39,
        /// <summary>
        /// 表示周立功总线高速扩展总线适配器400无符号参数选项
        /// </summary>
        ZCAN_PCIECANFD_400U = 40,
    };
}
