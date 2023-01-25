<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucEventScheduleNew.ascx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.ucEventScheduleNew" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>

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
    .hideRow {
        visibility: hidden;
        display: none;
    }

    .clockPosition {
        float: right;
        position: relative;
        left: -27%;
        margin: -28px -7px;
    }

    .ig-dialog .igdw_Control {
        background: #f4f4f4;
        border: 1px solid #e6e6e6;
    }

    .ig-EventBlockDialog .igdw_Control {
        width: 200px !important;
        height: 480px !important;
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
    }

    .hideColumn {
        display: none;
    }

    .igdw_HeaderCornerLeft {
        background-color: #001F5F;
    }

    .igdw_HeaderContent {
        background-color: #001F5F;
    }

    .igdw_HeaderContent {
        background-color: #001F5F;
    }

    .igdw_HeaderCornerRight {
        background-color: #001F5F;
    }

    .ig-EventPhotos .igdw_Control {
        width: 450px !important;
        height: 550px !important;
        background: #f4f4f4;
        border: 1px solid #e6e6e6;
        background: #f4f4f4;
    }

    .ig-ViewEvent .igdw_Control {
        width: 670px !important;
        height: 500px !important;
        border: 1px solid #e6e6e6;
    }

    .textBoxStyle {
        margin-bottom: 1px !important;
    }
</style>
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

    function initDropDown(sender, args) {
        $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
            this.blur();
        });
    }
</script>
<div class="ig-ViewEvent" id="divAddSchedule">
    <asp:Panel ID="pnlAddEventSchedule" runat="server">
        <div style="width: 100%">
            <br />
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
                        <ig:WebDropDown CssClass="form-control" ID="lbScheduleProperty" runat="server" ClientIDMode="Static" EnableCustomValues="false"
                        Style="width: 65%; vertical-align: middle; display: inline-block;" EnablePaging="false"
                        ValueField="PropertyIDs" TextField="Name" class="form-control" DropDownContainerWidth="176px"
                        DropDownContainerHeight="150px" EnableAutoCompleteFirstMatch="false" EnableClosingDropDownOnSelect="false"
                         EnableMultipleSelection="true" EnableViewState="true" EnableDropDownAsChild="false"
                        EnableAjaxViewState="true">
                        <ClientEvents Initialize="initDropDown" />
                    </ig:WebDropDown>
                    </div>
                    <div class="GoRight" style="width: 50%;">
                        <div class="GoLeft" style="width: 67%;">
                            <asp:Label ID="lblScheduleOffer" runat="server" Text="Offer:" CssClass="GoLeft" Style="width: 53%;"></asp:Label>
                            <asp:TextBox ID="txtOffer" TextMode="SingleLine" runat="server" CssClass="GoLeft"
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
                            <ig:webmonthcalendar id="wmcScheduleStartDate" runat="server" changemonthtodateclicked="true"
                                cssclass="calendar" enablemonthdropdown="True" enableweeknumbers="true" enableyeardropdown="True"
                                stylesetname="Default" swidth="100px" style="z-index: 9999999; position: absolute;"><ClientEvents SelectionChanged="Schedule_set_str_date" /></ig:webmonthcalendar>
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
                        <td></td>
                        <td>
                            <asp:Label ID="lblScheduleEndDate" runat="server" Text="End Date" CssClass="GoLeft"></asp:Label>
                            <asp:TextBox ID="txtScheduleEndDate" Style="width: 100px;" runat="server" onkeypress="return false;"></asp:TextBox>
                            <img id="imgScheduleEndDate" runat="server" onclick="javascript:ToggeleDisplayScheduleEndDate('<%=wmcScheduleEndDate.ClientID %>');"
                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle;" />
                            <ig:webmonthcalendar id="wmcScheduleEndDate" runat="server" changemonthtodateclicked="true"
                                cssclass="calendar" enablemonthdropdown="True" enableweeknumbers="true" enableyeardropdown="True"
                                stylesetname="Default" swidth="100px" style="z-index: 999999; position: absolute;"><ClientEvents SelectionChanged="Schedule_set_end_date" /></ig:webmonthcalendar>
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
                            <ig:webmonthcalendar id="wmcScheduleRecurStartDate" runat="server" changemonthtodateclicked="true"
                                cssclass="calendar" enablemonthdropdown="True" enableweeknumbers="true" enableyeardropdown="True"
                                stylesetname="Default" swidth="100px" style="z-index: 999999; position: absolute; margin-top: -31%; margin-left: 3%;"><ClientEvents SelectionChanged="ScheduleRecurrance_set_start_date" /></ig:webmonthcalendar>
                        </div>
                        <div class="GoRight" style="width: 58%;">
                            <asp:RadioButton ID="rdBtnScheduleRecurEndBy" runat="server" Text="End By:" CssClass="GoLeft"
                                GroupName="ScheduleRecurranceGroup" Style="width: 32%;"></asp:RadioButton>
                            <asp:TextBox ID="txtScheduleRecurEndDate" Style="width: 42%;" runat="server" onkeypress="return false;"></asp:TextBox>
                            <img id="imgScheduleRecurEndDate" runat="server" onclick="javascript:ToggeleDisplayScheduleRecurEndDate('<%=wmcScheduleRecurEndDate.ClientID %>');"
                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle;" />
                            <ig:webmonthcalendar id="wmcScheduleRecurEndDate" runat="server" changemonthtodateclicked="true"
                                cssclass="calendar" enablemonthdropdown="True" enableweeknumbers="true" enableyeardropdown="True"
                                stylesetname="Default" swidth="100px" style="z-index: 999999; position: absolute; margin-top: -31%; margin-left: 12%;"><ClientEvents SelectionChanged="ScheduleRecurrance_set_end_date" /></ig:webmonthcalendar>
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
                        <td width="20%"></td>
                        <td>Block Name
                        </td>
                        <td>Minutes
                        </td>
                        <td>Occurrences
                        </td>
                    </tr>
                    <tr>
                        <td></td>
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
                        <td width="20%"></td>
                        <td>Block Count
                        </td>
                        <td>Block Overage
                        </td>
                        <td></td>
                        <td>Offer
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:TextBox ID="txtScheduleIntervalBlockCount" Width="70%" TextMode="SingleLine"
                                runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="txtScheduleIntervalBlockOverage" Width="70%" TextMode="SingleLine"
                                runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlScheduleIntervalBlockOverage" runat="server">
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
                    <asp:Button runat="server" Text="Save" CssClass="btn small" ID="btnSaveSchedule" OnClick="btnSaveSchedule_Click" />
                    <asp:Button ID="btnCancelSchedule" runat="server" Text="Cancel" CssClass="btn small"
                        OnClick="btnCancelSchedule_Click" />
                </div>
                <%--  </div>--%>
            </div>
        </div>
    </asp:Panel>
</div>
