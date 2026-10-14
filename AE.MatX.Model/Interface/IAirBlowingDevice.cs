using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IAirBlowingDevice
    ///功能描述:  气吹开关控制接口
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 气吹开关控制接口
    /// </summary>
    public interface IAirBlowingDevice : IDeviceBuildBase
    {
        /// <summary>
        /// 气吹编号ID
        /// </summary>
        public int AirBlowingId { get; }

        /// <summary>
        /// 开关
        /// </summary>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public MethodResult<bool> Switch(bool isOpen, int airBlowingId);

        /// <summary>
        /// 气体吹气
        /// </summary>
        /// <param name="airBlowingId">气体吹气标识</param>
        /// <param name="time">时间</param>
        public Task<MethodResult<bool>> AirBlowing(int airBlowingId, int time);
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <param name="time">时间</param>
        /// <param name="airBlowingId">气体吹气标识</param>
        MethodResult<bool> SetTime(short time, int airBlowingId);
    }
}
