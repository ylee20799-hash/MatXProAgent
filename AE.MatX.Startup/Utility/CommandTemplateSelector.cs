using System.Windows;
using WindowBusiness.Enums;
using WindowBusiness.Model;
using System.Windows.Controls;

namespace AE.MatX.Startup.Utility
{
    //public class CommandTemplateSelector : DataTemplateSelector
    //{

    //    #region 模板

    //    public DataTemplate IfTemplate { get; set; }
    //    public DataTemplate ElseTemplate { get; set; }
    //    public DataTemplate MixTemplate { get; set; }
    //    public DataTemplate LoopTemplate { get; set; }
    //    public DataTemplate WaitTemplate { get; set; }
    //    public DataTemplate LightTemplate { get; set; }
    //    public DataTemplate GroupTemplate { get; set; }
    //    public DataTemplate CameraTemplate { get; set; }
    //    public DataTemplate SetVarTemplate { get; set; }
    //    public DataTemplate ShakerTemplate { get; set; }
    //    public DataTemplate GetTipsTemplate { get; set; }
    //    public DataTemplate AirBlowTemplate { get; set; }
    //    public DataTemplate SideBlowTemplate { get; set; }
    //    public DataTemplate SpinCoatTemplate { get; set; }
    //    public DataTemplate DispenseTemplate { get; set; }
    //    public DataTemplate DropTipsTemplate { get; set; }
    //    public DataTemplate AspirateTemplate { get; set; }
    //    public DataTemplate TransferTemplate { get; set; }
    //    public DataTemplate UserInputTemplate { get; set; }
    //    public DataTemplate VacuumPumpTemplate { get; set; }
    //    public DataTemplate GRAMoveArmTemplate { get; set; }
    //    public DataTemplate SubroutineTemplate { get; set; }
    //    public DataTemplate GetFingersTemplate { get; set; }
    //    public DataTemplate PRAMoveArmTemplate { get; set; }
    //    public DataTemplate StartTimerTemplate { get; set; }
    //    public DataTemplate SealingFilmTemplate { get; set; }
    //    public DataTemplate VacuumFlashTemplate { get; set; }
    //    public DataTemplate DropFingersTemplate { get; set; }
    //    public DataTemplate WaitForTimerTemplate { get; set; }
    //    public DataTemplate StartApplicationTemplate { get; set; }

    //    #endregion

    //    #region 主要函数

    //    public override DataTemplate SelectTemplate(object item, DependencyObject container)
    //    {
    //        if (item is TreeNodeBase command)
    //        {
    //            switch (command.CommandType)
    //            {
    //                case CommandsTypeEnum.If:
    //                    return IfTemplate;
    //                case CommandsTypeEnum.Else:
    //                    return ElseTemplate;
    //                case CommandsTypeEnum.Group:
    //                    return GroupTemplate;
    //                case CommandsTypeEnum.Loop:
    //                    return LoopTemplate;
    //                case CommandsTypeEnum.UserInput:
    //                    return UserInputTemplate;
    //                case CommandsTypeEnum.SetVariable:
    //                    return SetVarTemplate;
    //                case CommandsTypeEnum.StartTimer:
    //                    return StartTimerTemplate;
    //                case CommandsTypeEnum.WaitForTimer:
    //                    return WaitForTimerTemplate;
    //                case CommandsTypeEnum.Wait:
    //                    return WaitTemplate;
    //                case CommandsTypeEnum.StartApplication:
    //                    return StartApplicationTemplate;
    //                case CommandsTypeEnum.Subroutine:
    //                    return SubroutineTemplate;
    //                case CommandsTypeEnum.Transfer:
    //                    return TransferTemplate;
    //                case CommandsTypeEnum.GRAMoveArm:
    //                    return GRAMoveArmTemplate;
    //                case CommandsTypeEnum.GetFingers:
    //                    return GetFingersTemplate;
    //                case CommandsTypeEnum.DropFingers:
    //                    return DropFingersTemplate;
    //                case CommandsTypeEnum.GetTips:
    //                    return GetTipsTemplate;
    //                case CommandsTypeEnum.DropTips:
    //                    return DropTipsTemplate;
    //                case CommandsTypeEnum.Aspirate:
    //                    return AspirateTemplate;
    //                case CommandsTypeEnum.Dispense:
    //                    return DispenseTemplate;
    //                case CommandsTypeEnum.Mix:
    //                    return MixTemplate;
    //                case CommandsTypeEnum.PRAMoveArm:
    //                    return PRAMoveArmTemplate;
    //                case CommandsTypeEnum.SpinCoat:
    //                    return SpinCoatTemplate;
    //                case CommandsTypeEnum.AmbientLight:
    //                    return LightTemplate;
    //                case CommandsTypeEnum.Camera:
    //                    return CameraTemplate;
    //                case CommandsTypeEnum.Shaker:
    //                    return ShakerTemplate;
    //                case CommandsTypeEnum.SealingFilmSetting:
    //                    return SealingFilmTemplate;
    //                case CommandsTypeEnum.AirBlow:
    //                    return AirBlowTemplate;
    //                case CommandsTypeEnum.VacuumPump:
    //                    return VacuumPumpTemplate;
    //                case CommandsTypeEnum.VacuumFlash:
    //                    return VacuumFlashTemplate;
    //                case CommandsTypeEnum.SideBlowning:
    //                    return SideBlowTemplate;
    //                default:
    //                    return base.SelectTemplate(item, container);
    //            }
    //        }
    //        return base.SelectTemplate(item, container);
    //    }

    //    #endregion

    //}
}
