using AE.MatX.Model.Enums;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    LogItemModel
    ///功能描述:  提供日志项模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供日志项模型的模型的数据与状态
    /// </summary>
    public class LogItemModel : BindableBase
    {

        #region 属性

        /// <summary>
        /// 保存日志消息
        /// </summary>
        private string _logMsg;
        /// <summary>
        /// 获取或设置日志消息
        /// </summary>
        public string LogMsg
        {
            get => _logMsg;
            set => SetProperty(ref _logMsg, value);
        }

        /// <summary>
        /// 保存日志类型
        /// </summary>
        private TipType _logTyp;
        /// <summary>
        /// 获取或设置日志类型
        /// </summary>
        public TipType LogTyp
        {
            get => _logTyp;
            set => SetProperty(ref _logTyp, value);
        }

        #endregion

    }
}
