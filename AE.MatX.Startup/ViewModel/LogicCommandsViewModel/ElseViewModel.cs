using WindowBusiness.Model.LogicCommandsModel;

namespace AE.MatX.Startup.ViewModel.LogicCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    ElseViewModel
    ///功能描述:  提供其他视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供其他视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class ElseViewModel : ElseModel
    {

        /// <summary>
        /// 初始化其他视图模型的新实例
        /// </summary>
        public ElseViewModel()
        {
            TagCallback = (c1) =>
            {
                ExpanderTag = $"{c1}";
            };
        }

        #region 主要函数

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var ElseModel = base.Clone<ElseViewModel>();
            return ElseModel;
        }

        #endregion

    }
}
