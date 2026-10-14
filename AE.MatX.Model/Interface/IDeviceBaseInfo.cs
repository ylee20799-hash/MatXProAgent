namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IDeviceBase
    ///功能描述:  定义设备基类接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义设备基类接口的操作约定
    /// </summary>
    public interface IDeviceBase
    {
        // 接收回调属性，用于设置和获取接收数据时的回调函数
        /// <summary>
        /// 获取或设置接收数据时的回调
        /// </summary>
        ReceiveCallback ReceiveCallback { get; set; }
        // 连接回调属性，用于设置和获取连接成功时的回调函数
        /// <summary>
        /// 获取或设置连接成功时的回调
        /// </summary>
        ConnectedCallback ConnectedCallback { get; set; }

        // 断开连接回调属性，用于设置和获取断开连接时的回调函数
        /// <summary>
        /// 获取或设置连接关闭时的回调
        /// </summary>
        ClosedCallback ClosedCallback { get; set; }
        /// <summary>
        /// 获取或设置连接失败时的回调
        /// </summary>
        ConnectFailedCallback ConnectFailedCallback { get; set; }

        // Key属性，用于获取当前连接key
        /// <summary>
        /// 获取或设置键
        /// </summary>
        string Key { get; }

        // IsConnect方法，用于检查当前是否已连接
        /// <summary>
        /// 判断通信连接是否已建立
        /// </summary>
        bool IsConnect();

        // Connect方法，尝试建立连接，并返回连接结果
        /// <summary>
        /// 建立通信连接
        /// </summary>
        bool Connect();

        // SendAsync方法，异步发送消息，根据指定的key
        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        void SendAsync(string message, string key = "");

        // Send方法，同步发送消息，根据指定的key
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        void Send(string message, string key = "");

        // SendAsync方法，异步发送字节数组，根据指定的key
        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        void SendAsync(byte[] array, string key = "");

        // Send方法，同步发送字节数组，根据指定的key
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        void Send(byte[] array, string key = "");

        // Disconnect方法，主动断开当前连接
        /// <summary>
        /// 断开通信连接
        /// </summary>
        void Disconnect();

        // Dispose方法，释放当前实例占用的资源
        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        void Dispose();

        // ReConnect方法，尝试重新连接
        /// <summary>
        /// 重新建立通信连接
        /// </summary>
        void ReConnect();

        /// <summary>
        /// 自动重连方法
        /// </summary>
        /// <param name="sleep">检测频率</param>
        /// <param name="connectSucceedHandle">重连成功回调</param>
        void AutoReConnectStart(int sleep, Action<string> connectSucceedHandle);

        // AutoReConnectStop方法，停止自动重连机制
        /// <summary>
        /// 停止自动重连任务
        /// </summary>
        void AutoReConnectStop();
    }

}
