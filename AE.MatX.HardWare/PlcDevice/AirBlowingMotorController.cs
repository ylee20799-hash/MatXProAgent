using AE.MatX.Model.Models;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare.PlcDevice
{
    /*****************************************************************************
    ///类名称:    AirBlowingMotorController
    ///功能描述:  封装气体吹气电机控制器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装气体吹气电机控制器的数据及相关操作
    /// </summary>
    public class AirBlowingMotorController : IAirBlowingMotorController
    {

        /// <summary>
        /// 初始化气体吹气电机控制器的新实例
        /// </summary>
        public AirBlowingMotorController()
        {
            //AirBlowingDevice = new AE.MatX.HardWare.AirBlowingDevice();
            AirBlowingDevice = new AirBlowingDevice();
        }

        #region 属性

        /// <summary>
        /// 保存设备
        /// </summary>
        private List<IAirBlowingMotorDevice> devices = new();
        /// <summary>
        /// 获取或设置 索引器
        /// </summary>
        /// <param name="index">索引</param>
        public IAirBlowingMotorDevice this[int index] => devices[index];
        /// <summary>
        /// 获取或设置气体吹气设备
        /// </summary>
        internal IAirBlowingDevice AirBlowingDevice { get; private set; }
        /// <summary>
        /// 获取或设置长度
        /// </summary>
        public int Length
        {
            get => devices?.Count ?? 0;
        }
        #endregion

        #region 主要函数
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="createDevice">创建设备</param>
        public void Init(Func<IList<IAirBlowingMotorDevice>> createDevice)
        {
            IList<IAirBlowingMotorDevice> airBlowingMotorDevices = createDevice?.Invoke();
            if (airBlowingMotorDevices is not null && airBlowingMotorDevices.Any())
            {
                devices.AddRange(airBlowingMotorDevices);
            }
        }

        /// <summary>
        /// 气体吹气电机移动
        /// </summary>
        /// <param name="airBlowingId">气体吹气标识</param>
        /// <param name="time">时间</param>
        public async Task<MethodResult<bool>> AirBlowMotorMove(int airBlowingId, int time = 1)
        {
            try
            {
                if (airBlowingId == 1)
                {
                    //devices[1].MoveMotor(8, 1200);
                    //await Task.Delay(1000);
                    //AirBlowingDevice.Switch(true, 1);
                    //await Task.Delay(time * 1000);
                    //AirBlowingDevice.Switch(false, 1);
                    //devices[1].MoveMotor(1, 1200);
                    await Task.Delay(1000);
                    return MethodResult<bool>.Success(true);
                }
                else
                    if (airBlowingId == 2)
                    {
                        //devices[0].MoveMotor(8, 1200);
                        //await Task.Delay(1000);
                        //AirBlowingDevice.Switch(true, 2);
                        //await Task.Delay(time * 1000);
                        //AirBlowingDevice.Switch(false, 2);
                        //devices[0].MoveMotor(1, 1200);
                        await Task.Delay(1000);
                        return MethodResult<bool>.Success(true);
                    }
                    else if (airBlowingId == 3)
                {
                    var t1 = Task.Run(() => devices[0].MoveMotor(10, 1200));
                    var t2 = Task.Run(() => devices[1].MoveMotor(10, 1200));
                    await Task.Delay(1000);
                    await Task.WhenAll(t1, t2);
                    var t3 = Task.Run(() => AirBlowingDevice.Switch(true, 1));
                    var t4 = Task.Run(() => AirBlowingDevice.Switch(true, 2));
                    await Task.WhenAll(t3, t4);
                    await Task.Delay(time * 1000);
                    AirBlowingDevice.Switch(false, 1);
                    AirBlowingDevice.Switch(false, 2);
                    var t5 = Task.Run(() => devices[0].MoveMotor(0, 1200));
                    var t6 = Task.Run(() => devices[1].MoveMotor(0, 1200));
                    await Task.Delay(1000);
                    await Task.WhenAll(t1, t2);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该气吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        #endregion

    }
}
