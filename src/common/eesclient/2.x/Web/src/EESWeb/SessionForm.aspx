<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Web.EES.SessionForm" CodeBehind="SessionForm.aspx.cs" AutoEventWireup="True" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>SessionForm</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<script language="javascript">
			parent.document.all("sessionCheck").value="<%=sessionData%>";
			if(parent.document.all("WinForm") != null)
			{
				parent.document.forms("Form1").WinForm.SetSessionData("<%=sessionData%>");
				//parent.document.forms("Form1").WinForm.RequestComplete("T");
			}
			
		</script>
	</HEAD>
	<body>
		<form method="post" runat="server">
			<FONT face="±¼¸²"></FONT>
		</form>
	</body>
</HTML>
