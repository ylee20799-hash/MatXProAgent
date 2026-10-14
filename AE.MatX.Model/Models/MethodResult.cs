namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    MethodResult
    ///功能描述:  封装方法结果的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装方法结果的数据及相关操作
    /// </summary>
    public class MethodResult<T>
    {
        /// <summary>
        /// 获取或设置数据
        /// </summary>
        public T Data { get; }
        /// <summary>
        /// 获取或设置消息
        /// </summary>
        public string Msg { get; }
        /// <summary>
        /// 获取或设置是否成功
        /// </summary>
        public bool IsSuccessful { get; }
        /// <summary>
        /// 获取或设置代码
        /// </summary>
        public int Code { get; }


        /// <summary>
        /// 初始化方法结果的新实例
        /// </summary>
        /// <param name="isSuccessful">是否成功</param>
        /// <param name="msg">消息</param>
        /// <param name="data">数据</param>
        /// <param name="code">代码</param>
        private MethodResult(bool isSuccessful, string msg, T data, int code)
        {
            Data = data;
            Msg = msg ?? string.Empty;
            IsSuccessful = isSuccessful;
            Code = code;
        }

        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="data">数据</param>
        /// <param name="message">消息</param>
        /// <param name="code">代码</param>
        public static MethodResult<T> Success(T data = default, string message = "", int code = 0)
        {
            return new MethodResult<T>(true, message, data, code);
        }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="code">代码</param>
        public static MethodResult<T> Fail(string message = "", int code = 0)
        {
            return new MethodResult<T>(false, message, default, code);
        }
    }

    /*****************************************************************************
    ///类名称:    MotionErrorCodes
    ///功能描述:  封装运动错误代码的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装运动错误代码的数据及相关操作
    /// </summary>
    public static class MotionErrorCodes
    {
        /// <summary>
        /// 保存位置超时时间
        /// </summary>
        public const int PositionTimeout = 10001;
        /// <summary>
        /// 保存已回撤目标安全高度
        /// </summary>
        public const int RetractedToSafeHeight = 10002;
    }
}
