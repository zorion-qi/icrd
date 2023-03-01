<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Web.EES.ThemaB.MainMenu" CodeBehind="MainMenu.aspx.cs" EnableEventValidation="true" AutoEventWireup="True" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html xmlns="http://www.w3.org/1999/xhtml">
	<head>
		<title>EES System</title>
	</head>
	<frameset rows="100,*" cols="*" frameborder="NO" border="0" framespacing="0">
		<frame src="topmenu.aspx?thema=<%=Thema %>&skin=<%=Skin %>" name="topFrame" scrolling="no" noresize>
		<frameset cols="160,*" frameborder="NO" border="0" framespacing="0">
			<frame src="leftmenu.aspx?thema=<%=Thema %>&skin=<%=Skin %>" name="leftFrame" scrolling="no" noresize>
			<% 
                switch (base.ApplicationName.ToUpper())
                {
                    case "EFDC":
            %>
            <frameset rows="*, 0" frameborder="0" border="0" framespacing="0">
                <frame src="../../ObjectLoader.aspx" name="loadFrame" />
                <frame src="main.htm" name="mainFrame" />
            </frameset>
			<%
                        break;
                    
                    default:
            %>
            <frame src="main.htm" name="mainFrame">
            <%
                        break;
                 }
			%>
		</frameset>
	</frameset>
</html>
