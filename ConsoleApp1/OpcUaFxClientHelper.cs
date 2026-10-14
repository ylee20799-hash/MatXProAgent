using Opc.Ua;
using System;
using Opc.Ua.Client;
using System.Threading.Tasks;
using System.Collections.Generic;
/*****************************************************************************
///类名称:    OpcUaClientHelper
///功能描述:  OPC UA客户端帮助类 提供连接、读取、写入、订阅等基本功能
///创建作者:  许飞龙
///创建时间:  2026-10-14
///修改描述:  补充代码注释
///修改作者:  许飞龙
///修改日期:  2026-10-14
///版权所有(c):四川高熵科技有限公司
*****************************************************************************/

/// <summary>
/// OPC UA客户端帮助类
/// 提供连接、读取、写入、订阅等基本功能
/// </summary>
public class OpcUaClientHelper : IDisposable
{
    #region 私有字段
    /// <summary>
    /// 保存应用程序配置
    /// </summary>
    private ApplicationConfiguration _applicationConfig;
    /// <summary>
    /// 保存会话
    /// </summary>
    private Session _session;
    /// <summary>
    /// 保存服务器网址
    /// </summary>
    private string _serverUrl;
    /// <summary>
    /// 保存已释放
    /// </summary>
    private bool _disposed = false;
    /// <summary>
    /// 保存订阅
    /// </summary>
    private List<Subscription> _subscriptions;
    #endregion

    #region 公共属性
    /// <summary>
    /// 获取或设置是否已连接
    /// </summary>
    public bool IsConnected => _session?.Connected == true;
    /// <summary>
    /// 获取或设置会话
    /// </summary>
    public Session Session => _session;
    /// <summary>
    /// 获取或设置服务器网址
    /// </summary>
    public string ServerUrl => _serverUrl;
    /// <summary>
    /// 通知连接状态已变更事件的订阅者
    /// </summary>
    public event Action<bool> ConnectionStatusChanged;
    #endregion

    #region 构造函数
    /// <summary>
    /// 初始化工业数据访问统一架构客户端辅助工具的新实例
    /// </summary>
    /// <param name="serverUrl">服务器网址</param>
    public OpcUaClientHelper(string serverUrl)
    {
        _serverUrl = serverUrl ?? throw new ArgumentNullException(nameof(serverUrl));
        _subscriptions = new List<Subscription>();
        _applicationConfig = CreateApplicationConfiguration();
    }
    #endregion

    #region 配置创建
    /// <summary>
    /// 创建应用程序配置
    /// </summary>
    private ApplicationConfiguration CreateApplicationConfiguration()
    {
        return new ApplicationConfiguration()
        {
            ApplicationName = "MyOpcUaClient",
            ApplicationType = ApplicationType.Client,
            ApplicationUri = Utils.Format(@"urn:{0}:MyOpcUaClient", System.Net.Dns.GetHostName()),

            SecurityConfiguration = new SecurityConfiguration()
            {
                ApplicationCertificate = new CertificateIdentifier()
                {
                    StoreType = @"Directory",
                    StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\MachineDefault"
                },
                TrustedPeerCertificates = new CertificateTrustList()
                {
                    StoreType = @"Directory",
                    StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\UA Applications"
                },
                AutoAcceptUntrustedCertificates = true
            },

            ClientConfiguration = new ClientConfiguration()
            {
                DefaultSessionTimeout = 60000
            },

            // 添加传输配额配置
            TransportQuotas = new TransportQuotas()
            {
                OperationTimeout = 60000,
                MaxStringLength = int.MaxValue,
                MaxByteStringLength = int.MaxValue,
                MaxMessageSize = 4194304
            }
        };
    }
    #endregion

    #region 连接管理
    /// <summary>
    /// 连接异步
    /// </summary>
    /// <param name="userIdentity">用户标识</param>
    public async Task<bool> ConnectAsync(UserIdentity userIdentity = null)
    {
        try
        {
            if (IsConnected)
            {
                Console.WriteLine("已经连接到服务器");
                return true;
            }

            Console.WriteLine($"正在连接到OPC UA服务器: {_serverUrl}");

            // 验证配置
            await _applicationConfig.Validate(ApplicationType.Client);

            // 发现端点 - 添加错误处理
            var selectedEndpoint = CoreClientUtils.SelectEndpoint(
                _serverUrl,
                useSecurity: false,
                operationTimeout: 15000);

            Console.WriteLine($"选择的端点: {selectedEndpoint.EndpointUrl}");

            // 创建端点配置
            var endpointConfiguration = EndpointConfiguration.Create(_applicationConfig);
            var endpoint = new ConfiguredEndpoint(null, selectedEndpoint, endpointConfiguration);

            // 创建会话 - 使用正确的异步方法
            var session = await Session.Create(
                _applicationConfig,
                endpoint,
                updateBeforeConnect: true,  // 改为true以更新端点信息
                checkDomain: false,
                sessionName: _applicationConfig.ApplicationName,
                sessionTimeout: (uint)_applicationConfig.ClientConfiguration.DefaultSessionTimeout,
                userIdentity ?? new UserIdentity(),
                preferredLocales: null);

            _session = session;

            // 注册事件
            _session.KeepAlive += OnKeepAlive;

            Console.WriteLine($"成功连接到OPC UA服务器: {_serverUrl}");
            ConnectionStatusChanged?.Invoke(true);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"连接失败: {ex.Message}");
            ConnectionStatusChanged?.Invoke(false);
            return false;
        }
    }

    /// <summary>
    /// 断开通信连接
    /// </summary>
    public void Disconnect()
    {
        try
        {
            // 先取消所有订阅
            foreach (var subscription in _subscriptions.ToArray())  // 使用ToArray避免修改集合
            {
                try
                {
                    subscription?.Delete(true);
                    subscription?.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"取消订阅时出错: {ex.Message}");
                }
            }
            _subscriptions.Clear();

            // 关闭会话
            if (_session != null)
            {
                _session.KeepAlive -= OnKeepAlive;
                _session.Close();
                _session.Dispose();
                _session = null;
            }

            Console.WriteLine("已断开与OPC UA服务器的连接");
            ConnectionStatusChanged?.Invoke(false);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"断开连接时出错: {ex.Message}");
        }
    }
    #endregion

    #region 数据读取操作 - 修复版
    /// <summary>
    /// 读取值异步
    /// </summary>
    /// <param name="nodeId">节点标识</param>
    public async Task<object> ReadValueAsync(string nodeId)
    {
        if (!IsConnected)
            throw new InvalidOperationException("未连接到OPC UA服务器");

        try
        {
            // 修复：正确创建NodeId
            var readValueId = new ReadValueId()
            {
                NodeId = new NodeId(nodeId),  // 修复这里
                AttributeId = Attributes.Value
            };

            var result = await Task.Run(() =>
            {
                DataValueCollection results;
                DiagnosticInfoCollection diagnosticInfos;

                var responseHeader = _session.Read(
                    requestHeader: null,
                    maxAge: 0,
                    timestampsToReturn: TimestampsToReturn.Both,
                    nodesToRead: new ReadValueIdCollection { readValueId },
                    out results,
                    out diagnosticInfos);

                return (results, diagnosticInfos);
            });

            if (result.results.Count > 0 && StatusCode.IsGood(result.results[0].StatusCode))
            {
                var dataValue = result.results[0];
                Console.WriteLine($"读取成功: {nodeId} = {dataValue.Value}");
                return dataValue.Value;
            }
            else
            {
                var statusCode = result.results.Count > 0 ? result.results[0].StatusCode : StatusCodes.Bad;
                Console.WriteLine($"读取失败: {nodeId}, 状态码: {statusCode}");
                return null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"读取节点 {nodeId} 时出错: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 读取值异步
    /// </summary>
    /// <param name="nodeIds">节点标识</param>
    public async Task<Dictionary<string, object>> ReadValuesAsync(IEnumerable<string> nodeIds)
    {
        var results = new Dictionary<string, object>();

        if (!IsConnected)
            throw new InvalidOperationException("未连接到OPC UA服务器");

        var nodeList = nodeIds as IList<string> ?? nodeIds.ToList();
        if (!nodeList.Any())
            return results;

        try
        {
            var nodesToRead = new ReadValueIdCollection();

            foreach (var nodeId in nodeList)
            {
                nodesToRead.Add(new ReadValueId()
                {
                    NodeId = new NodeId(nodeId),  // 修复这里
                    AttributeId = Attributes.Value
                });
            }

            var response = await Task.Run(() =>
            {
                DataValueCollection dataValues;
                DiagnosticInfoCollection diagnosticInfos;

                var responseHeader = _session.Read(
                    requestHeader: null,
                    maxAge: 0,
                    timestampsToReturn: TimestampsToReturn.Both,
                    nodesToRead: nodesToRead,
                    out dataValues,
                    out diagnosticInfos);

                return (dataValues, diagnosticInfos);
            });

            for (int i = 0; i < nodeList.Count; i++)
            {
                var nodeId = nodeList[i];
                if (i < response.dataValues.Count && StatusCode.IsGood(response.dataValues[i].StatusCode))
                {
                    results[nodeId] = response.dataValues[i].Value;
                }
                else
                {
                    results[nodeId] = null;
                    var statusCode = i < response.dataValues.Count ? response.dataValues[i].StatusCode : StatusCodes.Bad;
                    Console.WriteLine($"读取失败: {nodeId}, 状态码: {statusCode}");
                }
            }

            var successCount = results.Count(r => r.Value != null);
            Console.WriteLine($"批量读取完成: 成功 {successCount}/{nodeList.Count}");
            return results;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"批量读取节点时出错: {ex.Message}");
            foreach (var nodeId in nodeList)
            {
                results[nodeId] = null;
            }
            return results;
        }
    }
    #endregion

    #region 数据写入操作 - 修复版
    /// <summary>
    /// 写入值异步
    /// </summary>
    /// <param name="nodeId">节点标识</param>
    /// <param name="value">值</param>
    public async Task<bool> WriteValueAsync(string nodeId, object value)
    {
        if (!IsConnected)
            throw new InvalidOperationException("未连接到OPC UA服务器");

        try
        {
            var writeValue = new WriteValue()
            {
                NodeId = new NodeId(nodeId),  // 修复这里
                AttributeId = Attributes.Value,
                Value = new DataValue(new Variant(value))
            };

            var result = await Task.Run(() =>
            {
                StatusCodeCollection statusCodes;
                DiagnosticInfoCollection diagnosticInfos;

                var responseHeader = _session.Write(
                    requestHeader: null,
                    nodesToWrite: new WriteValueCollection { writeValue },
                    out statusCodes,
                    out diagnosticInfos);

                return statusCodes;
            });

            if (result.Count > 0 && StatusCode.IsGood(result[0]))
            {
                Console.WriteLine($"写入成功: {nodeId} = {value}");
                return true;
            }
            else
            {
                var statusCode = result.Count > 0 ? result[0] : StatusCodes.Bad;
                Console.WriteLine($"写入失败: {nodeId}, 状态码: {statusCode}");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"写入节点 {nodeId} 时出错: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 写入值异步
    /// </summary>
    /// <param name="values">值</param>
    public async Task<Dictionary<string, bool>> WriteValuesAsync(Dictionary<string, object> values)
    {
        var results = new Dictionary<string, bool>();

        if (!IsConnected)
            throw new InvalidOperationException("未连接到OPC UA服务器");

        if (values == null || values.Count == 0)
            return results;

        try
        {
            var nodesToWrite = new WriteValueCollection();

            foreach (var kvp in values)
            {
                nodesToWrite.Add(new WriteValue()
                {
                    NodeId = new NodeId(kvp.Key),  // 修复这里
                    AttributeId = Attributes.Value,
                    Value = new DataValue(new Variant(kvp.Value))
                });
            }

            var response = await Task.Run(() =>
            {
                StatusCodeCollection statusCodes;
                DiagnosticInfoCollection diagnosticInfos;

                var responseHeader = _session.Write(
                    requestHeader: null,
                    nodesToWrite: nodesToWrite,
                    out statusCodes,
                    out diagnosticInfos);

                return statusCodes;
            });

            int index = 0;
            foreach (var kvp in values)
            {
                if (index < response.Count && StatusCode.IsGood(response[index]))
                {
                    results[kvp.Key] = true;
                }
                else
                {
                    results[kvp.Key] = false;
                    var statusCode = index < response.Count ? response[index] : StatusCodes.Bad;
                    Console.WriteLine($"写入失败: {kvp.Key}, 状态码: {statusCode}");
                }
                index++;
            }

            var successCount = results.Count(r => r.Value);
            Console.WriteLine($"批量写入完成: 成功 {successCount}/{values.Count}");
            return results;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"批量写入节点时出错: {ex.Message}");
            foreach (var kvp in values)
            {
                results[kvp.Key] = false;
            }
            return results;
        }
    }
    #endregion

    #region 订阅功能
    /// <summary>
    /// 创建订阅以监控节点值的变化
    /// </summary>
    /// <param name="nodeId">要监控的节点ID</param>
    /// <param name="publishingInterval">发布间隔（毫秒）</param>
    /// <param name="valueChangedCallback">值变化时的回调函数</param>
    /// <returns>订阅对象</returns>
    public async Task<Subscription> SubscribeAsync(string nodeId, int publishingInterval = 1000,
        Action<string, object, DateTime> valueChangedCallback = null)
    {
        if (!IsConnected)
            throw new InvalidOperationException("未连接到OPC UA服务器");

        try
        {
            // 创建订阅
            var subscription = new Subscription(_session.DefaultSubscription)
            {
                DisplayName = "Subscription_" + Guid.NewGuid(),
                PublishingInterval = publishingInterval,
                KeepAliveCount = 10,
                LifetimeCount = 100,
                MaxNotificationsPerPublish = 1000,
                PublishingEnabled = true,
                Priority = 1
            };

            // 创建监控项
            var monitoredItem = new MonitoredItem(subscription.DefaultItem)
            {
                DisplayName = nodeId,
                StartNodeId = new NodeId(nodeId),
                AttributeId = Attributes.Value,
                SamplingInterval = publishingInterval,
                QueueSize = 1,
                DiscardOldest = true
            };

            // 注册值变化事件
            monitoredItem.Notification += (item, e) =>
            {
                if (e.NotificationValue is MonitoredItemNotification notification)
                {
                    var value = notification.Value.Value;
                    var timestamp = notification.Value.SourceTimestamp;
                    valueChangedCallback?.Invoke(nodeId, value, timestamp);
                }
            };

            // 添加监控项到订阅
            subscription.AddItem(monitoredItem);

            // 将订阅添加到会话
            _session.AddSubscription(subscription);

            // 创建订阅
            subscription.Create();

            _subscriptions.Add(subscription);

            Console.WriteLine($"已创建订阅监控节点: {nodeId}，间隔: {publishingInterval}ms");
            return subscription;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"创建订阅失败: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 取消订阅
    /// </summary>
    /// <param name="subscription">要取消的订阅对象</param>
    public async Task UnsubscribeAsync(Subscription subscription)
    {
        if (subscription != null && _subscriptions.Contains(subscription))
        {
            try
            {
                subscription.Delete(true);
                _subscriptions.Remove(subscription);
                subscription.Dispose();
                Console.WriteLine("订阅已取消");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"取消订阅时出错: {ex.Message}");
            }
        }
    }
    #endregion

    #region 事件处理
    /// <summary>
    /// 处理保持存活事件
    /// </summary>
    /// <param name="session">会话</param>
    /// <param name="e">事件的附加数据</param>
    private void OnKeepAlive(Session session, KeepAliveEventArgs e)
    {
        if (e.Status != null && ServiceResult.IsNotGood(e.Status))
        {
            Console.WriteLine($"连接状态不佳: {e.Status}");
            ConnectionStatusChanged?.Invoke(false);

            // 自动重连逻辑可以在这里添加
        }
    }
    #endregion

    #region 资源释放
    /// <summary>
    /// 释放对象占用的资源
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// 释放对象占用的资源
    /// </summary>
    /// <param name="disposing">释放中</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                Disconnect();
            }
            _disposed = true;
        }
    }
    #endregion
}
