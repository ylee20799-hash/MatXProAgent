using AE.MatX.Model.Models;
using System.Windows.Input;
using AE.MatX.Service.Register;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.ViewModel.DeviceSetViewModel.LiquidClassViewModel
{
    /*****************************************************************************
    ///类名称:    NewLiquidClassViewModel
    ///功能描述:  提供新建液体类别视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供新建液体类别视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class NewLiquidClassViewModel : BindableBase
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        private IRegisterService registerService;
        /// <summary>
        /// 初始化新建液体类别视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public NewLiquidClassViewModel(IRegisterService _registerService)
        {
            LiquidClassInfo = new LiquidClassInfo();
            LiquidClassInfo.Definitions = new ObservableCollection<float>(Enumerable.Repeat(0f, 8));
            AddCommand = new DelegateCommand(AddLiquidClass);
            registerService = _registerService;
        }

        #region 属性

        /// <summary>
        /// 保存液体类别信息
        /// </summary>
        private LiquidClassInfo liquidClassInfo;
        /// <summary>
        /// 获取或设置液体类别信息
        /// </summary>
        public LiquidClassInfo LiquidClassInfo
        {
            get => liquidClassInfo;
            set => SetProperty(ref liquidClassInfo, value);
        }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置添加命令
        /// </summary>
        public ICommand AddCommand { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 添加液体类别
        /// </summary>
        public void AddLiquidClass()
        {
            registerService.DataCenter.AddLiquidClass(LiquidClassInfo);

        }

        #endregion

    }
}
