using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare.CanDevice
{
    /*****************************************************************************
    ///类名称:    OscillationController
    ///功能描述:  封装振荡控制器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装振荡控制器的数据及相关操作
    /// </summary>
    public class OscillationController : IOscillationController
    {
        /// <summary>
        /// 初始化振荡控制器的新实例
        /// </summary>
        public OscillationController()
        {
            //devices.Add(new OscillationDevice(AppSession.Instance[0].CanContext.OscillationCanId));
            //devices.Add(new OscillationDevice(AppSession.Instance[0].CanContext.Oscillation2CanId));
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="createDevice">创建设备</param>
        public void Init(Func<IList<IOscillationDevice>> createDevice)
        {
            IList<IOscillationDevice> oscillationDevices = createDevice?.Invoke();
            if (oscillationDevices is not null && oscillationDevices.Any())
            {
                devices.AddRange(oscillationDevices);
            }
        }
        #region 属性
        /// <summary>
        /// 获取或设置长度
        /// </summary>
        public int Length
        {
            get => devices?.Count ?? 0;
        }
        /// <summary>
        /// 保存设备
        /// </summary>
        private List<IOscillationDevice> devices = new();
        /// <summary>
        /// 获取或设置 索引器
        /// </summary>
        /// <param name="index">索引</param>
        public IOscillationDevice this[int index] => devices[index];

        #endregion

    }
}
