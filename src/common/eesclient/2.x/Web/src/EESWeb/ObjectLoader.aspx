<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ObjectLoader.aspx.cs" Inherits="BISTel.PeakPerformance.Web.EES.ObjectLoader" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Object Loader</title>
    <script type="text/javascript" language="javascript" src="Scripts/object.js"></script>
    <script type="text/javascript" language="javascript">
        function loadObject(dllName, className, serverName, path, sessionXML, queryXML, url, port, func, physicalPath, browserVersion, clientIP)
        {
			if (document.formLoader.WinForm != null)
			{
				document.formLoader.WinForm.SetParameters(dllName, className, serverName, path, sessionXML, queryXML, url, port, func, physicalPath, browserVersion, clientIP);
				document.formLoader.WinForm.LoadControl();
			}
        }
    </script>
</head>
<body style="margin-top:0; margin-left:0; margin-right: 0; margin-bottom:0;">
    <form id="formLoader" runat="server">
    <div style="width:100%; height:100%; z-index:0;">
        <script type="text/javascript" language="javascript">
			FetchObjectFor<%=ApplicationName %>('<%=ApplicationName %>');
        </script>
    </div>
    </form>
</body>
</html>
