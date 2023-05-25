<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="DashboardPlayerGroups.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashboardPlayerGroups" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="ucGSV" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="ucCGView" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--<script src="JS/jquery.min.js" type="text/javascript"> </script>--%>
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
    <%--<link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />--%>
</asp:Content>
<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
    <asp:UpdatePanel runat="server" ID="upDashboardGroup" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("PLAYER_GROUPS") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>
                        <div class="card-body">

                            <asp:Panel ID="pnlPlayerGroup" Width="100%" runat="server" Visible="false">
                                 <div class="row align-items-center p-1">
                                     <div class="col-1 text-left">
                                         <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="<%$Resources:ACTIVE %>" AutoPostBack="true"
                                            OnCheckedChanged="chkStatusChanged" />
                                     </div>
                                    <%-- <div class="col-2 text-left">
                                         
                                      </div>
                                     <div class="col-1 col-md-1 col-sm-1 text-left">
                                        <asp:Button ID="btnSearchAssignedOffer" Text="<%$Resources:SEARCH %>" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" OnClick="btnSearchAssignedOffer_Click" />
                                    </div>--%>
                                    <div class="col text-right">
                                        <asp:Button ID="btnAddActiveGroup" runat="server" Text="<%$Resources:ADD_ACTIVE_GROUP %>" CssClass="btn btn-sm btn-info" OnClick="btnAddActiveGroup_Click" />
                                    </div>
                                </div>

                                <div class="row p-1">
                                    <div id="dvPlayerGroups" class="table-responsive p-0 gridview">
                                        <ucCGView:uc_CustomGridview ID="grid_PlayerGroupList" runat="server"
                                            OnPageIndexChanging="grid_PlayerGroupList_OnPageIndexChanging"
                                            OnRowDataBound="grid_PlayerGroupList_RowDataBound" 
                                            ActionVisible="false" 
                                            ActionHeaderVisible ="false"
                                            CheckBoxVisible="false"
                                            OnSelectedIndexChanged="grid_PlayerGroupList_SelectedIndexChanged"
                                            DownloadVisible="false"
                                            NegativeActionVisible="false"
                                            PositiveActionVisible="false"
                                            EmptyDataText="<%$Resources:NoPlayersGroupsFound %>"
                                            ShowFooter ="false"
                                            PageSize="10"/>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-7 text-right">
                                       <asp:Label ID="lblRemoveErrorMessage" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-5 text-right">
                                        <asp:Button ID="btnRemovePlayerGroup" CssClass="btn btn-sm btn-danger" runat="server" OnClick="btnRemovePlayerGroup_Click"
                                            Text="<%$Resources:DELETE_GROUP %>" Font-Size="Small" />
                                    </div>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlGroups" runat="server">
                                <ucGSV:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" 
                                                        CheckBoxVisible="false" PageSize="10"
                                                        PositiveActionVisible="false" StatusVisible="true" StatusEnabled="false" StatusDataColumnVisible="true" 
                                                        DownloadVisible="false"  IsLandingPage="true" IncludeExpiredGroups="false" ActionHeaderVisible="false" 
                                                        OnSelectedIndexChanged="grid_GroupList_SelectedIndexChanged"/>
                                <div class="row">
                                    <div class="col-7 align-self-center text-right">
                                       <asp:Label ID="lblAddErrorMessage" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-5 text-right">
                                        <asp:Button ID="btnAddToGroup" CssClass="btn btn-sm btn-info" runat="server" Font-Size="Small"
                                            OnClick="btnAddToGroup_Click" OnClientClick="DisableAddButton();" Text="<%$Resources:ASSIGN_PLAYER_GROUP %>" />
                                        <asp:Button ID="btnCancelAndReturn" CssClass="btn btn-sm btn-secondary" runat="server"
                                            OnClick="btnCancelAndReturn_Click" Text="<%$Resources:RETURN_PLAYER_GROUP %>" Font-Size="Small" />
                                    </div>
                                </div>                                
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>

            <div id="PatronViewWarningModal" class="modal fade">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header bg-warning">
                            <h4 class="modal-title"><%= Localize("PLAYER_GROUPS") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <span><%= Localize("MSG_REMOVAL_WARNING") %> </span>
                                        </div>
                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <div class="row pt-2">
                                        <div class="col-12">
                                            <asp:Button ID="btnDialogCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnDialogCancel_Click"/>
                                            <asp:Button ID="btnDialogOK" runat="server" Text="<%$Resources:Global, OK %>" CssClass="btn btn-sm btn-info" OnClick="btnDialogOK_Click" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <asp:HiddenField runat="server" ID="hdnSelectedGroupId" Value="0" />
        </ContentTemplate>
    </asp:UpdatePanel>


    <script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <script src="JS/utility.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">

        function ShowWarningModalPatron() {
            $("#PatronViewWarningModal").modal({ backdrop: 'static', keyboard: false });
            return false;
        };

        function HideWarningModalPatron() {
            $('#PatronViewWarningModal').modal('hide');
            $('.modal-backdrop').hide();
        };

    </script>
    
<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        RenderMultiSelectDropDown();
        SetMultiselectDropdown();
        $(".lstGroupTypeSearch").multiselect('selectAll', false);
        $(".lstGroupTypeSearch").multiselect('updateButtonText');
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDown();
            SetMultiselectDropdown();
        });
        RenderDatePicker();
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            RenderDatePicker();
        }
    });

    function RenderDatePicker() {
        $("#startDateGroup").datepicker({
            format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
            todayHighlight: true,
            autoclose: true
        }).on('clearDate', function (selected) {
            $(this).data('stickyStartDate', 'clear');
            $('#endDateGroup').datepicker('setStartDate', null);
        }).on('show', function (e) {
            if (e.date) {
                $(this).data('stickyStartDate', e.date);
            }
            else {
                $(this).data('stickyStartDate', null);
            }
        }).on('hide', function (e) {
            var stickyDate = $(this).data('stickyStartDate');
            if (!e.date && stickyDate && stickyDate != 'clear') {
                $(this).datepicker('setDate', stickyDate);
                $(this).data('stickyStartDate', null);
            }
        });

        $("#endDateGroup").datepicker({
            format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
            startDate: new Date(Date.now() + 86400000),
            todayHighlight: false,
            autoclose: true
        }).on('clearDate', function (selected) {
            $(this).data('stickyEndDate', 'clear');
            $('#startDateGroup').datepicker('setEndDate', null);
        }).on('show', function (e) {
            if (e.date) {
                $(this).data('stickyEndDate', e.date);
            }
            else {
                $(this).data('stickyEndDate', null);
            }
        }).on('hide', function (e) {
            var stickyDate = $(this).data('stickyEndDate');
            if (!e.date && stickyDate && stickyDate != 'clear') {
                $(this).datepicker('setDate', stickyDate);
                $(this).data('stickyEndDate', null);
            }
        });

    }

    function RenderMultiSelectDropDown() {
        var allSelectedText = '<%= Localize("AllGroupTypesSelected") %>';
        var noneSelectedText = '<%=Localize("NoneSelectedGroupTypes") %>';
        var fewSelectedText = '<%= Globalize("Selected") %>';
        var selectAllText = '<%= Globalize("SelectAll") %>';

        $('.lstGroupTypeSearch').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            selectAllNumber: false,
            nonSelectedText: noneSelectedText,
            nSelectedText: fewSelectedText,
            allSelectedText: allSelectedText,
            selectAllText: selectAllText
        });
    }
    

    function SetMultiselectDropdown() {
        $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
        $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
    }

</script>

</asp:Content>
