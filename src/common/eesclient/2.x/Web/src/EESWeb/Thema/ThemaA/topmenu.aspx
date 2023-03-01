<%@ Page language="c#" Inherits="WebApp.Thema.ThemaA.TopMenu" CodeBehind="TopMenu.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>TopMenu</title>
		<meta content="Microsoft Visual Studio 7.0" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<script language="javascript">
		</script>
		<script language="javascript" src="topMenu.js"></script>
		<script type="text/JavaScript">
			<!--

			function MM_swapImgRestore() { //v3.0
			var i,x,a=document.MM_sr; for(i=0;a&&i<a.length&&(x=a[i])&&x.oSrc;i++) x.src=x.oSrc;
			}

			function MM_findObj(n, d) { //v4.01
			var p,i,x;  if(!d) d=document; if((p=n.indexOf("?"))>0&&parent.frames.length) {
				d=parent.frames[n.substring(p+1)].document; n=n.substring(0,p);}
			if(!(x=d[n])&&d.all) x=d.all[n]; for (i=0;!x&&i<d.forms.length;i++) x=d.forms[i][n];
			for(i=0;!x&&d.layers&&i<d.layers.length;i++) x=MM_findObj(n,d.layers[i].document);
			if(!x && d.getElementById) x=d.getElementById(n); return x;
			}

			function MM_swapImage() { //v3.0
			var i,j=0,x,a=MM_swapImage.arguments; document.MM_sr=new Array; for(i=0;i<(a.length-2);i+=3)
			if ((x=MM_findObj(a[i]))!=null){document.MM_sr[j++]=x; if(!x.oSrc) x.oSrc=x.src; x.src=a[i+2];}
			}

			function MM_jumpMenu(targ,selObj,restore){ //v3.0
			eval(targ+".location='"+selObj.options[selObj.selectedIndex].value+"'");
			if (restore) selObj.selectedIndex=0;
			}
	
			function MM_reloadPage(init) {  //reloads the window if Nav4 resized
			if (init==true) with (navigator) {if ((appName=="Netscape")&&(parseInt(appVersion)==4)) {
				document.MM_pgW=innerWidth; document.MM_pgH=innerHeight; onresize=MM_reloadPage; }}
			else if (innerWidth!=document.MM_pgW || innerHeight!=document.MM_pgH) location.reload();
			}
	
	        function ShowHideFrame()
			{
			    if(parent.document.getElementsByName('leftFrame')[0].parentNode.cols == '0,*')
			        parent.document.getElementsByName('leftFrame')[0].parentNode.cols = '160,*';
			    else
			        parent.document.getElementsByName('leftFrame')[0].parentNode.cols = '0,*'; 
			}
			
			MM_reloadPage(true);
			//-->
		</script>
		<LINK href="<%=_menuSkinPath%>menu.css" type="text/css" rel="stylesheet">
	</HEAD>
	<body>
		<form method="post" runat="server">
			<!--상단 이미지 :시작 -->
			<table cellSpacing="0" cellPadding="0" width="100%" background="<%=_menuSkinPath%>top_bg.jpg" border="0">
				<tr>
					<td width="721"><IMG height="70" src="<%=_menuSkinPath%>top_main.jpg" width="721"></td>
					<td><IMG height="1" src="<%=_menuSkinPath%>space.gif" width="1"></td>
					<td style="PADDING-TOP: 5px" vAlign="top" align="right" width="280" background="<%=_menuSkinPath%>top_tail.jpg">
						<!--헤더부분 :시작 -->
						<table height="20" cellSpacing="0" cellPadding="0" width="100%" border="0">
							<tr>
								<td class="Header" vAlign="middle"><IMG height="3" src="<%=_menuSkinPath%>icon_02.gif" width="3" align="absMiddle">
									USER:
									<asp:Label id="lblUser" runat="server"></asp:Label></td>
								<td width="10">&nbsp;</td>
								<td class="Header" vAlign="middle" width="60"><IMG height="3" src="<%=_menuSkinPath%>icon_02.gif" width="3" align="absMiddle">
									LOGOUT</td>
								<td width="10"></td>
								<td>
									<asp:DropDownList id="ddlAppName" runat="server" AutoPostBack="True" Width="80px"></asp:DropDownList>
								</td>
							</tr>
						</table>
					</td> <!--헤더부분 : 끝 -->
				</tr>
			</table>
			<!--상단 이미지 : 끝 -->
			<!--하단-버튼,메뉴바:시작 -->
			<table cellSpacing="0" cellPadding="0" width="100%" border="0">
				<tr>
					<td width="160"><A href="javascript:ShowHideFrame();" onmouseover="MM_swapImage('area_btn','','<%=_menuSkinPath%>top_area_hide_o.gif',1)" onmouseout="MM_swapImgRestore()"
							><img src="<%=_menuSkinPath%>top_area_hide.gif" name="area_btn" width="160" height="30" border="0"
								id="area_btn"></A></td>
					<td>
						<table cellSpacing="0" cellPadding="0" width="100%" border="0">
							<tr>
								<%# topHtml %>
							</tr>
						</table>
					</td>
				</tr>
			</table>
			<%# itemHtml %>
		</form>
	</body>
</HTML>
