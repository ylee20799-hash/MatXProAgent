namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    SpinCoterParam
    ///功能描述:  封装旋涂涂膜机参数的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装旋涂涂膜机参数的数据及相关操作
    /// </summary>
    public class SpinCoterParam : BaseModel
    {

        /// <summary>
        /// 旋涂仪执行阶段
        /// </summary>
        public string Stage { get; set; } = string.Empty;

        /// <summary>
        /// 旋涂仪旋涂速度
        /// </summary>
        public int? Speed { get; set; }

        /// <summary>
        /// 旋涂仪旋涂时间
        /// </summary>
        public int? Time { get; set; }

        /// <summary>
        /// 旋涂仪旋涂加速度
        /// </summary>
        public int? Acc { get; set; }

    }
}
