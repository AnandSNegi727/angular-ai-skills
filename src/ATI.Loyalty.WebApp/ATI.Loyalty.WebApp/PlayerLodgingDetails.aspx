<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerLodgingDetails.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.PlayerLodgingDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>HALo Web</title>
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
    <!--Model window script-->

</head>
<body>
    <form id="form1" runat="server">

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div id="tblcheckidexpire" class="card-body" style="height: 300px;">

                    <div class="row form-group">
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label1" runat="server" Text="First Name"></asp:Label>
                            <asp:TextBox ID="txtPlayerFirstName" runat="server" CssClass="form-control form-control-sm"
                                Enabled="False"></asp:TextBox>
                        </div>
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label4" runat="server" Text="Last Name"></asp:Label>
                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control form-control-sm"
                                Enabled="False"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label2" runat="server" Text="Arrival"></asp:Label>
                            <asp:TextBox ID="txtArrival" runat="server" CssClass="form-control form-control-sm"
                                Enabled="False"></asp:TextBox>
                        </div>
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label3" runat="server" Text="Departue"></asp:Label>
                            <asp:TextBox ID="txtDepartue" runat="server" CssClass="form-control form-control-sm"
                                Enabled="False"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
