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
using System.IO;
using System.Text;
using BISTel.PeakPerformance.Client.CommonLibrary;


namespace BISTel.PeakPerformance.Web.EES.Controls
{
	/// <summary>
	/// Summary description for Upload.
	/// </summary>
	public partial class Upload : System.Web.UI.Page
	{
		protected void Page_Load(object sender, System.EventArgs e)
		{

			string url      = "HTTP://" + Request.ServerVariables.GetValues("SERVER_NAME")[0];
			string port     = Request.ServerVariables.GetValues("SERVER_PORT")[0];
			string sURL     = Request.ServerVariables.GetValues("URL")[0];
			string filename = Request.Files[0].FileName;
			string postfix  = Request["postfix"] == null ? "" : Request["postfix"].ToString();
            
            string subDir   = Request["subDir"] == null ? "" : Request["subDir"].ToString();
            string appPath = Request.ServerVariables.GetValues("APPL_PHYSICAL_PATH")[0];

			string[] arrDir = sURL.Split('/');

			if(port!="80")
				url += ":"+port+arrDir[0]+"/"+arrDir[1];
			else
				url += arrDir[0]+"/"+arrDir[1];

			//string strDirectory  = Configuration.getInstance(url+"/Configuration/"+ EESConstants.CONFIGURATION_FILE).Upload_Path;

            //string uploadDir = Configuration.getInstance(url + "/Configuration/" + EESConstants.CONFIGURATION_FILE).Upload_Path;
            string uploadDir = Configuration.Instance.Upload_Path;

            string strDirectory = appPath + "\\" + uploadDir;

            if (subDir.Length > 0)
                strDirectory = strDirectory + "\\" + subDir + "\\";

            strDirectory = strDirectory.Replace("\\\\", "\\");
            strDirectory = strDirectory.Replace("\\\\\\", "\\");

			if (!System.IO.Directory.Exists(strDirectory))
				System.IO.Directory.CreateDirectory(strDirectory);

            string[] file = filename.Split('.');

            if (postfix.Length > 0)
            {
                filename = postfix + file[0].ToString() + "."; 
                
                for (int i = 1; i < file.Length; i++)
                {
                    filename += file[i] + ".";
                }
                            
                filename = filename.Remove(filename.Length-1,1);
            }


			//Request.Files[0].SaveAs(strDirectory+Request.Files[0].FileName);
            Request.Files[0].SaveAs(strDirectory + filename);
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
