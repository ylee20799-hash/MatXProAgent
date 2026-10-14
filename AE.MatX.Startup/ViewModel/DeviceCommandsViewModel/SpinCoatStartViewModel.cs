using WindowBusiness.Model.DeviceCommandsModel;

namespace AE.MatX.Startup.ViewModel.DeviceCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    SpinCoatStartViewModel
    ///功能描述:  提供旋涂涂膜启动视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供旋涂涂膜启动视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class SpinCoatStartViewModel : SpinCoatStartModel
    {


        #region 主要函数

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var model = base.Clone<SpinCoatStartViewModel>();
            model.CurveCommand = new DelegateCommand(model.CurveGenerate);
            model.VelocityValues = new LiveCharts.ChartValues<LiveCharts.Defaults.ObservablePoint>();
            return model;
        }

        #endregion

    }
}
