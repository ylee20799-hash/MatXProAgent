using System;
using System.Linq;
using System.Text;
using WindowBusiness.Enums;
using System.Threading.Tasks;
using WindowBusiness.Interfaces;
using System.Collections.Generic;

namespace WindowBusiness.Model.DeviceCommandsModel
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
    public class HotPlateModel : TreeNodeBase
    {
        /// <summary>
        /// 初始化加热孔板模型的新实例
        /// </summary>
        public HotPlateModel() 
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.HotPlate;
        }
        #region 属性


        /// <summary>
        /// 气吹Id
        /// </summary>
        private int hotPlateId;
        /// <summary>
        /// 获取或设置加热孔板标识
        /// </summary>
        public int HotPlateId { get => hotPlateId; set => SetProperty(ref hotPlateId, value); }

        /// <summary>
        /// 温度
        /// </summary>
        private int temperature;
        /// <summary>
        /// 获取或设置温度
        /// </summary>
        public int Temperature { get => temperature; set => SetProperty(ref temperature, value); }

        /// <summary>
        /// 退火时间
        /// </summary>
        private int annealTime;
        /// <summary>
        /// 获取或设置退火时间
        /// </summary>
        public int AnnealTime { get => annealTime; set => SetProperty(ref annealTime, value); }

        #endregion
        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            throw new NotImplementedException();
        }
    }
}
