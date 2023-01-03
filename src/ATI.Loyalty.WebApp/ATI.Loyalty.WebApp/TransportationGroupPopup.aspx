<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TransportationGroupPopup.aspx.cs" Inherits="ATI.Loyalty.WebApp.TransportationGroupPopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Transportation Group</title>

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
        #pnlScheduledTours {
            height: 390px;
            font: 12px Arial, Helvetica, sans-serif;
            color: #333;
        }

        .scheduledTours {
            padding-bottom: 32px;
            width: 100%;
        }
    </style>
</head>
<body>
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card-body" style="height: 400px;">
                <div class="row form-group">
                    <div class="col-12 col-md-12">
                        <asp:Panel ID="pnlScheduledTours" runat="server" ScrollBars="Vertical">
                            <asp:Repeater ID="rptScheduledTours" runat="server">
                                <HeaderTemplate>
                                    <table class="table table-head-fixed text-nowrap">
                                </HeaderTemplate>
                                <SeparatorTemplate>
                                    <tr>
                                        <td colspan="100">
                                            <hr />
                                        </td>
                                    </tr>
                                </SeparatorTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <label>
                                                Schedule Name:
                                            </label>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="td1" Text='<%# Eval("ScheduleName") %>' />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>
                                                Arrival Date:
                                            </label>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="td8" Text='<%# Eval("StartDate") %>' />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>
                                                Departure Date:
                                            </label>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="td9" Text='<%# Eval("EndDate") %>' />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>
                                                Confirmation Number:
                                            </label>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="td10" Text='<%# Eval("ConfirmationNumber") %>' />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>
                                                Operator:
                                            </label>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="td11" Text='<%# Eval("OperatorName") %>' />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>
                                                Carrier:
                                            </label>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="td12" Text='<%# Eval("CarrierName") %>' />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>
                                                Offer:
                                            </label>
                                        </td>
                                        <td>
                                            <asp:Label runat="server" ID="td13" ToolTip='<%# Eval("FirstOfferName") %>' Text='<%# Eval("FirstOfferName").ToString().Length <= 60 ? Eval("FirstOfferName") : Eval("FirstOfferName").ToString().Substring(0, 60)+"..." %>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:Repeater>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </div>
</body>
</html>
