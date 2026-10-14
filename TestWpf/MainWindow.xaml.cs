using System;
using System.Text;
using System.Windows;
using AE.MatX.Model.Models;
using System.Windows.Input;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using System.Windows.Controls;
using AE.MatX.Service.Register;
using AE.MatX.Service.DeviceService;
using AE.MatX.DeviceFactory.Factorys;
using AE.MatX.DeviceFactory.IFactorys;

namespace TestWpf
{
    /*****************************************************************************
    ///类名称:    MainWindow
    ///功能描述:  提供主流程窗口的窗口显示与交互
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供主流程窗口的窗口显示与交互
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// 获取或设置蜂鸣器设备
        /// </summary>
        internal IBuzzerDevice BuzzerDevice { get; }
        /// <summary>
        /// 获取或设置封膜膜设备
        /// </summary>
        internal ISealingFilmDevice SealingFilmDevice { get; }
        /// <summary>
        /// 获取或设置液体设备
        /// </summary>
        internal ILiquidDevice LiquidDevice { get; }
        /// <summary>
        /// 获取或设置夹爪设备
        /// </summary>
        internal IGripperDevice GripperDevice { get; }
        /// <summary>
        /// 获取或设置气体吹气设备
        /// </summary>
        internal IAirBlowingDevice AirBlowingDevice { get; }
        /// <summary>
        /// 获取或设置相机光源设备
        /// </summary>
        internal ICamerLightDevice CamerLightDevice { get; }
        /// <summary>
        /// 获取或设置旋涂涂膜机设备
        /// </summary>
        internal ISpinCoaterDevice SpinCoaterDevice { get; }
        /// <summary>
        /// 获取或设置真空泵设备
        /// </summary>
        internal IVacuumPumpDevice VacuumPumpDevice { get; }
        /// <summary>
        /// 获取或设置真空闪蒸设备
        /// </summary>
        internal IVacuumFlashDevice VacuumFlashDevice { get; }
        /// <summary>
        /// 获取或设置环境光源设备
        /// </summary>
        internal IAmbientLightDevice AmbientLightDevice { get; }
        /// <summary>
        /// 获取或设置侧向吹气设备
        /// </summary>
        internal ISideBlowningDevice SideBlowningDevice { get; }
        /// <summary>
        /// 获取或设置呼吸光源设备
        /// </summary>
        internal IBreathingLightDevice BreathingLightDevice { get; }
        /// <summary>
        /// 获取或设置振荡控制器
        /// </summary>
        internal IOscillationController OscillationController { get; }
        /// <summary>
        /// 获取或设置气体吹气电机控制器
        /// </summary>
        internal IAirBlowingMotorController AirBlowingMotorController { get; }
        /// <summary>
        /// 保存设备工厂
        /// </summary>
        private readonly IDeviceFactoryByData deviceFactory;
        /// <summary>
        /// 初始化主流程窗口的新实例
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            MyLogHelper.AddTestLog = (s => AddLog(s));
            RegisterService registerService = new RegisterService();
            registerService.MainInitialize();
            deviceFactory = new DeviceFactoryByData();

            LiquidDevice = deviceFactory.CreateDevice<ILiquidDevice>();
            GripperDevice = deviceFactory.CreateDevice<IGripperDevice>();
            SpinCoaterDevice = deviceFactory.CreateDevice<ISpinCoaterDevice>();
            VacuumPumpDevice = deviceFactory.CreateDevice<IVacuumPumpDevice>();
            CamerLightDevice = deviceFactory.CreateDevice<ICamerLightDevice>();
            AirBlowingDevice = deviceFactory.CreateDevice<IAirBlowingDevice>();
            SealingFilmDevice = deviceFactory.CreateDevice<ISealingFilmDevice>();
            VacuumFlashDevice = deviceFactory.CreateDevice<IVacuumFlashDevice>();
            SideBlowningDevice = deviceFactory.CreateDevice<ISideBlowningDevice>();
            OscillationController = deviceFactory.CreateDevice<IOscillationController>();
            AirBlowingMotorController = deviceFactory.CreateDevice<IAirBlowingMotorController>();
            BuzzerDevice = deviceFactory.CreateDevice<IBuzzerDevice>();
            AmbientLightDevice = deviceFactory.CreateDevice<IAmbientLightDevice>();
            BreathingLightDevice = deviceFactory.CreateDevice<IBreathingLightDevice>();
        }
        // ========== 抓手机械臂 ==========
        /// <summary>
        /// 按钮增益初始化点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonG_Init_Click(object sender, RoutedEventArgs e)
        {
            AddLog("抓手机械臂：初始化");
            MethodResult<bool> result = GripperDevice?.GripperInit();
            if (result.IsSuccessful)
            {
                AddLog("初始化完成");
            }
            else
            {
                AddLog(result.Msg);
            }
        }

        /// <summary>
        /// 按钮增益获取点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonG_Get_Click(object sender, RoutedEventArgs e)
        {
            AddLog("抓手机械臂：获取位置");

            if (GripperDevice == null)
            {
                AddLog("错误：GripperDevice 未初始化");
                return;
            }

            try
            {
                // 获取X轴（根据复选框决定）
                if (CheckBoxGX.IsChecked == true)
                {
                    MethodResult<float> resultX = GripperDevice.GetXAxis();
                    if (!resultX.IsSuccessful)
                    {
                        AddLog($"获取X轴失败：{resultX.Msg}");
                    }
                    else
                    {
                        TextBoxGX.Text = resultX.Data.ToString();
                    }
                }

                // 获取Y轴（根据复选框决定）
                if (CheckBoxGY.IsChecked == true)
                {
                    MethodResult<float> resultY = GripperDevice.GetYAxis();
                    if (!resultY.IsSuccessful)
                    {
                        AddLog($"获取Y轴失败：{resultY.Msg}");
                    }
                    else
                    {
                        TextBoxGY.Text = resultY.Data.ToString();
                    }
                }

                // 获取Z轴（根据复选框决定）
                if (CheckBoxGZ.IsChecked == true)
                {
                    MethodResult<float> resultZ = GripperDevice.GetZAxis();
                    if (!resultZ.IsSuccessful)
                    {
                        AddLog($"获取Z轴失败：{resultZ.Msg}");
                    }
                    else
                    {
                        TextBoxGZ.Text = resultZ.Data.ToString();
                    }
                }

                // 获取G轴（根据复选框决定）
                if (CheckBoxGG.IsChecked == true)
                {
                    MethodResult<float> resultG = GripperDevice.GetGAxis();
                    if (!resultG.IsSuccessful)
                    {
                        AddLog($"获取G轴失败：{resultG.Msg}");
                    }
                    else
                    {
                        TextBoxGG.Text = resultG.Data.ToString();
                    }
                }

                // 获取R轴（根据复选框决定）
                if (CheckBoxGR.IsChecked == true)
                {
                    MethodResult<float> resultR = GripperDevice.GetRAxis();
                    if (!resultR.IsSuccessful)
                    {
                        AddLog($"获取R轴失败：{resultR.Msg}");
                    }
                    else
                    {
                        TextBoxGR.Text = resultR.Data.ToString();
                    }
                }
                // 记录哪些轴已成功获取
                List<string> retrievedAxes = new List<string>();
                if (CheckBoxGX.IsChecked == true && !string.IsNullOrEmpty(TextBoxGX.Text)) retrievedAxes.Add("X轴");
                if (CheckBoxGY.IsChecked == true && !string.IsNullOrEmpty(TextBoxGY.Text)) retrievedAxes.Add("Y轴");
                if (CheckBoxGZ.IsChecked == true && !string.IsNullOrEmpty(TextBoxGZ.Text)) retrievedAxes.Add("Z轴");
                if (CheckBoxGG.IsChecked == true && !string.IsNullOrEmpty(TextBoxGG.Text)) retrievedAxes.Add("G轴");
                if (CheckBoxGR.IsChecked == true && !string.IsNullOrEmpty(TextBoxGR.Text)) retrievedAxes.Add("R轴");

                if (retrievedAxes.Count > 0)
                {
                    AddLog($"已成功获取：{string.Join("、", retrievedAxes)}");
                }
            }
            catch (Exception ex)
            {
                AddLog($"获取位置时发生异常：{ex.Message}");
            }
        }
        /// <summary>
        /// 按钮增益设置点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonG_Set_Click(object sender, RoutedEventArgs e)
        {
            AddLog("抓手机械臂：设置位置");

            if (GripperDevice == null)
            {
                AddLog("错误：GripperDevice 未初始化");
                return;
            }

            try
            {
                List<string> setAxes = new List<string>();

                // 设置X轴（根据复选框决定）
                if (CheckBoxGX.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxGX.Text))
                {
                    if (float.TryParse(TextBoxGX.Text, out float x))
                    {
                        MethodResult<bool> resultX = GripperDevice.XAxis(x, 20);
                        if (!resultX.IsSuccessful)
                        {
                            AddLog($"设置X轴失败：{resultX.Msg}");
                        }
                        else
                        {
                            setAxes.Add($"X轴={x}");
                        }
                    }
                    else
                    {
                        AddLog("X轴输入格式错误，请输入有效的数字");
                    }
                }

                // 设置Y轴（根据复选框决定）
                if (CheckBoxGY.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxGY.Text))
                {
                    if (float.TryParse(TextBoxGY.Text, out float y))
                    {
                        MethodResult<bool> resultY = GripperDevice.YAxis(y, 20);
                        if (!resultY.IsSuccessful)
                        {
                            AddLog($"设置Y轴失败：{resultY.Msg}");
                        }
                        else
                        {
                            setAxes.Add($"Y轴={y}");
                        }
                    }
                    else
                    {
                        AddLog("Y轴输入格式错误，请输入有效的数字");
                    }
                }

                // 设置Z轴（根据复选框决定）
                if (CheckBoxGZ.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxGZ.Text))
                {
                    if (float.TryParse(TextBoxGZ.Text, out float z))
                    {
                        MethodResult<bool> resultZ = GripperDevice.ZAxis(z, 20);
                        if (!resultZ.IsSuccessful)
                        {
                            AddLog($"设置Z轴失败：{resultZ.Msg}");
                        }
                        else
                        {
                            setAxes.Add($"Z轴={z}");
                        }
                    }
                    else
                    {
                        AddLog("Z轴输入格式错误，请输入有效的数字");
                    }
                }

                // 设置G轴（根据复选框决定）
                if (CheckBoxGG.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxGG.Text))
                {
                    if (float.TryParse(TextBoxGG.Text, out float g))
                    {
                        MethodResult<bool> resultG = GripperDevice.GAxis(g, 20);
                        if (!resultG.IsSuccessful)
                        {
                            AddLog($"设置G轴失败：{resultG.Msg}");
                        }
                        else
                        {
                            setAxes.Add($"G轴={g}");
                        }
                    }
                    else
                    {
                        AddLog("G轴输入格式错误，请输入有效的数字");
                    }
                }

                // 设置R轴（根据复选框决定）
                if (CheckBoxGR.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxGR.Text))
                {
                    if (float.TryParse(TextBoxGR.Text, out float r))
                    {
                        MethodResult<bool> resultR = GripperDevice.RAxis(r, 20);
                        if (!resultR.IsSuccessful)
                        {
                            AddLog($"设置R轴失败：{resultR.Msg}");
                        }
                        else
                        {
                            setAxes.Add($"R轴={r}");
                        }
                    }
                    else
                    {
                        AddLog("R轴输入格式错误，请输入有效的数字");
                    }
                }

                // 记录设置结果
                if (setAxes.Count > 0)
                {
                    AddLog($"已成功设置：{string.Join("、", setAxes)}");
                }
                else
                {
                    AddLog("没有设置任何轴（请确保勾选复选框并输入有效数值）");
                }
            }
            catch (Exception ex)
            {
                AddLog($"设置位置时发生异常：{ex.Message}");
            }
        }

        // ========== 移液机械臂 ==========
        /// <summary>
        /// 按钮长度初始化点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonL_Init_Click(object sender, RoutedEventArgs e)
        {
            AddLog("移液机械臂：初始化");
            MethodResult<bool> result = LiquidDevice?.LiquidInit();
            if (result.IsSuccessful)
            {
                AddLog("初始化完成");
            }
            else
            {
                AddLog(result.Msg);
            }
        }

        /// <summary>
        /// 按钮长度获取点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonL_Get_Click(object sender, RoutedEventArgs e)
        {
            AddLog("移液机械臂：获取位置");

            if (LiquidDevice == null)
            {
                AddLog("错误：LiquidDevice 未初始化");
                return;
            }

            try
            {
                List<string> retrievedAxes = new List<string>();

                // 获取X轴
                if (CheckBoxLX.IsChecked == true)
                {
                    MethodResult<float> resultX = LiquidDevice.GetXAxis();
                    if (!resultX.IsSuccessful)
                    {
                        AddLog($"获取X轴失败：{resultX.Msg}");
                    }
                    else
                    {
                        TextBoxLX.Text = resultX.Data.ToString();
                        retrievedAxes.Add("X轴");
                    }
                }

                for (int i = 1; i <= 8; i++)
                {
                    var checkbox = FindName($"CheckBoxLY{i}") as CheckBox;
                    var textbox = FindName($"TextBoxLY{i}") as TextBox;

                    if (checkbox != null && checkbox.IsChecked == true && textbox != null)
                    {
                        if (LiquidDevice.YAxisCan != null && LiquidDevice.YAxisCan.Length >= i)
                        {
                            MethodResult<Dictionary<int, float>> resultZ = LiquidDevice.GetYAxis(LiquidDevice.YAxisCan[i - 1].MotorId);
                            if (!resultZ.IsSuccessful)
                            {
                                AddLog($"获取Y{i}轴失败：{resultZ.Msg}");
                            }
                            else if (resultZ.Data != null && resultZ.Data.Any())
                            {
                                textbox.Text = resultZ.Data.First().Value.ToString();
                                retrievedAxes.Add($"Y{i}轴");
                            }
                        }
                    }
                }
                // 获取Z轴1-8
                for (int i = 1; i <= 8; i++)
                {
                    var checkbox = FindName($"CheckBoxLZ{i}") as CheckBox;
                    var textbox = FindName($"TextBoxLZ{i}") as TextBox;

                    if (checkbox != null && checkbox.IsChecked == true && textbox != null)
                    {
                        if (LiquidDevice.ZAxisCan != null && LiquidDevice.ZAxisCan.Length >= i)
                        {
                            MethodResult<Dictionary<int, float>> resultZ = LiquidDevice.GetZAxis(LiquidDevice.ZAxisCan[i - 1].MotorId);
                            if (!resultZ.IsSuccessful)
                            {
                                AddLog($"获取Z{i}轴失败：{resultZ.Msg}");
                            }
                            else if (resultZ.Data != null && resultZ.Data.Any())
                            {
                                textbox.Text = resultZ.Data.First().Value.ToString();
                                retrievedAxes.Add($"Z{i}轴");
                            }
                        }
                    }
                }

                // 获取G轴1-8
                for (int i = 1; i <= 8; i++)
                {
                    var checkbox = FindName($"CheckBoxLG{i}") as CheckBox;
                    var textbox = FindName($"TextBoxLG{i}") as TextBox;

                    if (checkbox != null && checkbox.IsChecked == true && textbox != null)
                    {
                        if (LiquidDevice.GAxisCan != null && LiquidDevice.GAxisCan.Length >= i)
                        {
                            MethodResult<Dictionary<int, float>> resultG = LiquidDevice.GetGAxis(LiquidDevice.GAxisCan[i - 1].MotorId);
                            if (!resultG.IsSuccessful)
                            {
                                AddLog($"获取G{i}轴失败：{resultG.Msg}");
                            }
                            else if (resultG.Data != null && resultG.Data.Any())
                            {
                                textbox.Text = resultG.Data.First().Value.ToString();
                                retrievedAxes.Add($"G{i}轴");
                            }
                        }
                    }
                }

                // 记录成功获取的轴
                if (retrievedAxes.Count > 0)
                {
                    AddLog($"已成功获取：{string.Join("、", retrievedAxes)}");
                }
                else
                {
                    AddLog("没有获取任何轴位置（请确保勾选复选框）");
                }
            }
            catch (Exception ex)
            {
                AddLog($"获取位置时发生异常：{ex.Message}");
            }
        }
        /// <summary>
        /// 按钮长度设置点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonL_Set_Click(object sender, RoutedEventArgs e)
        {
            AddLog("移液机械臂：设置位置");

            if (LiquidDevice == null)
            {
                AddLog("错误：LiquidDevice 未初始化");
                return;
            }

            List<string> setAxes = new List<string>();

            try
            {
                // 设置X轴
                if (CheckBoxLX.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxLX.Text))
                {
                    if (float.TryParse(TextBoxLX.Text, out float x))
                    {
                        MethodResult<bool> resultX = LiquidDevice.XAxis(x, 20);
                        if (!resultX.IsSuccessful)
                        {
                            AddLog($"设置X轴失败：{resultX.Msg}");
                        }
                        else
                        {
                            setAxes.Add($"X轴={x}");
                        }
                    }
                    else
                    {
                        AddLog("X轴输入格式错误，请输入有效的数字");
                    }
                }

                // 设置Y轴（使用所有Y轴电机ID）
                if (CheckBoxLY1.IsChecked == true && !string.IsNullOrWhiteSpace(TextBoxLY1.Text))
                {
                    if (float.TryParse(TextBoxLY1.Text, out float y))
                    {
                        if (LiquidDevice.YAxisCan != null && LiquidDevice.YAxisCan.Any())
                        {
                            HashSet<int> yAxisMotorIds = LiquidDevice.YAxisCan.Select(a => a.MotorId).ToHashSet();
                            MethodResult<bool> resultY = LiquidDevice.YAxis(yAxisMotorIds, y, 20);
                            if (!resultY.IsSuccessful)
                            {
                                AddLog($"设置Y轴失败：{resultY.Msg}");
                            }
                            else
                            {
                                setAxes.Add($"Y轴={y}");
                            }
                        }
                        else
                        {
                            AddLog("Y轴：YAxisCan数组为空或未初始化");
                        }
                    }
                    else
                    {
                        AddLog("Y轴输入格式错误，请输入有效的数字");
                    }
                }
                bool isAllZ = true;
                for (int i = 1; i <= 8; i++)
                {
                    var checkbox = FindName($"CheckBoxLZ{i}") as CheckBox;
                    if(checkbox.IsChecked != true)
                    {
                        isAllZ = false;
                    }
                }
                if (isAllZ)
                {
                    if (float.TryParse(TextBoxLZ1.Text, out float z))
                    {
                        MethodResult<bool> resultZ = LiquidDevice.ZAxis(LiquidDevice.ZAxisCan.Select(c=>c.MotorId).ToHashSet(), z, 20);
                        if (!resultZ.IsSuccessful)
                        {
                            AddLog($"设置Z轴整体移动失败：{resultZ.Msg}");
                        }
                        else
                        {
                            setAxes.Add($"Z轴整体移动={z}");
                            ButtonL_Get_Click(sender,e);
                        }
                    }
                  
                }
                else
                {
                    for (int i = 1; i <= 8; i++)
                    {
                        var checkbox = FindName($"CheckBoxLZ{i}") as CheckBox;
                        var textbox = FindName($"TextBoxLZ{i}") as TextBox;

                        if (checkbox != null && checkbox.IsChecked == true && textbox != null && !string.IsNullOrWhiteSpace(textbox.Text))
                        {
                            if (LiquidDevice.ZAxisCan != null && LiquidDevice.ZAxisCan.Length >= i)
                            {
                                if (float.TryParse(textbox.Text, out float z))
                                {
                                    // 为单个Z轴创建电机ID集合
                                    HashSet<int> tipIndexList = new HashSet<int>();
                                    tipIndexList.Add(LiquidDevice.ZAxisCan[i - 1].MotorId);

                                    MethodResult<bool> resultZ = LiquidDevice.ZAxis(tipIndexList, z, 20);
                                    if (!resultZ.IsSuccessful)
                                    {
                                        AddLog($"设置Z{i}轴失败：{resultZ.Msg}");
                                    }
                                    else
                                    {
                                        setAxes.Add($"Z{i}轴={z}");
                                    }
                                }
                                else
                                {
                                    AddLog($"Z{i}轴输入格式错误，请输入有效的数字");
                                }
                            }
                            else
                            {
                                AddLog($"Z{i}轴：ZAxisCan数组为空或索引超出范围");
                            }
                        }
                    }

                }
                // 设置Z轴1-8

                // 设置G轴1-8
                for (int i = 1; i <= 8; i++)
                {
                    var checkbox = FindName($"CheckBoxLG{i}") as CheckBox;
                    var textbox = FindName($"TextBoxLG{i}") as TextBox;

                    if (checkbox != null && checkbox.IsChecked == true && textbox != null && !string.IsNullOrWhiteSpace(textbox.Text))
                    {
                        if (LiquidDevice.GAxisCan != null && LiquidDevice.GAxisCan.Length >= i)
                        {
                            if (float.TryParse(textbox.Text, out float g))
                            {
                                // 为单个G轴创建电机ID集合
                                HashSet<int> tipIndexList = new HashSet<int>();
                                tipIndexList.Add(LiquidDevice.GAxisCan[i - 1].MotorId);

                                MethodResult<bool> resultG = LiquidDevice.GAxis(tipIndexList, g, 20);
                                if (!resultG.IsSuccessful)
                                {
                                    AddLog($"设置G{i}轴失败：{resultG.Msg}");
                                }
                                else
                                {
                                    setAxes.Add($"G{i}轴={g}");
                                }
                            }
                            else
                            {
                                AddLog($"G{i}轴输入格式错误，请输入有效的数字");
                            }
                        }
                        else
                        {
                            AddLog($"G{i}轴：GAxisCan数组为空或索引超出范围");
                        }
                    }
                }

                // 记录设置结果
                if (setAxes.Count > 0)
                {
                    AddLog($"已成功设置：{string.Join("、", setAxes)}");
                }
                else
                {
                    AddLog("没有设置任何轴（请确保勾选复选框并输入有效数值）");
                }
            }
            catch (Exception ex)
            {
                AddLog($"设置位置时发生异常：{ex.Message}");
            }
        }
        /// <summary>
        /// 按钮长度释放吸头点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonL_DropTip_Click(object sender, RoutedEventArgs e)
        {
            AddLog("移液机械臂：脱枪头");
            MethodResult<bool> result = LiquidDevice?.DropTipExecute();
            if (result.IsSuccessful)
            {
                AddLog("脱枪头完成");
            }
            else
            {
                AddLog(result.Msg);
            }
        }
        // ========== 旋涂仪1 ==========
        /// <summary>
        /// 按钮设备参数1初始化点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_xty1Init_Click(object sender, RoutedEventArgs e)
        {
            AddLog("旋涂仪1：初始化");
            if (SpinCoaterDevice == null)
            {
                AddLog("错误：SpinCoaterDevice 未初始化");
                return;
            }

            MethodResult<bool> result = SpinCoaterDevice.SpinCoaterInit(1);
            if (!result.IsSuccessful)
            {
                AddLog($"旋涂仪1初始化失败：{result.Msg}");
            }
            else
            {
                AddLog("旋涂仪1初始化成功");
            }
        }

        /// <summary>
        /// 按钮设备参数1启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_xty1Start_Click(object sender, RoutedEventArgs e)
        {
            AddLog("旋涂仪1：开始");

            if (SpinCoaterDevice == null)
            {
                AddLog("错误：SpinCoaterDevice 未初始化");
                return;
            }

            try
            {
                // 获取参数
                string time1 = TextBox_xty1Time1.Text;
                string time2 = TextBox_xty1Time2.Text;
                string time3 = TextBox_xty1Time3.Text;
                string time4 = TextBox_xty1Time4.Text;
                string speed1 = TextBox_xty1Speed1.Text;
                string speed2 = TextBox_xty1Speed2.Text;
                string speed3 = TextBox_xty1Speed3.Text;
                string speed4 = TextBox_xty1Speed4.Text;
                string acc1 = TextBox_xty1Acc1.Text;
                string acc2 = TextBox_xty1Acc2.Text;
                string acc3 = TextBox_xty1Acc3.Text;
                string acc4 = TextBox_xty1Acc4.Text;

                // 解析速度参数
                int?[] speeds = new int?[4];
                if (int.TryParse(speed1, out int s1)) speeds[0] = s1;
                if (int.TryParse(speed2, out int s2)) speeds[1] = s2;
                if (int.TryParse(speed3, out int s3)) speeds[2] = s3;
                if (int.TryParse(speed4, out int s4)) speeds[3] = s4;

                // 解析时间参数
                int?[] times = new int?[4];
                if (int.TryParse(time1, out int t1)) times[0] = t1;
                if (int.TryParse(time2, out int t2)) times[1] = t2;
                if (int.TryParse(time3, out int t3)) times[2] = t3;
                if (int.TryParse(time4, out int t4)) times[3] = t4;

                // 解析加速度参数
                int?[] accs = new int?[4];
                if (int.TryParse(acc1, out int a1)) accs[0] = a1;
                if (int.TryParse(acc2, out int a2)) accs[1] = a2;
                if (int.TryParse(acc3, out int a3)) accs[2] = a3;
                if (int.TryParse(acc4, out int a4)) accs[3] = a4;

                // 检查是否所有参数都已设置
                bool hasValidParameters = false;
                for (int i = 0; i < 4; i++)
                {
                    if (times[i].HasValue && speeds[i].HasValue && accs[i].HasValue)
                    {
                        hasValidParameters = true;
                        break;
                    }
                }

                if (!hasValidParameters)
                {
                    AddLog("警告：没有设置有效的旋涂参数（请确保时间、速度、加速度都输入了有效数值）");
                    return;
                }

                // 显示参数信息
                for (int i = 0; i < 4; i++)
                {
                    if (times[i].HasValue && speeds[i].HasValue && accs[i].HasValue)
                    {
                        AddLog($"阶段{i + 1}：时间={times[i]}, 速度={speeds[i]}, 加速度={accs[i]}");
                    }
                }

                MethodResult<bool> result = SpinCoaterDevice.SpinCoaterStart(speeds, times, accs, 1);
                if (!result.IsSuccessful)
                {
                    AddLog($"旋涂仪1启动失败：{result.Msg}");
                }
                else
                {
                    AddLog("旋涂仪1启动成功");
                }
            }
            catch (Exception ex)
            {
                AddLog($"旋涂仪1启动时发生异常：{ex.Message}");
            }
        }

        // ========== 旋涂仪2 ==========
        /// <summary>
        /// 按钮设备参数2初始化点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_xty2Init_Click(object sender, RoutedEventArgs e)
        {
            AddLog("旋涂仪2：初始化");
            if (SpinCoaterDevice == null)
            {
                AddLog("错误：SpinCoaterDevice 未初始化");
                return;
            }

            MethodResult<bool> result = SpinCoaterDevice.SpinCoaterInit(2);
            if (!result.IsSuccessful)
            {
                AddLog($"旋涂仪2初始化失败：{result.Msg}");
            }
            else
            {
                AddLog("旋涂仪2初始化成功");
            }
        }

        /// <summary>
        /// 按钮设备参数2启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_xty2Start_Click(object sender, RoutedEventArgs e)
        {
            AddLog("旋涂仪2：开始");

            if (SpinCoaterDevice == null)
            {
                AddLog("错误：SpinCoaterDevice 未初始化");
                return;
            }

            try
            {
                // 获取参数
                string time1 = TextBox_xty2Time1.Text;
                string time2 = TextBox_xty2Time2.Text;
                string time3 = TextBox_xty2Time3.Text;
                string time4 = TextBox_xty2Time4.Text;
                string speed1 = TextBox_xty2Speed1.Text;
                string speed2 = TextBox_xty2Speed2.Text;
                string speed3 = TextBox_xty2Speed3.Text;
                string speed4 = TextBox_xty2Speed4.Text;
                string acc1 = TextBox_xty2Acc1.Text;
                string acc2 = TextBox_xty2Acc2.Text;
                string acc3 = TextBox_xty2Acc3.Text;
                string acc4 = TextBox_xty2Acc4.Text;

                // 解析速度参数
                int?[] speeds = new int?[4];
                if (int.TryParse(speed1, out int s1)) speeds[0] = s1;
                if (int.TryParse(speed2, out int s2)) speeds[1] = s2;
                if (int.TryParse(speed3, out int s3)) speeds[2] = s3;
                if (int.TryParse(speed4, out int s4)) speeds[3] = s4;

                // 解析时间参数
                int?[] times = new int?[4];
                if (int.TryParse(time1, out int t1)) times[0] = t1;
                if (int.TryParse(time2, out int t2)) times[1] = t2;
                if (int.TryParse(time3, out int t3)) times[2] = t3;
                if (int.TryParse(time4, out int t4)) times[3] = t4;

                // 解析加速度参数
                int?[] accs = new int?[4];
                if (int.TryParse(acc1, out int a1)) accs[0] = a1;
                if (int.TryParse(acc2, out int a2)) accs[1] = a2;
                if (int.TryParse(acc3, out int a3)) accs[2] = a3;
                if (int.TryParse(acc4, out int a4)) accs[3] = a4;

                // 检查是否所有参数都已设置
                bool hasValidParameters = false;
                for (int i = 0; i < 4; i++)
                {
                    if (times[i].HasValue && speeds[i].HasValue && accs[i].HasValue)
                    {
                        hasValidParameters = true;
                        break;
                    }
                }

                if (!hasValidParameters)
                {
                    AddLog("警告：没有设置有效的旋涂参数（请确保时间、速度、加速度都输入了有效数值）");
                    return;
                }

                // 显示参数信息
                for (int i = 0; i < 4; i++)
                {
                    if (times[i].HasValue && speeds[i].HasValue && accs[i].HasValue)
                    {
                        AddLog($"阶段{i + 1}：时间={times[i]}, 速度={speeds[i]}, 加速度={accs[i]}");
                    }
                }

                MethodResult<bool> result = SpinCoaterDevice.SpinCoaterStart(speeds, times, accs, 2);
                if (!result.IsSuccessful)
                {
                    AddLog($"旋涂仪2启动失败：{result.Msg}");
                }
                else
                {
                    AddLog("旋涂仪2启动成功");
                }
            }
            catch (Exception ex)
            {
                AddLog($"旋涂仪2启动时发生异常：{ex.Message}");
            }
        }

        // ========== 封膜仪 ==========
        /// <summary>
        /// 按钮设备参数启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_fmyStart_Click(object sender, RoutedEventArgs e)
        {
            AddLog("封膜仪：开始操作");

            if (SealingFilmDevice == null)
            {
                AddLog("错误：SealingFilmDevice 未初始化");
                return;
            }

            try
            {
                string time = TextBox_fmyTime.Text;
                string temperature = TextBox_fmyTemperature.Text;

                // 验证时间输入
                if (string.IsNullOrWhiteSpace(time))
                {
                    AddLog("错误：请输入时间参数");
                    return;
                }

                // 验证温度输入
                if (string.IsNullOrWhiteSpace(temperature))
                {
                    AddLog("错误：请输入温度参数");
                    return;
                }

                // 解析时间参数
                if (!int.TryParse(time, out int timeValue))
                {
                    AddLog("错误：时间参数格式不正确，请输入有效的整数");
                    return;
                }

                // 解析温度参数
                if (!int.TryParse(temperature, out int temperatureValue))
                {
                    AddLog("错误：温度参数格式不正确，请输入有效的整数");
                    return;
                }

                // 验证参数范围（可根据实际设备要求调整）
                if (timeValue <= 0)
                {
                    AddLog("错误：时间必须大于0");
                    return;
                }

                if (temperatureValue < 0 || temperatureValue > 200) // 示例范围，根据实际情况调整
                {
                    AddLog("错误：温度超出有效范围（0-200）");
                    return;
                }

                AddLog($"封膜仪：设置参数 - 时间={timeValue}秒，温度={temperatureValue}℃");

                // 设置封膜参数
                MethodResult<bool> settingResult = SealingFilmDevice.SealingFilmSetting(timeValue, temperatureValue);
                if (!settingResult.IsSuccessful)
                {
                    AddLog($"封膜仪设置参数失败：{settingResult.Msg}");
                    return;
                }

                AddLog("封膜仪参数设置成功");

                // 开始封膜操作
                MethodResult<bool> startResult = SealingFilmDevice.SealingFilmStart();
                if (!startResult.IsSuccessful)
                {
                    AddLog($"封膜仪启动失败：{startResult.Msg}");
                    return;
                }

                AddLog($"封膜仪启动成功：时间={timeValue}秒，温度={temperatureValue}℃");
            }
            catch (FormatException)
            {
                AddLog("错误：参数格式不正确，请输入有效的数字");
            }
            catch (OverflowException)
            {
                AddLog("错误：参数值超出范围");
            }
            catch (Exception ex)
            {
                AddLog($"封膜仪操作时发生异常：{ex.Message}");
            }
        }

        // ========== 气吹 ==========
        /// <summary>
        /// 按钮质量控制1启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private async void Button_qc1Start_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹1：开始操作");

            if (AirBlowingDevice == null)
            {
                AddLog("错误：AirBlowingDevice 未初始化");
                return;
            }

            try
            {
                string time = TextBox_qc1Time.Text;

                // 验证时间输入
                if (string.IsNullOrWhiteSpace(time))
                {
                    AddLog("错误：请输入时间参数");
                    return;
                }

                // 解析时间参数
                if (!int.TryParse(time, out int timeValue))
                {
                    AddLog("错误：时间参数格式不正确，请输入有效的整数");
                    return;
                }

                // 验证时间范围
                if (timeValue <= 0)
                {
                    AddLog("错误：时间必须大于0");
                    return;
                }

                if (timeValue > 3600) // 示例限制：最大1小时，根据实际情况调整
                {
                    AddLog("错误：时间过长（最大3600秒）");
                    return;
                }

                AddLog($"气吹1：开始操作 - 时间={timeValue}秒");

                // 异步执行气吹操作
                Task<MethodResult<bool>> airBlowingTask = AirBlowingDevice.AirBlowing(1, timeValue);

                // 可以添加等待提示
                AddLog("气吹1操作执行中...");

                // 异步等待任务完成
                MethodResult<bool> result = await airBlowingTask;

                if (!result.IsSuccessful)
                {
                    AddLog($"气吹1操作失败：{result.Msg}");
                }
                else
                {
                    AddLog($"气吹1操作成功完成，运行时间={timeValue}秒");
                }
            }
            catch (FormatException)
            {
                AddLog("错误：时间参数格式不正确，请输入有效的整数");
            }
            catch (OverflowException)
            {
                AddLog("错误：时间值超出范围");
            }
            catch (Exception ex)
            {
                AddLog($"气吹1操作时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮质量控制1停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private async void Button_qc1Stop_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹1：停止操作");

            if (AirBlowingDevice == null)
            {
                AddLog("错误：AirBlowingDevice 未初始化");
                return;
            }

            try
            {
                MethodResult<bool> stopResult = AirBlowingDevice.Switch(false, 1);
                if (!stopResult.IsSuccessful)
                {
                    AddLog($"气吹1停止失败：{stopResult.Msg}");
                }
                else
                {
                    AddLog("气吹1停止成功");
                }
            }
            catch (Exception ex)
            {
                AddLog($"气吹1停止时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮质量控制2启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private async void Button_qc2Start_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹2：开始操作");

            if (AirBlowingDevice == null)
            {
                AddLog("错误：AirBlowingDevice 未初始化");
                return;
            }

            try
            {
                string time = TextBox_qc2Time.Text;

                // 验证时间输入
                if (string.IsNullOrWhiteSpace(time))
                {
                    AddLog("错误：请输入时间参数");
                    return;
                }

                // 解析时间参数
                if (!int.TryParse(time, out int timeValue))
                {
                    AddLog("错误：时间参数格式不正确，请输入有效的整数");
                    return;
                }

                // 验证时间范围
                if (timeValue <= 0)
                {
                    AddLog("错误：时间必须大于0");
                    return;
                }

                if (timeValue > 3600)
                {
                    AddLog("错误：时间过长（最大3600秒）");
                    return;
                }

                AddLog($"气吹2：开始操作 - 时间={timeValue}秒");

                // 异步执行气吹操作
                Task<MethodResult<bool>> airBlowingTask = AirBlowingDevice.AirBlowing(2, timeValue);

                AddLog("气吹2操作执行中...");

                MethodResult<bool> result = await airBlowingTask;

                if (!result.IsSuccessful)
                {
                    AddLog($"气吹2操作失败：{result.Msg}");
                }
                else
                {
                    AddLog($"气吹2操作成功完成，运行时间={timeValue}秒");
                }
            }
            catch (FormatException)
            {
                AddLog("错误：时间参数格式不正确，请输入有效的整数");
            }
            catch (OverflowException)
            {
                AddLog("错误：时间值超出范围");
            }
            catch (Exception ex)
            {
                AddLog($"气吹2操作时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮质量控制2停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private async void Button_qc2Stop_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹2：停止操作");

            if (AirBlowingDevice == null)
            {
                AddLog("错误：AirBlowingDevice 未初始化");
                return;
            }

            try
            {
                MethodResult<bool> stopResult = AirBlowingDevice.Switch(false, 2);
                if (!stopResult.IsSuccessful)
                {
                    AddLog($"气吹2停止失败：{stopResult.Msg}");
                }
                else
                {
                    AddLog("气吹2停止成功");
                }
            }
            catch (Exception ex)
            {
                AddLog($"气吹2停止时发生异常：{ex.Message}");
            }
        }
        // ========== 闪蒸 ==========
        /// <summary>
        /// 按钮大小1启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private async void Button_sz1Start_Click(object sender, RoutedEventArgs e)
        {
            AddLog("闪蒸1：开始操作");

            if (VacuumFlashDevice == null)
            {
                AddLog("错误：VacuumFlashDevice 未初始化");
                return;
            }

            try
            {
                string time = TextBox_sz1Time.Text;
                string pressure = TextBox_sz1Pressure.Text;

                // 验证时间输入
                if (string.IsNullOrWhiteSpace(time))
                {
                    AddLog("错误：请输入时间参数");
                    return;
                }

                // 验证压力输入
                if (string.IsNullOrWhiteSpace(pressure))
                {
                    AddLog("错误：请输入压力参数");
                    return;
                }

                // 解析时间参数
                if (!int.TryParse(time, out int timeValue))
                {
                    AddLog("错误：时间参数格式不正确，请输入有效的整数");
                    return;
                }

                // 解析压力参数
                if (!int.TryParse(pressure, out int pressureValue))
                {
                    AddLog("错误：压力参数格式不正确，请输入有效的整数");
                    return;
                }

                // 验证时间范围
                if (timeValue <= 0)
                {
                    AddLog("错误：时间必须大于0");
                    return;
                }

                if (timeValue > 600) // 示例：最大10分钟，根据实际情况调整
                {
                    AddLog("错误：时间过长（最大600秒）");
                    return;
                }

                // 验证压力范围
                if (pressureValue < 0)
                {
                    AddLog("错误：压力不能为负数");
                    return;
                }

                if (pressureValue > 1000) // 示例：最大1000单位，根据实际情况调整
                {
                    AddLog("错误：压力值过大（最大1000）");
                    return;
                }

                AddLog($"闪蒸1：开始操作 - 时间={timeValue}秒，压力={pressureValue}");

                // 异步执行闪蒸操作
                AddLog("闪蒸1操作执行中...");

                Task<MethodResult<bool>> vacuumFlashTask = VacuumFlashDevice.VacuumFlashExecute(1, timeValue, pressureValue);

                // 异步等待任务完成
                MethodResult<bool> result = await vacuumFlashTask;

                if (!result.IsSuccessful)
                {
                    AddLog($"闪蒸1操作失败：{result.Msg}");
                }
                else
                {
                    AddLog($"闪蒸1操作成功完成 - 时间={timeValue}秒，压力={pressureValue}");
                }
            }
            catch (FormatException)
            {
                AddLog("错误：参数格式不正确，请输入有效的数字");
            }
            catch (OverflowException)
            {
                AddLog("错误：参数值超出范围");
            }
            catch (Exception ex)
            {
                AddLog($"闪蒸1操作时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮大小2启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private async void Button_sz2Start_Click(object sender, RoutedEventArgs e)
        {
            AddLog("闪蒸2：开始操作");

            if (VacuumFlashDevice == null)
            {
                AddLog("错误：VacuumFlashDevice 未初始化");
                return;
            }

            try
            {
                string time = TextBox_sz2Time.Text;
                string pressure = TextBox_sz2Pressure.Text;

                // 验证时间输入
                if (string.IsNullOrWhiteSpace(time))
                {
                    AddLog("错误：请输入时间参数");
                    return;
                }

                // 验证压力输入
                if (string.IsNullOrWhiteSpace(pressure))
                {
                    AddLog("错误：请输入压力参数");
                    return;
                }

                // 解析时间参数
                if (!int.TryParse(time, out int timeValue))
                {
                    AddLog("错误：时间参数格式不正确，请输入有效的整数");
                    return;
                }

                // 解析压力参数
                if (!int.TryParse(pressure, out int pressureValue))
                {
                    AddLog("错误：压力参数格式不正确，请输入有效的整数");
                    return;
                }

                // 验证时间范围
                if (timeValue <= 0)
                {
                    AddLog("错误：时间必须大于0");
                    return;
                }

                if (timeValue > 600)
                {
                    AddLog("错误：时间过长（最大600秒）");
                    return;
                }

                // 验证压力范围
                if (pressureValue < 0)
                {
                    AddLog("错误：压力不能为负数");
                    return;
                }

                if (pressureValue > 1000)
                {
                    AddLog("错误：压力值过大（最大1000）");
                    return;
                }

                AddLog($"闪蒸2：开始操作 - 时间={timeValue}秒，压力={pressureValue}");

                // 异步执行闪蒸操作
                AddLog("闪蒸2操作执行中...");

                Task<MethodResult<bool>> vacuumFlashTask = VacuumFlashDevice.VacuumFlashExecute(2, timeValue, pressureValue);

                // 异步等待任务完成
                MethodResult<bool> result = await vacuumFlashTask;

                if (!result.IsSuccessful)
                {
                    AddLog($"闪蒸2操作失败：{result.Msg}");
                }
                else
                {
                    AddLog($"闪蒸2操作成功完成 - 时间={timeValue}秒，压力={pressureValue}");
                }
            }
            catch (FormatException)
            {
                AddLog("错误：参数格式不正确，请输入有效的数字");
            }
            catch (OverflowException)
            {
                AddLog("错误：参数值超出范围");
            }
            catch (Exception ex)
            {
                AddLog($"闪蒸2操作时发生异常：{ex.Message}");
            }
        }

        // ========== 气吹电缸1 ==========
        /// <summary>
        /// 按钮数据表1移动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_dg1Move_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹电缸1：移动");

            if (AirBlowingMotorController == null || AirBlowingMotorController.Length == 0)
            {
                AddLog("错误：AirBlowingMotorController 未初始化或为空");
                return;
            }

            try
            {
                string position = TextBox_dg1Position.Text;

                // 验证位置输入
                if (string.IsNullOrWhiteSpace(position))
                {
                    AddLog("错误：请输入位置参数");
                    return;
                }

                // 解析位置参数
                if (!float.TryParse(position, out float positionValue))
                {
                    AddLog("错误：位置参数格式不正确，请输入有效的数字");
                    return;
                }

                // 验证位置范围（根据实际设备调整）
                if (positionValue < 0)
                {
                    AddLog("错误：位置不能为负数");
                    return;
                }

                if (positionValue > 1000) // 示例：最大1000单位
                {
                    AddLog("错误：位置值过大（最大1000）");
                    return;
                }

                AddLog($"气吹电缸1：移动到位置={positionValue}，速度=20");

                MethodResult<bool> result = AirBlowingMotorController[0].MoveMotor(positionValue, 20);

                if (!result.IsSuccessful)
                {
                    AddLog($"气吹电缸1移动失败：{result.Msg}");
                }
                else
                {
                    AddLog($"气吹电缸1移动成功到位置={positionValue}");
                }
            }
            catch (FormatException)
            {
                AddLog("错误：位置参数格式不正确，请输入有效的数字");
            }
            catch (OverflowException)
            {
                AddLog("错误：位置值超出范围");
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：AirBlowingMotorController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"气吹电缸1移动时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮数据表1获取点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_dg1Get_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹电缸1：查询位置");

            if (AirBlowingMotorController == null || AirBlowingMotorController.Length == 0)
            {
                AddLog("错误：AirBlowingMotorController 未初始化或为空");
                return;
            }

            try
            {
                MethodResult<float> result = AirBlowingMotorController[0].GetMotorPosition();

                if (!result.IsSuccessful)
                {
                    AddLog($"气吹电缸1查询位置失败：{result.Msg}");
                }
                else
                {
                    TextBox_dg1Position.Text = result.Data.ToString();
                    AddLog($"气吹电缸1当前位置：{result.Data}");
                }
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：AirBlowingMotorController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"气吹电缸1查询位置时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮数据表1重置点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_dg1Reset_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹电缸1：回零");

            if (AirBlowingMotorController == null || AirBlowingMotorController.Length == 0)
            {
                AddLog("错误：AirBlowingMotorController 未初始化或为空");
                return;
            }

            try
            {
                MethodResult<bool> result = AirBlowingMotorController[0].ReturnZero();

                if (!result.IsSuccessful)
                {
                    AddLog($"气吹电缸1回零失败：{result.Msg}");
                }
                else
                {
                    AddLog("气吹电缸1回零成功");

                    // 回零后可以查询当前位置
                    Button_dg1Get_Click(sender, e);
                }
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：AirBlowingMotorController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"气吹电缸1回零时发生异常：{ex.Message}");
            }
        }

        // ========== 气吹电缸2 ==========
        /// <summary>
        /// 按钮数据表2移动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_dg2Move_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹电缸2：移动");

            if (AirBlowingMotorController == null || AirBlowingMotorController.Length < 2)
            {
                AddLog("错误：AirBlowingMotorController 未初始化或长度不足");
                return;
            }

            try
            {
                string position = TextBox_dg2Position.Text;

                // 验证位置输入
                if (string.IsNullOrWhiteSpace(position))
                {
                    AddLog("错误：请输入位置参数");
                    return;
                }

                // 解析位置参数
                if (!float.TryParse(position, out float positionValue))
                {
                    AddLog("错误：位置参数格式不正确，请输入有效的数字");
                    return;
                }

                // 验证位置范围（根据实际设备调整）
                if (positionValue < 0)
                {
                    AddLog("错误：位置不能为负数");
                    return;
                }

                if (positionValue > 1000) // 示例：最大1000单位
                {
                    AddLog("错误：位置值过大（最大1000）");
                    return;
                }

                AddLog($"气吹电缸2：移动到位置={positionValue}，速度=20");

                MethodResult<bool> result = AirBlowingMotorController[1].MoveMotor(positionValue, 20);

                if (!result.IsSuccessful)
                {
                    AddLog($"气吹电缸2移动失败：{result.Msg}");
                }
                else
                {
                    AddLog($"气吹电缸2移动成功到位置={positionValue}");
                }
            }
            catch (FormatException)
            {
                AddLog("错误：位置参数格式不正确，请输入有效的数字");
            }
            catch (OverflowException)
            {
                AddLog("错误：位置值超出范围");
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：AirBlowingMotorController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"气吹电缸2移动时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮数据表2获取点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_dg2Get_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹电缸2：查询位置");

            if (AirBlowingMotorController == null || AirBlowingMotorController.Length < 2)
            {
                AddLog("错误：AirBlowingMotorController 未初始化或长度不足");
                return;
            }

            try
            {
                MethodResult<float> result = AirBlowingMotorController[1].GetMotorPosition();

                if (!result.IsSuccessful)
                {
                    AddLog($"气吹电缸2查询位置失败：{result.Msg}");
                }
                else
                {
                    TextBox_dg2Position.Text = result.Data.ToString();
                    AddLog($"气吹电缸2当前位置：{result.Data}");
                }
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：AirBlowingMotorController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"气吹电缸2查询位置时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮数据表2重置点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_dg2Reset_Click(object sender, RoutedEventArgs e)
        {
            AddLog("气吹电缸2：回零");

            if (AirBlowingMotorController == null || AirBlowingMotorController.Length < 2)
            {
                AddLog("错误：AirBlowingMotorController 未初始化或长度不足");
                return;
            }

            try
            {
                MethodResult<bool> result = AirBlowingMotorController[1].ReturnZero();

                if (!result.IsSuccessful)
                {
                    AddLog($"气吹电缸2回零失败：{result.Msg}");
                }
                else
                {
                    AddLog("气吹电缸2回零成功");

                    // 回零后可以查询当前位置
                    Button_dg2Get_Click(sender, e);
                }
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：AirBlowingMotorController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"气吹电缸2回零时发生异常：{ex.Message}");
            }
        }

        // ========== 振荡器 ==========
        /// <summary>
        /// 按钮设备参数启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zdqStart_Click(object sender, RoutedEventArgs e)
        {
            AddLog("振荡器：开始震荡");

            if (OscillationController == null || OscillationController.Length == 0)
            {
                AddLog("错误：OscillationController 未初始化或为空");
                return;
            }

            try
            {
                string hz = TextBox_zdqHZ.Text;

                // 验证频率输入
                if (string.IsNullOrWhiteSpace(hz))
                {
                    AddLog("错误：请输入频率参数");
                    return;
                }

                // 解析频率参数
                if (!float.TryParse(hz, out float hzValue))
                {
                    AddLog("错误：频率参数格式不正确，请输入有效的数字");
                    return;
                }

                // 验证频率范围
                if (hzValue <= 0)
                {
                    AddLog("错误：频率必须大于0");
                    return;
                }

                if (hzValue > 1000) // 示例：最大1000Hz，根据实际情况调整
                {
                    AddLog("错误：频率值过大（最大1000Hz）");
                    return;
                }

                AddLog($"振荡器：开始震荡 - 频率={hzValue}Hz");

                MethodResult<bool> result = OscillationController[0].Open(hzValue);

                if (!result.IsSuccessful)
                {
                    AddLog($"振荡器启动失败：{result.Msg}");
                }
                else
                {
                    AddLog($"振荡器启动成功，频率={hzValue}Hz");
                }
            }
            catch (FormatException)
            {
                AddLog("错误：频率参数格式不正确，请输入有效的数字");
            }
            catch (OverflowException)
            {
                AddLog("错误：频率值超出范围");
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：OscillationController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"振荡器启动时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮设备参数停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zdqStop_Click(object sender, RoutedEventArgs e)
        {
            AddLog("振荡器：停止震荡");

            if (OscillationController == null || OscillationController.Length == 0)
            {
                AddLog("错误：OscillationController 未初始化或为空");
                return;
            }

            try
            {
                MethodResult<bool> result = OscillationController[0].Stop();

                if (!result.IsSuccessful)
                {
                    AddLog($"振荡器停止失败：{result.Msg}");
                }
                else
                {
                    AddLog("振荡器停止成功");
                }
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：OscillationController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"振荡器停止时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮设备参数启动加热点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zdqStartHeat_Click(object sender, RoutedEventArgs e)
        {
            AddLog("振荡器：开始加热");

            if (OscillationController == null || OscillationController.Length == 0)
            {
                AddLog("错误：OscillationController 未初始化或为空");
                return;
            }

            try
            {
                string temperature = TextBox_zdqTemperature.Text;

                // 验证温度输入
                if (string.IsNullOrWhiteSpace(temperature))
                {
                    AddLog("错误：请输入温度参数");
                    return;
                }

                // 解析温度参数
                if (!float.TryParse(temperature, out float temperatureValue))
                {
                    AddLog("错误：温度参数格式不正确，请输入有效的数字");
                    return;
                }

                // 验证温度范围
                if (temperatureValue < 0)
                {
                    AddLog("错误：温度不能低于0℃");
                    return;
                }

                if (temperatureValue > 100) // 示例：最大100℃，根据实际情况调整
                {
                    AddLog("错误：温度值过高（最大100℃）");
                    return;
                }

                AddLog($"振荡器：开始加热 - 温度={temperatureValue}℃");

                MethodResult<bool> result = OscillationController[0].StartHeat(temperatureValue);

                if (!result.IsSuccessful)
                {
                    AddLog($"振荡器加热启动失败：{result.Msg}");
                }
                else
                {
                    AddLog($"振荡器加热启动成功，目标温度={temperatureValue}℃");
                }
            }
            catch (FormatException)
            {
                AddLog("错误：温度参数格式不正确，请输入有效的数字");
            }
            catch (OverflowException)
            {
                AddLog("错误：温度值超出范围");
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：OscillationController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"振荡器加热启动时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 按钮设备参数停止加热点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zdqStopHeat_Click(object sender, RoutedEventArgs e)
        {
            AddLog("振荡器：停止加热");

            if (OscillationController == null || OscillationController.Length == 0)
            {
                AddLog("错误：OscillationController 未初始化或为空");
                return;
            }

            try
            {
                MethodResult<bool> result = OscillationController[0].StopHeat();

                if (!result.IsSuccessful)
                {
                    AddLog($"振荡器加热停止失败：{result.Msg}");
                }
                else
                {
                    AddLog("振荡器加热停止成功");
                }
            }
            catch (IndexOutOfRangeException)
            {
                AddLog("错误：OscillationController数组索引越界");
            }
            catch (Exception ex)
            {
                AddLog($"振荡器加热停止时发生异常：{ex.Message}");
            }
        }
        // ========== 拍摄灯1 ==========
        /// <summary>
        /// 按钮像素位深1启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_psd1Start_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = CamerLightDevice.Switch(true, 1);
            if (result.IsSuccessful)
            {
                AddLog("拍摄灯1：开始");
            }
            else
            {
                AddLog("拍摄灯1：打开失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮像素位深1停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_psd1Stop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = CamerLightDevice.Switch(false, 1);
            if (result.IsSuccessful)
            {
                AddLog("拍摄灯1：关闭");
            }
            else
            {
                AddLog("拍摄灯1：关闭失败" + result.Msg);
            }
        }

        // ========== 拍摄灯2 ==========
        /// <summary>
        /// 按钮像素位深2启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_psd2Start_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = CamerLightDevice.Switch(true, 2);
            if (result.IsSuccessful)
            {
                AddLog("拍摄灯2：开始");
            }
            else
            {
                AddLog("拍摄灯2：打开失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮像素位深2停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_psd2Stop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = CamerLightDevice.Switch(false, 2);
            if (result.IsSuccessful)
            {
                AddLog("拍摄灯2：关闭");
            }
            else
            {
                AddLog("拍摄灯2：关闭失败" + result.Msg);
            }
        }

        // ========== 真空泵1 ==========
        /// <summary>
        /// 按钮设备参数1启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zkb1Start_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = VacuumPumpDevice.SpinVacuumPumpSwitch(true, 1);
            if (result.IsSuccessful)
            {
                AddLog("真空泵1：开始");
            }
            else
            {
                AddLog("真空泵1：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮设备参数1停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zkb1Stop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = VacuumPumpDevice.SpinVacuumPumpSwitch(false, 1);
            if (result.IsSuccessful)
            {
                AddLog("真空泵1：关闭");
            }
            else
            {
                AddLog("真空泵1：关闭失败" + result.Msg);
            }
        }

        // ========== 真空泵2 ==========
        /// <summary>
        /// 按钮设备参数2启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zkb2Start_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = VacuumPumpDevice.SpinVacuumPumpSwitch(true, 2);
            if (result.IsSuccessful)
            {
                AddLog("真空泵2：开始");
            }
            else
            {
                AddLog("真空泵2：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮设备参数2停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zkb2Stop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = VacuumPumpDevice.SpinVacuumPumpSwitch(false, 2);
            if (result.IsSuccessful)
            {
                AddLog("真空泵2：关闭");
            }
            else
            {
                AddLog("真空泵2：关闭失败" + result.Msg);
            }
        }

        // ========== 氛真空泵 ==========
        /// <summary>
        /// 按钮设备参数3启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zkb3Start_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = VacuumPumpDevice.AtmoVacuumPumpSwitch(true);
            if (result.IsSuccessful)
            {
                AddLog("氛真空泵：开始");
            }
            else
            {
                AddLog("氛真空泵：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮设备参数3停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_zkb3Stop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = VacuumPumpDevice.AtmoVacuumPumpSwitch(false);
            if (result.IsSuccessful)
            {
                AddLog("氛真空泵：关闭");
            }
            else
            {
                AddLog("氛真空泵：关闭失败" + result.Msg);
            }
        }

        // ========== 脱枪头 ==========
        /// <summary>
        /// 按钮设备参数启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_tqtStart_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = LiquidDevice.SwitchElectromagnet(true);
            if (result.IsSuccessful)
            {
                AddLog("脱枪头：开始");
            }
            else
            {
                AddLog("脱枪头：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮设备参数停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_tqtStop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = LiquidDevice.SwitchElectromagnet(false);
            if (result.IsSuccessful)
            {
                AddLog("脱枪头：关闭");
            }
            else
            {
                AddLog("脱枪头：关闭失败" + result.Msg);
            }
        }

        // ========== 侧吹1 ==========
        /// <summary>
        /// 按钮控制1启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_cc1Start_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = SideBlowningDevice.Switch(true, 1);
            if (result.IsSuccessful)
            {
                AddLog("侧吹1：开始");
            }
            else
            {
                AddLog("侧吹1：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮控制1停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_cc1Stop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = SideBlowningDevice.Switch(false, 1);
            if (result.IsSuccessful)
            {
                AddLog("侧吹1：关闭");
            }
            else
            {
                AddLog("侧吹1：关闭失败" + result.Msg);
            }

        }

        // ========== 侧吹2 ==========
        /// <summary>
        /// 按钮控制2启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_cc2Start_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = SideBlowningDevice.Switch(true, 2);
            if (result.IsSuccessful)
            {
                AddLog("侧吹2：开始");
            }
            else
            {
                AddLog("侧吹2：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮控制2停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_cc2Stop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = SideBlowningDevice.Switch(false, 2);
            if (result.IsSuccessful)
            {
                AddLog("侧吹2：关闭");
            }
            else
            {
                AddLog("侧吹2：关闭失败" + result.Msg);
            }
        }

        // ========== 蜂鸣器 ==========
        /// <summary>
        /// 按钮设备参数启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_fmqStart_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = BuzzerDevice.Switch(true);
            if (result.IsSuccessful)
            {
                AddLog("蜂鸣器：开始");
            }
            else
            {
                AddLog("蜂鸣器：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮设备参数停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_fmqStop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = BuzzerDevice.Switch(false);
            if (result.IsSuccessful)
            {
                AddLog("蜂鸣器：关闭");
            }
            else
            {
                AddLog("蜂鸣器：关闭失败" + result.Msg);
            }
        }

        // ========== 呼吸灯 ==========
        /// <summary>
        /// 按钮设备参数启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_hxdStart_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = BreathingLightDevice.Switch(true);
            if (result.IsSuccessful)
            {
                AddLog("呼吸灯：开始");
            }
            else
            {
                AddLog("呼吸灯：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮设备参数停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_hxdStop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = BreathingLightDevice.Switch(false);
            if (result.IsSuccessful)
            {
                AddLog("呼吸灯：关闭");
            }
            else
            {
                AddLog("呼吸灯：关闭失败" + result.Msg);
            }
        }

        // ========== 氛围灯 ==========
        /// <summary>
        /// 按钮设备参数启动点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_fwqStart_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = AmbientLightDevice.Switch(true);
            if (result.IsSuccessful)
            {
                AddLog("氛围灯：开始");
            }
            else
            {
                AddLog("氛围灯：开始失败" + result.Msg);
            }
        }

        /// <summary>
        /// 按钮设备参数停止点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_fwqStop_Click(object sender, RoutedEventArgs e)
        {
            MethodResult<bool> result = AmbientLightDevice.Switch(false);
            if (result.IsSuccessful)
            {
                AddLog("氛围灯：关闭");
            }
            else
            {
                AddLog("氛围灯：关闭失败" + result.Msg);
            }
        }
        /// <summary>
        /// 添加日志
        /// </summary>
        /// <param name="message">消息</param>
        private void AddLog(string message)
        {
            try
            {
                // 添加新日志
                string newLog = $"[{DateTime.Now:HH:mm:ss}] {message}\n";

                // 设置最大行数（例如100行）
                int maxLines = 100;

                // 获取当前所有行
                string[] lines = TextBoxLog.Text.Split('\n');

                // 如果行数即将超过最大值，则移除前面的行
                if (lines.Length >= maxLines)
                {
                    // 计算需要移除的行数（保留最后maxLines-1行）
                    int removeLines = lines.Length - (maxLines - 1);

                    // 构建新的文本（跳过前removeLines行）
                    StringBuilder sb = new StringBuilder();
                    for (int i = removeLines; i < lines.Length - 1; i++) // lines.Length-1 去掉最后一个空行
                    {
                        sb.AppendLine(lines[i]);
                    }

                    TextBoxLog.Text = sb.ToString();
                }

                // 添加新日志
                TextBoxLog.AppendText(newLog);
                TextBoxLog.ScrollToEnd();
            }
            catch (Exception e)
            {
                
            }
   
            //Application.Current.Dispatcher.Invoke(() =>
            //{

            //    // 添加新日志
            //    string newLog = $"[{DateTime.Now:HH:mm:ss}] {message}\n";

            //    // 设置最大行数（例如100行）
            //    int maxLines = 100;

            //    // 获取当前所有行
            //    string[] lines = TextBoxLog.Text.Split('\n');

            //    // 如果行数即将超过最大值，则移除前面的行
            //    if (lines.Length >= maxLines)
            //    {
            //        // 计算需要移除的行数（保留最后maxLines-1行）
            //        int removeLines = lines.Length - (maxLines - 1);

            //        // 构建新的文本（跳过前removeLines行）
            //        StringBuilder sb = new StringBuilder();
            //        for (int i = removeLines; i < lines.Length - 1; i++) // lines.Length-1 去掉最后一个空行
            //        {
            //            sb.AppendLine(lines[i]);
            //        }

            //        TextBoxLog.Text = sb.ToString();
            //    }

            //    // 添加新日志
            //    TextBoxLog.AppendText(newLog);
            //    TextBoxLog.ScrollToEnd();
            //});
        }

        /// <summary>
        /// 检查框纵向长度1响应点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void CheckBoxLY1_OnClick(object sender, RoutedEventArgs e)
        {
            CheckBoxLY2.IsChecked = CheckBoxLY1.IsChecked;
            CheckBoxLY3.IsChecked = CheckBoxLY1.IsChecked;
            CheckBoxLY4.IsChecked = CheckBoxLY1.IsChecked;
            CheckBoxLY5.IsChecked = CheckBoxLY1.IsChecked;
            CheckBoxLY6.IsChecked = CheckBoxLY1.IsChecked;
            CheckBoxLY7.IsChecked = CheckBoxLY1.IsChecked;
            CheckBoxLY8.IsChecked = CheckBoxLY1.IsChecked;
        }
        /// <summary>
        /// 文本框纵向长度1响应丢失焦点
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void TextBoxLY1_OnLostFocus(object sender, RoutedEventArgs e)
        {
            TextBoxLY2.Text = TextBoxLY1.Text;
            TextBoxLY3.Text = TextBoxLY1.Text;
            TextBoxLY4.Text = TextBoxLY1.Text;
            TextBoxLY5.Text = TextBoxLY1.Text;
            TextBoxLY6.Text = TextBoxLY1.Text;
            TextBoxLY7.Text = TextBoxLY1.Text;
            TextBoxLY8.Text = TextBoxLY1.Text;
        }

     
    }
}