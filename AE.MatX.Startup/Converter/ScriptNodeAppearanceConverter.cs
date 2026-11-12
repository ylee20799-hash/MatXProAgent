using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace AE.MatX.Startup.Converter
{
    /// <summary>
    /// Resolves script node colors and icons from the node view model type.
    /// </summary>
    public sealed class ScriptNodeAppearanceConverter : IValueConverter
    {
        private static readonly IReadOnlyDictionary<string, (string Color, string Icon)> Appearances =
            new Dictionary<string, (string, string)>(StringComparer.Ordinal)
            {
                ["IfViewModel"] = ("#7E8792", "If"),
                ["ElseViewModel"] = ("#7E8792", "Else"),
                ["GroupViewModel"] = ("#7E8792", "Group"),
                ["LoopViewModel"] = ("#7E8792", "Loop"),
                ["UserInputViewModel"] = ("#7E8792", "Input"),
                ["SetVariableViewModel"] = ("#7E8792", "SetVariable"),
                ["StartTimerViewModel"] = ("#7E8792", "StartTimer"),
                ["WaitForTimerViewModel"] = ("#7E8792", "WaitTimer"),
                ["WaitViewModel"] = ("#7E8792", "Wait"),
                ["StartApplicationViewModel"] = ("#7E8792", "StartApplication"),
                ["SubroutineViewModel"] = ("#7E8792", "Subroutine"),
                ["SubroutineExecuteViewModel"] = ("#7E8792", "SubroutineExecute"),
                ["TransferViewModel"] = ("#25A18E", "Transfer"),
                ["GRAMoveArmViewModel"] = ("#25A18E", "GripMoveArm"),
                ["GetFingersViewModel"] = ("#25A18E", "GetFingers"),
                ["DropFingersViewModel"] = ("#25A18E", "DropFingers"),
                ["GetTipsViewModel"] = ("#E89B38", "GetTips"),
                ["DropTipsViewModel"] = ("#E89B38", "DropTips"),
                ["AspirateViewModel"] = ("#E89B38", "Aspirate"),
                ["DispenseViewModel"] = ("#E89B38", "Dispense"),
                ["MixViewModel"] = ("#E89B38", "Mix"),
                ["PGAMoveArmViewModel"] = ("#E89B38", "PipetteMove"),
                ["SpinCoatStartViewModel"] = ("#8467C7", "SpinCoatStart"),
                ["AmbientLightViewModel"] = ("#8467C7", "Light"),
                ["CameraViewModel"] = ("#8467C7", "Camera"),
                ["ShakerViewModel"] = ("#8467C7", "Shaker"),
                ["SealingFilmSettingViewModel"] = ("#8467C7", "SealingFilm"),
                ["AirBlowingViewModel"] = ("#8467C7", "AirBlow"),
                ["SideBlowViewModel"] = ("#8467C7", "SideBlow"),
                ["VacuumPumpViewModel"] = ("#8467C7", "VacuumPump"),
                ["VacuumFlashViewModel"] = ("#8467C7", "Vcd"),
                ["HotPlateDeviceViewModel"] = ("#8467C7", "HotPlate")
            };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var viewModelName = value?.GetType().Name;
            if (viewModelName is null || !Appearances.TryGetValue(viewModelName, out var appearance))
            {
                return parameter?.ToString() == "Icon"
                    ? Geometry.Empty
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#527CC6"));
            }

            if (parameter?.ToString() == "Icon")
            {
                return Application.Current?.TryFindResource($"UserIcon{appearance.Icon}") as Geometry ?? Geometry.Empty;
            }

            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(appearance.Color));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            Binding.DoNothing;
    }
}
