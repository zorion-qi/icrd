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
using System.Xml;
using System.Text;
using BISTel.PeakPerformance.Web.EES.Controls;

namespace BISTel.PeakPerformance.Portal
{
    /// <summary>
    /// WebForm1에 대한 요약 설명입니다.
    /// </summary>
    public partial class IndexR2R : System.Web.UI.Page
    {
        private MessageHandler msgHandler;
        private XmlNodeList nodesApplication;
        private BISTel.PeakPerformance.Client.SQLHandler.SQLHandler sh = null;
        //protected MainLogin MainLogin;

        protected string url = "";
        protected string port = "";
        protected string urlPort = "";
        protected string sessionInfo = "";

        private void Page_Load(object sender, System.EventArgs e)
        {
            
            try
            {


                url = "HTTP://" + Request.ServerVariables.GetValues("SERVER_NAME")[0];

                urlPort = url;

                port = Request.ServerVariables.GetValues("SERVER_PORT")[0];

                string sURL = Request.ServerVariables.GetValues("URL")[0];
                int iPos = sURL.LastIndexOf("/");
                if (iPos > 0)
                    sURL = sURL.Substring(0, iPos);
                if (port != "80")
                    urlPort += ":" + port + sURL;
                else
                    urlPort += sURL;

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
                        if (node.Attributes["admin"] != null)
                        {
                            //if (node.Attributes["admin"].Value == "false")
                            //    this.ddlAppName.Items.Add(node.Attributes["name"].Value);
                        }
                    }
                    //변경점시작(2006.05.10)
                    string sClientClrMajoj = Request.Browser.ClrVersion.Major.ToString();
                    if (sClientClrMajoj != "0")
                    {
                        //.net clr 설치된 경우
                        this.txtPass.Attributes.Add("onkeypress", "if(event.keyCode==13){" + Page.GetPostBackEventReference(this.txtID) + "; return false;}");
                    }
                    else
                    {
                        //.net clr 설치안된 경우
                        string msg = this.msgHandler.GetMessage("GLOBAL_INFO_NETFRAMEWORK_SETUP2");
                        this.txtID.Attributes.Add("onclick", "alert('" + msg + "'); return false;");
                    }
                    //변경점종료
                    Page.DataBind();
                }

                this.txtPass.Attributes.Add("onkeypress", "if(event.keyCode==13){" + Page.GetPostBackEventReference(imgLogIn) + "; return false;}");




            }
            catch (Exception ex)
            {
                AlertScript(ex.Message);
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






        private bool LogOn(string strUserID, string strUserPwd, string appName)
        {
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

                PasswordConverter pc = new PasswordConverter();
                whereData.Add("PASSWORD", pc.ConvertCrypto(strUserPwd));
                

                //DataSet ds = sh.Query("SELECT RAWID,USER_NAME,USER_ID,LINE,(SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='AREA' AND CODE=AREA_CD) AREA FROM USER_MST_PP WHERE UPPER(USER_ID) = :USER_ID AND PASSWORD = :PASSWORD", whereData);
                StringBuilder sbQuery = new StringBuilder();
                sbQuery.Append("SELECT A.RAWID, A.USER_NAME, A.USER_ID, A.LINE, A.AREA_CD, ");
                sbQuery.Append("       (SELECT NAME FROM CODE_MST_PP ");
                sbQuery.Append("         WHERE CATEGORY = 'AREA' AND CODE = A.AREA_CD) AREA, ");
                sbQuery.Append("       C.RAWID SDWT_RAWID, C.SDWT_NAME SDWT ");  
                sbQuery.Append("  FROM USER_MST_PP A, "); 
                sbQuery.Append("       SDWT_LINK_USER_MST_PP B, ");
                sbQuery.Append("       SDWT_MST_PP C ");
                sbQuery.Append(" WHERE A.RAWID = B.USER_RAWID (+) ");
                sbQuery.Append("   AND B.SDWT_RAWID = C.RAWID (+) "); 
                sbQuery.Append("   AND UPPER(USER_ID) = :USER_ID ");
                sbQuery.Append("   AND PASSWORD = :PASSWORD ");

                DataSet ds = sh.Query(sbQuery.ToString(), whereData);


                if (ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    BISTel.PeakPerformance.Client.CommonLibrary.SessionData sd = new BISTel.PeakPerformance.Client.CommonLibrary.SessionData();
                    sd.UserRawID = ds.Tables[0].Rows[0]["RAWID"].ToString();
                    sd.UserId = strUserID;
                    sd.UserName = ds.Tables[0].Rows[0]["USER_NAME"].ToString();
                    sd.Line = ds.Tables[0].Rows[0]["LINE"].ToString();
                    sd.Area = ds.Tables[0].Rows[0]["AREA"].ToString();
                    sd.AreaRawID = ds.Tables[0].Rows[0]["AREA_CD"].ToString();
                    sd.UserSDWT = ds.Tables[0].Rows[0]["SDWT"].ToString();
                    sd.UserSDWTRawID = ds.Tables[0].Rows[0]["SDWT_RAWID"].ToString();
                    sd.CurrentDBName = dbName;

                    Session.Add(BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA, sd);
                    Session.Add("Application", appName);

                    sessionInfo = sd.GetXml();
                    
                    return true;
                }
            }
            catch (Exception e)
            {

            }

            return false;
        }


        private void AlertScript(string strMessage)
        {
            string strScript = "<script language=javascript>";
            strScript += "alert('" + strMessage + "');";
            strScript += "</script>";
            Page.RegisterStartupScript("OnStart", strScript);
        }


        private void VisibleScript(string content)
        {
            string strScript = "<script language=javascript>";
            strScript += String.Format("alterLogin({0});", content);
            strScript += "</script>";
            Page.RegisterStartupScript("OnStart", strScript);
        }


        //setup another session or support inform each application
        private bool SetupApplication(string strUserID, string appName)
        {
            if (appName.ToUpper() == "EPMM")
            {
                return SetupEPMM(strUserID, appName);
            }
            else return true;
        }


        private bool SetupEPMM(string strUserID, string appName)
        {
            bool isSDWT = true;
            string sSDWT = "";
            BISTel.PeakPerformance.Client.CommonLibrary.LinkedList whereData = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();
            whereData.Add("USER_ID", strUserID);
            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT PMM.SDWT_RAWID, PP.GROUP_ID, PMM.EMAIL_ADDRESS ");
            sbQuery.Append(" FROM                                                    ");
            sbQuery.Append(" (                                                       ");
            sbQuery.Append("    SELECT UPM.SDWT_RAWID , USER_ID, UPP.EMAIL_ADDRESS ");
            sbQuery.Append("    FROM USER_MST_PP UPP, USER_MST_PMM UPM               ");
            sbQuery.Append("    WHERE UPP.USER_ID = :USER_ID                         ");
            sbQuery.Append("      AND UPP.RAWID   = UPM.USER_RAWID                   ");
            sbQuery.Append(" )PMM,                                                   ");
            sbQuery.Append(" (                                                       ");
            sbQuery.Append("    SELECT GM.GROUP_ID, GL.USER_ID                       ");
            sbQuery.Append("    FROM USER_GROUP_MST_PP GM, USER_GROUP_LINK_MST_PP GL ");
            sbQuery.Append("    WHERE GM.RAWID   = GL.USER_GROUP_RAWID               ");
            sbQuery.Append("      AND GL.USER_ID = :USER_ID                          ");
            sbQuery.Append(" )PP                                                     ");
            sbQuery.Append(" WHERE PP.USER_ID = PMM.USER_ID(+)                       ");
            DataSet ds = sh.Query(sbQuery.ToString(), whereData);

            if (sh.ErrorMessage.Length > 0)
            {
                string msg = this.msgHandler.GetMessage("EXCEPTION_GLOBAL_MESSAGE");
                string strScript = "<script language=javascript> alert('" + msg + "');";
                Page.RegisterClientScriptBlock("OnStart", strScript);
                isSDWT = false;
            }
            else
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string sGroupID = ds.Tables[0].Rows[0]["GROUP_ID"].ToString();
                    sSDWT = ds.Tables[0].Rows[0]["SDWT_RAWID"].ToString();
                    if (sGroupID != "")
                    {
                        if (sGroupID.ToUpper() == "SUPERADMIN")
                        {
                            BISTel.PeakPerformance.Client.CommonLibrary.SessionData sd = (BISTel.PeakPerformance.Client.CommonLibrary.SessionData)Session[BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA];
                            sd.UserSDWT = ds.Tables[0].Rows[0][0].ToString();
                            sd.UserMail = ds.Tables[0].Rows[0]["EMAIL_ADDRESS"].ToString();

                            Session.Add(BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA, sd);
                            isSDWT = true;
                        }
                        else
                        {
                            if (sSDWT.Length == 0)
                            {
                                string strScript = "<script language=javascript>window.open('./Application/ePMM/AssignSDWT.aspx','_blank','toolbar=no,location=no,directory=no,status=no,menubar=no, width=350, height=200'); </script> ";
                                Page.RegisterStartupScript("OnStart", strScript);
                                isSDWT = false;
                            }
                        }
                    }
                    else
                    {
                        if (sSDWT.Length == 0)
                        {
                            string strScript = "<script language=javascript>window.open('./Application/ePMM/AssignSDWT.aspx','_blank','toolbar=no,location=no,directory=no,status=no,menubar=no, width=350, height=200'); </script> ";
                            Page.RegisterStartupScript("OnStart", strScript);
                            isSDWT = false;
                        }
                    }
                }
                else
                {
                    if (sSDWT.Length == 0)
                    {
                        string strScript = "<script language=javascript>window.open('./Application/ePMM/AssignSDWT.aspx','_blank','toolbar=no,location=no,directory=no,status=no,menubar=no, width=350, height=200'); </script> ";
                        Page.RegisterStartupScript("OnStart", strScript);
                        isSDWT = false;
                    }
                }
            }
            return isSDWT;
        }

        protected void imgLogIn_Click(object sender, ImageClickEventArgs e)
        {
            /* Log-In */
            //if (LogOn(this.txtID.Text, this.txtPass.Text, "EES"))
            //if(true)
            //{
                BISTel.PeakPerformance.Client.CommonLibrary.SessionData ss = new BISTel.PeakPerformance.Client.CommonLibrary.SessionData();
                sessionInfo = ss.GetXml();
                string sSkinName = "SkinB";
                //수정 richard             //bool isNext = SetupApplication(this.txtID.Text, this.ddlAppName.SelectedItem.ToString());

                //if(isNext)
                //Response.Redirect("./Thema/ThemaB/MainMenu.aspx?skin=" + sSkinName);


                string strScript = " ";
                //strScript +="<OBJECT style=\"FONT-SIZE: 10px; WIDTH: 0; HEIGHT: 0";
                //strScript += "   classid=\"http:dlls/sop/smartload.dll#SmartClientLoad.SmartClientLoad\" ";
                //strScript +="	name=WinForm tabindex=-1				                ";	
                //strScript +="	VIEWASTEXT>							                    ";
                ////strScript +="	<PARAM NAME=\"URL\" VALUE=\"'+url+'\">			   		    ";
                //strScript +=" </OBJECT>					                     			";
                //strScript = "<script language=javascript> Portal.sm.StartSmartClient('"+urlPort+"/dlls/sop/hero.exe','"+sessionInfo+"'  )</script>;";
                strScript = "<script language=javascript> Portal.sm.StartSmartClient('" + urlPort + "/dlls/EESR2R.exe ','" + sessionInfo + "'  ); self.opener = self;  window.close(); </script>;";
                
                Page.RegisterStartupScript("OnStart", strScript);

            //}
            //else
            //{
            //    //Log-In Failed.
            //    string msg = this.msgHandler.GetMessage("GLOBAL_INFO_AUTHENTIFICATION_FAIL");
            //    string strScript = String.Format("<script language=javascript> alert('" + msg + "'); document.location.href = '{0}';</script>", "./indexWinForm.aspx");
            //    Page.RegisterClientScriptBlock("reload", strScript);
            //}
        }

        protected void imgCancel_Click(object sender, ImageClickEventArgs e)
        {
            string strScript = " ";
            strScript = "<script language=javascript> self.opener = self;  window.close(); </script>;";

            Page.RegisterStartupScript("OnCancel", strScript);
        }

    }
}
