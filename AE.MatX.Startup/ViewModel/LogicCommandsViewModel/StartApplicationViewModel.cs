using System.ComponentModel;
using System.Runtime.CompilerServices;
using WindowBusiness.Model.LogicCommandsModel;

namespace AE.MatX.Startup.ViewModel.LogicCommandsViewModel
{
    /*****************************************************************************
    ///类名称:    StartApplicationViewModel
    ///功能描述:  提供启动应用程序视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供启动应用程序视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class StartApplicationViewModel : StartApplicationModel
    {

        /// <summary>
        /// 保存是否包含返回值
        /// </summary>
        private bool _isHaveReturnValue;
        /// <summary>
        /// 获取或设置是否包含返回值
        /// </summary>
        public bool IsHaveReturnValue
        {
            get => _isHaveReturnValue;
            set
            {
                _isHaveReturnValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 保存执行返回值
        /// </summary>
        private string _exeReturnValue;
        /// <summary>
        /// 获取或设置执行返回值
        /// </summary>
        public string ExeReturnValue
        {
            get => _exeReturnValue;
            set
            {
                _exeReturnValue = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 保存是否等待用于退出
        /// </summary>
        private bool _isWaitForExit;
        /// <summary>
        /// 获取或设置是否等待用于退出
        /// </summary>
        public bool IsWaitForExit
        {
            get => _isWaitForExit;
            set
            {
                _isWaitForExit = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public override object Clone()
        {
            var SetVariableModel = base.Clone<StartApplicationViewModel>();
            return SetVariableModel;
        }
        // 其他现有属性...

        /// <summary>
        /// 通知属性已变更事件的订阅者
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 处理属性已变更事件
        /// </summary>
        /// <param name="propertyName">属性名称</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
