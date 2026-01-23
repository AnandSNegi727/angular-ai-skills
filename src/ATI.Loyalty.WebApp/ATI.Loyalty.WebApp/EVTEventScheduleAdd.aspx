<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="EVTEventScheduleAdd.aspx.cs" Inherits="ATI.Loyalty.WebApp.EVTEventScheduleAdd" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>
<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <style type="text/css">
        #divOfferSearchPopup .modal-dialog {
            max-width: 800px;
        }
    </style>
    <script type="text/javascript">

        function ViewEventCheckDate() {

            var objFromDate = document.getElementById("<%=txtScheduleStartDate.ClientID %>").value;
            var objToDate = document.getElementById("<%=txtScheduleEndDate.ClientID %>").value;

            if (objFromDate.trim() != "" && objToDate.trim() != "") {

                var date1 = new Date(objFromDate);
                var date2 = new Date(objToDate);


                if (date1 > date2) {
                    alert("Start date should be less than End Date");
                    document.getElementById("<%=txtScheduleEndDate.ClientID%>").value = "";
                    return false;
                }
                else {
                    var startDate = Date.parse(document.getElementById("<%=txtScheduleStartDate.ClientID %>").value);
                    var endDate = Date.parse(document.getElementById("<%=txtScheduleEndDate.ClientID %>").value);
                    var timeDiff = endDate - startDate;
                    daysDiff = Math.floor(timeDiff / (1000 * 60 * 60 * 24));
                    document.getElementById("<%=txtScheduleRecurNights.ClientID %>").value = daysDiff;
                }
            }
        }

        function SuccessMessage(msg) {
            $("#dvDilog").removeClass("displayNone");
            $("#lblSucessNotification").text(msg);
            //AutoClose();
            return false;
        }

        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#lblSucessNotification").text('');
            return false;
        }

        function StopParent() {
            parent.idStopTimer.click();
        }

        var $selectAll = $("input:radio[name=EventScheduleOptions]");
        $selectAll.on("change", function () {
            // alert($(this).val());

        });
        //For Schedule

        $(document).ready(function () {
            isNumber();
            // isEnableControl();
        });

        function pageLoad() {
            // var rbScheduleWeeklySelected = $("#<%= rdBtnScheduleWeekly.ClientID %>").is(":checked");
            $('.EnableDisableScheduleRecurNightsTxt').attr("disabled", true);
            $('.EnableDisableScheduleMasterEventNameTxt').attr("disabled", true);
            $('.EnableDisableScheduleMasterEventCodeTxt').attr("disabled", true);
            $('.EnableDisableScheduleIntervalOfferTxt').attr("disabled", true);
            $('.EnableDisableScheduleOfferTxt').attr("disabled", true);
            if ($("#<%= rdbtnSpecificDate.ClientID %>").is(":checked")) {
                $('.EnableDisableWeeklyChk').attr("disabled", true);
                $('.EnableDisableMonthlyDDL').attr("disabled", true);
                $('.EnableDisableYearDDl').attr("disabled", true);
                $('.EnableDisableDayDDl').attr("disabled", true);
                $('.EnableDisableScheduleRecurStartDateTxt').attr("disabled", true);
                $('.EnableDisableScheduleRecurStartDateImg').attr("disabled", true);
                $('.clrbtEndBy').attr("disabled", true);
                $('.EnableDisableEndByTxt').attr("disabled", true);
                $('.EnableDisableEndByImage').attr("disabled", true);
                $('.clrbtOccurrence').attr("disabled", true);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", true);
                $('.EnableDisableScheduleRecurStartTimeTxt').attr("disabled", true);
                $('.EnableDisableScheduleRecurEndTimeTxt').attr("disabled", true);
                $("#rdBtnScheduleRecurEndBy").attr('checked', 'checked');
            }
            if ($("#<%= rdBtnScheduleWeekly.ClientID %>").is(":checked")) {
                $('.EnableDisableWeeklyChk').attr("disabled", false);
                $('.EnableDisableMonthlyDDL').attr("disabled", true);
                $('.EnableDisableYearDDl').attr("disabled", true);
                $('.EnableDisableDayDDl').attr("disabled", true);
                $('.EnableDisableSpecificStartdateImage').attr("disabled", true);
                $('.EnableDisableSpecificEnddateImage').attr("disabled", true);
                $('.EnableDisableSpecificStartdateTxt').attr("disabled", true);
                $('.EnableDisableSpecificStartTimeTxt').attr("disabled", true);
                $('.EnableDisableSpecificEnddateTxt').attr("disabled", true);
                $('.EnableDisableSpecificEndTimeTxt').attr("disabled", true);
                $('.EnableDisableScheduleRecurStartDateTxt').attr("disabled", false);
                $('.EnableDisableScheduleRecurStartDateImg').attr("disabled", false);
                $('.EnableDisableScheduleRecurStartTimeTxt').attr("disabled", false);
                $('.EnableDisableScheduleRecurEndTimeTxt').attr("disabled", false);
            }

            if ($("#<%= rdBtnScheduleMonthly.ClientID %>").is(":checked")) {
                $('.EnableDisableWeeklyChk').attr("disabled", true);
                $('.EnableDisableMonthlyDDL').attr("disabled", false);
                $('.EnableDisableYearDDl').attr("disabled", true);
                $('.EnableDisableDayDDl').attr("disabled", true);
                $('.EnableDisableSpecificStartdateImage').attr("disabled", true);
                $('.EnableDisableSpecificEnddateImage').attr("disabled", true);
                $('.EnableDisableSpecificStartdateTxt').attr("disabled", true);
                $('.EnableDisableSpecificStartTimeTxt').attr("disabled", true);
                $('.EnableDisableSpecificEnddateTxt').attr("disabled", true);
                $('.EnableDisableSpecificEndTimeTxt').attr("disabled", true);
                $('.EnableDisableScheduleRecurStartDateTxt').attr("disabled", false);
                $('.EnableDisableScheduleRecurStartDateImg').attr("disabled", false);
                $('.EnableDisableScheduleRecurStartTimeTxt').attr("disabled", false);
                $('.EnableDisableScheduleRecurEndTimeTxt').attr("disabled", false);
            }
            if ($("#<%= rdBtnScheduleYearly.ClientID %>").is(":checked")) {
                $('.EnableDisableWeeklyChk').attr("disabled", true);
                $('.EnableDisableMonthlyDDL').attr("disabled", true);
                $('.EnableDisableYearDDl').attr("disabled", false);
                $('.EnableDisableDayDDl').attr("disabled", false);
                $('.EnableDisableSpecificStartdateImage').attr("disabled", true);
                $('.EnableDisableSpecificEnddateImage').attr("disabled", true);
                $('.EnableDisableSpecificStartdateTxt').attr("disabled", true);
                $('.EnableDisableSpecificStartTimeTxt').attr("disabled", true);
                $('.EnableDisableSpecificEnddateTxt').attr("disabled", true);
                $('.EnableDisableSpecificEndTimeTxt').attr("disabled", true);
                $('.EnableDisableScheduleRecurStartDateTxt').attr("disabled", false);
                $('.EnableDisableScheduleRecurStartDateImg').attr("disabled", false);
                $('.EnableDisableScheduleRecurStartTimeTxt').attr("disabled", false);
                $('.EnableDisableScheduleRecurEndTimeTxt').attr("disabled", false);
            }
            if ($("#<%= rdBtnScheduleRecurEndBy.ClientID %>").is(":checked") && ($("#<%= rdBtnScheduleYearly.ClientID %>").is(":checked") || $("#<%= rdBtnScheduleMonthly.ClientID %>").is(":checked") || $("#<%= rdBtnScheduleWeekly.ClientID %>").is(":checked"))) {
                $('.EnableDisableEndByTxt').attr("disabled", false);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", true);
            }
            if ($("#<%= rdBtnScheduleRecurOccurrences.ClientID %>").is(":checked")) {
                $('.EnableDisableEndByTxt').attr("disabled", true);
                $('.EnableDisableEndByImage').attr("disabled", true);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", false);
            }
        }

        function isNumber() {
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
        //Start date
        function Schedule_set_str_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtScheduleStartDate.ClientID %>").focus();

            document.getElementById("<%=txtScheduleStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");

            //Comapre
            CompareDatesSchedule("<%=txtScheduleStartDate.ClientID %>", "<%=txtScheduleEndDate.ClientID %>");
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
                    document.getElementById("<%=txtScheduleRecurNights.ClientID %>").value = "";
                    return false;
                }
                ViewEventCheckDate();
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

            //Comapre
            CompareDatesSchedule("<%=txtScheduleStartDate.ClientID %>", "<%=txtScheduleEndDate.ClientID %>");
        }

        // Schedule Recurrance start date
        function ScheduleRecurrance_set_start_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtScheduleRecurStartDate.ClientID %>").focus();

            document.getElementById("<%=txtScheduleRecurStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");

            //Comapre
            CompareDatesScheduleRecur("<%=txtScheduleRecurStartDate.ClientID %>", "<%=txtScheduleRecurEndDate.ClientID %>");
        }

        //// Schedule Recurrance End date
        function ScheduleRecurrance_set_end_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtScheduleRecurEndDate.ClientID %>").focus();

            document.getElementById("<%=txtScheduleRecurEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");

            //Comapre
            CompareDatesScheduleRecur("<%=txtScheduleRecurStartDate.ClientID %>", "<%=txtScheduleRecurEndDate.ClientID %>");
        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        function OfferSearchPopup(title) {
            $("#divOfferSearchPopup .modal-title").html(title);
            $("#divOfferSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title">Event Schedule- New</h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>

                        <div class="card-body">
                            <div class="row form-group">
                                <div class="col-12">
                                    <div class="card">
                                        <div class="card-body">

                                            <div class="row">
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblScheduleMasterEventName" runat="server" Text="Master Event Name"></asp:Label>
                                                    <asp:TextBox ID="txtScheduleMasterEventName" CssClass="form-control form-control-sm" TextMode="SingleLine" runat="server" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblScheduleDescription" runat="server" Text="Description"></asp:Label>
                                                    <asp:TextBox ID="txtScheduleDescription" CssClass="form-control form-control-sm" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblScheduleEventName" runat="server" Text="Event Name" CssClass="required"></asp:Label>
                                                    <asp:TextBox ID="txtScheduleEventName" CssClass="form-control form-control-sm" MaxLength="100" TextMode="SingleLine" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-2 col-md-2">
                                                    <asp:Label ID="lblScheduleMasterEventCode" runat="server" Text="Master Event Code"></asp:Label>
                                                    <asp:TextBox ID="txtScheduleMasterEventCode" CssClass="form-control form-control-sm" TextMode="SingleLine" runat="server" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-1 col-md-1 form-check mt-3">
                                                    <asp:CheckBox ID="chkIsEventActive" runat="server" Text="Active" Checked="true"></asp:CheckBox>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblScheduleEventType" runat="server" Text="Event Type" CssClass="required"></asp:Label>
                                                    <asp:DropDownList ID="ddlScheduleEventType" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlScheduleEventType_OnSelectedIndexChanged"
                                                        AutoPostBack="true" runat="server">
                                                        <asp:ListItem Selected="True" Text="Select" Value=""></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblScheduleHost" runat="server" Text="Host"></asp:Label>
                                                    <asp:TextBox ID="txtScheduleHost" MaxLength="50" CssClass="form-control form-control-sm" TextMode="SingleLine" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblScheduleProperty" runat="server" Text="Property" CssClass="required"></asp:Label>
                                                    <asp:DropDownList ID="lbScheduleProperty" runat="server" CssClass="form-control form-control-sm">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="form-group col-2 col-md-2">
                                                    <asp:Label ID="lblScheduleOffer" runat="server" Text="Offer"></asp:Label>
                                                    <asp:TextBox ID="txtOffer" TextMode="SingleLine" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-1 col-md-1 mt-3 p-1">
                                                    <asp:Button ID="btnScheduleAddOffer" runat="server" CssClass="btn btn-sm btn-success" Text="Add/Change" OnClick="btnScheduleAddOffer_Click" />
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <asp:Label ID="Label5" runat="server" Text="Event Schedule Builder" CssClass="required text-bold"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-2 col-md-2 form-check mt-3 ml-3">
                                                    <asp:RadioButton ID="rdbtnSpecificDate" runat="server" Checked="true" GroupName="EventScheduleOptions" Text="Specific Date" />
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <span>Start Date</span>
                                                    <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtScheduleStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                        <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <span>Start Time</span>
                                                    <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                                        <asp:TextBox ID="txtStartScheduletime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                                        <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <span>End Date</span>
                                                    <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtScheduleEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" onblur="javascript:SetEndTime(this.value)" />
                                                        <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <span>End Time</span>
                                                    <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                                        <asp:TextBox ID="txtScheduleEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                                        <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-2 col-md-2">
                                                    <div class="form-check ml-2">
                                                        <asp:RadioButton ID="rdBtnScheduleWeekly" runat="server" GroupName="EventScheduleOptions" Text="Weekly"></asp:RadioButton>
                                                    </div>
                                                </div>

                                                <div class="col-10 col-md-10">
                                                    <div class="form-check ml-3">
                                                        <asp:CheckBoxList ID="chkLstScheduleWekDays" runat="server" RepeatDirection="Horizontal" Width="60%">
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
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-2 col-md-2 form-check mt-4 ml-3">
                                                    <asp:RadioButton ID="rdBtnScheduleMonthly" runat="server" Text="Monthly" GroupName="EventScheduleOptions"></asp:RadioButton>
                                                </div>

                                                <div class="col-3 col-md-3">
                                                    <span>Days</span>
                                                    <asp:DropDownList ID="ddlScheduleDaysOfMonth" runat="server" CssClass="form-control form-control-sm searchable">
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

                                                <div class="col-3 col-md-3 mt-4">
                                                    <span>of Month</span>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-2 col-md-2 form-check mt-4 ml-3">
                                                    <asp:RadioButton ID="rdBtnScheduleYearly" runat="server" Text="Yearly" GroupName="EventScheduleOptions"></asp:RadioButton>
                                                </div>

                                                <div class="col-3 col-md-3">
                                                    <span>Month</span>
                                                    <asp:DropDownList ID="ddlScheduleMonthsOfYear" runat="server" CssClass="form-control form-control-sm searchable">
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
                                                </div>

                                                <div class="col-3 col-md-3">
                                                    <span>Day</span>
                                                    <asp:DropDownList ID="ddlScheduleDaysOfMonthOfYear" runat="server" CssClass="form-control form-control-sm searchable">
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
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-2 col-md-2 mt-4">
                                                    <asp:Label ID="RadioButton1" runat="server" Text="Recurrence Dates and Time" />
                                                </div>

                                                <div class="col-2 col-md-2 mt-2">
                                                    <span>Start Date</span>
                                                    <div class="input-group date datePicker" id="RcrnceStartDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtScheduleRecurStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input"
                                                            MaxLength="10" AutoPostBack="false" data-target="#RcrnceStartDate" />
                                                        <div class="input-group-append" data-target="#RcrnceStartDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <asp:RadioButton ID="rdBtnScheduleRecurEndBy" runat="server" ClientIDMode="Static" Text="End By"
                                                        Checked="true" GroupName="ScheduleRecurranceGroup"></asp:RadioButton>
                                                    <div class="input-group date datePicker" id="rcrnceEndDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtScheduleRecurEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input"
                                                            MaxLength="10" AutoPostBack="false" data-target="#rcrnceEndDate" onblur="javascript:SetEndTime(this.value)" />
                                                        <div class="input-group-append" data-target="#rcrnceEndDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <asp:RadioButton ID="rdBtnScheduleRecurOccurrences" runat="server" Text="Occurrences" GroupName="ScheduleRecurranceGroup"></asp:RadioButton>
                                                    <asp:TextBox ID="txtScheduleRecurOccurrences" runat="server"
                                                        CssClass="form-control form-control-sm numeric" MaxLength="7"></asp:TextBox>
                                                </div>

                                                <div class="col col-md mt-2">
                                                    <span>Start Time</span>
                                                    <div class="input-group date timePicker" id="rcrnceStartTime" data-target-input="nearest">
                                                        <asp:TextBox ID="txtScheduleRecurStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker"
                                                            runat="server" data-target="#rcrnceStartTime"></asp:TextBox>
                                                        <div class="input-group-append" data-target="#rcrnceStartTime" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col col-md mt-2">
                                                    <span>End Time</span>
                                                    <div class="input-group date timePicker" id="rcrnceEndTime" data-target-input="nearest">
                                                        <asp:TextBox ID="txtScheduleRecurEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker"
                                                            runat="server" data-target="#rcrnceEndTime"></asp:TextBox>
                                                        <div class="input-group-append" data-target="#rcrnceEndTime" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-1 col-md-1 mt-2">
                                                    <asp:Label ID="lblScheduleRecurNights" runat="server" Text="# of Nights:"></asp:Label>
                                                    <asp:TextBox ID="txtScheduleRecurNights" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="7" ReadOnly="true"></asp:TextBox>
                                                </div>
                                            </div>

                                            <asp:Panel ID="pnlAddIntervalCheck" Visible="false" CssClass="row form-group" runat="server">
                                                <div class="col col-md mt-4">
                                                    <asp:CheckBox ID="chkScheduleIsAddInterval" runat="server" Text="Add Interval" AutoPostBack="True" OnCheckedChanged="chkScheduleIsAddInterval_CheckedChanged"></asp:CheckBox>
                                                </div>
                                                <asp:Panel ID="pnlIntervalCheck" class="row col-11 col-md-11" runat="server">
                                                    <div class="col col-md">
                                                        <span>Block Name</span>
                                                        <asp:TextBox ID="txtScheduleIntervalBlockName" CssClass="form-control form-control-sm" MaxLength="50"
                                                            TextMode="SingleLine" runat="server"></asp:TextBox>
                                                    </div>

                                                    <div class="col col-md">
                                                        <span>Minutes</span>
                                                        <asp:TextBox ID="txtScheduleIntervalMinutes" TextMode="SingleLine" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="7"></asp:TextBox>
                                                    </div>

                                                    <div class="col col-md">
                                                        <span>Occurrences</span>
                                                        <asp:TextBox ID="txtScheduleIntervalOccurrences" TextMode="SingleLine" CssClass="form-control form-control-sm numeric"
                                                            MaxLength="7" runat="server"></asp:TextBox>
                                                    </div>

                                                    <div class="col col-md">
                                                        <span>Block Count</span>
                                                        <asp:TextBox ID="txtScheduleIntervalBlockCount" TextMode="SingleLine"
                                                            Class="form-control form-control-sm numeric" MaxLength="7" runat="server"></asp:TextBox>
                                                    </div>

                                                    <div class="col col-md">
                                                        <span>Block Overage</span>
                                                        <asp:TextBox ID="txtScheduleIntervalBlockOverage" TextMode="SingleLine"
                                                            CssClass="form-control form-control-sm numeric" MaxLength="7" runat="server"></asp:TextBox>

                                                    </div>

                                                    <div class="col col-md mt-3 p-1">
                                                        <asp:DropDownList ID="ddlScheduleIntervalBlockOverage" runat="server" CssClass="form-control form-control-sm">
                                                            <asp:ListItem Text="%" Value="1"></asp:ListItem>
                                                            <asp:ListItem Text="#" Value="2"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div class="col col-md">
                                                        <span>Block Offer</span>
                                                        <asp:TextBox ID="txtScheduleIntervalOffer" TextMode="SingleLine" CssClass="form-control form-control-sm"
                                                            runat="server"></asp:TextBox>

                                                    </div>

                                                    <div class="col col-md mt-3 p-1">
                                                        <asp:Button ID="btnScheduleIntervalOffer" runat="server" CssClass="btn btn-sm btn-success" Text="Add/Change"
                                                            OnClick="btnScheduleIntervalOffer_Click" />
                                                    </div>
                                                </asp:Panel>
                                            </asp:Panel>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblMessage" ForeColor="Red" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button runat="server" Text="Save" CssClass="btn btn-sm btn-info" ID="btnSaveSchedule"
                                                OnClick="btnSaveSchedule_Click" />
                                            <asp:Button ID="btnCancelSchedule" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                                                OnClick="btnCancelSchedule_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div>
                <asp:HiddenField ID="hdnError" runat="server" />
                <asp:HiddenField ID="hdnMasterStartdate" runat="server" />
                <asp:HiddenField ID="hdnMasterEnddate" runat="server" />
                <asp:HiddenField ID="hdnOccurEnddate" runat="server" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div id="divOfferSearchPopup" class="modal fade">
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

    <script type="text/javascript">
        $('.clrbtSpecificDate').on('click', function () {
            $("[id*=chkLstScheduleWekDays] input").removeAttr("checked");
            $('.EnableDisableSpecificStartdateImage').attr("disabled", false);
            $('.EnableDisableSpecificEnddateImage').attr("disabled", false);
            $('.EnableDisableWeeklyChk').attr("disabled", true);
            $('.EnableDisableMonthlyDDL').attr("disabled", true);
            $('.EnableDisableYearDDl').attr("disabled", true);
            $('.EnableDisableDayDDl').attr("disabled", true);
            $('.EnableDisableSpecificStartdateTxt').attr("disabled", false);
            $('.EnableDisableSpecificStartTimeTxt').attr("disabled", false);
            $('.EnableDisableSpecificEnddateTxt').attr("disabled", false);
            $('.EnableDisableSpecificEndTimeTxt').attr("disabled", false);
            $('.EnableDisableMonthlyDDL').val('1');
            $('.EnableDisableYearDDl').val('1');
            $('.EnableDisableDayDDl').val('1');
            $('.EnableDisableScheduleRecurStartDateTxt').val('');
            $('.EnableDisableEndByTxt').val('');
            $('.EnableDisableOccurrrenceTxt').val('');
            $('.EnableDisableScheduleRecurStartTimeTxt').val('');
            $('.EnableDisableScheduleRecurEndTimeTxt').val('');
            $('.EnableDisableScheduleRecurStartDateTxt').attr("disabled", true);
            $('.EnableDisableScheduleRecurStartDateImg').attr("disabled", true);
            $('.clrbtEndBy').attr("disabled", true);
            $('.EnableDisableEndByTxt').attr("disabled", true);
            $('.EnableDisableEndByImage').attr("disabled", true);
            $('.clrbtOccurrence').attr("disabled", true);
            $('.EnableDisableOccurrrenceTxt').attr("disabled", true);
            $('.EnableDisableScheduleRecurStartTimeTxt').attr("disabled", true);
            $('.EnableDisableScheduleRecurEndTimeTxt').attr("disabled", true);
        });

        $('.clrbtWeekly').on('click', function () {
            $('.EnableDisableWeeklyChk').attr("disabled", false);
            $('.EnableDisableSpecificStartdateImage').attr("disabled", true);
            $('.EnableDisableSpecificEnddateImage').attr("disabled", true);
            $('.EnableDisableMonthlyDDL').attr("disabled", true);
            $('.EnableDisableYearDDl').attr("disabled", true);
            $('.EnableDisableDayDDl').attr("disabled", true);
            $('.EnableDisableSpecificStartdateTxt').attr("disabled", true);
            $('.EnableDisableSpecificStartTimeTxt').attr("disabled", true);
            $('.EnableDisableSpecificEnddateTxt').attr("disabled", true);
            $('.EnableDisableSpecificEndTimeTxt').attr("disabled", true);
            $('.EnableDisableSpecificStartdateTxt').val('');
            $('.EnableDisableSpecificStartTimeTxt').val('');
            $('.EnableDisableSpecificEnddateTxt').val('');
            $('.EnableDisableSpecificEndTimeTxt').val('');
            $('.EnableDisableMonthlyDDL').val('1');
            $('.EnableDisableYearDDl').val('1');
            $('.EnableDisableDayDDl').val('1');
            $('.EnableDisableScheduleRecurStartDateTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurStartDateImg').attr("disabled", false);
            $('.clrbtEndBy').attr("disabled", false);
            $('.EnableDisableEndByTxt').attr("disabled", false);
            $('.EnableDisableEndByImage').attr("disabled", false);
            $('.clrbtOccurrence').attr("disabled", false);
            $('.EnableDisableOccurrrenceTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurStartTimeTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurEndTimeTxt').attr("disabled", false);
            document.getElementById("<%=txtScheduleRecurNights.ClientID %>").value = "";

            if ($("#<%= rdBtnScheduleRecurEndBy.ClientID %>").is(":checked")) {
                $('.EnableDisableEndByTxt').attr("disabled", false);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", true);
            }
            if ($("#<%= rdBtnScheduleRecurOccurrences.ClientID %>").is(":checked")) {
                $('.EnableDisableEndByTxt').attr("disabled", true);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", false);
            }
        });

        $('.clrbtMonthly').on('click', function () {
            $("[id*=chkLstScheduleWekDays] input").removeAttr("checked");
            $('.EnableDisableSpecificStartdateImage').attr("disabled", true);
            $('.EnableDisableSpecificEnddateImage').attr("disabled", true);
            $('.EnableDisableMonthlyDDL').attr("disabled", false);
            $('.EnableDisableWeeklyChk').attr("disabled", true);
            $('.EnableDisableYearDDl').attr("disabled", true);
            $('.EnableDisableDayDDl').attr("disabled", true);
            $('.EnableDisableSpecificStartdateTxt').attr("disabled", true);
            $('.EnableDisableSpecificStartTimeTxt').attr("disabled", true);
            $('.EnableDisableSpecificEnddateTxt').attr("disabled", true);
            $('.EnableDisableSpecificEndTimeTxt').attr("disabled", true);
            $('.EnableDisableSpecificStartdateTxt').val('');
            $('.EnableDisableSpecificStartTimeTxt').val('');
            $('.EnableDisableSpecificEnddateTxt').val('');
            $('.EnableDisableSpecificEndTimeTxt').val('');
            $('.EnableDisableYearDDl').val('1');
            $('.EnableDisableDayDDl').val('1');

            $('.EnableDisableScheduleRecurStartDateTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurStartDateImg').attr("disabled", false);
            $('.clrbtEndBy').attr("disabled", false);
            $('.EnableDisableEndByTxt').attr("disabled", false);
            $('.EnableDisableEndByImage').attr("disabled", false);
            $('.clrbtOccurrence').attr("disabled", false);
            $('.EnableDisableOccurrrenceTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurStartTimeTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurEndTimeTxt').attr("disabled", false);
            document.getElementById("<%=txtScheduleRecurNights.ClientID %>").value = "";
            if ($("#<%= rdBtnScheduleRecurEndBy.ClientID %>").is(":checked")) {
                $('.EnableDisableEndByTxt').attr("disabled", false);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", true);
            }
            if ($("#<%= rdBtnScheduleRecurOccurrences.ClientID %>").is(":checked")) {
                $('.EnableDisableEndByTxt').attr("disabled", true);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", false);
            }
        });

        $('.clrbtYearly').on('click', function () {
            $("[id*=chkLstScheduleWekDays] input").removeAttr("checked");
            $('.EnableDisableSpecificStartdateImage').attr("disabled", true);
            $('.EnableDisableSpecificEnddateImage').attr("disabled", true);
            $('.EnableDisableYearDDl').attr("disabled", false);
            $('.EnableDisableDayDDl').attr("disabled", false);
            $('.EnableDisableWeeklyChk').attr("disabled", true);
            $('.EnableDisableMonthlyDDL').attr("disabled", true);
            $('.EnableDisableSpecificStartdateTxt').attr("disabled", true);
            $('.EnableDisableSpecificStartTimeTxt').attr("disabled", true);
            $('.EnableDisableSpecificEnddateTxt').attr("disabled", true);
            $('.EnableDisableSpecificEndTimeTxt').attr("disabled", true);
            $('.EnableDisableMonthlyDDL').val('1');
            $('.EnableDisableSpecificStartdateTxt').val('');
            $('.EnableDisableSpecificStartTimeTxt').val('');
            $('.EnableDisableSpecificEnddateTxt').val('');
            $('.EnableDisableSpecificEndTimeTxt').val('');

            $('.EnableDisableScheduleRecurStartDateTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurStartDateImg').attr("disabled", false);
            $('.clrbtEndBy').attr("disabled", false);
            $('.EnableDisableEndByTxt').attr("disabled", false);
            $('.EnableDisableEndByImage').attr("disabled", false);
            $('.clrbtOccurrence').attr("disabled", false);
            $('.EnableDisableOccurrrenceTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurStartTimeTxt').attr("disabled", false);
            $('.EnableDisableScheduleRecurEndTimeTxt').attr("disabled", false);
            document.getElementById("<%=txtScheduleRecurNights.ClientID %>").value = "";
            if ($("#<%= rdBtnScheduleRecurEndBy.ClientID %>").is(":checked")) {
                $('.EnableDisableEndByTxt').attr("disabled", false);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", true);
            }
            if ($("#<%= rdBtnScheduleRecurOccurrences.ClientID %>").is(":checked")) {
                $('.EnableDisableEndByTxt').attr("disabled", true);
                $('.EnableDisableEndByImage').attr("disabled", true);
                $('.EnableDisableOccurrrenceTxt').attr("disabled", false);
            }
        });

        $('.clrbtEndBy').on('click', function () {
            $('.EnableDisableEndByTxt').attr("disabled", false);
            $('.EnableDisableOccurrrenceTxt').attr("disabled", true);
            $('.EnableDisableEndByImage').attr("disabled", false);
            $('.EnableDisableOccurrrenceTxt').val('');
        });

        $('.clrbtOccurrence').on('click', function () {
            $('.EnableDisableEndByImage').attr("disabled", true);
            $('.EnableDisableOccurrrenceTxt').attr("disabled", false);
            $('.EnableDisableEndByTxt').attr("disabled", true);
            $('.EnableDisableEndByTxt').val('');
        });
    </script>
</asp:Content>
