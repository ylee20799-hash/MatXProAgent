using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WindowBusiness.Model;
using AE.MatX.Startup.ViewModel.GRACommandsViewModel;
using AE.MatX.Startup.ViewModel.PGACommandsViewModel;
using AE.MatX.Startup.ViewModel.LogicCommandsViewModel;
using AE.MatX.Startup.ViewModel.DeviceCommandsViewModel;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    LogicCommandConverter
    ///功能描述:  JSON 转换器,用于加载脚本
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// JSON 转换器,用于加载脚本
    /// </summary>
    public class LogicCommandConverter : JsonConverter
    {

        /// <summary>
        /// 判断总线转换
        /// </summary>
        /// <param name="objectType">对象类型</param>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(TreeNodeBase);
        }

        /// <summary>
        /// 读取结构化数据
        /// </summary>
        /// <param name="reader">读取器</param>
        /// <param name="objectType">对象类型</param>
        /// <param name="existingValue">现有值</param>
        /// <param name="serializer">序列化器</param>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject jo = JObject.Load(reader);
            string typeName = jo["TypeName"]?.ToString();
            TreeNodeBase target = null;
            if (!string.IsNullOrEmpty(typeName))
            {
                switch (typeName)
                {
                    case var t when t == typeof(SpinCoatStartViewModel).FullName:
                        var spinCoatStartViewModel = new SpinCoatStartViewModel();
                        spinCoatStartViewModel.SpinCoterParams?.Clear();
                        target = spinCoatStartViewModel;
                        break;
                    case var t when t == typeof(TransferViewModel).FullName:
                        var transferViewModel = new TransferViewModel();
                        transferViewModel.PickUpTypeList?.Clear();
                        transferViewModel.PlacementTypeList?.Clear();
                        target = transferViewModel;
                        break;
                    case var t when t == typeof(GetTipsViewModel).FullName:
                        var getTipsViewModel = new GetTipsViewModel();
                        getTipsViewModel.TipTypeList?.Clear();
                        target = getTipsViewModel;
                        break;
                    case var t when t == typeof(AspirateViewModel).FullName:
                        var aspirateViewModel = new AspirateViewModel();
                        aspirateViewModel.LabWareList?.Clear();
                        aspirateViewModel.Volumes?.Clear();
                        target = aspirateViewModel;
                        break;
                    case var t when t == typeof(DispenseViewModel).FullName:
                        var dispenseViewModel = new DispenseViewModel();
                        dispenseViewModel.LabWareList?.Clear();
                        dispenseViewModel.Volumes?.Clear();
                        target = dispenseViewModel;
                        break;
                    case var t when t == typeof(MixViewModel).FullName:
                        var mixViewModel = new MixViewModel();
                        mixViewModel.LabWareList?.Clear();
                        mixViewModel.Volumes?.Clear();
                        target = mixViewModel;
                        break;
                    case var t when t == typeof(SubroutineExecuteViewModel).FullName:
                        var subroutineExecute = new SubroutineExecuteViewModel();
                        subroutineExecute.NameList?.Clear();
                        target = subroutineExecute;
                        break;
                    case var t when t == typeof(WaitForTimerViewModel).FullName:
                        var waitForTimerView = new WaitForTimerViewModel();
                        waitForTimerView.NameList?.Clear();
                        target = waitForTimerView;
                        break;
                    case var t when t == typeof(LoopViewModel).FullName:
                        var loopViewModel = new LoopViewModel();
                        loopViewModel.NameList?.Clear();
                        target = loopViewModel;
                        break;
                    case var t when t == typeof(IfViewModel).FullName:
                        var ifViewModel = new IfViewModel();
                        ifViewModel.VariableList?.Clear();
                        target = ifViewModel;
                        break;
                    case var t when t == typeof(UserInputViewModel).FullName:
                        var userInputViewModel = new UserInputViewModel();
                        userInputViewModel.NameList?.Clear();
                        target = userInputViewModel;
                        break;
                    default:
                        // 通过反射获取类型
                        Type type = Type.GetType(typeName);
                        // 如果找不到类型，尝试在当前程序集中查找
                        if (type == null)
                        {
                            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                            {
                                type = assembly.GetType(typeName);
                                if (type != null)
                                    break;
                            }
                        }
                        // 如果找到了类型且是TreeNodeBase的子类，则创建实例
                        if (type != null && typeof(TreeNodeBase).IsAssignableFrom(type))
                        {
                            target = (TreeNodeBase)Activator.CreateInstance(type);
                        }
                        break;
                }
            }
            serializer.Populate(jo.CreateReader(), target);
            return target;
        }

        /// <summary>
        /// 写入结构化数据
        /// </summary>
        /// <param name="writer">写入器</param>
        /// <param name="value">值</param>
        /// <param name="serializer">序列化器</param>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

    }
}
