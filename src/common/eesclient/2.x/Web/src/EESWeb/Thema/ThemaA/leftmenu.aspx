<%@ Page language="c#" Inherits="WebApp.Thema.ThemaA.LeftMenu" CodeBehind="LeftMenu.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>LeftMenu</title>
		<meta content="Microsoft Visual Studio 7.0" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<script language="javascript" src="leftMenu.js"></script>
		<LINK href="<%=_menuSkinPath%>menu.css" type="text/css" rel="stylesheet">
	</HEAD>
	<body>
		<form method="post" runat="server">
			<TABLE height="100%" cellSpacing="0" cellPadding="0" width="177" bgColor="#f7f7f7" border="0">
				<TR>
					<TD vAlign="top">
						<TABLE cellSpacing="0" cellPadding="0" border="0">
							<tr>
								<td height="84"><img src="<%=_menuSkinPath%>left_img.jpg" width="160" height="84"></td>
							</tr>
							<TR>
								<TD align="left" background="<%=_menuSkinPath%>left_title_bg.gif" height="40">
									<table cellSpacing="0" cellPadding="0" width="150" border="0">
										<tr>
											<td align="center" width="12"><IMG height="16" src="<%=_menuSkinPath%>icon_left_title.gif" width="6"></td>
											<td class="MenuTitle">&nbsp;&nbsp;<asp:label id="lblTitle" runat="server"></asp:label></td>
										</tr>
									</table>
								</TD>
							</TR>
							<!-- Equipment Model -->
							<TR>
								<TD align="center" bgColor="#f7f7f7">
									<table cellSpacing="0" cellPadding="0" width="166" border="0">
										<tr>
											<td height="8"></td>
										</tr>
										<tr>
											<td style="HEIGHT: 11px">&nbsp;
												<asp:image id="imgModel" runat="server" Visible="False" ImageUrl="<%=_menuSkinPath%>icon_left_arrow_g.gif">
												</asp:image>&nbsp;&nbsp;<asp:dropdownlist id="ddlEqpModelID" runat="server" Visible="False" CssClass="DropDown" AutoPostBack="True"></asp:dropdownlist></td>
										</tr>
										<tr>
											<td height="8"></td>
										</tr>
									</table>
								</TD>
							</TR>
							<!-- Equipment Model End -->
							<TR>
								<TD align="center" bgColor="#f7f7f7">
									<table class="MenuItem" cellSpacing="0" cellPadding="0" width="166" border="0">
										<tr>
											<td bgColor="#dcd8cf" height="1"></td>
										</tr>
										<!-- ItemHtml -->
										<%# itemHtml %>
										<!-- Item END --></table>
								</TD>
							</TR>
						</TABLE>
					</TD>
				</TR>
			</TABLE>
			<asp:label id="lblItem" style="Z-INDEX: 102; LEFT: 185px; POSITION: absolute; TOP: 36px" runat="server"
				Visible="False"></asp:label><asp:label id="lblMenu" style="Z-INDEX: 101; LEFT: 186px; POSITION: absolute; TOP: 9px" runat="server"
				Visible="False"></asp:label></form>
	</body>
</HTML>
