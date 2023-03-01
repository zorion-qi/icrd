<%@ Page language="c#" Inherits="WebApp.Thema.ThemaA.MainMenu" CodeBehind="MainMenu.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<head>
		<TITLE>eMPA System</TITLE>
	</head>
	<frameset rows="103,*" cols="*" frameborder="NO" border="0" framespacing="0">
		<frame src="topmenu.aspx?thema=<%=Request.Params.Get("thema") %>&skin=<%=Request.Params.Get("skin") %>" name="topFrame" scrolling="no" noresize>
		<frameset cols="160,*" frameborder="NO" border="0" framespacing="0">
			<frame src="leftmenu.aspx?thema=<%=Request.Params.Get("thema") %>&skin=<%=Request.Params.Get("skin") %>" name="leftFrame" scrolling="no" noresize>
			<frame src="main.htm" name="mainFrame">
		</frameset>
	</frameset>
</HTML>
