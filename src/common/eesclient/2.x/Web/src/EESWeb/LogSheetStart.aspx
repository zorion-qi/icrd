<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Portal.LogSheetStart" Codebehind="LogSheetStart.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Checking Setup module</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<meta http-equiv="Cache-Control" content="No-Cache">
		<meta http-equiv="Pragma" content="No-Cache">
		<LINK href="./StyleSheets/style.css" type="text/css" rel="stylesheet"> 
		<script language="javascript" src="./scripts/object.js"></script>

		<SCRIPT language="JavaScript">
		function winFramework()
		{
			window.open("help/MonitorHelp_Framework.aspx","FrameWork","width=570, height=365 scrollbars=no left=220 top=200");
		}
		
		function winMonitoring()
		{
			window.open("help/MonitorHelp_Setup.aspx","MonitorSetup","width=570, height=300 scrollbars=no left=220 top=200");
		}
		
		//변경점시작(2006.05.10)
		//ActiveX 컨트롤 메서드 호출을 통해 클아이언트PC 에 Caspol 보안 적용
		var isActiveX = true;
		function securityInstall()
		{
			//.net clr 과 ActiveX가 설치되어 있을때만 실행
			if('<%#_sDotNet2Installed%>'=='T') // && isActiveX == true)
			{   
				FWInstaller.SecurityConfig('<%#_sUrl%>','','LogSheet_Zone');
				
				FWInstaller.SecurityConfig('<%#_sServerURL%>','','LogSheet_URL_Zone');
			}
			
			if('<%#_sDotNet2Installed%>'=='T')
			{
//                var objWSH = new ActiveXObject("WScript.Shell"); 
//                alert('b');
//                var retval = objWSH.Run('<%#_sUrl%>'+'/dlls/logsheet/logsheet.exe',1,false); 
//                alert('c');
                //self.location ='<%#_sUrl%>'+'/dlls/logsheet/logsheet.exe';
//                window.open('<%#_sUrl%>'+'/dlls/logsheet/logsheet.exe');
			    //self.opener = self;  window.close();

            //    SmartClientLoad();
                
                
                sm.StartSmartClient('<%=_sUrl%>'+'/dlls/LogSheet/LogSheet.exe ',''  ); 
                
			    self.opener = self;  window.close();
			    
			}
			
		}

        function start()
        {
           sm.StartSmartClient('<%=_sUrl%>'+'/dlls/LogSheet/LogSheet.exe ',''  ); 

        }		
		//ActiveX가 설치안된경우 발행하는 이벤트로 Object 태그에서 선언
		function loadError()
	    {
			isActiveX = false;
	    }
		//변경점종료

		</SCRIPT>
	</HEAD>
	<BODY  leftMargin="0" topMargin="0" onload="securityInstall();"  scroll="no">  
		<!-- 추가 -->
        <!-- contents -->
        
<!--        
<script type="text/javascript">
    var objWSH = new ActiveXObject("WScript.Shell"); 
    var retval = objWSH.Run("c:\\WINNT\\system32\\notepad.exe",1,false); 
</script>    
-->
       			<div>
				<TABLE WIDTH="500" BORDER="0" CELLPADDING="0" CELLSPACING="0" align="center">
					<TR>
						<TD>
							<IMG SRC="images/DotNetSetup/Loading_01.gif" WIDTH="169" HEIGHT="61" ALT=""></TD>
						<TD>
							<IMG SRC="images/DotNetSetup/Loading_02.gif" WIDTH="325" HEIGHT="61" ALT=""></TD>
						<TD>
							<IMG SRC="images/DotNetSetup/Loading_03.gif" WIDTH="6" HEIGHT="61" ALT=""></TD>
					</TR>
					<TR>
						<TD>
							<IMG SRC="images/DotNetSetup/Loading_04.gif" WIDTH="169" HEIGHT="24" ALT=""></TD>
						<TD>
							<img src ="images/DotNetSetup/Loading_01_04.gif" width="325" height ="20" alt="">
						</TD>
						<TD>
							<IMG SRC="images/DotNetSetup/Loading_06.gif" WIDTH="6" HEIGHT="24" ALT=""></TD>
					</TR>
					<TR>
						<TD>
							<IMG SRC="images/DotNetSetup/Loading_07.gif" WIDTH="169" HEIGHT="139" ALT=""></TD>
						<TD>
							<IMG SRC="images/DotNetSetup/Loading_08.gif" WIDTH="325" HEIGHT="139" ALT=""></TD>
						<TD>
							<IMG SRC="images/DotNetSetup/Loading_09.gif" WIDTH="6" HEIGHT="139" ALT=""></TD>
					</TR>
				</TABLE> 
                <table style="width: 100% " border="0" CELLPADDING="0" CELLSPACING="0">
                    <tr>
                        <%# _sFramework %>
                    </tr>
                </table>
				
			</div>
			
<script language =javascript>
			var width = 550;
			var height = 450;
			resizeTo(width, height);
			moveTo((screen.width - width) / 2, (screen.height - height) / 2);
			if('<%#_sDotNet2Installed%>'=='T') // && isActiveX == true)
			{   
				FWInstaller.SecurityConfig('<%#_sUrl%>','','LogSheet_Zone');
				
				FWInstaller.SecurityConfig('<%#_sServerURL%>','','LogSheet_URL_Zone');
			}
			
			if('<%#_sDotNet2Installed%>'=='T')
			{
                SmartClientLoad();
            }
</script>
	</BODY>
</HTML>
