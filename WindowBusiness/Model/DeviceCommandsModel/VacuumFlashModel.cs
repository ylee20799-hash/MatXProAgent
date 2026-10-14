using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.DeviceCommandsModel
{
    /*****************************************************************************
    ///类名称:    VacuumFlashModel
    ///功能描述:  提供真空闪蒸模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供真空闪蒸模型的模型的数据与状态
    /// </summary>
    public class VacuumFlashModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化真空闪蒸模型的新实例
        /// </summary>
        public VacuumFlashModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.VacuumFlash;
        }

        #region 属性

        /// <summary>
        /// VCDId
        /// </summary>
        private int selectVCDId;
        /// <summary>
        /// 获取或设置选择真空干燥标识
        /// </summary>
        public int SelectVCDId { get => selectVCDId; set => SetProperty(ref selectVCDId, value); }

        /// <summary>
        /// 时间
        /// </summary>
        private int time;
        /// <summary>
        /// 获取或设置时间
        /// </summary>
        public int Time { get => time; set => SetProperty(ref time, value); }

        /// <summary>
        /// 压力
        /// </summary>
        public int pressure;
        /// <summary>
        /// 获取或设置压力
        /// </summary>
        public int Pressure { get => pressure; set => SetProperty(ref pressure, value); }

        /// <summary>
        /// 温度
        /// </summary>
        private int temperature;
        /// <summary>
        /// 获取或设置温度
        /// </summary>
        public int Temperature { get => temperature; set => SetProperty(ref temperature, value); }

        /// <summary>
        /// 开关舱门
        /// </summary>
        private bool isOpenDoor;
        /// <summary>
        /// 获取或设置是否打开门
        /// </summary>
        public bool IsOpenDoor { get => isOpenDoor; set => SetProperty(ref isOpenDoor, value); }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new VacuumFlashCodeBlock();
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
