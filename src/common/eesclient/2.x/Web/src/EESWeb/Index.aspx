<%@ Register TagPrefix="uc1" TagName="MainLogin" Src="./Controls/MainLogin.ascx" %>
<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Web.EES.Index" CodeBehind="Index.aspx.cs" EnableEventValidation="true" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html xmlns="http://www.w3.org/1999/xhtml">
	<head>
		<title>EES System</title>
		<meta content="Microsoft Visual Studio 7.0" name="GENERATOR" />
		<meta content="C#" name="CODE_LANGUAGE" />
		<meta content="JavaScript" name="vs_defaultClientScript" />
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
		<meta http-equiv="Cache-Control" content="No-Cache" />
		<meta http-equiv="Pragma" content="No-Cache" />
		<link href="./StyleSheets/style.css" type="text/css" rel="stylesheet" />
		<!-- ActiveX Control 패치에 대응 자바스크립트 -->
		<script language="javascript" type="text/javascript" src="./Scripts/object.js"></script>
		<script language="javascript" type="text/javascript">
		
			var clrMajor = '<%=CLRVersionMajor %>';
			var clrMinor = '<%=CLRVersionMinor %>';
			var clrBuild = '<%=CLRVersionBuild %>';
		
		  function OpenBackgroundContainer()
		  {
		       var top = screen.height;
			   var left = screen.width;
			   var win = window.open("BackgroundContainer.aspx?dllname=BaseUserCtrl.dll&classname=BISTel.PeakPerformance.UI.BaseUserCtrl.BackgroundFrm&func=EES:REPORT:SPCREPORT","BackgroundContainer","'resizable=no, width=1, height=1, top="+top+", left="+left +"'");
			   window.focus();
		  }

          var openedMenu = "";

          function _togles(id)
          {
             if(document.getElementById(id).style.display == 'none') 
             {
               if(openedMenu != "")
                   document.getElementById(openedMenu).style.display = "none";

               document.getElementById(id).style.display='block';
               openedMenu = id;
             } 
             else 
             {
               document.getElementById(id).style.display='none';
               openedMenu = "";
            }
          }
          
          function onLoadEvent()
          {
          
        
          
			document.Portal.Migrated_MainLogin_txtID.focus();
			
			if (clrMajor < 2)
			{
				var width = 400;
				var height = 300;
				var openX = screen.width / 2 - (width / 2);
				var openY = screen.height / 2 - (height / 2);

				var property = 'resizable=no, toolbar=no, left=' + openX + ', top=' + openY + ', width=' + width + ', height=' + height;
				
				alert(property);
				
				window.open('StartupKit.aspx', '_bistel_client_setup', property).focus();
			}

          }

        </script>
        
<style type="text/css">
<!--
.style1 {
	color: #D66F24;
	font: bold 10px Verdana;
}
body {
	margin: 0px;
	vertical-align: bottom;
}
.site {
	width: 148px;
	text-align: left;
	font: 11px Arial;
	color: #999999;
	border: 1px solid #cccccc;
}
a:link {
	font: 11px Arial;
	color: #aaaaaa;
	text-decoration: none;
}
a:visited {
    color : #aaaaaa;
	text-decoration: none;
}
a:hover {
	font: 11px Arial;
	color: #666666;
	text-decoration: none;
}
a:active {
	font: 11px Arial;
	color: #666666;
	text-decoration: none;
}
.mainbg {
	background: url(images/login/page_bg.jpg) repeat-x;
}
.FormsStyle {
	font: 11px Arial;
	color: #7EA9DD;
	background: #D7E9F5;
	border: 1px solid #8FB0CF;
	width: 100px;
}
#Layer1 {
	position:absolute;
	left:0;
	top:0;
	width:100%;
	height:100%;
	z-index:1;
	background-color: #CCCCCC;
}

-->
</style>
	</head>
	<body onload="onLoadEvent()">  <!-- document.Portal.Migrated_MainLogin_txtID.focus();"-->
		<form id="Portal" method="post" runat="server">
		
     <!--       <script type="text/javascript" language="javascript">
                LPKPatcher();
                FetchObjectFWInstaller();

                if(FWInstaller.SecurityConfig('<%#_sUrl%>','','EES_Zone'))
                {
	                alert('닷넷 보안 패치를 하였습니다. \n브라우저를 다시 띄우시길 바랍니다');
                }
                
            </script>
-->		
			<div style="visibility:hidden">
			
			</div>
			<table style="width:100%; height:150" border="0" cellpadding="0" cellspacing="0">
              <tr>
                <td>&nbsp;</td>
              </tr>
            </table>
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
              <tr>
               <td style="width:45%" align="right" valign="top" class="mainbg"><script type="text/javascript" language="javascript">MainFlashActiveXFetch1();</script>
                    <script type="text/javascript" src="ieupdate.js"></script></td> 
                <td align="left" valign="top" class="mainbg">
                    <table width="526" border="0" cellspacing="0" cellpadding="0">
                      <tr>
                        <td style="height:48; background-image:url(images/login/info_bg11.gif)">&nbsp;</td>
                        <td><img alt="" src="images/login/info_bg12.jpg" width="22" height="48" /></td>
                      </tr>
                      <tr>
                        <td><script type="text/javascript" language="javascript">MainFlashActiveXFetch2();</script>
                              <script type="text/javascript" src="ieupdate.js"></script></td>
                        <td><img src="images/login/info_bg22.jpg" width="22" height="247" alt="" /></td>
                      </tr>
                      <tr>
                        <td style="background-image:url(images/login/info_bg31.jpg)"><img alt="" src="images/login/info_bg31.jpg" width="8" height="22" /></td>
                        <td><img alt="" src="images/login/info_bg32.jpg" width="22" height="22" /></td>
                      </tr>
                     </table>
   
                    <table width="526"  border="0" cellpadding="0" cellspacing="0">				
			        <tr>
			            <td style="width:526" ><uc1:mainlogin id="Migrated_MainLogin" runat="server"></uc1:mainlogin></td>
			        </tr>
			        </table>
				    
                    <table width="526" border="0" cellpadding="0" cellspacing="0">
                      <tr>
                        <td align="right" style="padding-right:10px" class ="style1">
							<asp:DropDownList ID="ddlCLRList" runat="server">
							</asp:DropDownList> &nbsp; installed</td>
                      </tr>
                      <tr>
                        <td align="right" style="height:15; padding-right:10px"><img alt="" src="images/login/text_copy.gif" width="294" height="8" /></td>
                      </tr>
                      <tr>
                        <td align="right" style="height:20; padding-right:10px"><img alt="" src="images/login/text_site.gif" /><img alt="" src="images/login/combo.gif" width="150" height="19" style="CURSOR:hand" onclick="_togles('site')"/></td>
                      </tr>
                      <tr>
                        <td align="right" style="padding-right:10px"><div class="site" id="site" style='display: none'> <a href="http://www.bistel.co.kr" target="_blank">&nbsp; - BISTel Korea Web</a><br />
                            <a href="http://www.bistel.co.kr/eng/index_eng.asp" target="_blank">&nbsp;  - BISTel English Web</a> </div></td>
                      </tr>
                      <tr>
                      </tr>
                  </table>
              </td>
  </tr>
</table>
		</form>
	</body>
</html>
