using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using BISTel.PeakPerformance.Client.CommonLibrary;

using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Security.Policy;
using System.Security;
using System.Security.Permissions;
using System.Drawing.Printing;

namespace BISTel.PeakPerformance.Web.EES
{
	/// <summary>
	/// MainContainer에 대한 요약 설명입니다.
	/// </summary>

	public partial class MainContainer : System.Web.UI.Page
	{
		protected string strDllName;
		protected string strClassName;
		protected string strQueryXml = "";
		protected string sessionXml ="";
		protected string localDirectory = "";
		protected string serverDirectory = "";
		protected string url = "";
		protected string eesurl = "";
		protected string rooturl = "";
		protected string port = "";
		protected string func = "";
		protected string physicalPath = "";
		protected string browserVersion = "";
		protected string clientIp = "";

		protected void Page_Load(object sender, System.EventArgs e)
		{
			url = "HTTP://" + Request.ServerVariables.GetValues("SERVER_NAME")[0];
			rooturl = url;
			eesurl = url;

			port = Request.ServerVariables.GetValues("SERVER_PORT")[0];

			string sURL = Request.ServerVariables.GetValues("URL")[0];
			int iPos = sURL.LastIndexOf("/");
			if (iPos>0)
				sURL = sURL.Substring(0, iPos);

			if (port != "80")
			{
				url += ":" + port + sURL;
				eesurl += ":" + port + "/ees";
			}
			else
			{
				url += sURL;
				eesurl += "/ees";
			}

			//웹가상디렉토리에 해당하는 실제 물려적 경로
			this.physicalPath = Request.PhysicalApplicationPath;

			//클라이언트 브라우저 버전
			browserVersion = string.Format("{0}.{1}", Context.Request.Browser.Type, Context.Request.Browser.MinorVersion.ToString());

			//클라이언트 IP Address
			clientIp = Request.UserHostAddress;

			strDllName = Request["dllname"];
			strClassName = Request["classname"];
			strQueryXml = Request["queryxml"];
			func = Request["func"];
			//sessionXml = GlobalDefinition.SessionData.GetXml();
			SessionData sd = new SessionData();
			sd.UserId = "SA";
			sessionXml = sd.GetXml();

			if (strQueryXml == null || strQueryXml.Trim().Length == 0)
				strQueryXml = " ";
		}

		#region Web Form 디자이너에서 생성한 코드
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: 이 호출은 ASP.NET Web Form 디자이너에 필요합니다.
			//
			InitializeComponent();
			base.OnInit(e);
		}

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다.
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
		/// </summary>
		private void InitializeComponent()
		{

		}
		#endregion
	}
}
