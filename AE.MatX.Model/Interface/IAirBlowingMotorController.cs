using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IAirBlowingMotorController
    ///功能描述:  吹气电缸设备控制器
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 吹气电缸设备控制器
    /// </summary>
    public interface IAirBlowingMotorController : IDeviceBuildBase
    {
        /// <summary>
        /// 获取或设置长度
        /// </summary>
        int Length { get; }
        /// <summary>
        /// 获取或设置 索引器
        /// </summary>
        /// <param name="index">索引</param>
        IAirBlowingMotorDevice this[int index] { get; }
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="createDevice">创建设备</param>
        void Init(Func<IList<IAirBlowingMotorDevice>> createDevice);
        /// <summary>
        /// 气体吹气电机移动
        /// </summary>
        /// <param name="airBlowingId">气体吹气标识</param>
        /// <param name="time">时间</param>
        public Task<MethodResult<bool>> AirBlowMotorMove(int airBlowingId, int time = 1);
    }
}
