using System;
using System.Xml;

namespace EESDataManager
{
    public class Global
    {
        public static XmlDocument xServerDOM = new XmlDocument();
        public static XmlDocument xLocalDOM = new XmlDocument();

        public static string localDownloadConfigName = "EESDataManagerConfig.xml";

        public static string UsingLocalDLL = "true";
        public static string downLoadRoot = @"C:\ManifestFileCheck\EES";
        public static string webServerRoot = @"http://localhost/EES";
        public static string localFileName = "EESManifest.manifest";
        public static string downLoadFileName = "EESManifest.Server.manifest";
        public static string diffFileName = "ManifestDiff.xml";
        public static string changedDiffFileName = "ManifestChangedDiff.xml";

        public static string customerUserID = "";
        public static string customerUserPWD = "";

        public static string serverPath = webServerRoot +"/EESManifest.manifest";

        public static string localOriginalPath = downLoadRoot + "\\" + localFileName;
        public static string localDownLoadPath = downLoadRoot + "\\" + downLoadFileName; 

        public static string localDiffGramPath = downLoadRoot + "\\" + diffFileName;
        public static string localChangedDiffGramPath = downLoadRoot + "\\" + changedDiffFileName;

        public static string loggerName = "MAIN_LOG";
    }
}
