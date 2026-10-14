using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    ILiquidDevice
    ///功能描述:  移液设备
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 移液设备
    /// </summary>
    public interface ILiquidDevice : IDeviceBuildBase
    {
        /// <summary>
        /// 获取或设置最大横向轴
        /// </summary>
        float MaxXAxis { get; }
        /// <summary>
        /// 获取或设置最大纵向轴
        /// </summary>
        float MaxYAxis { get; }
        /// <summary>
        /// 获取或设置最大垂直方向轴
        /// </summary>
        float MaxZAxis { get; }
        /// <summary>
        /// 获取或设置最大增益轴
        /// </summary>
        float MaxGAxis { get; }
        /// <summary>
        /// 获取或设置最大横向速度
        /// </summary>
        short MaxXSpeed { get; }
        /// <summary>
        /// 获取或设置最大纵向速度
        /// </summary>
        short MaxYSpeed { get; }
        /// <summary>
        /// 获取或设置最大垂直方向速度
        /// </summary>
        short MaxZSpeed { get; }
        /// <summary>
        /// 获取或设置最大增益速度
        /// </summary>
        short MaxGSpeed { get; }

        /// <summary>
        /// 获取或设置纵向轴总线
        /// </summary>
        IMotorBase[] YAxisCan { get; }
        /// <summary>
        /// 获取或设置垂直方向轴总线
        /// </summary>
        IMotorBase[] ZAxisCan { get; }
        /// <summary>
        /// 获取或设置增益轴总线
        /// </summary>
        IMotorBase[] GAxisCan { get; }
        /// <summary>
        /// 获取或设置横向轴总线
        /// </summary>
        ILineMotorBase XAxisCan { get; }

        /// <summary>
        /// X轴移动
        /// </summary>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> XAxis(float position, short velocity);
        /// <summary>
        /// Y轴移动
        /// </summary>
        /// <param name="tipIndexList"></param>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> YAxis(HashSet<int> tipIndexList, float position, short velocity);
        /// <summary>
        /// Z轴移动
        /// </summary>
        /// <param name="tipIndexList"></param>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> ZAxis(HashSet<int> tipIndexList, float position, short velocity);
        /// <summary>
        /// G轴移动
        /// </summary>
        /// <param name="tipIndexList"></param>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>
        public MethodResult<bool> GAxis(HashSet<int> tipIndexList, float position, short velocity);
        /// <summary>
        /// 获取X轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<float> GetXAxis();
        /// <summary>
        /// 获取Y轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<Dictionary<int, float>> GetYAxis();
        /// <summary>
        /// 获取Z轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<Dictionary<int, float>> GetZAxis();
        /// <summary>
        /// 获取G轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<Dictionary<int, float>> GetGAxis();
        /// <summary>
        /// 获取Y轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<Dictionary<int, float>> GetYAxis(int canId);
        /// <summary>
        /// 获取Z轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<Dictionary<int, float>> GetZAxis(int canId);
        /// <summary>
        /// 获取G轴位置
        /// </summary>
        /// <returns></returns>
        public MethodResult<Dictionary<int, float>> GetGAxis(int canId);
        /// <summary>
        /// 恢复原点
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> RestoreOrigin();
        /// <summary>
        /// 判断是否恢复原点
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> IsRestoreOrigin();
        /// <summary>
        /// Z轴刹车
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> ZAxisSwitchBrake(bool isOpen);
        /// <summary>
        /// 断电
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> PowerOff();
        /// <summary>
        /// 开关脱枪头磁铁
        /// </summary>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public MethodResult<bool> SwitchElectromagnet(bool isOpen);
        /// <summary>
        /// 移液机械臂初始化
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> LiquidInit();
        /// <summary>
        /// 获取枪头是否获取状态
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> TipState(int canid);

        /// <summary>
        /// 或者枪头的Zmove
        /// </summary>
        /// <param name="tipIndexList"></param>
        /// <param name="position"></param>
        /// <param name="velocity"></param>
        /// <returns></returns>

        public MethodResult<bool> GetTipZAxis(HashSet<int> tipIndexList, float position, short velocity);
        /// <summary>
        /// 脱枪头
        /// </summary>
        /// <returns></returns>

        public MethodResult<bool> DropTipExecute();

        /// <summary>
        /// 纵向切换轴
        /// </summary>
        /// <param name="tipIndexList">吸头索引列表</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> YTogAxis(HashSet<int> tipIndexList, float position, short velocity);

        /// <summary>
        /// 垂直方向切换轴
        /// </summary>
        /// <param name="tipIndexList">吸头索引列表</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        public MethodResult<bool> ZTogAxis(HashSet<int> tipIndexList, float position, short velocity);
    }
}
