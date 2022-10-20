<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateContactInformationSMS_PopUp.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.UpdateContactInformationSMS_PopUp" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <!--stylesheets-->
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/ionicons.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <style type="text/css">
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight, .igdw_BodyCornerBottomLeft,
        .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }

        .closeCross {
            display: none;
        }

        #wdgValidPopup {
            border: 1px solid #ccc !important;
            height: 215px !important;
        }

        #WebCancelDialog {
            border: 1px solid #ccc !important;
            height: 215px !important;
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
        }

        .igdw_BodyContentArea {
            height: 190px !important;
        }
    </style>

    <script type="text/javascript">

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

        function enablePreference() {
            if ($('#chkPreferred').is(':checked')) {
                $("#chkPreference").attr("disabled", false);
                $('label[title = Preference]').css("color", "");
            } else {
                $("#chkPreference").attr("disabled", true);
                $("#chkPreference").attr("checked", false);
                $('label[title = Preference]').css("color", "#b3afaf");
            }
        }
        function CancelPopup() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            parent.launchWindow('#dialog1', 'ManageContactInformation.aspx?Child=0', 'Manage Contact Information', 1);
        }

        function CancelPopupContact() {
            parent.hideModalPopup('lgCommonModalPopup1');
            parent.LoadPlayerDashBoard();
        }

        function SMSFormat(phonenum) {
            if (document.getElementById('<%=txtNumber.ClientID%>').value.length == 10) {
                var regexObj = /^(?:\+?1[-. ]?)?(?:\(?([0-9]{3})\)?[-. ]?)?([0-9]{3})[-. ]?([0-9]{4})$/;
                if (regexObj.test(phonenum)) {
                    var parts = phonenum.match(regexObj);
                    var phone = "";
                    if (parts[1]) {
                        phone += "(" + parts[1] + ") ";
                    }
                    phone += parts[2] + "-" + parts[3];
                    document.getElementById('<%=txtNumber.ClientID%>').value = phone;
                    return phone;
                } else {
                    document.getElementById('<%=txtNumber.ClientID%>').value = phonenum;
                    return phonenum;
                }
            } else {
                document.getElementById('<%=txtNumber.ClientID%>').value = phonenum;
                return phonenum;
            }
        }
        function RefreshDashBoard() {
            //parent.IdPlayerDetails.click();
            parent.LoadPlayerDashBoard();
        }

        $(document).ready(
            function () {
                isNumber();
                enablePreference();
                // SMSFormat($('#<%=txtNumber.ClientID%>').val());
                parent.$("#close").text("");
            });

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server"
            EnablePageMethods="True" AsyncPostBackTimeout="99999">
            <Scripts>
                <asp:ScriptReference Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
                    Name="Infragistics.Web.UI.SharedScripts.igDragDrop.js" />
            </Scripts>
        </asp:ScriptManager>
        <div>
            <div>

                <asp:Panel runat="server" ID="pnlSMS" Visible="True" CssClass="modal-body mt-1">
                    <asp:HiddenField runat="server" ID="hdnSMSType" />
                    <asp:HiddenField runat="server" ID="hdnSMSNumber" />
                    <div class="row form-group">
                        <div class="col col-md">
                            SMS Type
                            <asp:DropDownList runat="server" ID="ddlSMSType" CssClass="form-control form-control-sm" />
                        </div>
                        <div class="col col-md">
                            SMS Number
                            <asp:TextBox runat="server" ID="txtNumber" CssClass="form-control form-control-sm BtnPhoneValidation numeric" MaxLength="13" />
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md">
                            Status
                                <asp:DropDownList runat="server" ID="ddlStatus" CssClass="form-control form-control-sm BtnPhoneValidation" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                    <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Inactive" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                        </div>
                        <div class="col col-md"></div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md">
                            <div class="form-check">
                                <input type="checkbox" id="chkOptin" runat="server" />
                                <label for="<%=chkOptin.ClientID %>" title="OptIn">
                                    Opt-In
                                </label>
                            </div>
                        </div>
                        <div class="col col-md">
                            <div class="form-check">
                                <input type="checkbox" id="chkPreferred" runat="server" onchange="enablePreference();" />
                                <label for="<%=chkPreferred.ClientID %>" title="Preferred">
                                    Preferred
                                </label>
                            </div>
                        </div>
                        <div class="col col-md">
                            <div class="form-check">
                                <input type="checkbox" id="chkPreference" runat="server" />
                                <label for="<%=chkPreference.ClientID %>" title="Preference">
                                    Global Preference
                                </label>
                            </div>
                        </div>
                        <div class="col col-md"></div>
                    </div>

                    <div class="row">
                        <div class="col col-md text-center">
                            <asp:Label ID="lblErrorMsg" runat="server" ForeColor="Red"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlSave" runat="server" CssClass="modal-footer text-right">
                    <asp:Button runat="server" ID="btnCancel" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSave_Click" />
                </asp:Panel>
            </div>
            <ig:WebDialogWindow ID="wdgValidPopup" runat="server" Modal="True"
                Width="90%" WindowState="Hidden" InitialLocation="Centered" CssClass="">
                <ContentPane>
                    <Template>
                        <div class="row form-group">
                            <div class="col col-md text-center mt-4">
                                <asp:Label ID="lblSaveChanges" runat="server" Text="Are you sure you want to save these changes?"
                                    Font-Bold="true"></asp:Label>
                                <asp:Label ID="lblAfterUpdate" runat="server" Text="The Contact Information has been updated."
                                    Font-Bold="true" Visible="false"></asp:Label>
                                <asp:Label ID="lblError" runat="server" Text="Something went wrong." Font-Bold="true"
                                    Visible="false"></asp:Label>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md text-center mt-4">
                                <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnProceedCancel" Text="Cancel" runat="server" OnClick="btnProceedCancel_Click" />
                                <asp:Button CssClass="btn btn-sm btn-info" ID="btnProceed" Text="OK" runat="server" OnClick="btnProceed_Click" />
                                <asp:Button CssClass="btn btn-sm btn-info" ID="btnAfterUpdate" Text="OK" runat="server" OnClick="btnAfterUpdate_Click" Visible="false" />
                            </div>
                        </div>

                    </Template>
                </ContentPane>
                <Header CaptionText="Confirmation" CssClass="popup-header bg-color backgr">
                    <CloseBox Visible="false"></CloseBox>
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>

            <ig:WebDialogWindow ID="WebCancelDialog" runat="server" Modal="True"
                Width="90%" WindowState="Hidden" InitialLocation="Centered" CssClass="">
                <ContentPane>
                    <Template>
                        <div class="row form-group">
                            <div class=" col col-md text-center mt-4">
                                <b>Are you sure you want to discard your changes?</b>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md text-center mt-4">
                                <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnDiscardCancel" Text="Cancel" runat="server" OnClick="btnDiscardCancel_Click" />
                                <asp:Button CssClass="btn btn-sm btn-info" ID="btnDiscardOk" Text="OK" runat="server" OnClick="btnDiscardOk_Click" />
                            </div>
                        </div>

                    </Template>
                </ContentPane>
                <Header CaptionText="Confirmation" CssClass="popup-header bg-color backgr">
                    <CloseBox Visible="false"></CloseBox>
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>
            <asp:HiddenField ID="hdnCheckCancel" runat="server" />
            <asp:HiddenField ID="hdnSuccess" runat="server" />
            <asp:HiddenField ID="hdnPlayerSMSID" runat="server" />
        </div>
    </form>
</body>
</html>


<script type="text/javascript">

    $('#<%=ddlStatus.ClientID %>').change(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if (selectedStatus == 2) {
            $('#<%=chkPreferred.ClientID%>').prop('checked', true);
        }
        else if (selectedStatus == 4) {
            $('#<%=chkOptin.ClientID%>').prop('checked', false);
            $('#<%=chkPreferred.ClientID%>').prop('checked', false);
            document.getElementById('<%=txtNumber.ClientID%>').value = "";
        }
        else if (selectedStatus == 5) {
            $('#<%=chkOptin.ClientID%>').prop('checked', false);
            $('#<%=chkPreferred.ClientID%>').prop('checked', false);
        }
    });

    $('#<%= chkOptin.ClientID %>').click(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($('#<%=chkOptin.ClientID%>').prop('checked') == false && $('#<%=chkPreferred.ClientID%>').prop('checked') == false) {
            $('#<%=ddlStatus.ClientID %>').val(0)
        }
        else if ($('#<%=chkOptin.ClientID%>').prop('checked') == true || $('#<%=chkPreferred.ClientID%>').prop('checked') == true) {
            $('#<%=ddlStatus.ClientID %>').val(2);
        }
    });

    $('#<%= chkPreferred.ClientID %>').click(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($('#<%=chkOptin.ClientID%>').prop('checked') == false && $('#<%=chkPreferred.ClientID%>').prop('checked') == false) {
            $('#<%=ddlStatus.ClientID %>').val(0)
        }
        else if ($('#<%=chkOptin.ClientID%>').prop('checked') == true || $('#<%=chkPreferred.ClientID%>').prop('checked') == true) {
            $('#<%=ddlStatus.ClientID %>').val(2);
        }
    });


    $('#<%=txtNumber.ClientID %>').change(function () {
        var SMSText = $('#<%=txtNumber.ClientID%>').val();
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($.trim(SMSText).length == 0) {
            return false;
        }
        if (validatePhone(SMSText)) {
            $('#<%=ddlStatus.ClientID%>').val("2");
            return true;
        }
        else {
            if (selectedStatus == 2) {
                $('#<%=ddlStatus.ClientID%>').val("2");
                $('#<%=chkOptin.ClientID%>').prop('checked', true);
            }
            else if (selectedStatus == 5) {
                $('#<%=ddlStatus.ClientID%>').val("5");
                $('#<%=chkOptin.ClientID%>').prop('checked', false);
            }
            else if(selectedStatus == 4) {
                $('#<%=ddlStatus.ClientID%>').val("0");
                $('#<%=chkOptin.ClientID%>').prop('checked', false);
            }
            return false;
        }
    });

    function validatePhone(sSMS) {
        var filter = /[^0-9\.]/;
        if (filter.test(sSMS)) {
            return true;
        }
        else {
            return false;
        }
    }

</script>
