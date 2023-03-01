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
using System.Xml;

namespace BISTel.PeakPerformance.Web.EES.Controls
{
    public partial class MainLogin : System.Web.UI.UserControl
    {
        private MessageHandler msgHandler;
        private XmlNodeList nodesApplication;
        private BISTel.PeakPerformance.Client.SQLHandler.SQLHandler sh = null;

        protected void Page_Load(object sender, System.EventArgs e)
        {
            try
            {
                if (this.msgHandler == null)
                    this.msgHandler = new MessageHandler();

                //search application name from configuration.xml
                string path = HttpContext.Current.Request.ApplicationPath; //virtual directory
                string vpath = HttpContext.Current.Server.MapPath(path);
                string xmlFile = string.Empty;

                XmlDocument doc = new XmlDocument();
                doc.Load(vpath + @"\Configuration\Configuration.xml");
                nodesApplication = doc.SelectNodes("/configuration/general/application_info/application");
                //search application name from configuration.xml

                if (!Page.IsPostBack)
                {
                    foreach (XmlNode node in nodesApplication)
                    {
                        this.ddlAppName.Items.Add(node.Attributes["name"].Value);
                    }

                    //변경점시작(2006.05.10)
                    string sClientClrMajoj = Request.Browser.ClrVersion.Major.ToString();
                    if (sClientClrMajoj != "0")
                    {
                        //.net clr 설치된 경우
                        //this.txtPass.Attributes.Add("onkeypress", "if(event.keyCode==13){" + Page.ClientScript.GetPostBackEventReference(this.txtID, this.txtID.ID.ToString()) + "; return false;}");
                        //this.txtPass.Attributes.Add("onkeypress", "if(event.keyCode==13){" + Page.GetPostBackEventReference(this.txtID) + "; return false;}");	
                    }
                    else
                    {
                        //.net clr 설치안된 경우
                        this.txtID.Attributes.Add("onclick", "alert('Your Local PC Not Installed .NET Framework. Please Installed.'); return false;");
                    }
                    //변경점종료
                    Page.DataBind();
                }

                //this.txtPass.Attributes.Add("onkeypress", "if(event.keyCode==13){" + Page.ClientScript.GetPostBackEventReference(this.imgLogIn, this.imgLogIn.ID.ToString()) + "; return false;}");
                //this.txtPass.Attributes.Add("onkeypress","if(event.keyCode==13){"+Page.GetPostBackEventReference(this.imgLogIn)+"; return false;}");
            }
            catch (Exception ex)
            {
                AlertScript(ex.Message);
            }
        }

        protected void imgLogIn_Click(object sender, ImageClickEventArgs e)
        {
            /* Log-In */
            if (LogOn(this.txtID.Text, this.txtPass.Text, this.ddlAppName.Text))
            {
                string sSkinName = "SkinB";
                bool isNext = SetupApplication(this.txtID.Text, this.ddlAppName.Text);

                if (isNext)
                {
                    if (this.ddlAppName.Text == "PROJECT MANAGER")
                    {
                        string strScript = String.Format("<script type=\"text/javascript\" language=\"javascript\"> document.location.href = '{0}';</script>",  "http://bistel-mwkim/ees/dlls/ProjectManager/MainContainer.exe");

                        Page.ClientScript.RegisterStartupScript(typeof(string), "startup", strScript);

                        //Response.Redirect("http://bistel-mwkim/ees/dlls/ProjectManager/MainContainer.exe");
                    }
                    else
                    {
                        Response.Redirect("./Thema/ThemaB/MainMenu.aspx?skin=" + sSkinName);
                    }
                }
            }
            else
            {
                //Log-In Failed.
                string msg = this.msgHandler.GetMessage(ddlAppName.Text.ToUpper() + "_AUTHENTIFICATION_FAIL");
                string strScript = String.Format("<script type=\"text/javascript\" language=\"javascript\"> alert('{0}'); document.location.href = '{1}';</script>", msg, "./index.aspx");

                Page.ClientScript.RegisterStartupScript(typeof(string), "reload", strScript);
                //Page.RegisterStartupScript("reload", strScript);
            }
        }

        private bool LogOn(string strUserID, string strUserPwd, string appName)
        {
            bool bResult = false;

            try
            {
                string dbName = "";

                //search dbname from configuration.xml
                foreach (XmlNode node in nodesApplication)
                {
                    if (appName == node.Attributes["name"].Value)
                    {
                        dbName = node.Attributes["dbname"].Value;
                        sh = new BISTel.PeakPerformance.Client.SQLHandler.SQLHandler(dbName);
                        Session.Add("dbname", dbName);
                        break;
                    }
                }
                //search dbname from configuration.xml

                BISTel.PeakPerformance.Client.CommonLibrary.LinkedList whereData = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();
                whereData.Add("USER_ID", strUserID);
				// UserAuthority에서 password를 암호화 시키면, 다음 문으로 변경
				//BISTel.PeakPerformance.Client.CommonUtil.Crypto crypto = new BISTel.PeakPerformance.Client.CommonUtil.Crypto();
				//whereData.Add("PASSWORD", crypto.EncryptPasswordString(strUserPwd));
				whereData.Add("PASSWORD", strUserPwd);

                DataSet ds = sh.Query("SELECT USER_ID FROM USER_MST_PP WHERE USER_ID=:USER_ID AND PASSWORD=:PASSWORD", whereData);

                if (ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    BISTel.PeakPerformance.Client.CommonLibrary.SessionData sd = new BISTel.PeakPerformance.Client.CommonLibrary.SessionData();
                    sd.UserId = strUserID;
                    sd.UserName = strUserID;
                    sd.CurrentDBName = dbName;

                    Session.Add(BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA, sd);
                    Session.Add("Application", appName);

                    bResult = true;
                }
            }
            catch (Exception ex)
            {
				Response.Write(ex.Message);
                // return error_message; this block is needed a code, handling error
            }
            finally
            {
            }

            return bResult;
        }


        private void AlertScript(string strMessage)
        {
            string strScript = "<script language=javascript>";
            strScript += "alert('" + strMessage + "');";
            strScript += "</script>";

            Page.ClientScript.RegisterStartupScript(typeof(string), "OnStart", strScript);
            //Page.RegisterStartupScript("OnStart",strScript);
        }

        private void VisibleScript(string content)
        {
            string strScript = "<script language=javascript>";
            strScript += String.Format("alterLogin({0});", content);
            strScript += "</script>";

            Page.ClientScript.RegisterStartupScript(typeof(string), "OnStart", strScript);
            //Page.RegisterStartupScript("OnStart",strScript);
        }


        //setup another session or support inform each application
        private bool SetupApplication(string strUserID, string appName)
        {
            if (appName.ToUpper().Equals("EPMM"))
            {
                return SetupEPMM(strUserID, appName);
            }
            else
            {
                return true;
            }
        }

        private bool SetupEPMM(string strUserID, string appName)
        {
            BISTel.PeakPerformance.Client.CommonLibrary.LinkedList whereData = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();
            whereData.Add("USER_ID", strUserID);
            DataSet ds = sh.Query("SELECT UPM.SDWT_RAWID FROM USER_MST_PP UPP, USER_MST_PMM UPM WHERE UPP.USER_ID = :USER_ID AND UPP.RAWID = UPM.USER_RAWID", whereData);

            if (sh.ErrorMessage.Length > 0)
            {
                string msg = this.msgHandler.GetMessage("EPMM_MANAGER_INFO");
                string strScript = "<script type=\"text/javascript\" language=\"javascript\"> alert('" + msg + "') </script>;";

                Page.ClientScript.RegisterStartupScript(typeof(string), "OnStart", strScript);
                //Page.RegisterStartupScript("OnStart", strScript);
                return true;
            }
            else
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (ds.Tables[0].Rows[0][0].ToString() != "")
                    {
                        BISTel.PeakPerformance.Client.CommonLibrary.SessionData sd = (BISTel.PeakPerformance.Client.CommonLibrary.SessionData)Session[BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA];
                        sd.UserSDWT = ds.Tables[0].Rows[0][0].ToString();

                        Session.Add(BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA, sd);
                        return true;
                    }
                    else
                    {
                        string strScript = "<script language=javascript>window.open('./Application/ePMM/AssignSDWT.aspx','_blank','toolbar=no,location=no,directory=no,status=no,menubar=no, width=350, height=200'); </script> ";

                        Page.ClientScript.RegisterStartupScript(typeof(string), "OnStart", strScript);
                        //Page.RegisterStartupScript("OnStart", strScript);
                        return false;
                    }
                }
                else
                {
                    string strScript = "<script type=\"text/javascript\" language=\"javascript\">window.open('./Application/ePMM/AssignSDWT.aspx','_epmmSDWT','toolbar=no,location=no,directory=no,status=no,menubar=no, width=350, height=200'); </script> ";

                    Page.ClientScript.RegisterStartupScript(typeof(string), "OnStart", strScript);
                    //Page.RegisterStartupScript("OnStart", strScript);
                    return false;
                }
            }
        }




    }
}
