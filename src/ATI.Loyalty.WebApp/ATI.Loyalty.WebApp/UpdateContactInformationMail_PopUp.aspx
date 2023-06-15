<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateContactInformationMail_PopUp.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.UpdateContactInformationMail_PopUp" %>

<%@ Register Src="~/UserControls/uc_ContactVerificationPopup.ascx" TagPrefix="uc1" TagName="uc_ContactInformation" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ige" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <!--stylesheets-->
    <link href="Themes/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/ionicons.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="CSS/CustomGridView.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>


    <style type="text/css">
        #header {
            background-color: #e6e6e6;
            text-align: center;
            padding: 8px;
        }

        .popup-content-page, .popup-content-page HTML {
            background-color: #fff;
        }

        .igdw_BodyContent {
            height: 520px !important;
        }

        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight, .igdw_BodyCornerBottomLeft,
        .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }

        #wdgValidPopup {
            border: 1px solid #ccc !important;
            height: 290px !important;
        }

        #wdgUpdateStatus {
            border: 1px solid #ccc !important;
            height: 290px !important;
        }

        #wdgDiscardPopup {
            border: 1px solid #ccc !important;
            height: 290px !important;
        }

        .modal-body .form-group {
            margin-bottom: .5rem;
        }

        .igdw_HeaderContent {
            background-color: #17a2b8 !important;
        }

        .igdw_HeaderCornerLeft {
            background-position: top left;
            background-color: #17a2b8 !important;
            width: 9px;
        }

        .igdw_HeaderCornerRight {
            background-position: top right;
            background-color: #17a2b8 !important;
            width: 9px;
        }

        .igdw_BodyContent {
            overflow: hidden !important;
            height: 225px !important;
        }

        .igdw_BodyContentArea {
            height: 264px !important;
        }
    </style>
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            enablePreference();
            // date Validatation-------------------------
        });

        function enablePreference() {
            if ($('#chkpreferred').is(':checked')) {
                $('label[title = Preference]').css("background", "");
            } else {
                $('label[title = Preference]').css("background", "#DCDCDC");
            }
        }

        function CancelPopup() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            parent.launchWindow('#dialog1', 'ManageContactInformation.aspx?Child=0', 'Manage Contact Information', 1);

        }

        function CancelPopupContact() {
            //parent.FramePopUp1.src = "about:blank";
            //parent.dialog1.style.display = 'None';
            //parent.mask.style.display = 'None';
            parent.hideModalPopup('lgCommonModalPopup1');
            parent.LoadPlayerDashBoard();
        }

        $(document).ready(function () {
            isNumber();
            isAlphaNumeric();
        });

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

        function isAlphaNumeric() {
            $('.alphanumeric').keydown(function (event) {
                // Allow special chars + arrows                 
                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9 || event.keyCode == 32
                    || event.keyCode == 27 || event.keyCode == 13
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)
                    || (event.keyCode >= 65 && event.keyCode <= 90)
                    || (event.keyCode >= 97 && event.keyCode <= 122)) {
                    return;
                }
                else {
                    // If it's not a number stop the keypress
                    if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                        event.preventDefault();
                    }

                }
            });
            $(".alphanumeric").bind("paste", function (e) {
                return false;
            });
            $(".alphanumeric").bind("drop", function (e) {
                return false;
            });
        }

        function RefreshDashBoard() {
            parent.LoadPlayerDashBoard();
        }

        function set_str_date101(sender, args) {
            try {
                var vardate = new String(args.get_dates()[0]);
                var Dt = args.get_dates()[0];
                document.getElementById('<%=txtFromDate.ClientID%>').focus();
                document.getElementById('<%=txtFromDate.ClientID%>').value = Dt.format("MM/dd/yyyy");
                document.getElementById('<%=hdnFromDate.ClientID%>').value = Dt.format("MM/dd/yyyy");
            } catch { }
           <%-- //document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';--%>
            //validation for current date start
            var objFromDate = document.getElementById("<%=txtFromDate.ClientID %>").value;

            if (objFromDate.trim() != "") {

                var objCurrentDate = new Date(Date.now()).format("MM/dd/yyyy");
                if (new Date(objFromDate).getTime() < new Date(objCurrentDate).getTime()) {
                    alert("Start date should not be less than current date");
                    document.getElementById("<%=txtFromDate.ClientID%>").value = "";
                    document.getElementById('<%=hdnFromDate.ClientID%>').value = "";
                    return false;
                }
            }
        }

        function set_str_date201(sender, args) {
            try {
                var vardate = new String(args.get_dates()[0]);
                var Dt = args.get_dates()[0];
                document.getElementById('<%=txtToDate.ClientID%>').focus();
                document.getElementById('<%=txtToDate.ClientID%>').value = Dt.format("MM/dd/yyyy");
                document.getElementById('<%=hdnToDate.ClientID%>').value = Dt.format("MM/dd/yyyy");
            }
            catch { }
          <%--  document.getElementById('<%=WebMonthCalendar1.ClientID%>').style.display = 'none';--%>

            //validation for current date end
            var objToDate = document.getElementById("<%=txtToDate.ClientID %>").value;

            if (objToDate.trim() != "") {

                var objCurrentDate = new Date(Date.now()).format("MM/dd/yyyy");
                if (new Date(objToDate).getTime() < new Date(objCurrentDate).getTime()) {
                    alert("End date should not be less than current date");
                    document.getElementById("<%=txtToDate.ClientID%>").value = "";
                    document.getElementById('<%=hdnToDate.ClientID%>').value = "";
                    return false;
                }
            }
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager2" EnablePartialRendering="true" runat="server"
            EnablePageMethods="True" AsyncPostBackTimeout="99999">
            <Scripts>
                <asp:ScriptReference Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
                    Name="Infragistics.Web.UI.SharedScripts.igDragDrop.js" />
            </Scripts>
        </asp:ScriptManager>
        <div id="parent">
            <asp:HiddenField runat="server" ID="hdnPlayerMailID" />
            <asp:HiddenField runat="server" ID="hdnVerificationStatus" />
            <div class="modal-body pt-1 scroll-y">

                <div class="row form-group">
                    <div class="col col-md">
                        <asp:Label ID="lblmailType" runat="server" Text="Type"></asp:Label>
                        <asp:DropDownList ID="ddlMailType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlMailType_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="col col-md">
                        <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm">
                            <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Inactive" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md">
                        <asp:Label ID="lblStreet" runat="server" Text="Address Line1"></asp:Label>
                        <asp:TextBox ID="txtStreet" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        <asp:Label ID="lblPoBoxMsg" Text="" runat="server" ForeColor="Gray" CssClass="poBox"></asp:Label>
                    </div>
                    <div class="col col-md">
                        <asp:Label ID="lblStreet2" runat="server" Text="Address Line2"></asp:Label>
                        <asp:TextBox ID="txtStreet2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md">
                        <asp:Label ID="lblCity" runat="server" Text="City"></asp:Label>
                        <asp:TextBox ID="txtCity" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                    </div>
                    <div class="col col-md">
                        <asp:Label ID="lblState" runat="server" Text="State / Province"></asp:Label>
                        <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control form-control-sm">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md">
                        <asp:Label ID="lblCountry" runat="server" Text="Country"></asp:Label>
                        <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="ddlCountry_OnSelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="col col-md">
                        <asp:Label ID="lblZipCode" runat="server" Text="Zip / Postal Code"></asp:Label>
                        <div class="row">
                            <div class="col col-md">
                                <asp:TextBox ID="txtZipCode" runat="server" CssClass="form-control form-control-sm alphanumeric" MaxLength="9"></asp:TextBox>
                            </div>
                            <div class="col-4 col-md-4">
                                <asp:TextBox ID="txtZipPlusFour" runat="server" CssClass="form-control form-control-sm alphanumeric" MaxLength="4"></asp:TextBox>
                            </div>
                        </div>
                        <%-- <span style="padding-left: 20px; padding-top: 7px"></span>--%>
                    </div>
                </div>

                <div class="row form-group" id="dvchkTemporaryAddress" runat="server">
                    <div class="col col-md mt-3">
                        <div class="form-check">
                            <asp:CheckBox ID="chkTemporaryAddress" AutoPostBack="true" OnCheckedChanged="chkTemporaryAddress_CheckedChanged" runat="server" Text="This is a seasonal address" />
                        </div>
                    </div>
                    <div class="col-7 col-md-7">
                        <div class="row ">
                            <div class="col col-md">
                                From Date
                                <div class="input-group date datePicker" id="fromDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" data-target="#fromDate" onmouseup="onFocusSearchControl(this.id,'');" onblur ="set_str_date101(null, this)"></asp:TextBox>
                                    <div class="input-group-append" data-target="#fromDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                                <asp:HiddenField runat="server" ID="hdnFromDate" />
                            </div>
                            <div class="col col-md">
                                To Date
                                 <div class="input-group date datePicker" id="toDate" data-target-input="nearest">
                                     <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" data-target="#toDate" onblur ="set_str_date201(null, this)"></asp:TextBox>
                                     <div class="input-group-append" data-target="#toDate" data-toggle="datetimepicker">
                                         <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                     </div>
                                 </div>
                                <asp:HiddenField runat="server" ID="hdnToDate" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md">
                        <div class="form-check">
                            <input type="checkbox" id="ChkOptin" runat="server" />
                            <label for="ChkOptin">Opt-In</label>
                        </div>
                    </div>
                    <div class="col col-md">
                        <div class="form-check">
                            <input type="checkbox" id="chkpreferred" runat="server" onchange="enablePreference();" />
                            <label for="chkpreferred">Preferred</label>
                        </div>
                    </div>
                    <div class="col col-md">
                        <div class="form-check">
                            <input type="checkbox" id="chkGlobalPreference" runat="server" />
                            <label for="chkGlobalPreference">Global Preference</label>
                        </div>
                    </div>
                    <div class="col col-md">
                        <div class="form-check">
                            <input type="checkbox" id="chkBadMail" runat="server" />
                            <label for="chkBadMail">Bad</label>
                        </div>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md text-center">
                        <asp:Label ID="lblErrorMsg" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlPlayerPhoneCommand" runat="server" CssClass="modal-footer">
                <asp:Button runat="server" ID="btnCancel" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click1" />
                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSave_Click" />
            </asp:Panel>
        </div>


        <ig:WebDialogWindow ID="wdgValidPopup" runat="server" Modal="True"
            Width="90%" WindowState="Normal" InitialLocation="Centered" CssClass="">
            <ContentPane>
                <Template>
                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <b>Are you sure you want to save these changes?</b>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnProceedCancel" Text="Cancel" runat="server" OnClick="btnNo_OnClick" />
                            <asp:Button CssClass="btn btn-sm btn-info" ID="btnProceed" Text="OK" runat="server" OnClick="btnProceed_OnClick" />
                        </div>
                    </div>
                </Template>
            </ContentPane>
            <Header CaptionText="Confirmation" CssClass="popup-header bg-color backgr">
                <CloseBox Visible="False"></CloseBox>
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
            <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
        </ig:WebDialogWindow>
        <div class="col-11 col-md-11">
            <uc1:uc_ContactInformation runat="server" ID="uc_ContactInformationAddress" />
        </div>
        <ig:WebDialogWindow ID="wdgDiscardPopup" runat="server" Modal="True"
            Width="90%" WindowState="Normal" InitialLocation="Centered" CssClass="">
            <ContentPane>
                <Template>
                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <b>Are you sure you want to discard Your changes?</b>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <asp:Button CssClass="btn btn-sm btn-secondary" ID="Button2" Text="Cancel" runat="server" OnClick="btnDiscardNo_OnClick" />
                            <asp:Button CssClass="btn btn-sm btn-info" ID="Button1" Text="OK" runat="server" OnClick="btnDiscard_OnClick" />
                        </div>
                    </div>
                </Template>
            </ContentPane>
            <Header CaptionText="Confirmation" CssClass="popup-header bg-color backgr">
                <CloseBox Visible="False"></CloseBox>
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
            <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
        </ig:WebDialogWindow>

        <ig:WebDialogWindow ID="wdgUpdateStatus" runat="server" Modal="True"
            Width="90%" WindowState="Hidden" InitialLocation="Centered" CssClass="">
            <ContentPane>
                <Template>

                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <asp:Label runat="server" ID="lblupdateStatus" Font-Bold="True" Text="The Contact Information has been updated."></asp:Label>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <asp:Button CssClass="btn btn-sm btn-info" ID="btnYes" Text="OK" runat="server" OnClick="btnYes_OnClick" />
                        </div>
                    </div>
                </Template>
            </ContentPane>
            <Header CaptionText="Confirmation" CssClass="popup-header bg-color backgr">
                <CloseBox Visible="False"></CloseBox>
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
            <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
        </ig:WebDialogWindow>
    </form>

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>


    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>
    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>
    <script type="text/javascript" src="Scripts/webapp-master.js"></script>

    <script type="text/javascript">

        $('#<%= chkBadMail.ClientID %>').click(function () {
            if ($('#<%=chkBadMail.ClientID%>').prop('checked') == true ) {
                $('#<%=chkpreferred.ClientID %>').prop('checked', false);
                $('#<%=ChkOptin.ClientID %>').prop('checked', false);
                $('#<%=chkGlobalPreference.ClientID %>').prop('checked', false);
            }
        });
        $('#<%= chkpreferred.ClientID %>').click(function () {
            if ($('#<%=chkpreferred.ClientID%>').prop('checked') == true ) {
                $('#<%=chkBadMail.ClientID %>').prop('checked', false);
            }
        });
        $('#<%= ChkOptin.ClientID %>').click(function () {
            if ($('#<%=ChkOptin.ClientID%>').prop('checked') == true ) {
                $('#<%=chkBadMail.ClientID %>').prop('checked', false);
            }
        });
        $('#<%= chkGlobalPreference.ClientID %>').click(function () {
            if ($('#<%=chkGlobalPreference.ClientID%>').prop('checked') == true ) {
                $('#<%=chkBadMail.ClientID %>').prop('checked', false);
            }
        });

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

        }

    </script>

</body>
</html>
