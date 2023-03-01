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

namespace BISTel.PeakPerformance.Web.EES
{
    /// <summary>
    /// WebForm1에 대한 요약 설명입니다.
    /// </summary>
    public partial class Index : System.Web.UI.Page
    {
        protected string _sUrl = "";

		//protected MainLogin MainLogin;
        private void Page_Load(object sender, System.EventArgs e)
        {
			//if (this.Page.Request.UrlReferrer == null)
			//{
			//    Response.Redirect("CheckEnvironment.aspx");
			//}


            this._sUrl = "HTTP://" + Request.ServerVariables.GetValues("SERVER_NAME")[0];

            string port = Request.ServerVariables.GetValues("SERVER_PORT")[0];
            string sURL = Request.ServerVariables.GetValues("URL")[0];
            int iPos = sURL.LastIndexOf("/");
            if (iPos > 0) sURL = sURL.Substring(0, iPos);
            this._sUrl += (port != "80") ? ":" + port + sURL : sURL;


			if (!this.Page.IsPostBack)
			{
				SetCLRString();
			}
        }

		private void SetCLRString()
		{
			string[] agents = this.Page.Request.UserAgent.Replace(")", "").Split(';');

			this.ddlCLRList.Items.Clear();

			foreach (string agent in agents)
			{
				if (agent.Contains("NET CLR"))
				{
					this.ddlCLRList.Items.Add(agent);
					this.ddlCLRList.SelectedIndex++;
				}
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
            this.Load += new System.EventHandler(this.Page_Load);

        }
        #endregion

		protected int CLRVersionMajor
		{
			get { return this.Page.Request.Browser.ClrVersion.Major; }
		}

		protected int CLRVersionMinor
		{
			get { return this.Page.Request.Browser.ClrVersion.Minor; }
		}

		protected int CLRVersionBuild
		{
			get { return this.Page.Request.Browser.ClrVersion.Build; }
		}
    }
}
