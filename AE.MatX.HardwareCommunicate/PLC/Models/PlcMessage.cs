using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AE.MatX.HardwareCommunicate.PLC.Models
{
    /*****************************************************************************
    ///类名称:    PlcMessage
    ///功能描述:  封装可编程控制器消息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装可编程控制器消息的数据及相关操作
    /// </summary>
    public class PlcMessage
    {
        /// <summary>
        /// 获取或设置数据字节
        /// </summary>
        public byte[] DataBytes { get; set; }

    }
}
