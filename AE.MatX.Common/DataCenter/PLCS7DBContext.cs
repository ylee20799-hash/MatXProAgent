using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AE.MatX.Model.Entities.PLC;
using System.Collections.Generic;
using AE.MatX.Model.Entities.DeviceSettingEntites;

namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    PLCS7DBContext
    ///功能描述:  封装可编程控制器7数据库上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装可编程控制器7数据库上下文的数据及相关操作
    /// </summary>
    public class PLCS7DBContext
    {
        /// <summary>
        /// 区域类型集合
        /// </summary>
        public List<S7ReceiveDBParamEntity> S7ReceiveDBParam { get; set; } = new List<S7ReceiveDBParamEntity>();

        /// <summary>
        /// 子区域
        /// </summary>
        public List<S7SendDBParamEntity> S7SendDBParam { get; set; } = new List<S7SendDBParamEntity>();
    }
}
