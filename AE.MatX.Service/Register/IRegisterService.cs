using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;
using AE.MatX.Service.DataService;
using AE.MatX.Model.Models.Command;

namespace AE.MatX.Service.Register
{
    /// <summary>
    /// 定义脚本状态变更回调
    /// </summary>
    /// <param name="status">状态</param>
    public delegate void ScriptStatusChangeCallback(SystemStatus status);
    /*****************************************************************************
    ///类名称:    IRegisterService
    ///功能描述:  提供注册服务接口的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供注册服务接口的业务服务
    /// </summary>
    public interface IRegisterService
    {
        /// <summary>
        /// 获取或设置数据中心
        /// </summary>
        public DataCenter DataCenter { get; }
        /// <summary>
        /// 获取或设置用户权限
        /// </summary>
        public UserPermissions UserPermissions { get; }
        /// <summary>
        /// 获取或设置脚本管理
        /// </summary>
        public ScriptManage ScriptManage { get; }

        /// <summary>
        /// 在开始执行时触发的回调，用于通知调用者当前系统状态
        /// </summary>
        public event ScriptStatusChangeCallback StartExecutionCallback;

        /// <summary>
        /// 在停止执行时触发的回调，用于通知调用者当前系统状态
        /// </summary>
        public event ScriptStatusChangeCallback StopExecutionCallback;

        /// <summary>
        /// 在暂停执行时触发的回调，用于通知调用者当前系统状态
        /// </summary>
        public event ScriptStatusChangeCallback PauseExecutionCallback;


        /// <summary>
        /// 通知执行上方回调事件的订阅者
        /// </summary>
        public event ScriptStatusChangeCallback? ExecutionOverCallback;
        /// <summary>
        /// 通知继续执行回调事件的订阅者
        /// </summary>
        public event ScriptStatusChangeCallback? ContinueExecutionCallback;
        /// <summary>
        /// 初始化主环境，设置必要的执行条件
        /// </summary>
        public void MainInitialize();

        /// <summary>
        /// 在后台初始化主环境；失败返回具体原因，允许重试。
        /// </summary>
        public Task<MethodResult<bool>> MainInitializeAsync();

        /// <summary>
        /// 继续运行脚本
        /// </summary>
        public void ContinueExecution();
        /// <summary>异常未处理时重新展示请求，不允许普通继续绕过确认。</summary>
        public MethodResult<bool> TryContinueExecution();
        public event Action<ActionRecoveryRequest>? ActionRecoveryRequested;
        public IReadOnlyList<ActionRecoveryRequest> GetPendingActionRecoveries();
        /// <summary>
        /// 停止当前执行的操作，清理并释放相关资源
        /// </summary>
        public void StopExecution();

        /// <summary>
        /// 暂停当前执行的操作，以便于稍后恢复
        /// </summary>
        public void PauseExecution();

        /// <summary>
        /// 开始执行给定的代码
        /// </summary>
        /// <param name="code">要执行的代码</param>
        public void StartExecution(string code);

        /// <summary>
        /// 节点通过运行门禁后通知其Uid。
        /// </summary>
        public event Action<string>? NodeExecuting;

        /// <summary>
        /// 当前执行结束时通知成功状态及具体结果。
        /// </summary>
        public event Action<bool, string>? ExecutionFinished;

        /// <summary>
        /// 无设备动作地检查完整配液流程的未完成项。
        /// </summary>
        public MethodResult<bool> CheckSolutionPreparationReadiness();

        /// <summary>
        /// 执行完整配液流程；阶段0准备、1配液、2封膜、3振荡、4完成。
        /// 预检未通过时不执行设备动作，也不报告后续阶段。
        /// </summary>
        public Task<MethodResult<bool>> ExecuteSolutionPreparationAsync(string dispensingCode, float temperature, int speed, int duration, IProgress<int> progress);
        /// <summary>
        /// 移动Arm
        /// </summary>
        /// <param name="armType"></param>
        /// <param name="armMoveLocation"></param>
        /// <param name="value"></param>
        /// <param name="tips"></param>
        public void MoveArm(ArmType armType, ArmMoveLocation armMoveLocation, float value, HashSet<int> tips = null);

        /// <summary>
        /// 设置抓手单轴使能状态，当前PLC地址为联调占位。
        /// </summary>
        public Task<MethodResult<bool>> SetGripperAxisEnabled(ArmMoveLocation axis, bool enabled);

        /// <summary>
        /// 获取系统状态
        /// </summary>
        /// <returns></returns>
        public SystemStatus GetSystemStatus();
        /// <summary>
        /// 设备初始化
        /// </summary>
        /// <returns></returns>
        public Task<MethodResult<bool>> InitDevice();

        /// <summary>
        /// 保存脚本
        /// </summary>
        /// <param name="id">标识</param>
        /// <param name="scriptName">脚本名称</param>
        /// <param name="scriptType">脚本类型</param>
        /// <param name="content">内容</param>
        public MethodResult<ScriptEntity> SaveScript(string id, string scriptName, ScriptType scriptType, ScriptSaveInfo content);
        /// <summary>
        /// 保存作为脚本
        /// </summary>
        /// <param name="scriptName">脚本名称</param>
        /// <param name="scriptType">脚本类型</param>
        /// <param name="content">内容</param>
        public MethodResult<ScriptEntity> SaveAsScript(string scriptName, ScriptType scriptType, ScriptSaveInfo content);
        /// <summary>
        /// 导入脚本
        /// </summary>
        /// <param name="namePath">名称路径</param>
        public MethodResult<ScriptSaveInfo> ImportScript(string namePath);
        /// <summary>
        /// 导出脚本
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="content">内容</param>
        public MethodResult<bool> ExportScript(string name, ScriptSaveInfo content);
        /// <summary>
        /// 位置显示
        /// </summary>
        /// <param name="armType">机械臂类型</param>
        /// <param name="callback">回调</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        /// <param name="tipIndex">吸头索引</param>
        public void LocationShow(ArmType armType, Action<ArmLocationModel> callback,
            CancellationToken cancellationToken, int tipIndex = 0);
    }
}
