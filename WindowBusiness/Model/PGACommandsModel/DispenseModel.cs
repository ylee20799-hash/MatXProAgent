using System.Windows.Input;
using WindowBusiness.Enums;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;
using WindowBusiness.Model.LabWareModel;
using WindowBusiness.CodeGenerator.CodeBlock.PGACodeBlock;

namespace WindowBusiness.Model.PGACommandsModel
{
    /*****************************************************************************
    ///类名称:    DispenseModel
    ///功能描述:  提供分液模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供分液模型的模型的数据与状态
    /// </summary>
    public class DispenseModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化分液模型的新实例
        /// </summary>
        public DispenseModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.Dispense; 
            CurrentMode = AE.MatX.Model.Enums.InputMode.Multiple;
            SelectWell = new Dictionary<int, int>();
            SelectTips = new HashSet<int>();
            Volumes = new ObservableCollection<int>(Enumerable.Repeat(0, 8));
            SelectTipCommand = new DelegateCommand(UpdateTip);
            MouseRightCommand = new DelegateCommand<object>(MouseRightButtonDownExe);
            MouseLeftCommand = new DelegateCommand<object>(MouseLeftButtonDownExe);
            LoadUICommand = new DelegateCommand(Loaded);
            Wells = new ObservableCollection<WellPlateModel>(); 
            LabWareList = new ObservableCollection<string> { "Please Selection", "4ml 96-well Microplate", "6-well Reagent Rack", "12-well Reagent Rack", "SpinCoat1", "SpinCoat2" };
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
                    UpdateLabware(); WellOffsetChanged();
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
        private AE.MatX.Model.Enums.InputMode _currentMode;
        /// <summary>
        /// 获取或设置当前模式
        /// </summary>
        public AE.MatX.Model.Enums.InputMode CurrentMode { get => _currentMode; set => SetProperty(ref _currentMode, value); }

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
        private string wellOffset = "0";
        /// <summary>
        /// 获取或设置孔位偏移量
        /// </summary>
        public string WellOffset { get => wellOffset; set => SetProperty(ref wellOffset, value); }

        /// <summary>
        /// 选择的LabWare初始孔
        /// </summary>
        public Dictionary<int, int> SelectWell { get; set; } = new();

        /// <summary>
        /// 保存孔位偏移量已启用
        /// </summary>
        private bool wellOffsetEnabled = true;
        /// <summary>
        /// 获取或设置孔位偏移量已启用
        /// </summary>
        public bool WellOffsetEnabled { get => wellOffsetEnabled; set => SetProperty(ref wellOffsetEnabled, value); }
        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置鼠标右侧命令
        /// </summary>
        public ICommand MouseRightCommand { get; set; }
        /// <summary>
        /// 获取或设置鼠标左侧命令
        /// </summary>
        public ICommand MouseLeftCommand { get; set; }
        /// <summary>
        /// 获取或设置加载界面命令
        /// </summary>
        public ICommand LoadUICommand { get; set; }
        /// <summary>
        /// 获取或设置选择吸头命令
        /// </summary>
        public ICommand SelectTipCommand { get; set; }

        #endregion

        #region 主要函数
        /// <summary>
        /// 孔位偏移量已变更
        /// </summary>
        private void WellOffsetChanged()
        {
            switch (LabWare)
            {
                case "4ml 96-well Microplate":
                case "6-well Reagent Rack":
                case "12-well Reagent Rack":
                    WellOffsetEnabled = true;
                    break;
                    case "SpinCoat1":
                    case "SpinCoat2":
                    WellOffsetEnabled = false;
                    break;
            }
        }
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

                case "SpinCoat1":
                case "SpinCoat2":
                    SelectWell.Clear();
                    Wells.Clear();
                    var oneWell = new OneWellPlateModel
                    {
                        X = 72,
                        Y = 37,
                        WellID = 1
                    };
                    Wells.Add(oneWell);
                    break;
            }
        }
        /// <summary>
        /// 更新吸头
        /// </summary>
        public void UpdateTip()
        {
            var orderedList = SelectTips.OrderBy(x => x).ToList();
            SelectTips = new HashSet<int>(orderedList);
        }
        /// <summary>
        /// 鼠标左侧按钮按下执行
        /// </summary>
        /// <param name="ellipse">椭圆</param>
        public void MouseLeftButtonDownExe(object ellipse)
        {
            var ell = ellipse as WellPlateModel;
            if (ell.Count >= 0 && ell.Count <= 7)
            {
                ell.Count++;
                SelectWell[ell.WellID] = ell.Count;
            }
            else
            {
                return;
            }
        }

        /// <summary>
        /// 鼠标右侧按钮按下执行
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        public void MouseRightButtonDownExe(object sender)
        {
            var ell = sender as WellPlateModel;
            if (ell.Count == 0)
            {
                SelectWell.Remove(ell.WellID);
                return;
            }
            else
            {
                ell.Count--;
                SelectWell[ell.WellID] = ell.Count;
            }
        }

        /// <summary>
        /// 已加载
        /// </summary>
        public void Loaded()
        {
            foreach (var well in Wells)
            {
                if (SelectWell.ContainsKey(well.WellID))
                {
                    well.Count = SelectWell[well.WellID];
                }
                else
                {
                    well.Count = 0;
                }
            }
        }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new DispenseBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            //if (SelectTips.Count == 0)
            //{
            //    IsVerification = false;
            //    ErrorMsg = "Must select Tip";
            //    return;
            //}
            //if (Volume <= 0 && CurrentMode == AE.MatX.Model.Enums.InputMode.Single)
            //{
            //    IsVerification = false;
            //    ErrorMsg = "Volume must be greater than 0";
            //    return;
            //}
            //if (string.IsNullOrWhiteSpace(LabWare))
            //{
            //    IsVerification = false;
            //    ErrorMsg = "LabWare must not be empty";
            //    return;
            //}
            //foreach (var tip in SelectTips)
            //{
            //    if (!AppSession.Instance[0].TipsClassInfo.ContainsKey(tip))
            //    {
            //        IsVerification = false;
            //        ErrorMsg = "The current Tip is not selected.";
            //        return;
            //    }
            //    switch (AppSession.Instance[0].TipsClassInfo[tip].TipTypeEnum)
            //    {
            //        case TipTypeEnum.Fifty:
            //            if (Volumes[tip] >= 50 || Volume >= 50)
            //            {
            //                IsVerification = false;
            //                ErrorMsg = "The volume does not match the selected Tip";
            //                return;
            //            }
            //            break;
            //        case TipTypeEnum.TwoHundred:
            //            if (Volumes[tip] >= 200 || Volume >= 200)
            //            {
            //                IsVerification = false;
            //                ErrorMsg = "The volume does not match the selected Tip";
            //                return;
            //            }
            //            break;
            //        case TipTypeEnum.Thousand:
            //            if (Volumes[tip] >= 1000 || Volume >= 1000)
            //            {
            //                IsVerification = false;
            //                ErrorMsg = "The volume does not match the selected Tip";
            //                return;
            //            }
            //            break;
            //    }
            //}
            //List<int> channelPioint = new();
            //foreach (var kvp in SelectWell)
            //{
            //    channelPioint.AddRange(Enumerable.Repeat(kvp.Key, kvp.Value));
            //}
            //if (SelectTips.Count != channelPioint.Count)
            //{
            //    IsVerification = false;
            //    ErrorMsg = "Tip number not equal to Well Number";
            //    return;
            //}
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

    }
}
