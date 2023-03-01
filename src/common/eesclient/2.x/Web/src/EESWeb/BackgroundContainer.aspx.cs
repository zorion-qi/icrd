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

namespace BISTel.PeakPerformance.Web.EES
{
	/// <summary>
	/// Summary description for BackgroundContainer.
	/// </summary>
	public partial class BackgroundContainer : System.Web.UI.Page
	{
		protected string strDllName ;
		protected string strClassName;
		protected string strQueryXml = "";
		protected string sessionXml ="";
		protected string localDirectory = "";
		protected string serverDirectory = "";
		protected string url = "";
		protected string port = "";
		protected string func = "";
		protected string physicalPath = "";
		protected string browserVersion = "";
		protected string clientIp = "";
		
		protected void Page_Load(object sender, System.EventArgs e)
		{
			url = "HTTP://" + Request.ServerVariables.GetValues("SERVER_NAME")[0];
			port = Request.ServerVariables.GetValues("SERVER_PORT")[0];

			string sURL = Request.ServerVariables.GetValues("URL")[0];
			int iPos = sURL.LastIndexOf("/");
			if(iPos>0)
				sURL = sURL.Substring(0,iPos);
			if(port!="80")
				url += ":"+port+sURL;
			else
				url += sURL;

			//웹가상디렉토리에 해당하는 실제 물려적 경로
			this.physicalPath = Request.PhysicalApplicationPath;

			//클라이언트 브라우저 버전
			browserVersion = string.Format("{0}.{1}", Context.Request.Browser.Type, Context.Request.Browser.MinorVersion.ToString());

			//클라이언트 IP Address
			clientIp = Request.UserHostAddress;
			
			try
			{
				strDllName   = Request["dllname"];
				strClassName = Request["classname"];
				strQueryXml  = Request["queryxml"];
				func         = Request["func"];
					
				if (strQueryXml==null || strQueryXml.Trim().Length==0) 
					strQueryXml = " ";

				SessionData sd =(SessionData) Session[BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA];
				sessionXml = "<session_data><userid>mpa</userid><username>temp</username><level></level><area></area><usermail></usermail><eqpids></eqpids></session_data>";
			}
			catch( Exception err)
			{
                ClientScript.RegisterStartupScript(typeof(string), "1", "<script>alert('" + err.Message + "') </script>");

                //RegisterStartupScript("1","<script>alert('"+err.Message+"') </script>");  ;
			}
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
