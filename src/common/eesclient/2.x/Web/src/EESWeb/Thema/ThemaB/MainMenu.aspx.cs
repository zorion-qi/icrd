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

namespace BISTel.PeakPerformance.Web.EES.ThemaB
{
	/// <summary>
	/// Summary description for MainMenu.
	/// </summary>
	public partial class MainMenu : System.Web.UI.Page
	{
        private string _thema = "";
        private string _skin = "";

        protected string Thema
        {
            get { return this._thema; }
        }

        protected string Skin
        {
            get { return this._skin; }
        }

        protected string ApplicationName
        {
            get { return (Session["Application"] == null) ? "" : Session["Application"].ToString(); }
        }

		protected void Page_Load(object sender, System.EventArgs e)
		{
            this._thema = Request.Params.Get("thema") == null ? "" : Request.Params.Get("thema").ToString();
            this._skin = Request.Params.Get("skin") == null ? "" : Request.Params.Get("skin").ToString();

            if (!IsPostBack)
            {
            }
		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    

		}
		#endregion
	}
}
