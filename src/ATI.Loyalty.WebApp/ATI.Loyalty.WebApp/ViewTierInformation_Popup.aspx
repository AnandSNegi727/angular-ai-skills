<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewTierInformation_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewTierInformation_Popup" Title="PUMA" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>

    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <link href="CSS/CustomGridView.css" rel="stylesheet" />

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <!--Model window script-->
    <script type="text/javascript">

        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        $(document).ready(function () {
            //todo: need to remove
            //if Close button is clicked
            //$('.window #close').click(function () {
            //    $('#mask').hide();
            //    $('.window').hide();
            //});

            //$('.window #button').click(function () {
            //    $('#mask').hide();
            //    $('.window').hide();
            //});
        });
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div class="modal-body text-sm">
            <dl>
                <dt>Progress</dt>
                <dd>Current <%=ATI.Loyalty.WebApp.Global.TierDisplayName %> :						
	                <asp:Label runat="server" ID="lblCurrentTier"></asp:Label>
                </dd>
                <dd>
                    <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTierPoints %> :						
	                <asp:Label runat="server" ID="lblTierPoints"></asp:Label>
                </dd>
                <dd>Points to Retain <%=ATI.Loyalty.WebApp.Global.TierDisplayName %> : Earn 
                    <asp:Label runat="server" ID="lblPointsToRetain"></asp:Label>
                </dd>
                <dd>
                    <asp:Label ID="Lblexpirationhistory" runat="server"></asp:Label>
                    Next <%=ATI.Loyalty.WebApp.Global.TierDisplayName %> :
                    <asp:Label runat="server" ID="lblNexttier"></asp:Label>
                </dd>
                <dd>Points Required :
                    <asp:Label runat="server" ID="LblReqTierpoints"></asp:Label>
                </dd>
                <dd>Points to Earn Next <%=ATI.Loyalty.WebApp.Global.TierDisplayName %> : Earn
                    <asp:Label runat="server" ID="lblPointstoEarn"></asp:Label>
                </dd>
            </dl>
            <dl>
                <dt>Next Scheduled Expirations</dt>
                <dd>Next <%=ATI.Loyalty.WebApp.Global.TierDisplayName %> Expiration :
	                <asp:Label runat="server" ID="lblNextTierExpDate"></asp:Label>
                </dd>
                <dd>Next <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTierPoints %> Expiration :						
	                <asp:Label runat="server" ID="lblNextTierPointExpDate"></asp:Label>
                </dd>
            </dl>
        </div>
        <div class="modal-footer text-right">
            <asp:Button ID="ImageButton1" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick="parent.hideModalPopup('lgCommonModalPopup1');" />
        </div>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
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
