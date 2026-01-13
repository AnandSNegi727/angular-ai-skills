<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EVTViewBlock.aspx.cs" MasterPageFile="ATI.Loyalty.WebApp.Master"
    Inherits="ATI.Loyalty.WebApp.EVTViewBlock" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>

<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register TagPrefix="uc1" TagName="ucOverride" Src="~/ucOverride.ascx" %>
<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="uc3" %>
<%@ Register Src="~/UserControls/uc_CustomDataList.ascx" TagPrefix="uc_CDL" TagName="uc_CustomDataList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <style type="text/css">
        #divOfferSearchPopup .modal-dialog {
            max-width: 800px;
        }

        .modal-dialog {
            max-width: 800px !important;
        }

        #divUpdateStatus .modal-dialog {
            max-width: 500px !important;
        }

        .gridUnhide{
            visibility:inherit !important;            
        }
        .chk-disabled {
            pointer-events: none;
            filter: grayscale(100%)
        }
    </style>
    <script type="text/javascript">
        function PopulateEventStartDate() {
            if (document.getElementById('cldrEventStartDate').style.display === 'block') {
                document.getElementById('cldrEventStartDate').style.display = 'none';
            }
            else if (document.getElementById('cldrEventStartDate').style.display === 'none') {
                document.getElementById('cldrEventStartDate').style.display = 'block';
            }
        }

        function PopulateEventEndDate() {
            if (document.getElementById('cldrEventEndDate').style.display === 'block') {
                document.getElementById('cldrEventEndDate').style.display = 'none';
            }
            else if (document.getElementById('cldrEventEndDate').style.display === 'none') {
                document.getElementById('cldrEventEndDate').style.display = 'block';
            }
        }

        function PopulateReservationStartDate() {
            if (document.getElementById('cldReservationStart').style.display === 'block') {
                document.getElementById('cldReservationStart').style.display = 'none';
            }
            else if (document.getElementById('cldReservationStart').style.display === 'none') {
                document.getElementById('cldReservationStart').style.display = 'block';
            }
        }

        function PopulateReservationEndDate() {
            if (document.getElementById('cldReservationEnd').style.display === 'block') {
                document.getElementById('cldReservationEnd').style.display = 'none';
            }
            else if (document.getElementById('cldReservationEnd').style.display === 'none') {
                document.getElementById('cldReservationEnd').style.display = 'block';
            }
        }

        $(document).ready(function () {
            //$('#txtEventStartTime').timepicker({ 'timeFormat': 'h:iA' });
            //$('#txtEventEndTime').timepicker({ 'timeFormat': 'h:iA' });
            //$('#txtReservationStartTime').timepicker({ 'timeFormat': 'h:iA' });
            //$('#txtReservationEndTime').timepicker({ 'timeFormat': 'h:iA' });
            //$('#basicScheduletime .date').datepicker({
            //    'format': 'm/d/yyyy',
            //    'autoclose': true
            //});
            //$('#basicScheduletime .time').timepicker({
            //    'showDuration': true,
            //    'timeFormat': 'g:ia'
            //});
        });

        function PopDialog(id) {
            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);


            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', (winH + 90) / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);
            $("#ctl00_ContentPlaceHolder1_wdwAddPatrons").css('z-index', 1);
        }

        function CloseUpperLevelPopup() {
            $('#divAlertModalPopup').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }


        function dismissPop() {
            $('#mask').hide();
            $('.window').hide();
        }

        function ResetControls(controlId) {
            $(controlId).find('span').html("");
            $(controlId).find('input[type="text"]').val("");
            $(controlId).find('input[type="radio"]').removeAttr('checked');
            $(controlId).find('input[type="checkbox"]').removeAttr('checked');
        }
        function headerCheckedChangedHandler(checkbox) {
            var grid = $find('<%=grdWaitingList.ClientID%>');
            var checkBoxState = checkbox.checked;
            var columnKey = checkbox.parentElement.getAttribute("key");
            var rows = grid.get_rows();
            for (i = 0; i < rows.get_length(); i++) {
                var cell = rows.get_row(i).get_cellByColumnKey(columnKey);
                cell._setCheckState(checkBoxState);
                cell.set_value(checkBoxState);
            }
        }

        function headerCheckedChangedHandlerPatron(checkbox1) {
            var grid = $find('<%=grdPatronGrid.ClientID%>');
            var checkBoxState = checkbox1.checked;
            var columnKey = checkbox1.parentElement.getAttribute("key");
            var rows = grid.get_rows();
            for (i = 0; i < rows.get_length(); i++) {

                var cell = rows.get_row(i).get_cellByColumnKey(columnKey);
                if (cell._element.className.indexOf('chk-disabled') == -1) {
                    cell._setCheckState(checkBoxState);
                    cell.set_value(checkBoxState);
                }
            }
        }


        function isNumber() {
            // Decimal support.
            $('.decimal').keydown(function (event) {
                // Allow special chars + arrows 

                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                    || event.keyCode == 27 || event.keyCode == 13 || event.keyCode == 190 || event.keyCode == 110
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
                    // If it's not a number stop the keypress
                    if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                        event.preventDefault();
                    }
                }
            });
            $(".decimal").bind("paste", function (e) {
                return false;
            });
            $(".decimal").bind("drop", function (e) {
                return false;
            });

            // number support.
            $('.numeric').keydown(function (event) {
                // Allow special chars + arrows 

                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                    || event.keyCode == 27 || event.keyCode == 13
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
                    // If it's not a number stop the keypress
                    if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                        event.preventDefault();
                    }
                }
            });
            $(".numeric").bind("paste", function (e) {
                return false;
            });
            $(".numeric").bind("drop", function (e) {
                return false;
            });
        }

        $(document).ready(function () {
            isNumber();
        });

        function LaunchGroupSearchPopup(title) {
            $("#divGroupSearchPopup .modal-title").html(title);
            $("#divGroupSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function LaunchAddOrImportPopUp(title) {
            $("#divAddOrImportPopup .modal-title").html(title);
            $("#divAddOrImportPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function AlertModalPopup(title) {
            $("#divAlertModalPopup .modal-title").html(title);
            $("#divAlertModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function StatusChangePopup(title) {
            $("#divUpdateStatus .modal-title").html(title);
            $("#divUpdateStatus").modal({ backdrop: 'static', keyboard: false });
        }

        function AuthenticationPopup(title) {
            $("#divAuthentication .modal-title").html(title);
            $("#divAuthentication").modal({ backdrop: 'static', keyboard: false });
        }

        function OfferSearchPopUp(title) {
            $("#divOfferSearchPopup .modal-title").html(title);
            $("#divOfferSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function WaitingListPopUp(title) {
            $("#divWaitingList .modal-title").html(title);
            $("#divWaitingList").modal({ backdrop: 'static', keyboard: false });
        }

        function SuccessModalPopup(title) {
            $("#divSuccessModalPopup .modal-title").html(title);
            $("#divSuccessModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function TransactionFailModalPopup(title) {
            $("#divFailModalPopup .modal-title").html(title);
            $("#divFailModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowSelectLoadButton() {
            document.getElementById("authorizingSelect").style.display = "block";
            document.getElementById("<%=btnSelect.ClientID%>").style.display = "none";
        }

        function ShowSaveLoadButton() {
            document.getElementById("authorizingSave").style.display = "block";
            document.getElementById("<%=btnSaveGroups.ClientID%>").style.display = "none";
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        function dvProgressShow() {            
            document.getElementById("overlay").style.display = "block";

        }


    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%-- Tab menus  --%>
    <div>
        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
    </div>

    <%-- view block --%>
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">View Block</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">

                                    <div class="row">
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblEventName" Text="<%$ Resources: lblEventNameTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtEventName" Enabled="false" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblEventCode" Text="<%$ Resources: lblEventCodeTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtEventCode" Width="95%" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblBlockName" Text="<%$ Resources: lblBlockNameTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtBlockName" MaxLength="80" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>

                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblBlockCount" Text="<%$Resources:lblBlockCountTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtBlockCount" CssClass="form-control form-control-sm numeric" MaxLength="4" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblBlockCode" Text="<%$ Resources: lblBlockCodeTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtBlockCode" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblStatus" Text="<%$ Resources: lblStatusTxt %>" runat="server"></asp:Label>
                                            <asp:DropDownList ID="drpStatus" runat="Server" Enabled="true" CssClass="form-control form-control-sm">
                                                <asp:ListItem Text="<%$ Resources: drpStatusValue1 %>" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="<%$ Resources: drpStatusValue2 %>" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblEventStart" Text="<%$ Resources: lblEventStartTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtEventStartDate" CssClass="form-control form-control-sm" Enabled="false"
                                                runat="server" onkeypress="return false;" onkeydown="return false;" AutoPostBack="true"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-1 col-md-1">
                                            <span>Start Time</span>
                                            <asp:TextBox ID="txtEventStartTime" onkeypress="return false;" Enabled="false" onkeydown="return false;"
                                                CssClass="form-control form-control-sm" AutoPostBack="true" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblEventEnd" Text="<%$ Resources: lblEventEndTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtEventEndDate" CssClass="form-control form-control-sm" Enabled="false" runat="server"
                                                onkeypress="return false;" onkeydown="return false;" AutoPostBack="true"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-1 col-md-1">
                                            <span>End Time</span>
                                            <asp:TextBox ID="txtEventEndTime" onkeypress="return false;" onkeydown="return false;"
                                                CssClass="form-control form-control-sm" Enabled="false" AutoPostBack="true" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-1 col-md-1">
                                            <asp:Label ID="lblBlockOverage" Text="<%$Resources:lblBlockOverageTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtBlockOverage" CssClass="form-control form-control-sm numeric" MaxLength="4" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                            <asp:DropDownList ID="drpBlockOverage" runat="Server" Enabled="true" CssClass="form-control form-control-sm">
                                                <asp:ListItem Text="<%$ Resources: drpBlockOverageValue1 %>" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="<%$ Resources: drpBlockOverageValue2 %>" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblMaxNoAllowed" Text="<%$Resources:lblMaxNoAllowedTxr %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtMAxNoAllowed" Height="27px" CssClass="form-control form-control-sm numeric" MaxLength="4" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblBlockValue" Text="<%$Resources:lblBlockValueTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtBlockValue" CssClass="form-control form-control-sm decimal" MaxLength="9" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblCostToPatron" Text="<%$Resources:lblCostToPatronTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtCostToPatron" CssClass="form-control form-control-sm decimal" MaxLength="9" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblBucketToCharge" Text="<%$Resources:lblBucketToChargeTxt %>" runat="server"></asp:Label>
                                            <asp:DropDownList ID="ddlBucketToCharge" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                        </div>
                                        <%-- <div class="form-group col-2 col-md-2 displayNone">
                                            <asp:Label ID="lblSubBcktChrge" Text="<%$Resources:lblSubBcktChrgeTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtSubBucket" runat="Server" Enabled="false" ReadOnly="true" CssClass="form-control form-control-sm" />
                                        </div>--%>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblNotificationAddress" Text="<%$Resources:lblNotificationAddressTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtNotificationAddress" CssClass="form-control form-control-sm" MaxLength="80" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="lblNotifyCount" Text="<%$Resources:lblNotifyCountTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtNotifyAvailableCount" CssClass=" form-control form-control-sm numeric" MaxLength="4" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-1 col-md-1">
                                            <asp:Label ID="lblOffer" Text="<%$Resources:lblOfferTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtOffer" Enabled="false" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                            <asp:Button ID="btnAddChange" runat="server" CssClass="btn btn-sm btn-secondary" Text="Add/Change"
                                                OnClick="btnAddChange_Click" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-2 col-md-2">
                                            <asp:Label ID="lblRoomType" Text="<%$Resources:lblRoomTypeTxt %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtHotelRoomType"  CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>

                                        </div>
                                        <div class="col-2 col-md-2">
                                            <asp:Label ID="lblTier" Text="<%$Resources:lblTierTxt %>" runat="server"></asp:Label>
                                            <asp:DropDownList ID="drpTier" runat="Server" CssClass="form-control form-control-sm" Enabled="false"/>
                                        </div>

                                        <div id="divReservationstart" runat="server" class="form-group col-4 col-md-4">
                                            <div class="row">
                                                <div class="col-6 col-md-6">
                                                    <asp:Label ID="lblReservationStart" Text="<%$Resources:lblReservationStartTxt %>" runat="server"></asp:Label>
                                                    <asp:TextBox ID="txtReservationStartDate" Enabled="false" runat="server"
                                                        onkeypress="return false;" onkeydown="return false;" CssClass="form-control form-control-sm" AutoPostBack="true"></asp:TextBox>
                                                </div>

                                                <div class="col-6 col-md-6">
                                                    <span>Reservation Start Time</span>
                                                    <asp:TextBox ID="txtReservationStartTime" onkeypress="return false;" Enabled="false" CssClass="form-control form-control-sm"
                                                        onkeydown="return false;" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div id="divReservationend" runat="server" class="form-group col-4 col-md-4">
                                            <div class="row">
                                                <div class="col-6 col-md-6">
                                                    <asp:Label ID="lblReservationEnd" Text="<%$Resources:lblReservationEndTxt %>" runat="server"></asp:Label>
                                                    <asp:TextBox ID="txtReservationEndDate" Enabled="false" runat="server" CssClass="form-control form-control-sm"
                                                        onkeypress="return false;" onkeydown="return false;"></asp:TextBox>
                                                </div>

                                                <div class="col-6 col-md-6">
                                                    <span>Reservation End Time</span>
                                                    <asp:TextBox ID="txtReservationEndTime" onkeypress="return false;" Enabled="false" CssClass="form-control form-control-sm"
                                                        onkeydown="return false;" AutoPostBack="true" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <span>Total Block Count</span>
                                            <asp:TextBox ID="txtTotalBlockCount" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <span>Available</span>
                                            <asp:TextBox ID="txtAvailable" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <span>RSVP</span>
                                            <asp:TextBox ID="txtRSVP" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <span>Picked Up</span>
                                            <asp:TextBox ID="txtPickedUp" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <span>No Show</span>
                                            <asp:TextBox ID="txtNoShow" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <span>Cancelled</span>
                                            <asp:TextBox ID="txtCancelled" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <span>Wait Listed</span>
                                            <asp:TextBox ID="txtWaitListed" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-1 col-md-1  mt-3 pt-1">
                                            <asp:LinkButton ID="btnWaitingList" runat="server" Text="Waiting List" CssClass="btn btn-sm btn-success" OnClick="btnWaitingList_Click">
                                            </asp:LinkButton>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-7 col-md-7 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                        <div class="col col-md mr-3">
                                            <div class="input-group input-group-sm">
                                                <asp:TextBox ID="txtSearch" TextMode="Search" CssClass="form-control form-control-sm" runat="server" AutoCompleteType="Disabled" placeholder="Search"></asp:TextBox>
                                                <span class="input-group-append">
                                                    <asp:LinkButton runat="server" ID="lnkRefresh" CssClass="btn btn-info btn-flat" OnClick="lnkRefresh_Click">
				                                             <i class="fa fa-search mt-1" title="Search"></i>
                                                    </asp:LinkButton>
                                                    <asp:LinkButton ID="lnkReload" runat="server" CssClass="btn btn-flat bg-info" ToolTip="Refresh" OnClick="lnkReload_Click">
                                                            <i class="fas fa-sync-alt mt-1"></i>     
                                                    </asp:LinkButton>
                                                </span>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div id="dvPatronGrid" runat="server" class="form-group col-12 col-md-12">
                                            <asp:UpdatePanel runat="server" ID="pnlPatronGrid" EnableViewState="true">
                                                <ContentTemplate>
                                                    <ig:WebDataGrid ID="grdPatronGrid" runat="server" Width="99%" Height="250px" border="0" CssClass="gridUnhide"
                                                        ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                                        DataKeyFields="BlockAllocationID" key="BlockAllocationID" autogeneratebands="False"
                                                        AutoGenerateColumns="False" EnableDataViewState="True" ViewStateMode="Enabled" OnPageIndexChanged="grdPatronGrid_PageIndexChanged"
                                                        OnDataFiltering="grdPatronGrid_DataFiltering" OnInitializeRow="grdPatronGrid_OnInitializeRow">
                                                        <Columns>
                                                            <ig:BoundDataField DataFieldName="PlayerID" Key="PlayerID" CssClass="displayNone"
                                                                Width="0">
                                                                <Header CssClass="displayNone"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:TemplateDataField Header-Text="Name" Key="Name" CssClass="hand BreadCrumb">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkName" runat="server" Font-Underline="false" CssClass="hand BreadCrumb" Text='<%#DataBinder.Eval(Container, "DataItem.Name") %>' OnCommand="lnkName_Command" CommandArgument='<% #Eval("PlayerID") + ";" + Eval("BlockAllocationID") + ";" + Eval("UniversalPlayerID")+";" + Eval("PlayerStatus") %>  '></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </ig:TemplateDataField>
                                                            <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                                                                <Header Text="PlayerID"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="PhoneNumber" Key="PhoneNumber">
                                                                <Header Text="Phone Number"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="City" Key="City">
                                                                <Header Text="City"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="State" Key="State">
                                                                <Header Text="State"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="AllocationStatus" Key="AllocationStatus">
                                                                <Header Text="Status"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="GroupName" Key="GroupName" CssClass="displayNone">
                                                                <Header Text="Group Name" CssClass="displayNone"></Header>
                                                            </ig:BoundDataField>
                                                             <ig:bounddatafield datafieldname="PlayerStatus" key="PlayerStatus">
                                                                <header text="Player Status"></header>
                                                            </ig:bounddatafield>
                                                            <ig:BoundCheckBoxField  Key="Check" Header-Text="<input type='checkbox' Style='margin-left:-5px;' onchange='headerCheckedChangedHandlerPatron(this);'"
                                                                CssClass="wdgEditBlockCheck" />
                                                        </Columns>
                                                        <Behaviors>
                                                            <ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" PageSize="10" QuickPages="10"  EnableInheritance="true" FirstPageText="First" LastPageText="Last">                                                              
                                                            </ig:Paging>
                                                            <ig:EditingCore>
                                                                <Behaviors>
                                                                    <ig:CellEditing>
                                                                        <ColumnSettings>
                                                                            <ig:EditingColumnSetting ColumnKey="Name" ReadOnly="true" />
                                                                            <ig:EditingColumnSetting ColumnKey="UniversalPlayerID" ReadOnly="true" />
                                                                            <ig:EditingColumnSetting ColumnKey="PhoneNumber" ReadOnly="true" />
                                                                            <ig:EditingColumnSetting ColumnKey="City" ReadOnly="true" />
                                                                            <ig:EditingColumnSetting ColumnKey="State" ReadOnly="true" />
                                                                            <ig:EditingColumnSetting ColumnKey="AllocationStatus" ReadOnly="true" />
                                                                            <ig:EditingColumnSetting columnkey="PlayerStatus" readonly="true" />
                                                                        </ColumnSettings>
                                                                    </ig:CellEditing>
                                                                </Behaviors>
                                                            </ig:EditingCore>
                                                            <ig:Sorting>
                                                            </ig:Sorting>
                                                            <ig:Activation Enabled="true" />
                                                            <ig:Filtering EnableInheritance="True">
                                                            </ig:Filtering>
                                                            <ig:ColumnResizing Enabled="true">
                                                            </ig:ColumnResizing>
                                                        </Behaviors>
                                                        <EmptyRowsTemplate>
                                                            <span>No Data Found</span>
                                                        </EmptyRowsTemplate>
                                                    </ig:WebDataGrid>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnAddImport" runat="server" CssClass="btn btn-sm btn-primary" Text="<%$Resources:btnAddImportTxt %>" OnClick="btnAddImport_Click" />
                                    <asp:Button ID="btnUpdateStatus" runat="server" CssClass="btn btn-sm btn-success"  Text="<%$Resources:btnUpdateStatusTxt %>" OnClick="btnUpdateStatus_Click" />
                                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:btnSaveTxt %>" OnClick="btnSave_Click" />
                                    <asp:Button ID="btnClear" runat="server" CssClass="btn btn-sm btn-outline-primary" Text="<%$Resources:btnClearTxt %>"  OnClick="btnClear_Click"    />
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:btnCancelTxt %>" OnClick="btnCancel_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Authorized pop up --%>
    <div id="divAuthentication" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Event Block - New</h4>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlAuthenticate">
                    <ContentTemplate>
                        <uc1:ucOverride ID="ucOverride1" runat="server" OnOnCancel="ucOverride1_OnOnCancel"
                            OnOnOK="ucOverride1_OnOnOK" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%-- Update Status popup --%>
    <div id="divUpdateStatus" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Offer Search</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upUpdateStatus" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-6 col-md-6">
                                    <asp:Label ID="lblSelectStatus" Text="<%$Resources:lblSelectStatusText %>" runat="server"></asp:Label>
                                    <asp:DropDownList ID="drpStatusList" runat="Server" Enabled="true" CssClass="form-control form-control-sm searchable" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-12 col-md-12 text-center">
                                    <asp:Label ID="lblErorUpdateStatus" runat="server" ForeColor="Red"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnUpdateStatusCancel" OnClick="btnUpdateStatusCancel_OnClick" runat="server" data-dismiss="modal"
                                        Text="<%$Resources:btnCancelTxt %>" CssClass="btn btn-sm btn-secondary"/>
                                    <asp:Button ID="btnUpdateStatusSave" OnClick="btnUpdateStatusSave_OnClick" runat="server"
                                        Visible="true" Text="<%$Resources:btnSaveTxt %>" CssClass="btn btn-sm btn-info"/>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%-- Add or update popup --%>
    <div id="divAddOrImportPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Offer Search</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlAddImport">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-6 col-md-6">
                                    <span>Included Players</span>
                                    <asp:TextBox ID="txtTotalWhiteListRecords" CssClass="form-control form-control-sm" Text="0" Enabled="false" runat="server"></asp:TextBox>
                                </div>
                                <div class="form-group col-6 col-md-6">
                                    <span>Excluded Players</span>
                                    <asp:TextBox ID="txtTotalBlackListRecords" Text="0" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row">
                                <div class="form-group col-6 col-md-6">
                                    <span>Import Players (format : csv)</span>
                                    <asp:FileUpload runat="server" ID="fuAddAccessList" CssClass="form-control form-control-sm"/>
                                </div>
                                <div class="form-group col-3 col-md-3">
                                    <asp:RadioButtonList runat="server" ID="radBtnAccessType" RepeatDirection="Vertical">
                                        <asp:ListItem Text="<%$ Resources: radBtnAccessTypeValue1 %>" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="<%$ Resources: radBtnAccessTypeValue2 %>" Value="2"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                    <asp:Button ID="imgBtnAccessListSave" runat="server" OnClientClick="dvProgressShow();" Text="<%$Resources:btnSaveTxt %>" CssClass="btn btn-sm btn-success" OnClick="imgBtnAccessListSave_OnClick" />
                                </div>
                                <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                    <asp:Button ID="imgbtnClearList" runat="server" Text="Clear" ToolTip="Clear Player's List" CssClass="btn btn-sm btn-danger" OnClientClick="AlertModalPopup('CLEAR LIST');" />
                                </div>

                            </div>

                            <div class="row">
                                <div class="form-group col-5 col-md-5">
                                    <span>Add Players</span>
                                    <asp:TextBox runat="server" ID="txtPlayerId" CssClass="form-control form-control-sm" Text="" PlaceHolder="Player Id" AutoCompleteType="Disabled"/>
                                </div>

                                <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                    <asp:LinkButton runat="server" ID="lnkPlayerSearch" CssClass="btn btn-sm btn-info" OnClick="lnkPlayerSearch_Click"><i class="fa fa-search" title="Search"></i></asp:LinkButton>
                                </div>

                                <div class="form-group col-3 col-md-3 form-check mt-3 ml-2">
                                    <asp:CheckBox Text="Excluded List" ID="chkIsPlayerBlackList" runat="server" />
                                </div>
                                <div class="form-group col-2 col-md-2 mt-3 pt-1">
                                    <asp:Button ID="imgBtnAddPlayerSave" OnClick="imgBtnAddPlayerSave_OnClick" runat="server" Enabled="false"
                                        Text="Add Player" CssClass="btn btn-sm btn-primary"/>
                                </div>
                            </div>

                            <div class="row">
                                <div class="form-group col-6 col-md-6">
                                    <asp:Label ID="lblPlayerName" CssClass="text-bold" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="form-group col-5 col-md-5">
                                    <span>Find Player In Invitation List</span>
                                    <asp:TextBox runat="server" ID="txtFindPlayerId" CssClass="form-control form-control-sm" Text="" PlaceHolder="Player Id" AutoCompleteType="Disabled"/>
                                </div>
                                <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                    <asp:Button ID="imgBtnFindPlayers" OnClick="imgBtnFindPlayers_OnClick" Text="Find" runat="server" CssClass="btn btn-sm btn-primary" />
                                </div>
                            </div>

                            <div class="row" style="display:none">
                                <div class="col-8">
                                                    <uc_CDL:uc_CustomDataList runat="server" id="ddlGroups" DeleteVisible="true" RepeatColumns="3" ControlHeight="100px" OnDeleting="uc_CustomDataList_Deleting"/>
                                </div>
                                <div class="col-3">
                                    <div class="row">
                                        <div class="col-md-3 offset-md-2 mb-1">
                                            <asp:Button ID="btnAddGroup" OnClick="btnAddGroup_Click" Text="<%$Resources:AddRemoveGroups %>" runat="server" CssClass="btn btn-sm btn-primary" />
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-8 offset-md-2">
                                            <button class="btn btn-sm btn-success w-auto h-auto pull-right" id="authorizingSave" style="display: none" disabled>
                                                <span class="spinner-border spinner-border-sm"></span>
                                                Save
                                            </button>

                                            <asp:Button ID="btnSaveGroups" OnClientClick="ShowSaveLoadButton();" OnClick="btnSaveGroup_Click" Text="<%$Resources:btnSaveTxt %>" CssClass="btn btn-sm btn-success" runat="server"/>
                                        </div>

                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="form-group col-6 col-md-6">
                                    <span><%=Localize("ImportManifestTxt") %></span>
                                    <asp:TextBox ID="txtConfirmationBox" CssClass="form-control form-control-sm numeric" runat="server"></asp:TextBox>
                                </div>
                                <div class="form-group col-2 col-md-2 mt-3 pt-1">
                                    <asp:Button ID="btnPatronSearch" CssClass="btn btn-sm btn-success" Text="<%$Resources:btnPatronSearchTxt %>" runat="server" OnClick="btnPatronSearch_Click" />
                                </div>
                                <div class="form-group col-4 col-md-4">
                                    <span>Tour Name</span>
                                    <asp:TextBox ID="txtTourName" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <asp:Label ID="lblListMessage" runat="server" ForeColor="Red"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnAddPatron" runat="server" Text="<%$Resources:btnAddPatronTxt %>" CssClass="btn btn-sm btn-info" OnClick="btnAddPatron_Click" />
                                    <asp:Button ID="btnCancelPatron" OnClick="btnCancelPatron_Click" runat="server" Text="<%$Resources:btnCancelTxt %>" CssClass="btn btn-sm btn-secondary"/>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="imgBtnAccessListSave"/>
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>

       <%-- <div id="dvProgress" class="card" style="left: 45%; text-align: center; position: fixed; z-index: 1; top: 35%; box-shadow: 0 4px 8px 0 rgba(0,0,0,0.2); transition: 0.3s; border-radius: 5px; display:none;">
            <div class="spinner-border text-info"></div>
        </div>--%>



        <!-- Fullscreen overlay -->
<div id="overlay" style="
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(0,0,0,0.5); /* semi-transparent black */
    z-index: 9999; /* above everything */
    display: none; /* hidden by default */
    text-align: center;
">
    <!-- Centered loader card -->
    <div id="dvProgress" class="card" style="
        display:inline-block;
        margin-top:15%;
        padding:20px;
        background:#fff;
        border-radius:5px;
        box-shadow:0 4px 8px rgba(0,0,0,0.2);
    ">
        <div class="spinner-border text-info"></div>        
    </div>
</div>
    </div>

    <%-- Add/Remove Groups popup --%>
    <div id="divGroupSearchPopup" class="modal fade">
           <div class="modal-dialog" style="max-width:2000px">
            <div class="modal-content">
                <div class="modal-header bg-info">
                        <h4 class="modal-title"><asp:Literal runat="server" Text="<%$Resources:SelectGroups%>" /></h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12">
                            <uc3:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" CheckBoxVisible="true" PageSize="5" DisableStartDate="true" DisableEndDate="true"
                                    PositiveActionVisible="false" StatusVisible="true" StatusEnabled ="false" StatusDataColumnVisible="false" DownloadVisible="false" IncludeExpiredGroups="false" IsLandingPage="false"/>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 text-right">
                            <asp:Button ID="btnCancelGroupPopup" OnClick="btnCancelGroupPopup_Click" runat="server" CssClass="btn btn-sm btn-secondary" Font-Size="Small" Text="<%$Resources:Global,Cancel %>" ToolTip="<%$Resources:Global,Cancel %>" />
                            <button class="btn btn-secondary w-auto h-auto pull-right" id="authorizingSelect" style="display: none" disabled>
                                <span class="spinner-border spinner-border-sm"></span>
                                Select
                            </button>
                            <asp:Button ID="btnSelect" Class="btn btn-secondary" OnClientClick="ShowSelectLoadButton();" OnClick="btnSelectGroup_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:Global,Select %>" ToolTip="<%$Resources:Global,Select %>" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Alert model popup --%>
    <div id="divSuccessModalPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12 text-center">
                            <span>Transaction saved successfully.</span>
                        </div>
                    </div>
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <asp:UpdatePanel runat="server" ID="UpdatePanel2" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Button CssClass="btn btn-sm btn-success" ID="btnSuccesOk" Text="OK" runat="server"
                                        OnClick="btnSuccesOk_OnClick" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Transaction fail Alert model popup --%>
    <div id="divFailModalPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-12 text-center">
                                <span style="color:red">Transaction Failed.Check log for more details.</span>
                        </div>
                    </div>
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Button CssClass="btn btn-sm btn-success" ID="btnFail" Text="OK" runat="server"
                                        OnClick="btnFail_Click" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <%-- Alert model popup --%>
    <div id="divAlertModalPopup" class="modal fade"  role="dialog">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="UpdatePanel4" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body" id="div1" runat="server">
                            <div class="row">
                                <div class="col-12 text-center">
                                    <span> <%=Localize("ClearInvtText") %></span>
                                </div>
                            </div>
                            <div class="row pt-2">
                                <div class="col-12 text-right">
                                    <asp:Button ID="imgBtnClearInvitationList" OnClick="imgBtnClearInvitationList_OnClick"
                                        runat="server" CssClass="btn btn-success"   Text="<%$Resources:imgBtnClearInvitationListTxt %>" />
                                    <asp:Button ID="ImageButton5" runat="server" data-dismiss="modal"
                                        CssClass="btn btn-secondary" Text="<%$Resources:ImageButton5Txt %>" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%-- Offer Search model popup --%>
    <div id="divOfferSearchPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Offer Search</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlOfferSearch" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <uc1:ucEventOfferSearch runat="server" ID="ucEventOfferSearch" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%-- Waiting List model popup --%>
    <div id="divWaitingList" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Waiting List</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWaitingList" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <ig:WebDataGrid ID="grdWaitingList" runat="server" Width="99%" Height="343px" border="0"
                                    ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                    DataKeyFields="BlockAllocationID" key="BlockAllocationID" autogeneratebands="False"
                                    AutoGenerateColumns="False" EnableDataViewState="True" ViewStateMode="Enabled">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="PlayerID" Key="PlayerID" CssClass="wdgEditBlockHide"
                                            Width="0">
                                            <Header CssClass="wdgEditBlockHide"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Name" Key="Name">
                                            <Header Text="Name"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                                            <Header Text="Player ID"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="TierName" Key="TierName">
                                            <Header Text="Tier"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="DateWaitList" Key="DateWaitList">
                                            <Header Text="Date Wait Listed"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="AllocationStatus" Key="AllocationStatus">
                                            <Header Text="Status"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundCheckBoxField Key="Check" Header-Text="<input type='checkbox' Style='margin-left:-5px;' onchange='headerCheckedChangedHandler(this);'"
                                            CssClass="wdgEditBlockCheck" />
                                    </Columns>
                                    <Behaviors>
                                        <ig:EditingCore>
                                            <Behaviors>
                                                <ig:CellEditing>
                                                    <ColumnSettings>
                                                        <ig:EditingColumnSetting ColumnKey="Name" ReadOnly="true" />
                                                        <ig:EditingColumnSetting ColumnKey="PlayerID" ReadOnly="true" />
                                                        <ig:EditingColumnSetting ColumnKey="TierName" ReadOnly="true" />
                                                        <ig:EditingColumnSetting ColumnKey="DateWaitList" ReadOnly="true" />
                                                        <ig:EditingColumnSetting ColumnKey="AllocationStatus" ReadOnly="true" />
                                                    </ColumnSettings>
                                                </ig:CellEditing>
                                            </Behaviors>
                                        </ig:EditingCore>
                                        <ig:Sorting>
                                        </ig:Sorting>
                                        <ig:Activation Enabled="true" />
                                        <ig:Filtering EnableInheritance="True">
                                        </ig:Filtering>
                                        <ig:ColumnResizing Enabled="true">
                                        </ig:ColumnResizing>
                                        <ig:Paging EnableInheritance="True" PageSize="5">
                                        </ig:Paging>
                                    </Behaviors>
                                    <EmptyRowsTemplate>
                                        <span>No Data Found</span>
                                    </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </div>

                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnWaitingListChangeStatus" runat="server" Text="<%$Resources:btnWaitingListChangeStatusTxt %>"
                                        CssClass="btn btn-sm btn-info" OnClick="btnUpdateStatus_Click" />
                                    <asp:Button ID="btnWaitingListCancel" OnClick="btnWaitingListCancel_OnClick" runat="server"
                                        Visible="true" Text="<%$Resources:btnCancelTxt %>" CssClass="btn btn-sm btn-secondary" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <asp:HiddenField runat="server" ID="btnHiddenVal" />

    <div class="ig-dialog displayNone ig_dialog2" style="height: 200px!important; background: #fff"
        id="dvDilog">
        <div id="dvHeader">
            View Block
        </div>
        <div style="text-align: center;" align="left">
            <div class="grid" style="width: 100%; margin-top: 50px;">
                <asp:Label ID="lblSucessNotification" runat="server" Style="text-align: center;"
                    Font-Bold="True" Font-Size="Small" ClientIDMode="Static"></asp:Label>
                <div align="center" style="margin-top: 20px;">
                    <asp:Button runat="server" ID="btnClose" CssClass="btn small" Text="<%$Resources:btnCloseTxt %>" OnClick="btnClose_Click" />
                    <%-- <asp:Button runat="server" ID="btnCloseOnly" CssClass="btn small" Text="OK" OnClick="btnCloseOnly_Click" Visible="false" />--%>
                </div>
            </div>
        </div>
    </div>

    <a id="IdViewActiveEvent" runat="server" style="display: none;" onclick="LaunchViewActiveEventSchedule(header);"></a>
    <asp:LinkButton ID="lnkRefreshGrid" runat="server" ClientIDMode="Static" CssClass="displayNone" OnClick="lnkRefreshGrid_Click"></asp:LinkButton>
    <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />
    <asp:HiddenField ID="hdnEventID" runat="server" />

    <script type="text/javascript">

        function LaunchActicveEventSchedule(header) {
            $("#dialog1").css("width", "70%");
            launchWindow('#dialog1', 'ViewPatronDetails.aspx?EventId=0', header, '001');
        }

        function SuccessMessage(msg, redirection) {
            $("#dvDilog").removeClass("displayNone");
            $("#lblSucessNotification").html(msg);
            document.getElementById("<%=hdnRedirectionEnabled.ClientID%>").value = redirection;
            return false;
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#lblSucessNotification").text('');
            return false;
        }
        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
        }


    </script>
</asp:Content>
