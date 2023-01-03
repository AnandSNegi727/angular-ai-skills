<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="ATI.Loyalty.WebApp.Reports" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <!--javascript-->
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }

        $(document).ready(function () {
            RenderDates();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                RenderDates();
            }
        });

        function RenderDates() {
            $($(":hidden[id*='DatePickers']").val().split(",")).each(function (i, item) {
                var h = $("table[id*='ParametersGrid'] span").filter(function (i) {
                    var v = "[" + $(this).text() + "]";
                    return (v != null && v.indexOf(item) >= 0);
                })
                    .parent("td").next("td").find("input")
                    .datepicker({                        
                        dateFormat: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.ToLower() %>',
                        changeMonth: true,
                        changeYear: true
                    });
            });
        }

    </script>
</head>
<body style="height: inherit">
    <form id="form1" runat="server" style="height: inherit">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnCommissionReport" runat="server" CssClass="nav-link" Text="Commission Report" OnClick="btnReportLaunch_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTourAnalysisReport" runat="server" CssClass="nav-link" Text="Tour Analysis Report" OnClick="btnReportLaunch_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnProfitabilityReport" runat="server" CssClass="nav-link" Text="Profitability Report" OnClick="btnReportLaunch_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnInsuranceReport" runat="server" CssClass="nav-link" Text="Insurance Report" OnClick="btnReportLaunch_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnCarrierListReport" runat="server" CssClass="nav-link" Text="Carrier List Report" OnClick="btnReportLaunch_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnOperatorListReport" runat="server" CssClass="nav-link" Text="Operator List Report" OnClick="btnReportLaunch_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnAgreementListReport" runat="server" CssClass="nav-link" Text="Agreement List Report" OnClick="btnReportLaunch_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTourListReport" runat="server" CssClass="nav-link" Text="Tour List Report" OnClick="btnReportLaunch_Click" />
                                        </li>
                                    </ul>
                                </div>

                                <div class="card-body" style="min-height: 530px;">

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <rsweb:ReportViewer ID="reportVwr" runat="server" Height="500" Width="100%" />
                                            <asp:HiddenField ID="DatePickers" runat="server" />
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
