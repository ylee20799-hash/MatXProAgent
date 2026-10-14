namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    LocationConfigModel
    ///功能描述:  提供位置配置模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供位置配置模型的模型的数据与状态
    /// </summary>
    public class LocationConfigModel : BindableBase
    {

        #region 属性

        /// <summary>
        /// 保存实际横向
        /// </summary>
        private float _actualX;
        /// <summary>
        /// 保存实际纵向
        /// </summary>
        private float _actualY;
        /// <summary>
        /// 保存实际垂直方向
        /// </summary>
        private float _actualZ;
        /// <summary>
        /// 保存实际半径
        /// </summary>
        private float _actualR;
        /// <summary>
        /// 保存实际增益
        /// </summary>
        private float _actualG;
        /// <summary>
        /// 保存移动横向
        /// </summary>
        private float _moveX;
        /// <summary>
        /// 保存移动纵向
        /// </summary>
        private float _moveY;
        /// <summary>
        /// 保存移动垂直方向1
        /// </summary>
        private float _moveZ1;
        /// <summary>
        /// 保存移动垂直方向2
        /// </summary>
        private float _moveZ2;
        /// <summary>
        /// 保存移动半径1
        /// </summary>
        private float _moveR1;
        /// <summary>
        /// 保存移动半径2
        /// </summary>
        private float _moveR2;
        /// <summary>
        /// 保存移动增益1
        /// </summary>
        private float _moveG1;
        /// <summary>
        /// 保存移动增益2
        /// </summary>
        private float _moveG2;
        /// <summary>
        /// 保存步骤
        /// </summary>
        private float _step;
        /// <summary>
        /// 保存吸头索引
        /// </summary>
        private int _tipIndex;

        /// <summary>
        /// 获取或设置实际横向
        /// </summary>
        public float ActualX
        {
            get => _actualX;
            set => SetProperty(ref _actualX, value);
        }

        /// <summary>
        /// 获取或设置实际纵向
        /// </summary>
        public float ActualY
        {
            get => _actualY;
            set => SetProperty(ref _actualY, value);
        }

        /// <summary>
        /// 获取或设置实际垂直方向
        /// </summary>
        public float ActualZ
        {
            get => _actualZ;
            set => SetProperty(ref _actualZ, value);
        }

        /// <summary>
        /// 获取或设置实际半径
        /// </summary>
        public float ActualR
        {
            get => _actualR;
            set => SetProperty(ref _actualR, value);
        }

        /// <summary>
        /// 获取或设置实际增益
        /// </summary>
        public float ActualG
        {
            get => _actualG;
            set => SetProperty(ref _actualG, value);
        }

        /// <summary>
        /// 获取或设置移动横向
        /// </summary>
        public float MoveX
        {
            get => _moveX;
            set => SetProperty(ref _moveX, value);
        }

        /// <summary>
        /// 获取或设置移动纵向
        /// </summary>
        public float MoveY
        {
            get => _moveY;
            set => SetProperty(ref _moveY, value);
        }

        /// <summary>
        /// 获取或设置移动垂直方向1
        /// </summary>
        public float MoveZ1
        {
            get => _moveZ1;
            set => SetProperty(ref _moveZ1, value);
        }

        /// <summary>
        /// 获取或设置移动垂直方向2
        /// </summary>
        public float MoveZ2
        {
            get => _moveZ2;
            set => SetProperty(ref _moveZ2, value);
        }

        /// <summary>
        /// 获取或设置移动半径1
        /// </summary>
        public float MoveR1
        {
            get => _moveR1;
            set => SetProperty(ref _moveR1, value);
        }
        /// <summary>
        /// 获取或设置移动半径2
        /// </summary>
        public float MoveR2
        {
            get => _moveR2;
            set => SetProperty(ref _moveR2, value);
        }

        /// <summary>
        /// 获取或设置移动增益1
        /// </summary>
        public float MoveG1
        {
            get => _moveG1;
            set => SetProperty(ref _moveG1, value);
        }

        /// <summary>
        /// 获取或设置移动增益2
        /// </summary>
        public float MoveG2
        {
            get => _moveG2;
            set => SetProperty(ref _moveG2, value);
        }

        /// <summary>
        /// 获取或设置步骤
        /// </summary>
        public float Step
        {
            get => _step;
            set => SetProperty(ref _step, value);
        }
        /// <summary>
        /// 获取或设置吸头索引
        /// </summary>
        public int TipIndex
        {
            get => _tipIndex;
            set => SetProperty(ref _tipIndex, value);
        }

        #endregion

    }
}
