using System.Xml;

namespace AE.MatX.Utility
{
    /*****************************************************************************
    ///类名称:    ConfigHelper
    ///功能描述:  App配置文件操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// App配置文件操作
    /// </summary>
    public static class ConfigHelper
    {
        /// <summary>
        /// 添加Config文件的AppSettings节点
        /// </summary>
        /// <param name="configPath">config文件全路径</param>
        /// <param name="keyContent">key的内容</param>
        /// <param name="valueContent">value的内容</param>
        /// <param name="comment">add的备注</param>
        /// <returns>是否添加成功</returns>
        public static bool AddAppSettingsNode(string configPath, string keyContent, string valueContent, string comment = "")
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                //加载配置文件
                doc.Load(configPath);
                XmlNode recorders = doc.SelectSingleNode("configuration/appSettings");
                if (recorders != null)
                {
                    XmlElement xmlElement = recorders as XmlElement;
                    foreach (XmlNode childNode in xmlElement.ChildNodes)
                    {
                        if (childNode.Name == "add")
                        {
                            string key = childNode.Attributes["key"].Value;
                            if (key == keyContent)
                            {
                                return false;
                            }
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(comment))
                    {
                        var newElementZS = doc.CreateComment(comment);
                        xmlElement.AppendChild(newElementZS);
                    }
                    XmlElement newElement = doc.CreateElement("add");
                    newElement.SetAttribute("key", keyContent);
                    newElement.SetAttribute("value", valueContent);
                    xmlElement.AppendChild(newElement);
                }
                else
                {
                    return false;
                }
                //保存文件
                doc.Save(configPath);
                return true;

            }
            catch (Exception e)
            {
                return false;
            }
        }

        /// <summary>
        /// 设置Config文件的AppSettings节点
        /// </summary>
        /// <param name="configPath">config文件全路径</param>
        /// <param name="keyContent">key的内容</param>
        /// <param name="valueContent">value的内容</param>
        /// <returns>是否添加成功</returns>
        public static bool SetAppSettingsNode(string configPath, string keyContent, string valueContent)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                //加载配置文件
                doc.Load(configPath);
                XmlNode recorders = doc.SelectSingleNode("configuration/appSettings");
                if (recorders != null)
                {
                    XmlElement xmlElement = recorders as XmlElement;
                    foreach (XmlNode childNode in xmlElement.ChildNodes)
                    {
                        if (childNode.Name == "add")
                        {
                            string key = childNode.Attributes["key"].Value;
                            if (key == keyContent)
                            {
                                ((XmlElement)childNode).SetAttribute("value", valueContent);
                                doc.Save(configPath);
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        /// <summary>
        /// 设置Config文件的AppSettings节点
        /// </summary>
        /// <param name="configPath">config文件全路径</param>
        /// <param name="name">key的内容</param>
        /// <returns>是否添加成功</returns>
        public static string GetConnectionStrings(string configPath, string name, out string providerName)
        {
            providerName = "";
            try
            {
                XmlDocument doc = new XmlDocument();

                //加载配置文件
                doc.Load(configPath);
                XmlNode recorders = doc.SelectSingleNode("configuration/connectionStrings");
                if (recorders != null)
                {
                    XmlElement xmlElement = recorders as XmlElement;

                    foreach (XmlNode childNode in xmlElement.ChildNodes)
                    {
                        if (childNode.Name == "add")
                        {

                            string key = childNode.Attributes["name"].Value;

                            if (key == name)
                            {
                                providerName = childNode.Attributes["providerName"].Value;
                                return childNode.Attributes["connectionString"].Value; ;
                            }
                        }
                    }
                }
                return "";
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// 设置Config文件的AppSettings节点
        /// </summary>
        /// <param name="configPath">config文件全路径</param>
        /// <param name="keyContent">key的内容</param>
        /// <param name="valueContent">value的内容</param>
        /// <returns>是否添加成功</returns>
        public static string GetConfigValue(string configPath, string keyContent)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                //加载配置文件
                doc.Load(configPath);
                XmlNode recorders = doc.SelectSingleNode("configuration/appSettings");
                if (recorders != null)
                {
                    XmlElement xmlElement = recorders as XmlElement;

                    foreach (XmlNode childNode in xmlElement.ChildNodes)
                    {
                        if (childNode.Name == "add")
                        {

                            string key = childNode.Attributes["key"].Value;

                            if (key == keyContent)
                            {
                                return childNode.Attributes["value"].Value; ;
                            }
                        }
                    }
                }
                return "";
            }
            catch
            {
                return "";
            }
        }

    }
}
