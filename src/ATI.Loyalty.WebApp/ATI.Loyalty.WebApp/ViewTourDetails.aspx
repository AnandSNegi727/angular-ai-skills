<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewTourDetails.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewTourDetails" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagPrefix="uc1" TagName="ucMessage" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="uc2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">

<head id="Head1" runat="server">
    <title>Oasis Loyalty Web App</title>
    <link href="CSS/CustomGridView.css" rel="stylesheet" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

     <!-- jQuery -->
    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <style>
        .input-group-text {
            font-size: .875rem !important;
            z-index: 0 !important;
        }
    </style>
</head>

<body>
    <script type="text/javascript">
        $(document).ready(function () {

            $(".Decimal").bind("paste", function (e) {
                return false;
            });
            $(".Decimal").bind("drop", function (e) {
                return false;
            });
        });
        // for start time validation




        function IsDecimal(txt, event) {
            var charCode = (event.which) ? event.which : event.keyCode

            if (charCode == '8') {
                return true;
            }
            if (charCode == 46) {
                if (txt.value.indexOf(".") < 0)
                    return true;
                else
                    return false;
            }

            if (txt.value.indexOf(".") > 0) {
                var txtlen = txt.value.length;
                var dotpos = txt.value.indexOf(".");
                if ((txtlen - dotpos) > 2)
                    return false;
            }

            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;


        }

        function SuccessMessage(msg, redirection) {
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });
            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);

            document.getElementById('dvDilog').style.display = 'block';
            document.getElementById('messagearea').innerHTML = msg;
        }

        function validateTime(sTime) {
            var filter = /^([0]?[1-9]|1[0-2]):([0-5]\d)\s?(AM|PM)$/i;
            if (filter.test(sTime)) {
                return true;
            }
            else {
                return false;
            }
        }

        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#messagearea").text('');
            return false;
        }

        function isNumber() {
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

            $(".Decimal").bind("paste", function (e) {
                return false;
            });
            $(".Decimal").bind("drop", function (e) {
                return false;
            });

            $('.ig-dialog .ig_Header').addClass('bg-color');
        });

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function editClick() {
            $('#<%= txtArrivalTime.ClientID %>').blur(function () {
                var txtTime = $('#<%= txtArrivalTime.ClientID %>').val();
                if (validateTime(txtTime) || txtTime.length == 0) {
                    return true;
                }
                else {
                    $('#<%= txtArrivalTime.ClientID %>').val('');
                    return false;
                }
            });

            // for end time validation
            $('#<%= txtDepartTime.ClientID %>').blur(function () {
                var txtTime = $('#<%= txtDepartTime.ClientID %>').val();
            if (validateTime(txtTime) || txtTime.length == 0) {
                return true;
            }
            else {
                $('#<%= txtDepartTime.ClientID %>').val('');

                return false;
            }
        });
        }

        function isNumber() {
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

        function IsDecimal(txt, event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode == '8') {
                return true;
            }
            if (charCode == 46) {
                if (txt.value.indexOf(".") < 0)
                    return true;
                else
                    return false;
            }
            if (txt.value.indexOf(".") > 0) {
                var txtlen = txt.value.length;
                var dotpos = txt.value.indexOf(".");
                if ((txtlen - dotpos) > 2)
                    return false;
            }
            // We are filtering in character which is printable character (whose ASCII code is above 31) and which is a digit (between ASCII codes 48 and 57.) and which is not 0 when text value is empty(to avoid zero amount).
            if ((txt.value == "" && charCode == 48) || charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function set_str_date1(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('txtStartDate').focus();
            document.getElementById('txtStartDate').value = Dt.format("MM/dd/yyyy");
        }


        function setDate(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('txtEndDate').focus();
            document.getElementById('txtEndDate').value = Dt.format("MM/dd/yyyy");
        }

        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        function CallPopUp(Title) {
            switch (Title) {
                case 'BROWSE':
                    //parent.idHideDialogBox.click();
                    //parent.idBrowseFile.click();
                    parent.showModelPopup('Browse File', 'BrowseFile.aspx?Child=0', '', '', '', '100px');
                    break;
                case 'ADD':
                    //parent.idHideDialogBox.click();
                    //parent.idAddFile.click();
                    parent.showModelPopup('Search', 'ScheduleTourSearch.aspx?Child=0', '', '', '', '500px');
                    //launchDialogBox('Schedule Tour Search', '.aspx?Child=0', 'Search', 1);
                    break;

            }
        }

        function showProgressBar() {
            document.getElementById('dvProgress').style.display = "block";
        }

        function hideProgressBar() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function PopupPrint(data) {
            var mywindow = window.open("", "print", "height=600,width=800");
            mywindow.document.write(data);
            mywindow.document.close();
            mywindow.focus();
            mywindow.print();
            mywindow.close();
            return true;
        }

        function RefreshGrid() {
            parent.idRefreshSchedule.click();
        }

        function isNumberKeyPress(evt, txtBox) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if ((charCode < 48 || charCode > 57) && charCode != 46) {
                return false;
            }
            else {
                var len = txtBox.value.length;
                var index = txtBox.value.indexOf('.');
                if (index > 0 && charCode == 46) {
                    return false;
                }
            }
            return true;
        }
        function isNumberKeyUp(evt, txtBox) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if ((charCode < 48 || charCode > 57) && charCode != 46) {
                return false;
            }
            else {
                var len = txtBox.value.length;
                var index = txtBox.value.indexOf('.');

                if (index > 0 && charCode == 46) {
                    return false;
                }
                if (index > 0) {
                    var CharAfterdot = len - index - 1
                    if (CharAfterdot > 2) {
                        txtBox.value = txtBox.value.substring(0, index + 3);
                    }
                }

            }
            return true;
        }


        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        function LaunchOfferPopUp(title) {
            $("#divEditOfferPopup .modal-title").html(title);
            $("#divEditOfferPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function LaunchCommisionStartegyPopUp(title) {
            $("#divCommisionStartegyPopup .modal-title").html(title);
            $("#divCommisionStartegyPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideCommisionStartegyPopUp() {
            $('#divCommisionStartegyPopup').modal('hide');
        }

        function LaunchNotificationPopUp(title) {
            $("#divClearPopup .modal-title").html(title);
            $("#divClearPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function LaunchRemovePlayerPopUp(title) {
            $("#divRemovePlayersPopup .modal-title").html(title);
            $("#divRemovePlayersPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseRemovePlayerPopup() {
            $('#divRemovePlayersPopup').modal('hide');
        }

        function LaunchUpdateStatusPopUp(title) {
            $("#divUpdateStatusPopup .modal-title").html(title);
            $("#divUpdateStatusPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseEditOfferPopup() {
            $('#divEditOfferPopup').modal('hide');
        }
        function ShowLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("<%=btnSave.ClientID%>").style.display = "none";
        }

        function AuthenticationPopup(title) {
            $("#divAuthentication .modal-title").html(title);
            $("#divAuthentication").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp() {
            $('#divAuthentication').modal('hide');
        }
        function UpdatelblArrivedMessage(lbltext) {
            document.getElementById("lblArrivedMessage").innerHTML = lbltext;
        }
        function LaunchGroupSearchPopup(title) {

            $("#divGroupSearchPopup .modal-title").html(title);
            $("#divGroupSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }
    </script>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 1000000; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        </td>
                    </tr>
                </table>
            </center>
        </div>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div id="dvContent" class="card-body scroll-y" style="height: 500px;">
                        <asp:UpdatePanel ID="UpdERTest" runat="server">
                            <ContentTemplate>

                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblAgreement" Text="<%$ Resources: lblAgreementTxt %>" runat="server"></asp:Label>
                                        <asp:Label ID="lblAgreementId" Text="<%$ Resources: lblAgreementIdTxt %>" Visible="false" runat="server"></asp:Label>
                                        <asp:Label ID="lblAgreementScheduleID" Text="<%$ Resources: lblAgreementScheduleIDTxt %>" Visible="false" runat="server"></asp:Label>

                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblAgreementValue" CssClass="lblTourFields" Text="" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblScheduleName" Text="<%$ Resources: lblScheduleNameTxt %>" runat="server" BackColor="Transparent" BorderStyle="None"></asp:Label>

                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblScheduleNameValue" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblDestination" Text="<%$ Resources: lblDestinationTxt %>" runat="server"></asp:Label>
                                        <asp:Label ID="lblPropertyID" Visible="false" Text="" runat="server"></asp:Label>

                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblDestinationValue" Text="" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblStartDate" Text="<%$ Resources: lblStartDateTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <div class="input-group date" id="eventStartDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input"
                                                onkeypress="return false;" onkeydown="return false;" OnTextChanged="UpdateNight" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                            <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker" id="startDateCal" runat="server">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>

                                </div>

                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblOperator" Text="<%$ Resources: lblOperatorTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblOperatorValue" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblArrivalTime" Text="<%$ Resources: lblArrivalTimeTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblArrivalTimeValue" runat="server"></asp:Label>
                                        <asp:Panel ID="pnlArrivalTime" runat="server" Visible="false">
                                            <div class="input-group date timePicker" id="arvlstartTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtArrivalTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" data-target="#arvlstartTime"
                                                    AutoPostBack="true" OnTextChanged="UpdateNight" runat="server"></asp:TextBox>
                                                <div class="input-group-append" data-target="#arvlstartTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblCarrier" Text="<%$ Resources: lblCarrierTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblCarrierValue" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblEndDate" Text="<%$ Resources: lblEndDateTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <div class="input-group date" id="eventEndDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtEndDate" runat="server" onkeypress="return false;" onkeydown="return false;" OnTextChanged="UpdateNight"
                                                CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                            <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker" id="endDayeCal" runat="server">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>


                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblCityOfOrigin" Text="<%$ Resources: lblCityOfOriginTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblCOO" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblDepartTime" Text="<%$ Resources: lblDepartTimeTxt %>" runat="server"></asp:Label>

                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblDepartTimeValue" runat="server"></asp:Label>
                                        <asp:Panel ID="pnlDepartTime" runat="server" Visible="false">
                                            <div class="input-group date timePicker" id="departTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtDepartTime" CssClass="form-control form-control-sm datetimepicker-input"
                                                    runat="server" AutoPostBack="true" OnTextChanged="UpdateNight"></asp:TextBox>
                                                <div class="input-group-append" data-target="#departTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </div>

                                </div>
                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblType" Text="<%$ Resources: lblTypeTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblTypeValue" Text="" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblNoOfNight" Text="<%$ Resources: lblNoOfNightTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">

                                        <asp:Label ID="lblNoOfNightValue" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblScheduleType" Text="<%$ Resources: lblScheduleTypeTxt %>" runat="server"></asp:Label>

                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblScheduleTypeValue" Text="" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblOffer" Text="<%$ Resources: lblOfferTxt %>" runat="server"></asp:Label>
                                        <asp:HiddenField ID="hdnCompItemId" runat="server" />
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblOfferValue" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row form-group" style="margin-left: 80%">
                                    <div class="col-12">
                                        <asp:Button ID="btnChange" Visible="false" runat="server" CssClass="btn btn-sm btn-primary"
                                            Text="Add/Change" OnClick="btnChangeOffer_Click" />
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblConfirmation" Text="<%$ Resources: lblConfirmationTxt %>" runat="server"></asp:Label>

                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblConfirmationValue" Text="" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblLetterTemplate" Text="<%$ Resources: lblLetterTemplateTxt %>" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:DropDownList ID="letterTmpltCmbBox" runat="Server" CssClass="form-control form-control-sm" Enabled="false">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-12" style="margin-top: 2px">
                                        <asp:Button ID="btnPrint" runat="server" CssClass="btn btn-sm btn-warning fa-pull-right" Text="<%$Resources:btnPrintTxt %>"
                                            OnClientClick="showProgressBar();" OnClick="btnPrint_Click" />
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblPassengers" Text="<%$ Resources: lblPassengersTxt %>" runat="server"></asp:Label>
                                        <br />
                                        <asp:Label ID="lblPassengersValue" Text="" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblStatus" Text="<%$ Resources: lblStatusTxt %>" runat="server"></asp:Label>
                                        <asp:DropDownList ID="statusCmbBox" runat="server" CssClass="form-control form-control-sm" Enabled="false" OnSelectedIndexChanged="statusCmbBox_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-4 col-md-4 mt-4">
                                        <asp:DropDownList ID="DdlBucket" runat="server" CssClass="form-control form-control-sm" Enabled="false">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblMeals" Text="<%$ Resources: lblMealsTxt %>" runat="server"></asp:Label>
                                        <asp:TextBox ID="lblMealsValue" MaxLength="15" CssClass="Decimal form-control form-control-sm" BorderStyle="None" ReadOnly="true" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblAdCoop" Text="<%$ Resources: lblAdCoopTxt %>" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtAdcoopValue" MaxLength="15" CssClass="form-control form-control-sm Decimal " BorderStyle="None" ReadOnly="true" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblOtherDebts" Text="<%$ Resources: lblOtherDebtsTxt %>" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtOtherDebtsValue" MaxLength="15" CssClass="Decimal form-control form-control-sm" BorderStyle="None" ReadOnly="true" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblCommisionStrategy" Text="<%$ Resources: lblCommisionStrategyTxt %>" runat="server"></asp:Label>

                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Label ID="lblCommisionStrategyValue" CssClass="lblTourFields" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-2 col-md-2">
                                        <asp:Label ID="lblAmountValue" runat="server" Text="<%$ Resources: lblAmountValueTxt %>" Visible="False"></asp:Label>
                                        <asp:Label ID="lblhiddenMaxValue" runat="server" Text="Label" Visible="False"></asp:Label>
                                    </div>
                                    <div class="col-3 col-md-3">
                                        <asp:Button ID="btnEdit" OnClick="btnEdit_Click" runat="server" Visible="true" CssClass="btn btn-sm btn-info"
                                            Text="<%$Resources:btnEditTxt %>" />
                                        <asp:Button ID="btnChangeCommission" OnClick="btnChangeCommission_Click" runat="server" Visible="false" CssClass="btn btn-sm btn-success" Text="Change" />
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-8 col-md-8">
                                        <asp:Label ID="Label3" style="vertical-align: top;" Text="<%$ Resources: Label3Txt %>" runat="server"></asp:Label>
                                        <textarea cols="45" rows="3" runat="server" disabled="disabled" id="txtComments"></textarea>
                                    </div>
                                    <div class="col col-md">
                                        <asp:Button ID="btnCancel" OnClientClick="showProgressBar();" OnClick="btnCancel_Click"
                                            runat="server" Visible="false" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:btnCancelTxt %>" />
                                    </div>
                                    <div class="col col-md">
                                        <button class="btn btn-sm btn-info w-auto h-auto pull-right" id="authorizing" style="display: none; width: 65px !important" disabled>
                                            <span class="spinner-border spinner-border-sm"></span>
                                            <%= Localize("btnSaveTxt") %>
                                        </button>
                                        <asp:Button ID="btnSave" OnClick="btnSave_Click" Visible="false" runat="server" CssClass="btn btn-sm btn-info" OnClientClick="ShowLoadButton();"
                                            Text="<%$Resources:btnSaveTxt %>" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-12 col-md-12 text-center">
                                        <asp:Label ID="lblTourDetails" runat="server" CssClass="error"></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <div class="row">
                            <div class="col-12 col-md-12">
                                <asp:UpdatePanel runat="server" ID="pnlPlayerGrid" UpdateMode="Always" EnableViewState="true">
                                    <ContentTemplate>
                                        <ig:WebDataGrid ID="grdTourDetail" runat="server" Width="99%" Height="150px" border="0"
                                            ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                            DataKeyFields="UniversalPlayerID" key="UniversalPlayerID" autogeneratebands="False"
                                            AutoGenerateColumns="False" EnableDataViewState="True" OnPageIndexChanged="wdgPlayerDetails_PageIndexChanged" OnDataFiltering="wdgPlayerDetails_DataFiltering">
                                            <Columns>
                                                <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID" Width="100px">
                                                    <Header Text="<%$ Resources: GrdHeaderUniversalIDTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="FirstName" Key="FirstName">
                                                    <Header Text="<%$ Resources: GrdHeaderFirstNameTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="LastName" Key="LastName">
                                                    <Header Text="<%$ Resources: GrdHeaderLastNameTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="DOB" Key="DOB" DataFormatString="{0:MM/dd/yyyy}" Width="60px">
                                                    <Header Text="<%$ Resources: GrdHeaderDobTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="Address" Key="Address">
                                                    <Header Text="<%$ Resources: GrdHeaderAddressTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="City" Key="City">
                                                    <Header Text="<%$ Resources: GrdHeaderCityTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="State" Key="State">
                                                    <Header Text="<%$ Resources: GrdHeaderStateTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="Tier" Key="Tier">
                                                    <Header Text="<%$ Resources: GrdHeaderTierTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="GroupName" Key="GroupName" Hidden="true">
                                                    <Header Text="<%$ Resources: GrdHeaderGroupNameTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:TemplateDataField Key="Remove">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnRemove" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png"
                                                            OnClientClick="showProgressBar();" OnClick="btnRemove_Click" />
                                                    </ItemTemplate>
                                                    <Header Text="<%$ Resources: GrdHeaderRemoveTxt %>"></Header>
                                                </ig:TemplateDataField>
                                                <ig:BoundDataField DataFieldName="CardNumber" Key="CardNumber" Hidden="true">
                                                    <Header Text="<%$ Resources: GrdHeaderCardNumberTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="ZipCode" Key="ZipCode" Hidden="true">
                                                    <Header Text="<%$ Resources: GrdHeaderZipCodeTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="Country" Key="Country" Hidden="true">
                                                    <Header Text="<%$ Resources: GrdHeaderCountryTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="CreatedBy" Key="CreatedBy" Hidden="true">
                                                    <Header Text="<%$ Resources: GrdHeaderCreatedByTxt %>"></Header>
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="CreatedDate" Key="CreatedDate" Hidden="true">
                                                    <Header Text="<%$ Resources: GrdHeaderCreatedDateTxt %>"></Header>
                                                </ig:BoundDataField>
                                            </Columns>
                                            <Behaviors>
                                                <ig:Sorting>
                                                </ig:Sorting>
                                                <ig:Activation Enabled="true" />
                                                <ig:Filtering EnableInheritance="True">
                                                </ig:Filtering>
                                                <ig:Paging PageSize="10" Enabled="true">
                                                </ig:Paging>
                                                <ig:ColumnResizing Enabled="true">
                                                </ig:ColumnResizing>
                                            </Behaviors>
                                            <EmptyRowsTemplate>
                                                <span><%=Localize("NoDataFound") %></span>
                                            </EmptyRowsTemplate>
                                        </ig:WebDataGrid>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <div class="card-footer text-right">
                        <asp:Panel runat="server" ID="Panel1">
                            <asp:Button ID="btnAddRemoveGroup" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:btnAddGroup %>" OnClick="btnAddRemoveGroup_Click" Visible="false"/>
                            <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:btnAddTxt %>" OnClick="btnAdd_Click" />
                            <asp:Button ID="btnImport" runat="server" CssClass="btn btn-sm btn-success" Text="<%$Resources:btnImportTxt %>" OnClick="btnImport_Click" />
                            <asp:Button ID="btnExportPDF" OnClick="btnExportPDF_Click" runat="server" CssClass="btn btn-sm btn-primary"
                                Text="<%$Resources:btnExportPDFTxt %>" />
                            <asp:Button ID="btnExportExcel" OnClick="btnExportExcel_Click" runat="server" CssClass="btn btn-sm btn-primary"
                                Text="<%$Resources:btnExportExcelTxt %>" />
                            <asp:Button ID="btnClear" runat="server" OnClick="btnClear_Click" CssClass="btn btn-sm btn-warning" Text="<%$Resources:btnClearTxt %>" />
                            <asp:Button ID="btnClose" runat="server" OnClientClick="Cancel();" CssClass="btn btn-sm btn-secondary"
                                Text="<%$Resources:btnCloseTxt %>" />
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>

        <%-- These are the PopUps--%>

        <%-- Button Add/change pop up --%>
        <div id="divCommisionStartegyPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">EDIT COMMISSION STRATEGY</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="updatePanel">
                        <ContentTemplate>
                            <asp:Panel ID="pnlPopupValidation" runat="server">
                                <div class="modal-body">
                                    <div class="row form-group">
                                        <div class="col0 col-md0 mt-1">
                                            <asp:RadioButton ID="rbPerCustomer" GroupName="commission" runat="server" />
                                        </div>
                                        <div class="col-5 col-md-5">
                                            <span><%=Localize("PerCustomerTxt") %></span>
                                            <asp:TextBox ID="txtPerCustomer" oncopy="return false" onpaste="return false" oncut="return false" onkeypress="return IsDecimal(this,event);"
                                                CssClass="form-control form-control-sm Decimal" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col0 col-md0 mt-1">
                                            <asp:RadioButton ID="rbCustomerSpend" GroupName="commission" runat="server" />
                                        </div>
                                        <div class="col-5 col-md-5">
                                            <span><%=Localize("CustomerSpendTxt") %></span>
                                            <asp:TextBox ID="txtCustomerSpend" oncopy="return false" onpaste="return false" oncut="return false" onkeypress="return IsDecimal(this,event);"
                                                CssClass="form-control form-control-sm Decimal" runat="server"></asp:TextBox>
                                        </div>
                                    </div>


                                    <div class="row form-group">
                                        <div class="col0 col-md0 mt-1">
                                            <asp:RadioButton ID="rbPerBus" GroupName="commission" runat="server" />
                                        </div>
                                        <div class="col-5 col-md-5">
                                            <span><%=Localize("PerBusTxt") %></span>
                                            <asp:TextBox ID="txtPerBus" CssClass="form-control form-control-sm Decimal" oncopy="return false" onpaste="return false" oncut="return false"
                                                onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col0 col-md0 mt-1">
                                            <asp:RadioButton ID="rbTieredStrategy" GroupName="commission" runat="server" />
                                        </div>
                                        <div class="col-5 col-md-5">
                                            <asp:Label runat="server" Visible="false" ID="lblTieredID"></asp:Label>
                                            <span><%=Localize("TieredStrategyTxt") %></span>
                                            <asp:DropDownList ID="ddlTieredStrategy" CssClass="form-control form-control-sm" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="modal-footer">
                                <div class="row pt-2">
                                    <div class="col-12">
                                        <asp:Button ID="btnCancelCommission" CssClass="btn btn-sm btn-secondary" data-dismiss="modal" runat="server" Text="<%$Resources:btnCancelCommissionTxt %>" OnClick="btnCancelCommission_Click" />
                                        <asp:Button ID="btnSaveCommission" CssClass="btn btn-sm btn-info" runat="server" Text="<%$Resources:btnSaveCommissionTxt %>" OnClick="btnSaveCommission_Click" />
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <%-- Button Add/change pop up --%>
        <div id="divEditOfferPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">EDIT BENEFITS</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="upOffer">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <asp:CheckBox ID="chkComp" runat="server" Text="Comp" AutoPostBack="true" OnCheckedChanged="ChkboxChanged_Click" />
                                    </div>
                                    <div class="col col-md">
                                        <asp:DropDownList ID="ddlComp" Enabled="false" CssClass="form-control form-control-sm searchable" runat="server">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md">
                                        <asp:CheckBox ID="chkBucketAward" runat="server" Text="Bucket Award" AutoPostBack="true" OnCheckedChanged="ChkboxChanged_Click" />
                                    </div>
                                    <div class="col col-md">
                                        <asp:DropDownList ID="ddlBucketAwards" Enabled="false" CssClass="form-control form-control-sm searchable" runat="server">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col col-md">
                                        <asp:CheckBox ID="chkOffer" runat="server" Text="<%$ Resources: lblOfferNameTxt %>" AutoPostBack="true" OnCheckedChanged="ChkboxChanged_Click" />
                                    </div>
                                    <div class="col col-md">
                                        <ig:WebDropDown CssClass="form-control" ID="wddOffer" runat="server" ClientIDMode="Static"
                                            EnablePaging="false" ValueField="ID" TextField="Name" class="form-control form-control-sm"
                                            DropDownContainerWidth="132px" DropDownContainerHeight="150px" EnableAutoCompleteFirstMatch="false"
                                            EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true"
                                            EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true"
                                            EnableCustomValues="false" EnableCustomValueSelection="false" EmptyFilterBehavior="EmptyItemsList">
                                            <ClientEvents Initialize="initDropDown" />
                                        </ig:WebDropDown>
                                    </div>
                                    <div class="col col-md">
                                        <asp:CheckBox ID="chkPromoAmount" Text="<%$ Resources: lblPromoAmountTxt %>" runat="server" AutoPostBack="true" OnCheckedChanged="ChkboxChanged_Click" />
                                    </div>
                                    <div class="col col-md">
                                        <asp:TextBox ID="txtPromoAmount" Enabled="false" onkeypress="return IsDecimal(this,event);"
                                            CssClass="form-control form-control-sm numeric" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col col-md">
                                        <asp:Label ID="lblExpiry" Text="<%$ Resources: lblExpiryTxt %>" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtExpiry" Enabled="false" CssClass="form-control form-control-sm numeric" runat="server" MaxLength="3"></asp:TextBox>
                                    </div>
                                    <div class="col col-md mt-3 pt-1">
                                        <asp:DropDownList ID="ddlExpiry" Enabled="false" runat="server" CssClass="form-control form-control-sm">
                                            <asp:ListItem Text="<%$ Resources: DdlExpiryValue1 %>" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="<%$ Resources: DdlExpiryValue2 %>"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="form-group col-12 col-md-12 text-center">
                                        <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>

                            </div>

                            <div class="modal-footer">
                                <div class="row pt-2">
                                    <div class="col-12">
                                        <asp:Button ID="btnCancelOffer" CssClass="btn btn-sm btn-secondary" data-dismiss="modal" runat="server" Text="<%$Resources:btnCancelOfferTxt %>" OnClick="btnCancelOffer_Click" />
                                        <asp:Button ID="btnSaveOffer" CssClass="btn btn-sm btn-info" runat="server" Text="<%$Resources:btnSaveOfferTxt %>" OnClick="btnSaveOffer_Click" />
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="divUpdateStatusPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Notification</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="form-group col-12 col-md-12 text-center">
                                <asp:Label ID="lblArrivedMessage" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="modal-footer">
                        <div class="row pt-2">
                            <div class="col-12">
                                <asp:Button ID="btnStatusArrivedCancel" CssClass="btn btn-sm btn-secondary" runat="server"
                                    Text="<%$Resources:btnStatusArrivedCancelTxt %>" OnClick="btnStatusArrivedCancel_Click" data-dismiss="modal" />
                                <asp:Button ID="btnStatusArrivedOk" CssClass="btn btn-sm btn-info" runat="server"
                                    Text="<%$Resources:btnStatusArrivedOkTxt %>" OnClick="btnStatusArrivedOk_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="divRemovePlayersPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Notification</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="ConfirmRemoveAllPlayers">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="form-group col-12 col-md-12 text-center">
                                        <span><b><%=Localize("ManifestClearMsg")%> </b></span>
                                    </div>
                                </div>
                            </div>

                            <div class="modal-footer">
                                <div class="row pt-2">
                                    <div class="col-12">
                                        <asp:Button ID="btnConfirmRemovePlayer" CssClass="btn btn-sm btn-info" runat="server" Text="<%$Resources:btnConfirmRemovePlayerTxt %>"
                                            OnClick="btnConfirmRemovePlayer_Click" />
                                        <asp:Button ID="btnCancelRemovePlayer" CssClass="btn btn-sm btn-secondary" runat="server"
                                            Text="<%$Resources:btnCancelRemovePlayerTxt %>" OnClick="btnCancelRemovePlayer_Click" data-dismiss="modal" />
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="divAuthentication" class="modal fade" role="dialog">
            <div class="modal-dialog ">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h6 class="modal-title font-weight-bold">AUTHORIZATION
                        </h6>
                    </div>
                    <asp:UpdatePanel runat="server" ID="pnlRemovePermission">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div runat="server" id="ValidatePasswordPanel" class="row">
                                    <div class="col-8 col-sm-8">
                                        <span>Password</span>
                                        <asp:TextBox ID="TxtAuthorisationPwd" runat="server" CssClass="form-control form-control-sm" TextMode="Password"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-sm-4 mt-4">
                                        <asp:Label ID="PasswordRequired" runat="server" ForeColor="Red"><%=Localize("PasswordRequiredTxt") %></asp:Label>
                                    </div>
                                </div>

                                <div runat="server" id="ValidateReasonPanel" class="row">
                                    <div class="col-8 col-sm-8">
                                        <span>Reason</span>
                                        <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control form-control-sm" DataTextField="Reason" DataValueField="ID"></asp:DropDownList>
                                    </div>
                                    <div class="col-4 col-sm-4 mt-4">
                                        <asp:Label ID="ReasonRequired" runat="server" ForeColor="Red">*Required</asp:Label>
                                    </div>
                                </div>

                                <div runat="server" id="ValidateCommentPanel" class="row">
                                    <div class="col-8 col-sm-8">
                                        <span>Comment</span>
                                        <asp:TextBox ID="TxtAuthComment" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-sm-4 mt-4">
                                        <asp:Label ID="CommentRequired" runat="server" ForeColor="Red">*Required</asp:Label>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="form-group col-12 col-md-12 text-center">
                                        <asp:Label ID="lblAuthError" runat="server" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>

                                <div runat="server" id="pnlPopupMessage" class="row">
                                    <div class="col-8 col-sm-8">
                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-2 col-sm-2">
                                        <asp:Button ID="Button1" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:btnPopupCloseTxt %>" />
                                    </div>
                                </div>
                            </div>
                            <div class="card-footer text-right">
                                <asp:Button ID="btnPopupOK" CssClass="btn btn-sm btn-info" runat="server" Text="<%$Resources:btnPopupOKTxt %>" OnClientClick="showProgressBar();" OnClick="btnPopupOK_Click" />
                                <asp:Button ID="btnPopupCancel" CssClass="btn btn-sm btn-secondary" runat="server" data-dismiss="modal" Text="<%$Resources:btnPopupCancelTxt %>" />
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="divClearPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Notification</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="updPnlNotification" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="form-group col-12 col-md-12 text-center">
                                        <span><b><%=Localize("PatronManifestMsg") %> </b></span>
                                    </div>
                                </div>
                            </div>

                            <div class="modal-footer">
                                <div class="row pt-2">
                                    <div class="col-12">
                                        <asp:Button ID="ButtonOkay" CssClass="btn btn-sm btn-info" runat="server" Text="<%$Resources:ButtonOkay %>" data-dismiss="modal" OnClick="btnOkay_Click" />
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="divErrorPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">
                            <asp:Label ID="lblErrorHeader" runat="server"></asp:Label></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>

                    <div class="modal-body">
                        <div class="row">
                            <div class="form-group col-12 col-md-12 text-center">
                                <asp:Label ID="lblPlayerIds" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-12 col-md-12 text-center">
                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="modal-footer">
                        <div class="row pt-2">
                            <div class="col-12">
                                <asp:Button ID="btnOkay" CssClass="btn btn-sm btn-info" runat="server" Text="<%$Resources:ButtonOkay %>" data-dismiss="modal" />
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>

        <%-- Popup Ends Here --%>
        <div class="col">
            <uc1:ucMessage runat="server" ID="ucMessage" OnProceed="ucMessage_Proceed" />
        </div>

        <div id="dvDilog" style="position: absolute; border-style: solid; display: none; height: 150px; width: 400px; top: 17%; left: 10%; border: 0"
            class="window">
            <div class="popup-header bg-color" id="dvpopupheader">
                <%=Localize("ViewTourTxt") %>
            </div>
            <div id="loginmodal" style="margin-top: 10%">
                <div id="messagearea" style="text-align: center;">
                </div>
                <div id="buttonarea" style="margin-top: 8%; padding-right: 2%" class="GoRight">
                    <asp:Button runat="server" ID="btnCloseOnly" CssClass="btn small" Text="<%$Resources:btnCloseOnlyTxt %>" OnClick="btnClose_Click" />
                </div>
            </div>
        </div>

        <div id="mask">
        </div>
        <div id="divGroupSearchPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content" style="width: 675px">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Select Groups</h4>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-12">
                                <uc2:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" CheckBoxVisible="true" PageSize="5" DisableStartDate="true" DisableEndDate="true"
                                    PositiveActionVisible="false" StatusVisible="true" StatusEnabled="false" StatusDataColumnVisible="false" DownloadVisible="false" IsLandingPage ="false" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 text-right">
                                <asp:Button ID="btnCancelGroupPopup" OnClick="btnCancelGroupPopup_Click" runat="server" CssClass="btn btn-sm btn-secondary" Font-Size="Small" Text="<%$Resources:CancelTxt %>" ToolTip="<%$Resources:CancelTxt %>" />
                                <asp:Button ID="btnSelect" Class="btn btn-secondary" OnClick="btnSelect_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:SelectTxt %>" ToolTip="<%$Resources:SelectTxt %>" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>

    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap-multiselect/bootstrap-multiselect.js"></script>

    <script type="text/javascript" src="Scripts/webapp-master.js"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript">



        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        $('.datePicker').datetimepicker({
            format: 'MM/DD/yyyy',
            //format: getLocaleDateString($('#ctl00_hdnDateFormat').val()),  //'MM/DD/yyyy',
            useCurrent: false
        });

        $('.timePicker').datetimepicker({
            format: 'LT',
            useCurrent: false
        });

        $('#eventStartDate').datetimepicker({
            format: 'MM/DD/yyyy',
            useCurrent: false,
            minDate: new Date('<%= DateTime.Today.ToString("MM/dd/yyyy")%>')
        });

        $('#eventEndDate').datetimepicker({
            format: 'MM/DD/yyyy',
            useCurrent: false,
            minDate: new Date('<%= DateTime.Today.ToString("MM/dd/yyyy")%>')
        });


        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});

            $('.datePicker').datetimepicker({
                format: 'MM/DD/yyyy',
                useCurrent: false
            });

            $('.timePicker').datetimepicker({
                format: 'LT',
                useCurrent: false
            });

            $('#eventStartDate').datetimepicker({
                format: 'MM/DD/yyyy',
                useCurrent: false,
                minDate: new Date('<%= DateTime.Today.ToString("MM/dd/yyyy")%>')
            });

            $('#eventEndDate').datetimepicker({
                format: 'MM/DD/yyyy',
                useCurrent: false,
                minDate: new Date('<%= DateTime.Today.ToString("MM/dd/yyyy")%>')
            });

        }

    </script>

</body>

</html>
