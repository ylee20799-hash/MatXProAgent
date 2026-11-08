using System.Reflection;
using AE.MatX.Model.Interface;
using AE.MatX.HardWare.PlcDevice;
using AE.MatX.DeviceFactory.IFactorys;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.DeviceFactory.Factorys
{
    /*****************************************************************************
    ///类名称:    DeviceFactory
    ///功能描述:  提供设备工厂的对象创建
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供设备工厂的对象创建
    /// </summary>
    internal class DeviceFactory : IDeviceFactory
    {

        /// <summary>
        /// 创建设备按标识
        /// </summary>
        /// <param name="moduleKey">模块键</param>
        /// <param name="id">标识</param>
        public T CreateDeviceById<T>(string moduleKey, int id) where T : IDeviceBuildBase
        {
            switch (typeof(T).Name)
            {
                case nameof(IAmbientLightDevice):
                    {
                        object instance = CreateInstance(moduleKey, id) ?? new AmbientLightDevice(id);
                        return (T)instance;
                    }
                case nameof(IBuzzerDevice):
                    {
                        object instance = CreateInstance(moduleKey, id) ?? new BuzzerDevice(id);
                        return (T)instance;
                    }
                case nameof(IBreathingLightDevice):
                    {
                        object instance = CreateInstance(moduleKey, id) ?? new BreathingLightDevice(id);
                        return (T)instance;
                    }
                case nameof(IOscillationDevice):
                    {
                        object instance = CreateInstance(moduleKey, id) ?? new OscillationDevice(id);
                        return (T)instance;
                    }
                default:
                    throw new NotSupportedException($"类型不支持工厂创建: {typeof(T).Name}");
            }

        }

        /// <summary>
        /// 创建设备按电机
        /// </summary>
        /// <param name="moduleKey">模块键</param>
        /// <param name="id">标识</param>
        /// <param name="maxAxis">最大轴</param>
        /// <param name="maxSpeed">最大速度</param>
        public T CreateDeviceByMotor<T>(string moduleKey, int id, float maxAxis, short maxSpeed) where T : IDeviceBuildBase
        {
            switch (typeof(T).Name)
            {
                case nameof(IAirBlowingMotorDevice):
                    {
                        object instance = CreateInstance(moduleKey, id, maxAxis, maxSpeed) ?? new AirBlowingMotorDevice(id, maxAxis, maxSpeed);
                        return (T)instance;
                    }
                default:
                    throw new NotSupportedException($"类型不支持工厂创建: {typeof(T).Name}");
            }

        }

        /// <summary>
        /// 创建设备
        /// </summary>
        /// <param name="moduleKey">模块键</param>
        public T CreateDevice<T>(string moduleKey) where T : IDeviceBuildBase
        {
            switch (typeof(T).Name)
            {
                case nameof(IAirBlowingDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new AirBlowingDevice();
                        return (T)instance;
                    }
                case nameof(ISpinCoaterDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new SpinCoaterDevice();
                        return (T)instance;
                    }
                case nameof(ISealingFilmDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new SealingFilmDevice();
                        return (T)instance;
                    }
                case nameof(ICameraDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new HardWare.CameraDevice();
                        return (T)instance;
                    }
                case nameof(IVacuumFlashDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new VacuumFlashDevice();
                        return (T)instance;
                    }
                case nameof(IVacuumPumpDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new VacuumPumpDevice();
                        return (T)instance;
                    }
                case nameof(ISideBlowningDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new SideBlowningDevice();
                        return (T)instance;
                    }
                case nameof(ICamerLightDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new CamerLightDevice();
                        return (T)instance;
                    }
                case nameof(IGripperDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new GripperDevice();
                        return (T)instance;
                    }
                case nameof(ILiquidDevice):
                    {
                        object instance = CreateInstance(moduleKey) ?? new LiquidDevice();
                        return (T)instance;
                    }

                default:
                    throw new NotSupportedException($"类型不支持工厂创建: {typeof(T).Name}");
            }
        }
        /// <summary>
        /// 通过完全限定类名创建实例（支持有参构造函数）
        /// </summary>
        /// <param name="fullTypeName">完全限定类名（包括命名空间和程序集）</param>
        /// <param name="args">构造函数参数</param>
        /// <returns>创建的实例</returns>
        private object? CreateInstance(string fullTypeName, params object[] args)
        {
            // 只有未配置模块时才使用默认实现；配置错误必须向上传播。
            if (string.IsNullOrWhiteSpace(fullTypeName)) return null;
            string assemblyName = "AE.MatX.HardWare";
            Assembly assembly = Assembly.Load(assemblyName);
            Type type = assembly.GetType($"{assemblyName}.{fullTypeName}");
            if (type == null)
            {
                throw new TypeLoadException($"设备模块不存在: {fullTypeName}");
            }

            ConstructorInfo[] constructors = type.GetConstructors();
            if (constructors.Length == 0)
            {
                throw new MissingMethodException($"设备模块没有公共构造函数: {fullTypeName}");
            }

            ConstructorInfo ctor = null;
            foreach (var constructor in constructors)
            {
                ParameterInfo[] parameters = constructor.GetParameters();
                if (parameters.Length != args?.Length)
                {
                    continue;
                }

                bool match = true;
                for (int i = 0; i < parameters.Length; i++)
                {
                    if (args[i] != null && !parameters[i].ParameterType.IsInstanceOfType(args[i]))
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                {
                    ctor = constructor;
                    break;
                }
            }

            if (ctor == null)
            {
                throw new MissingMethodException($"设备模块构造参数不匹配: {fullTypeName}");
            }

            try
            {
                return ctor.Invoke(args);
            }
            catch (TargetInvocationException ex)
            {
                throw new InvalidOperationException($"设备模块{fullTypeName}构造失败: {ex.GetBaseException().Message}", ex.InnerException ?? ex);
            }
        }
    }
}
