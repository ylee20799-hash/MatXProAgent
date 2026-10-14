using System.Collections.ObjectModel;
using WindowBusiness.Model.DeviceCommandsModel;

namespace AE.MatX.Startup.ViewModel.DeviceCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    SealingFilmSettingViewModel
    ///功能描述:  提供封膜膜设置视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供封膜膜设置视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    internal class SealingFilmSettingViewModel : SealingFilmSettingModel
    {

        /// <summary>
        /// 初始化封膜膜设置视图模型的新实例
        /// </summary>
        public SealingFilmSettingViewModel()
        {
            TimeList.Add("3");
            TimeList.Add("4");
            TimeList.Add("5");
        }

        #region 属性

        /// <summary>
        /// 获取或设置时间列表
        /// </summary>
        public ObservableCollection<string> TimeList { get; set; } = new();

        #endregion

        #region 主要函数

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var model = base.Clone<SealingFilmSettingViewModel>();
            return model;
        }

        #endregion

    }
}
