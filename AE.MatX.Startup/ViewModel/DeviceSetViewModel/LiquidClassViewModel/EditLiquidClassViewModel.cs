using AE.MatX.Model.Models;
using System.Windows.Input;
using AE.MatX.Service.Register;
using AE.MatX.Common.DataCenter;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel.LiquidClassViewModel
{
    /*****************************************************************************
    ///类名称:    EditLiquidClassViewModel
    ///功能描述:  提供编辑液体类别视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供编辑液体类别视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class EditLiquidClassViewModel : BindableBase
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        private IRegisterService registerService;
        /// <summary>
        /// 初始化编辑液体类别视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public EditLiquidClassViewModel(IRegisterService _registerService)
        {
            LiquidClassInfo = new LiquidClassInfo();
            LiquidClassInfo.Definitions = new ObservableCollection<float>(Enumerable.Repeat(0f, 8));

            AddCommand = new DelegateCommand(UpdateLiquidClass);

            LiquidNames = new ObservableCollection<string>(AppSession.Instance[0].LiquidClassContext.LiquidClass.Select(x => x.Name));
            IsCheckCommand = new DelegateCommand(Exe);
            registerService = _registerService;
        }

        #region 属性

        /// <summary>
        /// 保存液体名称
        /// </summary>
        private ObservableCollection<string> liquidNames;
        /// <summary>
        /// 获取或设置液体名称
        /// </summary>
        public ObservableCollection<string> LiquidNames
        {
            get => liquidNames;
            set => SetProperty(ref liquidNames, value);
        }

        /// <summary>
        /// 保存液体名称
        /// </summary>
        private string liquidName = string.Empty;
        /// <summary>
        /// 获取或设置液体名称
        /// </summary>
        public string LiquidName
        {
            get => liquidName;
            set => SetProperty(ref liquidName, value);
        }
        /// <summary>
        /// 获取或设置液体标识
        /// </summary>
        public int LiquidID { get; set; }

        /// <summary>
        /// 保存液体类别信息
        /// </summary>
        private LiquidClassInfo liquidClassInfo;
        /// <summary>
        /// 获取或设置液体类别信息
        /// </summary>
        public LiquidClassInfo LiquidClassInfo
        {
            get => liquidClassInfo;
            set => SetProperty(ref liquidClassInfo, value);
        }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置添加命令
        /// </summary>
        public ICommand AddCommand { get; set; }
        /// <summary>
        /// 获取或设置是否检查命令
        /// </summary>
        public ICommand IsCheckCommand { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 更新液体类别
        /// </summary>
        public void UpdateLiquidClass()
        {
            registerService.DataCenter.UpdataLiquidClass(LiquidID, LiquidClassInfo);
        }

        /// <summary>
        /// 执行
        /// </summary>
        public void Exe()
        {
            if (!LiquidNames.Contains(LiquidName)) { return; }
            LiquidID = registerService.DataCenter.GetLiquidId(LiquidName);
            var LiquidCoefficient = registerService.DataCenter.GetLiquidCoefficient(LiquidID);
            LiquidClassInfo.LiquidName = LiquidName;
            if (LiquidCoefficient.IsUnified == true)
            {
                LiquidClassInfo.CurrentMode = Model.Enums.InputMode.Single;
                LiquidClassInfo.Definition = (float)LiquidCoefficient.UnifiedValue;
            }
            else
            {
                LiquidClassInfo.CurrentMode = Model.Enums.InputMode.Multiple;
                LiquidClassInfo.Definitions.Add((float)LiquidCoefficient.Ch1);
                LiquidClassInfo.Definitions.Add((float)LiquidCoefficient.Ch2);
                LiquidClassInfo.Definitions.Add((float)LiquidCoefficient.Ch3);
                LiquidClassInfo.Definitions.Add((float)LiquidCoefficient.Ch4);
                LiquidClassInfo.Definitions.Add((float)LiquidCoefficient.Ch5);
                LiquidClassInfo.Definitions.Add((float)LiquidCoefficient.Ch6);
                LiquidClassInfo.Definitions.Add((float)LiquidCoefficient.Ch7);
                LiquidClassInfo.Definitions.Add((float)LiquidCoefficient.Ch8);
            }
            var aspirationConfig = registerService.DataCenter.GetAspirationConfig(LiquidID);
            LiquidClassInfo.AsSpeed = aspirationConfig.Speed;
            LiquidClassInfo.AsConditioningVolume = aspirationConfig.WetVolume;
            LiquidClassInfo.AsDelay = aspirationConfig.Delay;
            LiquidClassInfo.AsDetectionPosition = aspirationConfig.DetectionStartPosition;
            LiquidClassInfo.AsDetectionSpeed = aspirationConfig.DetectionSpeed;
            LiquidClassInfo.AsDetectionThreshold = (float)aspirationConfig.DetectionThreshold;
            LiquidClassInfo.AsExcessVolume = aspirationConfig.ExcessVolume;
            LiquidClassInfo.AsIsLiquidLevelDetection = aspirationConfig.EnableDetection;
            LiquidClassInfo.AsLeadingAirgap = aspirationConfig.LeadingAirgap;
            LiquidClassInfo.AsRetractOffset = aspirationConfig.RetractOffset;
            LiquidClassInfo.AsTrailingAirgap = aspirationConfig.TrailingAirgap;
            var dispenseConfig = registerService.DataCenter.GetDispenseConfig(LiquidID);
            LiquidClassInfo.DsDelay = dispenseConfig.Delay;
            LiquidClassInfo.DsDetectionPosition = dispenseConfig.DetectionStartPositiont;
            LiquidClassInfo.DsDetectionSpeed = dispenseConfig.DetectionSpeed;
            LiquidClassInfo.DsDetectionThreshold = (float)dispenseConfig.DetectionThreshold;
            LiquidClassInfo.DispenseSpeed = dispenseConfig.Speed;
            LiquidClassInfo.DsIsLiquidLevelDetection = dispenseConfig.EnableDetection;
            LiquidClassInfo.DsRetractOffset = dispenseConfig.RetractOffset;
            LiquidClassInfo.DsTrailingAirgap = dispenseConfig.TrailingAirgap;

        }

        #endregion

    }
}
