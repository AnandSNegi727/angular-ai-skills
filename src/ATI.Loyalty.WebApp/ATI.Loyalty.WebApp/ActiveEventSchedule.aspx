<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ActiveEventSchedule.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ActiveEventSchedule" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%--<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>--%>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Untitled Page</title>
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <script type="text/javascript">
        function StopParent() {
            parent.IdStopTimer.click();
        }
    </script>
    <style type="text/css">
        .dbEventsEntireBox
        {
            background: #D6D5D4;
        }
        .dbEventsHeader
        {
            background-color: #424342;
            color: White;
            height: 20px;
            padding-top: 5px;
            padding-left: 10px;
            font-weight: bold;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="dbEventsHeader">
        <span class="GoLeft">Active Event Schedules </span>
    </div>
    <br />
    <div id="divHiraricalGrid" runat="server">
        <ig:WebHierarchicalDataGrid ID="whdgActiveEventScheduleGrid" runat="server" Width="100%"
            InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
            DataKeyFields="BlockID" Key="BlockID" OnRowUpdating="whdgActiveEventScheduleGrid_RowUpdating"
            OnRowAdding="whdgActiveEventScheduleGrid_RowAdding" OnRowsDeleting="whdgActiveEventScheduleGrid_RowDeleting"
            StyleSetName="Default">
            <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                SlideOpenDuration="300" />
            <Columns>
                <ig:BoundDataField Key="BlockID" Hidden="true" DataFieldName="BlockID" Header-Text="BlockID"
                    Width="15%">
                    <Header Text="BlockID"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField Key="MasterEventId" Hidden="true" DataFieldName="MasterEventId"
                    Header-Text="MasterEventId" Width="15%">
                    <Header Text="MasterEventId"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="EventName" Key="EventName" HtmlEncode="false">
                    <Header Text="Name" CssClass="grid-header"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="StartDateTime" Key="StartDateTime" HtmlEncode="false">
                    <Header Text="Start Date/Time" CssClass="grid-header"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="EndDateTime" Key="EndDateTime" HtmlEncode="false">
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
                <%-- <ig:TemplateDataField Key="EditItem" Width="20%">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteParentRow(); return false;"
                                        ImageUrl="~/Images/delete_icon.png" />
                                    <asp:HiddenField runat="server" ID="hdnParent" Value='<%# Eval("MasterEventId") %>' />
                                </ItemTemplate>
                            </ig:TemplateDataField>--%>
            </Columns>
            <Bands>
                <ig:Band DataKeyFields="BlockID" Key="BlockID" DataMember="BlockTable" AutoGenerateColumns="false">
                    <Columns>
                        <ig:BoundDataField DataFieldName="BlockID" Hidden="true" Key="BlockID" Header-Text="Block ID"
                            Width="15%">
                            <Header Text="BlockID"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="BlockName" DataFieldName="BlockName" Header-Text="Block Name"
                            Width="25%">
                            <Header Text="Block Name"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="BlockCount" DataFieldName="BlockCount" Hidden="false">
                            <Header Text="Block Count" />
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="Available" DataFieldName="Available" Hidden="false">
                            <Header Text="Available" />
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="RSVP" DataFieldName="RSVP" Hidden="false">
                            <Header Text="RSVP" />
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="PickedUp" DataFieldName="PickedUp" Hidden="false">
                            <Header Text="Picked Up" />
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="NoShow" DataFieldName="NoShow" Hidden="false">
                            <Header Text="No Show" />
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="Cancelled" DataFieldName="Cancelled" Hidden="false">
                            <Header Text="Cancelled" />
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="WaitList" DataFieldName="WaitList" Hidden="false">
                            <Header Text="WaitList" />
                        </ig:BoundDataField>
                        <%--  <ig:TemplateDataField Key="EditChild" Width="20%">
                                        <ItemTemplate>
                                            <asp:HiddenField runat="server" ID="hdnChild" Value='<%# Eval("BlockID") %>' />
                                            <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteChildRow(); return false;"
                                                ImageUrl="~/Images/delete_icon.png" />
                                        </ItemTemplate>
                                    </ig:TemplateDataField>--%>
                    </Columns>
                </ig:Band>
            </Bands>
            <Behaviors>
                <ig:EditingCore Enabled="true" EnableInheritance="true" AutoCRUD="false">
                    <Behaviors>
                        <ig:RowDeleting EnableInheritance="true" />
                    </Behaviors>
                </ig:EditingCore>
                <ig:Selection RowSelectType="Single" CellClickAction="Row" CellSelectType="None">
                    <AutoPostBackFlags RowSelectionChanged="True" />
                </ig:Selection>
                <ig:Paging PageSize="20">
                </ig:Paging>
                <ig:Sorting>
                </ig:Sorting>
                <ig:Filtering>
                    <ColumnFilters>
                    </ColumnFilters>
                </ig:Filtering>
            </Behaviors>
            <ClientEvents Click="ShowActiveEventSchedulePopUp" />
        </ig:WebHierarchicalDataGrid>
        <script type="text/javascript" language="javascript">

            function ShowActiveEventSchedulePopUp() {

                var grid = $find('<%= this.whdgActiveEventScheduleGrid.ClientID %>');
                var gridRows = grid.get_gridView().get_rows();

                var selectedRows = grid.get_gridView().get_behaviors().get_selection().get_selectedRows();
                for (var i = selectedRows.get_length() - 1; i >= 0; i--) {
                    var row = selectedRows.getItem(i);
                    var dialog = $find("<%= this.wdwActiveEventSchedule.ClientID %>");
                    dialog.show();
                }



            }


            function DeleteParentRow() {
                var grid = $find('<%= this.whdgActiveEventScheduleGrid.ClientID %>');
                var gridRows = grid.get_gridView().get_rows();

                var selectedRows = grid.get_gridView().get_behaviors().get_selection().get_selectedRows();
                for (var i = selectedRows.get_length() - 1; i >= 0; i--) {
                    var row = selectedRows.getItem(i);
                    gridRows.remove(row);
                }
            }

            function DeleteChildRow() {
                var grid = $find('<%= this.whdgActiveEventScheduleGrid.ClientID %>');
                var gridRows = grid.get_gridView().get_rows();
                var childRows = [];
                var selectedRows = [];

                for (var i = 0; i < gridRows.get_length(); i++) {
                    childRows[i] = gridRows.get_row(i).get_rowIslands()[0].get_rows();
                    selectedRows[i] = gridRows.get_row(i).get_rowIslands()[0].get_behaviors().get_selection().get_selectedRows();
                }
                for (var i = 0; i < gridRows.get_length(); i++) {
                    for (var j = selectedRows[i].get_length() - 1; j >= 0; j--) {
                        childRows[i].remove(selectedRows[i].getItem(j));
                    }
                }

            }

            function WebHierarchicalDataGrid1_ContainerGrid_Initialize(sender, eventArgs) {

            }

            var grdCell; // global variable for the edited cell
            var count = 0; // counter

            function WebHierarchicalDataGrid1_Selection_RowSelectionChanging(sender, eventArgs) {
                var editing = sender.get_behaviors().get_editingCore();
                editing.commit();
            }
        </script>
        <br />
        <div>
            <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
                <div class="GoRight">
                    <asp:Button ID="btnEventDetails" runat="server" CssClass="btn small" Text="Event Details" />
                    <asp:Button ID="btnCancel" runat="server" CssClass="btn small" Text="Cancel" />
                </div>
            </asp:Panel>
        </div>
    </div>
    <div id="dvActiveEventSchedule" class="ig-dialog" style="width: 56% !important">
        <div>
            <ig:WebDialogWindow ID="wdwActiveEventSchedule" runat="server" Modal="True" WindowState="Normal"
                Height="100%" Style="width: 56% !important;" InitialLocation="Centered">
                <ContentPane>
                    <Template>
                        <div style="width: 100% ! important; height: 100% !important">
                            <div style="clear: both;">
                                &nbsp;
                            </div>
                            <div>
                                <table style="width: 90%">
                                    <tr>
                                        <td colspan="2">
                                            <table style="width: 106%; margin-left: -7%">
                                                <tr>
                                                    <td style="width: 20%; text-align: right">
                                                        <asp:Label ID="lblAddEventName" runat="server" Text="Event Name"></asp:Label>
                                                    </td>
                                                    <td style="width: 30%">
                                                        <asp:TextBox ID="txtAddEventName" Style="width: 98%" runat="server"></asp:TextBox>
                                                    </td>
                                                    <td style="width: 20%; text-align: right">
                                                        <asp:Label ID="lblAddEventCode" runat="server" Text="Event Code"></asp:Label>
                                                    </td>
                                                    <td style="width: 30%">
                                                        <asp:TextBox ID="txtAddEventCode" Style="width: 98%" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 20%; text-align: right">
                                                        <asp:Label ID="lblAddEventStart" runat="server" Text="Event Start"></asp:Label>
                                                    </td>
                                                    <td style="width: 30%">
                                                        <table style="width: 50%">
                                                            <tr>
                                                                <td style="width: 30%">
                                                                    <asp:TextBox ID="txtAddEventStart" onkeypress="return false;" Width="98" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <img id="imgEventStart" runat="server" onclick="javascript:EventAskConfirmation1();"
                                                                        src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;
                                                                        margin-top: -50%;" />
                                                                    <ig:WebMonthCalendar ID="CalEventStart" runat="server" ChangeMonthToDateClicked="true"
                                                                        CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                                        StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;">
                                                                        <ClientEvents SelectionChanged="Event_set_str_date1" />
                                                                    </ig:WebMonthCalendar>
                                                                </td>
                                                                <td style="width: 20%">
                                                                    <asp:TextBox ID="txtAddStartTime" onkeypress="return false;" Style="width: 50px;
                                                                        margin-left: 20%" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 20%; text-align: right">
                                                        <asp:Label ID="lblAddEventEnd" runat="server" Text="Event End"></asp:Label>
                                                    </td>
                                                    <td style="width: 30%">
                                                        <table style="width: 50%">
                                                            <tr>
                                                                <td style="width: 30%">
                                                                    <asp:TextBox ID="txtAddEventEnd" onkeypress="return false;" Width="98" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <img id="imgCalEventEnd" runat="server" onclick="javascript:EventAskConfirmation2();"
                                                                        src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;
                                                                        margin-top: -50%;" />
                                                                    <ig:WebMonthCalendar ID="CalEventEnd" runat="server" ChangeMonthToDateClicked="true"
                                                                        CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                                        StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;">
                                                                        <ClientEvents SelectionChanged="Event_set_str_date2" />
                                                                    </ig:WebMonthCalendar>
                                                                </td>
                                                                <td style="width: 20%">
                                                                    <asp:TextBox ID="txtAddEventEndTime" onkeypress="return false;" Style="width: 50px;
                                                                        margin-left: 20%" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 62%; vertical-align: top">
                                            <asp:Label ID="lblAddBlockName" Style="width: 100%" runat="server" Text="Block Name"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtAddBlockName" Style="width: 95%" runat="server"></asp:TextBox>
                                        </td>
                                        <td style="width: 38%; vertical-align: top">
                                            <table>
                                                <tr>
                                                    <td>
                                                        Block Code
                                                        <asp:TextBox ID="txtBlockCode" Style="width: 95%" runat="server"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        Status
                                                        <asp:DropDownList ID="ddlStatus" Style="width: 95%" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 62%; vertical-align: top">
                                            <table style="width: 99%; vertical-align: top;">
                                                <tr>
                                                    <td style="width: 33%;">
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblAddBlockCount" runat="server" Text="Block Count"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtAddBlockCount" Style="width: 100%" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 33%;">
                                                        <table style="width: 33%;">
                                                            <tr>
                                                                <td colspan="2" style="width: 100%;">
                                                                    <asp:Label ID="lblAddBlockOveraage" runat="server" Text="Block Overage"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 60%;">
                                                                    <asp:TextBox ID="txtAddBlockOverage" Style="width: 70px" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td style="width: 40%;">
                                                                    <asp:DropDownList ID="ddlAddBlockOverage" Style="width: 45px" runat="server">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 33%;">
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblAddMaxAllowed" runat="server" Text="Max # Allowed"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtAddMaxAlowed" Style="width: 90%" runat="server"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="reqMaxAllowed" runat="server" ControlToValidate="txtAddMaxAlowed"
                                                                        ValidationGroup="SaveEvent" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 38%; vertical-align: top">
                                            <asp:Label ID="lblAddOffer" Style="width: 100%" runat="server" Text="Offer"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtAddChangeOffer" Style="width: 50%" runat="server"></asp:TextBox>
                                            <asp:Button ID="btnAddChangeOffer" Style="margin-top: 2%" CssClass="btn small" runat="server"
                                                Text="Add/Change" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 62%; vertical-align: top">
                                            <table style="width: 99%; vertical-align: top;">
                                                <tr>
                                                    <td style="width: 33%;">
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblAddBlockValue" runat="server" Text="Block Value"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtAddBlockValue" Style="width: 100%" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 33%;">
                                                        <table style="width: 33%;">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblCostToPatron" runat="server" Text="Cost To Patron"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtCostToPatron" Width="115" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 33%;">
                                                        <table style="width: 100%; vertical-align: top">
                                                            <tr>
                                                                <td style="width: 100%; vertical-align: top">
                                                                    <asp:Label ID="lblBucketToChange" runat="server" Text="Bucket To Change"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 100%; vertical-align: top">
                                                                    <asp:DropDownList ID="ddlBucketToChange" Width="99%" runat="server">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 38%; vertical-align: top">
                                            <table style="width: 100%; vertical-align: top">
                                                <tr>
                                                    <td style="width: 100%; vertical-align: top">
                                                        Tier
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; vertical-align: top">
                                                        <asp:DropDownList ID="ddlTier" Width="98%" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 62%; vertical-align: top">
                                            <table style="width: 99%; vertical-align: top;">
                                                <tr>
                                                    <td>
                                                        Notification Email Address
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtAddNotificationEmailAddress" Style="width: 97%" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 38%; vertical-align: top">
                                            <table style="width: 99%; vertical-align: top;">
                                                <tr>
                                                    <td>
                                                        Notify Available Count
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtAddNotifyAvailableCount" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 62%; vertical-align: top">
                                            <table style="width: 99%; vertical-align: top;">
                                                <tr>
                                                    <td style="width: 50%;">
                                                        <table>
                                                            <tr>
                                                                <td colspan="3">
                                                                    <asp:Label ID="lblReservationStart" runat="server" Text="Reservation Start"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtAddReservationStart" onkeypress="return false;" Width="70" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <div>
                                                                        <img id="imgResrevationStart" runat="server" onclick="javascript:ReservationAskConfirmation1();"
                                                                            src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;
                                                                            margin-top: -50%;" />
                                                                        <ig:WebMonthCalendar ID="CalReservationStart" runat="server" ChangeMonthToDateClicked="true"
                                                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                                            StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: fixed;">
                                                                            <ClientEvents SelectionChanged="Reservation_set_str_date1" />
                                                                        </ig:WebMonthCalendar>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtaddReservationStartTime" onkeypress="return false;" Width="80"
                                                                        runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="width: 50%;">
                                                        <table>
                                                            <tr>
                                                                <td colspan="3">
                                                                    <asp:Label ID="lblReservationEnd" runat="server" Text="Reservation End"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtAddReservationEnd" onkeypress="return false;" Width="70" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <img id="imgCalReservationEnd" runat="server" onclick="javascript:ReservationAskConfirmation2();"
                                                                        src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;
                                                                        margin-top: -50%;" />
                                                                    <ig:WebMonthCalendar ID="CalReservationEnd" runat="server" ChangeMonthToDateClicked="true"
                                                                        CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                                        StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: fixed;">
                                                                        <ClientEvents SelectionChanged="Reservation_set_str_date2" />
                                                                    </ig:WebMonthCalendar>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtaddReservationEndTime" onkeypress="return false;" Width="80"
                                                                        runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 38%; vertical-align: top">
                                            <table style="width: 99%; vertical-align: top;">
                                                <tr>
                                                    <td>
                                                        Hotel Book Type
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddlHotelBookType" Width="98%" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="width: 100%; vertical-align: top;">
                                            <table style="width: 100%">
                                                <tr>
                                                    <td style="width: 14%">
                                                        Available
                                                        <asp:TextBox ID="txtAvaialble" runat="server" Style="width: 60%"></asp:TextBox>
                                                    </td>
                                                    <td style="width: 14%">
                                                        <asp:Label ID="lblSRVP" Style="width: 70%" Text="RSVP" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtRSVP" runat="server" Style="width: 60%"></asp:TextBox>
                                                    </td>
                                                    <td style="width: 14%">
                                                        Picked Up
                                                        <asp:TextBox ID="txtPickedUp" runat="server" Style="width: 60%"></asp:TextBox>
                                                    </td>
                                                    <td style="width: 14%">
                                                        NoShow
                                                        <asp:TextBox ID="txtNoShow" runat="server" Style="width: 60%"></asp:TextBox>
                                                    </td>
                                                    <td style="width: 14%">
                                                        Cancelled
                                                        <asp:TextBox ID="txtCancelled" runat="server" Style="width: 60%"></asp:TextBox>
                                                    </td>
                                                    <td style="width: 14%">
                                                        Wait Listed
                                                        <asp:TextBox ID="txtWaitListed" runat="server" Style="width: 60%"></asp:TextBox>
                                                    </td>
                                                    <td style="width: 14%">
                                                        <asp:Panel ID="Panel1" runat="server" CssClass="NewLine">
                                                            <div class="GoRight">
                                                                <asp:Button ID="btnWaitingList" runat="server" CssClass="btn small GoRight" Text="Waiting List"
                                                                    Style="margin-top: 2%" OnClick="btnWaitingList_Click" />
                                                            </div>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="width: 100%">
                                            <div>
                                                <asp:Panel ID="Panel4" runat="server" CssClass="NewLine">
                                                    Patrol List
                                                    <div class="GoRight">
                                                        <asp:TextBox ID="txtSearch" CssClass="search" runat="server" Text="Search" />
                                                        <asp:LinkButton runat="server" ID="lnkRefresh" CssClass="BlackIcon"><i class="fa fa-refresh fa-2x" ></i></asp:LinkButton>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                                <div id="dvGridPatronList" style="width: 90%">
                                    <asp:UpdatePanel runat="server" ID="pnlPatronGrid" UpdateMode="Always" EnableViewState="true">
                                        <ContentTemplate>
                                            <ig:WebDataGrid ID="grdPatronGrid" runat="server" Width="99%" Height="150px" border="0"
                                                ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                                DataKeyFields="PlayerID" key="PlayerID" autogeneratebands="False" AutoGenerateColumns="False"
                                                EnableDataViewState="True">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="Name" Key="Name">
                                                        <Header Text="Name"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="PlayerID" Key="PlayerID">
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
                                                    <ig:UnboundCheckBoxField Key="Check" HeaderChecked="False" />
                                                </Columns>
                                                <Behaviors>
                                                    <ig:Sorting>
                                                    </ig:Sorting>
                                                    <ig:Activation Enabled="true" />
                                                    <ig:Filtering EnableInheritance="True">
                                                    </ig:Filtering>
                                                    <ig:Paging PageSize="10">
                                                    </ig:Paging>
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
                                <div class="NewLine">
                                    <br />
                                </div>
                                <div style="width: 90%">
                                    <asp:Panel ID="pnlGridButtonsLeft" runat="server" CssClass="NewLine">
                                        <div class="GoLeft">
                                            <asp:Button ID="btnAddImport" runat="server" CssClass="btn small" Text="Add/Import"
                                                OnClick="btnAddImport_Click" />
                                            <asp:Button ID="btnClear" runat="server" CssClass="btn small" Text="Clear" />
                                            <asp:Button ID="btnExportExcel" runat="server" CssClass="btn small" Text="Export Excel" />
                                            <asp:Button ID="btnExportPDF" runat="server" CssClass="btn small" Text="Export PDF" />
                                        </div>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlGridButtonsRight" runat="server" CssClass="NewLine">
                                        <div class="GoRight">
                                            <asp:Button ID="btnUpdateStatus" runat="server" CssClass="btn small" Text="Update Status"
                                                OnClick="btnUpdateStatus_Click" />
                                            <asp:Button ID="Button1" runat="server" CssClass="btn small" Text="Cancel" />
                                            <asp:Button ID="btnSave" runat="server" CssClass="btn small" Text="Save" />
                                        </div>
                                    </asp:Panel>
                                </div>
                                <script type="text/javascript">


                                    $(document).ready(function () {
                                        document.getElementById("<%=CalEventStart.ClientID %>").style.display = 'none';
                                        document.getElementById("<%=CalEventEnd.ClientID %>").style.display = 'none';
                                        document.getElementById("<%=CalReservationStart.ClientID %>").style.display = 'none';
                                        document.getElementById("<%=CalReservationEnd.ClientID %>").style.display = 'none';

                                        $('#wdwActiveEventSchedule_tmpl_txtAddStartTime').timepicker();
                                        $('#wdwActiveEventSchedule_tmpl_txtAddEventEndTime').timepicker();

                                        $('#wdwActiveEventSchedule_tmpl_txtaddReservationStartTime').timepicker();
                                        $('#wdwActiveEventSchedule_tmpl_txtaddReservationEndTime').timepicker();
                                    });


                                    function Event_set_str_date1(sender, args) {

                                        //  alert('Hello');

                                        var vardate = new String(args.get_dates()[0]);
                                        var Dt = args.get_dates()[0];
                                        document.getElementById("<%=txtAddEventStart.ClientID %>").focus();

                                        document.getElementById("<%=txtAddEventStart.ClientID %>").value = Dt.format("MM/dd/yyyy");
                                        document.getElementById("<%=CalEventStart.ClientID %>").style.display = 'none';

                                        EventCheckDate();
                                    }
                                    function Event_set_str_date2(sender, args) {
                                        var vardate = new String(args.get_dates()[0]);
                                        var Dt = args.get_dates()[0];
                                        document.getElementById("<%=txtAddEventEnd.ClientID %>").focus();

                                        document.getElementById("<%=txtAddEventEnd.ClientID %>").value = Dt.format("MM/dd/yyyy");
                                        document.getElementById("<%=CalEventEnd.ClientID %>").style.display = 'none';

                                        EventCheckDate();
                                    }


                                    function EventAskConfirmation1() {

                                        if (document.getElementById("<%=CalEventStart.ClientID %>").style.display == 'block') {
                                            document.getElementById("<%=CalEventStart.ClientID %>").style.display = 'none';
                                        }
                                        else if (document.getElementById("<%=CalEventStart.ClientID %>").style.display == 'none') {
                                            document.getElementById("<%=CalEventStart.ClientID %>").style.display = 'block';
                                        }

                                    }

                                    function EventAskConfirmation2() {

                                        if (document.getElementById("<%=CalEventEnd.ClientID %>").style.display == 'block') {
                                            document.getElementById("<%=CalEventEnd.ClientID %>").style.display = 'none';
                                        }
                                        else if (document.getElementById("<%=CalEventEnd.ClientID %>").style.display == 'none') {
                                            document.getElementById("<%=CalEventEnd.ClientID %>").style.display = 'block';
                                        }
                                    }


                                    function ReservationAskConfirmation1() {

                                        if (document.getElementById("<%=CalReservationStart.ClientID %>").style.display == 'block') {
                                            document.getElementById("<%=CalReservationStart.ClientID %>").style.display = 'none';
                                        }
                                        else if (document.getElementById("<%=CalReservationStart.ClientID %>").style.display == 'none') {
                                            document.getElementById("<%=CalReservationStart.ClientID %>").style.display = 'block';
                                        }
                                    }

                                    function ReservationAskConfirmation2() {
                                        if (document.getElementById("<%=CalReservationEnd.ClientID %>").style.display == 'block') {
                                            document.getElementById("<%=CalReservationEnd.ClientID %>").style.display = 'none';
                                        }
                                        else if (document.getElementById("<%=CalReservationEnd.ClientID %>").style.display == 'none') {
                                            document.getElementById("<%=CalReservationEnd.ClientID %>").style.display = 'block';
                                        }

                                    }

                                    function Reservation_set_str_date1(sender, args) {

                                        var vardate = new String(args.get_dates()[0]);
                                        var Dt = args.get_dates()[0];
                                        document.getElementById("<%=txtAddReservationStart.ClientID %>").focus();

                                        document.getElementById("<%=txtAddReservationStart.ClientID %>").value = Dt.format("MM/dd/yyyy");
                                        document.getElementById("<%=CalReservationStart.ClientID %>").style.display = 'none';

                                        ReservationCheckDate();
                                    }

                                    function Reservation_set_str_date2(sender, args) {
                                        var vardate = new String(args.get_dates()[0]);
                                        var Dt = args.get_dates()[0];
                                        document.getElementById("<%=txtAddReservationEnd.ClientID %>").focus();

                                        document.getElementById("<%=txtAddReservationEnd.ClientID %>").value = Dt.format("MM/dd/yyyy");
                                        document.getElementById("<%=CalReservationEnd.ClientID %>").style.display = 'none';

                                        ReservationCheckDate();
                                    }

                                    function ReservationCheckDate() {

                                        var objFromDate = document.getElementById("<%=txtAddReservationStart.ClientID %>").value;
                                        var objToDate = document.getElementById("<%=txtAddReservationEnd.ClientID %>").value;

                                        if (objFromDate.trim() != "" && objToDate.trim() != "") {

                                            var date1 = new Date(objFromDate);
                                            var date2 = new Date(objToDate);


                                            if (date1 > date2) {
                                                alert("Start date should be less than End Date");
                                                document.getElementById("<%=txtAddReservationEnd.ClientID%>").value = "";
                                                return false;
                                            }
                                        }
                                    }

                                    function EventCheckDate() {

                                        var objFromDate = document.getElementById("<%=txtAddEventStart.ClientID %>").value;
                                        var objToDate = document.getElementById("<%=txtAddEventEnd.ClientID %>").value;

                                        if (objFromDate.trim() != "" && objToDate.trim() != "") {

                                            var date1 = new Date(objFromDate);
                                            var date2 = new Date(objToDate);


                                            if (date1 > date2) {
                                                alert("Start date should be less than End Date");
                                                document.getElementById("<%=txtAddEventEnd.ClientID%>").value = "";
                                                return false;
                                            }
                                        }
                                    }
       
                                </script>
                                <div style="clear: both;">
                                    <br />
                                </div>
                            </div>
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="Event Block - New" BackColor="#001F5F">
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>
            <div id="divWaitingList" class="ig-dialog">
                <div>
                    <ig:WebDialogWindow ID="wdwWaitingList" runat="server" Modal="True" WindowState="Hidden"
                        Height="20%" Width="20%" InitialLocation="Centered">
                        <ContentPane>
                            <Template>
                                <asp:UpdatePanel ID="upWaitingList" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <ig:WebDataGrid ID="grdWaitingList" runat="server" Width="99%" Height="150px" border="0"
                                            ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                            DataKeyFields="PlayerID" key="PlayerID" autogeneratebands="False" AutoGenerateColumns="False"
                                            EnableDataViewState="True">
                                            <Columns>
                                                <ig:BoundDataField DataFieldName="Name" Key="Name">
                                                    <Header Text="Name"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="PlayerID" Key="PlayerID">
                                                    <Header Text="PlayerID"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="DateWaitListed" Key="DateWaitListed">
                                                    <Header Text="Date Wait Listed"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="Status" Key="Status">
                                                    <Header Text="Status"></Header>
                                                </ig:BoundDataField>
                                                <ig:UnboundCheckBoxField Key="Check" HeaderChecked="False" />
                                            </Columns>
                                            <Behaviors>
                                                <ig:Sorting>
                                                </ig:Sorting>
                                                <ig:Activation Enabled="true" />
                                                <ig:Filtering EnableInheritance="True">
                                                </ig:Filtering>
                                                <ig:Paging PageSize="10">
                                                </ig:Paging>
                                                <ig:ColumnResizing Enabled="true">
                                                </ig:ColumnResizing>
                                            </Behaviors>
                                            <EmptyRowsTemplate>
                                                <span>No Data Found</span>
                                            </EmptyRowsTemplate>
                                        </ig:WebDataGrid>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:Panel ID="pnlWaitingList" runat="server" CssClass="NewLine">
                                    <div class="GoRight mrgn-rght10px">
                                        <br />
                                        <asp:Button ID="btnWaitingListChangeStatus" runat="server" Text="Change Status" CssClass="btn small"
                                            OnClick="btnUpdateStatus_Click" />
                                        <asp:Button ID="btnWaitingListCancel" OnClick="btnWaitingListCancel_Click" runat="server"
                                            Visible="true" Text="Cancel" CssClass=" btn small" />
                                    </div>
                                </asp:Panel>
                            </Template>
                        </ContentPane>
                        <Header CaptionText="Waiting List" BackColor="#001F5F">
                        </Header>
                        <AutoPostBackFlags WindowStateChange="On" />
                    </ig:WebDialogWindow>
                </div>
            </div>
            <div id="divUpdateStatus" class="ig-dialog">
                <div>
                    <ig:WebDialogWindow ID="wdwUpdateStatus" runat="server" Modal="True" WindowState="Hidden"
                        Height="20%" Width="20%" InitialLocation="Centered">
                        <ContentPane>
                            <Template>
                                <asp:UpdatePanel ID="upUpdateStatus" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblSelectStatus" Text="Select a new status" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="drpStatusList" runat="Server" Enabled="true" Style="width: 100px;" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:Panel ID="pnlUpdateStatus" runat="server" CssClass="NewLine">
                                    <div class="GoRight mrgn-rght10px">
                                        <br />
                                        <asp:Button ID="btnUpdateStatusCancel" OnClick="BtnUpdateStatusCancel_Click" runat="server"
                                            Text="Cancel" CssClass="btn small " />
                                        <asp:Button ID="btnUpdateStatusSave" runat="server" Visible="true" Text="Save" CssClass=" btn small" />
                                    </div>
                                </asp:Panel>
                            </Template>
                        </ContentPane>
                        <Header CaptionText="Update Status" BackColor="#001F5F">
                        </Header>
                        <AutoPostBackFlags WindowStateChange="On" />
                    </ig:WebDialogWindow>
                </div>
            </div>
            <div id="divAddPatron" class="ig-dialog">
                <div>
                    <ig:WebDialogWindow ID="wdwAddPatrons" runat="server" Modal="True" WindowState="Hidden"
                        Height="100%" Width="50%" InitialLocation="Centered">
                        <ContentPane>
                            <Template>
                                <asp:UpdatePanel ID="UpdatePanelAddPatron" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div>
                                            <table>
                                                <tr style="margin-bottom: 100px;">
                                                    <td>
                                                    </td>
                                                    <td>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblWhitelist" runat="server" Text="Included List"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblBlackLabel" runat="server" Text="Excluded List"></asp:Label>
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <br />
                                                <tr style="line-height: 3">
                                                    <td>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblBrowse" Text="Browse:" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="NumericButton" Style="width: 80px;" Text="1" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnNumeric" Style="width: 80px;" Text="0" runat="server" />
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <br />
                                                <tr style="line-height: 3;">
                                                    <td>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblManageList" runat="server" Text="Manage List:"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Button Text="Add List" Style="width: 80px;" ID="btnAddList" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnClearList" Style="width: 80px;" Text="Clear List" runat="server" />
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <br />
                                                <tr style="line-height: 3;">
                                                    <td>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblManagePlayers" Text="Manage Players:" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnAddPlayer" Style="width: 80px;" Text="Add Player" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnFindPlayer" Style="width: 80px;" Text="Find Player" runat="server" />
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <br />
                                                <tr style="line-height: 3;">
                                                    <td>
                                                        <asp:Label ID="lblImprtTour" Text="Import Tour Manifest" Style="margin-left: 10px;"
                                                            runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblConfirmation" Text=" Confirmation #" runat="server"></asp:Label>
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:TextBox ID="txtConfirmationBox" Width="250" runat="server"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnPatronSearch" Text="Search" Style="margin-bottom: 10px; width: 70px;"
                                                            runat="server" />
                                                    </td>
                                                </tr>
                                                <br />
                                                <tr style="line-height: 3;">
                                                    <td>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblPatronTourName" Text="Tour Name:" runat="server"></asp:Label>
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:TextBox ID="txtTourName" Width="250" runat="server"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <br />
                                            </table>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:Panel ID="Panel3" runat="server" CssClass="NewLine">
                                    <div class="GoRight mrgn-rght10px">
                                        <br />
                                        <asp:Button ID="btnCancelPatron" runat="server" Text="Cancel" CssClass="btn small "
                                            OnClick="btnCancelPatron_Click" />
                                        <asp:Button ID="btnAddPatron" runat="server" Visible="true" Text="Add" CssClass=" btn small" />
                                    </div>
                                </asp:Panel>
                            </Template>
                        </ContentPane>
                        <Header CaptionText="Add Patrons" BackColor="#001F5F">
                        </Header>
                        <AutoPostBackFlags WindowStateChange="On" />
                    </ig:WebDialogWindow>
                </div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
