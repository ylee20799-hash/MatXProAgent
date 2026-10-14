namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    AreaLocationModel
    ///功能描述:  提供区域位置模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供区域位置模型的模型的数据与状态
    /// </summary>
    public class AreaLocationModel : BindableBase
    {

        #region 属性

        /// <summary>
        /// 保存编号
        /// </summary>
        private float _number;
        /// <summary>
        /// 保存横向
        /// </summary>
        private float _x;
        /// <summary>
        /// 保存纵向
        /// </summary>
        private float _y;
        /// <summary>
        /// 保存垂直方向
        /// </summary>
        private float _z;
        /// <summary>
        /// 保存增益1
        /// </summary>
        private float _g1;
        /// <summary>
        /// 保存增益2
        /// </summary>
        private float _g2;
        /// <summary>
        /// 保存半径
        /// </summary>
        private float _r;
        /// <summary>
        /// 保存是否启用
        /// </summary>
        private bool? _isEnable = false;

        /// <summary>
        /// 获取或设置编号
        /// </summary>
        public float Number
        {
            get => _number;
            set => SetProperty(ref _number, value);
        }

        /// <summary>
        /// 获取或设置横向
        /// </summary>
        public float X
        {
            get => _x;
            set => SetProperty(ref _x, value);
        }

        /// <summary>
        /// 获取或设置纵向
        /// </summary>
        public float Y
        {
            get => _y;
            set => SetProperty(ref _y, value);
        }

        /// <summary>
        /// 获取或设置垂直方向
        /// </summary>
        public float Z
        {
            get => _z;
            set => SetProperty(ref _z, value);
        }

        /// <summary>
        /// 获取或设置增益1
        /// </summary>
        public float G1
        {
            get => _g1;
            set => SetProperty(ref _g1, value);
        }
        /// <summary>
        /// 获取或设置增益2
        /// </summary>
        public float G2
        {
            get => _g2;
            set => SetProperty(ref _g2, value);
        }

        /// <summary>
        /// 获取或设置半径
        /// </summary>
        public float R
        {
            get => _r;
            set => SetProperty(ref _r, value);
        }
        /// <summary>
        /// 获取或设置是否启用
        /// </summary>
        public bool? IsEnable
        {
            get => _isEnable;
            set => SetProperty(ref _isEnable, value);
        }

        #endregion

    }
}
