using AE.MatX.Model.Enums;
using WindowBusiness.Enums;
using WindowBusiness.Utillity;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;
using WindowBusiness.Model.LabWareModel;
using WindowBusiness.CodeGenerator.CodeBlock.PGACodeBlock;

namespace WindowBusiness.Model.PGACommandsModel
{
    /*****************************************************************************
    ///类名称:    MixModel
    ///功能描述:  提供混匀模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供混匀模型的模型的数据与状态
    /// </summary>
    public class MixModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化混匀模型的新实例
        /// </summary>
        public MixModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.Mix; 
            CurrentMode = AE.MatX.Model.Enums.InputMode.Multiple;
            CanHaveChildren = false;
            SelectTips = new HashSet<int>();
            SelectWell = new Dictionary<int, int>();
            Volumes = new ObservableCollection<int>();
            Wells = new ObservableCollection<WellPlateModel>();
            LabWareList = new ObservableCollection<string> { "Please Selection", "4ml 96-well Microplate", "6-well Reagent Rack", "12-well Reagent Rack" };
        }

        #region 属性

        /// <summary>
        /// 孔位集合
        /// </summary>
        private ObservableCollection<WellPlateModel> wells;
        /// <summary>
        /// 获取或设置孔位
        /// </summary>
        public ObservableCollection<WellPlateModel> Wells { get => wells; set => SetProperty(ref wells, value); }

        /// <summary>
        /// 吸液容器列表
        /// </summary>
        private ObservableCollection<string> labWareList;
        /// <summary>
        /// 获取或设置实验器皿列表
        /// </summary>
        public ObservableCollection<string> LabWareList { get => labWareList; set => SetProperty(ref labWareList, value); }

        /// <summary>
        /// 吸液容器
        /// </summary>
        private string labWare = string.Empty;
        /// <summary>
        /// 获取或设置实验器皿
        /// </summary>
        public string LabWare
        {
            get => labWare;
            set
            {
                if (SetProperty(ref labWare, value))
                {
                    UpdateLabware();
                }
            }
        }

        /// <summary>
        /// 液体类
        /// </summary>
        private string liquidClass = string.Empty;
        /// <summary>
        /// 获取或设置液体类别
        /// </summary>
        public string LiquidClass { get => liquidClass; set => SetProperty(ref liquidClass, value); }

        /// <summary>
        /// 是否统一体积吸液
        /// </summary>
        private InputMode _currentMode;
        /// <summary>
        /// 获取或设置当前模式
        /// </summary>
        public InputMode CurrentMode { get => _currentMode; set => SetProperty(ref _currentMode, value); }

        /// <summary>
        /// 通道获取Tip
        /// </summary>
        private HashSet<int> selectTips;
        /// <summary>
        /// 获取或设置选择吸头
        /// </summary>
        public HashSet<int> SelectTips { get => selectTips; set => SetProperty(ref selectTips, value); }

        /// <summary>
        /// 吸液体积
        /// </summary>
        private ObservableCollection<int> volumes;
        /// <summary>
        /// 获取或设置体积
        /// </summary>
        public ObservableCollection<int> Volumes { get => volumes; set => SetProperty(ref volumes, value); }

        /// <summary>
        /// 液体类
        /// </summary>
        private int volume;
        /// <summary>
        /// 获取或设置体积
        /// </summary>
        public int Volume { get => volume; set => SetProperty(ref volume, value); }

        /// <summary>
        /// 孔的偏移
        /// </summary>
        private string wellOffset;
        /// <summary>
        /// 获取或设置孔位偏移量
        /// </summary>
        public string WellOffset { get => wellOffset; set => SetProperty(ref wellOffset, value); }

        /// <summary>
        /// 选择的LabWare初始孔
        /// </summary>
        public Dictionary<int, int> SelectWell = new();

        /// <summary>
        /// 润洗次数
        /// </summary>
        private string mixCount;
        /// <summary>
        /// 获取或设置混匀数量
        /// </summary>
        public string MixCount { get => mixCount; set => SetProperty(ref mixCount, value); }

        #endregion

        /// <summary>
        /// 更新实验器皿
        /// </summary>
        private void UpdateLabware()
        {
            switch (labWare)
            {
                case "4ml 96-well Microplate":
                    SelectWell.Clear();
                    Wells.Clear();
                    for (int col = 0; col < 12; col++)
                    {
                        for (int row = 0; row < 8; row++)
                        {

                            var well = new NineSixWellPlateModel
                            {
                                X = 11 + col * 22,
                                Y = 11 + row * 22,
                                WellID = col * 8 + row + 1
                            };
                            Wells.Add(well);
                        }
                    }
                    break;

                case "6-well Reagent Rack":
                    SelectWell.Clear();
                    Wells.Clear();
                    for (int col = 0; col < 3; col++)
                    {
                        for (int row = 0; row < 2; row++)
                        {
                            var well = new SixWellPlateModel
                            {
                                X = 12 + col * 90,
                                Y = 13 + row * 91,
                                WellID = col * 8 + row + 1
                            };
                            Wells.Add(well);
                        }
                    }
                    break;

                case "12-well Reagent Rack":
                    SelectWell.Clear();
                    Wells.Clear();
                    for (int col = 0; col < 4; col++)
                    {
                        for (int row = 0; row < 3; row++)
                        {
                            var well = new TwelveWellPlateModel
                            {
                                X = 17 + col * 66,
                                Y = 12 + row * 61,
                                WellID = col * 8 + row + 1
                            };
                            Wells.Add(well);
                        }
                    }
                    break;
            }
        }

        #region 辅助函数

        /// <summary>
        /// 更新选中通道
        /// </summary>
        /// <param name="channel">通道</param>
        /// <param name="isSelected">是否选中</param>
        private void UpdateSelectedChannels(int channel, bool isSelected)
        {
            if (isSelected)
            {
                if (!SelectTips.Contains(channel))
                {
                    SelectTips.Add(channel);
                }
            }
            else
            {
                if (SelectTips.Contains(channel))
                {
                    SelectTips.Remove(channel);
                }
            }
        }
        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new MixBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (SelectTips.Count == 0)
            {
                IsVerification = false;
                ErrorMsg = "Must select Tip";
                return;
            }
            if (Volume <= 0 && CurrentMode == InputMode.Single)
            {
                IsVerification = false;
                ErrorMsg = "Volume must be greater than 0";
                return;
            }
            if (string.IsNullOrWhiteSpace(LabWare))
            {
                IsVerification = false;
                ErrorMsg = "LabWare must not be empty";
                return;
            }
            List<int> channelPioint = new();
            foreach (var kvp in SelectWell)
            {
                channelPioint.AddRange(Enumerable.Repeat(kvp.Key, kvp.Value));
            }
            if (SelectTips.Count != channelPioint.Count)
            {
                IsVerification = false;
                ErrorMsg = "Tip number not equal to Well Number";
                return;
            }
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

    }
}
