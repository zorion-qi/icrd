<%@ Control Language="c#" Inherits="BISTel.PeakPerformance.Web.EES.Controls.MainLogin" CodeBehind="MainLogin.ascx.cs" %>
<table width="100%" border="0" cellspacing="0" cellpadding="0">
<tr>
<td><img src="/ees/images/login/login_bg11.jpg" width="526" height="23" alt="" /></td>
</tr>
<tr>
<td style="height:56px; background-image:url(/ees/images/login/login_bg21.jpg);" align="left" valign="top">
	<table width="500" border="0" cellpadding="0" cellspacing="0" style="background-image:url(/ees/images/login/login_in_bg.jpg);">
    <tr>
      <td style="padding-left:5px"><img src="/ees/images/login/text_app.jpg" height="12" style="text-align:center;" alt="" />
          <asp:dropdownlist id="ddlAppName" runat="server" CssClass="FormsStyle"></asp:dropdownlist>
      </td>
      <td><img src="/ees/images/login/text_id.jpg" width="15" height="14" style="text-align:center" alt="" />
          <asp:textbox id="txtID" tabIndex="1" runat="server" CssClass="FormsStyle"></asp:textbox></td>
      <td><img src="/ees/images/login/text_pw.jpg" width="20" height="14" style="text-align:center" alt="" />
          <asp:textbox id="txtPass" tabIndex="2" runat="server"  TextMode="Password"  CssClass="FormsStyle"></asp:textbox></td>
      <td style="width:65px;">      	
  	    <asp:imagebutton id="imgLogIn" tabIndex="3" runat="server" ImageUrl="../Images/Login/ok_ov.gif" OnClick="imgLogIn_Click"></asp:imagebutton>
  	    </td>
    </tr>
</table></td>
</tr>
</table>
        
      