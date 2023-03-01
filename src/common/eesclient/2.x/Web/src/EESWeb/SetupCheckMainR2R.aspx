<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Portal.SetupCheckMainR2R" Codebehind="SetupCheckMainR2R.aspx.cs" %>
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
			    var bSecurityInstall = false;
				if(Portal.FWInstaller.SecurityConfig('<%#_sUrl%>','','EES_R2R_Zone'))
				    bSecurityInstall = true;
				
				if(Portal.FWInstaller.SecurityConfig('<%#_sServerURL%>','','EES_R2R_URL_Zone'))
				    bSecurityInstall = true;
				    
			    if(bSecurityInstall == true)
			    {
			        alert(".Net security is installed. Please restart Browser!");
			    }


                Portal.sm.StartSmartClient('<%=_sUrl%>/dlls/EES.exe ',''); 
		        self.opener = self;  
		        window.close();

			}
			
			
		}
		
		//ActiveX가 설치안된경우 발행하는 이벤트로 Object 태그에서 선언
		function loadError()
	    {
			isActiveX = false;
	    }
		//변경점종료

		</SCRIPT>
	</HEAD>
	<BODY  leftMargin="0" topMargin="0"  
		onload="securityInstall();" scroll="no"   >  
	
			<form id="Portal" method="post" runat="server">
		<!-- 추가 -->
        <!-- contents -->
       			<div>
				<TABLE WIDTH="500" BORDER="0" CELLPADDING="0" CELLSPACING="0" align="center" style="background-image: url(Images/EESMainContainer/Skin2/2_3 Window_Message Popup/images/install_setup.jpg); height: 251px">
					<TR>
						<TD style="height: 107px; width: 193px;">
							</TD>
							<td style="width: 114px; height: 107px"></td>
							<td style="height: 107px"></td>
					</TR>
					<TR>
						<TD style="width: 193px; height: 5px">
							</TD>
							<td style="width: 114px; height: 5px"></td>
							<td style="height: 5px"></td>
					</TR>
					<TR>
						<TD style="width: 193px">
							</TD>
							<td style="width: 114px"></td>
							<td></td>
					</TR>
				</TABLE> 

        <table style="width: 100% " border="0" CELLPADDING="0" CELLSPACING="0">
            <tr  >
              <td align=center ><%# _sFramework %>
							</td>
            </tr>
        </table>
<%--			<script language =javascript>
			if('<%#_sDotNet2Installed%>'=='T')
			{
			    SmartClientLoad();
                Portal.sm.StartSmartClient('<%=_sUrl%>/dlls/EES.exe ',''); 
			    self.opener = self;  
			    window.close();
			}

			</script>--%>
				
			</div>
			<script>
				if('<%#_sDotNet2Installed%>'=='T') // && isActiveX == true)
			    {
			        var bSecurityInstall = false;
				    if(Portal.FWInstaller.SecurityConfig('<%#_sUrl%>','','EES_R2R_Zone'))
				        bSecurityInstall = true;
    				
				    if(Portal.FWInstaller.SecurityConfig('<%#_sServerURL%>','','EES_R2R_URL_Zone'))
				        bSecurityInstall = true;
    				    
			        if(bSecurityInstall == true)
			        {
			            alert(".Net security is installed. Please restart Browser!");
			        }
			        SmartClientLoad();
			    }
			</script>
			</form>
	</BODY>
	
	
</HTML>
