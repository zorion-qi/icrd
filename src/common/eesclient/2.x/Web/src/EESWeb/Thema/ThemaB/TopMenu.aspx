<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Web.EES.ThemaB.TopMenu" CodeBehind="TopMenu.aspx.cs" EnableEventValidation="true" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD html 4.0 Transitional//EN" >
<html xmlns="http://www.w3.org/1999/xhtml">
	<head>
		<title>TopMenu</title>
		<meta content="Microsoft Visual Studio 8.0" name="GENERATOR" />
		<meta content="C#" name="CODE_LANGUAGE" />
		<meta content="JavaScript" name="vs_defaultClientScript" />
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
		<link href="<%=_menuSkinPath%>menu.css" type="text/css" rel="stylesheet" />
		<script type="text/javascript" language="javascript" src="../../Scripts/object.js"></script>
		<script type="text/javascript" language="javascript" src="topMenu.js"></script>
		<script type="text/JavaScript" language="javascript">
			<!--

			function MM_findObj(n, d) 
			{ //v4.01
			    var p,i,x;
			     
			    if(!d) d = document; 
			    if((p=n.indexOf("?")) > 0 && parent.frames.length) 
			    {
				    d = parent.frames[n.substring(p+1)].document; 
				    n = n.substring(0,p);
				}
			    
			    if(!(x=d[n])&&d.all) 
			        x=d.all[n]; 
			        
			    for (i=0;!x&&i<d.forms.length;i++) 
			        x = d.forms[i][n];
			        
			    for(i=0;!x&&d.layers&&i<d.layers.length;i++) 
			        x = MM_findObj(n,d.layers[i].document);
			        
			    if(!x && d.getElementById) 
			        x = d.getElementById(n); 
			    
			    return x;
			}
			
			function MM_swapImgRestore() 
			{ //v3.0
			    var i,x,a=document.MM_sr; 
			    for(i=0; a &&i<a.length && (x=a[i]) && x.oSrc;i++) 
			        x.src = x.oSrc;
			}

			function MM_swapImage() 
			{ //v3.0
			    var i,j=0,x,a=MM_swapImage.arguments; 
			    document.MM_sr=new Array; 
			
			    for(i=0;i<(a.length-2);i+=3)
			    if ((x=MM_findObj(a[i]))!=null)
			    {
			        document.MM_sr[j++]=x; 
			        if(!x.oSrc) 
			            x.oSrc=x.src; 
			        x.src=a[i+2];
			    }
			}

			function MM_jumpMenu(targ,selObj,restore)
			{ //v3.0
			    eval(targ+".location='"+selObj.options[selObj.selectedIndex].value+"'");
			    if (restore) 
			        selObj.selectedIndex=0;
			}
	
			function MM_reloadPage(init) 
			{  //reloads the window if Nav4 resized
			    if (init==true) with (navigator) 
			    { 
			        if ((appName=="Netscape")&&(parseInt(appVersion)==4)) 
			        {
				        document.MM_pgW = innerWidth; 
				        document.MM_pgH = innerHeight; 
				        onresize = MM_reloadPage; 
				    }
				}
			    else if (innerWidth!=document.MM_pgW || innerHeight!=document.MM_pgH) 
			        location.reload();
			}
			
			function ShowHideFrame()
			{
			    if(parent.document.getElementsByName('leftFrame')[0].parentNode.cols == '0,*')
			        parent.document.getElementsByName('leftFrame')[0].parentNode.cols = '160,*';
			    else
			        parent.document.getElementsByName('leftFrame')[0].parentNode.cols = '0,*'; 
			}
			
			MM_reloadPage(true);
			
			function onLoadEvent()
			{
				ShowHideFrame();
			}
			
			//-->
		</script>
	</head>
	<body onload ="onLoadEvent()">
		<form id="Form1" method="post" runat="server">
			<table width="100%" border="0" cellpadding="0" cellspacing="0" style="background-image:url(<%=_menuSkinPath%>top_bg.jpg)">
				<tr>
					<td style="width:721"><img height="70" src="<%=_menuSkinPath%>top_main.gif" width="721" alt="" /></td>
					<td><img src="<%=_menuSkinPath%>space.gif" alt="" /></td>
					<td style="background-image:url(<%=_menuSkinPath%>top_tail.jpg); width:280px; padding-top:5px" align="right" valign="top"><!--헤더부분 :시작 -->
							<table border="0" cellpadding="0" cellspacing="0">
								<tr>
									<td valign="middle" class="Header" style="height: 15px">
										User :
										<asp:Label id="lblUser" runat="server"></asp:Label>
										&nbsp; | &nbsp; &nbsp;&nbsp;
									</td>
									<td style="width:10px; height: 15px">
										<asp:ImageButton ID="imgBtnLogout" runat="server" ImageUrl="~/images/icon_logout.gif"
											OnClick="imgBtnLogout_Click" /></td>
								</tr>
								<tr>
									<td style="height:20px" align="right"><asp:DropDownList id="ddlAppName" runat="server" Width="80px" CssClass="ComboStyle1"></asp:DropDownList></td>
								</tr>
							</table>
						<!--헤더부분 : 끝 -->
					</td>
				</tr>
			</table>
			<!--상단 이미지 : 끝 -->
			<!--하단-버튼,메뉴바:시작 -->
			<table width="100%" border="0" cellspacing="0" cellpadding="0">
				<tr>
					<td style="width:160px"><a href="javascript:ShowHideFrame();" onmouseout="MM_swapImgRestore()" onmouseover="MM_swapImage('area_btn','','<%=_menuSkinPath%>top_area_hide_o.gif',1)">
						<img style="border:0" src="<%=_menuSkinPath%>top_area_hide.gif" id="area_btn" width="160" height="30" alt="" /></a></td>
					<td style="background-image:url(<%=_menuSkinPath%>top_menu_bg.gif)">
						<!--메뉴바 : 시작 -->
						<table cellspacing="0" cellpadding="0" width="<%=_menuWidth%>" border="0">
							<tr>
								<%# topHtml %>
							</tr>
						</table>
						<!--메뉴바 : 끝 -->
					</td>
				</tr>
			</table>
			<%# itemHtml %>
		</form>
	</body>
</html>
