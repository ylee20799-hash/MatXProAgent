using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;

namespace AE.MatX.Service.DeviceService
{
    /*****************************************************************************
    ///类名称:    ILiquidService
    ///功能描述:  提供液体服务接口的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供液体服务接口的业务服务
    /// </summary>
    public interface ILiquidService
    {
        /// <summary>
        /// 获取Tip
        /// </summary>
        /// <param name="tipIndexList"></param>
        /// <param name="tipTypes"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> GetTipExecute(HashSet<int> TipChannels, string tipTypes);

        /// <summary>
        /// 丢弃Tip
        /// </summary>
        /// <returns></returns>
        public Task<MethodResult<bool>> DropTipExecute();

        /// <summary>
        /// 吸液操作
        /// </summary>
        /// <param name="labWare"></param>
        /// <param name="liquidClass"></param>
        /// <param name="tipIndexList"></param>
        /// <param name="volumes"></param>
        /// <param name="selectWell">相应孔对应的吸液次数</param>
        /// <param name="wellOffset"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> AspirateExecute(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode);//是否多吸类型

        /// <summary>
        /// 喷液操作
        /// </summary>
        /// <param name="labWare"></param>
        /// <param name="liquidClass"></param>
        /// <param name="tipIndexList"></param>
        /// <param name="volumes"></param>
        /// <param name="selectWell">相应孔对应的吸液次数</param>
        /// <param name="wellOffset"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> DispenseExecute(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode);

        /// <summary>
        /// 润洗操作
        /// </summary>
        /// <param name="labWare"></param>
        /// <param name="liquidClass"></param>
        /// <param name="tipIndexList"></param>
        /// <param name="volumes"></param>
        /// <param name="selectWell"></param>
        /// <param name="wellOffset"></param>
        /// <param name="mixCount"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> MixExecute(string labWare, string liquidClass, HashSet<int> TipChannels, IList<int> volumes, int volume, Dictionary<int, int> selectWell, int wellOffset, InputMode inputMode, int mixCount);

        /// <summary>
        /// 移液机械臂移动操作
        /// </summary>
        /// <param name="labWare"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> MoveArmExecute(string labWare);
        /// <summary>
        /// 移液机械臂初始化
        /// </summary>
        /// <returns></returns>
        public Task<MethodResult<bool>> LiquidServiceInit();

        /// <summary>
        /// 气吹机械臂移动
        /// </summary>
        /// <returns></returns>
        public  Task<MethodResult<bool>> AirBlowMoveArmExecute();

        /// <summary>
        /// 统一初始化设备
        /// </summary>
        /// <returns></returns>
        public Task<MethodResult<bool>> InitDeviceExecute();
    }
}
