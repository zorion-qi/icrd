<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Web.EES.ThemaB.LeftMenu" CodeBehind="LeftMenu.aspx.cs" EnableEventValidation="true" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html>
	<head>
		<title>LeftMenu</title>
		<meta content="Microsoft Visual Studio 7.0" name="GENERATOR" />
		<meta content="C#" name="CODE_LANGUAGE" />
		<meta content="JavaScript" name="vs_defaultClientScript" />
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
		<script language="javascript" src="leftMenu.js"></script>
		<link href="<%=_menuSkinPath%>menu.css" type="text/css" rel="stylesheet" />
	</head>
	<body>
	<form method="post" runat="server">
	
	<table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0">
		<tr>
			<td width="160" height="100" valign="top">
			<!--left frame :시작 (폭= 프레임사이즈 ) -->
			<!--left Image table : 시작 -->
			<table width="100%" border="0" cellspacing="0" cellpadding="0">
				<tr>
					<td><img src="<%=_menuSkinPath%>left_img.jpg" /></td>
				</tr>
			</table>
			<!--left Image table : 끝 -->
			<!--left Menu Title table : 시작 -->
			<table width="100%" border="0" cellspacing="0" cellpadding="0">
				<tr>
					<td width="6" height="5"><img src="<%=_menuSkinPath%>left_title_01.gif"></td>
					<td background="<%=_menuSkinPath%>left_title_02.gif"><img src="<%=_menuSkinPath%>space.gif"></td>
					<td width="6"><img src="<%=_menuSkinPath%>left_title_03.gif"></td>
				</tr>
				<tr>
					<td><img src="<%=_menuSkinPath%>left_title_04.gif"></td>
					<td background="<%=_menuSkinPath%>left_title_05.gif" class="LMenuTitle"><asp:label id="lblTitle" runat="server"></asp:label></td>
					<td><img src="<%=_menuSkinPath%>left_title_06.gif"></td>
				</tr>
				<tr>
					<td height="10"><img src="<%=_menuSkinPath%>left_title_07.gif"></td>
					<td background="<%=_menuSkinPath%>left_title_08.gif"><img src="<%=_menuSkinPath%>space.gif"></td>
					<td><img src="<%=_menuSkinPath%>left_title_09.gif"></td>
				</tr>
			</table>
			<!--left Menu Title table : 끝 -->
			  
			<!--left SubMenu table : 시작 -->
			<table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0">
				<tr>
					<td width="6" height="100%" background="<%=_menuSkinPath%>left_sub_04.gif"></td>
					<td valign="top" background="<%=_menuSkinPath%>left_sub_05.gif">
					  
						<table width="100%" border="0" cellspacing="0" cellpadding="0">
							<!-- 서브메뉴item(over) :시작-->
							<%# itemHtml %>
							<!-- 서브메뉴item :끝-->
						</table>
					  
					</td>
					<td width="6" background="<%=_menuSkinPath%>left_sub_06.gif"></td>
				</tr>
				<tr>
					<td background="<%=_menuSkinPath%>left_sub_04.gif"><img src="<%=_menuSkinPath%>left_sub_07.gif"></td>
					<td valign="top" background="<%=_menuSkinPath%>left_sub_05.gif"><img src="<%=_menuSkinPath%>left_sub_08.gif"></td>
					<td background="<%=_menuSkinPath%>left_sub_06.gif"><img src="<%=_menuSkinPath%>left_sub_09.gif"></td>
				</tr>
			</table>
			<!--left SubMenu table : 끝 -->	  
			<!--left frame : 끝 -->    
			  
			  
			  
			</td>
			<td valign="top" bgcolor="#C1B7DD">
			<!--main frame : 시작 -->
			Main page
			<!-- main frame : 끝 --></td>
		</tr>
	</table>		
			
			
			
			<asp:label id="lblItem" style="Z-INDEX: 102; LEFT: 185px; POSITION: absolute; TOP: 36px" runat="server"
				Visible="False"></asp:label><asp:label id="lblMenu" style="Z-INDEX: 101; LEFT: 186px; POSITION: absolute; TOP: 9px" runat="server"
				Visible="False"></asp:label>
	</form>
	</body>
</HTML>
