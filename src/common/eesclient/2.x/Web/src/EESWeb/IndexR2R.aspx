<%@ Page language="c#" Inherits="BISTel.PeakPerformance.Portal.IndexR2R" Codebehind="IndexR2R.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>EES System</title>
		<meta content="Microsoft Visual Studio 7.0" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<meta http-equiv="Cache-Control" content="No-Cache">
		<meta http-equiv="Pragma" content="No-Cache">
		<LINK href="./StyleSheets/style.css" type="text/css" rel="stylesheet">
		<!-- ActiveX Control 패치에 대응 자바스크립트 -->
		<script language="javascript" src="./scripts/object.js"></script>
		<script language="javascript">
		  function OpenBackgroundContainer()
		  {
		       var top = screen.height;
			   var left = screen.width;
			   var win = window.open("BackgroundContainer.aspx?dllname=BaseUserCtrl.dll&classname=BISTel.PeakPerformance.UI.BaseUserCtrl.BackgroundFrm&func=EES:REPORT:SPCREPORT","BackgroundContainer","'resizable=no, width=1, height=1, top="+top+", left="+left +"'");
			   window.focus();
		  }
		  function OpenDotNetCheck()
		  {
		       var top = screen.height;
			   var left = screen.width;
			   //var win = window.open("SetupCheckMain.aspx","DotNet_Security_Check","'resizable=no, width=100, height=100, top=0, left=0'");
			   //var win = showModalDialog("SetupCheckMainR2R.aspx",window,"dialogHeight:370px");
			   //window.focus();
            

		  }

          var openedMenu = "";

          function _togles(id)
          {
             if(document.getElementById(id).style.display == 'none') 
             {
               if(openedMenu != "")
                   document.getElementById(openedMenu).style.display = "none";

               document.getElementById(id).style.display='block';
               openedMenu = id;
             } 
             else 
             {
               document.getElementById(id).style.display='none';
               openedMenu = "";
            }
          }
          
          

        </script>
	</HEAD>
	<body OnLoad="Portal.txtID.focus();">
		<form id="Portal" method="post" runat="server">
        	<script language="javascript"  >
                SmartClientLoad();
            </script>            
        	<script language="javascript"  >
//                Portal.sm.StartSmartClient('<%=urlPort%>'+'/dlls/sop/hero.exe ','<%=sessionInfo%>'  ); 
                OpenDotNetCheck();
             
                Portal.sm.StartSmartClient('<%=urlPort%>/dlls/EES.exe ','<%=sessionInfo%>'); 
                self.opener = self;  window.close(); 

            </script>
            


            
            <table style="width:100%;height:100%; position: static;">
            <tr>
            <td align="center" valign="middle">
                <table style="background-image: url(Images/EESMainContainer/Skin1/8_1 Login/R2RImage/backgound.jpg); width: 790px; height: 286px"  >
                <tr>
                <td style="width: 1182px; height: 81px"></td>
                <td style="width: 201px; height: 81px"></td>
                <td style="height: 81px; width: 63px;"></td>
                </tr>            
                <tr>
                <td style="width: 1182px; height: 13px"></td>
                <td style="width: 201px; height: 13px">
                <asp:TextBox ID="txtID" name="txtID" runat="server" TabIndex="1" Width="158px" onChange="javascript:this.value=this.value.toUpperCase();" Height="24px"  ></asp:TextBox>
                                <asp:TextBox ID="txtPass" name="txtPass" runat="server" TextMode="Password" TabIndex="2" Width="158px"></asp:TextBox>
                </td>
                <td style="width: 63px"></td>
                </tr>            
                <tr>
                <td style="width: 1182px; height: 9px"></td>
                <td style="width: 201px; height: 9px"><asp:ImageButton ID="imgLogIn" runat="server" Height="25px" ImageUrl="~/Images/EESMainContainer/Skin1/8_1 Login/R2RImage/btn_login_on.gif"
                                    OnClick="imgLogIn_Click" Width="76px" TabIndex="3" />
                    <asp:ImageButton ID="imgCancel" runat="server" Height="25px" ImageUrl="~/Images/EESMainContainer/Skin1/8_1 Login/R2RImage/btn_cancel_on.gif"
                                    OnClick="imgCancel_Click" Width="76px" TabIndex="3" /></td>
                <td style="width: 63px; height: 9px"></td>
                </tr>            
                <tr>
                <td style="width: 1182px; height: 1px;"></td>
                <td style="width: 201px; height: 1px;" align="left" valign="bottom">
                <br />
                    &nbsp;
                
                </td>
                <td style="width: 63px"></td>
                </tr>            
                <tr>
                <td style="width: 1182px; height: 125px"></td>
                <td style="width: 201px; height: 125px"></td>
                <td style="height: 125px; width: 63px;"></td>
                </tr>            

                </table>
                        </td>
            </tr>
            </table>

		</form>
	</body>
</HTML>
