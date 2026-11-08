using System.Windows;
using AE.MatX.Model.Enums;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Service.Register;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel
{
    /*****************************************************************************
    ///类名称:    LocationSetViewModel
    ///功能描述:  提供位置设置视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供位置设置视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class LocationSetViewModel : BindableBase, IDisposable
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        protected readonly IRegisterService registerService;
        /// <summary>
        /// 初始化位置设置视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public LocationSetViewModel(IRegisterService _registerService)
        {
            LocationConfigModel = new LocationConfigModel();
            IsVisibility = Visibility.Visible;
            SetLocation = new DelegateCommand<string>(SetLocationCommand);
            MoveLocation = new DelegateCommand<string>(MoveLocationCommand);
            HandleKeyDownCommand = new DelegateCommand<KeyEventArgs>(HandleKeyDown);
            UnloadedCommand = new DelegateCommand(Unloaded);
            LoadedCommand = new DelegateCommand(Loaded);
            registerService = _registerService;
            ToggleAxisEnableCommand = new DelegateCommand<string>(ToggleAxisEnable, _ => !isAxisEnableChanging && ArmType == ArmType.Gripper);
        }

        #region 属性

        /// <summary>
        /// 保存是否可见性
        /// </summary>
        private Visibility _isVisibility;
        /// <summary>
        /// 获取或设置是否可见性
        /// </summary>
        public Visibility IsVisibility
        {
            get => _isVisibility;
            set => SetProperty(ref _isVisibility, value);
        }

        /// <summary>
        /// 保存机械臂类型
        /// </summary>
        protected ArmType _armType;
        /// <summary>
        /// 获取或设置机械臂类型
        /// </summary>
        public ArmType ArmType
        {
            get => _armType;
            set => SetProperty(ref _armType, value);
        }
        /// <summary>
        /// 获取或设置吸头
        /// </summary>
        public HashSet<int> Tips { get; set; } = new HashSet<int>();
        /// <summary>
        /// 获取或设置位置配置模型
        /// </summary>
        public LocationConfigModel LocationConfigModel { get; set; }
        /// <summary>
        /// 获取或设置取消
        /// </summary>
        protected CancellationTokenSource Cancellation { get; set; }

        #endregion

        #region 命令

        private bool yAxisEnabled = true;
        private bool rAxisEnabled = true;
        private bool gAxisEnabled = true;
        private bool isAxisEnableChanging;

        public string YAxisEnableText => yAxisEnabled ? "Y轴去使能" : "Y轴使能";
        public string RAxisEnableText => rAxisEnabled ? "R轴去使能" : "R轴使能";
        public string GAxisEnableText => gAxisEnabled ? "G轴去使能" : "G轴使能";
        public DelegateCommand<string> ToggleAxisEnableCommand { get; }

        private async void ToggleAxisEnable(string axisName)
        {
            if (isAxisEnableChanging || ArmType != ArmType.Gripper) return;
            if (!Enum.TryParse<ArmMoveLocation>(axisName, out var axis) ||
                (axis != ArmMoveLocation.Y && axis != ArmMoveLocation.R && axis != ArmMoveLocation.G)) return;

            bool enabled = axis switch
            {
                ArmMoveLocation.Y => yAxisEnabled,
                ArmMoveLocation.R => rAxisEnabled,
                _ => gAxisEnabled
            };
            isAxisEnableChanging = true;
            ToggleAxisEnableCommand.RaiseCanExecuteChanged();
            try
            {
                var result = await registerService.SetGripperAxisEnabled(axis, !enabled);
                if (!result.IsSuccessful)
                {
                    MessageBox.Show(result.Msg, "轴使能切换失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                switch (axis)
                {
                    case ArmMoveLocation.Y:
                        yAxisEnabled = !enabled;
                        RaisePropertyChanged(nameof(YAxisEnableText));
                        break;
                    case ArmMoveLocation.R:
                        rAxisEnabled = !enabled;
                        RaisePropertyChanged(nameof(RAxisEnableText));
                        break;
                    case ArmMoveLocation.G:
                        gAxisEnabled = !enabled;
                        RaisePropertyChanged(nameof(GAxisEnableText));
                        break;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "轴使能切换失败", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                isAxisEnableChanging = false;
                ToggleAxisEnableCommand.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// 获取或设置设置位置
        /// </summary>
        public ICommand SetLocation { get; set; }
        /// <summary>
        /// 获取或设置移动位置
        /// </summary>
        public ICommand MoveLocation { get; set; }
        /// <summary>
        /// 获取或设置句柄键按下命令
        /// </summary>
        public ICommand HandleKeyDownCommand { get; set; }
        /// <summary>
        /// 获取或设置已卸载命令
        /// </summary>
        public ICommand UnloadedCommand { get; set; }
        /// <summary>
        /// 获取或设置已加载命令
        /// </summary>
        public ICommand LoadedCommand { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 移动位置命令的执行逻辑
        /// </summary>
        /// <param name="locationType">位置类型</param>
        protected void MoveLocationCommand(string locationType)
        {
            switch (locationType)
            {
                case "X":
                    registerService.MoveArm(ArmType, ArmMoveLocation.X, LocationConfigModel.MoveX, Tips);
                    break;
                case "Y":
                    registerService.MoveArm(ArmType, ArmMoveLocation.Y, LocationConfigModel.MoveY, Tips);
                    break;
                case "Z1":
                    registerService.MoveArm(ArmType, ArmMoveLocation.Z, LocationConfigModel.MoveZ1, Tips);
                    break;
                case "Z2":
                    registerService.MoveArm(ArmType, ArmMoveLocation.Z, LocationConfigModel.MoveZ2, Tips);
                    break;
                case "R1":
                    registerService.MoveArm(ArmType, ArmMoveLocation.R, LocationConfigModel.MoveR1, Tips);
                    break;
                case "R2":
                    registerService.MoveArm(ArmType, ArmMoveLocation.R, LocationConfigModel.MoveR2, Tips);
                    break;
                case "G1":
                    registerService.MoveArm(ArmType, ArmMoveLocation.G, LocationConfigModel.MoveG1, Tips);
                    break;
                case "G2":
                    registerService.MoveArm(ArmType, ArmMoveLocation.G, LocationConfigModel.MoveG2, Tips);
                    break;
            }
        }

        /// <summary>
        /// 句柄键按下
        /// </summary>
        /// <param name="args">事件参数</param>
        protected void HandleKeyDown(KeyEventArgs args)
        {
            Thread.Sleep(500);
            switch (args.Key)
            {
                case Key.NumPad4 when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.D4 when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.X, LocationConfigModel.ActualX - LocationConfigModel.Step, Tips);
                    break;
                case Key.NumPad6 when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.D6 when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.X, LocationConfigModel.ActualX + LocationConfigModel.Step, Tips);
                    break;
                case Key.NumPad2 when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.D2 when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.Y, LocationConfigModel.ActualY - LocationConfigModel.Step, Tips);
                    break;
                case Key.NumPad8 when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.D8 when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.Y, LocationConfigModel.ActualY + LocationConfigModel.Step, Tips);
                    break;
                case Key.NumPad3 when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.D3 when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.Z, LocationConfigModel.ActualZ - LocationConfigModel.Step, Tips);
                    break;
                case Key.NumPad9 when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.D9 when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.Z, LocationConfigModel.ActualZ + LocationConfigModel.Step, Tips);
                    break;
                case Key.NumPad1 when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.D1 when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.R, LocationConfigModel.ActualR - LocationConfigModel.Step, Tips);
                    break;
                case Key.NumPad7 when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.D7 when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.R, LocationConfigModel.ActualR + LocationConfigModel.Step, Tips);
                    break;
                case Key.OemPlus when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.Add when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.G, LocationConfigModel.ActualG - LocationConfigModel.Step, Tips);
                    break;
                case Key.OemMinus when Keyboard.Modifiers == ModifierKeys.Control:
                case Key.Subtract when Keyboard.Modifiers == ModifierKeys.Control:
                    registerService.MoveArm(ArmType, ArmMoveLocation.G, LocationConfigModel.ActualG + LocationConfigModel.Step, Tips);
                    break;
            }
        }

        /// <summary>
        /// 设置位置命令的执行逻辑
        /// </summary>
        /// <param name="locationType">位置类型</param>
        protected void SetLocationCommand(string locationType)
        {
            switch (locationType)
            {
                case "XY":
                    LocationConfigModel.MoveX = LocationConfigModel.ActualX;
                    LocationConfigModel.MoveY = LocationConfigModel.ActualY;
                    break;
                case "Z1":
                    LocationConfigModel.MoveZ1 = LocationConfigModel.ActualZ;
                    break;
                case "Z2":
                    LocationConfigModel.MoveZ2 = LocationConfigModel.ActualZ;
                    break;
                case "R1":
                    LocationConfigModel.MoveR1 = LocationConfigModel.ActualR;
                    break;
                case "R2":
                    LocationConfigModel.MoveR2 = LocationConfigModel.ActualR;
                    break;
                case "G1":
                    LocationConfigModel.MoveG1 = LocationConfigModel.ActualG;
                    break;
                case "G2":
                    LocationConfigModel.MoveG2 = LocationConfigModel.ActualG;
                    break;
            }
        }

        /// <summary>
        /// 已卸载
        /// </summary>
        protected void Unloaded()
        {
            Dispose();
        }

        /// <summary>
        /// 已加载
        /// </summary>
        protected void Loaded()
        {
            if (Cancellation == null)
            {
                Cancellation = new CancellationTokenSource();
                registerService.LocationShow(ArmType, (model =>
                {
                    Application.Current.Dispatcher.Invoke((delegate
                    {
                        LocationConfigModel.ActualX = model.X;
                        LocationConfigModel.ActualY = model.Y;
                        LocationConfigModel.ActualZ = model.Z;
                        LocationConfigModel.ActualG = model.G;
                        LocationConfigModel.ActualR = model.R;
                    }));
                }), Cancellation.Token);
            }
        }

        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        public void Dispose()
        {
            Cancellation?.Cancel();
            Cancellation = null;
        }

        #endregion

    }
}
