using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.DeviceCommandsModel
{
    /*****************************************************************************
    ///类名称:    AirBlowModel
    ///功能描述:  提供气体吹气模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供气体吹气模型的模型的数据与状态
    /// </summary>
    public class AirBlowModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化气体吹气模型的新实例
        /// </summary>
        public AirBlowModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.AirBlow;
        }

        #region 属性


        /// <summary>
        /// 气吹Id
        /// </summary>
        private int selectAirBlow;
        /// <summary>
        /// 获取或设置选择气体吹气
        /// </summary>
        public int SelectAirBlow { get => selectAirBlow; set => SetProperty(ref selectAirBlow, value); }

        /// <summary>
        /// 流量
        /// </summary>
        private int flow;
        /// <summary>
        /// 获取或设置流程
        /// </summary>
        public int Flow { get => flow; set => SetProperty(ref flow, value); }

        /// <summary>
        /// 气吹时间
        /// </summary>
        private int blowTime;
        /// <summary>
        /// 获取或设置吹气时间
        /// </summary>
        public int BlowTime { get => blowTime; set => SetProperty(ref blowTime, value); }

        #endregion

        #region 主要函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new AirBlowingCodeBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            //if (AirBlowType.None == AirBlowingType)
            //{
            //    IsVerification = false;
            //    return;
            //}
            //if (Flow < 0 || Flow >100)
            //{
            //    IsVerification = false;
            //    return;
            //}
            //if (BlowTime < 0 || BlowTime > 100)
            //{
            //    IsVerification = false;
            //    return;
            //}
            //IsVerification = true;
        }

        #endregion

    }
}
