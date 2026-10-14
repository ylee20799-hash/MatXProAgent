using System.Collections.ObjectModel;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    LiquidClassModel
    ///功能描述:  提供液体类别模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供液体类别模型的模型的数据与状态
    /// </summary>
    public class LiquidClassModel : BindableBase
    {

        #region 属性

        /// <summary>
        /// 保存液体名称
        /// </summary>
        private string liquidName;
        /// <summary>
        /// 获取或设置液体名称
        /// </summary>
        public string LiquidName
        {
            get => liquidName;
            set => SetProperty(ref liquidName, value);
        }

        /// <summary>
        /// 保存当前模式
        /// </summary>
        private AE.MatX.Model.Enums.InputMode currentMode;
        /// <summary>
        /// 获取或设置当前模式
        /// </summary>
        public AE.MatX.Model.Enums.InputMode CurrentMode
        {
            get => currentMode;
            set => SetProperty(ref currentMode, value);
        }

        /// <summary>
        /// 保存定义
        /// </summary>
        private float definition;
        /// <summary>
        /// 获取或设置定义
        /// </summary>
        public float Definition
        {
            get => definition;
            set => SetProperty(ref definition, value);
        }

        /// <summary>
        /// 保存定义
        /// </summary>
        private ObservableCollection<float> definitions;
        /// <summary>
        /// 获取或设置定义
        /// </summary>
        public ObservableCollection<float> Definitions
        {
            get => definitions;
            set => SetProperty(ref definitions, value);
        }

        /// <summary>
        /// 保存作为速度
        /// </summary>
        private int asSpeed;
        /// <summary>
        /// 获取或设置作为速度
        /// </summary>
        public int AsSpeed
        {
            get => asSpeed;
            set => SetProperty(ref asSpeed, value);
        }

        /// <summary>
        /// 保存作为延时
        /// </summary>
        private int asDelay;
        /// <summary>
        /// 获取或设置作为延时
        /// </summary>
        public int AsDelay
        {
            get => asDelay;
            set => SetProperty(ref asDelay, value);
        }

        /// <summary>
        /// 保存作为多余体积
        /// </summary>
        private int asExcessVolume;
        /// <summary>
        /// 获取或设置作为多余体积
        /// </summary>
        public int AsExcessVolume
        {
            get => asExcessVolume;
            set => SetProperty(ref asExcessVolume, value);
        }

        /// <summary>
        /// 保存作为前导空气间隙
        /// </summary>
        private int asLeadingAirgap;
        /// <summary>
        /// 获取或设置作为前导空气间隙
        /// </summary>
        public int AsLeadingAirgap
        {
            get => asLeadingAirgap;
            set => SetProperty(ref asLeadingAirgap, value);
        }

        /// <summary>
        /// 保存作为预处理体积
        /// </summary>
        private int asConditioningVolume;
        /// <summary>
        /// 获取或设置作为预处理体积
        /// </summary>
        public int AsConditioningVolume
        {
            get => asConditioningVolume;
            set => SetProperty(ref asConditioningVolume, value);
        }

        /// <summary>
        /// 保存作为尾部空气间隙
        /// </summary>
        private int asTrailingAirgap;
        /// <summary>
        /// 获取或设置作为尾部空气间隙
        /// </summary>
        public int AsTrailingAirgap
        {
            get => asTrailingAirgap;
            set => SetProperty(ref asTrailingAirgap, value);
        }

        /// <summary>
        /// 保存作为回撤偏移量
        /// </summary>
        private double asRetractOffset;
        /// <summary>
        /// 获取或设置作为回撤偏移量
        /// </summary>
        public double AsRetractOffset
        {
            get => asRetractOffset;
            set => SetProperty(ref asRetractOffset, value);
        }

        /// <summary>
        /// 保存作为是否液体等级检测
        /// </summary>
        private bool asIsLiquidLevelDetection;
        /// <summary>
        /// 获取或设置作为是否液体等级检测
        /// </summary>
        public bool AsIsLiquidLevelDetection
        {
            get => asIsLiquidLevelDetection;
            set => SetProperty(ref asIsLiquidLevelDetection, value);
        }

        /// <summary>
        /// 保存作为检测位置
        /// </summary>
        private string asDetectionPosition;
        /// <summary>
        /// 获取或设置作为检测位置
        /// </summary>
        public string AsDetectionPosition
        {
            get => asDetectionPosition;
            set => SetProperty(ref asDetectionPosition, value);
        }

        /// <summary>
        /// 保存作为检测速度
        /// </summary>
        private int asDetectionSpeed;
        /// <summary>
        /// 获取或设置作为检测速度
        /// </summary>
        public int AsDetectionSpeed
        {
            get => asDetectionSpeed;
            set => SetProperty(ref asDetectionSpeed, value);
        }

        /// <summary>
        /// 保存作为检测阈值
        /// </summary>
        private float asDetectionThreshold;
        /// <summary>
        /// 获取或设置作为检测阈值
        /// </summary>
        public float AsDetectionThreshold
        {
            get => asDetectionThreshold;
            set => SetProperty(ref asDetectionThreshold, value);
        }

        /// <summary>
        /// 保存分液速度
        /// </summary>
        private int dispenseSpeed;
        /// <summary>
        /// 获取或设置分液速度
        /// </summary>
        public int DispenseSpeed
        {
            get => dispenseSpeed;
            set => SetProperty(ref dispenseSpeed, value);
        }

        /// <summary>
        /// 保存数据集延时
        /// </summary>
        private int dsDelay;
        /// <summary>
        /// 获取或设置数据集延时
        /// </summary>
        public int DsDelay
        {
            get => dsDelay;
            set => SetProperty(ref dsDelay, value);
        }

        /// <summary>
        /// 保存数据集尾部空气间隙
        /// </summary>
        private int dsTrailingAirgap;
        /// <summary>
        /// 获取或设置数据集尾部空气间隙
        /// </summary>
        public int DsTrailingAirgap
        {
            get => dsTrailingAirgap;
            set => SetProperty(ref dsTrailingAirgap, value);
        }

        /// <summary>
        /// 保存数据集回撤偏移量
        /// </summary>
        private double dsRetractOffset;
        /// <summary>
        /// 获取或设置数据集回撤偏移量
        /// </summary>
        public double DsRetractOffset
        {
            get => dsRetractOffset;
            set => SetProperty(ref dsRetractOffset, value);
        }

        /// <summary>
        /// 保存数据集是否液体等级检测
        /// </summary>
        private bool dsIsLiquidLevelDetection;
        /// <summary>
        /// 获取或设置数据集是否液体等级检测
        /// </summary>
        public bool DsIsLiquidLevelDetection
        {
            get => dsIsLiquidLevelDetection;
            set => SetProperty(ref dsIsLiquidLevelDetection, value);
        }

        /// <summary>
        /// 保存数据集检测位置
        /// </summary>
        private string dsDetectionPosition;
        /// <summary>
        /// 获取或设置数据集检测位置
        /// </summary>
        public string DsDetectionPosition
        {
            get => dsDetectionPosition;
            set => SetProperty(ref dsDetectionPosition, value);
        }

        /// <summary>
        /// 保存数据集检测速度
        /// </summary>
        private int dsDetectionSpeed;
        /// <summary>
        /// 获取或设置数据集检测速度
        /// </summary>
        public int DsDetectionSpeed
        {
            get => dsDetectionSpeed;
            set => SetProperty(ref dsDetectionSpeed, value);
        }

        /// <summary>
        /// 保存数据集检测阈值
        /// </summary>
        private float dsDetectionThreshold;
        /// <summary>
        /// 获取或设置数据集检测阈值
        /// </summary>
        public float DsDetectionThreshold
        {
            get => dsDetectionThreshold;
            set => SetProperty(ref dsDetectionThreshold, value);
        }

        #endregion

    }
}
