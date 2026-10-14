using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.DeviceCommandsModel
{
    /*****************************************************************************
    ///类名称:    SealingFilmSettingModel
    ///功能描述:  提供封膜膜设置模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供封膜膜设置模型的模型的数据与状态
    /// </summary>
    public class SealingFilmSettingModel : TreeNodeBase
    {
        /// <summary>
        /// 初始化封膜膜设置模型的新实例
        /// </summary>
        public SealingFilmSettingModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.SealingFilmSetting;
        }

        #region 属性

        /// <summary>
        /// 封膜温度
        /// </summary>
        private int sealingTemp;
        /// <summary>
        /// 获取或设置封膜临时
        /// </summary>
        public int SealingTemp { get => sealingTemp; set => SetProperty(ref sealingTemp, value); }
        /// <summary>
        /// 封膜时间
        /// </summary>
        private int sealingTime;
        /// <summary>
        /// 获取或设置封膜时间
        /// </summary>
        public int SealingTime { get => sealingTime; set => SetProperty(ref sealingTime, value); }

        #endregion

        #region 主要函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new SealingFilmSettingCodeBlock();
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
