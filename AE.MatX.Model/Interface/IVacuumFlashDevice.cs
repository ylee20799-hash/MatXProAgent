using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IVacuumFlashDevice
    ///功能描述:  闪蒸
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 闪蒸
    /// </summary>
    public interface IVacuumFlashDevice : IDeviceBuildBase
    {
        /// <summary>
        /// 开关舱门
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="vcdId"></param>
        /// <returns></returns>
        public MethodResult<bool> VacuumFlashDoorSwitch(bool isOpen, int vcdId);

        /// <summary>
        /// 舱门状态查询
        /// </summary>
        /// <param name="vcdId"></param>
        /// <returns></returns>
        public MethodResult<bool> VacuumFlashDoorStateQuery(int vcdId, bool isSuccess);

        /// <summary>
        /// 抽气
        /// </summary>
        /// <param name="vcdId"></param>
        /// <returns></returns>
        public MethodResult<bool> VacuumFlashPump(int vcdId);

        /// <summary>
        /// 泄压
        /// </summary>
        /// <param name="vcdId"></param>
        /// <returns></returns>
        public MethodResult<bool> VacuumFlashDecompression(int vcdId);

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="vcdId"></param>
        /// <returns></returns>
        public MethodResult<bool> VacuumFlashInit(int vcdId);

        /// <summary>
        /// 负压检测
        /// </summary>
        /// <param name="vcdId"></param>
        /// <returns></returns>
        public MethodResult<bool> VacuumFlashVacuumDetection(int vcdId, int Pressure);

        /// <summary>
        /// 温度检测
        /// </summary>
        /// <param name="vcdId"></param>
        /// <returns></returns>
        public MethodResult<bool> VacuumFlashTempDetection(int vcdId);

        /// <summary>
        /// 闪蒸执行
        /// </summary>
        /// <param name="vcdId"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> VacuumFlashExecute(int vcdId, int time, int Pressure);
    }
}
