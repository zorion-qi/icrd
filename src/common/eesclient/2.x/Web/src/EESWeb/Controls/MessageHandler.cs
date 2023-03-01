using System;
using System.Xml;
using System.Web;

namespace BISTel.PeakPerformance.Web.EES.Controls
{
    /// <summary>
    /// Web 관련 Message Handler입니다.
    /// </summary>
    public class MessageHandler
    {
        private XmlDocument m_doc;

        public MessageHandler()
        {
            m_doc = new XmlDocument();


            //search application name from configuration.xml
            string path = HttpContext.Current.Request.ApplicationPath; //가상디렉토리
            string vpath = HttpContext.Current.Server.MapPath(path);  //가상디렉토리의 물리적 경로
            string xmlFile = string.Empty;

            XmlDocument doc = new XmlDocument();
            doc.Load(vpath + @"\Configuration\Configuration.xml");
            XmlNodeList nodesFile = doc.SelectNodes("/configuration/general/multi_language_data_path/file");

            XmlNode xmlNode = doc.SelectSingleNode("/configuration/general/language");
            string lang = xmlNode.InnerXml.Trim();
            //search application name from configuration.xml


            foreach (XmlNode node in nodesFile)
            {
                if (lang == node.Attributes["name"].Value)
                {
                    xmlFile = vpath + @"\MultiLanguage\" + node.Attributes["filename"].Value;
                    break;
                }
            }
            m_doc.Load(xmlFile);
        }

        /// <summary>
        ///	Code를 넣으면 class생성시 Setting한 Language에 해당 하는 Message를 반환합니다.
        /// </summary>
        /// <param name="code">Message Code를 나타냅니다.</param>
        /// <returns>Message를 반환합니다.</returns>
        public string GetMessage(string code)
        {
            string strReturn = code;
            string xPath = String.Format("/multilanguage/message/code[@name='{0}']", code.ToUpper());
            XmlNode node = m_doc.SelectSingleNode(xPath);
            if (node != null)
            {
                strReturn = node.InnerText;
            }
            return strReturn;
        }


        /// <summary>
        ///	Code를 넣으면 class생성시 Setting한 Language에 해당 하는 Message를 반환합니다.
        /// </summary>
        /// <param name="code">Message Code를 나타냅니다.</param>
        /// <returns>Message를 반환합니다.</returns>
        public string GetVariable(string code)
        {
            string strReturn = code;
            string xPath = String.Format("/multilanguage/variable/code[@name='{0}']", code.ToUpper());
            XmlNode node = m_doc.SelectSingleNode(xPath);
            if (node != null)
            {
                strReturn = node.InnerText;
            }
            return strReturn;
        }
    }
}
