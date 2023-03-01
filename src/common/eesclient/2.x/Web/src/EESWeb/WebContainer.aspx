<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebContainer.aspx.cs" Inherits="BISTel.PeakPerformance.Web.EES.WebContainer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>EES</title>
	<script type="text/javascript" language="javascript" src="./scripts/object.js"></script>
	<script language="javascript">
		  function OpenDotNetCheck()
		  {
		       var top = screen.height;
			   var left = screen.width;
			   var win = showModalDialog("SetupCheckMain.aspx",window,"dialogHeight:370px");
		  }
    </script>
	
</head>
<body>
    <form id="mainForm" method="post" runat="server">
    
            <script language="javascript"  >
                OpenDotNetCheck();
            </script>

			<script type="text/javascript" language="javascript">
				XLoad('<%= this.url %>');
			</script>
    
    </form>
</body>
</html>
