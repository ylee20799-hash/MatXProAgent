using AE.MatX.Model.Models;
using AE.MatX.Model.Models.Command;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IOscillationDevice
    ///功能描述:  提供振荡设备接口的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供振荡设备接口的设备控制与状态
    /// </summary>
    public interface IOscillationDevice : ICanDeviceBase, IDeviceBuildBase
    {
        /// <summary>
        /// 振荡器启动
        /// </summary>
        /// <param name="hz">震荡频率</param>
        /// <returns></returns>
        public MethodResult<bool> Open(float hz);
        /// <summary>
        /// 振荡器停止
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> Stop();
        /// <summary>
        /// 开始加热
        /// </summary>
        /// <param name="temperature">加热温度</param>
        /// <returns></returns>
        public MethodResult<bool> StartHeat(float temperature);
        /// <summary>
        /// 停止加热
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> StopHeat();
        /// <summary>
        /// 加紧
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> Clamping();
        /// <summary>
        /// 松开
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> Release();
        /// <summary>
        /// 获取状态
        /// </summary>
        /// <returns></returns>
        public MethodResult<OscillationStatusInfo> GetStatus();
    }
}
