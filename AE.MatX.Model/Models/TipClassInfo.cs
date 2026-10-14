using System;
using System.Linq;
using System.Text;
using WindowBusiness.Enums;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    TipClassInfo
    ///功能描述:  封装吸头类别信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装吸头类别信息的数据及相关操作
    /// </summary>
    public class TipClassInfo
    {
        /// <summary>
        /// 获取或设置吸头类型枚举
        /// </summary>
        public TipTypeEnum TipTypeEnum { get; set; } 
        /// <summary>
        /// 保存或提供唯一标识
        /// </summary>
        public string Uid { get; set; }
    }
}
