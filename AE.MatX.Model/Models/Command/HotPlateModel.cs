using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    HotPlateModel
    ///功能描述:  提供加热孔板模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供加热孔板模型的模型的数据与状态
    /// </summary>
    public class HotPlateModel : BaseModel
    {
        /// <summary>
        /// 气吹Id
        /// </summary>
        public int HotPlateId { get; set; }

        /// <summary>
        /// 温度
        /// </summary>
        public int Temperature { get; set; }

        /// <summary>
        /// 退火时间
        /// </summary>
        public int AnnealTime { get; set; }
    }
}
