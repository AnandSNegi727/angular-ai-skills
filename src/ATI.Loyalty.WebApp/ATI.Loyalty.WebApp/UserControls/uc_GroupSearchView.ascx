<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_GroupSearchView.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_GroupSearchView" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>

<link href="../CSS/bootstrap-datepicker.css" rel="stylesheet" />
<link href="../CSS/bootstrap-multiselect.css" rel="stylesheet" />
<link href="../CSS/font-awesome.min.css" rel="stylesheet" />
<link href="../Themes/google-font.css" rel="stylesheet" />
<link href="../Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
<link href="../Themes/dist/css/adminlte.min.css" rel="stylesheet" />
<link href="../Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
<link href="../Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
<link href="../Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
<link href="../Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
<link href="../Themes/custom.css" rel="stylesheet" />
<!-- jQuery -->
<script type="text/javascript" src="../Themes/plugins/jquery/jquery.min.js"></script>
<!-- jQuery UI 1.11.4 -->
<script type="text/javascript" src="../Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
<script src="../JS/bootstrap-datepicker.js" type="text/javascript"></script>
<script src="../JS/Bootstrap/Popper.js" type="text/javascript"></script>
<script src="../JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
<script src="../JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        RenderMultiSelectDropDown();
        $("#<%=lstGroupTypeSearch.ClientID%>").multiselect('selectAll', false);
        $("#<%=lstGroupTypeSearch.ClientID%>").multiselect('updateButtonText');
        $("#<%=lstStatuses.ClientID%>").multiselect('selectAll', false);
        $("#<%=lstStatuses.ClientID%>").multiselect('updateButtonText');
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDown();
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
            endDate: "dateToday",
            todayHighlight: false,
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


    function RenderMultiSelectDropDown() {
        $('#<%=lstGroupTypeSearch.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            selectAllNumber: false,
            nonSelectedText: '<%=Localize("NoneSelectedGroupTypes") %>',
            nSelectedText: '<%= Globalize("Selected") %>',
            allSelectedText: '<%= Localize("AllGroupTypesSelected") %>',
            selectAllText: '<%= Globalize("SelectAll") %>'
        }),
            $('#<%=lstGroupTypeSearch.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                nonSelectedText: '<%=Localize("NoneSelectedGroupTypes") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllGroupTypesSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });

        $('#<%=lstStatuses.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            selectAllNumber: false,
            nonSelectedText: '<%=Localize("NoneSelectedStatuses") %>',
            nSelectedText: '<%= Globalize("Selected") %>',
            allSelectedText: '<%= Localize("AllStatusesSelected") %>',
            selectAllText: '<%= Globalize("SelectAll") %>'
        }),
            $('#<%=lstStatuses.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                nonSelectedText: '<%=Localize("NoneSelectedStatuses") %>',
                    nSelectedText: '<%= Globalize("Selected") %>',
                    allSelectedText: '<%= Localize("AllStatusesSelected") %>',
                    selectAllText: '<%= Globalize("SelectAll") %>'
                });
    }
    function StopParent() {
    }


    function ShowProgress() {
        var spinnergroupMgmt = document.getElementById("spinner-groupMgmt");
        if (spinnergroupMgmt != null) {
            spinnergroupMgmt.style.display = "block";
        }

        var spinner = document.getElementById("spinner-unassignedgroupMgmt");
        if (spinner != null) {
            spinner.style.display = "block";
        }
    }
</script>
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
        <%--<div class="card card-outline card-info">--%>
        <asp:UpdatePanel ID="pnlUpdteGroupMgmtLst" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlGroupMgmt" runat="server">
                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-9 col-md-9">
                                <div class="card">
                                    <div class="card-body">
                                        <asp:Panel ID="pnlGroupSearch" Width="100%" runat="server">

                                            <div class="row align-items-center p-1">
                                                <div class="col-md-2">
                                                    <asp:Label runat="server" Text="Group Name" Visible="true" />
                                                    <asp:TextBox ID="txtGroupName" runat="server" CssClass="form-control form-control-sm" placeholder="Group Name" ToolTip="Group Name" TextMode="Search" autocomplete="off"></asp:TextBox>
                                                </div>
                                                <div class="col-2 col-md-2 col-sm-2 text-left">
                                                    <asp:Label runat="server" Text="Group Type" Visible="true" />
                                                    <asp:ListBox ID="lstGroupTypeSearch" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" ToolTip="Group Type" />
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label runat="server" Text="Contact Name" Visible="true" />
                                                    <asp:TextBox ID="txtContactName" runat="server" CssClass="form-control form-control-sm" placeholder="Contact Name" TextMode="Search" autocomplete="off" ToolTip="Contact Name"></asp:TextBox>
                                                </div>

                                                <div class="col-2">
                                                    <asp:Label runat="server" Text="Start Date" Visible="true" />
                                                    <div class="input-group date datepicker" id="startDate">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDate" placeholder="Start Date" OnTextChanged="txtStartDate_OnTextChanged" ToolTip="Start Date"></asp:TextBox>
                                                        <span class="input-group-addon cal">
                                                            <em class="fa fa-calendar p-2"></em>
                                                        </span>
                                                    </div>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label runat="server" Text="End Date" Visible="true" />
                                                    <div class="input-group date datepicker" id="endDate">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle w-auto h-auto" runat="server" ID="txtEndDate" AutoPostBack="false" placeholder="End Date" ToolTip="End Date"></asp:TextBox>
                                                        <span class="input-group-addon cal">
                                                            <em class="fa fa-calendar p-2"></em>
                                                        </span>
                                                    </div>
                                                </div>
                                                <div class="col-2">
                                                    <asp:Label runat="server" Text="Status" Visible="true" />
                                                    <asp:ListBox ID="lstStatuses" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" ToolTip="Group Status" />
                                                </div>
                                            </div>
                                            <div class="col-1 align-self-center">
                                                <div class="spinner-border text-info" style="display: none;" id="spinner-groupMgmt" role="status">
                                                    <span class="sr-only">Loading...</span>
                                                </div>
                                            </div>
                                            <div class="col-1 col-md-1 offset-md-1" style="margin-top: 10PX; position: relative; text-align:right;">
                                                <asp:Button ID="btnSearchResult" Text="Search" runat="server" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" Font-Size="Small" OnClick="btnSearchResult_Click" />
                                            </div>

                                            <div class="row p-1 m-3">
                                                <div class="col GoLeft">
                                                    <uc1:uc_CustomGridview ID="grid_GroupList" runat="server"
                                                        OnPageIndexChanging="grid_GroupList_OnPageIndexChanging"
                                                        OnCheckBoxClick="grid_GroupList_CheckBoxClick"
                                                        OnRowDataBound="grid_GroupList_RowDataBound" ActionVisible="false" CheckBoxVisible="true"
                                                        OnCheckedChanged="chkActive_CheckedChanged"
                                                        OnSelectedIndexChanged="grid_GroupList_SelectedIndexChanged" DownloadVisible="false" NegativeActionVisible="false" PositiveActionVisible="false" PageSize="10" />
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <%--<asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>--%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <%--</div>--%>
    </div>
</div>
