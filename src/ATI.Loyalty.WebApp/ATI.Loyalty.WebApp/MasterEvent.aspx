<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MasterEvent.aspx.cs" Inherits="ATI.Loyalty.WebApp.EventManagement.MasterEvent"
    EnableEventValidation="false" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register assembly="Infragistics35.Web.v11.2" namespace="Infragistics.Web.UI.GridControls" tagprefix="ig" %>
<%--<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>--%>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>

<%@ Register Src="~/Event Management/ucEventBlock.ascx" TagPrefix="uc1" TagName="ucEventBlock" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Untitled Page</title>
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
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <style type="text/css">
        .hideRow
        {
            visibility: hidden;
            display: none;
        }
        
        .clockPosition
        {
            float: right;
            position: relative;
            left: -27%;
            margin: -28px -7px;
        }
        .ig-dialog .igdw_Control
        {
            background: #f4f4f4;
            border: 1px solid #e6e6e6;
        }
        
        .ig-EventBlockDialog .igdw_Control
        {
            width: 200px !important;
            height: 480px !important;
            border: 1px solid #e6e6e6;
        }
        
        .ig-dialog-box
        {
            background: #f4f4f4;
            border: 1px solid #e6e6e6;
            width: 600px !important;
            height: 900px !important;
        }
        .ig_Header
        {
            text-transform: capitalize !important;
        }
        .hideColumn
        {
            display: none;
        }
        
        .igdw_HeaderCornerLeft
        {
            background-color: #001F5F;
        }
        
        .igdw_HeaderContent
        {
            background-color: #001F5F;
        }
        
        .igdw_HeaderContent
        {
            background-color: #001F5F;
        }
        
        .igdw_HeaderCornerRight
        {
            background-color: #001F5F;
        }
        
        .ig-EventPhotos .igdw_Control
        {
            width: 450px !important;
            height: 550px !important;
            background: #f4f4f4;
            border: 1px solid #e6e6e6;
            background: #f4f4f4;
        }
        
        .ig-ViewEvent .igdw_Control
        {
            width: 670px !important;
            height: 500px !important;
            border: 1px solid #e6e6e6;
        }
        .textBoxStyle
        {
            margin-bottom: 1px !important;
        }
    </style>
    <style type="text/css">
        #ctl00_ContentPlaceHolder1_wdwOfferSearch{
            height: 67% !important;
            width: 40% !important;
        }
        #ctl00_ContentPlaceHolder1_wdwOfferSearch .igdw_BodyContent{
             height: 100% !important;
        }
    </style>
</head>
<body>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }
        //For Schedule
        //Start date
        function Schedule_set_str_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtScheduleStartDate.ClientID %>").focus();

            document.getElementById("<%=txtScheduleStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
            document.getElementById("<%=wmcScheduleStartDate.ClientID %>").style.display = 'none';

            //Comapre
            CompareDatesSchedule("<%=txtScheduleStartDate.ClientID %>", "<%=txtScheduleEndDate.ClientID %>");
        }

        //Hide/show
        function ToggeleDisplayScheduleStartDate(controlId) {
            if (document.getElementById("<%=wmcScheduleStartDate.ClientID %>").style.display == 'block') {
                document.getElementById("<%=wmcScheduleStartDate.ClientID %>").style.display = 'none';
            }
            else if (document.getElementById("<%=wmcScheduleStartDate.ClientID %>").style.display == 'none') {
                document.getElementById("<%=wmcScheduleStartDate.ClientID %>").style.display = 'block';
            }

        }

        function ToggeleDisplayScheduleEndDate(controlId) {
            if (document.getElementById("<%=wmcScheduleEndDate.ClientID %>").style.display == 'block') {
                document.getElementById("<%=wmcScheduleEndDate.ClientID %>").style.display = 'none';
            }
            else if (document.getElementById("<%=wmcScheduleEndDate.ClientID %>").style.display == 'none') {
                document.getElementById("<%=wmcScheduleEndDate.ClientID %>").style.display = 'block';
            }

        }

        function ToggeleDisplayScheduleRecurStartDate(controlId) {
            if (document.getElementById("<%=wmcScheduleRecurStartDate.ClientID %>").style.display == 'block') {
                document.getElementById("<%=wmcScheduleRecurStartDate.ClientID %>").style.display = 'none';
            }
            else if (document.getElementById("<%=wmcScheduleRecurStartDate.ClientID %>").style.display == 'none') {
                document.getElementById("<%=wmcScheduleRecurStartDate.ClientID %>").style.display = 'block';
            }

        }

        function ToggeleDisplayScheduleRecurEndDate(controlId) {
            if (document.getElementById("<%=wmcScheduleRecurEndDate.ClientID %>").style.display == 'block') {
                document.getElementById("<%=wmcScheduleRecurEndDate.ClientID %>").style.display = 'none';
            }
            else if (document.getElementById("<%=wmcScheduleRecurEndDate.ClientID %>").style.display == 'none') {
                document.getElementById("<%=wmcScheduleRecurEndDate.ClientID %>").style.display = 'block';
            }

        }

        //Compare dates
        function CompareDatesSchedule(startDateId, endDateId) {

            var objFromDate = document.getElementById("<%=txtScheduleStartDate.ClientID %>").value;
            var objToDate = document.getElementById("<%=txtScheduleEndDate.ClientID %>").value;

            if (objFromDate.trim() != "" && objToDate.trim() != "") {

                var date1 = new Date(objFromDate);
                var date2 = new Date(objToDate);


                if (date1 > date2) {
                    alert("Start date should be less than End Date");
                    document.getElementById(endDateId).value = "";
                    return false;
                }
            }
        }

        function CompareDatesScheduleRecur(startDateId, endDateId) {

            var objFromDate = document.getElementById("<%=txtScheduleRecurStartDate.ClientID %>").value;
            var objToDate = document.getElementById("<%=txtScheduleRecurEndDate.ClientID %>").value;

            if (objFromDate.trim() != "" && objToDate.trim() != "") {

                var date1 = new Date(objFromDate);
                var date2 = new Date(objToDate);


                if (date1 > date2) {
                    alert("Start date should be less than End Date");
                    document.getElementById(endDateId).value = "";
                    return false;
                }
            }
        }

        //End date
        function Schedule_set_end_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtScheduleEndDate.ClientID %>").focus();

            document.getElementById("<%=txtScheduleEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
            document.getElementById("<%=wmcScheduleEndDate.ClientID %>").style.display = 'none';

            //Comapre
            CompareDatesSchedule("<%=txtScheduleStartDate.ClientID %>", "<%=txtScheduleEndDate.ClientID %>");
        }

        // Schedule Recurrance start date
        function ScheduleRecurrance_set_start_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtScheduleRecurStartDate.ClientID %>").focus();

            document.getElementById("<%=txtScheduleRecurStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
            document.getElementById("<%=wmcScheduleRecurStartDate.ClientID %>").style.display = 'none';

            //Comapre
            CompareDatesScheduleRecur("<%=txtScheduleRecurStartDate.ClientID %>", "<%=txtScheduleRecurEndDate.ClientID %>");
        }

        //// Schedule Recurrance End date
        function ScheduleRecurrance_set_end_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtScheduleRecurEndDate.ClientID %>").focus();

            document.getElementById("<%=txtScheduleRecurEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
            document.getElementById("<%=wmcScheduleRecurEndDate.ClientID %>").style.display = 'none';

            //Comapre
            CompareDatesScheduleRecur("<%=txtScheduleRecurStartDate.ClientID %>", "<%=txtScheduleRecurEndDate.ClientID %>");
        }


        function CallPopUp(Title) {
            switch (Title) {
                case 'SEARCHMASTEREVENT':
                    parent.idSearchMasterEvent.click();
                    break;
                case 'VIEWSMASTEREVENT':
                    parent.idViewMasterEvent.click();
                    break;
                case 'OFFERSEARCH':
                    parent.idOfferSearch.click();
                    break;
                case 'VIEWEVENTSCHEDULE':
                    parent.idViewEventSchedule.click();
                    break;
                case 'VIEWEVENTSCHEDULESERIES':
                    parent.idViewEventScheduleSeries.click();
                    break;
            }

        }

        function showProgressBar() {
            parent.idProgressShow.click()
        }

        function hideProgressBar() {
            parent.idStopTimer.click()
        }


        $(document).ready(function () {
            document.getElementById("<%=CalendarViewmaster.ClientID %>").style.display = 'none';
            document.getElementById("<%=CalendarViewmaster1.ClientID %>").style.display = 'none';

        });

        function HideCalender() {

            document.getElementById("<%=CalendarViewmaster.ClientID %>").style.display = 'none';
            document.getElementById("<%=CalendarViewmaster1.ClientID %>").style.display = 'none';

        }


        function set_str_date1(sender, args) {

            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtStartDate.ClientID %>").focus();

            document.getElementById("<%=txtStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
            document.getElementById("<%=CalendarViewmaster.ClientID %>").style.display = 'none';
            CheckDate();
        }
        function set_str_date2(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtEndDate.ClientID %>").focus();

            document.getElementById("<%=txtEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
            document.getElementById("<%=CalendarViewmaster1.ClientID %>").style.display = 'none';
            CheckDate();
        }

        function CheckDate() {

            var objFromDate = document.getElementById("<%=txtStartDate.ClientID %>").value;
            var objToDate = document.getElementById("<%=txtEndDate.ClientID %>").value;

            if (objFromDate.trim() != "" && objToDate.trim() != "") {

                var date1 = new Date(objFromDate);
                var date2 = new Date(objToDate);


                if (date1 > date2) {
                    alert("Start date should be less than End Date");
                    document.getElementById("<%=txtEndDate.ClientID%>").value = "";
                    return false;
                }
            }
        }


        function AskConfirmation1() {

            if (document.getElementById("<%=CalendarViewmaster.ClientID %>").style.display == 'block') {
                document.getElementById("<%=CalendarViewmaster.ClientID %>").style.display = 'none';
            }
            else if (document.getElementById("<%=CalendarViewmaster.ClientID %>").style.display == 'none') {
                document.getElementById("<%=CalendarViewmaster.ClientID %>").style.display = 'block';
            }

        }
        function AskConfirmation2() {
            if (document.getElementById("<%=CalendarViewmaster1.ClientID %>").style.display == 'block') {
                document.getElementById("<%=CalendarViewmaster1.ClientID %>").style.display = 'none';
            }
            else if (document.getElementById("<%=CalendarViewmaster1.ClientID %>").style.display == 'none') {
                document.getElementById("<%=CalendarViewmaster1.ClientID %>").style.display = 'block';
            }

        }
        function ShowImagePreview(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#<%=ImagePreview.ClientID%>').prop('src', e.target.result)
                        .width(210)
                        .height(140);
                };
                reader.readAsDataURL(input.files[0]);
                }
        }
    </script>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="GoRight M4" style="padding-right: 1%">
        <asp:LinkButton runat="server" ID="lnkRefresh" CssClass="BlackIcon"><i class="fa fa-refresh" ></i></asp:LinkButton>
    </div>
    <div>
        <ig:WebDataGrid ID="MasterEventGrid" runat="server" Width="99%" Height="350px" border="0"
            CssClass="wordbreak" ShowHeader="true" cellpadding="0" StyleSetName="Default"
            initialdatabinddepth="-1" DataKeyFields="EventMasterID" key="EventMasterID" autogeneratebands="False"
            AutoGenerateColumns="False" EnableDataViewState="True">
            <Columns>
                <ig:BoundDataField DataFieldName="EventMasterID" Key="EventMasterID" Hidden="true">
                    <Header Text="ID"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="MasterEventName" Key="MasterEventName">
                    <Header Text="Name"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="MasterEventCode" Key="MasterEventCode">
                    <Header Text="Code"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy}">
                    <Header Text="Start Date"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" DataFormatString="{0:MM/dd/yyyy}">
                    <Header Text="End Date"></Header>
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="EventStatus" Key="EventStatus">
                    <Header Text="Status"></Header>
                </ig:BoundDataField>
            </Columns>
            <Behaviors>
                <ig:Sorting>
                </ig:Sorting>
                <ig:Activation Enabled="true" />
                <ig:Filtering EnableInheritance="True">
                </ig:Filtering>
                <ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" PageSize="15" FirstPageText="First"
                    LastPageText="Last">
                </ig:Paging>
                <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                </ig:Selection>
                <ig:ColumnResizing Enabled="true">
                </ig:ColumnResizing>
            </Behaviors>
            <EmptyRowsTemplate>
                <span>No Data Found</span>
            </EmptyRowsTemplate>
        </ig:WebDataGrid>
        <br />
        <div>
            <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
                <div class="GoRight">
                    <asp:Button ID="btnSearchEvent" runat="server" CssClass="btn small" Text="Search"
                        OnClick="btnSearchEvent_Click" />
                    <asp:Button ID="bgtnAdd" runat="server" CssClass="btn small" Text="Add" OnClick="bgtnAdd_Click" />
                    <asp:Button ID="btnView" runat="server" CssClass="btn small" Text="View" OnClick="btnView_Click" />
                </div>
            </asp:Panel>
        </div>
        <div style="clear: both;">
        </div>
        <%--<asp:UpdatePanel runat="server" ID="upPnlModalPopup">
            <ContentTemplate>--%>
        <div class="ig-dialog">
            <ig:WebDialogWindow ID="wdwMasterEvent" runat="server" Modal="True" WindowState="Hidden"
                Width="100%" InitialLocation="Centered">
                <ContentPane>
                    <Template>
                        <asp:Panel ID="pnlMasterEvent" runat="server">
                            <div style="clear: both;">
                                <br />
                            </div>
                            <div>
                                <div>
                                    <div class="GoLeft" style="width: 45%; padding-top: 2px;">
                                        <asp:Label ID="lblEventName" runat="server" Text="Master Event Name"></asp:Label>
                                        <asp:TextBox ID="txtEventName" Width="100%" TextMode="SingleLine" runat="server"
                                            CssClass="GoLeft W150"></asp:TextBox>
                                        <div class="GoLeft">
                                            <div class="GoLeft" style="width: 45%;">
                                                <asp:Label ID="lblStartDate" runat="server" Text="Start Date" CssClass="GoLeft" Style="width: 330px;"></asp:Label>
                                                <asp:TextBox ID="txtStartDate" Style="width: 80%;" runat="server" onkeypress="return false;"></asp:TextBox>
                                                <img id="imgStartDate" runat="server" onclick="javascript:AskConfirmation1();" src="~/Images/calendar_icon.png"
                                                    style="width: 20px; height: 20px; vertical-align: top;" />
                                                <ig:WebMonthCalendar ID="CalendarViewmaster" runat="server" ChangeMonthToDateClicked="true"
                                                    CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                    StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;">
                                                    <ClientEvents SelectionChanged="set_str_date1" />
                                                </ig:WebMonthCalendar>
                                            </div>
                                            <div class="GoLeft" style="width: 45%;">
                                                <asp:UpdatePanel ID="upPnlEndDate" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                    <ContentTemplate>
                                                        <asp:Label ID="lblEndDate" runat="server" Text="End Date" CssClass="GoLeft" Style="width: 330px;"></asp:Label>
                                                        <asp:TextBox ID="txtEndDate" Style="width: 80%" class="SepecificPnlTextBox" onkeypress="return false;"
                                                            runat="server" AutoPostBack="true"></asp:TextBox>
                                                        <img id="imgEndDate" runat="server" onclick="javascript:AskConfirmation2();" src="~/Images/calendar_icon.png"
                                                            style="width: 20px; height: 20px; vertical-align: top;" />
                                                        <ig:WebMonthCalendar ID="CalendarViewmaster1" runat="server" ChangeMonthToDateClicked="true"
                                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                            StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;">
                                                            <ClientEvents SelectionChanged="set_str_date2" />
                                                        </ig:WebMonthCalendar>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <asp:Label ID="lblEventDesc" runat="server" Text="Description" CssClass="GoLeft"></asp:Label>
                                        <asp:TextBox ID="txtEventDesc" TextMode="MultiLine" runat="server" CssClass="GoLeft"
                                            Height="20%" Width="280px"></asp:TextBox>
                                    </div>
                                    <div class="GoRight" style="width: 50%; padding-left: 5%">
                                        <table>
                                            <tr>
                                                <td style="width: 50%;">
                                                    <asp:Label ID="lblMasterEventCode" runat="server" Text="Master Event Code"></asp:Label>
                                                    <asp:TextBox ID="txtMasterEventCode" runat="server"></asp:TextBox>
                                                </td>
                                                <td style="width: 50%;">
                                                    <asp:Label ID="lblDdlStatus" runat="server" Text="Status"></asp:Label>
                                                    <asp:DropDownList ID="ddlStatus" Width="80%" runat="server">
                                                        <asp:ListItem Selected="True" Value="0">New</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 30%;">
                                                    Offer Level
                                                    <asp:RadioButton ID="rdMasterEvent" runat="server" Text="Master Event" TextAlign="Right"
                                                        GroupName="MasterEvent" Width="100%" />
                                                    <asp:RadioButton ID="rdEventSchedule" runat="server" Text="Event Schedule" TextAlign="Right"
                                                        GroupName="MasterEvent" Width="100%" />
                                                    <asp:RadioButton ID="rdBlock" runat="server" Text="Block" TextAlign="Right" GroupName="MasterEvent"
                                                        Width="100%" />
                                                </td>
                                                <td>
                                                    <asp:Label Text="Offer" runat="server"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtRdMasterEvent" runat="server" Width="70px"> </asp:TextBox>
                                                    <asp:Button ID="btnAddChange" OnClientClick="HideCalender();" BorderStyle="None"
                                                        Height="22px" CssClass="btn" runat="server" Text="Add/Change" OnClick="btnAddChange_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                            </div>
                            <div id="divHiraricalGrid" runat="server">
                                <asp:UpdatePanel ID="UpdVerticalSlice" runat="server">
                                    <ContentTemplate>
                                        <ig:WebHierarchicalDataGrid ID="whdgEventScheduleGrid" runat="server" Width="100%"
                                            InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                            DataKeyFields="BlockID" Key="BlockID" OnRowUpdating="whdgEventScheduleGrid_RowUpdating"
                                            OnRowAdding="whdgEventScheduleGrid_RowAdding" OnRowsDeleting="whdgEventScheduleGrid_RowDeleting"
                                            StyleSetName="Default" OnPageIndexChanged="whdgEventScheduleGrid_PageIndexChanged">
                                            <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                                                SlideOpenDuration="300" />
                                            <Columns>
                                                <ig:BoundDataField Key="BlockID" Hidden="true" DataFieldName="BlockID">
                                                    <Header Text="Block ID"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField Key="MasterEventId" Hidden="true" DataFieldName="MasterEventId">
                                                    <Header Text="Master Event Id"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField Key="EventName" Width="100px" DataFieldName="EventName">
                                                    <Header Text="Event Name"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField Key="EventType" DataFieldName="EventType">
                                                    <Header Text="Event Type"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField Key="Property" Width="70px" DataFieldName="Property">
                                                    <Header Text="Property"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField Key="StartDateTime" DataFormatString="{0:MM/dd/yyyy h:mm tt}"
                                                    DataFieldName="StartDateTime">
                                                    <Header Text="Start Date/Time"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField Key="EndDateTime" DataFormatString="{0:MM/dd/yyyy h:mm tt}" DataFieldName="EndDateTime">
                                                    <Header Text="End Date/Time"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField Key="Recur" Width="50px" DataFieldName="Recur">
                                                    <Header Text="Recur?"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField Key="Status" Width="70px" DataFieldName="Status">
                                                    <Header Text="Status"></Header>
                                                </ig:BoundDataField>
                                                <ig:TemplateDataField Key="EditItem" Width="40px">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteParentRow(); return false;"
                                                            ImageUrl="~/Images/buttonAdd.png" />
                                                        <asp:HiddenField runat="server" ID="hdnParent" Value='<%# Eval("MasterEventId") %>' />
                                                    </ItemTemplate>
                                                </ig:TemplateDataField>
                                            </Columns>
                                            <Bands>
                                                <ig:Band DataKeyFields="BlockID" Key="BlockID" DataMember="BlockTable" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <ig:BoundDataField DataFieldName="BlockID" Hidden="true" Key="BlockID">
                                                            <Header Text="Block ID"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField Key="BlockName" DataFieldName="BlockName">
                                                            <Header Text="Block Name"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField Key="BlockCount" DataFieldName="BlockCount" Hidden="false">
                                                            <Header Text="Block Count" />
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField Key="BlockOverage" DataFieldName="BlockOverage" Hidden="false">
                                                            <Header Text="Block Overage" />
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField Key="Offer" DataFieldName="Offer" Hidden="false">
                                                            <Header Text="Offer" />
                                                        </ig:BoundDataField>
                                                        <ig:TemplateDataField Key="EditChild">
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
                                                        <%--<ig:CellEditing Enabled="true" EditModeActions-EnableF2="true">
                                                            <ColumnSettings>
                                                                <ig:EditingColumnSetting ColumnKey="BlockID" ReadOnly="true" />
                                                              
                                                            </ColumnSettings>
                                                        </ig:CellEditing>--%>
                                                        <ig:RowDeleting EnableInheritance="true" />
                                                        <%-- <ig:RowAdding Alignment="Top" EnableInheritance="true">
                                                            <ColumnSettings>
                                                                <ig:RowAddingColumnSetting ColumnKey="BlockID" ReadOnly="true" />
                                                               
                                                            </ColumnSettings>
                                                        </ig:RowAdding>--%>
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
                                <script type="text/javascript" language="javascript">
                                    function DeleteParentRow() {

                                        var dialog = $find("<%= this.wdwEventBlock.ClientID %>");
                                        dialog.show();


                                        var grid = $find('<%= this.whdgEventScheduleGrid.ClientID %>');
                                        var gridRows = grid.get_gridView().get_rows();

                                        var selectedRows = grid.get_gridView().get_behaviors().get_selection().get_selectedRows();
                                        for (var i = selectedRows.get_length() - 1; i >= 0; i--) {
                                            var row = selectedRows.getItem(i);
                                            gridRows.remove(row);
                                        }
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
                                </script>
                            </div>
                            <div style="clear: both">
                                <asp:HiddenField runat="server" ID="hdnMasterEventId" />
                                <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>

                            </div>
                            <div>
                                <asp:Panel ID="Panel1" runat="server" CssClass="NewLine">
                                    <div class="GoLeft">
                                        <asp:Button ID="btnEventPhotos" runat="server" CssClass="btn small" Text="Event Photos"
                                            OnClick="btnEventPhotos_Click" />
                                    </div>
                                    <div class="GoRight">
                                        <asp:Button ID="btnAddSchedule" runat="server" CssClass="btn small" Text="Add Schedule"
                                            OnClick="btnAddSchedule_Click" />
                                        <asp:Button ID="btnCancel" runat="server" OnClick="btnCancel_Click" CssClass="btn small"
                                            Text="Cancel" />
                                        <asp:Button ID="btnSave" runat="server" CssClass="btn small" Text="Save" OnClick="btnSave_Click" />
                                    </div>
                                </asp:Panel>
                            </div>
                        </asp:Panel>
                    </Template>
                </ContentPane>
                <Header CaptionText="Master Event - New" BackColor="#001F5F">
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
            </ig:WebDialogWindow>
        </div>
        <%--</ContentTemplate>
        </asp:UpdatePanel>--%>
        <div style="clear: both;">
        </div>
        <div class="ig-EventPhotos" id="divEventPhotos">
            <div class="ig-EventPhotos">
                <ig:WebDialogWindow ID="wdwEventPhotos" runat="server" Modal="True" WindowState="Hidden"
                    InitialLocation="Centered">
                    <ContentPane>
                        <Template>
                            <asp:Panel ID="pnlEventPhotos" runat="server">
                                <asp:Panel ID="pnlOfferTypes" runat="server" CssClass="WFullT" Style="margin-bottom: 10px;">
                                    <asp:Panel ID="pnlEvent" runat="server" CssClass="GoLeft W200 " DefaultButton="btnApplyFilter">
                                        <div class="SubHeader RevColor H26">
                                            <span class="GoLeft">Event Photo</span>
                                            <asp:UpdatePanel ID="upPnlAddPhoto" runat="server">
                                                <ContentTemplate>
                                                    <asp:ImageButton ID="btnAddPhoto" runat="server" AlternateText="Add" CssClass="GoRight"
                                                        ImageUrl="~/Images/AddEvent.png" ToolTip="Add Tier Commission" OnClick="btnAddPhoto_Click" />
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="btnAddPhoto" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="RevColor" style="padding: 5px;">
                                            <asp:TextBox ID="txtFilter" runat="server" CssClass="W200" Style="width: 160px;"></asp:TextBox>
                                            <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                                                ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px;"
                                                OnClick="btnApplyFilter_Click" />
                                        </div>
                                        <asp:ListBox ID="lstType" runat="server" CssClass="W200" Width="200px" AutoPostBack="True"
                                            Style="height: 200px; border-top: none;" OnSelectedIndexChanged="lstType_SelectedIndexChanged">
                                        </asp:ListBox>
                                        <div class="RevColor" style="padding: 5px;">
                                            <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" Style="margin-left: 20px;
                                                margin-right: 10px;" OnClick="btnActive_Click">Active</asp:LinkButton>|
                                            <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON" Style="margin-left: 10px;
                                                margin-right: 10px;" OnClick="btnInactive_Click">Inactive</asp:LinkButton>|
                                            <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" Style="margin-left: 10px;
                                                margin-right: 10px;" OnClick="btnAll_Click">All</asp:LinkButton>
                                        </div>
                                        <asp:HiddenField ID="hidActiveFilter" runat="server" />
                                        <asp:HiddenField ID="hdnLetterTemplateId" runat="server" />
                                    </asp:Panel>
                                    <asp:UpdatePanel ID="uppnlPhotoDetails" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlEventPhotoseDetail" runat="server" CssClass="GoLeft">
                                                <div class="SubHeader RevColor" style="height: 20px;">
                                                    <span class="GoLeft">Event Photo Details</span> <span></span>
                                                </div>
                                                <asp:Panel ID="pnlInnerTypeDetail" runat="server">
                                                    <div style="margin-left: 2%;">
                                                        <table style="margin-top: 15px;">
                                                            <tr>
                                                                <td valign="top" style="padding-bottom: 10px;">
                                                                    <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtName" runat="server" CssClass="W200" MaxLength="30" Width="200px"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-left: 20px; padding-bottom: 10px;">
                                                                    <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="padding-bottom: 10px;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text="Description:"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtDescription" runat="server" Width="200px" Height="70px" TextMode="MultiLine"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="padding-bottom: 10px;">
                                                                    <asp:Label ID="lblUploadFile" runat="server" Text="Upload File:"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:FileUpload ID="flUpload" Width="200px" runat="server" onchange="ShowImagePreview(this);" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="padding-bottom: 10px;">
                                                                </td>
                                                                <td>
                                                                    File in Use [<asp:Label ID="lblfileName" Text="File Name" runat="server"></asp:Label>]
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblPreview" runat="server" Text="Preview"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Image runat="server" ID="ImagePreview" Height="164px" Width="190px" />
                                                                </td>
                                                                <td>
                                                                    <asp:Button ID="btnOpenFile" runat="server" Visible="true" Text="Open File" CssClass="btn small " />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="Panel2" runat="server" CssClass="NewLine">
                                                                <div class="GoRight">
                                                                    <br />
                                                                    <asp:Button ID="btnPhotosCancel" runat="server" Text="Cancel" OnClick="btnPhotosCancel_Click"
                                                                        CssClass="btn small " />
                                                                    <asp:Button ID="btnPhotosSave" runat="server" Visible="true" Text="Save" OnClick="btnPhotosSave_Click"
                                                                        CssClass=" btn small" />
                                                                </div>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:PostBackTrigger ControlID="btnPhotosSave" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                    <div class="NewLine H10">
                                                    </div>
                                                    <asp:Label ID="lblErrorMsg" runat="server" CssClass="GoLeft error"></asp:Label>
                                                    <asp:HiddenField runat="server" ID="hdnPhotoId"/>
                                                </asp:Panel>
                                            </asp:Panel>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="btnAddPhoto" />
                                            <asp:PostBackTrigger ControlID="btnPhotosCancel" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </asp:Panel>
                            </asp:Panel>
                        </Template>
                    </ContentPane>
                    <Header CaptionText="Event Photos" BackColor="#001F5F">
                    </Header>
                    <AutoPostBackFlags WindowStateChange="On" />
                </ig:WebDialogWindow>
            </div>
        </div>
        <div id="dvOfferSearch" class="ig-dialog">
            <div>
                <ig:WebDialogWindow ID="wdwOfferSearch" runat="server" Modal="True" WindowState="Hidden"
                    Height="100%" Width="50%" InitialLocation="Centered">
                    <ContentPane>
                        <Template>
                            <uc1:ucEventOfferSearch runat="server" ID="ucEventOfferSearch" />
                        </Template>
                    </ContentPane>
                    <Header CaptionText="Offer Search" BackColor="#001F5F">
                    </Header>
                    <AutoPostBackFlags WindowStateChange="On" />
                </ig:WebDialogWindow>
            </div>
        </div>
        <div id="dvEventBlock" class="ig-EventBlockDialog">
            <div>
                <ig:WebDialogWindow ID="wdwEventBlock" runat="server" Modal="True" WindowState="Hidden"
                    InitialLocation="Centered">
                    <ContentPane>
                        <Template>
                            <div style="width: 100% ! important">
                                <div style="clear: both;">
                                    &nbsp;
                                </div>
                            </div>
                            <div>
                                <uc1:ucEventBlock runat="server" ID="ucEventBlock" />
                            </div>
                        </Template>
                    </ContentPane>
                    <Header CaptionText="Event Block-New">
                    </Header>
                    <AutoPostBackFlags WindowStateChange="On" />
                </ig:WebDialogWindow>
            </div>
        </div>
    <div class="ig-ViewEvent" id="divAddSchedule">
        <ig:WebDialogWindow ID="wdwAddSchedule" runat="server" Modal="True" WindowState="Hidden"
            InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <asp:Panel ID="pnlAddEventSchedule" runat="server">
                        <div style="width: 100%">
                            <div class="NewLine">
                                <div class="GoLeft" style="width: 50%;">
                                    <asp:Label ID="lblScheduleMasterEventName" runat="server" Text="Master Event Name:"
                                        CssClass="GoLeft" Style="width: 35%;"></asp:Label>
                                    <asp:TextBox ID="txtScheduleMasterEventName" TextMode="SingleLine" runat="server"
                                        CssClass="GoLeft" Style="width: 55%;"></asp:TextBox>
                                </div>
                                <div class="GoRight" style="width: 50%;">
                                    <asp:Label ID="lblScheduleMasterEventCode" runat="server" Text="Master Event Code:"
                                        CssClass="GoLeft" Style="width: 35%;"></asp:Label>
                                    <asp:TextBox ID="txtScheduleMasterEventCode" TextMode="SingleLine" runat="server"
                                        CssClass="GoLeft" Style="width: 55%;"></asp:TextBox>
                                </div>
                                <div class="GoLeft" style="width: 100%;">
                                    <div class="GoLeft" style="width: 87%;">
                                        <asp:Label ID="lblScheduleEventName" runat="server" Text="Event Name:" CssClass="GoLeft"
                                            Style="width: 20%;"></asp:Label>
                                        <asp:TextBox ID="txtScheduleEventName" TextMode="SingleLine" runat="server" CssClass="GoLeft"
                                            Style="width: 76%;"></asp:TextBox>
                                    </div>
                                    <div class="GoRight" style="width: 13%;">
                                        <asp:CheckBox ID="chkIsEventActive" runat="server" CssClass="GoLeft" Text="Active"
                                            Style="width: 90%;" Checked="true"></asp:CheckBox>
                                    </div>
                                </div>
                                <div class="GoLeft" style="width: 100%;">
                                    <div class="GoLeft" style="width: 50%;">
                                        <asp:Label ID="lblScheduleEventType" runat="server" Text="Event Type:" CssClass="GoLeft"
                                            Style="width: 35%;"></asp:Label>
                                        <asp:DropDownList ID="ddlScheduleEventType" runat="server" CssClass="GoLeft" Style="width: 55%;">
                                            <asp:ListItem Selected="True" Text="Select" Value=""></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="GoRight" style="width: 50%;">
                                        <asp:Label ID="lblScheduleHost" runat="server" Text="Host:" CssClass="GoLeft" Style="width: 35%;"></asp:Label>
                                        <asp:TextBox ID="txtScheduleHost" TextMode="SingleLine" runat="server" CssClass="GoLeft"
                                            Style="width: 55%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="GoLeft" style="width: 100%;">
                                    <div class="GoLeft" style="width: 50%;">
                                        <asp:Label ID="lblScheduleProperty" runat="server" Text="Property:" CssClass="GoLeft"
                                            Style="width: 35%;"></asp:Label>
                                        <asp:ListBox ID="lbcheduleProperty" runat="server" CssClass="GoLeft" Style="width: 55%;"
                                            SelectionMode="Multiple">
                                            <asp:ListItem Selected="True" Text="Select (one or more)" Value=""></asp:ListItem>
                                        </asp:ListBox>
                                    </div>
                                    <div class="GoRight" style="width: 50%;">
                                        <div class="GoLeft" style="width: 67%;">
                                            <asp:Label ID="lblScheduleOffer" runat="server" Text="Offer:" CssClass="GoLeft" Style="width: 53%;"></asp:Label>
                                            <asp:TextBox ID="TextBox2" TextMode="SingleLine" runat="server" CssClass="GoLeft"
                                                Style="width: 44%;"></asp:TextBox>
                                        </div>
                                        <div class="GoRight" style="width: 33%;">
                                            <asp:Button ID="btnScheduleAddOffer" runat="server" CssClass="btn small" Text="Add/Change"
                                                Style="width: 69px;" OnClientClick="CallPopUp('OFFERSEARCH');" />
                                        </div>
                                    </div>
                                </div>
                                <div class="GoLeft" style="width: 100%;">
                                    <asp:Label ID="lblScheduleDescription" runat="server" Text="Description" CssClass="GoLeft"
                                        Style="width: 17%;"></asp:Label>
                                    <asp:TextBox ID="txtScheduleDescription" TextMode="MultiLine" runat="server" CssClass="GoLeft"
                                        Style="width: 76%;" Height="20%" Width="279px"></asp:TextBox>
                                </div>
                                <div class="GoLeft" style="width: 100%;">
                                    <asp:Label ID="lblScheduleBuilder" runat="server" Text="Event Schedule Builder" CssClass="GoLeft"
                                        Style="width: 30%;"></asp:Label>
                                </div>
                                <table width="100%">
                                    <tr>
                                        <td style="padding-left: 5%">
                                            <asp:RadioButton ID="rdbtnSpecificDate" Text="Specific Date" runat="server" />
                                        </td>
                                        <td width="250px">
                                            <asp:Label ID="lblScheduleStartDate" runat="server" Text="Start Date" CssClass="GoLeft"></asp:Label>
                                            <asp:TextBox ID="txtScheduleStartDate" Width="100px" runat="server" onkeypress="return false;"></asp:TextBox>
                                            <img id="imgScheduleStartDate" runat="server" onclick="javascript:ToggeleDisplayScheduleStartDate('<%#wmcScheduleStartDate.ClientID%>');"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle;" />
                                            <ig:WebMonthCalendar ID="wmcScheduleStartDate" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" SWidth="100px" Style="z-index: 9999999; position: absolute;">
                                                <ClientEvents SelectionChanged="Schedule_set_str_date" />
                                            </ig:WebMonthCalendar>
                                        </td>
                                        <td width="200px">
                                            <div class='input_groupaddone' style="width: 195px">
                                                <asp:Label ID="lblScheduleStartTime" runat="server" Style="width: 30%; padding-top: 3%;"
                                                    Text="Start Time"></asp:Label>
                                                <asp:TextBox ID="txtStartScheduletime" CssClass="time start" runat="server" Width="128px"
                                                    Height="23px" Style="text-align: left"></asp:TextBox>
                                                <i class="fa fa-clock-o fa-2x"></i>
                                        </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblScheduleEndDate" runat="server" Text="End Date" CssClass="GoLeft"></asp:Label>
                                            <asp:TextBox ID="txtScheduleEndDate" Style="width: 100px;" runat="server" onkeypress="return false;"></asp:TextBox>
                                            <img id="imgScheduleEndDate" runat="server" onclick="javascript:ToggeleDisplayScheduleEndDate('<%=wmcScheduleEndDate.ClientID %>');"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle;" />
                                            <ig:WebMonthCalendar ID="wmcScheduleEndDate" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" SWidth="100px" Style="z-index: 999999; position: absolute;">
                                                <ClientEvents SelectionChanged="Schedule_set_end_date" />
                                            </ig:WebMonthCalendar>
                                        </td>
                                        <td>
                                            <div class='input_groupaddone' style="width: 195px">
                                                <asp:Label ID="lblScheduleEndTime" runat="server" Text="End Time" Style="width: 30%;"></asp:Label>
                                                <asp:TextBox ID="txtScheduleEndTime" CssClass="time end" runat="server" Width="133px" Height="23px"
                                                    Style="text-align: left" />
                                                <i class="fa fa-clock-o fa-2x"></i>
                                </div>
                                        </td>
                                    </tr>
                                </table>
                                <div class="GoLeft" style="width: 100%; padding-left: 5%">
                                    <div class="GoLeft" style="width: 20%;">
                                        <asp:RadioButton ID="rdBtnScheduleWeekly" runat="server" Text="Weekly:" CssClass="GoLeft"
                                            Style="width: 80%;" GroupName="EventScheduleOptions"></asp:RadioButton>
                                    </div>
                                    <div class="GoRight" style="width: 80%;">
                                        <asp:CheckBoxList ID="chkLstScheduleWekDays" runat="server" CssClass="GoLeft" Style="width: 98%;"
                                            RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Mon" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Tue" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Wed" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="Thur" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="Fri" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="Sat" Value="6"></asp:ListItem>
                                            <asp:ListItem Text="Sun" Value="7"></asp:ListItem>
                                        </asp:CheckBoxList>
                                        <%--<div class="GoLeft" style="width: 50%;">
                                                    <asp:Label ID="Label2" runat="server" Text="Start Time" CssClass="GoLeft"
                                                    Style="width: 53%;"></asp:Label>
                                                    <asp:TextBox ID="TextBox4" class="SepecificPnlTextBox" onkeydown="return false;" onkeypress="return false;"
                                                                    runat="server"></asp:TextBox>
                                                </div>--%>
                                    </div>
                                </div>
                                <div class="GoLeft" style="width: 100%; margin-top: 10px; padding-left: 5%">
                                    <div class="GoLeft" style="width: 20%;">
                                        <asp:RadioButton ID="rdBtnScheduleMonthly" runat="server" Text="Monthly" CssClass="GoLeft"
                                            Style="width: 80%;" GroupName="EventScheduleOptions"></asp:RadioButton>
                                    </div>
                                    <div>
                                        <div>
                                            <asp:DropDownList ID="ddlScheduleDaysOfMonth" runat="server" CssClass="GoLeft" Width="15%">
                                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                                <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                                <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                                <asp:ListItem Text="8" Value="8"></asp:ListItem>
                                                <asp:ListItem Text="9" Value="9"></asp:ListItem>
                                                <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                                <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                                <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                                <asp:ListItem Text="13" Value="13"></asp:ListItem>
                                                <asp:ListItem Text="14" Value="14"></asp:ListItem>
                                                <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                <asp:ListItem Text="16" Value="16"></asp:ListItem>
                                                <asp:ListItem Text="17" Value="17"></asp:ListItem>
                                                <asp:ListItem Text="18" Value="18"></asp:ListItem>
                                                <asp:ListItem Text="19" Value="19"></asp:ListItem>
                                                <asp:ListItem Text="20" Value="20"></asp:ListItem>
                                                <asp:ListItem Text="21" Value="21"></asp:ListItem>
                                                <asp:ListItem Text="22" Value="22"></asp:ListItem>
                                                <asp:ListItem Text="23" Value="23"></asp:ListItem>
                                                <asp:ListItem Text="24" Value="24"></asp:ListItem>
                                                <asp:ListItem Text="25" Value="25"></asp:ListItem>
                                                <asp:ListItem Text="26" Value="26"></asp:ListItem>
                                                <asp:ListItem Text="27" Value="27"></asp:ListItem>
                                                <asp:ListItem Text="28" Value="28"></asp:ListItem>
                                                <asp:ListItem Text="29" Value="29"></asp:ListItem>
                                                <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                <asp:ListItem Text="31" Value="31"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblScheduleDaysOfMonth" runat="server" Text="Day of Month"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <div class="GoLeft" style="width: 100%; padding-left: 5%">
                                    <div class="GoLeft" style="width: 20%;">
                                        <asp:RadioButton ID="rdBtnScheduleYearly" runat="server" Text="Yearly" CssClass="GoLeft"
                                            Style="width: 80%;" GroupName="EventScheduleOptions"></asp:RadioButton>
                                    </div>
                                    <div class="GoRight" style="width: 80%;">
                                        <div class="GoLeft" style="width: 30%;">
                                            <asp:DropDownList ID="ddlScheduleMonthsOfYear" runat="server" CssClass="GoLeft" Style="width: 50%;">
                                                <asp:ListItem Text="Jan" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Feb" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="Mar" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="Apr" Value="4"></asp:ListItem>
                                                <asp:ListItem Text="May" Value="5"></asp:ListItem>
                                                <asp:ListItem Text="Jun" Value="6"></asp:ListItem>
                                                <asp:ListItem Text="Jul" Value="7"></asp:ListItem>
                                                <asp:ListItem Text="Aug" Value="8"></asp:ListItem>
                                                <asp:ListItem Text="Sep" Value="9"></asp:ListItem>
                                                <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                                                <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                                                <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Label ID="lblSchudleMonth" runat="server" Text="Month" CssClass="GoRight" Style="width: 23%;"></asp:Label>
                                        </div>
                                        <div class="GoRight" style="width: 65%;">
                                            <div class="GoLeft" style="width: 100%;">
                                                <asp:DropDownList ID="ddlScheduleDaysOfMonthOfYear" runat="server" CssClass="GoLeft"
                                                    Style="width: 20%;">
                                                    <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                                    <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                                    <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                                    <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                                    <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                                    <asp:ListItem Text="8" Value="8"></asp:ListItem>
                                                    <asp:ListItem Text="9" Value="9"></asp:ListItem>
                                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                                    <asp:ListItem Text="13" Value="13"></asp:ListItem>
                                                    <asp:ListItem Text="14" Value="14"></asp:ListItem>
                                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                                    <asp:ListItem Text="16" Value="16"></asp:ListItem>
                                                    <asp:ListItem Text="17" Value="17"></asp:ListItem>
                                                    <asp:ListItem Text="18" Value="18"></asp:ListItem>
                                                    <asp:ListItem Text="19" Value="19"></asp:ListItem>
                                                    <asp:ListItem Text="20" Value="20"></asp:ListItem>
                                                    <asp:ListItem Text="21" Value="21"></asp:ListItem>
                                                    <asp:ListItem Text="22" Value="22"></asp:ListItem>
                                                    <asp:ListItem Text="23" Value="23"></asp:ListItem>
                                                    <asp:ListItem Text="24" Value="24"></asp:ListItem>
                                                    <asp:ListItem Text="25" Value="25"></asp:ListItem>
                                                    <asp:ListItem Text="26" Value="26"></asp:ListItem>
                                                    <asp:ListItem Text="27" Value="27"></asp:ListItem>
                                                    <asp:ListItem Text="28" Value="28"></asp:ListItem>
                                                    <asp:ListItem Text="29" Value="29"></asp:ListItem>
                                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                                    <asp:ListItem Text="31" Value="31"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Label ID="lblDay" runat="server" Text="Day" CssClass="GoRight" Style="width: 67%;"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="GoLeft" style="width: 100%; padding-left: 5%">
                                    <div class="GoLeft" style="width: 16%;">
                                        <asp:Label ID="lblScheduleRecurranceDate" runat="server" Text="Recurrence Dates"
                                            CssClass="GoLeft" Style="width: 95%;"></asp:Label>
                                    </div>
                                    <div class="GoRight" style="width: 80%;">
                                        <div class="GoLeft" style="width: 42%;">
                                            <asp:Label ID="lblScheduleRecrStartDate" runat="server" Text="Start Date:" CssClass="GoLeft"
                                                Style="width: 25%;"></asp:Label>
                                            <asp:TextBox ID="txtScheduleRecurStartDate" Style="width: 50%;" runat="server" onkeypress="return false;"></asp:TextBox>
                                            <img id="imgScheduleRecurStartDate" runat="server" onclick="javascript:ToggeleDisplayScheduleRecurStartDate('<%=wmcScheduleRecurStartDate.ClientID %>');"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle;" />
                                            <ig:WebMonthCalendar ID="wmcScheduleRecurStartDate" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" SWidth="100px" Style="z-index: 999999; position: absolute;
                                                margin-top: -31%; margin-left: 3%;">
                                                <ClientEvents SelectionChanged="ScheduleRecurrance_set_start_date" />
                                            </ig:WebMonthCalendar>
                                        </div>
                                        <div class="GoRight" style="width: 58%;">
                                            <asp:RadioButton ID="rdBtnScheduleRecurEndBy" runat="server" Text="End By:" CssClass="GoLeft"
                                                GroupName="ScheduleRecurranceGroup" Style="width: 32%;"></asp:RadioButton>
                                            <asp:TextBox ID="txtScheduleRecurEndDate" Style="width: 42%;" runat="server" onkeypress="return false;"></asp:TextBox>
                                            <img id="imgScheduleRecurEndDate" runat="server" onclick="javascript:ToggeleDisplayScheduleRecurEndDate('<%=wmcScheduleRecurEndDate.ClientID %>');"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle;" />
                                            <ig:WebMonthCalendar ID="wmcScheduleRecurEndDate" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" SWidth="100px" Style="z-index: 999999; position: absolute;
                                                margin-top: -31%; margin-left: 12%;">
                                                <ClientEvents SelectionChanged="ScheduleRecurrance_set_end_date" />
                                            </ig:WebMonthCalendar>
                                        </div>
                                    </div>
                                </div>
                                <div class="GoLeft" style="width: 100%; margin-bottom: 10px; padding-left: 5%">
                                    <div class="GoLeft" style="width: 42%;">
                                    </div>
                                    <div class="GoRight" style="width: 58%;">
                                        <div class="GoLeft" style="width: 13%;">
                                        </div>
                                        <div class="GoRight" style="width: 80%;">
                                            <asp:RadioButton ID="rdBtnScheduleRecurOccurrences" runat="server" Text="Occurrences:"
                                                CssClass="GoLeft" GroupName="ScheduleRecurranceGroup" Style="width: 33%;"></asp:RadioButton>
                                            <asp:TextBox ID="txtScheduleRecurOccurrences" Style="width: 41%;" runat="server"
                                                TextMode="Number"></asp:TextBox>
                                        </div>
                                            </div>
                                        </div>
                                <table style="width: 100%">
                                    <tr>
                                        <td style="padding-left: 5%">
                                            <asp:Label ID="lblScheduleRecurTime" runat="server" Text="Recurrence Times"></asp:Label>
                                        </td>
                                        <td>
                                            <div class='input_groupaddone' style="width: 155px;">
                                                <asp:Label ID="lblScheduleRecurStartTime" runat="server" Text="Start Time"></asp:Label>
                                                <asp:TextBox ID="txtScheduleRecurStartTime" CssClass="time start" runat="server"
                                                    Width="90px" Height="24px" Style="text-align: left"></asp:TextBox>
                                                <i class="fa fa-clock-o fa-2x"></i>
                                    </div>
                                        </td>
                                        <td>
                                            <div class='input_groupaddone' style="width: 150px;">
                                                <asp:Label ID="lblScheduleRecurEndTime" runat="server" Text="End Time"></asp:Label>
                                                <asp:TextBox ID="txtScheduleRecurEndTime" CssClass="time end" runat="server" Width="85px"
                                                    Height="24px" Style="text-align: left" />
                                                <i class="fa fa-clock-o fa-2x"></i>
                                </div>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblScheduleRecurNights" runat="server" Text="# of Nights:"></asp:Label>
                                            <asp:TextBox ID="txtScheduleRecurNights" Style="width: 20%;" runat="server" TextMode="Number"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                                <div class="GoLeft" style="width: 100%; margin-top: 10px; padding-left: 5%">
                                    <div class="GoLeft" style="width: 25%;">
                                        <asp:CheckBox ID="chkScheduleIsAddInterval" runat="server" Text="Add Interval" CssClass="GoLeft"
                                            Style="width: 53%;"></asp:CheckBox>
                                    </div>
                                </div>
                                <table width="100%">
                                    <tr>
                                        <td width="20%">
                                        </td>
                                        <td>
                                            Block Name
                                        </td>
                                        <td>
                                            Minutes
                                        </td>
                                        <td>
                                            Occurrences
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtScheduleIntervalBlockName" Width="200px" TextMode="SingleLine"
                                                runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtScheduleIntervalMinutes" Width="70px" TextMode="SingleLine" runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtScheduleIntervalOccurrences" Width="70px" TextMode="SingleLine"
                                                runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                                <table width="100%">
                                    <tr>
                                        <td width="20%">
                                        </td>
                                        <td>
                                            Block Count
                                        </td>
                                        <td>
                                            Block Overage
                                        </td>
                                        <td>
                                        </td>
                                        <td>
                                            Offer
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtScheduleIntervalBlockCount" Width="70%" TextMode="SingleLine"
                                                runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtScheduleIntervalBlockOverage" Width="70%" TextMode="SingleLine"
                                                runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="DropDownList1" D="ddlScheduleIntervalBlockOverage" runat="server">
                                                <asp:ListItem Text="Select" Value=""></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtScheduleIntervalOffer" Width="37%" Height="19px" TextMode="SingleLine"
                                                runat="server"></asp:TextBox>
                                            <asp:Button ID="btnScheduleIntervalOffer" runat="server" CssClass="btn small" Text="Add/Change"
                                                OnClientClick="CallPopUp('OFFERSEARCH');" />
                                        </td>
                                    </tr>
                                </table>
                                <div class="GoRight">
                                    <asp:Button runat="server" Text="Save" CssClass="btn small" ID="btnSaveSchedule" />
                                    <asp:Button ID="btnCancelSchedule" runat="server" Text="Cancel" CssClass="btn small"
                                        OnClick="btnCancelAddSchedule_Click" />
                                </div>
                                <%--  </div>--%>
                            </div>
                        </div>
                    </asp:Panel>
                </Template>
            </ContentPane>
            <Header CaptionText="Event Schedule - New" BackColor="#001F5F">
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
    </form>
</body>
</html>
