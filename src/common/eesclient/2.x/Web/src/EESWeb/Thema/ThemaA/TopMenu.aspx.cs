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

namespace WebApp.Thema.ThemaA
{
	/// <summary>
	/// Summary description for TopMenu.
	/// </summary>
	public partial class TopMenu : System.Web.UI.Page
	{
		protected string topHtml;
		protected string itemHtml;
		protected string imgBg;
		protected string _menuSkinPath;
		protected string _menuSkinName;
		protected int    _menuWidth = 860;
        private XmlNodeList nodesApplication;

		
		protected void Page_Load(object sender, System.EventArgs e)
		{
			if(Session["Application"] == null)
			{
				Response.Write("<script language=javascript>parent.location.href='../../index.aspx';</script>");
			}
			else
			{
				//Skin 정보 얻기
				this._menuSkinPath = string.Format("{0}/Menu/", Request.Params.Get("skin"));
				
				string[] skins = this._menuSkinPath.Split('/');
				if(skins.Length > 0)
				{
					this._menuSkinName = skins[0];
				}
				
				this.imgBg = this._menuSkinPath+"top_menu_bg.gif";//ori out
				
                             
                //search application name from configuration.xml
		        string path    = HttpContext.Current.Request.ApplicationPath; //virtual directory
		        string vpath   = HttpContext.Current.Server.MapPath(path);  
		        string xmlFile = string.Empty;

		        XmlDocument doc = new XmlDocument();
		        doc.Load(vpath + @"\Configuration\Configuration.xml");
		        nodesApplication = doc.SelectNodes("/configuration/general/application_name/application");
                foreach (XmlNode node in nodesApplication)
                {
                    this.ddlAppName.Items.Add(node.Attributes["name"].Value);
                }
                //search application name from configuration.xml


				if(!Page.IsPostBack)
				{
					int idx = 0;
					for(int i=0;i<this.ddlAppName.Items.Count;i++)
					{
						if(this.ddlAppName.Items[i].Text == Session["Application"].ToString())
							idx = i;
					}
					this.ddlAppName.SelectedIndex = idx;
				}
			
				BISTel.PeakPerformance.Client.CommonLibrary.SessionData sd = (BISTel.PeakPerformance.Client.CommonLibrary.SessionData)Session[BISTel.PeakPerformance.Client.CommonLibrary.EESConstants.SESSION_DATA];
				this.lblUser.Text = sd.UserName;

				MenuHtml();
				InitMenuClick();
				Page.DataBind();
			}

		}


		private XmlNodeList LoadMenuXml()
		{
			//search menu file from configuration.xml
            string xmlFile  = string.Empty;
            string menufile = "";
            foreach (XmlNode node in nodesApplication)
            {
                if(node.Attributes["name"].Value == Session["Application"].ToString())
                {
                    menufile = node.Attributes["menufile"].Value;
                    break;
                }
            }

            xmlFile = Server.MapPath("../../Configuration/"+menufile);
			XmlDocument xmlDoc = new XmlDocument();
			xmlDoc.Load(xmlFile);
            //search menu file from configuration.xml

			XmlNode itemNode     = xmlDoc.SelectSingleNode("/service");
			XmlNodeList nodeList = itemNode.SelectNodes("menu");

			return nodeList;
		}

		private void MenuHtml()
		{
			StringBuilder sb = new StringBuilder();
			StringBuilder sbItem = new StringBuilder();
			
			XmlNodeList nodeList = this.LoadMenuXml();

			int menuCount   = nodeList.Count;
			int width		= _menuWidth/menuCount;
			int i=1;
			int j=1;

			foreach(XmlNode node in nodeList)
			{
				int count		= node.SelectNodes("item").Count;
				string strName	= node.Attributes["name"].Value;
                //string strType	= node.Attributes[1].Value;
                //string strModel = node.Attributes[2].Value;
                //string strFunc  = node.Attributes["url"].Value;

				sb.Append("	  <td>\n");
				sb.Append("		<table width='"+width+"' border=0 cellpadding=0 cellspacing=0>\n");
				sb.Append("		 <tr>\n");
				sb.Append("			<td width=6><img src="+this._menuSkinPath+"top_menu_lf.gif /></td>\n");
				sb.Append("			<td class='TopMenu' id='"+i+"' onMouseOver=TopMenuOver(this,"+count+",'"+this._menuSkinPath+"') onMouseOut=TopMenuOut(this) onclick=\"TopMenuClick(this,"+i+",'"+strName+"','"+this._menuSkinPath+"')\">"+strName+"</td>\n");
				sb.Append("			<td width=6><img src="+this._menuSkinPath+"top_menu_rt.gif /></td>\n");
				sb.Append("		 </tr>\n");
				sb.Append("		</table>\n");
				sb.Append("	   </td>\n");

				
				// ItemMenu HTML
				sbItem.Append("<DIV style='display:none' id='Menu_"+j+"'>\n");
				sbItem.Append("<DIV>\n");
				sbItem.Append("<TABLE cellSpacing=0 cellPadding=0 border=0 width='100%'>\n");
				sbItem.Append("	<tr>\n");
				sbItem.Append("		<td class='TSubMenuTableTop'><img src="+this._menuSkinPath+"icon_arr01.gif /></td>\n");
				sbItem.Append("	</tr>\n");

				XmlNodeList itemList = node.SelectNodes("item");

				// Item Menu Html
				//======================================================
				foreach(XmlNode itemNode in itemList)
				{
					string itemName	= itemNode.Attributes["name"].Value;
					string itemUrl	= itemNode.Attributes["url"].Value;
                    //string itemType	= itemNode.Attributes[2].Value;
                    //string strfunc  = itemNode.Attributes[3].Value;

                    //if(itemType=="N")
                    //    continue;
					
					sbItem.Append("	<tr>\n");
					sbItem.Append("		<td class='TSubMenuTable' onclick=\"parent.MenuClick('"+i+"','"+itemUrl+"','LeftMenu.aspx?skin="+this._menuSkinName+"&menuName="+strName+"&itemName="+itemName+"','"+this._menuSkinPath+"')\">\n");
					sbItem.Append("			<table width=100% border=0 cellpadding=0 cellspacing=0>\n");
					sbItem.Append("				<tr>\n");
					sbItem.Append("					<td class='TSubMenu' onmouseover=\"parent.MenuViewOver(this,'"+this._menuSkinPath+"');\" onmouseout=\"parent.MenuViewOut(this,'"+this._menuSkinPath+"')\"><img src="+this._menuSkinPath+"icon_arr03.gif>&nbsp;"+itemName+"</td>\n");
					sbItem.Append("				</tr>\n");
					sbItem.Append("				<tr>\n");
					sbItem.Append("					<td height=1 class='TSubMenuLine'><img src="+this._menuSkinPath+"space.gif></td>\n");
					sbItem.Append("				</tr>\n");
					sbItem.Append("			</table>\n");
					sbItem.Append("		</td>\n");
					sbItem.Append("	</tr>\n");
				}
				
				
				sbItem.Append("</TABLE>\n");
				sbItem.Append("</DIV>\n");
				sbItem.Append("</DIV>\n");

				i++;
				j++;
			}

			topHtml		= sb.ToString();
			itemHtml	= sbItem.ToString();
		}
 

		private void InitMenuClick()
		{
			StringBuilder sb = new StringBuilder();
			
			sb.Append("<SCRIPT LANGUAGE='JavaScript'>\n");
			sb.Append("InitMenuClick('"+this._menuSkinPath+"');\n");
						
			sb.Append("</SCRIPT>\n");

            Page.ClientScript.RegisterStartupScript(typeof(string), "MenuClick", sb.ToString());
            //Page.RegisterStartupScript("MenuClick", sb.ToString());	
		}

		#region Web Form Designer generated code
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

		private void imgLogout_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			Page.Session.Abandon();
			Response.Write("<script language=javascript>parent.location.href='../../index.aspx';</script>");
		}

		private void ImageButton1_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
		}

		private void ddlAppName_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			Session["Application"] = this.ddlAppName.SelectedItem.ToString();
			Response.Write("<script language=javascript>parent.location.href='MainMenu.htm';</script>");
		}
	}
}
