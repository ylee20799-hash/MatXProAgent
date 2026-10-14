using AE.MatX.Model.Enums;
using AE.MatX.Model.Entities;

namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    CommunicateDeviceInfo
    ///功能描述:  封装通信设备信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装通信设备信息的数据及相关操作
    /// </summary>
    public class CommunicateDeviceInfo : CommunicateConfigEntity
    {
        /// <summary>
        /// 设备类型
        /// </summary>
        public DeviceType Type { get; set; }
        /// <summary>
        /// 获取或设置索引
        /// </summary>
        public int Index { get; set; }
    }
}
