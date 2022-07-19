<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TripData.aspx.cs" Inherits="ATI.Loyalty.WebApp.TripData" %>
<%@ Register Src="~/UserControls/uc_TripDataPoints.ascx" TagName="ucTripDataPoints" TagPrefix="uc1" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Oasis Loyalty Web</title>
    <meta http-equiv="content-type" content="text/html; charset=ISO-8859-1" />
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <style type="text/css">
        .WrapTextClass {
            word-break: break-all;
        }

        .text-nowrap {
            white-space: normal !important;
        }
    </style>

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!--javascript-->
    <script src="Scripts/webapp.issue-comp.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">


        $(document).ready(function () {
            $("body").on("click", ".close", function (e) {
                Success();
            });
        });

        $(document).ready(function () {
            $(".numeric").limitkeypress({ rexp: /^\d*$/ });
        });

        function DisplayStatus(VarMsg) {
            document.getElementById('mask').style.display = "none";
            document.getElementById('dvPin').style.display = "none";
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:150px!important')
            document.getElementById('tbstatus').style.display = "block";
            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = 5 * 1000;
            document.getElementById("<%=lblstatusOverlay.ClientID%>").innerText = VarMsg;
            remainderTimer = setTimeout("Success()", miliExpTime);
        }

        function Success() {
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }

        function Cancel() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:297px!important')
            parent.hideModalPopup('lgCommonModalPopup1');
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="mask">
        </div>

        <div class="" id="tbstatus" style="display: none;">
            <div class="row form-group mt-4">
                <div class="col col-md text-center">
                    <asp:Label ID="lblstatusOverlay" Font-Bold="true" runat="server"></asp:Label>
                </div>
            </div>

            <div class="row form-group p-3">
                <div class="col col-md text-center">
                    <asp:Button ID="btnStatusOk" OnClientClick="Cancel();" runat="server" Text="OK" CssClass="btn btn-sm btn-info" Width="60px" />
                </div>
            </div>
        </div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="dvContent" class="modal-body text-sm">
            <div class="row">
                <div class="col-12 col-md-12">
                    <div id="divDataPoints" runat="server">
                        <uc1:ucTripDataPoints ID="ucTripDataPoints" runat="server" />
                    </div>
                </div>
            </div>
            <div class="row" runat="server" id="dvMessage">
                <div class="col col-md text-center">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </div>
            </div>
        </div>

        <div class="card-footer">
            <div class="row">
                <div class="col col-md text-right">
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" Width="60px" OnClientClick="return parent.hideModalPopup('lgCommonModalPopup1');" />
                    <asp:Button ID="btnSaveDataPoint" runat="server" Text="Save" CssClass="btn btn-sm btn-info" Width="60px" OnClick="BtnSaveDataPoint_Click" />
                </div>
            </div>
        </div>

    </form>

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>
    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>
    <script type="text/javascript" src="Scripts/webapp-master.js"></script>
</body>
</html>
