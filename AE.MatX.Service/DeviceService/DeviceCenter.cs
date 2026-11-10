using AE.MatX.Model.Enums;
using AE.MatX.Model.Entities;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.DeviceFactory.Factorys;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.DeviceFactory.IFactorys;
using AE.MatX.DataAccess.Dal.IServices;
using AE.MatX.Model.DeviceSettingEntites;

namespace AE.MatX.Service.DeviceService
{

    /*****************************************************************************
    ///类名称:    DeviceCenter
    ///功能描述:  封装设备中心的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设备中心的数据及相关操作
    /// </summary>
    public class DeviceCenter
    {
        #region �豸����

        /// <summary>
        /// 获取或设置蜂鸣器设备
        /// </summary>
        internal IBuzzerDevice BuzzerDevice { get; }
        /// <summary>
        /// 获取或设置封膜膜设备
        /// </summary>
        internal ISealingFilmDevice SealingFilmDevice { get; }
        /// <summary>
        /// 获取或设置液体设备
        /// </summary>
        internal ILiquidDevice LiquidDevice { get; }
        /// <summary>
        /// 获取或设置相机设备
        /// </summary>
        internal ICameraDevice CameraDevice { get; }

        /// <summary>
        /// 获取或设置夹爪设备
        /// </summary>
        internal IGripperDevice GripperDevice { get; }

        /// <summary>
        /// 获取或设置液体服务
        /// </summary>
        internal ILiquidService LiquidService { get; }
        /// <summary>
        /// 获取或设置夹爪服务
        /// </summary>
        internal IGripperService GripperService { get; }
        //internal IAirBlowingDevice AirBlowingDevice { get; }
        /// <summary>
        /// 获取或设置碰撞避障管理器
        /// </summary>
        internal ICollisionAvoidanceManager CollisionAvoidanceManager { get; }
        /// <summary>
        /// 获取或设置相机光源设备
        /// </summary>
        internal ICamerLightDevice CamerLightDevice { get; }

        /// <summary>
        /// 获取或设置旋涂涂膜机设备
        /// </summary>
        internal ISpinCoaterDevice SpinCoaterDevice { get; }

        /// <summary>
        /// 获取或设置真空泵设备
        /// </summary>
        internal IVacuumPumpDevice VacuumPumpDevice { get; }

        /// <summary>
        /// 获取或设置真空闪蒸设备
        /// </summary>
        internal IVacuumFlashDevice VacuumFlashDevice { get; }

        /// <summary>
        /// 获取或设置环境光源设备
        /// </summary>
        internal IAmbientLightDevice AmbientLightDevice { get; }

        /// <summary>
        /// 获取或设置侧向吹气设备
        /// </summary>
        internal ISideBlowningDevice SideBlowningDevice { get; }

        /// <summary>
        /// 获取或设置呼吸光源设备
        /// </summary>
        internal IBreathingLightDevice BreathingLightDevice { get; }

        /// <summary>
        /// 获取或设置振荡控制器
        /// </summary>
        internal IOscillationController OscillationController { get; }

        /// <summary>
        /// 获取或设置气体吹气电机控制器
        /// </summary>
        internal IAirBlowingMotorController AirBlowingMotorController { get; }

        #endregion

        /// <summary>
        /// 保存设备工厂
        /// </summary>
        private readonly IDeviceFactoryByData deviceFactory;
        /// <summary>
        /// 初始化设备中心的新实例
        /// </summary>
        public DeviceCenter()
        {

            //canDevice = new CanDevice();
            deviceParameter = new DeviceParameter();
            deviceFactory = new DeviceFactoryByData();
            CollisionAvoidanceManager = new CollisionAvoidanceManager();
            //CanIdInit();
            DeviceParameterInfo();

            CameraDevice = deviceFactory.CreateDevice<ICameraDevice>();
            LiquidDevice = deviceFactory.CreateDevice<ILiquidDevice>();
            GripperDevice = deviceFactory.CreateDevice<IGripperDevice>();
            SpinCoaterDevice = deviceFactory.CreateDevice<ISpinCoaterDevice>();
            VacuumPumpDevice = deviceFactory.CreateDevice<IVacuumPumpDevice>();
            CamerLightDevice = deviceFactory.CreateDevice<ICamerLightDevice>();
            //AirBlowingDevice = deviceFactory.CreateDevice<IAirBlowingDevice>();
            SealingFilmDevice = deviceFactory.CreateDevice<ISealingFilmDevice>();
            VacuumFlashDevice = deviceFactory.CreateDevice<IVacuumFlashDevice>();
            SideBlowningDevice = deviceFactory.CreateDevice<ISideBlowningDevice>();
            OscillationController = deviceFactory.CreateDevice<IOscillationController>();
            AirBlowingMotorController = deviceFactory.CreateDevice<IAirBlowingMotorController>();
            BuzzerDevice = deviceFactory.CreateDevice<IBuzzerDevice>();
            AmbientLightDevice = deviceFactory.CreateDevice<IAmbientLightDevice>();
            BreathingLightDevice = deviceFactory.CreateDevice<IBreathingLightDevice>();

            LiquidService = new LiquidService(LiquidDevice, GripperDevice, CollisionAvoidanceManager);
            GripperService = new GripperService(GripperDevice, LiquidDevice, CollisionAvoidanceManager);
        }

        /// <summary>
        /// 保存总线设备
        /// </summary>
        private readonly ICanDevice canDevice;
        /// <summary>
        /// 保存设备参数
        /// </summary>
        private readonly IDeviceParameter deviceParameter;
        /// <summary>
        /// 保存实例
        /// </summary>
        private static DeviceCenter Instance;
        /// <summary>
        /// 获取实例
        /// </summary>
        private static readonly object instanceLock = new();

        public static DeviceCenter GetInstance()
        {
            lock (instanceLock)
            {
                // 不使用缓存构造异常的Lazy，也不发布构造中的设备中心。
                return Instance ??= new DeviceCenter();
            }
        }


        /// <summary>
        /// 判断总线标识初始化
        /// </summary>
        private void CanIdInit()
        {
            List<CanDeviceEntity> canDeviceEntities = canDevice.GetList();
            if (canDeviceEntities.Any())
            {
                AppSession.Instance[0].CanContext.GripperCanIdX = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.GripperX)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.GripperCanIdY = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.GripperY)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.GripperCanIdZ = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.GripperZ)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.GripperCanIdG = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.GripperG)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.GripperCanIdR = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.GripperR)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.LiquidCanIdX = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.LiquidX)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.ElectromagnetCanId = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.Electromagnet)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.AmbientLightCanId = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.AmbientLight)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.BreathingLightCanId = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.BreathingLight)?.CanId ?? 0;
                AppSession.Instance[0].CanContext.BuzzerCanId = canDeviceEntities
                    .FirstOrDefault(d => d.CanDeviceType == CanDeviceType.Buzzer)?.CanId ?? 0;


                AppSession.Instance[0].CanContext.OscillationCanIds = canDeviceEntities
                    .Where(d => d.CanDeviceType == CanDeviceType.Oscillation).OrderBy(d => d.Index).Select(d => d.CanId).ToList();
                AppSession.Instance[0].CanContext.LiquidCanIdY = canDeviceEntities
                    .Where(d => d.CanDeviceType == CanDeviceType.LiquidY).OrderBy(d => d.Index).Select(d => d.CanId).ToList();
                AppSession.Instance[0].CanContext.LiquidCanIdZ = canDeviceEntities
                    .Where(d => d.CanDeviceType == CanDeviceType.LiquidZ).OrderBy(d => d.Index).Select(d => d.CanId).ToList();
                AppSession.Instance[0].CanContext.LiquidCanIdG = canDeviceEntities
                    .Where(d => d.CanDeviceType == CanDeviceType.LiquidG).OrderBy(d => d.Index).Select(d => d.CanId).ToList();
                AppSession.Instance[0].CanContext.AirBlowingMotorCanIds = canDeviceEntities
                    .Where(d => d.CanDeviceType == CanDeviceType.AirBlowingMotor).OrderBy(d => d.Index).Select(d => d.CanId).ToList();
            }
        }

        /// <summary>
        /// 设备参数信息
        /// </summary>
        private void DeviceParameterInfo()
        {
            AppSession.Instance[0].CanContext.HasLiquidZSafe = false;
            AppSession.Instance[0].CanContext.HasGripperZSafe = false;
            List<DeviceParameterEntity> dpList = deviceParameter.GetList();
            if (dpList.Any())
            {
                AppSession.Instance[0].CanContext.LiquidTipOffset =
                    (int?)dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidTipOffset)?.Value ?? 9;
                AppSession.Instance[0].CanContext.LiquidCanIdXAcceleration =
                    (int?)dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidXAcceleration)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidCanIdXDeceleration =
                    (int?)dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidXDeceleration)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidDeviationYs =
                    dpList.Where(d => d.Type == DeviceParameterType.LiquidDeviationY).OrderBy(d => d.Index)
                        .Select(d => d.Value).ToList();
                AppSession.Instance[0].CanContext.LiquidDeviationGs =
                    dpList.Where(d => d.Type == DeviceParameterType.LiquidDeviationG).OrderBy(d => d.Index)
                        .Select(d => d.Value).ToList();
                AppSession.Instance[0].CanContext.LiquidDeviationZs =
                    dpList.Where(d => d.Type == DeviceParameterType.LiquidDeviationZ).OrderBy(d => d.Index)
                        .Select(d => d.Value).ToList();
                AppSession.Instance[0].CanContext.LiquidMaxXAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidMaxXAxis)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidMaxYAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidMaxYAxis)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidMaxZAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidMaxZAxis)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidMaxGAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidMaxGAxis)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidMaxXSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidMaxXSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidMaxYSpeed = dpList.FirstOrDefault(d => d.Type == DeviceParameterType.LiquidMaxYSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidMaxZSpeed = dpList.FirstOrDefault(d => d.Type == DeviceParameterType.LiquidMaxZSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidMaxGSpeed = dpList.FirstOrDefault(d => d.Type == DeviceParameterType.LiquidMaxGSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidXSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidXSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidYSpeed = dpList.FirstOrDefault(d => d.Type == DeviceParameterType.LiquidYSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidZSpeed = dpList.FirstOrDefault(d => d.Type == DeviceParameterType.LiquidZSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidGSpeed = dpList.FirstOrDefault(d => d.Type == DeviceParameterType.LiquidGSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.LiquidZSafe = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.LiquidZSafe)?.Value ?? 0;
                DeviceParameterEntity[] liquidZSafeItems = dpList.Where(p => p.Type == DeviceParameterType.LiquidZSafe).ToArray();
                AppSession.Instance[0].CanContext.HasLiquidZSafe = liquidZSafeItems.Length == 1
                    && !float.IsNaN(liquidZSafeItems[0].Value) && !float.IsInfinity(liquidZSafeItems[0].Value);
                AppSession.Instance[0].CanContext.GripperCanIdXAcceleration = (int?)dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperXAcceleration)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperCanIdXDeceleration = (int?)dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperXDeceleration)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperMaxXAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxXAxis)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperMaxYAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxYAxis)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperMaxGAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxGAxis)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperMaxRAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxRAxis)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperMaxZAxis = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxZAxis)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperMaxXSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxXSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperMaxYSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxYSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperMaxGSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxGSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperMaxRSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxRSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperMaxZSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperMaxZSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperXSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperXSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperYSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperYSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperGSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperGSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperRSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperRSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperZSpeed = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperZSpeed)?.Value ?? 10;
                AppSession.Instance[0].CanContext.GripperXSafe = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperXSafe)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperYSafe = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperYSafe)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperGSafe = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperGSafe)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperRSafe = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperRSafe)?.Value ?? 0;
                AppSession.Instance[0].CanContext.GripperZSafe = dpList.FirstOrDefault(p => p.Type == DeviceParameterType.GripperZSafe)?.Value ?? 0;
                DeviceParameterEntity[] gripperZSafeItems = dpList.Where(p => p.Type == DeviceParameterType.GripperZSafe).ToArray();
                AppSession.Instance[0].CanContext.HasGripperZSafe = gripperZSafeItems.Length == 1
                    && !float.IsNaN(gripperZSafeItems[0].Value) && !float.IsInfinity(gripperZSafeItems[0].Value);
                AppSession.Instance[0].CanContext.AirBlowingMaxAxis = dpList.Where(d => d.Type == DeviceParameterType.AirBlowingMaxAxis).OrderBy(d => d.Index)
                    .Select(d => d.Value).ToList();
                AppSession.Instance[0].CanContext.AirBlowingMaxSpeeds = dpList.Where(d => d.Type == DeviceParameterType.AirBlowingMaxSpeed).OrderBy(d => d.Index)
                    .Select(d => d.Value).ToList();
                AppSession.Instance[0].CanContext.AirBlowingSafes = dpList.Where(d => d.Type == DeviceParameterType.AirBlowingSafe).OrderBy(d => d.Index)
                    .Select(d => d.Value).ToList();
                AppSession.Instance[0].CanContext.AirBlowingSpeeds = dpList.Where(d => d.Type == DeviceParameterType.AirBlowingSpeed).OrderBy(d => d.Index)
                    .Select(d => d.Value).ToList();
            }
        }
    }
}
