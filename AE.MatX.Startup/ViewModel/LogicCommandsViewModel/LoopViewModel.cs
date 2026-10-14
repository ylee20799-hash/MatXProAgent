using AE.MatX.Model.Attributes;
using AE.MatX.Common.DataCenter;
using System.Collections.ObjectModel;
using WindowBusiness.Model.LogicCommandsModel;

namespace AE.MatX.Startup.ViewModel.LogicCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    LoopViewModel
    ///功能描述:  提供循环视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供循环视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class LoopViewModel : LoopModel
    {

        /// <summary>
        /// 初始化循环视图模型的新实例
        /// </summary>
        public LoopViewModel()
        {
            TagCallback = (c1) =>
            {
                ExpanderTag = $"{c1}";
            };
            NameList =
                AppSession.Instance[0].ScriptContext.VariableNames;
        }

        #region 属性

        /// <summary>
        /// 获取或设置名称列表
        /// </summary>
        [NotDeepClone]
        public ObservableCollection<string> NameList { get; set; } = new();
        /// <summary>
        /// 保存标签回调
        /// </summary>
        protected Action<string> TagCallback;
        /// <summary>
        /// 获取或设置变量列表
        /// </summary>
        public ObservableCollection<string> VariableList { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var LoopModel = base.Clone<LoopViewModel>();
            LoopModel.NameList = AppSession.Instance[0].ScriptContext.VariableNames;
            return LoopModel;
        }

        #endregion

    }
}
