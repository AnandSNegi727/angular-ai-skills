<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_AdvanceAwardSearch.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_AdvanceAwardSearch" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="ucCGV" %>

<div class="row">
    <div class="col-12 col-md-12">
        <asp:UpdatePanel ID="pnlUpdteAdvanceOfferSearch" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlOfferSearch" runat="server">
                    <div class="row form-group">
                        <div class="col col-md">
                            <asp:Panel ID="pnlAdvanceOfferSearch" Width="100%" runat="server">
                                <div class="row align-items-center p-1">
                                   <div class="col-4">
                                        <asp:Label runat="server" Text="<%$Resources:AwardName %>" Visible="true" />
                                        <asp:TextBox ID="txtAwardName" runat="server" CssClass="form-control form-control-sm" MaxLength="50" placeholder="<%$Resources:AwardName %>" TextMode="Search" autocomplete="off" ToolTip="<%$Resources:AwardName %>"></asp:TextBox>
                                    </div>
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:Properties %>" Visible="true" />
                                        <asp:ListBox runat="server" ID="lbAwardProperties" SelectionMode="Multiple" Height="100%" CssClass="border-0 multiselected-list" Width="100%"></asp:ListBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="<%$Resources:StartDate %>" Visible="true" />
                                        <div class="input-group date datepicker" id="startDate">
                                            <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtAwardStartDate" AutoPostBack="false" placeholder="<%#ATI.Loyalty.Models.Constants.DateTimeFormats.MM_dd_yyyy.ToUpper() %>" ToolTip="<%$Resources:StartDate %>" ></asp:TextBox>
                                            <span class="input-group-addon cal" id="spnPickerStartDate" runat="server">
                                                <em class="fa fa-calendar p-2"></em>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="<%$Resources:EndDate %>" Visible="true" />
                                        <div class="input-group date datepicker" id="endDate">
                                            <asp:TextBox CssClass="form-control form-control-sm dateStyle w-auto h-auto" runat="server" ID="txtAwardEndDate" AutoPostBack="false" placeholder="<%#ATI.Loyalty.Models.Constants.DateTimeFormats.MM_dd_yyyy.ToUpper() %>" ToolTip="<%$Resources:EndDate %>" />
                                            <span class="input-group-addon cal" id="spnPickerEndDate" runat="server">
                                                <em class="fa fa-calendar p-2"></em>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="col-1" runat="server" id="dvAwardPrivateFilter" visible="true">     
                                            <asp:Label ID="lblAwardPrivate" runat="server"><%= Localize("Private") %></asp:Label>                                                                                   
                                            <asp:DropDownList ID="ddlAwardIsPrivate" runat="server" CssClass="form-control form-control-sm">
                                            <asp:ListItem Value="-1" Text="<%$Resources:All %>"></asp:ListItem>
                                             <asp:ListItem Value="1" Text="<%$Resources:Yes %>"></asp:ListItem>
                                             <asp:ListItem Value="0" Text="<%$Resources:No %>"></asp:ListItem>
                                        </asp:DropDownList>                                          
                                    </div>
                                    <div class="col-1">
                                        <asp:Button ID="btnAwardSearchResult" Text="<%$Resources:Search %>" runat="server" OnClientClick="ShowLoadButton();" CssClass="btn btn-sm btn-info mt-3" Font-Size="Small" OnClick="btnAwardSearchResult_Click" />
                                    </div>

                                </div>
                                <div class="row p-1">
                                    <div class="col GoLeft">
                                        <ucCGV:uc_CustomGridview ID="grid_AwardList" runat="server"
                                            OnPageIndexChanging="grid_AwardList_OnPageIndexChanging"
                                            OnRowDataBound="grid_AwardList_RowDataBound" 
                                            ActionVisible="false" 
                                            CheckBoxVisible="false" 
                                            OnCheckedChanged="chkActive_CheckedChanged"
                                            OnSelectedIndexChanged="grid_AwardList_SelectedIndexChanged"
                                            DownloadVisible="false"
                                            NegativeActionVisible="false"
                                            PositiveActionVisible="false"
                                            EmptyDataText="<%$Resources:NoAwardFound %>"
                                            ShowFooter ="false"
                                            PageSize="10"/>
                                    </div>
                                </div>
                                <div class="row justify-content-center">
                                    <div class="col-12 align-self-center">
                                        <asp:Label ID="lblAwardErrorMessage" CssClass="error" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</div>

<%--<script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
<script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
<script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
<script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>--%>

<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        //RenderPropertiesMultiSelectDropDown();
        SetMultiselectDropdown();
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
           // RenderPropertiesMultiSelectDropDown();
            SetMultiselectDropdown();
        });
        //RenderDatePicker();
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
           // RenderDatePicker();
        }
    });

    <%--function RenderDatePicker() {
        $("#startDate").datepicker({
            format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
            //endDate: "dateToday",
            todayHighlight: true,
            autoclose: true
        }).on('clearDate', function (selected) {
            $(this).data('stickyStartDate', 'clear');
            $('#endDate').datepicker('setStartDate', null);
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

        $("#endDate").datepicker({
            format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
            startDate: new Date(Date.now() + 86400000),
            todayHighlight: false,
            autoclose: true
        }).on('clearDate', function (selected) {
            $(this).data('stickyEndDate', 'clear');
            $('#startDate').datepicker('setEndDate', null);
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

    }--%>

    <%--function RenderPropertiesMultiSelectDropDown() {
        $('.multiselectedProp-list').multiselect({
            buttonClass: 'form-control text-left',
            buttonWidth: '100%',
            includeSelectAllOption: true,
            nonSelectedText: '<%= Globalize("NoneSelected") %>',
            nSelectedText: '<%= Globalize("Selected") %>',
            allSelectedText: '<%= Globalize("AllSelected") %>',
            selectAllText: '<%= Globalize("SelectAll") %>',
            enableFiltering: true,
            enableCaseInsensitiveFiltering: true,
            maxHeight: 300,
            includeFilterClearBtn: true,
            numberDisplayed: 2
        });
    };--%>
    

    function SetMultiselectDropdown() {
        $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
        $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
    }

</script>
