using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Model.Interface;

namespace AE.MatX.Service.DeviceService
{
    /*****************************************************************************
    ///类名称:    ICollisionAvoidanceManager
    ///功能描述:  定义碰撞避障管理器接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义碰撞避障管理器接口的操作约定
    /// </summary>
    public interface ICollisionAvoidanceManager
    {
        /// <summary>占用单臂完整业务，安全的另一臂仍可并行。</summary>
        Task<MethodResult<bool>> ExecuteBusinessAsync(ArmType arm, Func<Task<MethodResult<bool>>> execute);
        void ThrowIfBusinessInvalid();
        void InvalidatePendingMoves();
        /// <summary>只检查运动故障，不清除故障或下发设备指令。</summary>
        bool HasRecoveryBlock { get; }
        MethodResult<bool> ExecuteInitialization(ArmType arm, Func<MethodResult<bool>> initialize);
        Task<MethodResult<bool>> ExecuteInitializationAsync(ArmType[] arms, Func<Task<MethodResult<bool>>> initialize);

        /// <summary>设置抓手外围业务锁，避让使用非阻塞入口。</summary>
        void SetGripperOperationScope(Func<IDisposable> acquireGripperOperationScope, Func<IDisposable?>? tryAcquireGripperOperationScope = null);
        /// <summary>
        /// 检查碰撞风险
        /// </summary>
        /// <param name="liquidDevice">液体设备</param>
        /// <param name="gripperDevice">夹爪设备</param>
        /// <param name="moveArm">移动机械臂</param>
        /// <param name="TargetPosition">目标位置</param>
        /// <param name="liquidAxisFunc">液体轴函数</param>
        /// <param name="gripperAxisFunc">夹爪轴函数</param>
        MethodResult<bool> CheckCollisionRisk(ILiquidDevice liquidDevice, IGripperDevice gripperDevice, ArmType moveArm, float TargetPosition, Func<float, short, MethodResult<bool>> liquidAxisFunc, Func<float, short, MethodResult<bool>> gripperAxisFunc);
        /// <summary>
        /// 检查碰撞风险包含重试
        /// </summary>
        /// <param name="liquidDevice">液体设备</param>
        /// <param name="gripperDevice">夹爪设备</param>
        /// <param name="moveArm">移动机械臂</param>
        /// <param name="TargetPosition">目标位置</param>
        /// <param name="liquidAxisFunc">液体轴函数</param>
        /// <param name="gripperAxisFunc">夹爪轴函数</param>
        /// <param name="maxRetries">最大重试</param>
        public MethodResult<bool> CheckCollisionRiskWithRetry(ILiquidDevice liquidDevice, IGripperDevice gripperDevice, ArmType moveArm, float TargetPosition, Func<float, short, MethodResult<bool>> liquidAxisFunc, Func<float, short, MethodResult<bool>> gripperAxisFunc, int maxRetries = 3);
    }
}
