using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace BISTel.PeakPerformance.Web.EES
{
    public partial class ObjectCommander : System.Web.UI.Page
    {
        private string _dllName = "";
        private string _className = "";
		private string _queryXml = "";
		private string _serverName = "";
        private string _sessionXml = "";
        private string _localDirectory = "";
		private string _serverDirectory = "";
        private string _url = "";
        private string _port = "";
        private string _function = "";
        private string _physicalPath = "";
        private string _browserVersion = "";
        private string _clientIP = "";
		private string _applicationName = "";

        protected void Page_Load(object sender, EventArgs e)
        {
			this._applicationName = Session["Application"].ToString();
			this._serverName = Request.ServerVariables.GetValues("SERVER_NAME")[0];
			this._url = "HTTP://" + Request.ServerVariables.GetValues("SERVER_NAME")[0];
			this._port = Request.ServerVariables.GetValues("SERVER_PORT")[0];
			
			string sURL = Request.ServerVariables.GetValues("URL")[0];
			int iPos = sURL.LastIndexOf("/");

			if (iPos > 0)
			{
				sURL = sURL.Substring(0, iPos);
			}

			if (this._port != "80")
			{
				this._url += ":" + this._port + sURL;
			}
			else
			{
				this._url += sURL;
			}

			//웹가상디렉토리에 해당하는 실제 물려적 경로
			this._physicalPath = Request.PhysicalApplicationPath;

			//클라이언트 브라우저 버전
			this._browserVersion = String.Format("{0}.{1}", Context.Request.Browser.Type, Context.Request.Browser.MinorVersion.ToString());

			//클라이언트 IP Address
			this._clientIP = Request.UserHostAddress;

			if (Session[BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA] == null)
			{
				ClientScript.RegisterStartupScript(typeof(string), "logout", "<script>parent.location.href='" + this._url + "/index.aspx';</script>");
			}
			else
			{
				try
				{
					this._dllName = Request["dllname"];
					this._className = Request["classname"];
					this._queryXml = Request["queryxml"];
					this._function = Request["func"];

					if (this._queryXml == null || this._queryXml.Trim().Length == 0)
						this._queryXml = " ";

					BISTel.PeakPerformance.Client.CommonLibrary.SessionData sd = (BISTel.PeakPerformance.Client.CommonLibrary.SessionData)Session[BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA];
					if (sd != null)
					{
						this._sessionXml = sd.GetXml();
					}
				}
				catch (Exception err)
				{
					ClientScript.RegisterStartupScript(typeof(string), "1", "<script type=\" language=\"javascript\">alert('" + err.Message + "'); </script>");
				}
			}
        }

		protected string ApplicationName
		{
			get { return this._applicationName; }
		}

        protected string DllName
        {
			get { return this._dllName; }
        }

		protected string ClassName
        {
			get { return this._className; }
        }

		protected string QueryXML
		{
			get { return this._queryXml; }
		}

		protected string SessionXML
		{
			get { return this._sessionXml; }
		}

		protected string ServerName
		{
			get { return this._serverName; }
		}

		protected string LocalDirectory
		{
			get { return this._localDirectory; }
		}

		protected string ServerDirectory
		{
			get { return this._serverDirectory; }
		}

		protected string URL
		{
			get { return this._url; }
		}

		protected string Port
		{
			get { return this._port; }
		}

		protected string Function
		{
			get { return this._function; }
		}

		protected string PhysicalPath
		{
			get { return this._physicalPath; }
		}

		protected string BrowserVersion
		{
			get { return this._browserVersion; }
		}

		protected string ClientIP
		{
			get { return this._clientIP; }
		}
    }
}
