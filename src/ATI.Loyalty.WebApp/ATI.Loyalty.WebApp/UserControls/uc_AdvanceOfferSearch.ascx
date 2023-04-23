<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_AdvanceOfferSearch.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_AdvanceOfferSearch" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="ucCGV" %>
<link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
<link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
<link href="CSS/font-awesome.min.css" rel="stylesheet" />
<link href="Themes/google-font.css" rel="stylesheet" />
<link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
<link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
<link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
<link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
<link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
<link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
<link href="Themes/custom.css" rel="stylesheet" />

<%--Style sheets--%>
<style type="text/css">
    .header {
        padding: 10px 16px !important;
        background: #555;
        color: #f1f1f1;
    }

    .sticky {
        position: fixed !important;
        top: 0;
        width: 100%;
    }

        .sticky + .contentBody {
            padding-top: 102px;
        }

    .multiselect-container {
        width: 100% !important;
    }

    .multiselect.dropdown-toggle {
        text-align: left !important
    }

    textarea {
        resize: none !important;
    }

    .day {
        background-image: none !important;
    }

    .dateStyle {
        margin-left: -1% !important;
    }

    .bootstrap-iso .text-left {
        text-align: left !important;
    }

    .multiselect-selected-text {
        font-size: .875rem !important;
    }

    .cal {
        background-color: #e9ecef;
        border: 1px solid #ced4da;
        border-radius: .25rem;
        margin-left: -28px !important;
        z-index: 100;
    }

    .text-left {
        text-align: left !important;
    }
</style>

<div class="row">
    <div class="col-12 col-md-12">
        <asp:UpdatePanel ID="pnlUpdteAdvanceOfferSearch" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlGroupMgmt" runat="server">
                    <div class="row justify-content-center">
                        <div class="col-1 align-self-center">
                            <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                <span class="sr-only"></span>
                            </div>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md">
                            <asp:Panel ID="pnlAdvanceOfferSearch" Width="100%" runat="server">
                                <div class="row align-items-center p-1">
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="<%$Resources:CampaignCode %>" Visible="true" />
                                        <asp:TextBox ID="txtCampaignCode" runat="server" CssClass="form-control form-control-sm" placeholder="<%$Resources:CampaignCode %>" ToolTip="<%$Resources:CampaignCode %>" TextMode="Search" autocomplete="off"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="<%$Resources:OfferName %>" Visible="true" />
                                        <asp:TextBox ID="txtOfferName" runat="server" CssClass="form-control form-control-sm" placeholder="<%$Resources:OfferName %>" TextMode="Search" autocomplete="off" ToolTip="<%$Resources:OfferName %>"></asp:TextBox>
                                    </div>
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:Properties %>" Visible="true" />
                                        <asp:ListBox runat="server" ID="lbProperties" SelectionMode="Multiple" Height="100%" CssClass="border-0 multiselected-list" Width="100%"></asp:ListBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="<%$Resources:OfferStartDate %>" Visible="true" />
                                        <div class="input-group date datepicker" id="startDate">
                                            <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDate" AutoPostBack="false" placeholder="<%$Resources:DateFormat_Placeholder %>" ToolTip="<%$Resources:OfferStartDate %>" ></asp:TextBox>
                                            <span class="input-group-addon cal" id="spnPickerStartDate" runat="server">
                                                <em class="fa fa-calendar p-2"></em>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="col-2">
                                        <asp:Label runat="server" Text="<%$Resources:OfferEndDate %>" Visible="true" />
                                        <div class="input-group date datepicker" id="endDate">
                                            <asp:TextBox CssClass="form-control form-control-sm dateStyle w-auto h-auto" runat="server" ID="txtEndDate" AutoPostBack="false" placeholder="<%$Resources:DateFormat_Placeholder %>" ToolTip="<%$Resources:OfferEndDate %>" />
                                            <span class="input-group-addon cal" id="spnPickerEndDate" runat="server">
                                                <em class="fa fa-calendar p-2"></em>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="col-1" runat="server" id="dvPrivateFilter" visible="true">     
                                            <asp:Label ID="lblPrivate" runat="server"><%= Localize("Private") %></asp:Label>                                                                                   
                                            <asp:DropDownList ID="ddlIsPrivate" runat="server" CssClass="form-control form-control-sm">
                                            <asp:ListItem Value="-1" Text="<%$Resources:All %>"></asp:ListItem>
                                             <asp:ListItem Value="1" Text="<%$Resources:Yes %>"></asp:ListItem>
                                             <asp:ListItem Value="0" Text="<%$Resources:No %>"></asp:ListItem>
                                        </asp:DropDownList>                                          
                                    </div>
                                    <div class="col-1">
                                        <button class="btn btn-info w-auto h-auto pull-right" id="authorizing" style="display: none" disabled>
                                            <span class="spinner-border spinner-border-sm"></span>
                                            Search
                                        </button>
                                        <asp:Button ID="btnSearchResult" Text="<%$Resources:Search %>" runat="server" OnClientClick="ShowLoadButton();" CssClass="btn btn-sm btn-info mt-3" Font-Size="Small" OnClick="btnSearchResult_Click" />
                                    </div>

                                </div>
                                <div class="row p-1">
                                    <div class="col GoLeft">
                                        <ucCGV:uc_CustomGridview ID="grid_OfferList" runat="server"
                                            OnPageIndexChanging="grid_OfferList_OnPageIndexChanging"
                                            OnCheckBoxClick="grid_OfferList_CheckBoxClick"
                                            OnRowDataBound="grid_OfferList_RowDataBound" 
                                            ActionVisible="false" 
                                            CheckBoxVisible="false" 
                                            OnCheckedChanged="chkActive_CheckedChanged"
                                            OnSelectedIndexChanged="grid_OfferList_SelectedIndexChanged"
                                            OnPositiveClicking="grid_OfferList_ViewClicking"
                                            DownloadVisible="false"
                                            NegativeActionVisible="false"
                                            PositiveActionVisible="false"
                                            EmptyDataText="<%$Resources:NoOfferFound %>"
                                            
                                            PageSize="10"/>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-11 align-self-center">
                                        <asp:Label ID="lblErrorMessage" CssClass="error" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-1 align-content-end">
                                        <asp:Button ID="btnSelectOffer" BorderStyle="None" CssClass="btn btn-sm btn-info" runat="server" Text="Select"  /><%--OnClick="btnSelectOffer_Click"--%>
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

<!-- jQuery -->
<%--<script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
<!-- jQuery UI 1.11.4 -->
<script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>--%>
<script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
<script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
<script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
<script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>

<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        RenderPropertiesMultiSelectDropDown();
        SetMultiselectDropdown();
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderPropertiesMultiSelectDropDown();
            SetMultiselectDropdown();
        });
        RenderDatePicker();
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            RenderDatePicker();
        }
    });

    function RenderDatePicker() {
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

    }

    function RenderPropertiesMultiSelectDropDown() {
        $('.multiselectedProp-list').multiselect({
            buttonClass: 'form-control text-left',
            buttonWidth: '100%',
            includeSelectAllOption: true,
           <%-- nonSelectedText: '<%= Globalize("NoneSelected") %>',
            nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Globalize("AllSelected") %>',
            selectAllText: '<%= Globalize("SelectAll") %>',--%>
            enableFiltering: true,
            enableCaseInsensitiveFiltering: true,
            maxHeight: 300,
            includeFilterClearBtn: true,
            numberDisplayed: 2
        });
    };
    function StopParent() {
    }

    function ShowLoadButton() {
        document.getElementById("authorizing").style.display = "block";
        document.getElementById("<%=btnSearchResult.ClientID%>").style.display = "none";
    }

    function ShowProgress() {
        var spinner = document.getElementById("page-spinner");
        spinner.style.display = "block";
    }

    function SetMultiselectDropdown() {
        $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
        $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
    }

    function OnCheckChanged(checkBox) {
        var id = checkBox.children[0].id;
        $('#' + id).closest("tr").find("[id*=lnkActive]")[0].click();
        ShowProgress();
    }
</script>
