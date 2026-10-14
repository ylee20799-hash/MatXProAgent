using System.Windows.Media;

namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    FishNode
    ///功能描述:  封装鱼骨图节点的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装鱼骨图节点的数据及相关操作
    /// </summary>
    public class FishNode : BindableBase
    {
      //  public FishNode() { ColorBrush = (Brush)new BrushConverter().ConvertFrom(BackGroudColor)!; }
        /// <summary>
        /// 保存索引
        /// </summary>
        private int index;
        /// <summary>
        /// 获取或设置索引
        /// </summary>
        public int Index
        {
            get => index;
            set => SetProperty(ref index, value);
        }
        /// <summary>
        /// 保存标题
        /// </summary>
        private string title;
        /// <summary>
        /// 获取或设置标题
        /// </summary>
        public string Title
        {
            get => title;
            set => SetProperty(ref title, value);
        }
        /// <summary>
        /// 保存副标题
        /// </summary>
        private string subtitle;
        /// <summary>
        /// 获取或设置副标题
        /// </summary>
        public string Subtitle
        {
            get => subtitle;
            set => SetProperty(ref subtitle, value);
        }
        /// <summary>
        /// 保存返回分组颜色
        /// </summary>
        private string backGroudColor = "#156081";
        /// <summary>
        /// 获取或设置返回分组颜色
        /// </summary>
        public string BackGroudColor
        {
            get => backGroudColor;
            set
            {
                if (SetProperty(ref backGroudColor, value))
                {
                    ColorBrush = (Brush)new BrushConverter().ConvertFrom(value)!;
                }
            }
        }
        /// <summary>
        /// 获取或设置是否抬起
        /// </summary>
        public bool IsUp { get; init; }
        /// <summary>
        /// 保存颜色画刷
        /// </summary>
        private Brush colorBrush;
        /// <summary>
        /// 获取或设置颜色画刷
        /// </summary>
        public Brush ColorBrush
        {
            get => colorBrush;
            set => SetProperty(ref colorBrush, value);
        }
        // public Brush ColorBrush => (Brush)new BrushConverter().ConvertFrom(Color)!;

        /// <summary>
        /// 保存不透明度
        /// </summary>
        private double opacity;
        /// <summary>
        /// 获取或设置不透明度
        /// </summary>
        public double Opacity
        {
            get => opacity;
            set => SetProperty(ref opacity, value);
        }

        /// <summary>
        /// 保存缩放
        /// </summary>
        private double scale = 0;
        /// <summary>
        /// 获取或设置缩放
        /// </summary>
        public double Scale
        {
            get => scale;
            set => SetProperty(ref scale, value);
        }
    }
}
