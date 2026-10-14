using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    LiquidClassInfo
    ///功能描述:  封装液体类别信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装液体类别信息的数据及相关操作
    /// </summary>
    public class LiquidClassInfo : INotifyPropertyChanged
    {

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
            set
            {
                if (liquidName != value)
                {
                    liquidName = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (currentMode != value)
                {
                    currentMode = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (definition != value)
                {
                    definition = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (definitions != value)
                {
                    definitions = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asSpeed != value)
                {
                    asSpeed = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asDelay != value)
                {
                    asDelay = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asExcessVolume != value)
                {
                    asExcessVolume = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asLeadingAirgap != value)
                {
                    asLeadingAirgap = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asConditioningVolume != value)
                {
                    asConditioningVolume = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asTrailingAirgap != value)
                {
                    asTrailingAirgap = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asRetractOffset != value)
                {
                    asRetractOffset = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asIsLiquidLevelDetection != value)
                {
                    asIsLiquidLevelDetection = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asDetectionPosition != value)
                {
                    asDetectionPosition = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asDetectionSpeed != value)
                {
                    asDetectionSpeed = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (asDetectionThreshold != value)
                {
                    asDetectionThreshold = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (dispenseSpeed != value)
                {
                    dispenseSpeed = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (dsDelay != value)
                {
                    dsDelay = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (dsTrailingAirgap != value)
                {
                    dsTrailingAirgap = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (dsRetractOffset != value)
                {
                    dsRetractOffset = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (dsIsLiquidLevelDetection != value)
                {
                    dsIsLiquidLevelDetection = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (dsDetectionPosition != value)
                {
                    dsDetectionPosition = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (dsDetectionSpeed != value)
                {
                    dsDetectionSpeed = value;
                    OnPropertyChanged();
                }
            }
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
            set
            {
                if (dsDetectionThreshold != value)
                {
                    dsDetectionThreshold = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 通知属性已变更事件的订阅者
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// 处理属性已变更事件
        /// </summary>
        /// <param name="propertyName">属性名称</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
