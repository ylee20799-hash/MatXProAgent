using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IVacuumPumpDevice
    ///功能描述:  真空泵
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 真空泵
    /// </summary>
    public interface IVacuumPumpDevice : IDeviceBuildBase
    {

        /// <summary>
        /// 旋涂仪真空泵ID
        /// 0为旋涂仪1，1为旋涂仪2
        /// </summary>
        public int SpinVacuumPumpId { get; }

        /// <summary>
        /// 氛围真空泵开关
        /// </summary>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public MethodResult<bool> AtmoVacuumPumpSwitch(bool isOpen);

        /// <summary>
        /// 旋涂仪真空泵开关
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="spinId"></param>
        /// <returns></returns>
        public MethodResult<bool> SpinVacuumPumpSwitch(bool isOpen, int spinId);

        /// <summary>
        /// 真空泵开关控制
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="vacuumPumpId"></param>
        /// <returns></returns>
        public MethodResult<bool> VacuumPumpSwitch(bool isOpen, int vacuumPumpId);
    }
}
