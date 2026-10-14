using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AE.MatX.Model.Interface;
using System.Collections.Generic;
using AE.MatX.HardwareCommunicate.PLC.Service;

namespace AE.MatX.HardwareCommunicate.PLC.Interfaces
{
    /*****************************************************************************
    ///类名称:    IPlcDevice
    ///功能描述:  提供可编程控制器设备接口的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供可编程控制器设备接口的设备控制与状态
    /// </summary>
    public interface IPlcDevice
    {
        /// <summary>
        /// 获取或设置可编程控制器服务器
        /// </summary>
        protected PlcServer PlcServer { get; set; }
        /// <summary>
        /// 设置可编程控制器实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public void SetPlcInstance(InstanceNumber instanceNumber);
    }
}
