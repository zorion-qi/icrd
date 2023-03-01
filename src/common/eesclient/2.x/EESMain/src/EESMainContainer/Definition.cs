using BISTel.PeakPerformance.Client.CommonLibrary;

namespace EESMainContainer
{
    public class Definition
    {
        private static bool isLoadConf;

        public static bool _UseAuthority = true;
        private static bool _DevelopTimeShowLogin = true;   // configuration.xml에 configuration/custom에 <autologin>true</autologin> 항목으로 옮겼음. 없으면 기본값으로 true
        public static string _URL
        {
            get { return GlobalDefinition.URL; }
            set { GlobalDefinition.URL = value; }
        }


        public static string _DownloadPath
        {
            get { return GlobalDefinition.DownloadPath; }
            set { GlobalDefinition.DownloadPath = value; }
        }


        public static string _Port = "";
        public static SessionData _SessionData
        {
            get { return GlobalDefinition.SessionData;}
            set { GlobalDefinition.SessionData = value; }
        }
        public static LinkedList _Times = new LinkedList();
        public static bool isDevelopExecute()
        {
            return System.Windows.Forms.Application.ExecutablePath.ToUpper().IndexOf(@"BIN\DEBUG\") > 0;
        }

        public static bool DevelopTimeShowLogin
        {
            get
            {
                //if (isLoadConf)
                //    return _DevelopTimeShowLogin;

                //string autologin =
                //    BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.GeneralExtions.ContainsKey(
                //        "autologin")
                //        ? BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.GeneralExtions["autologin"
                //              ]
                //        : string.Empty;
                //_DevelopTimeShowLogin = string.IsNullOrEmpty(autologin) ? true : !bool.Parse(autologin)
                _DevelopTimeShowLogin = true; // !Configuration.Instance.Container.AutoLogIn;
                isLoadConf = true;

                return _DevelopTimeShowLogin;
            }
        }

        //++ Login, Page Hit View용 Application Name
        public static string _ApplicationName = "ALL";

    }
}
