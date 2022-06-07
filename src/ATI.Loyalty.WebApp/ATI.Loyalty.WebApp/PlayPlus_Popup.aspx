<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayPlus_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayPlus_Popup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <style>
        .IncompleteBox {
            height: 50px;
            width: 50px;
            padding: 10px;
            background-color: #662d66;
            font-size: 24px;
            font-weight:bold;
            color: #d5d5d5;
            text-align: center;
            margin-left: 20px;
        }

    </style>
   
</head>
<body>
    <form id="form1" runat="server">
        <%--With Dummy Data--%>

         <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div id="IncompleteProfile" visible="true" runat="server" class="card-body" style="height: 500px;">
                    <div class="row form-group">
                        <div class="col-4 col-md-4">
                            <div class="IncompleteBox">
                                P+
                            </div>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label1" Font-Size="Medium" Font-Bold="true" Text="Created Date:" runat="server"></asp:Label>
                            <asp:Label ID="lblCreatedDate" runat="server" Font-Size="Medium"></asp:Label>
                        </div>
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label2" Font-Size="Medium" Font-Bold="true" Text="Last Activity:" runat="server"></asp:Label>
                            <asp:Label ID="lblLastActivity" runat="server" Font-Size="Medium"></asp:Label>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label4" Font-Size="Medium" Font-Bold="true" Text="Account Status:" runat="server"></asp:Label>
                            <asp:Label ID="lblAccountStatus" runat="server" Font-Size="Medium"></asp:Label>
                        </div>
                        
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label5" runat="server" Font-Bold="true" Font-Size="Medium" Text="Date:"></asp:Label>
                            <asp:Label ID="lblDate" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-6 col-md-6">
                            <asp:Label ID="Label3" Font-Size="Medium" Font-Bold="true" Text="Associated Account:" runat="server"></asp:Label>
                            <asp:Label ID="lblAssociatedAccount" runat="server" Font-Size="Medium"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
