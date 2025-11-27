<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ATI.Loyalty.WebApp.Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>

    <meta http-equiv="X-UA-Compatible" content="IE=8" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>OASIS LOYALTY</title>
    <meta charset="utf-8" content="" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="icon" type="image/png" href="Images/Logo/logo.ico"/>
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <!-- Google Font: Source Sans Pro -->
    <%--<link href="Themes/google-font.css" rel="stylesheet" />--%>
    <link href="Themes/google-font.css" rel="stylesheet" />

    <!-- Font Awesome -->
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <!-- icheck bootstrap -->
    <link href="Themes/plugins/icheck-bootstrap/icheck-bootstrap.min.css" rel="stylesheet" />
    <!-- Theme style -->
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />

    <!--javascript resources-->
    <script type="text/javascript" src="JS/jquery.min.js"></script>
    <script type="text/javascript" src="Scripts/webapp-login.js"></script>

    <style type="text/css">
        .login-center{
            margin-left:40px!important;
            margin-top:60px!important;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            setTimezoneCookie();
        });

        function setTimezoneCookie() {
            var dt = new Date();

            document.getElementById('<%= ClientTimeZone.ClientID %>').value = dt.getTimezoneOffset();
            document.getElementById('<%= ClientDateTime.ClientID %>').value = dt.toString();      
            
            getOtherTimeZone();
        }

        function getOtherTimeZone()
        {
            //Getting client time zone as per IANA
            //Reference--https://timeapi.io/documentation/iana-timezones
            if (typeof Intl !== "undefined" && Intl.DateTimeFormat) {                
                const tz = Intl.DateTimeFormat().resolvedOptions().timeZone;              
                if (tz != undefined && tz != null) {                    
                    document.getElementById('<%= ClientTimeZoneIana.ClientID %>').value = tz;                    
                    }
                }
        }

    </script>
</head>
<body class="hold-transition login-page">
    <form id="frmLogin" runat="server" defaultbutton="btnSubmit1">
        <div class="container" style="width:120%!important;">
            <div class="card login-card">
                <div class="header">
                    <div class="text-bold" style="background-color: lightblue; padding: 10px 0px 0px 10px;height:40px;">
                        OASIS LOYALTY
                        <asp:Label runat="server" ID="lblVersion" Font-Bold="true"></asp:Label>
                    </div>
                </div>
                <div class="row no-gutters">
                    <div id="dvCardArt" runat="server" class="col-md-5 text-center">
                        <div style="background-color: lightgrey; width: 300px; border: 4px solid lightcyan;">
                            <asp:Image runat="server" ID="imgLgnCardArt"/>
                        </div>
                    </div>

                    <!-- /.login-box -->
                    <div class="col-md-6">
                        <div id="dvLoginBox" runat="server" class="login-box">
                            <div class="login-logo">
                                <%--<a href="javascript:void(0)"><b>OASIS</b>LOYALTY</a>--%>
                                <b>OASIS </b>LOYALTY
                            </div>
                            <!-- /.login-logo -->
                            <div class="card card-info">
                                <div class="card-header">
                                    <h3 class="card-title">Sign in to start your session</h3>
                                </div>
                                <div class="card-body login-card-body">
                                    <%--  <p class="login-box-msg">Sign in to start your session</p>--%>

                                    <div class="row">
                                        <div class="col-12" style="text-align: center; margin-bottom: 10px;">
                                            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="input-group mb-3">
                                        <asp:TextBox ID="txtUserame" CssClass="form-control" runat="server" placeholder="User ID"></asp:TextBox>
                                        <div class="input-group-append">
                                            <div class="input-group-text">
                                                <span class="fas fa-user"></span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="input-group mb-3">
                                        <asp:TextBox ID="txtPassword" CssClass="form-control" runat="server" TextMode="Password"
                                            placeholder="Password"></asp:TextBox>
                                        <div class="input-group-append">
                                            <div class="input-group-text">
                                                <span class="fas fa-lock"></span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <asp:DropDownList ID="ddlDomain" CssClass="form-control" runat="server"></asp:DropDownList>
                                    </div>

                                    <div class="row" style="display: none;">
                                        <div class="col-8">
                                            <div class="icheck-primary">
                                                <input type="checkbox" id="remember1" />
                                                <label for="remember1">Remember Me</label>
                                            </div>
                                        </div>
                                        <!-- /.col -->
                                    </div>

                                    <div class="row">
                                        <div class="col-8">
                                            <div class="icheck-primary">
                                                <%--<input type="checkbox" id="chkDomain" />
                                <label for="chkDomain">Remember my domain</label>--%>
                                                <asp:CheckBox runat="server" ID="chkRemember" AutoPostBack="true" OnCheckedChanged="chkRemember_CheckedChanged" />
                                                <label for="chkRemember">Remember Me</label>
                                            </div>
                                        </div>
                                        <!-- /.col -->
                                        <div class="col-4">
                                            <%--<button type="submit" class="btn btn-primary btn-block">Sign In</button>--%>
                                            <asp:Button ID="btnSubmit1" runat="server" Text="Submit" CssClass="btn btn-info btn-block" OnClick="btnSubmit_Click" />
                                        </div>
                                        <!-- /.col -->
                                    </div>


                                    <!-- /.social-auth-links -->
                                    <p class="mb-1">
                                        <%--<asp:LinkButton ID="lnkChngePwd" runat="server" CssClass="nav-link" Text="Change my Password?" OnClientClick="ChangePasswordPopup();" />--%>
                                        <a href="ChangePassword.aspx" id="navloginchpass">Change my Password?</a>
                                    </p>
                                </div>
                                <!-- /.login-card-body -->
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="container" style="display: none;">
            <div class="header">
                <div class="details" style="color: Black; font-weight: bold;">
                    OASIS LOYALTY
                </div>
                <div class="clear">
                </div>
            </div>
            <div id="dvProgressBar" class="ajaxarea">
                <asp:UpdateProgress runat="server" ID="PageUpdateProgress">
                    <ProgressTemplate>
                        <div style="width: 48px; height: 40px; padding-top: 8px;">
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
            </div>
            <div class="container2 login2">
                <div class="container1">
                    <div class="left-content">
                        <div class="navigation">
                            &nbsp;
                        </div>
                    </div>
                    <div class="right-content">
                        <div class="search-panel">
                            <div class="clear">
                            </div>
                        </div>
                        <div class="main-content">
                            <div class="login">
                                <div class="login-header bg-color">
                                    Log In
                                </div>
                                <div class="login-bg">
                                    <div>
                                    </div>
                                    <table width="68%" height="180" align="center" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="19%" align="left" valign="middle">
                                                <asp:Label runat="server" ID="lblUseId" Text="User ID" Font-Bold="true" Font-Names="Helvetica"
                                                    color="#626262"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="65%" align="left" valign="middle" class="style1">
                                                <%--<asp:TextBox ID="txtUserame1" CssClass="login-textbox" runat="server" Width="250px"></asp:TextBox>--%>
                                            </td>
                                            <td width="5px"></td>
                                            <td>
                                                <asp:CheckBox runat="server" ID="chkRememberUserId" OnCheckedChanged="chkRememberUserId_CheckedChanged" />
                                            </td>
                                            <td width="5px"></td>
                                            <td align="left">
                                                <label style="width: 300px">
                                                    <strong>Remember my User ID</strong><br />
                                                </label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" valign="middle">
                                                <asp:Label runat="server" ID="lblPassword" Text="Password" Font-Bold="true" Font-Names="Helvetica"
                                                    color="#626262"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" valign="middle"></td>
                                        </tr>
                                        <tr>
                                            <td width="38%" align="right" valign="middle"></td>
                                        </tr>
                                        <tr>
                                            <td width="19%" align="left" valign="middle">
                                                <asp:Label runat="server" ID="Label1" Text="Domain Name" Font-Bold="true" Font-Names="Helvetica"></asp:Label>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="65%" align="left" valign="middle" class="style1"></td>
                                            <td width="5px"></td>
                                            <td>
                                                <asp:CheckBox runat="server" ID="ChkRememberDomain" OnCheckedChanged="ChkRememberDomain_CheckedChanged" />
                                            </td>
                                            <td width="5px"></td>
                                            <td align="left">
                                                <label style="width: 300px">
                                                    <strong>Remember my Domain Name</strong><br />
                                                </label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" valign="middle">
                                                <div class="login-btn">
                                                    <table width="100%" border="0" height="auto" cellspacing="0" cellpadding="0" class="mrgn-lft0px">
                                                        <tr>
                                                            <td width="20%" align="left"></td>
                                                            <td width="50%" align="left">
                                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClientClick="btnCancelClick();"
                                                                    CssClass="btn small" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                    <asp:HiddenField ID="hidnWaitPeriod" runat="server" />
                                    <asp:HiddenField ID="ClientTimeZone" runat="server" />
                                    <asp:HiddenField ID="ClientDateTime" runat="server" />
                                    <asp:HiddenField ID="ClientTimeZoneIana" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clear">
                    </div>
                </div>
            </div>
        </div>
        <div id="foo" style="position: absolute; border-style: solid; display: none; height: 200px; width: 400px; top: 17%; left: 40%; border: 0" class="window">
            <!--Top Banner Starts Here-->
            <div class="popup-header bg-color" id="dvpopupheader">
                Confirmation
            </div>
            <div id="loginmodal" style="margin-top: 13%">
                <div id="messagearea" style="text-align: center;">
                </div>
                <div id="buttonarea" style="margin-top: 15%">
                    <table width="37%" height="30" border="0" align="right" cellpadding="0" cellspacing="0">
                        <tr>
                            <td width="39%">
                                <asp:Button runat="server" ID="btnNo" CssClass="btn small" Text="No" OnClick="btnNo_Click" />
                            </td>
                            <td width="7%"></td>
                            <td width="52%">
                                <asp:Button runat="server" ID="btnYes" CssClass="btn small" Style="margin-right: 20px;" Text="Yes" OnClick="btnYes_Click" />
                            </td>
                            <td width="2%">&nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
        <div id="mask">
        </div>
        <div id="popuplogin" style="position: absolute; border-style: solid; display: none; width: 160px; height: 60px; top: 39%; left: 30%;">
            <!--Top Banner Starts Here-->
            <div id="Div4">
            </div>
            <!--Top Banner Ends Here-->
            <div id="Div5">
            </div>
            <div id="loginmodal3">
                <div id="closebutton3">
                    <a href="#">
                        <asp:ImageButton ID="ImgbtnClose2" runat="server" OnClick="ImgbtnClose2_Click" src="Images/buttonClose.png"
                            value="" /></a>
                </div>
                <div id="messagearea3">
                </div>
                <div id="buttonarea3">
                    <table width="37%" height="30" border="0" align="right" cellpadding="0" cellspacing="0">
                        <tr>
                            <td width="52%">
                                <a href="#">
                                    <asp:Button ID="ImgbtnOk" runat="server" OnClick="ImgbtnOk_Click" Text="Ok" CssClass="btn small" /></a>
                            </td>
                            <td width="2%">&nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </form>

    <!-- jQuery -->
    <script src="Themes/plugins/jquery/jquery.min.js" type="text/javascript"></script>
    <!-- Bootstrap 4 -->
    <script src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js" type="text/javascript"></script>
    <!-- AdminLTE App -->
    <script src="Themes/dist/js/adminlte.min.js" type="text/javascript"></script>
</body>
</html>
