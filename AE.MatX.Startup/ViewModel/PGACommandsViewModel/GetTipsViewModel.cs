using WindowBusiness.Enums;
using System.Collections.ObjectModel;
using WindowBusiness.Model.PGACommandsModel;

namespace AE.MatX.Startup.ViewModel.PGACommandsViewModel
{
    /*****************************************************************************
    ///类名称:    GetTipsViewModel
    ///功能描述:  提供获取吸头视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供获取吸头视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class GetTipsViewModel : GetTipsModel
    {

        #region 属性

        /// <summary>
        /// 获取Tip类型
        /// </summary>
        public ObservableCollection<TipTypeEnum> TipTypes { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var GroupModel = base.Clone<GetTipsViewModel>();
            GroupModel.SelectTips = new HashSet<int>();
            GroupModel.SelectTipCommand = new DelegateCommand(GroupModel.UpdateTipClass);
            foreach (var select in SelectTips)
            {
                GroupModel.SelectTips.Add(select);
            }
            return GroupModel;
        }

        #endregion

    }
}
