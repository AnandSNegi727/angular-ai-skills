<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucViewEventScheduleSeries.ascx.cs"
    Inherits="ATI.Loyalty.WebApp.Event_Management.ucViewEventScheduleSeries" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>
<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register Src="~/Event Management/ucEventBlock.ascx" TagPrefix="uc1" TagName="ucEventBlock" %>
<%@ Register Src="~/Event Management/ucViewEventSchedule.ascx" TagPrefix="uc1" TagName="ucViewEventSchedule" %>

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

    .ig-dialog-confirmation {
        display: none;
        border: solid 1px #666666;
    }

        .ig-dialog-confirmation .dialog_header {
            padding: 8px;
            font-weight: bold;
        }

        .ig-dialog-confirmation .dialog_content {
            margin: 20px 0;
            padding: 10px;
            text-align: center;
        }

        .ig-dialog-confirmation .dialog_footer {
            text-align: center;
        }

    .input_groupaddone i.cal {
        position: absolute;
        right: 30px;
        top: 17px;
        font-size: 15px;
    }

    .day {
        background: none !important;
    }
    .linkcolor
        {
            color: rgba(0, 68, 204, 1);
            cursor: pointer;
        }
</style>

<script type="text/javascript">
    function StopParent() {
        parent.idStopTimer.click();
    }

    function ViewEventCheckDate() {

        var objFromDate = document.getElementById("<%=txtScheduleRecurStartDate.ClientID %>").value;
        var objToDate = document.getElementById("<%=txtScheduleRecurEndDate.ClientID %>").value;

        if (objFromDate.trim() != "" && objToDate.trim() != "") {

            var date1 = new Date(objFromDate);
            var date2 = new Date(objToDate);


            if (date1 > date2) {
                alert("Start date should be less than End Date");
                document.getElementById("<%=txtScheduleRecurEndDate.ClientID%>").value = "";
                return false;
            }
            else {
                var startDate = Date.parse(document.getElementById("<%=txtScheduleRecurStartDate.ClientID %>").value);
                var endDate = Date.parse(document.getElementById("<%=txtScheduleRecurEndDate.ClientID %>").value);
                var timeDiff = endDate - startDate;
                daysDiff = Math.floor(timeDiff / (1000 * 60 * 60 * 24));
                document.getElementById("<%=txtScheduleRecurNights.ClientID %>").value = daysDiff;
                }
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
        ViewEventCheckDate();
    }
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
$(document).ready(function () {
    $('#basicScheduletime .date').datepicker({
        'format': 'm/d/yyyy',
        'autoclose': true
    });
    $('#basicScheduletime .time').timepicker({
        'showDuration': true,
        'timeFormat': 'g:ia'
    });
});


function ConfirmationPopup() {
    var winH = $(window).height();
    var winW = $(window).width();
    var _defSet = 0;
    $('.ig-dialog-confirmation').css('display', 'block');
    $("#attachOverlay").addClass("overlay");
    document.getElementById('divConfirmation').innerHTML = '<div class="popup-header bg-color">Confirmation</div><div class="popup-content-page"><div class="TextCenter"><br />Are you sure, it will change the information <br/> in the series for future events and the Event Block information may need to be updated. <br /><br /><input type="button" name="Yes" value="yes" class="btn small" onclick="return ConfirmationPopupYes();"/><button class="btn small" onclick="return ConfirmationPopupNo()">No</button></div></div>';
    //Set the popup window to center
    $('#divConfirmation').css('top', (winH + _defSet) / 2 - $('#divConfirmation').height());
    $('#divConfirmation').css('left', winW / 2 - $('#divConfirmation').width() / 2);
}

var controlId = "ctl00_ContentPlaceHolder1_ucViewEventScheduleSeries_";
function pageLoad() {
    $('#dvSchedulEnabled').attr('disabled', 'disabled');    
    $('#' + controlId + 'ddlScheduleDaysOfMonth').attr('disabled', 'disabled');
    $('#' + controlId + 'ddlScheduleMonthsOfYear').attr('disabled', 'disabled');
    $('#' + controlId + 'ddlScheduleDaysOfMonthOfYear').attr('disabled', 'disabled');
    $('#' + controlId + 'chkLstScheduleWekDays').attr('disabled', 'disabled');

}

function ConfirmationPopupYes() {
    $("#attachOverlay").addClass("overlay");
    $('.ig-dialog-confirmation').css('display', 'none');
    $('#dvSchedulEnabled').attr('disabled', false);
    $("#hdnIsEdit").val("1");
    }

function ConfirmationPopupNo() {
    $('.ig-dialog-confirmation').css('display', 'none');
    $("#attachOverlay").removeClass("overlay");
    $('#dvSchedulEnabled').attr('disabled', 'disabled');
    $('#' + controlId + 'ddlScheduleDaysOfMonth').attr('disabled', 'disabled');
    $('#' + controlId + 'ddlScheduleMonthsOfYear').attr('disabled', 'disabled');
    $('#' + controlId + 'ddlScheduleDaysOfMonthOfYear').attr('disabled', 'disabled');
    $('#' + controlId + 'chkLstScheduleWekDays').attr('disabled', 'disabled');

    return false;
}

  
</script>

<div class="clear">
</div>
<div class="ig-ViewEvent" id="divAddSchedule">
    <div class="SubHeader RevColor H26">
        <span class="GoLeft" style="padding-top: 5px;">Event Schedule - View Event Series</span>
    </div>
    <div class="NewLine" />
    <asp:Panel ID="pnlAddEventSchedule" runat="server">
        <div style="width: 100%" id="basicScheduletime">
            <br />
            <div class="NewLine">
                  <asp:HiddenField ID="hdnIsEdit" runat="server" Value="0" ClientIDMode="Static" />
                <div class="GoLeft" style="width: 50%;">
                    <asp:Label ID="lblScheduleMasterEventName" runat="server" Text="Master Event Name:"
                        CssClass="GoLeft" Style="width: 35%;"></asp:Label>
                    <asp:TextBox ID="txtScheduleMasterEventName" TextMode="SingleLine" runat="server"
                        ReadOnly="true" CssClass="GoLeft disableTextBox" Style="width: 55%;"></asp:TextBox>
                </div>
                <div class="GoRight" style="width: 50%;">
                    <asp:Label ID="lblScheduleMasterEventCode" runat="server" Text="Master Event Code:"
                        CssClass="GoLeft" Style="width: 35%;"></asp:Label>
                    <asp:TextBox ID="txtScheduleMasterEventCode" TextMode="SingleLine" runat="server"
                        ReadOnly="true" CssClass="GoLeft disableTextBox" Style="width: 55%;"></asp:TextBox>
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
                        <asp:DropDownList ID="lbScheduleProperty" runat="server" CssClass="GoLeft" Style="width: 55%;">
                        </asp:DropDownList>
                    </div>
                    <div class="GoRight" style="width: 50%;">
                        <div class="GoLeft" style="width: 67%;">
                            <asp:Label ID="lblScheduleOffer" runat="server" Text="Offer:" CssClass="GoLeft" Style="width: 53%;"></asp:Label>
                            <asp:TextBox ID="txtOffer" ReadOnly="true" TextMode="SingleLine" runat="server" CssClass="GoLeft disableTextBox" Style="width: 44%;"></asp:TextBox>
                        </div>
                        <div class="GoRight" style="width: 33%;">
                            <asp:Button ID="btnScheduleAddOffer" runat="server" CssClass="btn small" Text="Add/Change"
                                Style="width: 75px;" OnClick="btnScheduleAddOffer_Click" />
                        </div>
                    </div>
                </div>
                <div class="GoLeft" style="width: 100%;">
                    <asp:Label ID="lblScheduleDescription" runat="server" Text="Description" CssClass="GoLeft"
                        Style="width: 17%;"></asp:Label>
                    <asp:TextBox ID="txtScheduleDescription" TextMode="MultiLine" runat="server" CssClass="GoLeft"
                        Style="width: 76%;" Height="20%" Width="279px"></asp:TextBox>
                </div>
                <div id="divConfirmation" class="window ig-dialog-confirmation" style="width: 350px; height: 160px;">
                </div>
                <div class="GoLeft" style="width: 100%;">
                    <asp:Label ID="lblRecurrance" runat="server" Text="Recurrence:" CssClass="GoLeft"
                        Style="width: 17%;"></asp:Label>
                    <input type="button" runat="server" id="btnEdit" value="Edit" onclick="return ConfirmationPopup()"
                        class="btn small" style="width: 69px;" />
                </div>
                <div aria-disabled="true">
                    <div id="dvScheduleWeekly" class="GoLeft" style="width: 100%; padding-left: 5%" runat="server"
                        visible="false">
                        <div class="GoLeft" style="width: 80%;" aria-disabled="true">
                            <asp:CheckBoxList ID="chkLstScheduleWekDays" runat="server" CssClass="GoLeft" Style="width: 98%;"
                                RepeatDirection="Horizontal">
                                <asp:ListItem Text="Monday" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Tuesday" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Wednesday" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Thursday" Value="4"></asp:ListItem>
                                <asp:ListItem Text="Friday" Value="5"></asp:ListItem>
                                <asp:ListItem Text="Saturday" Value="6"></asp:ListItem>
                                <asp:ListItem Text="Sunday" Value="7"></asp:ListItem>
                            </asp:CheckBoxList>
                        </div>
                    </div>
                    <div id="dvScheduleMonthly" class="GoLeft" style="width: 100%; margin-top: 10px; padding-left: 130px;"
                        runat="server" visible="false">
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
                    <div id="dvScheduleYearly" class="GoLeft" style="width: 100%; padding-left: 130px;" runat="server"
                        visible="false" aria-disabled="true">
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
                    <div id="dvSchedulEnabled">
                        <div class="GoLeft" style="width: 100%; padding-left: 5%">
                            <div class="GoRight" style="width: 80%;">
                                <div class="GoLeft" style="width: 42%;">
                                    <asp:Label ID="lblScheduleRecrStartDate" runat="server" Text="Start Date:" CssClass="GoLeft"
                                        Style="width: 25%;"></asp:Label>
                                    <div class='input_groupaddone '>
                                        <asp:TextBox ID="txtScheduleRecurStartDate" onkeypress="return false;" Style="width: 50%;" runat="server" class="date start"></asp:TextBox>
                                        <i class="fa fa-calendar fa-1x cal" style="position: relative; left: -21px; top: 0px;"></i>
                                    </div>
                                    <img id="imgScheduleRecurStartDate" runat="server" onclick="javascript:ToggeleDisplayScheduleRecurStartDate('<%=wmcScheduleRecurStartDate.ClientID %>');"
                                        src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle; display: none;" />
                                    <ig:WebMonthCalendar ID="wmcScheduleRecurStartDate" runat="server" ChangeMonthToDateClicked="true"
                                        CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                        StyleSetName="Default" swidth="100px" Style="z-index: 999999; position: absolute; margin-top: -31%; margin-left: 3%; display: none;">
                                        <ClientEvents SelectionChanged="ScheduleRecurrance_set_start_date" />
                                    </ig:WebMonthCalendar>
                                </div>
                                <div class="GoRight" style="width: 58%;">
                                    <asp:RadioButton ID="rdBtnScheduleRecurEndBy" runat="server" Text="End By:" CssClass="GoLeft"
                                        GroupName="ScheduleRecurranceGroup" Style="width: 32%;"></asp:RadioButton>
                                    <div class='input_groupaddone '>
                                        <asp:TextBox ID="txtScheduleRecurEndDate" onkeypress="return false;" Style="width: 42%;" runat="server" class="date end"></asp:TextBox>
                                        <i class="fa fa-calendar fa-1x cal" style="position: relative; left: -21px; top: 0px;"></i>
                                    </div>
                                    <img id="imgScheduleRecurEndDate" runat="server" onclick="javascript:ToggeleDisplayScheduleRecurEndDate('<%=wmcScheduleRecurEndDate.ClientID %>');"
                                        src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle; display: none;" />
                                    <ig:WebMonthCalendar ID="wmcScheduleRecurEndDate" runat="server" ChangeMonthToDateClicked="true"
                                        CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                        StyleSetName="Default" swidth="100px" Style="z-index: 999999; position: absolute; margin-top: -31%; margin-left: 12%; display: none;">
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

                        <table style="width: 500px; margin-left: 185px">
                            <tr>
                                <td>
                                    <div class='input_groupaddone' style="width: 155px;">
                                        <asp:Label ID="lblScheduleRecurStartTime" runat="server" Text="Start Time"></asp:Label>
                                        <div class='input_groupaddone '>
                                            <asp:TextBox ID="txtScheduleRecurStartTime" onkeypress="return false;" CssClass="time start" runat="server"
                                                Width="90px" Height="24px" Style="text-align: left"></asp:TextBox>
                                            <i class="fa fa-clock-o fa-1x" style="position: relative; left: -17px; top: -2px;"></i>
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <div class='input_groupaddone' style="width: 150px;">
                                        <asp:Label ID="lblScheduleRecurEndTime" runat="server" Text="End Time"></asp:Label>
                                        <div class='input_groupaddone '>
                                            <asp:TextBox ID="txtScheduleRecurEndTime" onkeypress="return false;" CssClass="time end" runat="server" Width="85px"
                                                Height="24px" Style="text-align: left" />
                                            <i class="fa fa-clock-o fa-1x" style="position: RELATIVE; left: -17PX; top: -2px;"></i>
                                        </div>
                                    </div>
                                </td>
                                <td>
                                    <asp:Label ID="lblScheduleRecurNights" runat="server" Text="# of Nights:"></asp:Label>
                                    <asp:TextBox ID="txtScheduleRecurNights" ReadOnly="true" Style="width: 20%;" runat="server" CssClass="disableTextBox" TextMode="Number"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div id="divHiraricalGrid" runat="server">
                    <ig:WebHierarchicalDataGrid ID="whdgEventScheduleGrid" runat="server" Width="100%"
                        Height="400px" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                        EnableAjax="false" DataKeyFields="EventScheduleID" Key="EventScheduleID" OnCellSelectionChanged="whdgEventScheduleGrid_CellSelectionChanged">
                        <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                            SlideOpenDuration="300" />
                        <Columns>
                            <ig:BoundDataField Key="EventScheduleID" Hidden="true" DataFieldName="EventScheduleID">
                                <Header Text="EventScheduleID"></Header>
                            </ig:BoundDataField>
                           <%-- <ig:TemplateDataField Key="EventName" Width="100px">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkEventName" CommandArgument='<%# Eval("EventScheduleID") + ";"+ Eval("Recur") %>'
                                        Text='<%# Eval("EventName") %>' OnCommand="lnkEventName_Command"></asp:LinkButton>
                                </ItemTemplate>
                                <Header Text="Event Name"></Header>
                            </ig:TemplateDataField>--%>
                             <ig:BoundDataField Key="EventName"  DataFieldName="EventName" CssClass="linkcolor">
                                <Header Text="Event Name"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="StartDateTime" DataFormatString="{0:MM/dd/yyyy h:mm tt}"
                                DataFieldName="StartDateTime">
                                <Header Text="Start Date/Time"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="EndDateTime" DataFormatString="{0:MM/dd/yyyy h:mm tt}" DataFieldName="EndDateTime">
                                <Header Text="End Date/Time"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="PropertyName" Width="70px" DataFieldName="PropertyName">
                                <Header Text="Property"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="EventCode" Width="50px" DataFieldName="EventCode">
                                <Header Text="Event Code"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="EventStatus" Width="70px" DataFieldName="EventStatus">
                                <Header Text="Status"></Header>
                            </ig:BoundDataField>
                            <ig:TemplateDataField Key="EditItem" Width="40px">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgbtnAddEventBlock" runat="server" AlternateText="Add" ToolTip="Add Event Block" CommandArgument='<%# Eval("EventScheduleID") %>'
                                        OnCommand="imgbtnAddEventBlock_Command" ImageUrl="~/Images/buttonAdd.png" />
                                    <asp:HiddenField ID="hdnEventScheduleID" runat="server" Value='<%# Eval("EventScheduleID")%>' />
                                    <asp:HiddenField ID="hdnRecur" runat="server" Value='<%# Eval("Recur")%>' />
                                </ItemTemplate>
                            </ig:TemplateDataField>
                        </Columns>
                        <Bands>
                            <ig:Band DataMember="Table1" AutoGenerateColumns="false" DataKeyFields="EventScheduleBlockID"
                                Key="EventScheduleBlockID">
                                <Columns>
                                    <ig:TemplateDataField Key="BlockName">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="lnkBlockName" CommandArgument='<%# Eval("EventScheduleBlockID") %>'
                                                Text='<%# Eval("BlockName") %>' OnCommand="lnkBlockName_Command"></asp:LinkButton>
                                        </ItemTemplate>
                                        <Header Text="Block Name"></Header>
                                    </ig:TemplateDataField>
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
                                    <ig:BoundDataField Key="Canceled" DataFieldName="Canceled" Hidden="false">
                                        <Header Text="Cancelled" />
                                    </ig:BoundDataField>
                                    <ig:BoundDataField Key="WaitListed" DataFieldName="WaitListed" Hidden="false">
                                        <Header Text="Waitlist" />
                                    </ig:BoundDataField>
                                    <ig:TemplateDataField Key="EventScheduleBlockID">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" CommandArgument='<%# Eval("EventScheduleBlockID") %>'
                                                OnCommand="imgbtnDelete_Command" OnClientClick="return confirm('Are you sure, you want to delete?');"
                                                ImageUrl="~/Images/icon-clear.png" />
                                        </ItemTemplate>
                                    </ig:TemplateDataField>
                                </Columns>
                            </ig:Band>
                        </Bands>
                        <Behaviors>
                            <ig:Selection  RowSelectType="Single" CellClickAction="Cell" Enabled="true">
                            <AutoPostBackFlags CellSelectionChanged="True" />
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
                    <script type="text/javascript" language="javascript">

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
                <div>
                    <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="NewLine" />
                <div class="NewLine" />
                <div class="GoRight bootstrap-iso">
                    <asp:Button runat="server" Text="Save"  ID="btnSaveSchedule" CssClass="GoRight btn btn-success" Style="font: -webkit-control; margin-left: 5px; width: auto; height: auto;"
                        OnClick="btnSaveSchedule_Click" />
                    <asp:Button ID="btnCancelSchedule" runat="server" Text="Cancel"  CssClass="GoRight btn btn-secondary" Style="font: -webkit-control; margin-left: 5px; width: auto; height: auto;"
                        OnClick="btnCancelSchedule_Click" />
                </div>
                <%--  </div>--%>
            </div>
        </div>
    </asp:Panel>
</div>
<div class="ig-dialog">
    <ig:WebDialogWindow ID="wdwOfferSearch" runat="server" Modal="True" WindowState="Hidden"
        Height="100%" Width="70%" InitialLocation="Centered">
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
<div class="bootstrap-iso">
        <div id="DialogEventScheduleSeries" class="modal fade border-success modal-lg:modal-dialog-centered" role="dialog">
            <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
                <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
                <div class="modal-content" style="width: 980px; min-height: 600px;">
                    <div class="modal-header alert-success" style="font-size: small">
                        <h6 class="modal-title font-weight-bold text-dark"></h6>
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="pnlEventScheduleSeries" UpdateMode="Conditional">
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
        </div>
    </div>
<div class="ig-dialog" style="width: 600px !important; height: 800px !important;">
    <div>
        <ig:WebDialogWindow ID="wdwEventScheduleSeries" runat="server" Modal="True" WindowState="Hidden"
            InitialLocation="Centered" Width="600px" Height="800px">
            <ContentPane>
                <Template>
                    <uc1:ucViewEventSchedule runat="server" ID="ucViewEventSchedule" />
                </Template>
            </ContentPane>
            <Header CaptionText="Event Schedule - View Event Series" BackColor="#001F5F">
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
</div>
<script type="text/javascript">

    function LaunchEventEventScheduleSeriesPopUp(title) {    
    $("#DialogEventScheduleSeries .modal-title").html(title);
    $("#DialogEventScheduleSeries").modal({ backdrop: 'static', keyboard: false });
}

</script>


