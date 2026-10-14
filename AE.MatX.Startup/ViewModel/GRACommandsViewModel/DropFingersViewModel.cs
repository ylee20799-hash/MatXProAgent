using WindowBusiness.Model.GRACommandsModel;

namespace AE.MatX.Startup.ViewModel.GRACommandsViewModel
{
    /*****************************************************************************
    ///类名称:    DropFingersViewModel
    ///功能描述:  提供释放夹指视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供释放夹指视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class DropFingersViewModel : DropFingersModel
    {

        #region 主要函数

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var model = base.Clone<DropFingersViewModel>();
            return model;
        }

        #endregion

    }
}
