using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Model.Interface;

namespace AE.MatX.Communicate
{
    /*****************************************************************************
    ///类名称:    ICommunicateService
    ///功能描述:  提供通信服务接口的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供通信服务接口的业务服务
    /// </summary>
    public interface ICommunicateService
    {
        /// <summary>
        /// 初始化设备及其通信连接
        /// </summary>
        MethodResult<bool> DeviceInitialize();
        /// <summary>
        /// 按设备类型获取设备集合
        /// </summary>
        /// <param name="deviceType">设备类型</param>
        MethodResult<List<IDeviceBase>> GetDevicesByType(DeviceType deviceType);
    }
}
