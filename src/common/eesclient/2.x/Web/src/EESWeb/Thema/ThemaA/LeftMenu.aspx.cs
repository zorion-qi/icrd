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
using System.Text;
using System.Xml;


namespace  WebApp.Thema.ThemaA
{
	/// <summary>
	/// Summary description for LeftMenu.
	/// </summary>
	public partial class LeftMenu : System.Web.UI.Page
	{
		protected string itemHtml;

		private string strModelType = string.Empty;
		protected string _menuSkinPath;
		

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
				
				if(!Page.IsPostBack)
				{
					this.lblMenu.Text = Request["menuName"] != null ? Request["menuName"] : "";
					this.lblItem.Text = Request["itemName"] != null ? Request["itemName"] : "";

					ItemHtml();			
					Page.DataBind();
				}
			}
		}


		private XmlDocument LoadXmlDocument()
		{
			 //search menu file from configuration.xml
	        string path    = HttpContext.Current.Request.ApplicationPath; //virtual directory
	        string vpath   = HttpContext.Current.Server.MapPath(path);  
	        string xmlFile = string.Empty;
            string menufile = "";

	        XmlDocument doc = new XmlDocument();
	        doc.Load(vpath + @"\Configuration\Configuration.xml");
	        XmlNodeList nodesApplication = doc.SelectNodes("/configuration/general/application_name/application");
            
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

			return xmlDoc;
		}

		private void ItemHtml()
		{
			XmlDocument doc = LoadXmlDocument();

			string xPath1;
			string xPath2;
			
			if(this.lblMenu.Text==null || this.lblMenu.Text=="")
			{
				xPath1 = String.Format("/service/menu[1]");
				xPath2 = String.Format("/service/menu[1]/item");
			}
			else
			{
				xPath1 = String.Format("/service/menu[@name='{0}']", this.lblMenu.Text);
				xPath2 = String.Format("/service/menu[@name='{0}']/item", this.lblMenu.Text);	
			}
			
			//Item Menu Title
			XmlNode nodePath = doc.SelectSingleNode(xPath1);
			this.lblTitle.Text = nodePath.Attributes["name"].Value;

			XmlNode nodeElement = doc.DocumentElement;
			XmlNodeList nodeList = nodeElement.SelectNodes(xPath2);

			StringBuilder sb = new StringBuilder();

			int i=1;
			bool   doesClick = true;
			string initUrl   = "";
			int	   initNo	 = 0;

			foreach(XmlNode node in nodeList)
			{
				string strName		= node.Attributes["name"].Value;
				string strUrl		= node.Attributes["url"].Value;
				string strTypeName	= string.Empty;
				
                //====================================================
				sb.Append("	<tr>\n");
				sb.Append("		<td class='LSubMenu' id='"+i+"' onclick=MenuItemClick(this,'"+strUrl+"','"+this._menuSkinPath+"')  onmouseover=MenuItemOver(this,'"+this._menuSkinPath+"') onmouseout=MenuItemOut(this,'"+this._menuSkinPath+"')><img src="+this._menuSkinPath+"icon_arr03.gif align=middle />&nbsp;"+strName+"</td>\n");
				sb.Append("	</tr>\n");
				sb.Append("	<tr>\n");
				sb.Append("		<td class='LSubMenuLine'><img src="+this._menuSkinPath+"space.gif></td>\n");
				sb.Append("	</tr>\n");


				// Model 선택후 TopMenu Click시 LeftMenu 확인후 MainView 확인
				strTypeName = strName;
				if(initUrl == "")
				{
					initNo	= i;
					initUrl	= strUrl;
				}

				// Top Menu Click 식 처음 Item Menu View
				//==================================================
				if(doesClick)
				{
					if(this.lblItem.Text==null || this.lblItem.Text == "")
					{
						InitItemClick(i, strUrl);
						doesClick = false;
					}
					
						//Top Menu Item Click 시 처음 Item Menu Click Event
						//====================================================
					else if(strName.ToUpper() == this.lblItem.Text.ToUpper())
					{
						if(strTypeName == strName)
						{
							InitItemClick(i, strUrl);
						}
						else
						{
							InitItemClick(initNo, initUrl);
						}
						doesClick = false;
					}
				}
		
				i++;
			}

			this.itemHtml = sb.ToString();
		}


		private void InitItemClick(int objId, string url)
		{
			StringBuilder sb = new StringBuilder();
			
			sb.Append("<SCRIPT LANGUAGE='JavaScript'>\n");
			sb.Append("InitItemClick('"+objId+"','"+url+"','"+this._menuSkinPath+"');\n");
			sb.Append("</SCRIPT>\n");

            Page.ClientScript.RegisterStartupScript(typeof(string), "itemClick", sb.ToString());
            //Page.RegisterStartupScript("itemClick",sb.ToString());	
		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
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
