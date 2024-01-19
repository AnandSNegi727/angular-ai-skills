<%@ Page Language="C#" Title="Group Management" Async="true" UICulture="auto" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" Culture="auto" CodeBehind="GroupManagement.aspx.cs" Inherits="ATI.Loyalty.WebApp.GroupManagement" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/uc_MasterOptions.ascx" TagName="uc_MasterOptions" TagPrefix="uc2" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="igE" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="igL" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="igLs" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="igG" %>

<asp:Content ID="GroupManagementHeader" runat="server" ContentPlaceHolderID="head">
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
    <link href="Themes/custom.css" rel="stylesheet" />
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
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


</asp:Content>

<asp:Content ID="GroupManagementBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">
                        <asp:Literal runat="server" Text="<%$Resources:GROUP_MANAGEMENT_TITLE%>" /></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="pnlUpdteGroupMgmtLst" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlGroupMgmt" runat="server" Width="100%">
                            <div class="card">
                                <div class="card-header" style="margin-top: 0">
                                    <div class="row form-group">
                                        <div class="col-10 col-md-10">
                                            <ul class="nav nav-pills ml-auto p-2">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnGroups" runat="server" OnClick="groupsTab_OnClick"
                                                        CssClass="nav-link active" Text="<%$Resources:Groups %>" ToolTip="<%$Resources:Groups %>" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnMasterOptions" runat="server" OnClick="masterOptionTab_OnClick" CssClass="nav-link" Text="<%$Resources:MasterOptions %>" ToolTip="<%$Resources:MasterOptions %>" />
                                                </li>
                                            </ul>
                                        </div>
                                        <div class="col-1 col-md-1 offset-md-1" style="margin-top: 10PX; position: relative; text-align: right;">
                                            <asp:LinkButton ID="btnAddGroup" OnClick="btnAddGroup_Click" runat="server" Visible="false" CssClass="btn bg-info" ToolTip="<%$Resources:AddGroup %>">
                                                        <i class="fa fa-plus"></i>     
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <asp:Panel ID="pnlGroupSearch" Width="100%" runat="server">
                                        <uc1:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" />
                                        <div class="row form-group">
                                            <div class="col-11 col-md-11 offset-md-1" style="margin-top: 10PX; position: relative; text-align: right;">
                                                <asp:Button ID="btnCopyGroups" OnClick="btnCopyGroups_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:CopyGroups %>" ToolTip="<%$Resources:CopyGroups %>" />
                                            </div>
                                            <div class="col-11 col-md-11" style="margin-top: 10px; position: relative;">
                                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <div class="row form-group">
                                    <asp:Panel ID="pnlMasterOptions" Width="100%" runat="server" Visible="false">
                                        <uc2:uc_MasterOptions runat="server" ID="uc_MasterOption" />
                                    </asp:Panel>
                                </div>
                            </div>
                          </div>
                        </asp:Panel>
                        <uc:Message runat="server" ID="CommonPopup" OnCancel="CancelGroupManagement" Visible="false" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--Unsaved changes pop-up--%>
    <div id="ViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title"><%= Localize("MANAGE_GROUPS") %></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span><%=Localize("CONTINUE_TEXT") %></span>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="<%$Resources:CANCEL%>" CssClass="btn btn-sm btn-secondary" OnClick="btnDialogCancel_Click" OnClientClick="return HideWarningModal();" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="<%$Resources:OK%>" CssClass="btn btn-sm btn-info" OnClick="btnDialogOK_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--Unsaved changes pop-up--%>
    <div class="bootstrap-iso">
        <div class="container-fluid">
            <div id="CopyGroupPopup" class="modal fade">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upCopyGroupPopupPopUp" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Panel ID="pnlCopyGroupPopup" runat="server" CssClass="pnlCopyGroupPopup">

                                        <div class="row p-1">
                                            <div class="col-md-5 col-sm-5 text-left">
                                                <asp:Label ID="NumberofCopylbl" runat="server" Text="Number of Copies(per group)"></asp:Label>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:TextBox ID="NumberOfCopytxt" oncopy="return false" onpaste="return false" oncut="return false" onkeypress="return isNumberKey(event)" MaxLength="3" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2 col-sm-3 text-right">
                                                <asp:Button ID="Cancel" Text="Cancel" runat="server" OnClick="Cancel_Click" CssClass="btn btn-sm btn-secondary" Width="75px" />
                                            </div>
                                            <div class="col-md-2 col-sm-3 text-left">
                                                <asp:Button ID="Add" OnClick="Add_Click" CssClass="btn btn-sm btn-info" Width="80px" Text="Configure" runat="server"></asp:Button>
                                            </div>
                                        </div>
                                        <div class="row p-1">
                                            <asp:Label ID="lblCopyNumberErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bootstrap-iso">
        <div class="container-fluid">
            <div id="CopyPopupEdit" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content" style="width: 1000px;">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Panel ID="pnlCopyPopupEdit" runat="server" CssClass="pnlEUniversalLimits mt-2">
                                        <div class="row form-group" runat="server" style="max-height: 500px; overflow: auto;">
                                            <div class="col-12 col-md-12">
                                                <asp:Repeater ID="rptConfigureBenefits" runat="server" OnItemCommand="rptConfigureBenefits_ItemCommand">
                                                    <ItemTemplate>
                                                        <div class="row pt-3 align-items-center">
                                                            <div class="col-0 col-md-0">
                                                                <asp:Label ID="lblCopyGroupId" CssClass="form-control form-control-sm" runat="server" Visible="false" Text='<%# Eval("CopyGroupID") %>'></asp:Label>
                                                            </div>
                                                            <div class="col-0 col-md-0">
                                                                <asp:Label ID="lblGroupMasterId" CssClass="form-control form-control-sm" runat="server" Visible="false" Text='<%# Eval("GroupMasterID") %>'></asp:Label>
                                                            </div>
                                                            <div class="col-2 col-md-2 col-sm-2 text-center">
                                                                <asp:Label runat="server" Text="Group Name" Visible="true" />
                                                            </div>

                                                            <div class="col-2 col-md-2 col-sm-2 text-center">
                                                                <asp:TextBox ID="txtCopiedGroupName" MaxLength="100" CssClass="form-control form-control-sm" runat="server" Text='<%# Eval("GroupName") %>' ToolTip='<%# Eval("GroupName") %>'></asp:TextBox>
                                                            </div>

                                                            <div class="col-1 col-md-1 col-sm-1 text-center">
                                                                <asp:Label runat="server" Text="Start Date" Visible="true" />
                                                            </div>

                                                            <div class="col-2 col-md-2 col-sm-2 text-center">
                                                                <div class="input-group date datepicker" id="startDate" style="width: 125px;">
                                                                    <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDate" Text='<%# DataBinder.Eval(Container.DataItem, "StartDate").ToString() != DateTime.MinValue.ToString() ?  FormatDate(Eval("StartDate")) : "" %>' AutoPostBack="false" placeholder="MM/DD/YYYY" ToolTip="StartDate" />
                                                                    <span class="input-group-addon cal">
                                                                        <em class="fa fa-calendar p-2"></em>
                                                                    </span>
                                                                </div>
                                                            </div>

                                                            <div class="col-1 col-md-1 col-sm-1 text-center">
                                                                <asp:Label runat="server" Text="End Date" Visible="true" />
                                                            </div>

                                                            <div class="col-2 col-md-2 col-sm-2 text-center">
                                                                <div class="input-group date datepicker" id="endDate" style="width: 125px;">
                                                                    <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtEndDate" Text='<%# DataBinder.Eval(Container.DataItem, "EndDate").ToString() != DateTime.MinValue.ToString() ?  FormatDate(Eval("EndDate")) : "" %>' AutoPostBack="false" placeholder="MM/DD/YYYY" ToolTip="EndDate" />
                                                                    <span class="input-group-addon cal">
                                                                        <em class="fa fa-calendar p-2"></em>
                                                                    </span>
                                                                </div>
                                                            </div>

                                                            <div class="col-1 col-md-1 col-sm-1 text-center">
                                                                <asp:LinkButton ID="lnkDeleteCopy" runat="server" CssClass="btn btn-tool bg-danger" OnCommand="lnkDeleteCopy_Command" CommandName="Delete" CommandArgument='<%#Eval("CopyGroupID") %>' ToolTip="Delete">
                                                                    <i class="fa fa-trash"></i>     
                                                                </asp:LinkButton>
                                                            </div>

                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-9 col-md-9">
                                                <asp:Label runat="server" ID="lblInfo" ToolTip=
                                                    "Start Date and End Date can not be empty.
Start Date can not be greater than end date.
Group Name can not be empty and must be unique."
                                                    CssClass="BlackIcon"><i class="fas fa-info-circle" ></i></asp:Label>
                                            </div>
                                            <div class="col-1 col-md-1">
                                                <asp:Button ID="btnCancelCopyGroup" runat="server" Text="Cancel" Width="75px" CssClass="btn btn-sm btn-secondary" Font-Size="Small" OnClick="btnCancelCopyGroup_Click" />
                                            </div>
                                            <div class="col-1 col-md-1">
                                                <asp:Button ID="btnCopyRepeaterGroups" runat="server" Text="Save" Width="75px" CssClass="btn btn-sm btn-info" Font-Size="Small" OnClick="btnCopyRepeaterGroups_Click" />
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-12 col-md-12">
                                                <asp:Label ID="lblMessageCopyRepeater" ForeColor="Red" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <script src="JS/utility.js" type="text/javascript"></script>
    <script type="text/javascript">

        $(document).ready(function () {
            RenderDatePicker();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                RenderDatePicker();
            }
        });



        function ShowGroupCopyModal(title) {
            $("#CopyGroupPopup .modal-title").html(title);
            $("#CopyGroupPopup").modal({ backdrop: 'static', keyboard: false });
        }
        function HideGroupCopyModal() {
            $('#CopyGroupPopup').modal('hide');

        }

        function ShowCopyPopupEdit(title) {
            $("#CopyPopupEdit .modal-title").html(title);
            $("#CopyPopupEdit").modal({ backdrop: 'static', keyboard: false });
        }
        function HideModal() {
            $('#CopyPopupEdit').modal('hide');

        }

        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function RenderDatePicker() {
            $('[id*=txtStartDate]').datepicker({
                format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                    //endDate: "dateToday",
                    todayHighlight: true,
                    autoclose: true,
                }).on('clearDate', function (selected) {
                    $(this).data('stickyStartDate', 'clear');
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

                $('[id*=txtEndDate]').datepicker({
                    format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                    //endDate: "dateToday",
                    todayHighlight: true,
                    autoclose: true
                }).on('clearDate', function (selected) {
                    $(this).data('stickyEndDate', 'clear');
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

        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
            $('.modal-backdrop').hide();
        };

        function StopParent() {
       }

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function SearchMechanism() {
            var selectionEl = document.getElementById('<%= uc_MasterOption.LstData.ClientID %>');
            var tb = document.getElementById('<%= uc_MasterOption.TxtFilter.ClientID %>');

            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                $(this).attr('title', text);
                text = text.toLowerCase();
                var matchedData = text.indexOf(str) >= 0 ? text : null;
                return matchedData;
            });
            $el.empty().append(newOptions);
        };

    </script>
</asp:Content>
