using System;
using OxyPlot;
using System.Linq;
using System.Text;
using System.Windows;
using Infragistics.DragDrop;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Collections.Generic;

namespace WindowBusiness.Interfaces
{
    /*****************************************************************************
    ///类名称:    IDragDropManager
    ///功能描述:  定义拖拽释放管理器接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义拖拽释放管理器接口的操作约定
    /// </summary>
    public interface IDragDropManager
    {
        /// <summary>
        /// 释放
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void Drop(DropEventArgs e);
        /// <summary>
        /// 释放上方
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        public void DropOver(DragDropMoveEventArgs e);
        /// <summary>
        /// 获取元素位置索引
        /// </summary>
        /// <param name="container">容器</param>
        /// <param name="index">索引</param>
        public UIElement GetElementAtIndex(ItemsControl container, int index);
        /// <summary>
        /// 查找父节点
        /// </summary>
        /// <param name="child">子节点</param>
        public T FindParent<T>(DependencyObject child) where T : DependencyObject;
        /// <summary>
        /// 获取树形视图或树形视图项
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetTreeViewOrTreeViewItem(DependencyObject child);
        /// <summary>
        /// 获取树形视图或树形视图项1
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetTreeViewOrTreeViewItem1(DependencyObject child);
        /// <summary>
        /// 获取元素前往条件
        /// </summary>
        /// <param name="child">子节点</param>
        public object GetElementGoWhere(DependencyObject child);
        /// <summary>
        /// 获取元素前往条件索引
        /// </summary>
        /// <param name="child">子节点</param>
        public int GetElementGoWhereIndex(DependencyObject child);
        /// <summary>
        /// 获取树形视图
        /// </summary>
        /// <param name="child">子节点</param>
        public TreeView GetTreeView(DependencyObject child);
        /// <summary>
        /// 获取父节点树形视图项
        /// </summary>
        /// <param name="child">子节点</param>
        public TreeViewItem GetParentTreeViewItem(DependencyObject child);
        /// <summary>
        /// 判断是否总线包含子节点视图1
        /// </summary>
        /// <param name="parent">父节点</param>
        public bool IsCanHaveChildView1(DependencyObject parent);
        /// <summary>
        /// 判断是否总线包含子节点视图
        /// </summary>
        /// <param name="parent">父节点</param>
        /// <param name="child">子节点</param>
        public bool IsCanHaveChildView(DependencyObject parent, DependencyObject child);
        /// <summary>
        /// 获取条件视图来源树形视图项
        /// </summary>
        /// <param name="treeViewItem">树形视图项</param>
        public UserControl GetIfViewFromTreeViewItem(TreeViewItem treeViewItem);
        /// <summary>
        /// 获取用户控件来源树形视图项
        /// </summary>
        /// <param name="treeViewItem">树形视图项</param>
        public UserControl GetUserControlFromTreeViewItem(TreeViewItem treeViewItem);
        /// <summary>
        /// 查找可视化子节点
        /// </summary>
        /// <param name="parent">父节点</param>
        public T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject;

        /// <summary>
        /// 获取元素下方鼠标1
        /// </summary>
        /// <param name="reference">引用</param>
        public T GetElementUnderMouse1<T>(UIElement reference) where T : UIElement;
    }
}
