<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pcFlagPopUp.aspx.cs" Inherits="ATI.Loyalty.WebApp.pcFlagPopUp" %>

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
    <link href="CSS/CustomGridView.css" rel="stylesheet" />
    <style>
        .IncompleteBox {
            height: 60px;
            width: 70px;
            padding: 10px;
            background-color: #154360;
            font-size: 24px;
            color: White;
            text-align: center;
        }
    </style>
    <script type="text/javascript">
        function RedirectParent() {
            parent.RedirectToAddEditEnrollment();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <%--With Dummy Data--%>
        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div id="IncompleteProfile" visible="true" runat="server" class="card-body" style="height: 455px;">
                        <table>
                            <tr>
                                <td>
                        <div class="IncompleteBox">
                            PC
                        </div></td>
                                <td>
                        <div class="row form-group" style="padding-left:10px;">
                            <div class ="col col-md">
                                PBT Cash Account
                            </div>
                        </div></td>
                            </tr>
                        </table>

                        <div class="row" style="padding-top:10px; width: 100%;padding-left: 35px;padding-right: 35px;">
                            <div class="col col-md" style="height: 295px; overflow-x:auto; width:auto">
                                <asp:GridView runat="server" ID="grdProperties" AutoGenerateColumns="False" CellSpacing="5"
                                    ShowHeader="true" GridLines="None" Width="100%" CssClass="table table-head-fixed text-nowrap" class="table table-head-fixed text-nowrap"
                                    AllowPaging="False" PageSize="22" PagerSettings-Visible="False" ShowHeaderWhenEmpty="True" 
                                    ShowFooter="False" HeaderStyle-HorizontalAlign="Center">
                                    <Columns>
                                        <asp:BoundField DataField="PropertyName" HeaderText="Property Name" />
                                    </Columns>
                                    <RowStyle CssClass="bdrClrTransparent"/>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12 text-center">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
       </div>
    </form>
</body>
</html>
