using LiveCharts;
using LiveCharts.Defaults;
using System.Windows.Input;
using WindowBusiness.Enums;
using WindowBusiness.Interfaces;
using AE.MatX.Model.Models.Command;
using System.Collections.ObjectModel;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.DeviceCommandsModel
{
    /*****************************************************************************
    ///类名称:    SpinCoatStartModel
    ///功能描述:  提供旋涂涂膜启动模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供旋涂涂膜启动模型的模型的数据与状态
    /// </summary>
    public class SpinCoatStartModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化旋涂涂膜启动模型的新实例
        /// </summary>
        public SpinCoatStartModel()
        {
            CurveCommand = new DelegateCommand(CurveGenerate);
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.SpinCoat;
            VelocityValues = new ChartValues<ObservablePoint>();
            DataInit();
        }

        #region 属性 
        /// <summary>
        /// 保存速度值
        /// </summary>
        private ChartValues<ObservablePoint> velocityValues;
        /// <summary>
        /// 获取或设置速度值
        /// </summary>
        public ChartValues<ObservablePoint> VelocityValues
        {
            get { return velocityValues; }
            set => SetProperty(ref velocityValues, value);
        }


        /// <summary>
        /// 旋涂仪Id
        /// </summary>
        private int selectSpinCoatId;
        /// <summary>
        /// 获取或设置选择旋涂涂膜标识
        /// </summary>
        public int SelectSpinCoatId { get => selectSpinCoatId; set => SetProperty(ref selectSpinCoatId, value); }

        /// <summary>
        /// 旋涂仪参数
        /// </summary>
        private ObservableCollection<SpinCoterParam> spinCoterParams;
        /// <summary>
        /// 获取或设置旋涂涂膜机参数
        /// </summary>
        public ObservableCollection<SpinCoterParam> SpinCoterParams
        {
            get => spinCoterParams;

            set => SetProperty(ref spinCoterParams, value);
        }

        #endregion

        #region 命令

        /// <summary>
        /// 获取或设置曲线命令
        /// </summary>
        public ICommand CurveCommand { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 数据初始化
        /// </summary>
        private void DataInit()
        {
            SpinCoterParams =
            [
                new SpinCoterParam { Stage = "1", Speed = 0, Time = 0, Acc = 0 },
                new SpinCoterParam { Stage = "2", Speed = 0, Time = 0, Acc = 0 },
                new SpinCoterParam { Stage = "3", Speed = 0, Time = 0, Acc = 0 },
                new SpinCoterParam { Stage = "4", Speed = 0, Time = 0, Acc = 0 },
            ];
        }
        
        /// <summary>
        /// 曲线生成
        /// </summary>
        public void CurveGenerate()
        {
            velocityValues.Clear();
            double t = 0;
            double t1 = 0;
            var validParams = SpinCoterParams.Where(p => p.Time != 0 && p.Speed != 0 && p.Acc != 0).ToList();
            if (validParams.Count == 0) return;
            VelocityValues.Add(new ObservablePoint(0, 0));

            for (int i = 0; i < validParams.Count; i++)
            {
                var param = validParams[i];
                t = t1 + 1 + (double)(param.Speed / param.Acc);
                VelocityValues.Add(new ObservablePoint(t, (double)param.Speed));
                t1 = t1 + 1 + (double)(param.Speed / param.Acc + param.Time);
                VelocityValues.Add(new ObservablePoint(t1, (double)param.Speed));
            }
            var lastParam = validParams.Last();
            VelocityValues.Add(new ObservablePoint(t1 + (double)lastParam.Speed / 1000, 0));            
        }

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new SpinCoatCodeBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {

        }

        #endregion

    }
}
