<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PropertyPlay_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.PropertyPlay_Popup" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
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

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript" src="js/utility.js"></script>

    <!--Model window script-->
    <script language="javascript" type="text/javascript">

        function Cancel() {

        }

        $(document).ready(function () {

            //Put in the DIV id you want to display
            //		launchWindow('#dialog1');

            //if Close button is clicked
            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            //if mask is clicked
            //		$('#mask').click(function () {
            //			$(this).hide();
            //			$('.window').hide();
            //		});
        });
        function LogoutToMain() {
            Cancel();
            parent.RedirectToLogin();
        }
    </script>

    <style type="text/css">
        .igg_Control {
            visibility: visible !important;
        }

            .igg_Control table {
                visibility: visible !important;
            }
    </style>
    <!--Model window script-->
</head>
<body>
    <form id="frmPropertyPlay" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="modal-body pt-1 pl-1 pr-1" style="min-height:327px;">
            <%--<div style="vertical-align: top;" align="center" class="popup-content-page">--%>
            <ig:WebDataGrid ID="wdgPropertyPlay" runat="server" CellSpacing="0" cellpadding="0" StyleSetName="Default" ItemCssClass="item-row"
                AltItemCssClass="alternate-row" AutoGenerateColumns="false">
                <Columns>
                    <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property"
                        Width="35%">
                        <Header Text="Property" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="DominantProperty" Key="DominantProperty" Header-Text="DominantProperty"
                        Width="15%">
                        <Header Text="Dominant Property?" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="LastPlayedDate" Key="LastPlayedDate" Header-Text="LastPlayDate"
                        Width="15%">
                        <Header Text="Last Played Date" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="HostName" Key="HostName" Header-Text="Host"
                        Width="18%">
                        <Header Text="Host" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="AccountType" Key="AccountType" Header-Text="AccountType"
                        Width="12%">
                        <Header Text="Account Type" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="Status" Key="Status" Header-Text="Status"
                        Width="15%">
                        <Header Text="Status" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                </Columns>
                <Behaviors>
                    <ig:Activation Enabled="true" />
                    <ig:Paging PageSize="10" PagerCssClass="paginator" QuickPages="5">
                    </ig:Paging>
                </Behaviors>
            </ig:WebDataGrid>
            <div class="popup-button" id="btnPopUp1">
            </div>
            <%--</div>--%>
        </div>

        <div class="modal-footer text-right">
            <asp:Button ID="button" CssClass="btn btn-sm btn-secondary" Text="Cancel" runat="server" OnClientClick="parent.hideModalPopup('lgCommonModalPopup1');" />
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
