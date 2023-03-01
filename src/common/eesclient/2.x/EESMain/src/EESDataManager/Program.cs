using System;
using System.Deployment.Application;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Collections.Specialized;
using System.Web;

namespace EESDataManager
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] arg)
        {
            if (ApplicationDeployment.IsNetworkDeployed && ApplicationDeployment.CurrentDeployment != null)
            {
                string sURL = "";

                string uri = ApplicationDeployment.CurrentDeployment.UpdateLocation.AbsoluteUri;
                sURL = uri.Substring(0, uri.LastIndexOf('/'));

                Global.webServerRoot = sURL;
                Global.serverPath = Global.webServerRoot + "/EESManifest.manifest";


                //MessageBox.Show("Global.webServerRoot = " + sURL);

                Dictionary<string,string> PassData = new Dictionary<string, string>();
                try
                {

                    NameValueCollection nameValueCollection = Program.GetQueryStringParameters();

                    for (int i = 0; i < nameValueCollection.Count; i++)
                    {
                        string sKey = nameValueCollection.GetKey(i);
                        string sValue = nameValueCollection.Get(i);

                        PassData.Add(sKey, sValue);

                        //_IsLinkRun = true;
                    }

                }
                catch (Exception err)
                {


                }

                // deployment version - login Page View
                string ECOMMONVersion = ApplicationDeployment.CurrentDeployment.CurrentVersion.Major.ToString()
                    + "." + ApplicationDeployment.CurrentDeployment.CurrentVersion.Minor.ToString()
                    + "." + ApplicationDeployment.CurrentDeployment.CurrentVersion.Build.ToString()
                    + "." + ApplicationDeployment.CurrentDeployment.CurrentVersion.MinorRevision.ToString();
            }
            else
            {
                if (arg != null
                    && arg.Length >= 2)
                {
                    Global.customerUserID = arg[0];
                    Global.customerUserPWD = arg[1];


                }
                //Global.webServerRoot = "http://192.168.1.202/EES";
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new StartForm_V3(false,"","",null));
        }


        public static NameValueCollection GetQueryStringParameters()
        {
            NameValueCollection nameValueTable = null;

            if (ApplicationDeployment.IsNetworkDeployed)    // if (true)
            {
                nameValueTable = new NameValueCollection();
                if (null != ApplicationDeployment.CurrentDeployment.ActivationUri)  // if (true)
                {
                    string queryString = ApplicationDeployment.CurrentDeployment.ActivationUri.Query; // string queryString = "?funcName=REPORT_GENERAL_SCHEDULE";
                    nameValueTable = HttpUtility.ParseQueryString(queryString);
                }
            }
            return nameValueTable;
        }
    }
}
