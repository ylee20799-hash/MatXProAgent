using AE.MatX.Model.Models;

namespace AE.MatX.Service.DeviceService
{
    /*****************************************************************************
    ///类名称:    IGripperService
    ///功能描述:  提供夹爪服务接口的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供夹爪服务接口的业务服务
    /// </summary>
    public interface IGripperService
    {

        /// <summary>
        /// 抓手机械臂移动执行
        /// </summary>
        /// <param name="labWareName"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> MoveArmExecute(string labWareName);

        /// <summary>
        /// 抓手机械臂抓手获取
        /// </summary>
        /// <param name="gripperType"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> GetFingersExecute(string gripperType);

        /// <summary>
        /// 抓手机械臂抓手丢弃
        /// </summary>
        /// <returns></returns>
        public Task<MethodResult<bool>> DropFingersExecute();

        /// <summary>
        /// 抓手机械臂转移执行
        /// </summary>
        /// <param name="pickUpPosition"></param>
        /// <param name="pickUpTtype"></param>
        /// <param name="pickUpPoint"></param>
        /// <param name="placeMentPosition"></param>
        /// <param name="placeMentTtype"></param>
        /// <param name="placeMentPoint"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> TransferExecute(string pickUpPosition, string pickUpTtype, int pickUpPoint, string placeMentPosition, string placeMentTtype, int placeMentPoint);
        /// <summary>
        /// 抓手机械臂初始化
        /// </summary>
        /// <returns></returns>
        public Task<MethodResult<bool>> GripperServiceInit();
    }
}
