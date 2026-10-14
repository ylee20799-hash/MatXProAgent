using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    WellPlateModel
    ///功能描述:  提供孔位孔板模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供孔位孔板模型的模型的数据与状态
    /// </summary>
    public class WellPlateModel : BindableBase
    {

        #region 属性

        /// <summary>
        /// 孔距左侧
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// 孔距上侧
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// 孔的宽度
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// 孔的高度
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// 选择孔次数
        /// </summary>
        private int count;
        /// <summary>
        /// 保存或提供数量
        /// </summary>
        public int Count
        {
            get => count;
            set => SetProperty(ref count, value);
        }

        /// <summary>
        /// 保存孔位标识
        /// </summary>
        private int wellID;
        /// <summary>
        /// 获取或设置孔位标识
        /// </summary>
        public int WellID
        {
            get => wellID;
            set => SetProperty(ref wellID, value);
        }

        /// <summary>
        /// 保存鼠标进入命令
        /// </summary>
        private DelegateCommand<object> mouseEnterCommand;
        /// <summary>
        /// 获取或设置鼠标进入命令
        /// </summary>
        public DelegateCommand<object> MouseEnterCommand
        {
            get
            {
                if (mouseEnterCommand == null)
                    mouseEnterCommand = new DelegateCommand<object>(MouseEnterExe);
                return mouseEnterCommand;
            }
        }

        /// <summary>
        /// 保存鼠标离开命令
        /// </summary>
        private DelegateCommand<object> mouseLeaveCommand;
        /// <summary>
        /// 获取或设置鼠标离开命令
        /// </summary>
        public DelegateCommand<object> MouseLeaveCommand
        {
            get
            {
                if (mouseLeaveCommand == null)
                    mouseLeaveCommand = new DelegateCommand<object>(MouseLeaveExe);
                return mouseLeaveCommand;
            }
        }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 鼠标离开执行
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        private void MouseLeaveExe(object sender)
        {
            if (sender is MouseEventArgs e && e.Source is Ellipse ell)
            {
                var ellipse = e.Source as Ellipse;
                ellipse.StrokeThickness = 1;
                ellipse.Stroke = Brushes.Black;
            }
        }
        /// <summary>
        /// 鼠标进入执行
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        private void MouseEnterExe(object sender)
        {
            if (sender is MouseEventArgs e && e.Source is Ellipse ell)
            {
                var ellipse = e.Source as Ellipse;
                ellipse.StrokeThickness = 2;
                ellipse.Stroke = Brushes.Red;
            }
        }

        #endregion

    }
}
