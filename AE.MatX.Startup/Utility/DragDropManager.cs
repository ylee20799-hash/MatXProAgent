using System.Windows;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Media;
using WindowBusiness.Model;
using Infragistics.DragDrop;
using System.Windows.Controls;
using AE.MatX.Startup.ViewModel;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;
using AE.MatX.Startup.View.LogicCommandsView;
using AE.MatX.Startup.ViewModel.LogicCommandsViewModel;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    DragDropManage
    ///功能描述:  封装拖拽释放管理的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装拖拽释放管理的数据及相关操作
    /// </summary>
    public class DragDropManage : BindableBase, IDragDropManager
    {
        /// <summary>
        /// 初始化拖拽释放管理的新实例
        /// </summary>
        public DragDropManage()
        {
            TreeNodes = new();
            BorderList = new List<Border>();
            //DelegateCenterUI.Drop = (DropEventArgs e) =>
            //{
            //    RightDrop(e);
            //};
            //DelegateCenterUI.DropOver = (DragDropMoveEventArgs e) =>
            //{
            //    RightDropOver(e);
            //};
        }
        /// <summary>
        /// 获取或设置拖拽边框
        /// </summary>
        private Border DragBorder { get; set; }
        /// <summary>
        /// 获取或设置边框列表
        /// </summary>
        private List<Border> BorderList { get; set; }
        /// <summary>
        /// 保存生成的操作树节点集合
        /// </summary>
        private ObservableCollection<TreeNodeBase> treeNodes;
        /// <summary>
        /// 获取或设置树形节点
        /// </summary>
        public ObservableCollection<TreeNodeBase> TreeNodes
        {
            get => treeNodes;
            set
            {
                SetProperty(ref treeNodes, value);
            }
        }
        /// <summary>
        /// 右侧释放
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void RightDrop(DropEventArgs e)
        {
            UIElement dropTargetElement = e.DropTarget;
            UIElement elementUnderMouse = GetElementUnderMouse1<UIElement>(dropTargetElement);
            UIElement tragetControl = GetTreeViewOrTreeViewItem(elementUnderMouse) as UIElement;
            UIElement turetragetControl = GetElementGoWhere(tragetControl) as UIElement;
            var dropTargetDataContext = turetragetControl?.GetValue(FrameworkElement.DataContextProperty);
            var DataModel = e.DragSource as FrameworkElement;
            UIElement parUIElement = GetElementGoWhere(GetTreeViewOrTreeViewItem(DataModel) as UIElement) as UIElement;
            var a = parUIElement?.GetValue(FrameworkElement.DataContextProperty);
            var DataContext = DataModel?.GetValue(FrameworkElement.DataContextProperty) as TreeNodeBase;

            switch (dropTargetDataContext)
            {
                case IfViewModel ifViewModel:
                    Point position1 = Mouse.GetPosition(turetragetControl);
                    // var index1 = GetRightElementGoWhereIndex(tragetControl);
                    var index1 = GetRightElementGoWhereIndex(tragetControl, DataModel);
                    for (int i = 0; i < (tragetControl as TreeViewItem).Items.Count; i++)
                    {
                        var getelement2 = GetUserControlFromTreeViewItem(GetElementAtIndex(turetragetControl as TreeViewItem, i) as TreeViewItem);
                        if (getelement2 != null)
                        {
                            getelement2.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                        }
                    }
                    switch (a)
                    {
                        case IfViewModel ifViewModel1:
                            ifViewModel1.Children.Remove(DataContext);
                            break;
                        case MainWindowViewModel graMoveArmViewModel:
                            TreeNodes.Remove(DataContext);
                            break;
                    }
                    ifViewModel.Children.Insert(index1, DataContext);
                    break;
                case MainWindowViewModel graMoveArmViewModel:
                    Point position = Mouse.GetPosition(turetragetControl);
                    // var index2 = GetRightElementGoWhereIndex(tragetControl);
                    var index = GetRightElementGoWhereIndex(tragetControl, DataModel);
                    for (int i = 0; i < (turetragetControl as TreeView).Items.Count; i++)
                    {
                        var getelement2 = GetUserControlFromTreeViewItem(GetElementAtIndex(turetragetControl as TreeView, i) as TreeViewItem);
                        if (getelement2 != null)
                        {
                            getelement2.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                        }
                    }
                    switch (a)
                    {
                        case IfViewModel ifViewModel1:
                            ifViewModel1.Children.Remove(DataContext);
                            break;
                        case MainWindowViewModel graMoveArmViewModel1:
                            TreeNodes.Remove(DataContext);
                            break;
                    }
                    TreeNodes.Insert(index, DataContext);

                    break;
                default:
                    Debug.WriteLine("Dropped on unknown type");
                    break;
            }
            if (DragBorder != null)
            {
                foreach (var border in BorderList)
                {
                    border.BorderThickness = new Thickness(0);
                }
            }
        }
        /// <summary>
        /// 右侧释放上方
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void RightDropOver(DragDropMoveEventArgs e)
        {
            UIElement dropTargetElement = e.DropTarget;
            UIElement elementUnderMouse = GetElementUnderMouse1<UIElement>(dropTargetElement);
            UIElement tragetControl = GetTreeViewOrTreeViewItem(elementUnderMouse) as UIElement;
            UIElement turetragetControl = GetElementGoWhere(tragetControl) as UIElement;
            var b = GetIfViewFromTreeViewItem(turetragetControl as TreeViewItem);
            var DataModel = e.DragSource as FrameworkElement;
            var a = GetTreeView(turetragetControl as DependencyObject);
            var dropTargetDataContext = (turetragetControl as DependencyObject)?.GetValue(FrameworkElement.DataContextProperty);
            if (dropTargetElement != null)
            {
                switch (dropTargetDataContext)
                {
                    case IfViewModel ifViewModel:
                        DragBorder = (b as IfView).DragBorder;
                        Point position1 = Mouse.GetPosition(b);
                        var index1 = GetRightElementGoWhereIndex(tragetControl, DataModel);
                        for (int i = 0; i < (turetragetControl as TreeViewItem).Items.Count; i++)
                        {
                            var getelement = GetUserControlFromTreeViewItem(GetElementAtIndex(turetragetControl as TreeViewItem, i) as TreeViewItem);

                            if (getelement != null)
                            {
                                if (i == index1 - 1 || i == index1)
                                {
                                    if (i == index1)
                                    {
                                        getelement.Margin = new System.Windows.Thickness(0, 20, 0, 0);
                                    }
                                    else
                                    {
                                        getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                    }
                                }
                                else
                                {
                                    getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                }
                            }
                        }
                        DragBorder.BorderBrush = Brushes.Green;
                        DragBorder.BorderThickness = new Thickness(2);
                        BorderList.Add(DragBorder);
                        break;
                    case ScriptEditViewModel graMoveArmViewModel:
                        Point position = Mouse.GetPosition(tragetControl);
                        var index = GetRightElementGoWhereIndex(tragetControl, DataModel);
                        for (int i = 0; i < (turetragetControl as TreeView).Items.Count; i++)
                        {
                            var getelement = GetUserControlFromTreeViewItem(GetElementAtIndex(turetragetControl as TreeView, i) as TreeViewItem);
                            if (getelement != null)
                            {
                                if (i == index - 1 || i == index)
                                {
                                    if (i == index)
                                    {
                                        getelement.Margin = new System.Windows.Thickness(0, 20, 0, 0);
                                    }
                                    else
                                    {
                                        getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                    }
                                }
                                else
                                {
                                    getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                }
                            }
                        }
                        break;
                    default:
                        Debug.WriteLine("Dropped on unknown type");
                        break;
                }
            }
        }
        /// <summary>
        /// 释放
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void Drop(DropEventArgs e)
        {
            UIElement dropTargetElement = e.DropTarget;
            UIElement elementUnderMouse = GetElementUnderMouse1<UIElement>(dropTargetElement);
            UIElement tragetControl = GetTreeViewOrTreeViewItem(elementUnderMouse) as UIElement;
            UIElement turetragetControl = GetElementGoWhere(tragetControl) as UIElement;
            var dropTargetDataContext = turetragetControl?.GetValue(FrameworkElement.DataContextProperty);
            var DataModel = e.DragSource as UIElement;

            var DataContext = DataModel?.GetValue(FrameworkElement.DataContextProperty) as TreeNodeBase;
            var data = DataContext.Clone() as TreeNodeBase;
            switch (dropTargetDataContext)
            {
                case IfViewModel ifViewModel:
                    Point position1 = Mouse.GetPosition(turetragetControl);
                    var index1 = GetElementGoWhereIndex(tragetControl);
                    for (int i = 0; i < (tragetControl as TreeViewItem).Items.Count; i++)
                    {
                        var getelement2 = GetUserControlFromTreeViewItem(GetElementAtIndex(turetragetControl as TreeViewItem, i) as TreeViewItem);
                        if (getelement2 != null)
                        {
                            getelement2.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                        }
                    }
                    ifViewModel.Children.Insert(index1, data);
                    break;
                case MainWindowViewModel graMoveArmViewModel:
                    Point position = Mouse.GetPosition(turetragetControl);
                    var index2 = GetElementGoWhereIndex(tragetControl);
                    for (int i = 0; i < (turetragetControl as TreeView).Items.Count; i++)
                    {
                        var getelement2 = GetUserControlFromTreeViewItem(GetElementAtIndex(turetragetControl as TreeView, i) as TreeViewItem);
                        if (getelement2 != null)
                        {
                            getelement2.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                        }
                    }
                    TreeNodes.Insert(index2, data);
                    break;
                default:
                    Debug.WriteLine("Dropped on unknown type");
                    break;
            }
            if (DragBorder != null)
            {
                foreach (var border in BorderList)
                {
                    border.BorderThickness = new Thickness(0);
                }
            }
        }

        /// <summary>
        /// 释放上方
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void DropOver(DragDropMoveEventArgs e)
        {
            UIElement dropTargetElement = e.DropTarget;
            UIElement elementUnderMouse = GetElementUnderMouse1<UIElement>(dropTargetElement);
            UIElement tragetControl = GetTreeViewOrTreeViewItem(elementUnderMouse) as UIElement;
            UIElement turetragetControl = GetElementGoWhere(tragetControl) as UIElement;
            var b = GetIfViewFromTreeViewItem(turetragetControl as TreeViewItem);
            var a = GetTreeView(turetragetControl as DependencyObject);
            var dropTargetDataContext = (turetragetControl as DependencyObject)?.GetValue(FrameworkElement.DataContextProperty);
            if (dropTargetElement != null)
            {
                switch (dropTargetDataContext)
                {
                    case IfViewModel ifViewModel:
                        if (BorderList.Count > 0)
                        {
                            foreach (var border in BorderList)
                            {
                                border.BorderThickness = new Thickness(0);
                            }
                        }
                        DragBorder = (b as IfView).DragBorder;
                        Point position1 = Mouse.GetPosition(b);
                        var index1 = GetElementGoWhereIndex(tragetControl);
                        for (int i = 0; i < (turetragetControl as TreeViewItem).Items.Count; i++)
                        {
                            var getelement = GetUserControlFromTreeViewItem(GetElementAtIndex(turetragetControl as TreeViewItem, i) as TreeViewItem);

                            if (getelement != null)
                            {
                                if (i == index1 - 1 || i == index1)
                                {
                                    if (i == index1)
                                    {
                                        getelement.Margin = new System.Windows.Thickness(0, 20, 0, 0);
                                    }
                                    else
                                    {
                                        getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                    }
                                }
                                else
                                {
                                    getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                }
                            }
                        }
                        DragBorder.BorderBrush = Brushes.Green;
                        DragBorder.BorderThickness = new Thickness(2);
                        BorderList.Add(DragBorder);
                        break;
                    case ScriptEditViewModel graMoveArmViewModel:
                        Point position = Mouse.GetPosition(tragetControl);
                        var index = GetElementGoWhereIndex(tragetControl);
                        if (BorderList.Count > 0)
                        {
                            foreach (var border in BorderList)
                            {
                                border.BorderThickness = new Thickness(0);
                            }
                        }
                        for (int i = 0; i < (turetragetControl as TreeView).Items.Count; i++)
                        {
                            var getelement = GetUserControlFromTreeViewItem(GetElementAtIndex(turetragetControl as TreeView, i) as TreeViewItem);
                            if (getelement != null)
                            {
                                if (i == index - 1 || i == index)
                                {
                                    if (i == index)
                                    {
                                        getelement.Margin = new System.Windows.Thickness(0, 20, 0, 0);
                                    }
                                    else
                                    {
                                        getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                    }
                                }
                                else
                                {
                                    getelement.Margin = new System.Windows.Thickness(0, 0, 0, 0);
                                }
                            }
                        }
                        break;
                    default:
                        Debug.WriteLine("Dropped on unknown type");
                        break;
                }
            }
        }


        /// <summary>
        /// 获取元素位置索引
        /// </summary>
        /// <param name="container">容器</param>
        /// <param name="index">索引</param>
        public UIElement GetElementAtIndex(ItemsControl container, int index)
        {
            if (container == null || index < 0)
                return null;

            // 对于TreeView/TreeViewItem，使用ItemContainerGenerator获取容器
            DependencyObject containerElement = container.ItemContainerGenerator.ContainerFromIndex(index);

            return containerElement as UIElement;
        }

        /// <summary>
        /// 查找父节点
        /// </summary>
        /// <param name="child">子节点</param>
        public T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            if (child == null) return null;
            DependencyObject parent = VisualTreeHelper.GetParent(child);

            while (parent != null && !(parent is T))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }

            return parent as T;
        }

        /// <summary>
        /// 获取树形视图或树形视图项
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetTreeViewOrTreeViewItem(DependencyObject child)
        {
            DependencyObject parent = child;
            while (parent != null)
            {
                if (parent != null && (IsCanHaveChildView1(parent)))
                {
                    return parent;
                }
                if (parent is TreeView treeView)
                {
                    return treeView;
                }

                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }

        /// <summary>
        /// 获取树形视图或树形视图项1
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetTreeViewOrTreeViewItem1(DependencyObject child)
        {
            DependencyObject parent = child;
            while (parent != null)
            {
                if (parent is TreeView treeView)
                {
                    return treeView;
                }
                if (parent != null && (IsCanHaveChildView(parent, child)))
                {
                    return parent;
                }
                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }

        /// <summary>
        /// 获取元素前往条件
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetElementGoWhere(DependencyObject child)
        {
            DependencyObject parent = child;
            Point position = Mouse.GetPosition(parent as IInputElement);
            FrameworkElement uIElement = parent as FrameworkElement;
            if (uIElement is TreeView)
            { return uIElement; }
            else
            {
                var fartherItem = GetTreeViewOrTreeViewItem1(child);
                if (fartherItem == null)
                {
                    return null;
                }
                else if (fartherItem != null)
                {
                    var item = parent as TreeViewItem;
                    if (item.DataContext is IfViewModel)
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 3 && position.Y < (uint)uIElement.ActualHeight / 3 * 2)
                        {
                            return parent;
                        }
                        //分鼠标三段
                        else if (position.Y >= (uint)uIElement.ActualHeight / 3)
                        {
                            return GetTreeViewOrTreeViewItem1(parent);
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 3)
                        {
                            return GetTreeViewOrTreeViewItem1(parent);
                        }
                    }
                    else
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 2)
                        {
                            return GetTreeViewOrTreeViewItem1(parent);
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 2)
                        {
                            return GetTreeViewOrTreeViewItem1(parent);
                        }
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// 获取元素前往条件索引
        /// </summary>
        /// <param name="child">子节点</param>
        public int GetElementGoWhereIndex(DependencyObject child)
        {
            DependencyObject parent = child;
            Point position = Mouse.GetPosition(parent as IInputElement);
            FrameworkElement uIElement = parent as FrameworkElement;
            if (uIElement is TreeView)
            {
                var treeview = uIElement as TreeView;
                return treeview.Items.Count;
            }
            else
            {
                var fartherItem = GetTreeViewOrTreeViewItem1(child);
                if (fartherItem == null)
                {
                    return -1;
                }
                else if (fartherItem != null)
                {
                    var item = parent as TreeViewItem;
                    if (item.DataContext is IfViewModel)
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 3 && position.Y < (uint)uIElement.ActualHeight / 3 * 2)
                        {
                            return item.Items.Count;
                        }
                        //分鼠标三段

                        else if (position.Y >= (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext) + 1;
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext) + 1;
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                            }

                        }
                    }
                    else
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext) + 1;
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext) + 1;
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                            }
                        }
                    }
                }
            }
            return -1;
        }
        /// <summary>
        /// 获取右侧元素前往条件索引
        /// </summary>
        /// <param name="child">子节点</param>
        /// <param name="needDragElement">需要拖拽元素</param>
        public int GetRightElementGoWhereIndex(DependencyObject child, FrameworkElement needDragElement)
        {
            DependencyObject parent = child;
            Point position = Mouse.GetPosition(parent as IInputElement);
            FrameworkElement uIElement = parent as FrameworkElement;
            bool isSameElement = false;
            if (uIElement.DataContext.GetHashCode == needDragElement.DataContext.GetHashCode)
            {
                isSameElement = true;
            }
            if (uIElement is TreeView)
            {
                var treeview = uIElement as TreeView;
                var fartherItem = GetTreeViewOrTreeViewItem1(needDragElement);
                if (treeview.GetHashCode == fartherItem.GetHashCode)
                    return treeview.Items.Count - 1;
                else return treeview.Items.Count;
            }
            else
            {
                var fartherItem = GetTreeViewOrTreeViewItem1(child);
                if (fartherItem == null)
                {
                    return -1;
                }
                else if (fartherItem != null)
                {
                    var item = parent as TreeViewItem;
                    if (item.DataContext is IfViewModel)
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 3 && position.Y < (uint)uIElement.ActualHeight / 3 * 2)
                        {
                            if (!isSameElement)
                                return item.Items.Count;
                            else { var tree = GetTreeViewOrTreeViewItem1(needDragElement); return (tree as TreeViewItem).Items.IndexOf(needDragElement.DataContext); }
                        }
                        //分鼠标三段

                        else if (position.Y >= (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                if (!isSameElement)
                                {
                                    //    var needDragElementparther= GetTreeViewOrTreeViewItem1(needDragElement);
                                    int oldindex = (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex == -1) return newindex + 1;
                                    if (oldindex < newindex)
                                    {
                                        return newindex;
                                    }
                                    else
                                    {
                                        return oldindex;
                                    }
                                }
                                else
                                    return (treeview as TreeView).Items.IndexOf(item.DataContext);

                            }
                            else if (treeview is TreeViewItem)
                            {
                                if (!isSameElement)
                                    if (!isSameElement)
                                    {
                                        int oldindex = (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                                        int newindex = (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                                        if (oldindex < newindex)
                                        {
                                            return newindex;
                                        }
                                        else
                                        {
                                            return oldindex;
                                        }
                                    }

                                    else
                                        return (treeview as TreeView).Items.IndexOf(item.DataContext);
                                // return (treeview as TreeViewItem).Items.IndexOf(item.DataContext);
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex < newindex)
                                    {
                                        return newindex;
                                    }
                                    else
                                    {
                                        return newindex;
                                    }
                                }
                                else
                                    return (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex == -1) return newindex;
                                    if (oldindex < newindex)
                                    {
                                        return oldindex;
                                    }
                                    else
                                    {
                                        return newindex;
                                    }
                                }
                                else
                                    return (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                            }
                        }
                    }
                    else
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex < newindex)
                                    {
                                        return newindex;
                                    }
                                    else
                                    {
                                        return oldindex;
                                    }
                                }

                                else
                                    return (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);

                            }
                            else if (treeview is TreeViewItem)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex < newindex)
                                    {
                                        return newindex;
                                    }
                                    else
                                    {
                                        return oldindex;
                                    }
                                }
                                else
                                    return (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeView).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex == -1) return newindex;
                                    if (oldindex < newindex)
                                    {
                                        return oldindex;
                                    }
                                    else
                                    {
                                        return newindex;
                                    }
                                }
                                else
                                    return (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                if (!isSameElement)
                                {
                                    int oldindex = (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                                    int newindex = (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                                    if (oldindex == -1) return newindex;
                                    if (oldindex < newindex)
                                    {
                                        return oldindex;
                                    }
                                    else
                                    {
                                        return newindex;
                                    }
                                }
                                else
                                    return (treeview as TreeViewItem).Items.IndexOf(needDragElement.DataContext);
                            }
                        }
                    }
                }
            }
            return -1;
        }
        /// <summary>
        /// 获取右侧元素前往条件索引
        /// </summary>
        /// <param name="child">子节点</param>
        public int GetRightElementGoWhereIndex(DependencyObject child)
        {
            DependencyObject parent = child;
            Point position = Mouse.GetPosition(parent as IInputElement);
            FrameworkElement uIElement = parent as FrameworkElement;
            if (uIElement is TreeView)
            {
                var treeview = uIElement as TreeView;
                return treeview.Items.Count - 1;
            }
            else
            {
                var fartherItem = GetTreeViewOrTreeViewItem1(child);
                if (fartherItem == null)
                {
                    return -1;
                }
                else if (fartherItem != null)
                {
                    var item = parent as TreeViewItem;
                    if (item.DataContext is IfViewModel)
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 3 && position.Y < (uint)uIElement.ActualHeight / 3 * 2)
                        {
                            return item.Items.Count;
                        }
                        //分鼠标三段

                        else if (position.Y >= (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(item.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(item.DataContext);
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 3)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(item.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(item.DataContext) - 1;
                            }

                        }
                    }
                    else
                    {
                        if (position.Y >= (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                            }
                        }
                        else if (position.Y < (uint)uIElement.ActualHeight / 2)
                        {
                            var treeview = GetTreeViewOrTreeViewItem1(parent);
                            if (treeview is TreeView)
                            {
                                return (treeview as TreeView).Items.IndexOf(uIElement.DataContext);
                            }
                            else if (treeview is TreeViewItem)
                            {
                                return (treeview as TreeViewItem).Items.IndexOf(uIElement.DataContext);
                            }
                        }
                    }
                }
            }
            return -1;
        }
        /// <summary>
        /// 获取树形视图
        /// </summary>
        /// <param name="child">子节点</param>
        public TreeView GetTreeView(DependencyObject child)
        {
            DependencyObject parent = child;
            while (parent != null && !(parent is TreeView))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return parent as TreeView;
        }
        /// <summary>
        /// 获取父节点树形视图项
        /// </summary>
        /// <param name="child">子节点</param>
        public TreeViewItem GetParentTreeViewItem(DependencyObject child)
        {
            DependencyObject parent = child;
            while (parent != null && !(IsCanHaveChildView(parent, child)))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return parent as TreeViewItem;
        }
        /// <summary>
        /// 判断是否总线包含子节点视图1
        /// </summary>
        /// <param name="parent">父节点</param>
        public bool IsCanHaveChildView1(DependencyObject parent)
        {
            if (parent is TreeViewItem)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 判断是否总线包含子节点视图
        /// </summary>
        /// <param name="parent">父节点</param>
        /// <param name="child">子节点</param>
        public bool IsCanHaveChildView(DependencyObject parent, DependencyObject child)
        {
            if (parent is TreeViewItem && parent.GetHashCode != child.GetHashCode)
            {
                var item = parent as TreeViewItem;
                if (item.DataContext is IfViewModel)
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 获取条件视图来源树形视图项
        /// </summary>
        /// <param name="treeViewItem">树形视图项</param>
        public IfView GetIfViewFromTreeViewItem(TreeViewItem treeViewItem)
        {
            var contentPresenter = FindVisualChild<ContentPresenter>(treeViewItem);
            if (contentPresenter != null)
            {
                IfView ifView = contentPresenter.ContentTemplate?.LoadContent() as IfView;
                if (ifView != null)
                {
                    return ifView;
                }
                ifView = FindVisualChild<IfView>(contentPresenter);
                if (ifView != null)
                {
                    return ifView;
                }
            }
            return null;
        }
        /// <summary>
        /// 获取用户控件来源树形视图项
        /// </summary>
        /// <param name="treeViewItem">树形视图项</param>
        public UserControl GetUserControlFromTreeViewItem(TreeViewItem treeViewItem)
        {
            var contentPresenter = FindVisualChild<ContentPresenter>(treeViewItem);
            if (contentPresenter != null)
            {
                UserControl ifView = contentPresenter.ContentTemplate?.LoadContent() as UserControl;
                if (ifView != null)
                {
                    return ifView;
                }
                ifView = FindVisualChild<UserControl>(contentPresenter);
                if (ifView != null)
                {
                    return ifView;
                }
            }
            return null;
        }

        /// <summary>
        /// 查找可视化子节点
        /// </summary>
        /// <param name="parent">父节点</param>
        public T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                {
                    return result;
                }
                var descendant = FindVisualChild<T>(child);
                if (descendant != null)
                {
                    return descendant;
                }
            }
            return null;
        }

        /// <summary>
        /// 获取元素下方鼠标1
        /// </summary>
        /// <param name="reference">引用</param>
        public T GetElementUnderMouse1<T>(UIElement reference) where T : UIElement
        {
            Point position = Mouse.GetPosition(reference);
            // 使用 InputHitTest 而不是 VisualTreeHelper.HitTest
            IInputElement element = reference.InputHitTest(position) as IInputElement;

            DependencyObject current = element as DependencyObject;
            while (current != null)
            {
                if (current is T foundElement)
                {
                    return foundElement;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }

        /// <summary>
        /// 获取条件视图来源树形视图项
        /// </summary>
        /// <param name="treeViewItem">树形视图项</param>
        UserControl IDragDropManager.GetIfViewFromTreeViewItem(TreeViewItem treeViewItem)
        {
            throw new NotImplementedException();
        }
    }
}
