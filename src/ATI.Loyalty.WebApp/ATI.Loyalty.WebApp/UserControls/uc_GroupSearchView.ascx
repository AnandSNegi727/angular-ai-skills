<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_GroupSearchView.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_GroupSearchView" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="ucCGV" %>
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
        <asp:UpdatePanel ID="pnlUpdteGroupMgmtLst" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlGroupMgmt" runat="server">
                    <div class="row justify-content-center">
                    </div>
                    <div class="row form-group">
                        <div class="col col-md">
                            <asp:Panel ID="pnlGroupSearch" Width="100%" runat="server">
                                <div class="row align-items-center p-1">
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:GroupName %>" Visible="true" />
                                        <asp:TextBox ID="txtGroupName" runat="server" CssClass="form-control form-control-sm" placeholder="<%$Resources:GroupName %>" ToolTip="<%$Resources:GroupName %>" TextMode="Search" autocomplete="off" onkeypress="return SearchGroups(event);" ></asp:TextBox>
                                    </div>
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:GroupType %>" Visible="true" />
                                        <asp:ListBox ID="lstGroupTypeSearch" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm lstGroupTypeSearch" Width="0%" ToolTip="<%$Resources:GroupType %>" />
                                        <asp:HiddenField runat="server" ID="hdnAllSelected" Value="<%$Resources:AllGroupTypesSelected %>" />
                                        <asp:HiddenField runat="server" ID="hdnNoneSelected" Value="<%$Resources:NoneSelectedGroupTypes %>" />
                                        <asp:HiddenField runat="server" ID="hdnFewSelected" Value="<%$Resources:Global, Selected %>" />
                                        <asp:HiddenField runat="server" ID="hdnSelectAll" Value="<%$Resources:Global, SelectAll %>" />
                                    </div>
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:ContactName %>" Visible="true" />
                                        <asp:TextBox ID="txtContactName" runat="server" CssClass="form-control form-control-sm" placeholder="<%$Resources:ContactName %>" TextMode="Search" autocomplete="off" ToolTip="<%$Resources:ContactName %>"></asp:TextBox>
                                    </div>
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:StartDate %>" Visible="true" />
                                        <div class="input-group date datepicker" id="startDateGroup">
                                            <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDateGroup" AutoPostBack="false" placeholder="<%$Resources:DateFormat_Placeholder %>" ToolTip="<%$Resources:StartDate %>" />
                                            <span class="input-group-addon cal" id="spnPickerStartDate" runat="server">
                                                <em class="fa fa-calendar p-2"></em>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:EndDate %>" Visible="true" />
                                        <div class="input-group date datepicker" id="endDateGroup">
                                            <asp:TextBox CssClass="form-control form-control-sm dateStyle w-auto h-auto" runat="server" ID="txtEndDateGroup" AutoPostBack="false" placeholder="<%$Resources:DateFormat_Placeholder %>" ToolTip="<%$Resources:EndDate %>" />
                                            <span class="input-group-addon cal" id="spnPickerEndDate" runat="server">
                                                <em class="fa fa-calendar p-2"></em>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:Status %>" Visible="true" ID="lblStatus" />
                                        <asp:DropDownList ID="ddlStatuses" runat="server" CssClass="form-control form-control-sm" ToolTip="<%$Resources:Status %>">
                                            <asp:ListItem Value="-1" Text="<%$Resources:All %>"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="<%$Resources:Active %>"></asp:ListItem>
                                            <asp:ListItem Value="0" Text="<%$Resources:Inactive %>"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="row mr-1">
                                    <div class="col-1 ml-6">
                                        <div class="spinner-border text-info" style="display: none; margin-left:500px;" id="grpupSearch-spinner" role="status">
                                            <span class="sr-only"></span>
                                        </div>
                                    </div>
                                    <div class="col-11 text-right">
                                        <button class="btn btn-info w-auto h-auto pull-right" id="authorizing" style="display: none" disabled>
                                            <span class="spinner-border spinner-border-sm"></span>
                                            Search
                                        </button>
                                        <asp:Button ID="btnSearchResult" Text="<%$Resources:Search %>" runat="server" OnClientClick="ShowLoadButton();" CssClass="btn btn-sm btn-info" Font-Size="Small" OnClick="btnSearchResult_Click" />
                                    </div>
                                </div>
                                <div class="row p-1">
                                    <div class="col GoLeft">
                                        <ucCGV:uc_CustomGridview ID="grid_GroupList" runat="server"
                                            OnPageIndexChanging="grid_GroupList_OnPageIndexChanging"
                                            OnCheckBoxClick="grid_GroupList_CheckBoxClick"
                                            OnRowDataBound="grid_GroupList_RowDataBound"
                                            ActionVisible="false" CheckBoxVisible="true"
                                            OnCheckedChanged="chkActive_CheckedChanged"
                                            OnSelectedIndexChanged="grid_GroupList_SelectedIndexChanged"                                            
                                            OnPositiveClicking="grid_GroupList_ViewClicking"
                                            OnlnkDownloadClick="grid_GroupList_lnkDownloadClick"                                            
                                            DownloadVisible="true"
                                            DownloadFileName="Groups.xls"
                                            NegativeActionVisible="false"
                                            PositiveActionVisible="true"
                                            EmptyDataText="<%$Resources:NoGroupsFound %>"
                                            PageSize="10"
                                            ActionPositiveText="<%$Resources:View %>"
                                            ShowFooter="false" />
                                    </div>
                                </div>
                                <div class="row justify-content-center">
                                    <div class="col-3 align-self-center">
                                        <asp:Label ID="lblErrorMessage" CssClass="error" runat="server"></asp:Label>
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
<script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
<!-- jQuery UI 1.11.4 -->
<script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
<script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
<script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
<script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
<script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>

<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        RenderMultiSelectDropDown();
        SetMultiselectDropdown();
        $("#<%=lstGroupTypeSearch.ClientID%>").multiselect('selectAll', false);
        $("#<%=lstGroupTypeSearch.ClientID%>").multiselect('updateButtonText');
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
            //endDate: "dateToday",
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
        var allSelectedText = $('#<%=hdnAllSelected.ClientID%>').val();
        var noneSelectedText = $('#<%=hdnNoneSelected.ClientID%>').val();
        var fewSelectedText = $('#<%=hdnFewSelected.ClientID%>').val();
        var selectAllText = $('#<%=hdnSelectAll.ClientID%>').val();
        $('#<%=lstGroupTypeSearch.ClientID%>').multiselect({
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
    function StopParent() {
    }

    function ShowLoadButton() {
        document.getElementById("authorizing").style.display = "block";
        document.getElementById("<%=btnSearchResult.ClientID%>").style.display = "none";
    }

    function ShowProgress() {
        var spinner = document.getElementById("grpupSearch-spinner");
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


    function SearchGroups(e)
    {
        if (e.keyCode == 13)
        {
            //On Enter press, groups will be searched based on Entered Group Name in the filter
            e.preventDefault();
            document.getElementById("<%=btnSearchResult.ClientID%>").focus();
            document.getElementById("<%=btnSearchResult.ClientID%>").click();
            return true;
        }
    }
</script>
