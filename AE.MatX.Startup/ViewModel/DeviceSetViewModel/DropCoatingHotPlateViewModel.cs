using AE.MatX.Model.Enums;
using AE.MatX.Service.Register;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel
{
    /*****************************************************************************
    ///类名称:    DropCoatingHotPlateViewModel
    ///功能描述:  提供释放涂膜加热孔板视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供释放涂膜加热孔板视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class DropCoatingHotPlateViewModel : PipettingBaseViewModel
    {

        /// <summary>
        /// 初始化释放涂膜加热孔板视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public DropCoatingHotPlateViewModel(IRegisterService _registerService) : base(_registerService, Area.HotPlateLiquid)
        {

        }

    }
}
