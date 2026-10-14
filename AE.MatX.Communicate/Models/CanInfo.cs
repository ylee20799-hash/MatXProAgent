using AE.MatX.Model.Models;
using AE.MatX.Communicate.CAN.ZLG;

namespace AE.MatX.Communicate.Models
{
    /*****************************************************************************
    ///类名称:    CanInfo
    ///功能描述:  封装总线信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装总线信息的数据及相关操作
    /// </summary>
    public class CanInfo
    {
        /// <summary>
        /// 获取或设置总线
        /// </summary>
        public IZlgCanDevice CAN { get; set; }
        /// <summary>
        /// 获取或设置设备信息
        /// </summary>
        public CanDeviceInfo DeviceInfo { get; set; }
    }
}
