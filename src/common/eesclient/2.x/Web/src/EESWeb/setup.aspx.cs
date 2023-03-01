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
    public partial class setup : System.Web.UI.Page
    {
        //protected string urlPath = "";
        protected string skinFullPath = "";
        protected void Page_Load(object sender, EventArgs e)
        { 
            //urlPath = this.Request.Url.ToString();
            //urlPath = urlPath.ToLower().Replace("/setup.aspx", "");

            //skinFullPath = urlPath + "/images/" + BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.Skin;
            skinFullPath = @"./images/" + BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.Skin;
        }
    }
}
