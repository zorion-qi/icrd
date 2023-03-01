<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Web.EES.BackgroundContainer" CodeBehind="BackgroundContainer.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Background</title>
		<META content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<META content="C#" name="CODE_LANGUAGE">
		<META content="JavaScript" name="vs_defaultClientScript">
		<META content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema"> <!-- <LINK REL="CONFIGURATION" HREF="http://localhost/ees/dlls/ees/MspcPage.dll.config" /> -->  <!--		<link rel="CONFIGURATION" href ="http://mitchell/ees/myapp.myconfig" /> -->
		<!-- ActiveX Control 패치에 대응 자바스크립트 -->
		<script language="javascript" src="./scripts/object.js"></script>
	</HEAD>
	<BODY style="PADDING-RIGHT: 0px; PADDING-LEFT: 0px; PADDING-BOTTOM: 0px; MARGIN: 0px; OVERFLOW: auto; PADDING-TOP: 0px">
		<FORM id="Form1" method="post" runat="server">
			<SCRIPT language="javascript">
				var tStart = new Date();
			</SCRIPT>
			<SCRIPT>
				var sDLLName = '<%=strDllName%>';
				var sClassName = '<%=strClassName%>';
			</SCRIPT>
			<!-- ActiveX Control 패치에 대응 자바스크립트 -->
			<script language="javascript">
				SmartClientActiveXFecth();
			</script>
			<INPUT type="hidden" name="queryxml"> <INPUT type="hidden" name="dllname"> <INPUT type="hidden" name="classname">&nbsp;
			<INPUT type="hidden" value="false" name="sessionCheck">
		</FORM>
		<DIV id="tmpHtml" style="DISPLAY: none"></DIV>
		<IE:DOWNLOAD id="CONTENT" style="BEHAVIOR: url(#default#download)" />
		<SCRIPT language="vbscript">
			Form1.WinForm.PageInfo "<%=sessionXml%>","<%=strQueryXml%>","<%=url%>","<%=port%>","<%=func%>","<%=physicalPath%>","<%=browserVersion%>","<%=clientIp%>"
		</SCRIPT>
		<script language="javascript">
			window.close();
		</script>
	</BODY>
</HTML>
