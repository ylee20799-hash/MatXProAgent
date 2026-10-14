using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare.CanDevice
{
    /*****************************************************************************
    ///类名称:    BreathingLightDevice
    ///功能描述:  提供呼吸光源设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供呼吸光源设备的设备控制与状态
    /// </summary>
    public class BreathingLightDevice : IBreathingLightDevice
    {
        /// <summary>
        /// 初始化呼吸光源设备的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        public BreathingLightDevice(int motorId)
        {
            CanService.Init();
            MotorId = motorId;
        }

        #region 属性

        /// <summary>
        /// 获取或设置电机标识
        /// </summary>
        public int MotorId { get; }

        #endregion

        #region 主要方法

        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> Switch(bool isOpen)
        {
            try
            {
                var bytes = CanMessageHelper.SwitchRunLamp(MotorId, out int frameId, isOpen);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }


        #endregion

        #region 辅助方法




        #endregion
    }
}
