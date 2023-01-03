<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucEventBlock.ascx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.ucEventBlock" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.EditorControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>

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

        $(document).ready(function () {
            isNumber();
        });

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
        function SuccessMessage(msg, redirection) {
            $("#dvDilog").removeClass("displayNone");
            $("#lblSucessNotification").text(msg);
            document.getElementById("<%=hdnRedirectionEnabled.ClientID%>").value = redirection;
            return false;
        }
        function SuccessMessageValidation(msg) {
            $("#dvDilogs").removeClass("displayNone");
            $("#lblSucessNotifications").text(msg);
            return false;
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#lblSucessNotification").text('');
            return false;
        }
        function ClosepopUp() {
            $("#dvDilogs").addClass("displayNone");
            $("#lblSucessNotifications").text('');
            return false;
        }

        $(document).on('click', '#txtAddReservationStart', function () {
            $(this).datepicker().on('changeDate', dateChangedStart);
        });

        $(document).on('click', '#txtAddReservationEnd', function () {
            $(this).datepicker().on('changeDate', dateChangedend);
        });


        function dateChangedStart(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (month.toString().length == 1) {
                    month = "0" + month;
                }
                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtAddReservationStart.ClientID%>").value = output;
                CompareDatesStart();
            }
        }

        function dateChangedend(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (month.toString().length == 1) {
                    month = "0" + month;
                }
                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtAddReservationEnd.ClientID%>").value = output;
                CompareDates();
            }
        }

        function CompareDates() {
            var dateStart = document.getElementById("<%=txtAddReservationStart.ClientID%>").value;
            var endDate = document.getElementById("<%=txtAddReservationEnd.ClientID%>").value;
            if ((dateStart != "") && (endDate != "")) {
                var dateFirst = dateStart.split('/')
                var dateSecond = endDate.split('/')
                var today = new Date();
                today.setHours(0, 0, 0, 0);
                var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
                var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
                if (current < value) {
                    SuccessMessageValidation('End date cannot be less than Start Date');
                    document.getElementById("<%=txtAddReservationEnd.ClientID%>").value = "";
                } else if (current < today) {
                    SuccessMessageValidation('End date cannot be less than Today\'s date.');
                    document.getElementById("<%=txtAddReservationEnd.ClientID%>").value = "";
                }
            }
        }

        function CompareDatesStart() {
            var dateStart = document.getElementById("<%=txtAddReservationStart.ClientID%>").value;
            var endDate = document.getElementById("<%=txtAddReservationEnd.ClientID%>").value;
            if ((dateStart != "") && (endDate != "")) {
                var dateFirst = dateStart.split('/')
                var dateSecond = endDate.split('/')
                var today = new Date();
                today.setHours(0, 0, 0, 0);
                var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
                var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
                if (current < value) {
                    document.getElementById("<%=txtAddReservationEnd.ClientID%>").value = dateStart;
                } else if (value < today) {
                    SuccessMessageValidation('Start date cannot be less than Today\'s date.');
                    document.getElementById("<%=txtAddReservationStart.ClientID%>").value = "";
                }
            }
        }
        function Event_set_str_date1(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtAddEventStart.ClientID %>").focus();

            document.getElementById("<%=txtAddEventStart.ClientID %>").value = Dt.format("MM/dd/yyyy");

            EventCheckDate();
        }
        function Event_set_str_date2(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById("<%=txtAddEventEnd.ClientID %>").focus();

            document.getElementById("<%=txtAddEventEnd.ClientID %>").value = Dt.format("MM/dd/yyyy");

            EventCheckDate();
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

    <asp:UpdatePanel ID="updPnlEvntBlck" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="pnlEvntBlock" runat="server">
                <div class="modal-body">
                    <div class="row">
                        <div class="form-group col-4 col-md-4">
                            <asp:Label ID="lblAddEventName" runat="server" Text="Event Name"></asp:Label>
                            <asp:TextBox ID="txtAddEventName" runat="server" CssClass="form-control form-control-sm" ReadOnly="true" Enabled="false"></asp:TextBox>
                        </div>

                        <div class="form-group col-4 col-md-4">
                            <asp:Label ID="lblAddEventCode" runat="server" Text="Event Code"></asp:Label>
                            <asp:TextBox ID="txtAddEventCode" runat="server" CssClass="form-control form-control-sm" ReadOnly="true" Enabled="false"></asp:TextBox>
                        </div>

                        <div class="form-group col-4 col-md-4">
                            <span>Block Name<span style="color:red">*</span></span>
                            <asp:TextBox ID="txtAddBlockName" MaxLength="100" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row">
                        <div class="form-group col-4 col-md-4">
                            <span>Block Count<span style="color:red">*</span></span>
                            <asp:TextBox ID="txtAddBlockCount" class="numeric" CssClass="form-control form-control-sm" runat="server" MaxLength="4"></asp:TextBox>
                        </div>
                        <div class="form-group col-4 col-md-4">
                            <asp:Label ID="lblAddOffer" runat="server" Text="Offer"></asp:Label>
                            <asp:TextBox ID="txtAddChangeOffer" ReadOnly="true" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                        <div class="form-group col-4 col-md-4 mt-3 pt-1">
                            <asp:Button ID="btnAddChangeOffer" runat="server" CssClass="btn-sm btn btn-success" Text="Add/Change" OnClick="btnAddChangeOffer_Click" />
                        </div>
                    </div>

                    <div class="row">
                        <div class="form-group col-2 col-md-2">
                            <asp:Label ID="lblAddBlockOveraage" runat="server" Text="Block Overage"></asp:Label>
                            <asp:TextBox ID="txtAddBlockOverage" class="numeric" CssClass="form-control form-control-sm" runat="server" MaxLength="4"></asp:TextBox>
                        </div>
                        <div class="form-group col-2 col-md-2 mt-3 pt-1">
                            <asp:DropDownList ID="ddlAddBlockOverage" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Text="%" Value="1"></asp:ListItem>
                                <asp:ListItem Text="#" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="form-group col-4 col-md-4">
                            <span>Max # Allowed<span style="color:red">*</span></span>
                            <asp:TextBox ID="txtAddMaxAlowed" class="numeric" CssClass="form-control form-control-sm" runat="server" MaxLength="4"></asp:TextBox>
                        </div>
                        <div class="form-group col-4 col-md-4">
                            <asp:Label ID="lblTier" runat="server" Text="Tier" Visible="false"></asp:Label>
                            <asp:DropDownList ID="ddlAddTier" runat="server" CssClass="form-control form-control-sm" Visible="false"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="row">
                        <div class="form-group col-4 col-md-4">
                            <asp:Label ID="lblAddBlockValue" runat="server" Text="Block Value"></asp:Label>
                            <asp:TextBox ID="txtAddBlockValue" MaxLength="9" CssClass="form-control form-control-sm" class="decimal" runat="server" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"></asp:TextBox>
                        </div>
                        <div class="form-group col-4 col-md-4">
                            <asp:Label ID="lblCostToPatron" runat="server" Text="Cost To Patron"></asp:Label>
                            <span style="color:red">*</span>
                            <asp:TextBox ID="txtCostToPatron" class="decimal" CssClass="form-control form-control-sm" MaxLength="9" runat="server" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"></asp:TextBox>
                        </div>
                        <div class="form-group col-4 col-md-4">
                            <asp:Label ID="lblHotel" runat="server" Text="Hotel Room Type" Visible="false"></asp:Label>
                            <asp:TextBox ID="TxtHotelRoomType" runat="server" CssClass="form-control form-control-sm" MaxLength="50" Visible="false"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div id="dvBcktChrge" class="col-4 col-md-4">
                            <span>Bucket/Consolidated To Charge<span style="color:red">*</span></span>
                            <asp:UpdatePanel ID="updBucktToChrge" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBucketToCharge" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div class="col-4 col-md-4 displayNone">
                            <span>Bucket<span style="color:red">*</span></span>
                            <asp:UpdatePanel ID="PnlSubBucketToCharge" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlSubBucketToCharge" AutoPostBack="false" CssClass="form-control form-control-sm" Enabled="true" runat="server"></asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div class="col-4 col-md-4">
                            <asp:Label ID="Label3" runat="server" Text="Notify Available Count"></asp:Label>
                            <asp:TextBox ID="txtAddNotifyAvailableCount" class="numeric" CssClass="form-control form-control-sm" runat="server" MaxLength="4"></asp:TextBox>
                        </div>
                        <div class="col-4 col-md-4">
                            <span>Notification Email Address</span>
                            <asp:TextBox ID="txtAddNotificationEmailAddress" MaxLength="100" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="form-group col-3 col-md-3">
                            <span>Event Start</span>
                            <div class="input-group date datePicker" id="startEvent" data-target-input="nearest">
                                <asp:TextBox ID="txtAddEventStart" runat="server" CssClass="form-control form-control-sm datetimepicker-input" Enabled="false" ReadOnly="true" MaxLength="10" AutoPostBack="false" data-target="#startEvent" />
                                <div class="input-group-append" data-target="#startEvent" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="form-group col-3 col-md-3">
                            <span>Event Start Time</span>
                            <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                <asp:TextBox ID="txtAddStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" Enabled="false" ReadOnly="true" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="form-group col-3 col-md-3">
                            <span>Event End</span>
                            <div class="input-group date datePicker" id="endEvent" data-target-input="nearest">
                                <asp:TextBox ID="txtAddEventEnd" runat="server" CssClass="form-control form-control-sm datetimepicker-input" Enabled="false" ReadOnly="true" MaxLength="10" AutoPostBack="false" data-target="#endEvent" />
                                <div class="input-group-append" data-target="#endEvent" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="form-group col-3 col-md-3">
                            <span>Event End Time</span>
                            <div class="input-group date timePicker" id="endEndTime" data-target-input="nearest">
                                <asp:TextBox ID="txtAddEventEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" Enabled="false" ReadOnly="true" runat="server" data-target="#endEndTime"></asp:TextBox>
                                <div class="input-group-append" data-target="#endEndTime" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="form-group col-3 col-md-3" id="divReserveStart" runat="server">
                            <asp:Label ID="lblReservationStart" runat="server" Text="Reservation Start" Visible="false"></asp:Label>
                            <div class="input-group date datePicker" id="reserveStart" data-target-input="nearest">
                                <asp:TextBox ID="txtAddReservationStart" runat="server" CssClass="form-control form-control-sm datetimepicker-input" Visible="false" MaxLength="10" AutoPostBack="false" data-target="#reserveStart" />
                                <div class="input-group-append" data-target="#reserveStart" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="form-group col-3 col-md-3" id="divReserveStartTime" runat="server">
                            <span>Reservation Start Time</span>
                            <div class="input-group date timePicker" id="reserveStartTime" data-target-input="nearest">
                                <asp:TextBox ID="txtaddReservationStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" Visible="false" runat="server" data-target="#reserveStartTime"></asp:TextBox>
                                <div class="input-group-append" data-target="#reserveStartTime" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="form-group col-3 col-md-3" id="divReserveEnd" runat="server">
                            <asp:Label ID="lblReservationEnd" runat="server" Text="Reservation End" Visible="false"></asp:Label>
                            <div class="input-group date datePicker" id="reserveEnd" data-target-input="nearest">
                                <asp:TextBox ID="txtAddReservationEnd" runat="server" CssClass="form-control form-control-sm datetimepicker-input" Visible="false" MaxLength="10" AutoPostBack="false" data-target="#reserveEnd" />
                                <div class="input-group-append" data-target="#reserveEnd" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="form-group col-3 col-md-3" id="divReserveEndTime" runat="server">
                            <span>Reservation End Time</span>
                            <div class="input-group date timePicker" id="reserveEndTime" data-target-input="nearest">
                                <asp:TextBox ID="txtaddReservationEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" Visible="false" runat="server" data-target="#reserveEndTime"></asp:TextBox>
                                <div class="input-group-append" data-target="#reserveEndTime" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-12 col-md-12 text-center">
                            <asp:Label ID="lblAddErrorMsg" runat="server" ForeColor="Red"></asp:Label>
                        </div>
                    </div>

                    <div class="row">
                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div>
                                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed; top: 40%; left: 60%;" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                </div>

                <div class="modal-footer">
                    <div class="row pt-2">
                        <div class="col-12">
                            <asp:UpdatePanel ID="updPnlCmd" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlCmd" runat="server">
                                        <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="Cancel" data-dismiss="modal" />
                                        <asp:Button ID="btnAddEventBlockSave" ValidationGroup="SaveEvent" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnAddEventBlockSave_Click" />
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div class="ig-dialog displayNone ig_dialog2" style="height: 200px!important; background: #fff" id="dvDilog">
        <div id="dvHeader">Event Block</div>
        <div style="text-align: center;">
            <div class="grid" style="width: 100%; margin-top: 50px;">
                <asp:Label ID="lblSucessNotification" runat="server" Style="text-align: center;" Font-Size="Small" ClientIDMode="Static"></asp:Label>
                <div style="margin-top: 20px;">
                    <asp:Button runat="server" ID="btnClose" CssClass="btn btn-success" Text="OK" OnClick="btnClose_Click" />
                </div>
            </div>
        </div>
    </div>

    <div class="ig-dialog displayNone ig_dialog2" style="height: 200px!important; background: #fff" id="dvDilogs">
        <div id="dvHeaders">Event Block</div>
        <div style="text-align: center;">
            <div class="grid" style="width: 100%; margin-top: 50px;">
                <asp:Label ID="lblSucessNotifications" runat="server" Style="text-align: center;" Font-Size="Small" ClientIDMode="Static"></asp:Label>
                <div style="margin-top: 20px;">
                    <asp:Button runat="server" ID="btnCloses" CssClass="btn btn-success" Text="OK" OnClientClick="return ClosepopUp();" />
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hdnBlockID" runat="server" />
    <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />

<script type="text/javascript">

    // Getting called after page postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        $('.searchable').select2({});
        $('.datePicker').datetimepicker({
            format: 'L'
        });
    }

    $(document).ready(function () {
        $('.datePicker').datetimepicker({
            format: 'L'
        });

        $(function () {
            $('.searchable').select2({});
        });
    });
</script>

