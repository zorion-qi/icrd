<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Web.EES.MainContainer" validateRequest="false"  CodeBehind="MainContainer.aspx.cs" AutoEventWireup="True" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html xmlns="http://www.w3.org/1999/xhtml">
	<head>
		<title>MainContainer</title>
		<meta content="Microsoft Visual Studio .NET 8.0" name="GENERATOR" />
		<meta content="C#" name="CODE_LANGUAGE" />
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" /> <!-- <LINK REL="CONFIGURATION" HREF="http://localhost/ees/dlls/ees/MspcPage.dll.config" /> -->  <!--		<link rel="CONFIGURATION" href ="http://mitchell/ees/myapp.myconfig" /> -->
		<!-- ActiveX Control 패치에 대응 자바스크립트 -->
		<script type="text/javascript" language="javascript" src="./scripts/object.js"></script>
		<script type="text/javascript" language="javascript">

		//ActiveX 컨트롤 메서드 호출을 통해 클아이언트PC 에 Caspol 보안 적용
		var isActiveX = true;
		function securityInstall()
		{
			//.net clr 과 ActiveX가 설치되어 있을때만 실행

			    var bSecurityInstall = false;
				if(mainForm.FWInstaller.SecurityConfig('<%=rooturl%>','','EES_SUB_Zone'))
				    bSecurityInstall = true;
				    
				if(mainForm.FWInstaller.SecurityConfig('<%=url%>','','EES_SUB_URL_Zone'))
				    bSecurityInstall = true;
				    
				if(mainForm.FWInstaller.SecurityConfig('<%=eesurl%>','','EES_CJ_URL_Zone'))
				    bSecurityInstall = true;
		}
		</script>
		
		<script type="text/javascript" event="SmartClientSubmitPage()" for="WinForm">
		    //XML 형태는 BasPageUCtrl.ParsingRequest() 메소드 설명 부분 참조.
		    var xmlText = WinForm.QueryXML;
		    var strDllName="";
		    var strClassName="";
		    var strTitle = "";
		    var strPageName = "", strPageType;
		    var strEventType="";

			var xmlDoc = new ActiveXObject( "Microsoft.XMLDOM" );
			if ( xmlDoc.loadXML( xmlText ) == true )
			{
				strEventType  = xmlDoc.selectSingleNode( "/ees_querystring/event_type" ).text;
				if(strEventType=="R")
				{
					document.frames(0).location.reload("SessionForm.aspx");
/*					mainForm.WinForm.RequestComplete("T");
					alert(document.all("sessionCheck").value);
					mainForm.WinForm.SetSessionData(document.all("sessionCheck").value);
*/
				}
				else
				{
					strJDLLName	  = xmlDoc.selectSingleNode( "/ees_querystring/page_info" ).childNodes.item( 0 ).text;
					strJClassName  = xmlDoc.selectSingleNode( "/ees_querystring/page_info" ).childNodes.item( 1 ).text;
					strJPageName	  = xmlDoc.selectSingleNode( "/ees_querystring/page_info" ).childNodes.item( 2 ).text;
					strJTitle      = xmlDoc.selectSingleNode( "/ees_querystring/page_info" ).childNodes.item( 3 ).text;
					strJPageType   = xmlDoc.selectSingleNode( "/ees_querystring/page_info" ).childNodes.item( 4 ).text;
					
					mainForm.dllname.value = strJDLLName;
					mainForm.classname.value = strJClassName;
					
					if (strJPageType == "pop") 
					{
						mainForm.queryxml.value =  xmlText;
						window.open("", strJPageName ,'toolbar=no,width=' + screen.width + ',height=' + (screen.height-100) + ',left=0,top=0,resizable=yes,scrollbars=no,menubar=no,title=' + strJTitle ) ;
						mainForm.target = strJPageName;
					}
					else 
					{
						mainForm.target = "";
						mainForm.submit();
					}
					
					mainForm.action = "MainContainer.aspx";
					mainForm.submit();
				}
			}        
		</script>
	</head>
	<body style="PADDING-RIGHT: 0px; PADDING-LEFT: 0px; PADDING-BOTTOM: 0px; MARGIN: 0px; OVERFLOW: auto; PADDING-TOP: 0px" onload="securityInstall()"> 
		<form id="mainForm" method="post" runat="server">
			<script type="text/javascript" language="javascript">
			    FetchObjectFWInstaller();
			    var sDLLName = '<%=strDllName%>';
			    var sClassName = '<%=strClassName%>';
			</script>
			
			<!-- ActiveX Control 패치에 대응 자바스크립트 -->
			<script type="text/javascript" language="javascript">
			    SmartClientActiveXFetch("<%=eesurl%>");
			</script>
			
            <!-- PageInfo가 Error가 날 경우 ComVisible을 확인할 것! -->
			<script type="text/vbscript" language="vbscript">
				mainForm.WinForm.PageInfo "<%=sessionXml%>","<%=strQueryXml%>","<%=eesurl%>","<%=port%>","<%=func%>","<%=physicalPath%>","<%=browserVersion%>","<%=clientIp%>"
			</script>
					<!--
					<div id=biste><OBJECT style="FONT-SIZE: 10px; WIDTH: 100%; HEIGHT: 100%" width="100%" 
data=data:application/x-oleobject;base64,IGkzJfkDzxGP0ACqAGhvEzwhRE9DVFlQRSBIVE1MIFBVQkxJQyAiLS8vVzNDLy9EVEQgSFRNTCA0LjAgVHJhbnNpdGlvbmFsLy9FTiI+DQo8SFRNTD48SEVBRD4NCjxNRVRBIGh0dHAtZXF1aXY9Q29udGVudC1UeXBlIGNvbnRlbnQ9InRleHQvaHRtbDsgY2hhcnNldD1rc19jXzU2MDEtMTk4NyI+DQo8TUVUQSBjb250ZW50PSJNU0hUTUwgNi4wMC4yOTAwLjI4MDIiIG5hbWU9R0VORVJBVE9SPjwvSEVBRD4NCjxCT0RZPg0KPFA+Jm5ic3A7PC9QPjwvQk9EWT48L0hUTUw+DQo= 
classid="http:dlls/<%=strDllName%>#<%=strClassName%>" name=WinForm 
VIEWASTEXT>
			</OBJECT></div>
			-->
			
			<input type="hidden" name="queryxml" /> <input type="hidden" name="dllname" /> <input type="hidden" name="classname" />
			<input type="hidden" value="false" name="sessionCheck" />
		</form>
	</body>
</html>
