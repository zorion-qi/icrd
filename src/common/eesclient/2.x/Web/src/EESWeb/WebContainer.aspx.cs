using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace BISTel.PeakPerformance.Web.EES
{
    public partial class WebContainer : System.Web.UI.Page
    {
        protected string url = String.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            url = "HTTP://" + Request.ServerVariables.GetValues("SERVER_NAME")[0];

            string port = Request.ServerVariables.GetValues("SERVER_PORT")[0];

            string sURL = Request.ServerVariables.GetValues("URL")[0];
            int iPos = sURL.LastIndexOf("/");
            if (iPos > 0)
                sURL = sURL.Substring(0, iPos);
            if (port != "80")
                url += ":" + port + sURL;
            else
                url += sURL;

        }
    }
}
