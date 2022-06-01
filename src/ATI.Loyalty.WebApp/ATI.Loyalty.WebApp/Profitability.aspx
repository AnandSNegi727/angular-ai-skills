<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profitability.aspx.cs" Inherits="ATI.Loyalty.WebApp.Profitability" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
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
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>


    <script src="JS/jquery.maskedinput.js" type="text/javascript"></script>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }
        function CallPopUp(Title) {
            switch (Title) {
                case 'SEARCH':
                    parent.showModelPopup('Tour Search', 'TourSearch.aspx?Child=0', '', '', '', '520px');
                    break;
            }
        }
        function showProgressBar() {
            document.getElementById('dvProgress').style.display = "block";
        }

        function hideProgressBar() {
            document.getElementById('dvProgress').style.display = "none";
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 100000; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        </td>
                    </tr>
                </table>
            </center>
        </div>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-info">
                    <div class="card-body" style="min-height: 500px;">

                        <div class="row form-group">
                            <div class="col-4 col-md-4">
                                <b><%= Localize("Tour1") %></b>
                                <asp:TextBox ID="txtTourSearch1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:TextBox ID="txtTour1Value" runat="server" CssClass="form-control form-control-sm" Visible="False"></asp:TextBox>
                            </div>
                            <div class="col-1 col-md-1 mt-4">
                                <asp:Button ID="btnTourSearch1" runat="server" CssClass="btn btn-sm btn-primary" OnClick="btnTourSearch_Click" Text="<%$Resources:Search%>" />
                            </div>
                            <div class="col-4 col-md-4">
                                <b><%= Localize("Tour2") %></b>
                                <asp:TextBox ID="txtTourSearch2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:TextBox ID="txtTour2Value" runat="server" CssClass="form-control form-control-sm" Visible="False"></asp:TextBox>
                            </div>
                            <div class="col p-4">
                                <asp:Button ID="btnTourSearch2" runat="server" CssClass="btn btn-sm btn-primary" Text="<%$Resources:Search%>" OnClick="btnTourSearch2_Click" />
                                <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-sm btn-success" Text="<%$Resources:Refresh%>" OnClick="btnRefresh_Click" OnClientClick="showProgressBar();" />
                                <asp:Button ID="btnRun" runat="server" CssClass="btn btn-sm btn-warning" Text="<%$Resources:Run%>" OnClick="btnRun_Click" OnClientClick="showProgressBar();" />
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-12 col-md-12 scroll-y" style="height: 400px;">
                                <asp:GridView runat="server" ID="gdTourSearch" ShowHeaderWhenEmpty="true"
                                    PagerSettings-Visible="True" CssClass="table table-head-fixed text-nowrap"
                                    AutoGenerateColumns="False" ShowFooter="True" GridLines="None" Width="100%" AlternatingRowStyle-BackColor="LightGray" HeaderStyle-CssClass="header" EnableViewState="true">
                                    <EmptyDataTemplate>
                                        <%=Globalize("NoRecordAvailable")%>
                                    </EmptyDataTemplate>
                                    <Columns>
                                        <asp:BoundField DataField="Heading" ShowHeader="true" Visible="true" HeaderText="">
                                            <HeaderStyle Width="28%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Tour#1" ShowHeader="true" Visible="true" HeaderText="<%$Resources:Tour1%>" ItemStyle-HorizontalAlign="Left" />
                                        <asp:BoundField DataField="Tour#2" ShowHeader="true" Visible="true" HeaderText="<%$Resources:Tour2%>" ItemStyle-HorizontalAlign="Left" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-12 col-md-12 text-center">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="card-footer text-right">
                            <asp:Button ID="Button3" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:Export%>" OnClick="Button3_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
