using NLog;
using AE.MatX.Model;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;

namespace AE.MatX.Common.Helper
{
    /*****************************************************************************
    ///类名称:    MyLogHelper
    ///功能描述:  提供当前日志辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供当前日志辅助工具的辅助操作
    /// </summary>
    public class MyLogHelper
    {
        /// <summary>
        /// 保存添加测试日志
        /// </summary>
        public static Action<string> AddTestLog;
        /// <summary>
        /// 保存日志记录器
        /// </summary>
        private static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        /// <summary>
        /// 保存设备日志记录器
        /// </summary>
        private static readonly Logger DeviceLogger = LogManager.GetLogger("DeviceLogger");
        /// <summary>
        /// 保存通信日志记录器
        /// </summary>
        private static readonly Logger CommunicationLogger = LogManager.GetLogger("CommunicationLogger");
        /// <summary>
        /// 保存脚本日志记录器
        /// </summary>
        private static readonly Logger ScriptLogger = LogManager.GetLogger("ScriptLogger");
        /// <summary>
        /// 保存可编程控制器日志记录器
        /// </summary>
        private static readonly Logger PlcLogger = LogManager.GetLogger("PlcLogger");
        /// <summary>
        /// 调试
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="args">事件参数</param>
        public static void Debug(string msg, params object[] args)
        {
            logger.Debug(msg, args);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Info;
            //Messenger.Default.Send(MessageModel, "logMessage");
        }
        /// <summary>
        /// 设备
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="deviceId">设备标识</param>
        /// <param name="loggerType">日志记录器类型</param>
        /// <param name="isShow">是否显示</param>
        public static void Device(string msg, string deviceId, LoggerTypeEnum loggerType = LoggerTypeEnum.Info, bool isShow = true)
        {
            LogLevel level = LogLevel.Debug;
            TipType tipType = TipType.None;
            switch (loggerType)
            {
                case LoggerTypeEnum.Success:
                    tipType = TipType.Friendly;
                    level = LogLevel.Info;
                    break;
                case LoggerTypeEnum.Info:
                    level = LogLevel.Info;
                    tipType = TipType.None;
                    break;
                case LoggerTypeEnum.Warning:
                    level = LogLevel.Warn;
                    break;
                case LoggerTypeEnum.Error:
                    level = LogLevel.Error;
                    tipType = TipType.Vigilant;
                    if (isShow) DelegateCenter.AddLog?.Invoke(LogType.Exception, $"[{deviceId}]:{msg}", tipType);
                    break;
            }
            LogEventInfo logEvent = new LogEventInfo(level, "DeviceLogger", $"[{deviceId}]:{msg}");
            DeviceLogger.Log(logEvent);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = loggerType;
            if (isShow) DelegateCenter.AddLog?.Invoke(LogType.Device, $"[{deviceId}]:{msg}", tipType);
            AddTestLog?.Invoke($"[{deviceId}]:{msg}");
        }

        /// <summary>
        /// 通信
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="deviceKey">设备键</param>
        /// <param name="communicateLogType">通信日志类型</param>
        /// <param name="loggerType">日志记录器类型</param>
        public static void Communication(string msg, string deviceKey, CommunicateLogType communicateLogType = CommunicateLogType.Receive, LoggerTypeEnum loggerType = LoggerTypeEnum.Info)
        {
            LogLevel level = LogLevel.Debug;
            switch (loggerType)
            {
                case LoggerTypeEnum.Success:
                case LoggerTypeEnum.Info:
                    level = LogLevel.Info;
                    break;
                case LoggerTypeEnum.Warning:
                    level = LogLevel.Warn;
                    break;
                case LoggerTypeEnum.Error:
                    level = LogLevel.Error;
                    break;
            }
            LogEventInfo logEvent = new LogEventInfo(level, "CommunicationLogger", $"[{deviceKey}|{communicateLogType}]:{msg}");
            CommunicationLogger.Log(logEvent);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = loggerType;
        }
        /// <summary>
        /// 可编程控制器
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="communicateLogType">通信日志类型</param>
        /// <param name="loggerType">日志记录器类型</param>
        public static void Plc(string msg,  CommunicateLogType communicateLogType = CommunicateLogType.Receive, LoggerTypeEnum loggerType = LoggerTypeEnum.Info)
        {
            LogLevel level = LogLevel.Debug;
            switch (loggerType)
            {
                case LoggerTypeEnum.Success:
                case LoggerTypeEnum.Info:
                    level = LogLevel.Info;
                    break;
                case LoggerTypeEnum.Warning:
                    level = LogLevel.Warn;
                    break;
                case LoggerTypeEnum.Error:
                    level = LogLevel.Error;
                    break;
            }
            LogEventInfo logEvent = new LogEventInfo(level, "PlcLogger", $"[{communicateLogType}]:{msg}");
            PlcLogger.Log(logEvent);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = loggerType;
            AddTestLog?.Invoke($"{communicateLogType}:{msg}");
        }
        /// <summary>
        /// 脚本
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="loggerType">日志记录器类型</param>
        /// <param name="isShow">是否显示</param>
        public static void Script(string msg, LoggerTypeEnum loggerType = LoggerTypeEnum.Info, bool isShow = true)
        {
            LogLevel level = LogLevel.Debug;
            TipType tipType = TipType.None;
            switch (loggerType)
            {
                case LoggerTypeEnum.Success:
                    tipType = TipType.Friendly;
                    level = LogLevel.Info;
                    break;
                case LoggerTypeEnum.Info:
                    level = LogLevel.Info;
                    tipType = TipType.None;
                    break;
                case LoggerTypeEnum.Warning:
                    level = LogLevel.Warn;
                    break;
                case LoggerTypeEnum.Error:
                    level = LogLevel.Error;
                    tipType = TipType.Vigilant;
                    DelegateCenter.AddLog(LogType.Exception, msg, tipType);
                    break;
            }
            LogEventInfo logEvent = new LogEventInfo(level, "ScriptLogger", $"{msg}");
            ScriptLogger.Log(logEvent);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = loggerType;
            if (isShow) DelegateCenter.AddLog(LogType.Script, msg, tipType);
        }

        /// <summary>
        /// 调试
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="err">错误</param>
        public static void Debug(string msg, Exception err)
        {
            logger.Debug(msg, err);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Info;
            //Messenger.Default.Send(MessageModel, "logMessage");
        }

        /// <summary>
        /// 信息
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="args">事件参数</param>
        public static void Info(string msg, params object[] args)
        {
            logger.Info(msg, args);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Info;
            //Messenger.Default.Send(MessageModel, "logMessage");
        }

        /// <summary>
        /// 信息
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="err">错误</param>
        public static void Info(string msg, Exception err)
        {
            logger.Info(msg, err);
        }

        /// <summary>
        /// 警告
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="args">事件参数</param>
        public static void Warn(string msg, params object[] args)
        {
            logger.Trace(msg, args);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Warning;
            //Messenger.Default.Send(MessageModel, "logMessage");
        }

        /// <summary>
        /// 警告
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="err">错误</param>
        public static void Warn(string msg, Exception err)
        {
            logger.Trace(msg, err);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Warning;
            // Messenger.Default.Send(MessageModel, "logMessage");
        }

        /// <summary>
        /// 错误
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="args">事件参数</param>
        public static void Error(string msg, params object[] args)
        {
            logger.Error(msg, args);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Error;
            // Messenger.Default.Send(MessageModel, "logMessage");
        }

        /// <summary>
        /// 错误
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="err">错误</param>
        public static void Error(string msg, Exception err)
        {
            logger.Error(msg, err);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Error;
            // Messenger.Default.Send(MessageModel, "logMessage");
        }

        /// <summary>
        /// 严重错误
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="args">事件参数</param>
        public static void Fatal(string msg, params object[] args)
        {
            logger.Fatal(msg, args);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Info;
            //  Messenger.Default.Send(MessageModel, "logMessage");
        }

        /// <summary>
        /// 严重错误
        /// </summary>
        /// <param name="msg">消息</param>
        /// <param name="err">错误</param>
        public static void Fatal(string msg, Exception err)
        {
            logger.Fatal(msg, err);
            MessageModel messageModel = new MessageModel();
            messageModel.Content = msg;
            messageModel.MessageLevel = LoggerTypeEnum.Info;
            //Messenger.Default.Send(MessageModel, "logMessage");
        }

        /// <summary>
        /// 删除指定日期前的日志
        /// </summary>
        /// <param name="time"></param>
        public static void DelLogFile(DateTime time)
        {
            try
            {
                string directorypath = AppDomain.CurrentDomain.BaseDirectory + "Logs";
                if (Directory.Exists(directorypath))
                {
                    DirectoryInfo thisOne = new DirectoryInfo(directorypath);
                    DirectoryInfo[] subDirectories = thisOne.GetDirectories(); //获得目录
                    //删除错误日志
                    if (subDirectories != null)
                    {
                        foreach (DirectoryInfo item in subDirectories)
                        {
                            DateTime filedate = DateTime.Now;
                            DateTime.TryParse(item.Name, out filedate);
                            if (time > filedate)
                            {
                                Directory.Delete(item.FullName, true);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
