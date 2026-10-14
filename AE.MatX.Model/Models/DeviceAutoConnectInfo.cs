namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    DeviceAutoConnectInfo
    ///功能描述:  封装设备自动连接信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设备自动连接信息的数据及相关操作
    /// </summary>
    public class DeviceAutoConnectInfo
    {
        /// <summary>
        /// 获取或设置休眠
        /// </summary>
        public int Sleep { get; set; }
        /// <summary>
        /// 获取或设置回调
        /// </summary>
        public Action<string> Callback { get; set; }
    }
}
