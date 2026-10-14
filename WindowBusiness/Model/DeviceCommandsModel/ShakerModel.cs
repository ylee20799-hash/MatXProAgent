using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.DeviceCommandsModel
{
    /*****************************************************************************
    ///类名称:    ShakerModel
    ///功能描述:  提供振荡器模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供振荡器模型的模型的数据与状态
    /// </summary>
    public class ShakerModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化振荡器模型的新实例
        /// </summary>
        public ShakerModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.Shaker;
        }

        #region 属性

        /// <summary>
        /// 频率
        /// </summary>
        private int frequency;
        /// <summary>
        /// 获取或设置频率
        /// </summary>
        public int Frequency { get => frequency; set => SetProperty(ref frequency, value); }
        /// <summary>
        /// 振荡时间
        /// </summary>
        private int shakerTime;
        /// <summary>
        /// 获取或设置振荡器时间
        /// </summary>
        public int ShakerTime { get => shakerTime; set => SetProperty(ref shakerTime, value); }
        /// <summary>
        /// 温度
        /// </summary>
        private float temperature;
        /// <summary>
        /// 获取或设置温度
        /// </summary>
        public float Temperature { get => temperature; set => SetProperty(ref temperature, value); }

        #endregion

        #region 主要函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new ShakerBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {

        }

        #endregion

    }
}
