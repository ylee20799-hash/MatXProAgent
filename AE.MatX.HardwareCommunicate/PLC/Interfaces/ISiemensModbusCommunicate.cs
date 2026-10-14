using System;
using System.Linq;
using System.Text;
using AE.MatX.Utility;
using System.Reflection;
using AE.MatX.Model.Models;
using System.Reflection.Emit;
using System.Threading.Tasks;
using AE.MatX.Model.Interface;
using System.Collections.Generic;
using System.Collections.Concurrent;
using AE.MatX.HardwareCommunicate.PLC.Models;

namespace AE.MatX.HardwareCommunicate.PLC.Interfaces
{
    /*****************************************************************************
    ///类名称:    ISiemensModbusCommunicate
    ///功能描述:  提供西门子工业通信协议通信接口的通信操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供西门子工业通信协议通信接口的通信操作
    /// </summary>
    public interface ISiemensModbusCommunicate
    {
        /// <summary>
        /// 接收数据队列
        /// </summary>
        protected BlockingCollection<PlcMessage> ReceiveQueue { get; set; }
        /// <summary>
        /// 站号
        /// </summary>
        public int SlaveAddress { get; set; }
        /// <summary>
        /// 读取数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="registerAddress"></param>
        /// <returns></returns>
        public MethodResult<T> ReadRegister<T>(int registerAddress) where T : struct;
        /// <summary>
        /// 写入数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="registerAddress"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public Task<MethodResult<bool>> WriteRegister<T>(int registerAddress,T value) where T : struct;
    }
}



