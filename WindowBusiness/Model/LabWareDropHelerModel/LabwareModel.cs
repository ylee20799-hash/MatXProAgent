using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WindowBusiness.Model.LabWareDropHelerModel
{

    /*****************************************************************************
    ///类名称:    LabwareModel
    ///功能描述:  提供实验器皿模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供实验器皿模型的模型的数据与状态
    /// </summary>
    public class LabwareModel : BindableBase
    {
        public string LabwareInstanceId { get; set; }

        /// <summary>
        /// 保存类型
        /// </summary>
        private string type;
        /// <summary>
        /// 保存或提供类型
        /// </summary>
        public string Type
        {
            get => type;
            set => SetProperty(ref type, value);
        }
        /// <summary>
        /// 保存工具吸头
        /// </summary>
        private string toolTip;
        /// <summary>
        /// 获取或设置工具吸头
        /// </summary>
        public string ToolTip
        {
            get => toolTip;
            set => SetProperty(ref toolTip, value);
        }
        /// <summary>
        /// 保存位置
        /// </summary>
        private int position;
        /// <summary>
        /// 获取或设置位置
        /// </summary>
        public int Position  // 在Plate中的位置序号
        {
            get => position;
            set => SetProperty(ref position, value);
        }
        // public string Type { get; set; } // "TipBox", "96Well", "Waste", etc.
        /// <summary>
        /// 保存名称
        /// </summary>
        private string name;
        /// <summary>
        /// 保存或提供名称
        /// </summary>
        public string Name
        {
            get => name;
            set => SetProperty(ref name, value);
        }
       
    }

}
