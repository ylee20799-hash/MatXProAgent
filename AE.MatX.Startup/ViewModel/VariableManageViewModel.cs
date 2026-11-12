using System.Windows;
using System.Windows.Data;
using System.Globalization;
using System.Windows.Input;
using WindowBusiness.Model;
using AE.MatX.Common.Helper;
using AE.MatX.Common.DataCenter;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    VariableManageViewModel
    ///功能描述:  提供变量管理视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供变量管理视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class VariableManageViewModel : BindableBase
    {

        /// <summary>
        /// 初始化变量管理视图模型的新实例
        /// </summary>
        public VariableManageViewModel()
        {
            EditCommand = new DelegateCommand<VariableModel>(EditVariable);
            DeleteCommand = new DelegateCommand<VariableModel>(DeleteVariable);
            AddCommand = new DelegateCommand(AddVariable);
            CancelCommand = new DelegateCommand(() =>
            {
                VariableInfo = new VariableModel();
                VariableOperation = VariableOperation.New;
            });
        }

        #region 属性

        /// <summary>
        /// 保存变量操作
        /// </summary>
        private VariableOperation variableOperation;
        /// <summary>
        /// 获取或设置变量操作
        /// </summary>
        public VariableOperation VariableOperation
        {
            get => variableOperation;
            set
            {
                SetProperty(ref variableOperation, value);
            }
        }

        /// <summary>
        /// 保存变量信息
        /// </summary>
        private VariableModel variableInfo = new VariableModel();
        /// <summary>
        /// 获取或设置变量信息
        /// </summary>
        public VariableModel VariableInfo
        {
            get => variableInfo;
            set
            {
                SetProperty(ref variableInfo, value);
            }
        }

        /// <summary>
        /// 保存变量
        /// </summary>
        private ObservableCollection<VariableModel> _variables = new();
        /// <summary>
        /// 获取或设置变量模型
        /// </summary>
        public ObservableCollection<VariableModel> VariableModels
        {
            get => _variables;
            set
            {
                SetProperty(ref _variables, value);
            }
        }

        /// <summary>
        /// 保存是否变量启用
        /// </summary>
        private bool isVariableEnable = true;
        /// <summary>
        /// 获取或设置是否变量启用
        /// </summary>
        public bool IsVariableEnable
        {
            get => isVariableEnable;
            set
            {
                SetProperty(ref isVariableEnable, value);
            }
        }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置编辑命令
        /// </summary>
        public ICommand EditCommand { get; }
        /// <summary>
        /// 获取或设置删除命令
        /// </summary>
        public ICommand DeleteCommand { get; }
        /// <summary>
        /// 获取或设置添加命令
        /// </summary>
        public ICommand AddCommand { get; }
        /// <summary>
        /// 获取或设置取消命令
        /// </summary>
        public ICommand CancelCommand { get; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 添加变量
        /// </summary>
        private void AddVariable()
        {
            if (IsCheck(VariableInfo))
            {
                switch (VariableOperation)
                {
                    case VariableOperation.New:
                        {
                            if (VariableModels.Select(v => v.Name).Contains(VariableInfo.Name))
                            {
                                MessageBox.Show($"变量已存在");
                                return;
                            }
                            if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(VariableInfo.Name))
                            {
                                MessageBox.Show($"变量已存在");
                                return;
                            }
                            AppSession.Instance[0].ScriptContext.VariableNames.Add(VariableInfo.Name);
                            AppSession.Instance[0].ScriptContext.GlobalVariableNames.Add(VariableInfo.Name);
                            VariableModels.Add((VariableInfo.Clone() as VariableModel).ChangeUid());
                        }
                        break;
                    case VariableOperation.Edit:
                        {
                            VariableModel model = VariableModels.FirstOrDefault(info => info.Uid == VariableInfo.Uid);
                            if (model is not null)
                            {
                                string oldName = model.Name;
                                if (model.Name != VariableInfo.Name)
                                {
                                    if (VariableModels.Select(v => v.Name).Contains(VariableInfo.Name))
                                    {
                                        MessageBox.Show($"变量已存在");
                                        return;
                                    }
                                    if (AppSession.Instance[0].ScriptContext.VariableNames.Contains(VariableInfo.Name))
                                    {
                                        MessageBox.Show($"变量已存在");
                                        return;
                                    }
                                    AppSession.Instance[0].ScriptContext.VariableNames.Remove(model.Name);
                                    AppSession.Instance[0].ScriptContext.VariableNames.Add(VariableInfo.Name);
                                    AppSession.Instance[0].ScriptContext.GlobalVariableNames.Remove(model.Name);
                                    AppSession.Instance[0].ScriptContext.GlobalVariableNames.Add(VariableInfo.Name);
                                }
                                model.Name = VariableInfo.Name;
                                model.Value = VariableInfo.Value;
                                model.Type = VariableInfo.Type;
                                model.Remark = VariableInfo.Remark;
                                OnVariableEdited(oldName, model);
                            }
                            else
                            {
                                VariableOperation = VariableOperation.New;
                                AddVariable();
                            }
                            VariableOperation = VariableOperation.New;
                        }
                        break;
                }
                VariableInfo = new VariableModel();
            }
        }

        /// <summary>
        /// 删除变量
        /// </summary>
        /// <param name="obj">对象</param>
        private void DeleteVariable(VariableModel obj)
        {
            if (obj == null) return;
            var result = MessageBox.Show($"确定要删除 {obj.Name} 吗?", "确认删除",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                OnVariableDeleting(obj);
                VariableModels.Remove(obj);
                AppSession.Instance[0].ScriptContext.VariableNames.Remove(obj.Name);
                AppSession.Instance[0].ScriptContext.GlobalVariableNames.Remove(obj.Name);
            }
        }

        /// <summary>
        /// 编辑变量
        /// </summary>
        /// <param name="obj">对象</param>
        private void EditVariable(VariableModel obj)
        {
            if (IsCheck(obj))
            {
                VariableOperation = VariableOperation.Edit;
                VariableInfo = obj.Clone() as VariableModel;
            }
        }

        /// <summary>
        /// Allows the script editor to propagate variable edits to the workflow nodes.
        /// </summary>
        protected virtual void OnVariableEdited(string oldName, VariableModel updatedVariable)
        {
        }

        /// <summary>
        /// Allows the script editor to propagate variable deletion to the workflow nodes.
        /// </summary>
        protected virtual void OnVariableDeleting(VariableModel variable)
        {
        }

        /// <summary>
        /// 判断是否检查
        /// </summary>
        /// <param name="variable">变量</param>
        private bool IsCheck(VariableModel variable)
        {
            if (!ConditionValidator.IsValidString(variable.Name))
            {
                MessageBox.Show($"变量名\"{variable.Name}\"不合法");
                return false;
            }
            if (!int.TryParse(variable.Value, out _))
            {
                MessageBox.Show($"值\"{variable.Value}\"不合法");
                return false;
            }
            return true;
        }

        #endregion

    }

    #region 辅助类

    /*****************************************************************************
    ///类名称:    EnumToConfirmTextConverter
    ///功能描述:  提供枚举目标确认文本转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供枚举目标确认文本转换器的数据转换
    /// </summary>
    public class EnumToConfirmTextConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is VariableOperation.Edit ? "Update" : "Add";

        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    #endregion

}
