using AE.MatX.Model;
using System.Windows;
using System.Windows.Input;
using AE.MatX.Model.Entities;
using AE.MatX.Service.Register;
using AE.MatX.Startup.ViewModel.FormsViewModel;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    OpenScriptViewModel
    ///功能描述:  提供打开脚本视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供打开脚本视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class OpenScriptViewModel : ScriptManageViewModel
    {
        /// <summary>
        /// 初始化打开脚本视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        public OpenScriptViewModel(IRegisterService _registerService) : base(_registerService)
        {
            MouseDoubleCommand = new DelegateCommand<Window>(MouseDouble);
        }

        #region 命令

        /// <summary>
        /// 获取或设置鼠标双击命令
        /// </summary>
        public ICommand MouseDoubleCommand { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 鼠标双击
        /// </summary>
        /// <param name="obj">对象</param>
        private void MouseDouble(Window obj)
        {
            if (DataItem is not null)
            {
                ScriptEntity scriptEntity = registerService.ScriptManage.GetScript(DataItem.Id);
                if (scriptEntity is not null)
                {
                    obj.DialogResult = true;
                    DelegateCenter.ScriptOpenCallback?.Invoke(scriptEntity);
                }
            }
        }

        #endregion

    }
}
