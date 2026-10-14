using AE.MatX.Model.Enums;
using AE.MatX.Model.Entities;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.HardWare.CanDevice;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.DeviceFactory.IFactorys;
using AE.MatX.DataAccess.Dal.IServices;

namespace AE.MatX.DeviceFactory.Factorys
{
    /*****************************************************************************
    ///类名称:    DeviceFactoryByData
    ///功能描述:  封装设备工厂按数据的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设备工厂按数据的数据及相关操作
    /// </summary>
    public class DeviceFactoryByData : IDeviceFactoryByData
    {
        /// <summary>
        /// 保存设备工厂
        /// </summary>
        private readonly IDeviceFactory deviceFactory;
        /// <summary>
        /// 保存设备工厂服务
        /// </summary>
        private readonly IDeviceFactoryService deviceFactoryService;
        /// <summary>
        /// 初始化设备工厂按数据的新实例
        /// </summary>
        public DeviceFactoryByData()
        {
            deviceFactory = new DeviceFactory();
            deviceFactoryService = new DeviceFactoryService();
        }
        

        /// <summary>
        /// 创建设备
        /// </summary>
        public T CreateDevice<T>() where T : IDeviceBuildBase
        {
            switch (typeof(T).Name)
            {
                case nameof(IAirBlowingDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.AirBlow);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(ICameraDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.Camera);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(ICamerLightDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.CameraLight);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(ISealingFilmDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.SealingFilm);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(ISideBlowningDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.SideBlown);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(ISpinCoaterDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.SpinCoater);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(IVacuumFlashDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.VCD);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(IVacuumPumpDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.AtmoVacuumPump);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(IAmbientLightDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.AmbientLight);
                        return deviceFactory.CreateDeviceById<T>(factoryEntity?.ModuleKey, AppSession.Instance[0].CanContext.AmbientLightCanId);
                    }
                case nameof(IBreathingLightDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.BreathingLight);
                        return deviceFactory.CreateDeviceById<T>(factoryEntity?.ModuleKey, AppSession.Instance[0].CanContext.BreathingLightCanId);
                    }
                case nameof(IBuzzerDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.Buzzer);
                        return deviceFactory.CreateDeviceById<T>(factoryEntity?.ModuleKey, AppSession.Instance[0].CanContext.BuzzerCanId);
                    }
                case nameof(IGripperDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.Gripper);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(ILiquidDevice):
                    {
                        DeviceFactoryEntity factoryEntity =
                            deviceFactoryService.GetFirstModel(info => info.DeviceType == FactoryDeviceType.Liquid);
                        return deviceFactory.CreateDevice<T>(factoryEntity?.ModuleKey);
                    }
                case nameof(IOscillationController):
                    {
                        List<DeviceFactoryEntity> factoryEntities = deviceFactoryService.GetList(i => i.DeviceType == FactoryDeviceType.Oscillation).OrderBy(i => i.Index).ToList();
                        IOscillationController oscillationController = new OscillationController();
                        oscillationController.Init((() =>
                        {
                            IList<IOscillationDevice> oscillation = new List<IOscillationDevice>();
                            for (int i = 0; i < AppSession.Instance[0].CanContext.OscillationCanIds.Count; i++)
                            {
                                var oscillationCanId = AppSession.Instance[0].CanContext.OscillationCanIds[i];
                                IList<DeviceFactoryEntity> notDefaultFactory = factoryEntities.Where(f => f.Index > 0).ToList();
                                DeviceFactoryEntity defaultFactory = factoryEntities.FirstOrDefault(f => f.Index == 0);
                                if (notDefaultFactory.Count > i + 1)
                                {
                                    IOscillationDevice device = deviceFactory.CreateDeviceById<IOscillationDevice>(notDefaultFactory[i].ModuleKey, oscillationCanId);
                                    if (device is not null)
                                    {
                                        oscillation.Add(device);
                                    }
                                }
                                else if (defaultFactory is not null)
                                {
                                    IOscillationDevice device = deviceFactory.CreateDeviceById<IOscillationDevice>(defaultFactory.ModuleKey, oscillationCanId);
                                    if (device is not null)
                                    {
                                        oscillation.Add(device);
                                    }
                                }
                                else
                                {
                                    IOscillationDevice device = deviceFactory.CreateDeviceById<IOscillationDevice>("", oscillationCanId);
                                    if (device is not null)
                                    {
                                        oscillation.Add(device);
                                    }
                                }
                            }
                            return oscillation;
                        }));
                        return (T)oscillationController;
                    }
                case nameof(IAirBlowingMotorController):
                    {
                        List<DeviceFactoryEntity> factoryEntities = deviceFactoryService.GetList(i => i.DeviceType == FactoryDeviceType.AirBlowingMotor).OrderBy(i => i.Index).ToList();
                        IAirBlowingMotorController airBlowingMotorController = new AE.MatX.HardWare.PlcDevice.AirBlowingMotorController();
                        airBlowingMotorController.Init((() =>
                        {
                            IList<IAirBlowingMotorDevice> oscillation = new List<IAirBlowingMotorDevice>();
                            for (int i = 0; i < AppSession.Instance[0].CanContext.AirBlowingMotorCanIds.Count; i++)
                            {
                                var oscillationCanId = AppSession.Instance[0].CanContext.AirBlowingMotorCanIds[i];
                                IList<DeviceFactoryEntity> notDefaultFactory = factoryEntities.Where(f => f.Index > 0).ToList();
                                DeviceFactoryEntity defaultFactory = factoryEntities.FirstOrDefault(f => f.Index == 0);
                                if (notDefaultFactory.Count > i + 1)
                                {
                                    IAirBlowingMotorDevice device = deviceFactory.CreateDeviceByMotor<IAirBlowingMotorDevice>(notDefaultFactory[i].ModuleKey, oscillationCanId, 100, 1200);
                                    if (device is not null)
                                    {
                                        oscillation.Add(device);
                                    }
                                }
                                else if (defaultFactory is not null)
                                {
                                    IAirBlowingMotorDevice device = deviceFactory.CreateDeviceByMotor<IAirBlowingMotorDevice>(defaultFactory.ModuleKey, oscillationCanId, 100, 1200);
                                    if (device is not null)
                                    {
                                        oscillation.Add(device);
                                    }
                                }
                                else
                                {
                                    IAirBlowingMotorDevice device = deviceFactory.CreateDeviceByMotor<IAirBlowingMotorDevice>("", oscillationCanId, 100, 1200);
                                    if (device is not null)
                                    {
                                        oscillation.Add(device);
                                    }
                                }
                            }
                            return oscillation;
                        }));
                        return (T)airBlowingMotorController;
                    }
                default:
                    throw new NotSupportedException($"类型不支持工厂创建: {typeof(T).Name}");
            }

        }
    }
}
