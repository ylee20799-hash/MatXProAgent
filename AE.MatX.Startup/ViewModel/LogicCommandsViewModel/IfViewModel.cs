using AE.MatX.Model.Attributes;
using AE.MatX.Common.DataCenter;
using System.Collections.ObjectModel;
using WindowBusiness.Model.LogicCommandsModel;

namespace AE.MatX.Startup.ViewModel.LogicCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    IfViewModel
    ///功能描述:  提供条件视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供条件视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class IfViewModel : IfModel
    {

        /// <summary>
        /// 初始化条件视图模型的新实例
        /// </summary>
        public IfViewModel()
        {
            TagCallback = (c1, c2) =>
            {
                ExpanderTag = $"{c1} {c2}";
            };
            VariableList = AppSession.Instance[0].ScriptContext.VariableNames;
        }

        #region 属性

        /// <summary>
        /// 保存变量列表
        /// </summary>
        private ObservableCollection<string> variableList;
        /// <summary>
        /// 获取或设置变量列表
        /// </summary>
        [NotDeepClone]
        public ObservableCollection<string> VariableList
        {
            get { return variableList; }
            set
            {
                variableList = value;
                SetProperty(ref variableList, value);
            }
        }
        /// <summary>
        /// 保存是否包含错误
        /// </summary>
        private bool _hasError;

        /// <summary>
        /// 获取或设置是否包含错误
        /// </summary>
        public bool HasError
        {
            get { return _hasError; }
            set
            {
                if (_hasError != value)
                {
                    _hasError = value;
                    SetProperty(ref _hasError, value);
                }
            }
        }

        #endregion

        #region 主要函数

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var ifModel = base.Clone<IfViewModel>();
            ifModel.VariableList = AppSession.Instance[0].ScriptContext.VariableNames;
            return ifModel;
        }

        #endregion

    }
}
