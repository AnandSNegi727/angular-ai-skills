<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePasswordExt.aspx.cs" Inherits="ATI.Loyalty.WebApp.ChangePasswordExt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web Management Application</title>
    <!--meta tags-->
<meta name="keywords" content="">
<meta name="description" content="">

<!--stylesheets-->
<link rel="stylesheet" href="CSS/reset.css"type="text/css"/>
<link href="CSS/layout.css" rel="stylesheet" type="text/css" />

<!--javascript-->
</head>

<body>
<form id="frmchangepwd" runat="server">
<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

<div class="container">
	<div class="header">
		<div class="details"> OASIS LOYALTY </div>
		<div class="clear"></div>
	</div>
	<div class="container2">
		<div class="container1">
			<div class="left-content"> &nbsp; </div>
			<div class="right-content">
				<div class="search-panel">
					<div class="clear"></div>
				</div>
				<asp:UpdatePanel runat="server" ID="Panel" >
  <ContentTemplate>
  <div id="loginerror"><asp:Label ID="lblError" runat="server" 
           ForeColor="Red" ></asp:Label></div>
				<div class="main-content">
					<div class="login">
						<div class="login-header bg-color">Change Password</div>
						<div class="login-bg">
							<ul>
																<li>
								<asp:Label runat="server" ID="lblNewPassword" 
                  Text="Enter your New Password" />
																	</li>
								<li>
								<asp:TextBox TextMode="password"  runat="server" ID="txtNewPassword" Width="248px" />
									
								</li>
								<li>
								<asp:Label runat="server" ID="lblConfirmPassword" Text="Enter your New Password Again" />
									
								</li>
								<li>
								<asp:TextBox ID="txtConfirmPassword" runat="server"  TextMode="password"  Width="248px"/>
									
								</li>
								<li>                                      
                                      <asp:Label runat="server" ID="Label1" Text="Domain Name" Font-Bold="true" Font-Names="Helvetica"
                                                ></asp:Label>
                                        &nbsp;</li>
                                 <li>      
                                       <asp:DropDownList ID="ddlDomainchgpwdExt" runat="server" Height="36px" width="270px" CssClass="login-textbox1"
                                                ></asp:DropDownList>
                                        </li> 

							</ul>
							<div class="login-btn">
							<asp:Button ID="Btnchangepwd" runat="server" Text="Change Password" 
                                    onclick="Btnchangepwd_Click" CssClass="buttontable" Width="154px"/>
																&nbsp;
                            <asp:Button ID="BtnCancel" runat="server" Text="Cancel"  
                                    CssClass="buttontable" Width="81px" onclick="BtnCancel_Click"/>
								
							</div>						
</div>
					</div>
				</div>
				</ContentTemplate>
				</asp:UpdatePanel>
				
				<div class="clear"></div>
			</div>
		</div>
	</div>
</div>
</form>
</body>
</html>
