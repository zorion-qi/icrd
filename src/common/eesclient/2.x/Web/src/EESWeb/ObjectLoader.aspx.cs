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
    public partial class ObjectLoader : System.Web.UI.Page
    {
		private string _applicationName = "";

        protected void Page_Load(object sender, EventArgs e)
        {
			this._applicationName = Session["Application"].ToString();
        }

		protected string ApplicationName
		{
			get { return this._applicationName; }
		}
    }
}
