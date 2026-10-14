using SqlSugar;
using AE.MatX.Model;
using AE.MatX.Utility;
using System.Diagnostics;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;

namespace AE.MatX.DataAccess.Dal
{
    /*****************************************************************************
    ///类名称:    DbContext
    ///功能描述:  封装数据库上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装数据库上下文的数据及相关操作
    /// </summary>
    public class DbContext : IMultipleInstance
    {
        /// <summary>
        /// 保存表格加载
        /// </summary>
        private DBAbstract tableLoad;
        /// <summary>
        /// 保存是否初始化
        /// </summary>
        private static bool IsInitialize = true;

        /// <summary>
        /// 数据库类型
        /// </summary>
        public DbType DbType { get; set; }
        /// <summary>
        /// 连接字符串
        /// </summary>
        public string ConnectionString { get; set; }
        /// <summary>
        /// 连接字符串
        /// </summary>
        public string ProviderName { get; set; }
        /// <summary>
        /// 数据库类型
        /// </summary>
        public SqlSugarScope Client { get; set; }

        /// <summary>
        /// 初始化数据库上下文的新实例
        /// </summary>
        public DbContext()
        {
            tableLoad = new DBAbstract();
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            var dbConfigName = ConfigHelper.GetConfigValue(AppSession.Instance.ConfigPath, "DbType");
            var connectionString = ConfigHelper.GetConnectionStrings(AppSession.Instance.ConfigPath, dbConfigName, out string providerName);
            connectionString = connectionString.DecryptWithPassword(AppSession.Instance.AesPassword);
            ConnectionString = connectionString;
            ProviderName = providerName;
            Init(dbConfigName);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="dbConfigName">数据库配置名称</param>
        public void Init(string dbConfigName)
        {

            if (dbConfigName == "sqlite")
            {
                string dbPath = $"{Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName)}\\AppData\\DB";
                if (!Directory.Exists(dbPath))
                {
                    Directory.CreateDirectory(dbPath);
                }
                ConnectionString = $@"Data Source = {dbPath}\{ConnectionString}";
            }
            DbType = GetSugarDbType(ProviderName);

            Client = new SqlSugarScope(new ConnectionConfig()
            {
                DbType = DbType,
                ConnectionString = ConnectionString,
                InitKeyType = InitKeyType.Attribute,
                IsAutoCloseConnection = true,//是否自动关闭连接
                AopEvents = new AopEvents
                {
                    OnLogExecuting = (sql, p) =>
                    {
                        //Console.WriteLine(sql);
                        //Console.WriteLine(string.Join(",",p?.Select(it=>it.ParameterName+":"+it.Value)));
                    }
                }
            });

            //如果不存在创建数据库存在不会重复创建 
            if (IsInitialize)
            {
                Client.DbMaintenance.CreateDatabase();
                //创建表根据实体类CodeFirstTable1     
                MapDbTable();
            }
        }

        /// <summary>
        /// 映射数据库表格
        /// </summary>
        private void MapDbTable()
        {
            List<Type> tables = new List<Type>();
            tables = tableLoad.GetAllTables();
            if (tables.Count > 0)
            {
                foreach (Type table in tables)
                {
                    Client.CodeFirst.InitTables(table);//这样一个表就能成功创建了
                }
            }

            IsInitialize = false;
        }

        /// <summary>
        /// 根据链接字符串的providerName决定那种数据库类型
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        private DbType GetSugarDbType(string providerName)
        {
            DbType dbType = DbType.SqlServer; //默认值
            if (providerName != null)
            {
                //数据库providerName：SqlClient MySqlClient SQLite OracleManaged/OracleClient Npgsql
                if (providerName.EndsWith(".SqlClient", StringComparison.OrdinalIgnoreCase))
                {
                    dbType = DbType.SqlServer;
                }
                else if (providerName.EndsWith(".MySqlClient", StringComparison.OrdinalIgnoreCase))
                {
                    dbType = DbType.MySql;
                }
                else if (providerName.EndsWith(".SQLite", StringComparison.OrdinalIgnoreCase))
                {
                    dbType = DbType.Sqlite;
                }
                else if (providerName.EndsWith("OracleManaged", StringComparison.OrdinalIgnoreCase))
                {
                    dbType = DbType.Oracle;
                }
                else if (providerName.EndsWith(".OracleClient", StringComparison.OrdinalIgnoreCase))
                {
                    dbType = DbType.Oracle;
                }
                else if (providerName.EndsWith("Npgsql", StringComparison.OrdinalIgnoreCase))
                {
                    dbType = DbType.PostgreSQL;
                }
                else if (providerName.EndsWith("Dm", StringComparison.OrdinalIgnoreCase))
                {
                    dbType = DbType.Dm;
                }
            }
            return dbType;
        }


        /// <summary>
        /// 获取或设置是否多个实例
        /// </summary>
        public bool IsMultipleInstance { get; private set; }

        /// <summary>
        /// 切换实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public bool SwitchInstance(InstanceNumber instanceNumber)
        {
            try
            {
                var dbConfigName = ConfigHelper.GetConfigValue(AppSession.Instance.ConfigPath, "DbType");
                switch (instanceNumber)
                {
                    case InstanceNumber.Instance1:
                        {
                            var connectionString = ConfigHelper.GetConnectionStrings(AppSession.Instance.ConfigPath, dbConfigName, out string providerName);
                            connectionString = connectionString.DecryptWithPassword(AppSession.Instance.AesPassword);
                            ConnectionString = connectionString;
                            ProviderName = providerName; break;
                        }

                    case InstanceNumber.Instance2:
                        {
                            var connectionString = ConfigHelper.GetConnectionStrings(AppSession.Instance.ConfigPath, dbConfigName, out string providerName);
                            connectionString = "XYzoXuTeVGunkxXoGL9/EEXehMbv6lPw9Dpurf0rEcVhrsXdblGV/ZdE+dXhmI+Gg6B3y2GjpXSC8Q4IOn3a/O/MC9bwZYPllvbwLmeHLmJa6o03oUNWStwcwBvUPKkLTskAez3qrUK/dKhhiwyEfg==".DecryptWithPassword(AppSession.Instance.AesPassword);
                            ProviderName = providerName;
                            ConnectionString = connectionString;

                        }
                        break;
                }
                Init(dbConfigName);
                ReleaseAction();
                IsMultipleInstance = true;
                return true;
            }
            catch (Exception e)
            {
                MyLogHelper.Error(e.ToString());
                IsMultipleInstance = false;
                return false;
            }
        }

        /// <summary>
        /// 释放动作
        /// </summary>
        public void ReleaseAction()
        {
            try
            {
                DelegateCenter.SwitchInstanceFunc -= SwitchInstance;
            }
            catch (Exception e)
            {

            }

        }
    }
}
