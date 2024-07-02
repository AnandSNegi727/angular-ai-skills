<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EVTEventScheduleSummary.aspx.cs" MasterPageFile="~/ATI.Loyalty.WebApp.Master" Inherits="ATI.Loyalty.WebApp.Event_Management.EVTEventScheduleSummary" %>

<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="~/Event Management/ucViewEventSchedule.ascx" TagPrefix="uc1" TagName="ucViewEventSchedule" %>
<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>
<%@ Register Src="~/Event Management/ucEventBlock.ascx" TagPrefix="uc1" TagName="ucEventBlock" %>

<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="DashBoardContent" ContentPlaceHolderID="head" runat="server">
       <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <style type="text/css">
        #divEventScheduleSearch .modal-dialog {
            max-width: 800px;
        }

        #divEventBlockPopup .modal-dialog {
            max-width: 800px;
        }

        #divAddChangeModalPopup .modal-dialog {
            max-width: 800px;
        }

    </style>
    <script type="text/javascript" language="javascript">

        function EventSchedulePopUp(title) {
            $("#divEventScheduleSearch .modal-title").html(title);
            $("#divEventScheduleSearch").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        function LaunchEventManagePopUp(title) {
            $("#divEventBlockPopup .modal-title").html(title);
            $("#divEventBlockPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function AddChangePopup(title) {
            $("#divAddChangeModalPopup .modal-title").html(title);
            $("#divAddChangeModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" ClientIDMode="Static">

     <!-- Grid Section Starts -->
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Press CTRL + E to Pick Tickets</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-1">
                            <div class="form-check">
                                <asp:CheckBox ID="chkNew" runat="server" Text="New" AutoPostBack="true" Checked="true" OnCheckedChanged="chkNew_CheckedChanged" />
                            </div>
                            <div class="form-check">
                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" AutoPostBack="true" Checked="true" OnCheckedChanged="chkNew_CheckedChanged" />
                            </div>
                            <div class="form-check">
                                <asp:CheckBox ID="chkInactive" runat="server" Text="Inactive" AutoPostBack="true" OnCheckedChanged="chkNew_CheckedChanged" />
                            </div>
                            <div class="form-check">
                                <asp:CheckBox ID="chkExpired" runat="server" Text="Expired" AutoPostBack="true" OnCheckedChanged="chkNew_CheckedChanged" />
                            </div>
                        </div>

                        <div class="col-11">
                            <div class="card">
                                <div class="card-header">
                                    <div>
                                        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row">
                                        <div class="form-group col-12 col-md-12">
                                            <ig:WebDataGrid ID="ScheduleSummaryGrid" runat="server" Width="100%" Height="500px"
                                                border="0" ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                                DataKeyFields="EventScheduleID" key="EventScheduleID" autogeneratebands="False"
                                                EnableAjax="false" OnRowSelectionChanged="ScheduleSummaryGrid_RowSelectionChanged"
                                                AutoGenerateColumns="False" ViewStateMode="Enabled" EnableDataViewState="True">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="EventScheduleID" Key="EventScheduleID" Hidden="true">
                                                        <Header Text="ID"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="EventName" Key="Name">
                                                        <Header Text="Name"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="ScheduleStartTime" Key="StartDateTime" Width="120px"
                                                        DataFormatString="{0:MM/dd/yyyy h:mm tt}">
                                                        <Header Text="Start Date / Time"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="ScheduleEndTime" Key="EndDateTime" Width="120px"
                                                        DataFormatString="{0:MM/dd/yyyy h:mm tt}">
                                                        <Header Text="End Date / Time"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="EventType" Key="EventType">
                                                        <Header Text="Event Type"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="PropertyName" Key="Property">
                                                        <Header Text="Property"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="EventTypeCode" Key="Code">
                                                        <Header Text="Code"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="Status" Key="Status">
                                                        <Header Text="Status"></Header>
                                                    </ig:BoundDataField>
                                                </Columns>
                                                <Behaviors>
                                                    <ig:Sorting>
                                                    </ig:Sorting>
                                                    <ig:Activation Enabled="true" />
                                                    <ig:Filtering EnableInheritance="True">
                                                    </ig:Filtering>
                                                    <ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" PageSize="15" EnableInheritance="true"
                                                        FirstPageText="First" LastPageText="Last">
                                                    </ig:Paging>
                                                    <ig:ColumnResizing Enabled="true">
                                                    </ig:ColumnResizing>
                                                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                        <AutoPostBackFlags RowSelectionChanged="true" />
                                                    </ig:Selection>
                                                </Behaviors>
                                                <EmptyRowsTemplate>
                                                    <span>No Data Found</span>
                                                </EmptyRowsTemplate>
                                            </ig:WebDataGrid>

                                            <div id="divEventScheduleSearch" class="modal fade">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header bg-info">
                                                            <h4 class="modal-title">Event Schedule Search</h4>
                                                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                                <span aria-hidden="true">&times;</span>
                                                            </button>
                                                        </div>
                                                        <asp:UpdatePanel ID="pnlCampaignClear" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="row">
                                                                    <div class="col-12 col-md-12 col-sm-12">
                                                                        <div class="card">
                                                                            <div class="card-body">
                                                                                <div class="row">
                                                                                    <div class="form-group col-4 col-md-4">
                                                                                        <asp:Label ID="lblMasterEventName" runat="server" Text="Master Event Name"></asp:Label>
                                                                                        <asp:TextBox ID="txtMasterEventName" CssClass="form-control form-control-sm" TextMode="SingleLine" MaxLength="80" runat="server"></asp:TextBox>
                                                                                    </div>
                                                                                    <div class="form-group col-4 col-md-4">
                                                                                        <asp:Label ID="lblMasterEventCode" runat="server" Text="Master Event Code"></asp:Label>
                                                                                        <asp:TextBox ID="txtMasterEventCode" CssClass="form-control form-control-sm" MaxLength="20" TextMode="SingleLine" runat="server"></asp:TextBox>
                                                                                    </div>
                                                                                    <div class="form-group col-4 col-md-4">
                                                                                        <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                                                                                        <asp:DropDownList ID="ddlStatus" CssClass="form-control form-control-sm" runat="server">
                                                                                        </asp:DropDownList>
                                                                                    </div>
                                                                                </div>

                                                                                <div class="row">
                                                                                    <div class="form-group col-4 col-md-4">
                                                                                        <asp:Label ID="lblEventName" runat="server" Text="Event Name"></asp:Label>
                                                                                        <asp:TextBox ID="txtEventName" CssClass="form-control form-control-sm" TextMode="SingleLine" runat="server"></asp:TextBox>
                                                                                    </div>
                                                                                    <div class="form-group col-4 col-md-4">
                                                                                        <asp:Label ID="lblEventCode" runat="server" Text="Event Code"></asp:Label>
                                                                                        <asp:TextBox ID="txtEventCode" CssClass="form-control form-control-sm" MaxLength="15" TextMode="SingleLine" runat="server"></asp:TextBox>
                                                                                    </div>
                                                                                    <div class="form-group col-2 col-md-2">
                                                                                        <span>Start Date</span>
                                                                                        <div class="input-group date datePicker" id="offerStartDate" data-target-input="nearest">
                                                                                            <asp:TextBox ID="txtOfferStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input"
                                                                                                MaxLength="10" AutoPostBack="false" data-target="#offerStartDate" />
                                                                                            <div class="input-group-append" data-target="#offerStartDate" data-toggle="datetimepicker">
                                                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                    <div class="form-group col-2 col-md-2">
                                                                                        <span>End Date</span>
                                                                                        <div class="input-group date datePicker" id="offerEndDate" data-target-input="nearest">
                                                                                            <asp:TextBox ID="txtOfferEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input"
                                                                                                MaxLength="10" AutoPostBack="false" data-target="#offerEndDate" onblur="javascript:SetEndTime(this.value)" />
                                                                                            <div class="input-group-append" data-target="#offerEndDate" data-toggle="datetimepicker">
                                                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>

                                                                                <div class="row">
                                                                                    <div class="form-group col-4 col-md-4">
                                                                                        <asp:Label ID="lblHostName" runat="server" Text="Host Name"></asp:Label>
                                                                                        <asp:TextBox ID="txtHostName" CssClass="form-control form-control-sm" TextMode="SingleLine" MaxLength="50" runat="server"></asp:TextBox>
                                                                                    </div>
                                                                                    <div class="form-group col-4 col-md-4">
                                                                                        <asp:Label ID="lbEventType" runat="server" Text="Event Type"></asp:Label>
                                                                                        <asp:DropDownList ID="ddlEventType" CssClass="form-control form-control-sm" runat="server">
                                                                                        </asp:DropDownList>
                                                                                    </div>
                                                                                    <div class="form-group col-4 col-md-4">
                                                                                        <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                                                                                        <asp:DropDownList ID="ddlProperty" CssClass="form-control form-control-sm" runat="server">
                                                                                        </asp:DropDownList>
                                                                                    </div>
                                                                                </div>

                                                                                <div class="row">
                                                                                    <div class="form-group col-12 col-md-12">
                                                                                        <ig:WebDataGrid ID="grdEventSchedule" runat="server" Width="99%" Height="250px" border="0"
                                                                                            ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                                                                            EnableAjax="false" OnRowSelectionChanged="grdEventSchedule_RowSelectionChanged"
                                                                                            OnDataFiltering="grdEventSchedule_OnDataFilter" autogeneratebands="False" AutoGenerateColumns="False"
                                                                                            ViewStateMode="Enabled" DataKeyFields="EventScheduleID" key="EventScheduleID"
                                                                                            EnableDataViewState="True" OnPageIndexChanged="ScheduleSummaryGrid_OnPageIndexChanged" OnColumnSorted="Sorting_ColumnSorted">
                                                                                            <Columns>
                                                                                                <ig:BoundDataField DataFieldName="EventScheduleID" Key="EventScheduleID" Hidden="true">
                                                                                                    <Header Text="ID"></Header>
                                                                                                </ig:BoundDataField>
                                                                                                <ig:BoundDataField DataFieldName="EventName" Key="EventName">
                                                                                                    <Header Text="Event Name"></Header>
                                                                                                </ig:BoundDataField>
                                                                                                <ig:BoundDataField DataFieldName="EventTypeCode" Key="EventTypeCode">
                                                                                                    <Header Text="Code"></Header>
                                                                                                </ig:BoundDataField>
                                                                                                <ig:BoundDataField DataFieldName="ScheduleStartTime" Key="ScheduleStartTime" DataFormatString="{0:MM/dd/yyyy h:mm tt}">
                                                                                                    <Header Text="Start Date"></Header>
                                                                                                </ig:BoundDataField>
                                                                                                <ig:BoundDataField DataFieldName="ScheduleEndTime" Key="ScheduleEndTime" DataFormatString="{0:MM/dd/yyyy h:mm tt}">
                                                                                                    <Header Text="End Date"></Header>
                                                                                                </ig:BoundDataField>
                                                                                                <ig:BoundDataField DataFieldName="EventType" Key="EventType">
                                                                                                    <Header Text="Event Type"></Header>
                                                                                                </ig:BoundDataField>
                                                                                                <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName">
                                                                                                    <Header Text="Property"></Header>
                                                                                                </ig:BoundDataField>
                                                                                                <ig:BoundDataField DataFieldName="HostName" Key="HostName">
                                                                                                    <Header Text="Host Name"></Header>
                                                                                                </ig:BoundDataField>
                                                                                                <ig:BoundDataField DataFieldName="ScheduleStatus" Key="ScheduleStatus">
                                                                                                    <Header Text="Status"></Header>
                                                                                                </ig:BoundDataField>
                                                                                            </Columns>
                                                                                            <Behaviors>
                                                                                                <ig:Sorting>
                                                                                                </ig:Sorting>
                                                                                                <ig:Activation Enabled="true" />
                                                                                                <ig:Filtering EnableInheritance="True">
                                                                                                </ig:Filtering>
                                                                                                <ig:Paging PageSize="10" EnableInheritance="true">
                                                                                                </ig:Paging>
                                                                                                <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                                                                    <AutoPostBackFlags RowSelectionChanged="true" />
                                                                                                </ig:Selection>
                                                                                                <ig:ColumnResizing Enabled="true">
                                                                                                </ig:ColumnResizing>
                                                                                            </Behaviors>
                                                                                            <EmptyRowsTemplate>
                                                                                                <span>No Data Found</span>
                                                                                            </EmptyRowsTemplate>
                                                                                        </ig:WebDataGrid>
                                                                                    </div>
                                                                                </div>

                                                                                <div class="row">
                                                                                    <div class="form-group col-12 col-md-12 text-center">
                                                                                        <asp:Label ID="lblerror" runat="server" ForeColor="Red"></asp:Label>
                                                                                    </div>
                                                                                </div>
                                                                            </div>

                                                                            <div class="card-footer text-right">
                                                                                <asp:Button ID="btnClear" OnClick="btnClear_Click" runat="server" Text="Clear" CssClass="btn btn-sm btn-warning " />
                                                                                <asp:Button ID="btnEventScheduleSearch" runat="server" Visible="true" Text="Search"
                                                                                    CssClass="btn btn-sm btn-success" OnClick="btnEventScheduleSearch_Click" />
                                                                                <asp:Button ID="btnScheduleSearchCancel" runat="server" OnClick="btnScheduleSearchCancel_Click"
                                                                                    Text="Cancel" CssClass="btn btn-sm btn-secondary " />
                                                                                <asp:Button ID="btnScheduleView" Visible="false" runat="server" OnClick="btnScheduleView_Click"
                                                                                    Text="View" CssClass="btn btn-sm btn-info" />
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                            <Triggers>
                                                                <asp:AsyncPostBackTrigger ControlID="btnClear" />
                                                            </Triggers>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>

                                            <div id="divEventBlockPopup" class="modal fade">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header bg-info">
                                                            <h4 class="modal-title">Event Block - New</h4>
                                                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                                <span aria-hidden="true">&times;</span>
                                                            </button>
                                                        </div>
                                                        <asp:UpdatePanel runat="server" ID="pnlManageCompRedeemModalPopup" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="modal-body">
                                                                    <div class="row">
                                                                        <uc1:ucEventBlock runat="server" ID="ucEventBlock" />
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>

                                            <div id="divAddChangeModalPopup" class="modal fade">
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
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>
								 </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnViewSearchSchedule" runat="server" Text="View" CssClass="btn btn-sm btn-success" Visible="false" OnClick="btnViewSearchSchedule_Click" />
                                    <asp:Button ID="btnSearchScheduleSummary" runat="server" Text="Search" CssClass="btn btn-sm btn-primary" OnClick="btnSearchScheduleSummary_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Grid Section Ends -->   
    <script type="text/javascript">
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
    </script>

    <script type="text/javascript">

        function Offer_set_str_date1(sender, args) {

            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtOfferStartDate.ClientID %>").focus();

            document.getElementById("<%=txtOfferStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
            CheckDateOffer();
        }

        function Offer_set_str_date2(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtOfferEndDate.ClientID %>").focus();

            document.getElementById("<%=txtOfferEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
            CheckDateOffer();
        }

        function CheckDateOffer() {
            var objFromDate = document.getElementById("<%=txtOfferStartDate.ClientID %>").value;
            var objToDate = document.getElementById("<%=txtOfferEndDate.ClientID %>").value;

            if (objFromDate.trim() != "" && objToDate.trim() != "") {

                var date1 = new Date(objFromDate);
                var date2 = new Date(objToDate);

                if (date1 > date2) {
                    alert("Start date should be less than End Date");
                    document.getElementById("<%=txtOfferEndDate.ClientID%>").value = "";
                    return false;
                }
            }
        }
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
