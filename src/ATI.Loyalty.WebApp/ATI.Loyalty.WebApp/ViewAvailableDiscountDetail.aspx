<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewAvailableDiscountDetail.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ViewAvailableDiscountDetail" %>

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

    <style type="text/css">
        .txtArea {
            /*font: 12px Arial, Helvetica, sans-serif !important;*/
            overflow: scroll;
            resize: none;
            height: 60px;
        }
    </style>

    <script type="text/javascript">
        function SetGrandParentElementValue(title) {
            //this.parent.parent.document.getElementById("hd").textContent = title;

            //$("#lgCommonModalPopup1 .modal-title").html(title);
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
                    <asp:Label ID="lblDiscountDescription" runat="server" Text="Discount Description"></asp:Label>
                    <asp:TextBox ID="txtDiscountDescription" Enabled="false" CssClass="txtArea form-control form-control-sm" TextMode="MultiLine" runat="server" ReadOnly="true"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblStartDate" runat="server" Text="Start Date/Time"></asp:Label>
                    <asp:TextBox ID="txtStartDate" Enabled="false" Width="95%" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>

                </div>
                <div class="col col-md">

                    <asp:Label ID="lblEndDate" runat="server" Text="End Date/Time"></asp:Label>
                    <asp:TextBox ID="txtEndDate" Enabled="false" Width="100%" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>

                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Flat Amount"></asp:Label>
                    <asp:TextBox ID="txtDiscountAmount" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblDiscountPercentage" runat="server" Text="Discount %"></asp:Label>
                    <asp:TextBox ID="txtDiscountPercentage" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblDiscountRanking" runat="server" Text="Discount Ranking"></asp:Label>
                    <asp:TextBox ID="txtRanking" Width="100%" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblProperty" runat="server" Text="Property/ Property Groups"></asp:Label>
                    <asp:TextBox ID="txtProperty" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>

            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblUsers" runat="server" Text="Number of Uses"></asp:Label>
                    <asp:TextBox ID="txtUsers" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>

                </div>
                <div class="col col-md">
                    <asp:Label ID="lblMaxAmount" runat="server" Text="Daily Maximum Amount"></asp:Label>
                    <asp:TextBox ID="txtMaxAmount" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>

            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblDays" runat="server" Text="Day(s) of Week"></asp:Label>
                    <asp:TextBox ID="txtDays" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblRevenue" runat="server" Text="Revenue Center"></asp:Label>
                    <asp:TextBox ID="txtRevenueCentre" Enabled="false" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblDiscountCriteria" runat="server" Text="Discount Criteria"></asp:Label>
                    <asp:TextBox ID="txtDiscountCriteria" Rows="4" Enabled="false" runat="server" ReadOnly="true" TextMode="MultiLine" CssClass="txtArea form-control form-control-sm"></asp:TextBox>
                </div>
            </div>

        </div>
    </form>
</body>
</html>
