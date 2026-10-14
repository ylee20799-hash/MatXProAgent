namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    PipettingConfigModel
    ///功能描述:  提供移液配置模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供移液配置模型的模型的数据与状态
    /// </summary>
    public class PipettingConfigModel : BindableBase
    {

        #region 属性

        /// <summary>
        /// 保存首项横向
        /// </summary>
        private float _firstX;
        /// <summary>
        /// 保存首项纵向
        /// </summary>
        private float _firstY;
        /// <summary>
        /// 保存末项横向
        /// </summary>
        private float _lastX;
        /// <summary>
        /// 保存末项纵向
        /// </summary>
        private float _lastY;
        /// <summary>
        /// 保存步骤1
        /// </summary>
        private float _step1;
        /// <summary>
        /// 保存步骤2
        /// </summary>
        private float? _step2;
        /// <summary>
        /// 保存步骤3
        /// </summary>
        private float? _step3;
        /// <summary>
        /// 获取或设置首项横向
        /// </summary>
        public float FirstX
        {
            get => _firstX;
            set => SetProperty(ref _firstX, value);
        }

        /// <summary>
        /// 获取或设置首项纵向
        /// </summary>
        public float FirstY
        {
            get => _firstY;
            set => SetProperty(ref _firstY, value);
        }

        /// <summary>
        /// 获取或设置末项横向
        /// </summary>
        public float LastX
        {
            get => _lastX;
            set => SetProperty(ref _lastX, value);
        }

        /// <summary>
        /// 获取或设置末项纵向
        /// </summary>
        public float LastY
        {
            get => _lastY;
            set => SetProperty(ref _lastY, value);
        }

        /// <summary>
        /// 获取或设置步骤1
        /// </summary>
        public float Step1
        {
            get => _step1;
            set => SetProperty(ref _step1, value);
        }

        /// <summary>
        /// 获取或设置步骤2
        /// </summary>
        public float? Step2
        {
            get => _step2;
            set => SetProperty(ref _step2, value);
        }

        /// <summary>
        /// 获取或设置步骤3
        /// </summary>
        public float? Step3
        {
            get => _step3;
            set => SetProperty(ref _step3, value);
        }

        #endregion

    }
}
