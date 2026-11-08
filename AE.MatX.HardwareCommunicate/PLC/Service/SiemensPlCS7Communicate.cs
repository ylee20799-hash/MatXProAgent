#region Old
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using HslCommunication.Profinet.Siemens;

namespace AE.MatX.HardwareCommunicate.PLC.Service
{
    /*****************************************************************************
    ///类名称:    SiemensPlCS7Communicate
    ///功能描述:  提供西门子参数列表片选7通信的通信操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供西门子参数列表片选7通信的通信操作
    /// </summary>
    public class SiemensPlCS7Communicate
    {
        /// <summary>
        /// 获取或设置西门子状态7网络
        /// </summary>
        SiemensS7Net SiemensS7Net { get; set; }
        /// <summary>
        /// 初始化西门子参数列表片选7通信的新实例
        /// </summary>
        public SiemensPlCS7Communicate()
        {
            SiemensS7Net = new SiemensS7Net(SiemensPLCS.S1500, "192.168.0.100")
            {
                ConnectTimeOut = 3000,
                ReceiveTimeOut = 3000
            };
            try
            {
                var result = SiemensS7Net.ConnectServer();
                if (!result.IsSuccess)
                {
                    MyLogHelper.Error($"PLC S7连接192.168.0.100失败，错误码{result.ErrorCode}: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                MyLogHelper.Error($"PLC S7连接192.168.0.100失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="dbvalue">数据库值</param>
        /// <param name="value">值</param>
        public MethodResult<bool> Send(string dbvalue, bool value)
        {
           
            Thread.Sleep(20);
            var writeResult = SiemensS7Net.Write(dbvalue, value);
            if (writeResult.IsSuccess)
            {
                MyLogHelper.Info($"{dbvalue}:{value}");
                return MethodResult<bool>.Success();
            }
            else
            {
                return MethodResult<bool>.Fail($"PLC S7写入{dbvalue}失败: {writeResult.Message}", writeResult.ErrorCode);
            }
            //SiemensS7Net.Write(dbvalue, value);

        }
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="dbvalue">数据库值</param>
        /// <param name="value">值</param>
        public MethodResult<bool> Send(string dbvalue, int value)
        {
            MyLogHelper.Info($"{dbvalue}:{value}");
            Thread.Sleep(20);
            var writeResult = SiemensS7Net.Write(dbvalue, value);
            if (writeResult.IsSuccess)
            {
                return MethodResult<bool>.Success();
            }
            else
            {
                return MethodResult<bool>.Fail($"PLC S7写入{dbvalue}失败: {writeResult.Message}", writeResult.ErrorCode);
            }
        }
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="dbvalue">数据库值</param>
        /// <param name="value">值</param>
        public MethodResult<bool> Send(string dbvalue,  Int16 value)
        {
            MyLogHelper.Info($"{dbvalue}:{value}");
            Thread.Sleep(20);
            var writeResult = SiemensS7Net.Write(dbvalue, value);
            if (writeResult.IsSuccess)
            {
                return MethodResult<bool>.Success();
            }
            else
            {
                return MethodResult<bool>.Fail($"PLC S7写入{dbvalue}失败: {writeResult.Message}", writeResult.ErrorCode);
            }
            SiemensS7Net.Write(dbvalue, value);
            MyLogHelper.Info($"{dbvalue}:{value}");
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="dbvalue">数据库值</param>
        /// <param name="value">值</param>
        public MethodResult<bool> Send(string dbvalue, float value)
        {
            MyLogHelper.Info($"{dbvalue}:{value}");
            Thread.Sleep(20);
            var writeResult = SiemensS7Net.Write(dbvalue, value);
            if (writeResult.IsSuccess)
            {
                return MethodResult<bool>.Success();
            }
            else
            {
                return MethodResult<bool>.Fail($"PLC S7写入{dbvalue}失败: {writeResult.Message}", writeResult.ErrorCode);
            }
            SiemensS7Net.Write(dbvalue, value);
            MyLogHelper.Info($"{dbvalue}:{value}");
        }

        /// <summary>
        /// 读取
        /// </summary>
        /// <param name="dbvalue">数据库值</param>
        public MethodResult<float> Read(string dbvalue)
        {
            MyLogHelper.Info($"{dbvalue}");
            var readResult = SiemensS7Net.ReadFloat(dbvalue);
            if (readResult.IsSuccess)
            {
                return MethodResult<float>.Success(readResult.Content);
            }
            else
                return MethodResult<float>.Fail($"PLC S7读取{dbvalue}失败: {readResult.Message}", readResult.ErrorCode);
        }

        /// <summary>
        /// 读取布尔值
        /// </summary>
        /// <param name="dbvalue">数据库值</param>
        public MethodResult<bool> ReadBool(string dbvalue)
        {
            MyLogHelper.Info($"{dbvalue}");
            var readResult = SiemensS7Net.ReadBool(dbvalue);
            if (readResult.IsSuccess)
            {
                return MethodResult<bool>.Success(readResult.Content);
            }
            else
                return MethodResult<bool>.Fail($"PLC S7读取{dbvalue}失败: {readResult.Message}", readResult.ErrorCode);
        }
    }
}
#endregion

//using AE.MatX.Common.Helper;
//using AE.MatX.Model.Models;
//using HslCommunication;
//using HslCommunication.Profinet.Siemens;
//using System;
//using System.Threading;
//using System.Threading.Tasks;

//namespace AE.MatX.HardwareCommunicate.PLC.Service
//{
//    public class SiemensPlCS7Communicate : IDisposable
//    {
//        private readonly SiemensS7Net _plc;
//        private readonly SemaphoreSlim _locker = new SemaphoreSlim(1, 1);



//        public SiemensPlCS7Communicate(
//            string ip = "192.168.1.100",
//            SiemensPLCS plcType = SiemensPLCS.S1500)
//        {
//            _plc = new SiemensS7Net(plcType, ip)
//            {
//                ConnectTimeOut = 3000
//            };

//            var result = _plc.ConnectServer();
//            if (!result.IsSuccess)
//            {
//                throw new Exception($"PLC 连接失败：{result.Message}");
//            }

//            MyLogHelper.Info($"PLC 已连接：{ip}");
//        }

//        #region ====== Write ======

//        public MethodResult<bool> Send(string address, bool value)
//            => WriteInternal(() => _plc.Write(address, value), address, value);

//        public MethodResult<bool> Send(string address, int value)
//            => WriteInternal(() => _plc.Write(address, value), address, value);

//        public MethodResult<bool> Send(string address, float value)
//            => WriteInternal(() => _plc.Write(address, value), address, value);

//        public async Task<MethodResult<bool>> SendAsync(string address, bool value)
//            => await WriteInternalAsync(() => _plc.WriteAsync(address, value), address, value);

//        public async Task<MethodResult<bool>> SendAsync(string address, int value)
//            => await WriteInternalAsync(() => _plc.WriteAsync(address, value), address, value);

//        public async Task<MethodResult<bool>> SendAsync(string address, float value)
//            => await WriteInternalAsync(() => _plc.WriteAsync(address, value), address, value);

//        #endregion

//        #region ====== Read ======

//        public MethodResult<float> ReadFloat(string address)
//            => ReadInternal(() => _plc.ReadFloat(address), address);
//        public MethodResult<Int16> ReadInt(string address)
//           => ReadInternal(() => _plc.ReadInt16(address), address);
//        public MethodResult<bool> ReadBool(string address)
//            => ReadInternal(() => _plc.ReadBool(address), address);

//        public async Task<MethodResult<float>> ReadFloatAsync(string address)
//            => await ReadInternalAsync(() => _plc.ReadFloatAsync(address), address);

//        public async Task<MethodResult<bool>> ReadBoolAsync(string address)
//            => await ReadInternalAsync(() => _plc.ReadBoolAsync(address), address);

//        #endregion

//        #region ====== Internal ======

//        private MethodResult<bool> WriteInternal<T>(
//            Func<OperateResult> writeFunc,
//            string address,
//            T value)
//        {
//            try
//            {
//                MyLogHelper.Info($"PLC Write -> {address} = {value}");
//                var result = writeFunc();
//                return result.IsSuccess
//                    ? MethodResult<bool>.Success()
//                    : MethodResult<bool>.Fail(result.Message);
//            }
//            catch (Exception ex)
//            {
//                MyLogHelper.Error(ex.ToString());
//                return MethodResult<bool>.Fail(ex.Message);
//            }
//        }

//        private async Task<MethodResult<bool>> WriteInternalAsync<T>(
//            Func<Task<OperateResult>> writeFunc,
//            string address,
//            T value)
//        {
//            await _locker.WaitAsync();
//            try
//            {
//                MyLogHelper.Info($"PLC WriteAsync -> {address} = {value}");
//                var result = await writeFunc();
//                return result.IsSuccess
//                    ? MethodResult<bool>.Success()
//                    : MethodResult<bool>.Fail(result.Message);
//            }
//            catch (Exception ex)
//            {
//                MyLogHelper.Error(ex.ToString());
//                return MethodResult<bool>.Fail(ex.Message);
//            }
//            finally
//            {
//                _locker.Release();
//            }
//        }

//        private MethodResult<T> ReadInternal<T>(
//            Func<OperateResult<T>> readFunc,
//            string address)
//        {
//            try
//            {
//                var result = readFunc();
//                MyLogHelper.Info($"PLC Read -> {address} = {result.Content}");
//                return result.IsSuccess
//                    ? MethodResult<T>.Success(result.Content)
//                    : MethodResult<T>.Fail(result.Message);
//            }
//            catch (Exception ex)
//            {
//                MyLogHelper.Error(ex.ToString());
//                return MethodResult<T>.Fail(ex.Message);
//            }
//        }

//        private async Task<MethodResult<T>> ReadInternalAsync<T>(
//            Func<Task<OperateResult<T>>> readFunc,
//            string address)
//        {
//            await _locker.WaitAsync();
//            try
//            {
//                var result = await readFunc();
//                MyLogHelper.Info($"PLC ReadAsync -> {address} = {result.Content}");
//                return result.IsSuccess
//                    ? MethodResult<T>.Success(result.Content)
//                    : MethodResult<T>.Fail(result.Message);
//            }
//            catch (Exception ex)
//            {
//                MyLogHelper.Error(ex.ToString());
//                return MethodResult<T>.Fail(ex.Message);
//            }
//            finally
//            {
//                _locker.Release();
//            }
//        }

//        #endregion

//        public void Dispose()
//        {
//            _plc?.ConnectClose();
//            _locker?.Dispose();
//            MyLogHelper.Info("PLC 已断开");
//        }
//    }

