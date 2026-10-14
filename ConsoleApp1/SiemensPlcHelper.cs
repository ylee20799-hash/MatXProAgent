using S7.Net;
using System;
using S7.Net.Types;
using TouchSocket.Core;
using TouchSocket.Sockets;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using System.Threading.Tasks;
using System.Collections.Generic;
using String = S7.Net.Types.String;

namespace PLCCommunication.Helper
{
    /*****************************************************************************
    ///类名称:    SiemensPLCHelper
    ///功能描述:  西门子PLC通讯帮助类
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 西门子PLC通讯帮助类
    /// </summary>
    public class SiemensPLCHelper : IDisposable
    {
        #region 私有字段

        /// <summary>
        /// 保存可编程控制器
        /// </summary>
        private Plc _plc;
        /// <summary>
        /// 保存锁定对象
        /// </summary>
        private readonly object _lockObject = new object();
        /// <summary>
        /// 保存已释放
        /// </summary>
        private bool _disposed = false;

        /// <summary>
        /// 保存用于请求取消执行的令牌
        /// </summary>
        private CancellationTokenSource cancellationToken = null;

        /// <summary>
        /// 保存自动任务
        /// </summary>
        private Task autoTask = null;

        #endregion

        #region 属性

        /// <summary>
        /// PLC连接状态
        /// </summary>
        public bool IsConnected => _plc?.IsConnected ?? false;

        /// <summary>
        /// PLC IP地址
        /// </summary>
        public string IPAddress { get; private set; }

        /// <summary>
        /// PLC端口号
        /// </summary>
        public int Port { get; private set; }

        /// <summary>
        /// PLC机架号
        /// </summary>
        public short Rack { get; private set; }

        /// <summary>
        /// PLC插槽号
        /// </summary>
        public short Slot { get; private set; }

        #endregion

        #region 构造函数

        /// <summary>
        /// 初始化西门子PLC帮助类
        /// </summary>
        /// <param name="ipAddress">PLC IP地址</param>
        /// <param name="port">端口号，默认102</param>
        /// <param name="rack">机架号，默认0</param>
        /// <param name="slot">插槽号，默认1</param>
        public SiemensPLCHelper(string ipAddress, int port = 102, short rack = 0, short slot = 1)
        {
            IPAddress = ipAddress;
            Port = port;
            Rack = rack;
            Slot = slot;

            // 创建PLC实例
            _plc = new Plc(CpuType.S71200, ipAddress, port, rack, slot);
        }

        #endregion

        #region 连接管理

        /// <summary>
        /// 连接PLC
        /// </summary>
        /// <returns>连接是否成功</returns>
        public async Task<bool> ConnectAsync()
        {
            try
            {
                if (_plc != null)
                {
                    await Task.Run(() => _plc.Open());
                    return _plc.IsConnected;
                }
                return false;
            }
            catch (Exception ex)
            {
                LogError($"连接PLC失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 断开PLC连接
        /// </summary>
        public void Disconnect()
        {
            try
            {
                _plc?.Close();
            }
            catch (Exception ex)
            {
                LogError($"断开PLC连接失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 重新连接PLC
        /// </summary>
        /// <returns>重新连接是否成功</returns>
        public async Task<bool> ReconnectAsync()
        {
            Disconnect();
            return await ConnectAsync();
        }

        /// <summary>
        /// 启动自动重连任务
        /// </summary>
        /// <param name="sleep">休眠</param>
        /// <param name="connectSucceedHandle">连接成功句柄</param>
        public void AutoReConnectStart(int sleep, Action<string> connectSucceedHandle)
        {
            if (cancellationToken == null)
            {
                cancellationToken = new CancellationTokenSource();
            }
            if (autoTask == null)
            {
                DeviceAutoConnectInfo tcp = new DeviceAutoConnectInfo();
                tcp.Sleep = sleep;
                tcp.Callback = connectSucceedHandle;
                autoTask = AutoReConnect(tcp, cancellationToken.Token);
            }
        }

        /// <summary>
        /// 停止自动重连任务
        /// </summary>
        public async void AutoReConnectStop()
        {
            if (cancellationToken != null)
            {
                cancellationToken.Cancel();
                await autoTask;
                cancellationToken = null;
                autoTask = null;
            }
        }

        #endregion

        #region 数据读取

        /// <summary>
        /// 读取DB块中的数据
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="count">读取字节数</param>
        /// <returns>读取的字节数组</returns>
        public async Task<byte[]> ReadBytesAsync(int dbNumber, int startByteAdr, int count)
        {
            try
            {
                if (!CheckConnection())
                    throw new InvalidOperationException("PLC未连接");

                return await Task.Run(() => _plc.ReadBytes(DataType.DataBlock, dbNumber, startByteAdr, count));
            }
            catch (Exception ex)
            {
                LogError($"读取DB{dbNumber}数据失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 读取单个字节
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <returns>读取的字节值</returns>
        public async Task<byte> ReadByteAsync(int dbNumber, int byteAddress)
        {
            var bytes = await ReadBytesAsync(dbNumber, byteAddress, 1);
            return bytes[0];
        }

        /// <summary>
        /// 读取布尔值
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <param name="bitAddress">位地址(0-7)</param>
        /// <returns>读取的布尔值</returns>
        public async Task<bool> ReadBitAsync(int dbNumber, int byteAddress, byte bitAddress)
        {
            try
            {
                if (!CheckConnection())
                    throw new InvalidOperationException("PLC未连接");

                var result = await Task.Run(() => _plc.Read(DataType.DataBlock, dbNumber, byteAddress, VarType.Bit, 1, bitAddress));
                return (bool)result;
            }
            catch (Exception ex)
            {
                LogError($"读取DB{dbNumber}.DB{byteAddress}.{bitAddress}失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 读取16位整数
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <returns>读取的短整型值</returns>
        public async Task<int> ReadInt16Async(int dbNumber, int byteAddress)
        {
            var bytes = await ReadBytesAsync(dbNumber, byteAddress, 2);
            return DInt.FromByteArray(bytes);
        }

        /// <summary>
        /// 读取32位整数
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <returns>读取的整型值</returns>
        public async Task<uint> ReadInt32Async(int dbNumber, int byteAddress)
        {
            var bytes = await ReadBytesAsync(dbNumber, byteAddress, 4);
            return DWord.FromByteArray(bytes);
        }

        /// <summary>
        /// 读取32位浮点数
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <returns>读取的浮点数值</returns>
        public async Task<float> ReadFloatAsync(int dbNumber, int byteAddress)
        {
            var bytes = await ReadBytesAsync(dbNumber, byteAddress, 4);
            return Real.FromByteArray(bytes);
        }

        /// <summary>
        /// 读取字符串
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <param name="length">字符串长度</param>
        /// <returns>读取的字符串</returns>
        public async Task<string> ReadStringAsync(int dbNumber, int byteAddress, int length)
        {
            var bytes = await ReadBytesAsync(dbNumber, byteAddress, length);
            return String.FromByteArray(bytes);
        }

        #endregion

        #region 数据写入

        /// <summary>
        /// 写入字节数组到DB块
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="value">要写入的字节数组</param>
        /// <returns>写入是否成功</returns>
        public async Task<bool> WriteBytesAsync(int dbNumber, int startByteAdr, byte[] value)
        {
            try
            {
                if (!CheckConnection())
                    throw new InvalidOperationException("PLC未连接");

                await Task.Run(() => _plc.WriteBytes(DataType.DataBlock, dbNumber, startByteAdr, value));
                return true;
            }
            catch (Exception ex)
            {
                LogError($"写入DB{dbNumber}数据失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 写入单个字节
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <param name="value">要写入的字节值</param>
        /// <returns>写入是否成功</returns>
        public async Task<bool> WriteByteAsync(int dbNumber, int byteAddress, byte value)
        {
            return await WriteBytesAsync(dbNumber, byteAddress, new byte[] { value });
        }

        /// <summary>
        /// 写入布尔值
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <param name="bitAddress">位地址(0-7)</param>
        /// <param name="value">要写入的布尔值</param>
        /// <returns>写入是否成功</returns>
        public async Task<bool> WriteBitAsync(int dbNumber, int byteAddress, int bitAddress, bool value)
        {
            try
            {
                if (!CheckConnection())
                    throw new InvalidOperationException("PLC未连接");

                await Task.Run(() => _plc.Write(DataType.DataBlock, dbNumber, byteAddress, value, bitAddress));
                return true;
            }
            catch (Exception ex)
            {
                LogError($"写入DB{dbNumber}.DB{byteAddress}.{bitAddress}失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 写入16位整数
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <param name="value">要写入的短整型值</param>
        /// <returns>写入是否成功</returns>
        public async Task<bool> WriteInt16Async(int dbNumber, int byteAddress, short value)
        {
            var bytes = DInt.ToByteArray(value);
            return await WriteBytesAsync(dbNumber, byteAddress, bytes);
        }

        /// <summary>
        /// 写入32位整数
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <param name="value">要写入的整型值</param>
        /// <returns>写入是否成功</returns>
        public async Task<bool> WriteInt32Async(int dbNumber, int byteAddress, uint value)
        {
            var bytes = DWord.ToByteArray(value);
            return await WriteBytesAsync(dbNumber, byteAddress, bytes);
        }

        /// <summary>
        /// 写入32位浮点数
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <param name="value">要写入的浮点数值</param>
        /// <returns>写入是否成功</returns>
        public async Task<bool> WriteFloatAsync(int dbNumber, int byteAddress, float value)
        {
            var bytes = Real.ToByteArray(value);
            return await WriteBytesAsync(dbNumber, byteAddress, bytes);
        }

        /// <summary>
        /// 写入字符串
        /// </summary>
        /// <param name="dbNumber">DB块编号</param>
        /// <param name="byteAddress">字节地址</param>
        /// <param name="value">要写入的字符串</param>
        /// <param name="length">字符串长度</param>
        /// <returns>写入是否成功</returns>
        public async Task<bool> WriteStringAsync(int dbNumber, int byteAddress, string value, int length)
        {
            var bytes = String.ToByteArray(value, length);
            return await WriteBytesAsync(dbNumber, byteAddress, bytes);
        }

        #endregion

        #region 批量操作

        /// <summary>
        /// 批量读取多个地址的数据
        /// </summary>
        /// <param name="addresses">地址列表</param>
        /// <returns>读取结果字典</returns>
        public async Task<Dictionary<string, object>> ReadMultipleAsync(Dictionary<string, (int db, int address, VarType type, int count)> addresses)
        {
            var results = new Dictionary<string, object>();

            foreach (var kvp in addresses)
            {
                try
                {
                    var (db, address, type, count) = kvp.Value;
                    var result = await Task.Run(() => _plc.Read(DataType.DataBlock, db, address, type, count));
                    results[kvp.Key] = result;
                }
                catch (Exception ex)
                {
                    LogError($"批量读取地址{kvp.Key}失败: {ex.Message}");
                    results[kvp.Key] = null;
                }
            }

            return results;
        }

        /// <summary>
        /// 批量写入多个地址的数据
        /// </summary>
        /// <param name="data">要写入的数据字典</param>
        /// <returns>写入结果</returns>
        public async Task<bool> WriteMultipleAsync(Dictionary<(int db, int address), object> data)
        {
            try
            {
                if (!CheckConnection())
                    throw new InvalidOperationException("PLC未连接");

                foreach (var kvp in data)
                {
                    var (db, address) = kvp.Key;
                    await Task.Run(() => _plc.Write(DataType.DataBlock, db, address, kvp.Value));
                }
                return true;
            }
            catch (Exception ex)
            {
                LogError($"批量写入数据失败: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 检查PLC连接状态
        /// </summary>
        /// <returns>连接是否正常</returns>
        private bool CheckConnection()
        {
            if (_plc == null)
                return false;

            lock (_lockObject)
            {
                try
                {
                    _plc.ReadBytes(DataType.DataBlock, 1, 0, 1);
                    return _plc.IsConnected;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// 记录错误日志
        /// </summary>
        /// <param name="message">错误信息</param>
        private void LogError(string message)
        {
            // 这里可以集成日志框架，如NLog、Log4Net等
            Console.WriteLine($"[PLC Error] {System.DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
        }

        /// <summary>
        /// 自动重新建立通信连接
        /// </summary>
        /// <param name="connectSucceedHandle">连接成功句柄</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        private async Task AutoReConnect(object connectSucceedHandle, CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (connectSucceedHandle is DeviceAutoConnectInfo tcpAutoConnectInfo)
                {
                    try
                    {
                        if (!CheckConnection())
                        {
                            bool b = await ReconnectAsync();
                            if (b) tcpAutoConnectInfo.Callback?.Invoke($"{IPAddress}:{Port}");
                        }
                    }
                    catch
                    {

                    }
                    await Task.Delay(tcpAutoConnectInfo.Sleep);
                }
            }
        }
        #endregion

        #region IDisposable实现

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        /// <param name="disposing">是否正在释放托管资源</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                    Disconnect();
                    _plc?.SafeDispose();
                }

                // 释放非托管资源

                _disposed = true;
            }
        }

        /// <summary>
        /// 析构函数
        /// </summary>
        ~SiemensPLCHelper()
        {
            Dispose(false);
        }

        #endregion
    }
}
