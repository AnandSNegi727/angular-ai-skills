<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TransactionArchiving.aspx.cs" Inherits="ATI.Loyalty.WebApp.TransactionArchiving" %>


<!DOCTYPE html>

<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function ()
        {
            $("#ctl00_ifModalContent2", window.parent.document).attr('style', 'min-height:100px!important;height:100px!important')
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="row form-group m-4">
            <div class="col-6 col-md-6">
                <asp:Label ID="lblArchivingDate" runat="server" Text="Last Archival Date"></asp:Label>

            </div>
            <div class="col-6 col-md-6">
                <asp:TextBox ID="txtArchivingDate" CssClass="form-control form-control-sm disabled" runat="server" Enabled="false" />
            </div>
        </div>
    </form>
</body>
</html>

