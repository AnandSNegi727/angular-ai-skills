<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageAwardInventory.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageAwardInventory" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <script language="javascript" type="text/javascript">

        function AskConfirmation3() {
            if (document.getElementById('<%= untilCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= untilCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= untilCalendarView.ClientID%>').style.display = 'block';
            }

        }
        function set_str_date3(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtUntilDate.ClientID %>').focus();
            document.getElementById('<%=txtUntilDate.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=untilCalendarView.ClientID%>').style.display = 'none';
        }

        function AskConfirmation2() {
            if (document.getElementById('<%= frmCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= frmCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= frmCalendarView.ClientID%>').style.display = 'block';
            }

        }
        function set_str_date2(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtFixedFromDate.ClientID %>').focus();
            document.getElementById('<%=txtFixedFromDate.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=frmCalendarView.ClientID%>').style.display = 'none';
        }

        function AskConfirmation4() {
            if (document.getElementById('<%= toCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= toCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= toCalendarView.ClientID%>').style.display = 'block';
            }

        }
        function set_str_date4(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtFixedToDate.ClientID %>').focus();
            document.getElementById('<%=txtFixedToDate.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=toCalendarView.ClientID%>').style.display = 'none';
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<asp:Panel ID="pnlFilter" runat="server" CssClass="WFull WFull2">
<div class="SubHeader RevColor H26">
    <span class="GoLeft">Manage Prize Inventory</span>
    <asp:ImageButton ID="btnApplyFilter" runat="server" 
        AlternateText="Apply Filter" CssClass="GoRight" ToolTip="Apply Filter" 
        onclick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png" style=" padding:4px;" />
    <span class="GoRight">Filter Prize Inventory List</span>
</div>
<asp:Panel ID="pnlInnerFilter" runat="server" CssClass="P4 M2">
<asp:Label ID="lblPrizeNameFilter" runat="server" Text="Prize Name" CssClass="GoLeft" style="width:250px;"></asp:Label>
<asp:Label ID="lblPrizeDescriptionFilter" runat="server" Text="Prize Description" CssClass="GoLeft" style="width:250px; margin-left:16px"></asp:Label>
<asp:Label ID="lblPrizeTypeFilter" runat="server" Text="Prize Type" CssClass="GoLeft" style="width:150px; margin-left:18px"></asp:Label>
<asp:TextBox ID="txtPrizeNameFilter" runat="server" CssClass="GoLeft" style="width:250px; "></asp:TextBox>
<asp:TextBox ID="txtPrizeDescriptionFilter" runat="server" CssClass="GoLeft" style="width:250px; margin-left:10px"></asp:TextBox>
<asp:DropDownList ID="ddlPrizeTypeFilter" runat="server" CssClass="GoLeft H24" style="width:150px; margin-left:12px"></asp:DropDownList>
<asp:Label ID="lblPrizeDisclaimerFilter" runat="server" Text="Prize Disclaimer" CssClass="GoLeft" style="width:518px;"></asp:Label>
<asp:Label ID="lblPrizeCodeFilter" runat="server" Text="Prize Code" CssClass="GoLeft" style="width:150px; margin-left:16px;"></asp:Label>
<asp:TextBox ID="txtPrizeDisclaimerFilter" runat="server" CssClass="GoLeft" style="width:516px; "></asp:TextBox>
<asp:TextBox ID="txtPrizeCodeFilter" runat="server" CssClass="GoLeft" style="width:146px; margin-left:12px;"></asp:TextBox>
<div class="NewLine H10"></div>
</asp:Panel>
</asp:Panel>

<asp:Panel ID="pnlPrize" runat="server" CssClass="WFull WFull2">
<asp:Panel ID="pnlPrizeList" runat="server" CssClass="GoLeft W200 ">
<div class="SubHeader RevColor H26">
    <span class="GoLeft">Prize Inventory List</span>
    <asp:ImageButton ID="btnAddPrize" runat="server" AlternateText="Add" 
        CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" ToolTip="Add Prize" 
        onclick="btnAddPrize_Click" />
</div>
<asp:ListBox ID="lstPrize" runat="server" CssClass="W200" AutoPostBack="True" style="height:250px; border-top: none;" 
        onselectedindexchanged="lstPrize_SelectedIndexChanged"></asp:ListBox>
</asp:Panel>
<asp:Panel ID="pnlPrizeDetail" runat="server" CssClass="GoLeft W500 W5002">
<div class="SubHeader RevColor H26">
    <span class="GoLeft">Prize Inventory Detail</span>
    <asp:ImageButton ID="btnDeletePrize" runat="server" AlternateText="Delete" 
        CssClass="GoRight" ImageUrl="~/Images/iconDelete.png" ToolTip="Delete Prize"
        onclick="btnDeletePrize_Click" style="padding:4px;" />
    <span class="GoRight">Delete Prize</span>
</div>
<asp:Panel ID="pnlInnerPrize" runat="server" CssClass="P4 M2" style=" padding-right: 0px; margin-right: 0px;">
<asp:Label ID="lblPrizeName" runat="server" Text="Prize Name" CssClass="GoLeft" style="width:384px;"></asp:Label>
<asp:Label ID="lblPrizeType" runat="server" Text="Prize Type" CssClass="GoLeft" style="width:150px; margin-left:16px;"></asp:Label>
<asp:TextBox ID="txtPrizeName" runat="server" CssClass="GoLeft" style="width:384px;"></asp:TextBox>
<asp:DropDownList ID="ddlPrizeType" runat="server" CssClass="GoLeft H24" style="width:150px; margin-left:10px;"></asp:DropDownList>
<asp:Label ID="lblPrizeDescription" runat="server" Text="Prize Description" CssClass="GoLeft" style="width:384px;"></asp:Label>
<asp:Label ID="lblPrizeCode" runat="server" Text="Prize Code" CssClass="GoLeft" style="width:130px; margin-left:16px"></asp:Label>
<asp:TextBox ID="txtPrizeDescription" runat="server" CssClass="GoLeft" style="width:384px;"></asp:TextBox>
<asp:TextBox ID="txtPrizeCode" runat="server" CssClass="GoLeft" style="width:142px; margin-left:10px;"></asp:TextBox>
<asp:Label ID="lblPrizeDisclaimer" runat="server" Text="Prize Disclaimer" CssClass="GoLeft" style="width:450px;"></asp:Label>
<asp:TextBox ID="txtPrizeDisclaimer" runat="server" CssClass="GoLeft" style="width:543px;"></asp:TextBox>
<div class="NewLine H10"></div>
<asp:Panel ID="pnlPrizeQuantityANDValue" runat="server" CssClass="GoLeft" style="width:80px;">
<asp:Label ID="lblPrizeQuantity" runat="server" Text="Prize Quantity" CssClass="GoLeft"></asp:Label>
<asp:TextBox ID="txtPrizeQuantity" runat="server" CssClass="GoLeft" Width="50px"></asp:TextBox>
<asp:Label ID="lblPrizeValue" runat="server" Text="Prize Value" CssClass="GoLeft"></asp:Label>
<asp:TextBox ID="txtPrizeValue" runat="server" CssClass="GoLeft" Width="50px"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlExpiration" runat="server" CssClass="GoLeft P4 GreyColor" style=" width:459px; height:80px; border: 1px solid #ddd;">
<asp:Label ID="lblExpiration" runat="server" Text="Expiration" CssClass="Newline"></asp:Label>
<div class="NewLine"></div>
<asp:Panel ID="pnlExpirationType" runat="server" CssClass="GoLeft W100">
<asp:DropDownList ID="ddlPrizeExpirationType" runat="server" AutoPostBack="True" 
        CssClass="W100 H24"
        onselectedindexchanged="ddlPrizeExpirationType_SelectedIndexChanged"></asp:DropDownList>
</asp:Panel>
<asp:Panel ID="pnlExpirationDetail" runat="server" CssClass="GoLeft W300">
<asp:Panel ID="pnlNone" runat="server" CssClass="panelExpiration P4">
</asp:Panel>
<asp:Panel ID="pnlRolling" runat="server" CssClass="panelExpiration P4">
    <asp:Label ID="lblRollingExpired" Text="Expires" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRollingValue" runat="server" CssClass="GoLeft" style="width:30px;"></asp:TextBox>
    <asp:DropDownList ID="ddlRollingPeriodType" runat="server" CssClass="GoLeft H24" style="width:50px;"></asp:DropDownList>
    <asp:DropDownList ID="ddlRollingStartType" runat="server" CssClass="GoLeft H24" style="width:120px;"></asp:DropDownList>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblRollingAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRollingEndTime" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlUntil" runat="server" CssClass="panelExpiration P4">
    <asp:Label ID="lblUntilFrom" Text="Valid From" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:DropDownList ID="ddlUntilFrom" runat="server" CssClass="GoLeft H24" style="width:120px;"></asp:DropDownList>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblUntilUntil" Text="Valid Until" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtUntilDate" runat="server" CssClass="GoLeft" style="width:70px;"></asp:TextBox>
                    <img id="img3" runat="server" onclick="javascript:AskConfirmation3();" 
                                        src="~/Images/calendar_icon.png" 
                                        style="float:left; width: 20px;height: 20px; vertical-align:middle; " />
                                        <ig:WebMonthCalendar ID="untilCalendarView" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default" Width = "130px">
                                        <clientevents selectionchanged="set_str_date3" /></ig:WebMonthCalendar>
    <asp:Label ID="lblUntilAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtUntilTime" runat="server" CssClass="GoLeft" style="width:70px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlFixed" runat="server" CssClass="panelExpiration P4">
    <asp:Label ID="lblFixedFrom" Text="Valid From" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtFixedFromDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
                <img id="img1" runat="server" onclick="javascript:AskConfirmation2();" 
                                        src="~/Images/calendar_icon.png" 
                                        style="float:left; width: 20px;height: 20px; vertical-align:middle; " />
                                        <ig:WebMonthCalendar ID="frmCalendarView" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default" Width = "130px">
                                        <clientevents selectionchanged="set_str_date2" /></ig:WebMonthCalendar>
    <asp:Label ID="lblFixedFromAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtFixedFromTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblFixedTo" Text="Valid Until" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtFixedToDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
                    <img id="img2" runat="server" onclick="javascript:AskConfirmation4();" 
                                        src="~/Images/calendar_icon.png" 
                                        style="float:left; width: 20px;height: 20px; vertical-align:middle; " />
                                        <ig:WebMonthCalendar ID="toCalendarView" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default" Width = "130px">
                                        <clientevents selectionchanged="set_str_date4" /></ig:WebMonthCalendar>
    <asp:Label ID="lblFixedToAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtFixedToTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlRelative" runat="server" CssClass="panelExpiration P4">
    <asp:Label ID="lblRelaiveFrom" Text="Valid From" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRelativeFromValue" runat="server" CssClass="GoLeft" style="width:20px;"></asp:TextBox>
    <asp:Label ID="lblRelativeFromOf" Text="of" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:DropDownList ID="ddlRelativeFromPeriod" runat="server" CssClass="GoLeft H24" style="width:80px;"></asp:DropDownList>
    <asp:Label ID="lblRelativeFromAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtRelativeFromEndTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblRelaiveTo" Text="Valid Until" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRelativeToValue" runat="server" CssClass="GoLeft" style="width:20px;"></asp:TextBox>
    <asp:Label ID="lblRelativeToOf" Text="of" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:DropDownList ID="ddlRelativeToPeriod" runat="server" CssClass="GoLeft H24" style="width:80px;"></asp:DropDownList>
    <asp:Label ID="lblRelativeToAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtRelativeToEndTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
</asp:Panel>
</asp:Panel>
</asp:Panel>
    <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft" style="padding-left:80px; margin-top:10px;" Text="Error Message"></asp:Label>
</asp:Panel>
</asp:Panel>
</asp:Panel>

<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull WFull2">
<div>
    <asp:Button ID="btnCancel" runat="server" Text="Cancel"  
        CssClass="GoRight  btn small" onclick="btnCancel_Click" />
    <asp:Button ID="btnSave" runat="server" Text="Save"
        CssClass="GoRight btn small" onclick="btnSave_Click" />

</div>
</asp:Panel>

<asp:HiddenField ID="hidPrizeID" runat="server" />
</asp:Content>
