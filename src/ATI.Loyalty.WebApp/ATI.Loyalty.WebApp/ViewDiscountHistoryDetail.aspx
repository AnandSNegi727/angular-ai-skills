<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewDiscountHistoryDetail.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewDiscountHistoryDetail" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <script type="text/javascript">
        function SetGrandParentElementValue(title) {
            // this.parent.parent.document.getElementById("hd").textContent = title;
        }

    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div class="modal-body scroll-y pt-1 " style="height: 390px;">
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblDiscountName" runat="server" Text="Discount Name"></asp:Label>
                    <asp:TextBox ID="txtDiscountName" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>

                </div>
                <div class="col col-md">
                    <asp:Label ID="lblDiscountStatus" runat="server" Text="Discount Status"></asp:Label>
                    <asp:TextBox ID="txtDiscountStatus" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblTransactionDate" runat="server" Text=" Transaction Date"></asp:Label>
                    <asp:TextBox ID="txtTransactionDate" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblGamingDate" runat="server" Text="Gaming Date"></asp:Label>
                    <asp:TextBox ID="txtGamingDate" Enabled="false" Width="100%" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblTotalAmount" runat="server" Text="Total Amount"></asp:Label>
                    <asp:TextBox ID="txtTotalAmount" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount"></asp:Label>
                    <asp:TextBox ID="txtDiscountAmount" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblFlatAmount" runat="server" Text="Discount Flat Amount"></asp:Label>
                    <asp:TextBox ID="txtFlatAmount" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblDiscountPercentage" runat="server" Text="Discount %"></asp:Label>
                    <asp:TextBox ID="txtDiscountPercentage" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                    <asp:TextBox ID="txtProperty" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblOutlet" runat="server" Text="Outlet"></asp:Label>
                    <asp:TextBox ID="txtOutlet" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>

            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblRevenueCentre" runat="server" Text="Revenue Center Group"></asp:Label>
                    <asp:TextBox ID="txtRevenueCenter" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblTerminal" runat="server" Text="Terminal ID"></asp:Label>
                    <asp:TextBox ID="txtTerminal" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>

            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblUser" runat="server" Text="User ID"></asp:Label>
                    <asp:TextBox ID="txtUser" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col col-md">
                </div>
            </div>

        </div>
    </form>
</body>
</html>
