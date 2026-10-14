using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare
{
    /*****************************************************************************
    ///类名称:    SealingFilmDevice
    ///功能描述:  提供封膜膜设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供封膜膜设备的设备控制与状态
    /// </summary>
    public class SealingFilmDevice : ISealingFilmDevice
    {

        /// <summary>
        /// 初始化封膜膜设备的新实例
        /// </summary>
        public SealingFilmDevice()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.SealingFilm);
            if (result.IsSuccessful && result.Data.Any())
            {
                SealingFilm = result.Data[0];
                SealingFilm.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"封膜仪|{key}", LoggerTypeEnum.Error);
                };
                SealingFilm?.Connect();
            }
        }
        #region 属性

        /// <summary>
        /// 获取或设置封膜膜
        /// </summary>
        internal IDeviceBase SealingFilm { get; private set; }

        #endregion
        /// <summary>
        /// 封膜膜启动
        /// </summary>
        public MethodResult<bool> SealingFilmStart()
        {
            try
            {
                var bytes = SerialMessageHelper.SealingFilmStart();
                SealingFilm.Send(bytes);
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail(e.ToString());
            }
        }

        /// <summary>
        /// 封膜膜设置
        /// </summary>
        /// <param name="time">时间</param>
        /// <param name="Temperature">温度</param>
        public MethodResult<bool> SealingFilmSetting(int time, int Temperature)
        {
            try
            {
                var switchByte = SerialMessageHelper.SealingFilmSwitch(true);
                var timeByte = SerialMessageHelper.SealingFilmTempSet(time);
                var tempByte = SerialMessageHelper.SealingFilmTimeSet(Temperature);
                SealingFilm.Send(switchByte);
                Thread.Sleep(100);
                SealingFilm.Send(timeByte);
                Thread.Sleep(100);
                SealingFilm.Send(tempByte);
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail(e.ToString());
            }

        }

    }
}
