using Newtonsoft.Json;
using System.Reflection;
using System.Windows.Input;
using WindowBusiness.Enums;
using Infragistics.DragDrop;
using WindowBusiness.Utillity;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    TreeNodeBase
    ///功能描述:  封装树形节点基类的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装树形节点基类的数据及相关操作
    /// </summary>
    public abstract class TreeNodeBase : BindableBase, ICloneable
    {

        /// <summary>
        /// 初始化树形节点基类的新实例
        /// </summary>
        protected TreeNodeBase()
        {
            IsCheckCommand = new DelegateCommand(() => { Check(); ContextValidationRequested?.Invoke(); });
            HandleKeyDownCommand = new DelegateCommand<KeyEventArgs>(HandleKeyDown);
            MenuCommand = new DelegateCommand<MenuType?>(MenuClick);
            RightDragDropCommand = new DelegateCommand<DropEventArgs>(Drop);
            RightDragOverCommand = new DelegateCommand<DragDropMoveEventArgs>(DropOver);
        }

        #region 属性

        /// <summary>
        /// 保存折叠面板标签
        /// </summary>
        private string expanderTag;
        /// <summary>
        /// 获取或设置折叠面板标签
        /// </summary>
        [JsonIgnore]
        public string ExpanderTag
        {
            get => expanderTag;
            set
            {
                SetProperty(ref expanderTag, value);
            }
        }

        /// <summary>
        /// 保存编号
        /// </summary>
        private int number;
        /// <summary>
        /// 获取或设置编号
        /// </summary>
        public int Number
        {
            get => number;
            set
            {
                SetProperty(ref number, value);
            }
        }

        /// <summary>
        /// 保存是否检查
        /// </summary>
        private bool isCheck = true;
        /// <summary>
        /// У��
        /// </summary>
        [JsonIgnore]
        public bool IsVerification
        {
            get => isCheck && string.IsNullOrEmpty(ContextError);
            set
            {
                SetProperty(ref isCheck, value);
            }
        }

        /// <summary>
        /// 保存是否需要焦点
        /// </summary>
        private bool shouldFocus = false;
        /// <summary>
        /// У��
        /// </summary>
        [JsonIgnore]
        public bool ShouldFocus
        {
            get => shouldFocus;
            set
            {
                SetProperty(ref shouldFocus, value);
            }
        }

        /// <summary>
        /// 保存错误消息
        /// </summary>
        private string errorMsg = "";
        /// <summary>
        /// ������Ϣ
        /// </summary>
        [JsonIgnore]
        public string ErrorMsg
        {
            get => string.IsNullOrEmpty(ContextError) ? errorMsg : string.IsNullOrEmpty(errorMsg) ? ContextError : errorMsg + Environment.NewLine + ContextError;
            set
            {
                SetProperty(ref errorMsg, value);
            }
        }

        /// <summary>
        /// 获取或设置父节点唯一标识
        /// </summary>
        public string ParentUid { get; set; }
        /// <summary>
        /// 获取或设置是否是否包含错误
        /// </summary>
        [JsonIgnore] public bool IsHasError { get; set; }
        /// <summary>
        /// 获取或设置是否允许包含子节点
        /// </summary>
        public bool CanHaveChildren { get; set; }
        /// <summary>
        /// 获取或设置是否来源
        /// </summary>
        public bool IsSource { get; set; } = false;
        /// <summary>
        /// 获取或设置类型名称
        /// </summary>
        public string TypeName { get; set; } = string.Empty;
        /// <summary>
        /// 保存或提供唯一标识
        /// </summary>
        public string Uid { get; set; } = Guid.NewGuid().ToString();
        /// <summary>
        /// 获取或设置是否需要序列化子节点
        /// </summary>
        [JsonIgnore] public bool ShouldSerializeChildren { get; set; } = false;
        /// <summary>
        /// 获取或设置子节点
        /// </summary>
        public ObservableCollection<TreeNodeBase> Children { get; set; } = new();

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置是否检查命令
        /// </summary>
        public ICommand IsCheckCommand { get; set; }
        /// <summary>
        /// 获取或设置句柄键按下命令
        /// </summary>
        public ICommand HandleKeyDownCommand { get; set; }
        /// <summary>
        /// 获取或设置菜单命令
        /// </summary>
        public ICommand MenuCommand { get; set; }
        /// <summary>
        /// 获取或设置命令类型
        /// </summary>
        public CommandsTypeEnum CommandType { get; set; }
        /// <summary>
        /// 获取或设置右侧拖拽释放命令
        /// </summary>
        public ICommand RightDragDropCommand { get; set; }
        /// <summary>
        /// 获取或设置右侧拖拽上方命令
        /// </summary>
        public ICommand RightDragOverCommand { get; set; }
        #endregion

        #region 函数

        /// <summary>
        /// 目标结构化数据
        /// </summary>
        public string ToJson()
        {
            var settings = new JsonSerializerSettings
            {
                // ȷ��û���Զ��� ContractResolver �����߼�
                ContractResolver = new DynamicIgnoreContractResolver()
            };
            return JsonConvert.SerializeObject(this, settings);
        }

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public abstract ICodeBlock GetCodeBlock();

        /// <summary>
        /// 检查
        /// </summary>
        private string contextError = "";
        [JsonIgnore]
        public string ContextError
        {
            get => contextError;
            set
            {
                if (SetProperty(ref contextError, value))
                {
                    RaisePropertyChanged(nameof(IsVerification));
                    RaisePropertyChanged(nameof(ErrorMsg));
                }
            }
        }

        [JsonIgnore]
        public Action? ContextValidationRequested { get; set; }

        public abstract void Check();
        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public virtual object Clone()
        {
            var memberwiseClone = this.MemberwiseClone() as TreeNodeBase;
            memberwiseClone.ContextValidationRequested = null;
            memberwiseClone.IsCheckCommand = new DelegateCommand(() => { memberwiseClone.Check(); memberwiseClone.ContextValidationRequested?.Invoke(); });
            memberwiseClone.Children = new();
            memberwiseClone.Uid = Guid.NewGuid().ToString();
            return memberwiseClone;
        }

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public virtual T Clone<T>() where T : TreeNodeBase, new()
        {
            T clone = new T();
            foreach (var propertyInfo in typeof(T).GetProperties())
            {
                if (!propertyInfo.CanWrite || propertyInfo.GetIndexParameters().Length > 0)
                    continue;
                if (propertyInfo.PropertyType.IsGenericType &&
            propertyInfo.PropertyType.GetGenericTypeDefinition() == typeof(ObservableCollection<>))
                {
                    var attributes = propertyInfo.GetCustomAttributes(false);
                    if (!attributes.Any(info => info.GetType().Name == "NotDeepCloneAttribute"))
                    {
                        var originalCollection = propertyInfo.GetValue(this) as System.Collections.IEnumerable;
                        if (originalCollection != null)
                        {
                            Type elementType = propertyInfo.PropertyType.GetGenericArguments()[0];
                            Type collectionType = typeof(ObservableCollection<>).MakeGenericType(elementType);
                            var newCollection = Activator.CreateInstance(collectionType);
                            var addMethod = collectionType.GetMethod("Add");

                            foreach (var item in originalCollection)
                            {
                                object clonedItem = null;
                                if (item == null)
                                {
                                    clonedItem = null;
                                }
                                else if (item is ICloneable cloneableItem)
                                {
                                    clonedItem = cloneableItem.Clone();
                                }
                                else if (item is TreeNodeBase treeNodeItem)
                                {
                                    clonedItem = treeNodeItem.Clone();
                                }
                                else if (item.GetType().IsValueType || item is string)
                                {
                                    clonedItem = item;
                                }
                                else
                                {
                                    clonedItem = Activator.CreateInstance(item.GetType());
                                    foreach (var prop in item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                                    {
                                        if (prop.CanRead && prop.CanWrite && !prop.GetIndexParameters().Any())
                                        {
                                            var value1 = prop.GetValue(item);
                                            prop.SetValue(clonedItem, value1);
                                        }
                                    }
                                }
                                addMethod.Invoke(newCollection, new[] { clonedItem });
                            }
                            propertyInfo.SetValue(clone, newCollection);
                        }
                        continue;
                    }
                }


                var value = propertyInfo.GetValue(this);
                if (value is not Delegate)
                {
                    propertyInfo.SetValue(clone, value);
                }
            }
           
            clone.ContextValidationRequested = null;
            clone.IsCheckCommand = new DelegateCommand(() => { clone.Check(); clone.ContextValidationRequested?.Invoke(); });
            clone.HandleKeyDownCommand = new DelegateCommand<KeyEventArgs>(clone.HandleKeyDown);
            clone.MenuCommand = new DelegateCommand<MenuType?>(clone.MenuClick);
            clone.Children = new ObservableCollection<TreeNodeBase>();
            foreach (var child in Children)
            {
                clone.Children.Add((TreeNodeBase)child.Clone());
            }

            //if (IsSource)
            //{
            //    clone.Uid = Guid.NewGuid().ToString();
            //}
            clone.Uid = Guid.NewGuid().ToString();
            clone.IsSource = false;
            clone.TypeName = clone.GetType().FullName;
            return clone;
        }

        /// <summary>
        /// 菜单点击
        /// </summary>
        /// <param name="obj">对象</param>
        private void MenuClick(MenuType? obj)
        {
            switch (obj)
            {
                case MenuType.UpMove:
                    DelegateCenterUI.UpMove?.Invoke(this);
                    break;
                case MenuType.DownMove:
                    DelegateCenterUI.DownMove?.Invoke(this);
                    break;
                case MenuType.Delete:
                    DelegateCenterUI.Delete?.Invoke(this);
                    break;
                case MenuType.Copy:
                    DelegateCenterUI.CopyNode?.Invoke(this);
                    break;
                case MenuType.Paste:
                    DelegateCenterUI.PasteNode?.Invoke(this);
                    break;
                //case MenuType.Revoke:
                //    DelegateCenterUI.Revoke?.Invoke();
                    break;
            }
        }

        /// <summary>
        /// 句柄键按下
        /// </summary>
        /// <param name="args">事件参数</param>
        protected void HandleKeyDown(KeyEventArgs args)
        {
            switch (args.Key)
            {
                case Key.Up when Keyboard.Modifiers == ModifierKeys.Control:
                    DelegateCenterUI.UpMove?.Invoke(this);
                    break;
                case Key.Down when Keyboard.Modifiers == ModifierKeys.Control:
                    DelegateCenterUI.DownMove?.Invoke(this);
                    break;
                case Key.C when Keyboard.Modifiers == ModifierKeys.Control:
                    DelegateCenterUI.CopyNode?.Invoke(this);
                    break;
                case Key.V when Keyboard.Modifiers == ModifierKeys.Control:
                    DelegateCenterUI.PasteNode?.Invoke(this);
                    break;
                //case Key.Z when Keyboard.Modifiers == ModifierKeys.Control:
                //    DelegateCenterUI.Revoke?.Invoke();
                    break;
                case Key.Delete:
                    DelegateCenterUI.Delete?.Invoke(this);
                    break;
            }
        }
        /// <summary>
        /// 释放
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        private void Drop(DropEventArgs e)
        {
            DelegateCenterUI.RightDrop?.Invoke(e);
        }
        /// <summary>
        /// 释放上方
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        private void DropOver(DragDropMoveEventArgs e)
        {
            DelegateCenterUI.RightDropOver?.Invoke(e);
        }
        #endregion

    }
}
