<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewEventScheduleSeries.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewEventScheduleSeries" %>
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
<head runat="server">
    <title></title>
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
    <link href="CSS/web_tabExtend.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />
    <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <style type="text/css">
        .SummaryCountTextBox
        {
            width: 75%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="pnlViewEventScheduleSeries" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div>
                    <table style="width: 100%; margin-top: 5px">
                        <tr>
                            <td style="text-align: right;">
                                Master Event Name:
                            </td>
                            <td>
                                <asp:TextBox ID="txtMasterEventName_Series" runat="server"></asp:TextBox>
                            </td>
                            <td style="text-align: right;">
                                Master Event Code:
                            </td>
                            <td>
                                <asp:TextBox ID="txtMasterEventCode_Series" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right;">
                                Event Name:
                            </td>
                            <td colspan="3">
                                <asp:TextBox ID="txtEventName_Series" Width="75%" runat="server"></asp:TextBox>
                                <asp:CheckBox ID="chkActive_Series" runat="server" Text="Active" TextAlign="Right" />
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right;">
                                Event Type:
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlEventType_Series" Style="width: 80%;" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td style="text-align: right;">
                                Host:
                            </td>
                            <td>
                                <asp:TextBox ID="txtHost_Series" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right;">
                                Property:
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlProperty_Series" Width="80%" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td style="text-align: right;">
                                Offer:
                            </td>
                            <td>
                                <asp:TextBox ID="txtOffer_Series" runat="server"></asp:TextBox>
                                    <asp:Button ID="btnAddChange_Series" runat="server" Text="Add/Change" Height="23px" BorderStyle="None" class="btn" />
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right;">
                                Description
                            </td>
                            <td colspan="3">
                                <asp:TextBox ID="txtDescription_Series" Width="90%" runat="server" TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: right;">
                                Recurrence:
                            </td>
                            <td colspan="3">
                                <asp:Button ID="btnEdit_Series" Text="Edit" runat="server" CssClass="btn small" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td colspan="3">
                                <asp:CheckBoxList ID="chkResources_Series" RepeatDirection="Horizontal" runat="server"
                                    TextAlign="Right" Height="31px" Width="486px">
                                    <asp:ListItem>Monday</asp:ListItem>
                                    <asp:ListItem>Tuesday</asp:ListItem>
                                    <asp:ListItem>Wednesday</asp:ListItem>
                                    <asp:ListItem>Thursday</asp:ListItem>
                                    <asp:ListItem>Friday</asp:ListItem>
                                    <asp:ListItem>Saturday</asp:ListItem>
                                    <asp:ListItem>Sunday</asp:ListItem>
                                </asp:CheckBoxList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td colspan="3">
                                <table>
                                    <tr>
                                        <td width="70px">
                                            Start Date:
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtStartDate_Series" Width="50%" runat="server" onkeypress="return false;"></asp:TextBox>
                                            <img id="imgStart_Series" runat="server" onclick="javascript:SeriesAskConfirmation1();"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;" />
                                            <ig:WebMonthCalendar ID="CalStart_Series" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;
                                                margin-top: -30%;">
                                                <ClientEvents SelectionChanged="Series_set_str_date1" />
                                            </ig:WebMonthCalendar>
                                        </td>
                                        <td>
                                            <asp:RadioButton ID="rdEndBy_Series" runat="server" Text="End By:" TextAlign="Right" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtEndBy_Series" CssClass="textBoxStyle" Width="60%" runat="server"
                                                onkeypress="return false;"></asp:TextBox>
                                            <img id="imgEnd_Series" runat="server" onclick="javascript:SeriesAskConfirmation2();"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;" />
                                            <ig:WebMonthCalendar ID="CalEnd_Series" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;
                                                margin-left: -23%">
                                                <ClientEvents SelectionChanged="Series_set_str_date2" />
                                            </ig:WebMonthCalendar>                                            
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                        </td>
                                        <td width="100px">
                                            <asp:RadioButton ID="rdOccurences_Series" runat="server" Text="Occurences" TextAlign="Right" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtOccurences_Series" CssClass="textBoxStyle" Style="width: 60%;"
                                                runat="server" onkeypress="return false;"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="padding-left: 17%">
                                <table>
                                    <tr>
                                        <td width="70px">
                                            Start Time
                                        </td>
                                        <td>
                                            <div class='input_groupaddone'>
                                                <asp:TextBox ID="txtStarttime_series" CssClass="time start" runat="server" Width="90px"
                                                    Height="20px" Style="text-align: left"></asp:TextBox>
                                                <i class="fa fa-clock-o fa-2x"></i>
                                            </div>
                                        </td>
                                        <td width="70px">
                                            End Time
                                        </td>
                                        <td>
                                            <div class='input_groupaddone'>
                                                <asp:TextBox ID="txtEndTime_series" CssClass="time end" runat="server" Width="90px"
                                                    Height="20px" Style="text-align: left" />
                                                <i class="fa fa-clock-o fa-2x"></i>
                                            </div>
                                        </td>
                                        <td width="70px">
                                            # of Nights:
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtNoOfNights" Style="width: 60%" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <div style="clear: both;">
                    </div>
                    <div id="div1" runat="server" style="width: 100%">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <ig:WebHierarchicalDataGrid ID="whdgEventScheduleGrid" runat="server" Width="100%"
                                    InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    DataKeyFields="BlockID" Key="BlockID">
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
                                        <ig:BoundDataField Key="EventName" DataFieldName="EventName" Header-Text="Event Name"
                                            Width="20%">
                                            <Header Text="Event Name"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="StartDateTime" DataFieldName="StartDateTime" Header-Text="Start Date/Time"
                                            Width="15%">
                                            <Header Text="Start Date/Time"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="EndDateTime" DataFieldName="EndDateTime" Header-Text="End Date/Time"
                                            Width="15%">
                                            <Header Text="End Date/Time"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="Property" DataFieldName="Property" Header-Text="Property"
                                            Width="30%">
                                            <Header Text="Property"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="EventCode" DataFieldName="EventCode" Header-Text="Event Code"
                                            Width="20%">
                                            <Header Text="Event Code"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="Status" DataFieldName="Status" Header-Text="Status" Width="15%">
                                            <Header Text="Status"></Header>
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="EditItem" Width="20%">
                                            <ItemTemplate>
                                                    <asp:ImageButton ID="imgbtnDeleteSchedule" runat="server" AlternateText="Delete" OnClientClick="DeleteParentRow(); return false;"
                                                        ImageUrl="~/Images/delete_icon.png" />
                                                <asp:HiddenField runat="server" ID="hdnParent" Value='<%# Eval("MasterEventId") %>' />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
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
                                                <ig:TemplateDataField Key="EditChild" Width="20%">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hdnChild" Value='<%# Eval("BlockID") %>' />
                                                        <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteChildRow(); return false;"
                                                            ImageUrl="~/Images/delete_icon.png" />
                                                    </ItemTemplate>
                                                </ig:TemplateDataField>
                                            </Columns>
                                        </ig:Band>
                                    </Bands>
                                    <Behaviors>
                                        <ig:EditingCore Enabled="true" EnableInheritance="true" AutoCRUD="false">
                                            <Behaviors>
                                                <ig:RowDeleting EnableInheritance="true" />
                                                <ig:RowAdding EnableInheritance="true">
                                                </ig:RowAdding>
                                            </Behaviors>
                                        </ig:EditingCore>
                                        <ig:Selection RowSelectType="Single" CellClickAction="Row">
                                            <SelectionClientEvents RowSelectionChanged="WebHierarchicalDataGrid1_Selection_RowSelectionChanging" />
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
                                </ig:WebHierarchicalDataGrid>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <style type="text/css">
                            .SummaryCountTextBox
                            {
                                width: 75%;
                            }
                        </style>
                        <script src="JS/jquery.min.js" type="text/javascript"></script>
                        <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
                        <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
                        <script type="text/javascript" language="javascript">
                            function DeleteParentRow() {
                                var grid = $find('<%= this.whdgEventScheduleGrid.ClientID %>');
                                var gridRows = grid.get_gridView().get_rows();

                                var selectedRows = grid.get_gridView().get_behaviors().get_selection().get_selectedRows();
                                for (var i = selectedRows.get_length() - 1; i >= 0; i--) {
                                    var row = selectedRows.getItem(i);
                                    gridRows.remove(row);
                                }
                            }

                            function Cancel() {
                                parent.idHideDialogBox.click();
                            }

                            function DeleteChildRow() {
                                var grid = $find('<%= this.whdgEventScheduleGrid.ClientID %>');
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

                            $(document).ready(function () {
                                document.getElementById("<%=CalStart_Series.ClientID %>").style.display = 'none';
                                document.getElementById("<%=CalEnd_Series.ClientID %>").style.display = 'none';

                                $("#txtStarttime_series").timepicker();
                                $("#txtEndTime_series").timepicker();



                            });


                            function Series_set_str_date1(sender, args) {

                                var vardate = new String(args.get_dates()[0]);
                                var Dt = args.get_dates()[0];
                                document.getElementById("<%=txtStartDate_Series.ClientID %>").focus();

                                document.getElementById("<%=txtStartDate_Series.ClientID %>").value = Dt.format("MM/dd/yyyy");
                                document.getElementById("<%=CalStart_Series.ClientID %>").style.display = 'none';

                                EventCheckDate();
                            }
                            function Series_set_str_date2(sender, args) {
                                var vardate = new String(args.get_dates()[0]);
                                var Dt = args.get_dates()[0];
                                document.getElementById("<%=txtEndBy_Series.ClientID %>").focus();

                                document.getElementById("<%=txtEndBy_Series.ClientID %>").value = Dt.format("MM/dd/yyyy");
                                document.getElementById("<%=CalEnd_Series.ClientID %>").style.display = 'none';

                                EventCheckDate();
                            }


                            function SeriesAskConfirmation1() {

                                if (document.getElementById("<%=CalStart_Series.ClientID %>").style.display == 'block') {
                                    document.getElementById("<%=CalStart_Series.ClientID %>").style.display = 'none';
                                }
                                else if (document.getElementById("<%=CalStart_Series.ClientID %>").style.display == 'none') {
                                    document.getElementById("<%=CalStart_Series.ClientID %>").style.display = 'block';
                                }

                            }

                            function SeriesAskConfirmation2() {

                                if (document.getElementById("<%=CalEnd_Series.ClientID %>").style.display == 'block') {
                                    document.getElementById("<%=CalEnd_Series.ClientID %>").style.display = 'none';
                                }
                                else if (document.getElementById("<%=CalEnd_Series.ClientID %>").style.display == 'none') {
                                    document.getElementById("<%=CalEnd_Series.ClientID %>").style.display = 'block';
                                }
                            }


                            function EventCheckDate() {

                                var objFromDate = document.getElementById("<%=txtStartDate_Series.ClientID %>").value;
                                var objToDate = document.getElementById("<%=txtEndBy_Series.ClientID %>").value;

                                if (objFromDate.trim() != "" && objToDate.trim() != "") {

                                    var date1 = new Date(objFromDate);
                                    var date2 = new Date(objToDate);


                                    if (date1 > date2) {
                                        alert("Start date should be less than End Date");
                                        document.getElementById("<%=txtEndBy_Series.ClientID%>").value = "";
                                        return false;
                                    }
                                }
                            }



                            //////////////

                        </script>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <div style="clear: both;">
            <br />
        </div>
        <div>
            <asp:Panel ID="pnlExport_Series" runat="server" CssClass="NewLine">
                <div class="GoLeft">
                    <asp:Button ID="btnExportExcel_Series" runat="server" CssClass="btn small" Text="Export Excel" />
                    <asp:Button ID="btnExportPDF_Series" runat="server" CssClass="btn small" Text="Export PDF" />
                </div>
                <div class="GoRight">
                    <asp:Button ID="btnSave_Series" runat="server" CssClass="btn small" Text="Save" />
                                <asp:Button ID="btnCancel_Series" runat="server" CssClass="btn small" Text="Cancel" OnClick="btnCancelSeries_Click"/>
                </div>
            </asp:Panel>
        </div>
    </div>
    </form>
</body>
</html>
