<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ObjectCommander.aspx.cs" Inherits="BISTel.PeakPerformance.Web.EES.ObjectCommander" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Object Commander</title>
    <script type="text/javascript" language="javascript" src="./scripts/object.js"></script>
	<script type="text/javascript" language="javascript">
		var path = "EES/DLLS";
	
		var timer;
	
		function onLoadEvent()
		{
			// ObjectLoader의 Control이 로딩되지 않았다면, 기다리기 위한 것.
			timer = setTimeout('callFrameFunction()', 100);
		}
		
		function callFrameFunction()
		{
			if (parent.frames.item('loadFrame') != null)
			{
				if (parent.frames.item('loadFrame').formLoader.WinForm != null)
				{
					clearTimeout(timer);
					parent.frames.item('loadFrame').loadObject("<%=DllName %>", "<%=ClassName %>", "<%=ServerName %>", path, "<%=SessionXML %>", "<%=QueryXML%>", "<%=URL %>", "<%=Port %>", "<%=Function %>", "<%=PhysicalPath.Replace("\\", "\\\\") %>", "<%=BrowserVersion %>", "<%=ClientIP %>");
				}
			}
		}
	</script>
</head>
<body onload="onLoadEvent()">
    <form id="formCommand" runat="server">
    <div>
		<input type="hidden" name="queryxml" /> <input type="hidden" name="dllname" /> <input type="hidden" name="classname" />
		<input type="hidden" value="false" name="sessionCheck" />
    </div>
    </form>
</body>
</html>
