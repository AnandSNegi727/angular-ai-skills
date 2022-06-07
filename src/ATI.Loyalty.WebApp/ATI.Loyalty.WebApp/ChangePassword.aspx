<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="ATI.Loyalty.WebApp.ChangePassword" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>OASIS LOYALTY</title>

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
     <style type="text/css">
        .login-center{
            margin-left:40px!important;
            margin-top:60px!important;
        }
    </style>
</head>

<body class="hold-transition login-page">
    <form id="frmchangepwd" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="container" style="width: 120%!important;">
            <div class="card login-card">
                <div class="header">
                    <div class="text-bold" style="background-color: lightblue; padding: 10px 0px 0px 10px; height: 40px;">
                        OASIS LOYALTY
                        <asp:Label runat="server" ID="lblVersion" Font-Bold="true" Text="2.000.00.1"></asp:Label>
                    </div>
                </div>
                <div class="row no-gutters">
                    <div id="dvCardArt" runat="server" class="col-md-5 text-center">
                        <div style="background-color: lightgrey; width: 300px; border: 4px solid lightcyan;">
                            <asp:Image runat="server" ID="imgChngePwdCardArt"/>
                        </div>
                    </div>
                    <div class="col-md-6">
                         <div id="dvLoginBox" runat="server" class="login-box">
                            <div class="login-logo">
                                <b>OASIS </b>LOYALTY
                            </div>
                            <!-- /.login-logo -->
                            <div class="card card-info">
                                <div class="card-header">
                                    <h3 class="card-title">Change Password</h3>
                                </div>
                                <div class="card-body login-card-body">
                                    <div class="row">
                                        <div class="col-12" style="text-align: center; margin-bottom: 10px;">
                                            <asp:Label ID="Label2" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="input-group mb-3">
                                        <%--<asp:Label runat="server" ID="lblUserId" Text="User ID" />--%>
                                        <asp:TextBox name="txtUsername" runat="server" ID="txtUsername" placeholder="User ID" CssClass="form-control form-control-sm" />
                                        <div class="input-group-append">
                                            <div class="input-group-text">
                                                <span class="fas fa-user"></span>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="input-group mb-3">
                                        <%--<asp:Label runat="server" ID="lblCurrentPassword" Text="" />--%>
                                        <asp:TextBox TextMode="password" runat="server" ID="txtOldPassword" placeholder="Old Password" CssClass="form-control form-control-sm" />
                                        <div class="input-group-append">
                                            <div class="input-group-text">
                                                <span class="fas fa-lock"></span>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="input-group mb-3">
                                        <%--<asp:Label runat="server" ID="lblNewPassword" Text="New Password" />--%>
                                        <asp:TextBox TextMode="password" runat="server" ID="txtNewPassword" placeholder="New Password" CssClass="form-control form-control-sm" />
                                        <div class="input-group-append">
                                            <div class="input-group-text">
                                                <span class="fas fa-lock"></span>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="input-group mb-3">
                                        <%--<asp:Label runat="server" ID="lblConfirmPassword" Text="Confirm Password" />--%>
                                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="password" placeholder="Confirm Password" CssClass="form-control form-control-sm" />
                                        <div class="input-group-append">
                                            <div class="input-group-text">
                                                <span class="fas fa-lock"></span>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="form-group">
                                        <%--<asp:Label runat="server" ID="Label1" Text="Domain Name"></asp:Label>--%>
                                        <asp:DropDownList ID="ddlDomainchgpwd" runat="server" CssClass="form-control form-control-sm">
                                        </asp:DropDownList>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <!-- /.col -->
                                        <div class="col-12 text-right">
                                            <%--<button type="submit" class="btn btn-primary btn-block">Sign In</button>--%>
                                            <asp:Button ID="Btnchangepwd" runat="server" Text="Change Password" OnClick="Btnchangepwd_Click" CssClass="btn btn-sm btn-info" />
                                            <asp:Button ID="BtnCancel" runat="server" Text="Cancel" OnClick="BtnCancel_Click" CssClass="btn btn-sm btn-secondary" />
                                        </div>
                                        <!-- /.col -->
                                    </div>
                                </div>
                                <!-- /.login-card-body -->
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />
    </form>
    <script type="text/javascript">
        function SuccessMessage(msg, redirection) {
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);

            document.getElementById('foo').style.display = 'block';
            document.getElementById('messagearea').innerHTML = msg;
            document.getElementById("<%=hdnRedirectionEnabled.ClientID%>").value = redirection;
        }

        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#lblSucessNotification").text('');
            return false;
        }
    </script>
</body>
</html>
