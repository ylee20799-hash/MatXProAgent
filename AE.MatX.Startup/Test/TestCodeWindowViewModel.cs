using System.Windows;
using System.Windows.Data;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Media;
using System.ComponentModel;
using AE.MatX.Model.Attributes;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Model.AIModel;
using System.Collections.ObjectModel;
using System.Windows.Media.Animation;
using System.Runtime.CompilerServices;

namespace AE.MatX.Startup.Test
{
    //public class TestCodeWindowViewModel : INotifyPropertyChanged
    //{
    //    private string _account;
    //    private string _password;
    //    private string _plainPassword;


    //    public string Account
    //    {
    //        get => _account;
    //        set { _account = value; OnPropertyChanged(); }
    //    }

    //    public string Password
    //    {
    //        get => _password;
    //        private set { _password = value; OnPropertyChanged(); }
    //    }

    //    public string PlainPassword
    //    {
    //        get => _plainPassword;
    //        set
    //        {
    //            _plainPassword = value;
    //            OnPropertyChanged();
    //            Password = value;
    //        }
    //    }

    //    public ICommand LoginCommand { get; }
    //    public ICommand PageUpdatedCommand { get; }





    //    private string _myTextProperty;
    //    public string MyTextProperty
    //    {
    //        get => _myTextProperty;
    //        set
    //        {
    //            _myTextProperty = value;
    //            OnPropertyChanged();
    //        }
    //    }

    //    private bool checkedTest;
    //    public bool CheckedTest
    //    {
    //        get => checkedTest;
    //        set
    //        {
    //            checkedTest = value;
    //            OnPropertyChanged();
    //        }
    //    }

    //    [NotDeepClone]
    //    public ObservableCollection<string> MyVariableList { get; }

    //    public TestCodeWindowViewModel()
    //    {
    //        MyVariableList = AppSession.Instance[0].ScriptContext.VariableNames;
    //        PageUpdatedCommand = new DelegateCommand(PageUpdated);
    //        //AppSession.Instance[0].ScriptContext.VariableNames.Add("FirstName");
    //        //AppSession.Instance[0].ScriptContext.VariableNames.Add("FFF");
    //        //AppSession.Instance[0].ScriptContext.VariableNames.Add("LastName");
    //        //AppSession.Instance[0].ScriptContext.VariableNames.Add("EmailAddress");
    //        //AppSession.Instance[0].ScriptContext.VariableNames.Add("PhoneNumber");
    //        //AppSession.Instance[0].ScriptContext.VariableNames.Add("UserName");
    //    }


    //    private void PageUpdated()
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public event PropertyChangedEventHandler? PropertyChanged;

    //    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    //    {
    //        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    //    }
    //}

    //// Person.cs
    //public class City
    //{
    //    public string Name { get; set; }

    //    public override string ToString()
    //    {
    //        return Name;
    //    }
    //}

    /*****************************************************************************
    ///类名称:    TestCodeWindowViewModel
    ///功能描述:  提供测试代码窗口视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供测试代码窗口视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class TestCodeWindowViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// 获取或设置节点
        /// </summary>
        public ObservableCollection<FishNode> Nodes { get; } = new();

        /// <summary>
        /// 保存鱼骨图可见状态
        /// </summary>
        private bool _fishVisible;
        /// <summary>
        /// 获取或设置鱼骨图可见状态
        /// </summary>
        public bool FishVisible
        {
            get => _fishVisible;
            set { _fishVisible = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// 保存数量
        /// </summary>
        private int _count;
        /// <summary>
        /// 保存或提供数量
        /// </summary>
        public int Count
        {
            get => _count;
            set { _count = value; OnPropertyChanged(); } 
        }

        /// <summary>
        /// 初始化测试代码窗口视图模型的新实例
        /// </summary>
        public TestCodeWindowViewModel()
        {
            FishVisible = false;  
            Reload();            
        }

        /// <summary>
        /// 重新加载
        /// </summary>
        public void Reload()
        {
            Nodes.Clear();
            for (int i = 1; i <= Count; i++)
            {
                Nodes.Add(new FishNode
                {
                    Index = i,
                    Title = $"{i}",
                    IsUp = i % 2 == 1,
                    BackGroudColor = i % 2 == 1 ? "#156082" : "#FFC000"
                });
            }
        }

        /*****************************************************************************
        ///类名称:    SmoothEasingFunctions
        ///功能描述:  封装平滑缓动功能的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装平滑缓动功能的数据及相关操作
        /// </summary>
        public static class SmoothEasingFunctions
        {
            // ���һ��� - ��ƽ����Ȼ��Ч��
            /// <summary>
            /// 正弦缓动输出
            /// </summary>
            /// <param name="t">待处理的树节点对象</param>
            public static double SineEaseOut(double t)
            {
                return Math.Sin(t * Math.PI / 2);
            }

            // ���λ��� - ƽ������
            /// <summary>
            /// 二次曲线缓动输出
            /// </summary>
            /// <param name="t">待处理的树节点对象</param>
            public static double QuadraticEaseOut(double t)
            {
                return 1 - (1 - t) * (1 - t);
            }

            // ���λ��� - �����Եļ���Ч��
            /// <summary>
            /// 三次曲线缓动输出
            /// </summary>
            /// <param name="t">待处理的树节点对象</param>
            public static double CubicEaseOut(double t)
            {
                return 1 - Math.Pow(1 - t, 3);
            }

            // �Ĵλ��� - ��ǿ�ļ���
            /// <summary>
            /// 四次曲线缓动输出
            /// </summary>
            /// <param name="t">待处理的树节点对象</param>
            public static double QuarticEaseOut(double t)
            {
                return 1 - Math.Pow(1 - t, 4);
            }

            // Բ�λ��� - �ǳ����ŵļ���
            /// <summary>
            /// 圆形缓动输出
            /// </summary>
            /// <param name="t">待处理的树节点对象</param>
            public static double CircularEaseOut(double t)
            {
                return Math.Sqrt(1 - Math.Pow(t - 1, 2));
            }

            // ָ����������Ͱ汾��- �ȱ�׼�汾��ƽ��
            /// <summary>
            /// 平滑指数缓动输出
            /// </summary>
            /// <param name="t">待处理的树节点对象</param>
            public static double SmoothExponentialEaseOut(double t)
            {
                return 1 - Math.Pow(2, -8 * t);
            }
        }

        /// <summary>
        /// 动画鱼骨图平滑异步
        /// </summary>
        public async Task AnimateFishboneSmoothAsync()
        {
            foreach (var node in Nodes)
            {
                node.Opacity = 0;
                node.Scale = 0.8;
            }

            foreach (var node in Nodes.OrderBy(n => n.Index))
            {
                await Task.Delay(150);      // ��Ǽ��ʱ��

                await Application.Current.Dispatcher.InvokeAsync(async () =>
                {
                    // ���һ���
                    await AnimateWithEasingAsync(node, SmoothEasingFunctions.SineEaseOut);
                });
            }
        }

        /// <summary>
        /// 动画包含缓动异步
        /// </summary>
        /// <param name="node">节点</param>
        /// <param name="easingFunction">缓动功能</param>
        private async Task AnimateWithEasingAsync(FishNode node, Func<double, double> easingFunction)
        {
            double duration = 0.8; 
            int steps = 40; 
            double stepDelay = duration / steps * 1000; 

            for (int i = 0; i <= steps; i++)
            {
                double progress = (double)i / steps;
                double easedProgress = easingFunction(progress);

                node.Opacity = easedProgress;
                node.Scale = 0.8 + (easedProgress * 0.2); 

                await Task.Delay((int)stepDelay);
            }
            node.Opacity = 1;
            node.Scale = 1;
        }

        /// <summary>
        /// 通知属性已变更事件的订阅者
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// 处理属性已变更事件
        /// </summary>
        /// <param name="p">参数</param>
        private void OnPropertyChanged([CallerMemberName] string p = null!)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }

    //public class FishNode : INotifyPropertyChanged
    //{
    //    public int Index { get; init; }
    //    public string Title { get; init; } = string.Empty;
    //    public bool IsUp { get; init; }
    //    public string Color { get; init; } = "#156082";
    //    public Brush ColorBrush => (Brush)new BrushConverter().ConvertFrom(Color)!;

    //    private double _opacity;
    //    public double Opacity
    //    {
    //        get => _opacity;
    //        set { _opacity = value; OnPropertyChanged(); }
    //    }

    //    private double _scale = 0;
    //    public double Scale
    //    {
    //        get => _scale;
    //        set { _scale = value; OnPropertyChanged(); }
    //    }

    //    public event PropertyChangedEventHandler? PropertyChanged;
    //    private void OnPropertyChanged([CallerMemberName] string propertyName = "")
    //        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    //}


    #region Converters
    /*****************************************************************************
    ///类名称:    BoneXConverter
    ///功能描述:  提供骨架横向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供骨架横向转换器的数据转换
    /// </summary>
    public class BoneXConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c) => 110 + (int)v * 220;
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    BoneEndXConverter
    ///功能描述:  提供骨架结束横向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供骨架结束横向转换器的数据转换
    /// </summary>
    public class BoneEndXConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            var node = (FishNode)v;
            double rad = (node.IsUp ? 75 : -75) * Math.PI / 180;
            return 150 * Math.Cos(rad);
        }
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    BoneEndYConverter
    ///功能描述:  提供骨架结束纵向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供骨架结束纵向转换器的数据转换
    /// </summary>
    public class BoneEndYConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            var node = (FishNode)v;
            double rad = (node.IsUp ? 75 : -75) * Math.PI / 180;
            return 150 * Math.Sin(rad) + 200;
        }
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    ShortXConverter
    ///功能描述:  提供短整型横向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供短整型横向转换器的数据转换
    /// </summary>
    public class ShortXConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            var node = (FishNode)v;
            double rad = (node.IsUp ? 75 : -75) * Math.PI / 180;
            return 150 * Math.Cos(rad) + 10;
        }
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    LabelYConverter
    ///功能描述:  提供标签纵向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供标签纵向转换器的数据转换
    /// </summary>
    public class LabelYConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            var node = (FishNode)v;
            return node.IsUp ? 327 : 37;
        }
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    TailXConverter
    ///功能描述:  提供尾部横向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供尾部横向转换器的数据转换
    /// </summary>
    public class TailXConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
            => 94 + ((int)v + 1) * 220 ;
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    MainBoneX2Converter
    ///功能描述:  提供主流程骨架横向2转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供主流程骨架横向2转换器的数据转换
    /// </summary>
    public class MainBoneX2Converter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
            => 110 + ((int)v + 1) * 220;
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /* �е����� */
    /*****************************************************************************
    ///类名称:    MidXConverter
    ///功能描述:  提供中间横向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供中间横向转换器的数据转换
    /// </summary>
    public class MidXConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            var node = (FishNode)v;
            double rad = (node.IsUp ? 75 : -75) * Math.PI / 180;
            return 150 * Math.Cos(rad) * 0.5 - 4;   // һ�볤��
        }
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    MidYConverter
    ///功能描述:  提供中间纵向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供中间纵向转换器的数据转换
    /// </summary>
    public class MidYConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
        {
            var node = (FishNode)v;
            double rad = (node.IsUp ? 75 : -75) * Math.PI / 180;
            return 150 * Math.Sin(rad) * 0.5 + 200;
        }
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    MidShortXConverter
    ///功能描述:  提供中间短整型横向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供中间短整型横向转换器的数据转换
    /// </summary>
    public class MidShortXConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
            => (double)new MidXConverter().Convert(v, t, p, c)! + 20;
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    MidTextXConverter
    ///功能描述:  提供中间文本横向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供中间文本横向转换器的数据转换
    /// </summary>
    public class MidTextXConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
            => (double)new MidShortXConverter().Convert(v, t, p, c)! + 4;
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /*****************************************************************************
    ///类名称:    MidTextYConverter
    ///功能描述:  提供中间文本纵向转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供中间文本纵向转换器的数据转换
    /// </summary>
    public class MidTextYConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object Convert(object v, Type t, object p, CultureInfo c)
            => (double)new MidYConverter().Convert(v, t, p, c)! - 8;   // ��΢��Ųһ��
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="v">值</param>
        /// <param name="t">待处理的树节点对象</param>
        /// <param name="p">参数</param>
        /// <param name="c">计数</param>
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }
    #endregion

}
