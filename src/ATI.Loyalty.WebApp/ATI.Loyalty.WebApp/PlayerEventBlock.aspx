<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="PlayerEventBlock.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.PlayerEventBlock" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<asp:Content ID="headContent" runat="server" ContentPlaceHolderID="head">

    <script type="text/javascript">
        function StopParent() {
            //parent.IdStopTimer.click();
        }

        function LaunchPatronName() {
            parent.IdPatronDetails.click();
        }

        function LaunchActicveEventSchedule(headerName) {
            parent.showModelPopup('Event Block', 'ViewPatronDetails.aspx?Child=0', '', '', '', '580px');
        }

        function eventBlockGrid_RowSelectionChanged(webDataGrid, evntArgs) {
            var grid = $find("eventBlockGrid");
            var eventId = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(6).get_value();
            var blockAllocationId = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(7).get_value();
            var btn = document.getElementById("btnView");
            if (eventId > 0) {
                btn.removeAttribute("disabled"); //enable button again
                document.getElementById("hdnEventID").value = eventId;
                document.getElementById("hdnBlocationlID").value = blockAllocationId;
                $("#btnView").removeClass('InactiveCommandButton');
                $("#btnView").addClass('CommandButton');
            }
            else {
                btn.setAttribute("disabled", "disabled");
                $("#btnView").addClass('InactiveCommandButton');
                $("#btnView").removeClass('CommandButton');
            }
        }

        function DisableViewButton() {
            var btn = document.getElementById("btnEventDetails");
            btn.setAttribute("disabled", "disabled");
            $("#btnEventDetails").addClass('InactiveCommandButton');
            $("#btnEventDetails").removeClass('CommandButton');
        }
        function ActiveViewButton() {
            var btn = document.getElementById("btnEventDetails");
            btn.removeAttribute("disabled");
            $("#btnEventDetails").removeClass('InactiveCommandButton');
            $("#btnEventDetails").addClass('CommandButton');
        }
    </script>
    <style type="text/css">
        .hideRow {
            visibility: hidden;
            display: none;
        }

        .ig-dialog .igdw_Control {
            background: #f4f4f4;
            border: 1px solid #e6e6e6;
        }

        .ig-dialog-box {
            background: #f4f4f4;
            border: 1px solid #e6e6e6;
            width: 600px !important;
            height: 900px !important;
        }

        .ig_Header {
            text-transform: capitalize !important;
            background-color: #001F5F !important;
        }

        .hideColumn {
            display: none;
        }

        .card {
            word-wrap: inherit;
        }

        .modal-dialog {
            max-width: 800px;
        }
    </style>

</asp:Content>
<asp:Content ID="mainContent" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <uc1:Message runat="server" ID="CommonPopup" OnCancel="CommonPopup_Cancel" Visible="false" />
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Events Block</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col col-md">
                            <asp:UpdatePanel runat="server" ID="SampleUpdatePanel">
                                <ContentTemplate>
                                    <div class="displayNone">
                                        <span>Patron Name :
                                    <asp:Label ID="lblPatronName" runat="server"></asp:Label></span>
                                        <span>Universal ID :
                                    <asp:Label ID="lblUniversalID" runat="server"></asp:Label></span>
                                    </div>

                                    <asp:Panel class="dbEventsEntireBox" ID="pnlView" runat="server">
                                        <div class="card">
                                            <div class="card-body">
                                                <div class="row form-group">
                                                    <div class="col-4 col-md-4">Events Blocks Assigned to Patron</div>
                                                    <div class="col col-md form-check">
                                                        <asp:CheckBox ID="chkInvited" runat="server" Text="Invited" Checked="True" AutoPostBack="true" OnCheckedChanged="ChkStatusChanged" />
                                                    </div>
                                                    <div class="col col-md form-check">
                                                        <asp:CheckBox ID="chkRsvp" runat="server" Text="RSVP" Checked="True" AutoPostBack="true" OnCheckedChanged="ChkStatusChanged" />
                                                    </div>
                                                    <div class="col col-md form-check">
                                                        <asp:CheckBox ID="chkAccepted" runat="server" Text="Accepted" Checked="True" AutoPostBack="true" OnCheckedChanged="ChkStatusChanged" />
                                                    </div>
                                                    <div class="col col-md form-check">
                                                        <asp:CheckBox ID="chkWaitlist" runat="server" Text="Waitlist" Checked="True" AutoPostBack="true" OnCheckedChanged="ChkStatusChanged" />
                                                    </div>
                                                    <div class="col col-md form-check">
                                                        <asp:CheckBox ID="chkPickedUp" runat="server" Text="Picked Up" Checked="True" AutoPostBack="true" OnCheckedChanged="ChkStatusChanged" />
                                                    </div>
                                                    <div class="col col-md form-check">
                                                        <asp:CheckBox ID="chkNoShow" runat="server" Text="No Show" Checked="True" AutoPostBack="true" OnCheckedChanged="ChkStatusChanged" />
                                                    </div>
                                                    <div class="col col-md form-check">
                                                        <asp:CheckBox ID="chkCancelled" runat="server" Text="Cancelled" Checked="True" AutoPostBack="true" OnCheckedChanged="ChkStatusChanged" />
                                                    </div>
                                                    <div class="col col-md form-check">
                                                        <asp:CheckBox ID="chkDeclined" runat="server" Text="Declined" Checked="True" AutoPostBack="true" OnCheckedChanged="ChkStatusChanged" />
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        <ig:WebDataGrid ID="eventBlockGrid" StyleSetName="Default" runat="server" Width="100%" OnPageIndexChanged="eventBlockGrid_OnPageIndexChanged"
                                                            Height="350px" InitialDataBindDepth="-1" DataKeyFields="BlockAllocationID" key="BlockAllocationID" AutoGenerateBands="False" EnableAjax="false"
                                                            AutoGenerateColumns="False" Border="0" CellPadding="0" EnableDataViewState="True" OnDataFiltering="eventBlockGrid_DataFiltering"
                                                            OnRowSelectionChanged="eventBlockGrid_RowSelectionChanged">
                                                            <Columns>
                                                                <ig:BoundDataField DataFieldName="EventName" Key="EventName" Width="20%">
                                                                    <Header Text="Event Name" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="EventBlockName" Key="EventBlockName" Width="20%">
                                                                    <Header Text="Event Block Name" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="Type" Key="Type" Width="12%">
                                                                    <Header Text="Type" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy}" Width="20%">
                                                                    <Header Text="Start Date" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="StartTime" Key="StartTime" Width="18%" DataFormatString="{0:t}">
                                                                    <Header Text="Start Time" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="Status" Key="Status" Width="12%">
                                                                    <Header Text="Status" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField CssClass="hiddencol" DataFieldName="EventID" Key="EventID" Width="0%">
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField CssClass="hiddencol" DataFieldName="BlockAllocationID" Key="BlockAllocationID" Width="0%">
                                                                </ig:BoundDataField>
                                                            </Columns>
                                                            <Behaviors>
                                                                <ig:Activation Enabled="true" />
                                                                <ig:Filtering EnableInheritance="True">
                                                                </ig:Filtering>
                                                                <ig:ColumnResizing Enabled="true">
                                                                </ig:ColumnResizing>
                                                                <ig:Paging PageSize="10">
                                                                </ig:Paging>
                                                                <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                                    <%-- <SelectionClientEvents RowSelectionChanged="eventBlockGrid_RowSelectionChanged" />--%>
                                                                    <AutoPostBackFlags RowSelectionChanged="True" />
                                                                </ig:Selection>
                                                            </Behaviors>
                                                            <EmptyRowsTemplate>
                                                                <span>No Data Found</span>
                                                            </EmptyRowsTemplate>
                                                        </ig:WebDataGrid>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Panel ID="pnlCommand" runat="server">
                                                    <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-sm btn-info" Text="Add" OnClick="btnAdd_Click" />
                                                    <asp:Button ID="btnView" runat="server" ClientIDMode="Static" Enabled="false" CssClass="InactiveCommandButton btn btn-sm btn-primary" Text="View" OnClientClick="LaunchPatronName();"
                                                        OnClick="btnView_Click" />
                                                    <asp:HiddenField runat="server" ID="hdnEventID" />
                                                    <asp:HiddenField runat="server" ID="hdnBlocationlID" />

                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlAdd" runat="server" Visible="false">
                                        <div class="card">
                                            <div class="card-body">
                                                <div class="row">
                                                    <div class="col col-md text-right">
                                                        <asp:LinkButton runat="server" ID="lnkRefresh" CssClass="btn btn-sm bg-info">
                                                        <i class="fas fa-sync-alt" ></i></asp:LinkButton>
                                                    </div>
                                                </div>

                                                <asp:Panel ID="pnlGrid" runat="server">
                                                    <div class="row form-group mt-1">
                                                        <div class=" col col-md">
                                                            <ig:WebHierarchicalDataGrid ID="grdActiveEventSchedules" BorderStyle="Solid" runat="server" Width="100%" Height="250px" EnableDataViewState="true" InitialDataBindDepth="-1" DataKeyFields="EventScheduleId" OnPageIndexChanged="grdActiveEventSchedules_OnPageIndexChanged" Key="EventScheduleId" AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" OnDataFiltering="grdActiveEventSchedules_DataFiltering"
                                                                CellPadding="0" StyleSetName="Default" EnableAjax="false" OnRowSelectionChanged="grdActiveEventSchedules_RowSelectionChanged" class="scroll-y">
                                                                <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto" SlideOpenDuration="300" />
                                                                <Columns>
                                                                    <ig:BoundDataField DataFieldName="Name" Key="Name" HtmlEncode="false">
                                                                        <Header Text="Name" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="StartDateTime" Key="StartDateTime" HtmlEncode="false"
                                                                        DataFormatString="{0:MM/dd/yyyy}">
                                                                        <Header Text="Start Date/Time" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="EndDateTime" Key="EndDateTime" HtmlEncode="false"
                                                                        DataFormatString="{0:MM/dd/yyyy}">
                                                                        <Header Text="End Date/Time" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="EventType" Key="EventType" HtmlEncode="false">
                                                                        <Header Text="Event Type" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="Property" Key="Property" HtmlEncode="false">
                                                                        <Header Text="Property" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="Code" Key="Code" HtmlEncode="false">
                                                                        <Header Text="Code" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="Status" Key="Status" HtmlEncode="false">
                                                                        <Header Text="Status" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField CssClass="hiddencol" DataFieldName="EventScheduleId" Key="EventScheduleId" Width="0%">
                                                                        <Header />
                                                                    </ig:BoundDataField>
                                                                </Columns>
                                                                <Bands>
                                                                    <ig:Band DataKeyFields="EventScheduleBlockID" Key="EventScheduleBlockID" DataMember="Transactions" AutoGenerateColumns="false">
                                                                        <Columns>
                                                                            <ig:BoundDataField Key="BlockName" DataFieldName="BlockName" Header-Text="Block Name"
                                                                                Width="25%">
                                                                                <Header Text="Block Name" CssClass="grid-header"></Header>
                                                                            </ig:BoundDataField>
                                                                            <ig:BoundDataField Key="BlockCode" DataFieldName="BlockCode" Hidden="false">
                                                                                <Header Text="Block Code" CssClass="grid-header" />
                                                                            </ig:BoundDataField>
                                                                            <ig:BoundDataField Key="MaxAllowedPerPlayer" DataFieldName="MaxAllowedPerPlayer" Hidden="false">
                                                                                <Header Text="Max # Allowed" CssClass="grid-header" />
                                                                            </ig:BoundDataField>
                                                                        </Columns>
                                                                    </ig:Band>
                                                                </Bands>
                                                                <Behaviors>
                                                                    <ig:Filtering EnableInheritance="True">
                                                                    </ig:Filtering>
                                                                    <ig:Paging EnableInheritance="True" PageSize="10">
                                                                    </ig:Paging>
                                                                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                                        <AutoPostBackFlags RowSelectionChanged="True" />
                                                                    </ig:Selection>
                                                                </Behaviors>
                                                                <EmptyRowsTemplate>
                                                                    <span>No Data Found</span>
                                                                </EmptyRowsTemplate>
                                                            </ig:WebHierarchicalDataGrid>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" CssClass="CommandButton btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnEventDetails" runat="server" CssClass="CommandButton btn btn-sm btn-info" Text="Event Details" OnClick="btnEventDetails_Click" />
                                                <asp:HiddenField runat="server" ID="hdnScheduleID" />
                                            </div>
                                        </div>
                                    </asp:Panel>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>



    <div class="ig-dialog">
        <ig:WebDialogWindow ID="wdwPopupWarning" Class="openpopheight" runat="server" Modal="True" Width="90%" WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <asp:Panel ID="pnlPopupMessage" runat="server" CssClass="grid">
                        <div align="center">
                            <br />
                            <br />
                            <br />
                            <asp:Label ID="lblPopupMessage" runat="server"></asp:Label>
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <asp:Button ID="btnPopupClose" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnPopupClose_OnClick" Text="OK" />
                        </div>
                    </asp:Panel>
                </Template>
            </ContentPane>
            <Header CaptionText="WARNING!">
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>

</asp:Content>
