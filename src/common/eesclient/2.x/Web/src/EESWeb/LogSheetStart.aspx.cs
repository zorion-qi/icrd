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
using System.Collections.Specialized;
using System.Text;

using BISTel.PeakPerformance.Web.EES.Controls;

namespace BISTel.PeakPerformance.Portal
{
	/// =============================================================================================
	/// <summary>
	/// 클래스명	: PMStoEPTMain
	/// 클래스내용	: 스마트클라이언트 사용을 위한 설정정보및 파일을 Client PC 에 반영.
	///	                -> Client PC .net CRL 버전출력및 최신설치버전 링크, 보안정책파일 링크등...
	/// 작성자		: 김민완
	/// 작성일		: 
	/// 수정로그	: 장병진(2006.05.08)
	///					-Client PC 의 최신 .net CRL 버전 출력
	///					-ActiveX 패치(이올라스)
	/// </summary>
	/// =============================================================================================
	public partial class LogSheetStart : System.Web.UI.Page
	{
		//변경점시작(2006.05.10)
        private string _sCLRInstallFile = "dotnetfx2.0_kor.exe";
		protected	string	_sFramework			= "";
		protected	string	_sMonitoring		= "";
		protected	string	_sHelp				= "";
		protected	string	_sUrl				= "";
		protected	string	_sRecmdClrVersion	= "2.0";
		protected   string	_sClientClrVersion	= "";
		protected	string	_sClientClrMajoj	= "";
        protected   string  _sMessage           = "";
        protected   string  _sServerURL         = "";
        protected string _sDotNet2Installed = "F";

        protected string url = "";
        protected string port = "";
        protected string urlPort = "";
        protected string sessionInfo = "";


        private MessageHandler msgHandler;
		//변경점종료

		protected void Page_Load(object sender, System.EventArgs e)
		{
            if(this.msgHandler == null)
					this.msgHandler = new MessageHandler();

			//ActiveX 로 넘길 웹서버의 URL로 제어판/관리도구/Microsoft .NET Framework 2.0 Configuration/
			//MyComputer/Runtime Security Policy/Machine/Code Groups/All_Code/EES_Zone 속성창의
			//Membership Condition 텝의 코드그룹이 URL 값에 설정할 주소
			_sUrl = "HTTP://" + Request.ServerVariables.GetValues("SERVER_NAME")[0];
			
			string port = Request.ServerVariables.GetValues("SERVER_PORT")[0];
			string sURL = Request.ServerVariables.GetValues("URL")[0];
			
			int iPos = sURL.LastIndexOf("/");
			if(iPos>0) sURL = sURL.Substring(0,iPos);

            _sServerURL =  (port != "80") ? ":" + port : "";
            _sServerURL = _sUrl + _sServerURL;

            _sUrl += (port!="80") ? ":"+port+sURL : sURL;


			if(!Page.IsPostBack)
			{
				WriteFrameworkVersion();
				Page.DataBind();
			}

		}

		//변경점시작(2006.05.10)
		//화면에 .net Framework 관련 정보를 출력
		private void WriteFrameworkVersion()
		{
			//클라이언트PC에 설치된 .net Framework 버전
			_sClientClrMajoj  = Request.Browser.ClrVersion.Major.ToString();
			
			_sClientClrVersion 	
				= Request.Browser.ClrVersion.Major.ToString() 
				+ "." 
				+ Request.Browser.ClrVersion.Minor.ToString();


			StringBuilder sb = new StringBuilder();

            HttpBrowserCapabilities versions = new HttpBrowserCapabilities();
            Version[] clrVersions = versions.GetClrVersions();

            bool bDotNetInstalled = false;

            for (int i = 0; i < clrVersions.Length; i++)
            {
                if (clrVersions[i].Major == 2)
                {
                    //Temp
                    //bDotNetInstalled = true;
                    bDotNetInstalled = true;

                    break;
                }
            }

               // sb.Append("<td align='right' style='padding-right:10px'><img src='images/login/icon_com.gif' width='11' height='11' /> <span class='style1'>\n"); 

			//.net clr 설치된경우와 안된경우
			if(bDotNetInstalled)
			{
                _sDotNet2Installed = "T";
                sb.Append("<td align=center >");
                sb.Append(".NET Framework " + _sClientClrVersion + " Installed. \n");
                sb.Append("</td>");
				          
                //Security object 만들기
                //sb.Append("<OBJECT CLASSID=\"clsid:5220cb21-c88d-11cf-b347-00aa00a28331\" width=0 height=0>");
                //sb.Append("	<PARAM NAME=\"LPKPath\" VALUE=\"FWInstaller1.LPK\">");
                //sb.Append("</OBJECT>");

                //////sb.Append("<OBJECT ID=\"FWInstaller\" onerror=\"loadError();\" ");
                //////sb.Append("CLASSID=\"CLSID:EA920A11-3B75-4578-9226-BB4B3737B3FD\"");
                //////sb.Append("CODEBASE=\"./InstallFiles/FWInstaller1.CAB#version=2,0,0,52\" width=0 height=0>");
                //////sb.Append("</OBJECT>");
                sb.Append("<td align=center >");
                sb.AppendFormat("<OBJECT id=\"FWInstaller\" codeBase=\"{0}/InstallFiles/FWInstaller1.CAB#version=2,0,0,52\" height=0 width=0 ", _sUrl);
                sb.Append("classid=\"CLSID:EA920A11-3B75-4578-9226-BB4B3737B3FD\" VIEWASTEXT>");
			    sb.Append("<PARAM NAME=\"_ExtentX\" VALUE=\"26\">");
			    sb.Append("<PARAM NAME=\"_ExtentY\" VALUE=\"26\">");
                sb.Append("</OBJECT>");
                sb.Append("</td>");


			}
			else
			{
                _sDotNet2Installed = "F";
                //this._sMessage = this.msgHandler.GetMessage("GLOBAL_INFO_NETFRAMEWORK_SETUP1");
                sb.Append("<table style=\"font-weight: bold; font-size: 13px; color: #ff0066\"  ><tr><td>. NET Framework 2.0 is not installed.</td></tr>");
                //sb.Append("LogSheet System은 .NET Framework2.0 설치 되어야 사용 가능 합니다.\n");
                sb.Append("<tr><td>Click on the install image to install.</td></tr></table>");
                sb.Append("<tr><td></td></tr>");

                sb.Append("<tr><td align=center><a href='./InstallFiles/dotnetfx2.0_eng.exe'><img src='./images/Login/install.gif' border='0'></a>");
                sb.Append("</td></tr></table>");		

			}
			
			_sFramework = sb.ToString();
		}
		//변경점종료

		private void SessionSetting(string strDeUserID)
		{
			Session.Add("User",strDeUserID);
		}

		// Method for Alert
		private void AlertMessage(string strMessage)
		{
			Response.Write(String.Format("<script event='onload' for='window'>alert('{0}');</script>", strMessage));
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
