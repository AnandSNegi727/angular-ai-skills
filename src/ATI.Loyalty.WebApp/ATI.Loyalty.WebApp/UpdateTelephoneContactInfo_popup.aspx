<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateTelephoneContactInfo_popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.UpdateTelephoneContactInfo_popup" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register TagPrefix="a" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">



<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
    <script type="text/javascript" src="Themes/plugins/inputmask/jquery.inputmask.min.js"></script>

    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            enablePreference();
            var phones = [{ "mask": "(###) ###-####" }, { "mask": "(###) ###-##############" }];
            $('#txtTelephoneNumber').inputmask({
                mask: phones,
                greedy: false,
                definitions: { '#': { validator: "[0-9]", cardinality: 1 } }
            });
        });

        function enablePreference() {
            if ($('#chkPrefered').is(':checked')) {
                $("#chkPreference").attr("disabled", false);
                $('label[title = Preference]').css("background", "");
            }
            else {
                $("#chkPreference").attr("disabled", true);
                $("#chkPreference").attr("checked", false);
                //$('label[title = Preference]').css("background", "#DCDCDC");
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

        $(document).ready(function () {
            isNumber();
           // PHoneFormat($('#<%=txtTelephoneNumber.ClientID%>').val());
        });
        function PHoneFormat(phonenum) {
            if (document.getElementById('<%=txtTelephoneNumber.ClientID%>').value.length == 10) {
                var regexObj = /^(?:\+?1[-. ]?)?(?:\(?([0-9]{3})\)?[-. ]?)?([0-9]{3})[-. ]?([0-9]{4})$/;
                if (regexObj.test(phonenum)) {
                    var parts = phonenum.match(regexObj);
                    var phone = "";
                    if (parts[1]) { phone += "(" + parts[1] + ") "; }
                    phone += parts[2] + "-" + parts[3];
                    document.getElementById('<%=txtTelephoneNumber.ClientID%>').value = phone;
                    return phone;
                }
                else {
                    document.getElementById('<%=txtTelephoneNumber.ClientID%>').value = phonenum;
                    return phonenum;
                }
            }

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
        function RefreshDashBoard() {
            parent.LoadPlayerDashBoard();
        }
    </script>
    <style type="text/css">
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight, .igdw_BodyCornerBottomLeft,
        .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }

        .igdw_BodyContentArea .igdw_BodyContent {
            height: 405px;
        }

        #wdgConfiramationPopup {
            border: 1px solid #ccc !important;
            height: 200px !important;
        }

        #wdgUpdateStatus {
            border: 1px solid #ccc !important;
            height: 200px !important;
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

    </style>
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
        <div>
            <asp:Panel ID="pnlPlayerPhone" runat="server" Visible="true">
                <asp:HiddenField runat="server" ID="hdnPlayerPhoneID" />
                <asp:Panel runat="server" ID="pnlPhone" Visible="True">

                    <div class="modal-body pt-1">
                        <asp:Panel runat="server" ID="pnlPlayerPhone1" Visible="True">

                            <div class="row form-group">
                                <div class="col col-md">
                                    Phone Type
                                    <asp:DropDownList runat="server" ID="drpPlayerPhoneType" CssClass="form-control form-control-sm" />
                                </div>
                                <div class="col col-md">
                                    Phone Number
                                     <asp:TextBox runat="server" ID="txtTelephoneNumber" CssClass="BtnPhoneValidation form-control form-control-sm" MaxLength="14" style="letter-spacing:0.08rem;"/>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col col-md">
                                    Status
                                    <asp:DropDownList runat="server" ID="drpTelephoneStatus" CssClass="BtnPhoneValidation form-control form-control-sm" OnSelectedIndexChanged="drpTelephoneStatus_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Inactive" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col col-md"></div>
                            </div>
                            <asp:Panel runat="server" ID="pnlInnerPhone1" Visible="True">
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <div class="form-check">
                                            <input type="checkbox" id="ChkOptin" runat="server" />
                                            <label for="<%=ChkOptin.ClientID %>" title="Opt-In">Opt-In</label>
                                        </div>
                                    </div>
                                    <div class="col col-md">
                                        <div class="form-check">
                                            <input type="checkbox" id="chkPrefered" runat="server" onchange="enablePreference();" />
                                            <label for="<%=chkPrefered.ClientID %>" title="Preferred">Preferred</label>
                                        </div>
                                    </div>
                                    <div class="col col-md">
                                        <div class="form-check">
                                            <input type="checkbox" id="chkPreference" runat="server" />
                                            <label for="<%=chkPreference.ClientID %>" title="Preference">Global Preference</label>
                                        </div>
                                    </div>
                                    <div class="col col-md">
                                        <div class="form-check"></div>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="row">
                                <div class="col col-md text-center">
                                    <asp:Label runat="server" ID="lblPlayerPhoneMessage" ForeColor="Red"></asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>

                    <asp:Panel ID="pnlPlayerPhoneCommand" runat="server" CssClass="modal-footer">
                        <asp:Button runat="server" ID="btnCancelPhone" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancelPhone_OnClick" />
                        <asp:Button ID="btnSavePhone" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSavePhone_OnClick" />
                    </asp:Panel>
                </asp:Panel>
            </asp:Panel>


            <ig:WebDialogWindow ID="wdgConfiramationPopup" runat="server" Modal="True"
                Width="90%" WindowState="Hidden" InitialLocation="Centered" CssClass="">
                <ContentPane>
                    <Template>
                        <div class="row form-group">
                            <div class="col col-md mt-4 text-center">
                                <asp:Label runat="server" ID="lblconfirmText" Font-Bold="True" Text="Are you sure you want to save these changes?"></asp:Label>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md mt-4 text-center">
                                <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnNo" Text="Cancel" runat="server" OnClick="btnNo_OnClick" />
                                <asp:Button CssClass="btn btn-sm btn-info" ID="btnConfirm" Text="OK" runat="server" OnClick="btnConfirm_OnClick" />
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

            <ig:WebDialogWindow ID="wdgUpdateStatus" runat="server" Modal="True" Width="90%" WindowState="Hidden" InitialLocation="Centered" CssClass="">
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
        </div>
    </form>
</body>
</html>

<script type="text/javascript">


    $('#<%=drpTelephoneStatus.ClientID %>').change(function () {
        var selectedStatus = $('#<%=drpTelephoneStatus.ClientID %>').val();
        if (selectedStatus == 4) {
            $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            $('#<%=chkPrefered.ClientID%>').prop('checked', false);
            document.getElementById('<%=txtTelephoneNumber.ClientID%>').value = "";
        }
        else if (selectedStatus == 5) {
            $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            $('#<%=chkPrefered.ClientID%>').prop('checked', false);
        }
    });

    $('#<%= ChkOptin.ClientID %>').click(function () {
        var selectedStatus = $('#<%=drpTelephoneStatus.ClientID %>').val();
        if ($('#<%=ChkOptin.ClientID%>').prop('checked') == false && $('#<%=chkPrefered.ClientID%>').prop('checked') == false) {
            $('#<%=drpTelephoneStatus.ClientID %>').val(0)
        }
        else if ($('#<%=ChkOptin.ClientID%>').prop('checked') == true || $('#<%=chkPrefered.ClientID%>').prop('checked') == true) {
            $('#<%=drpTelephoneStatus.ClientID %>').val(2);
        }
    });

    $('#<%= chkPrefered.ClientID %>').click(function () {
        if ($('#<%=ChkOptin.ClientID%>').prop('checked') == false && $('#<%=chkPrefered.ClientID%>').prop('checked') == false) {
            $('#<%=drpTelephoneStatus.ClientID %>').val(0)
        }
        else if ($('#<%=ChkOptin.ClientID%>').prop('checked') == true || $('#<%=chkPrefered.ClientID%>').prop('checked') == true) {
            $('#<%=drpTelephoneStatus.ClientID %>').val(2);
        }
    });


    // for Phone Validation---------------------------------------------------------------------
    $('#<%=txtTelephoneNumber.ClientID %>').change(function () {
        var TelephoneText = $('#<%=txtTelephoneNumber.ClientID%>').val();
        var selectedStatus = $('#<%=drpTelephoneStatus.ClientID %>').val();
        if ($.trim(TelephoneText).length == 0) {
            return false;
        }
        if (validatePhone(TelephoneText)) {
            if (selectedStatus == 2) {
                $('#<%=drpTelephoneStatus.ClientID%>').val("2");
                $('#<%=ChkOptin.ClientID%>').prop('checked', true);
            }
            else if (selectedStatus == 5) {
                $('#<%=drpTelephoneStatus.ClientID%>').val("5");
                $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            }
            else if(selectedStatus == 4) {
                $('#<%=drpTelephoneStatus.ClientID%>').val("0");
                $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            }
            return true;
        }
        else {
            $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            return false;
        }
    });

    function validatePhone(sPhone) {
        var filter = /[^0-9\.]/;
        if (filter.test(sPhone)) {
            return false;
        }
        else {
            return true;
        }
    }

</script>
