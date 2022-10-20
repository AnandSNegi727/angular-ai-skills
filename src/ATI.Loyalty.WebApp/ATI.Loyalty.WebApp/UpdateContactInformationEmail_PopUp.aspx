<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateContactInformationEmail_PopUp.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.UpdateContactInformationEmail_PopUp" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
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


    <style type="text/css">
        .popup-content-page, .popup-content-page HTML
        {
            background-color: #fff;
        }
        
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight, 
        .igdw_BodyCornerBottomLeft, .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight
        {
            display: none;
        }

        .igdw_BodyContent
        {
            height:520px !important;
        }

        #wdgValidPopup
        {
            border: 1px solid #ccc !important;
            height: 250px !important;
        }
        #wdgUpdateStatus
        {
            border: 1px solid #ccc !important;
            height: 250px !important;
        }
        #wdgDiscardPopup
        {
            border: 1px solid #ccc !important;
            height: 250px !important;
        }

        .igdw_HeaderContent {
            background-color: #17a2b8;
        }

        .igdw_HeaderCornerLeft {
            background-position: top left;
            background-color: #17a2b8;
            width: 9px;
        }

        .igdw_HeaderCornerRight {
            background-position: top right;
            background-color: #17a2b8;
            width: 9px;
        }

        .igdw_BodyContent {
            overflow: hidden !important;
            height: 225px !important;
        }

    </style>
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            enablePreference();
        });
        function Encode() {
            var value = (document.getElementById('txtEmailAddress').value);
            value = value.replace('<', "&lt;");
            value = value.replace('>', "&gt;");
            document.getElementById('txtEmailAddress').value = value;
        }
        function enablePreference() {
            if ($('#chkpreferred').is(':checked')) {
                $("#chkGlobalPreference").attr("disabled", false);
                $('label[title = Preference]').css("background", "");
            } else {
                $("#chkGlobalPreference").attr("disabled", true);
                $("#chkGlobalPreference").attr("checked", false);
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

        function RefreshDashBoard() {
            parent.LoadPlayerDashBoard();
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
        <asp:HiddenField runat="server" ID="hdnPlayerEmailID" Visible="false" />
        <div class="modal-body pt-1">
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblEmailType" runat="server" Text="Email Type"></asp:Label>
                    <asp:DropDownList ID="ddlEmailType" runat="server" CssClass="form-control form-control-sm">
                    </asp:DropDownList>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblEmailAddress" runat="server" Text="Email Address"></asp:Label>
                    <asp:TextBox ID="txtEmailAddress" runat="server" MaxLength="320" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                        <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Inactive" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col col-md"></div>
            </div>

            <div class="row form-group">
                <div class="col col-md">
                    <div class="form-check">
                        <input type="checkbox" id="ChkOptin" runat="server" />
                        <label for="<%=ChkOptin.ClientID %>" title="Opt-In">
                            Opt-In
                        </label>
                    </div>
                </div>
                <div class="col col-md">
                    <div class="form-check">
                        <input type="checkbox" id="chkpreferred" runat="server" onchange="enablePreference();" />
                        <label for="<%=chkpreferred.ClientID %>" title="Preferred">
                            Preferred
                        </label>
                    </div>
                </div>
                <div class="col col-md">
                    <div class="form-check">
                        <input type="checkbox" id="chkGlobalPreference" runat="server" />
                        <label for="<%=chkGlobalPreference.ClientID %>" title="Preference">
                            Global Preference
                        </label>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col col-md text-center">
                    <asp:Label ID="lblErrorMsg" runat="server" ForeColor="Red"></asp:Label>
                </div>
            </div>

            
        </div>
        <asp:Panel ID="pnlPlayerPhoneCommand" runat="server" CssClass="modal-footer">
                <asp:Button runat="server" ID="btnCancel" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" OnClientClick="Encode()" />
                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSave_Click"  OnClientClick="Encode()"/>
        </asp:Panel>
    </div>
        <ig:WebDialogWindow ID="wdgValidPopup" runat="server" Height="150px" Modal="True"
            Width="90%" WindowState="Hidden" InitialLocation="Centered" CssClass="">
            <ContentPane>
                <Template>
                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <b>Are you sure you want to save these changes?</b>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnProceedCancel" Text="Cancel" runat="server"
                                OnClick="btnNo_OnClick" />

                            <asp:Button CssClass="btn btn-sm btn-info" ID="btnProceed" Text="OK" runat="server"
                                OnClick="btnProceed_OnClick" />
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

        <ig:WebDialogWindow ID="wdgDiscardPopup" runat="server" Height="100px" Modal="True"
            Width="90%" WindowState="Hidden" InitialLocation="Centered" CssClass="">
            <ContentPane>
                <Template>
                    <div class="row form-group">
                        <div class="col col-md mt-4 text-center">
                            <b>Are you sure you want to discard Your changes?</b>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md text-center mt-4">
                            <asp:Button CssClass="btn btn-sm btn-secondary" ID="Button2" Text="Cancel" runat="server" OnClientClick="Encode()" OnClick="btnDiscardNo_OnClick" />
                            <asp:Button CssClass="btn btn-sm btn-info" ID="Button1" Text="OK" runat="server" OnClientClick="Encode()" OnClick="btnDiscard_OnClick" />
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
</body>
</html>

<script type="text/javascript">

    $('#<%=ddlStatus.ClientID %>').change(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if (selectedStatus == 2) {
            $('#<%=chkpreferred.ClientID%>').prop('checked', true);
        }
        else if (selectedStatus == 4) {
            $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            $('#<%=chkpreferred.ClientID%>').prop('checked', false);
            document.getElementById('<%=txtEmailAddress.ClientID%>').value = "";
        }
        else if (selectedStatus == 5) {
            $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            $('#<%=chkpreferred.ClientID%>').prop('checked', false);
        }
    });

    $('#<%= ChkOptin.ClientID %>').click(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($('#<%=ChkOptin.ClientID%>').prop('checked') == false && $('#<%=chkpreferred.ClientID%>').prop('checked') == false) {
            $('#<%=ddlStatus.ClientID %>').val(0)
          }
        else if ($('#<%=ChkOptin.ClientID%>').prop('checked') == true || $('#<%=chkpreferred.ClientID%>').prop('checked') == true) {
            $('#<%=ddlStatus.ClientID %>').val(2);
          }
    });

    $('#<%= chkpreferred.ClientID %>').click(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($('#<%=ChkOptin.ClientID%>').prop('checked') == false && $('#<%=chkpreferred.ClientID%>').prop('checked') == false) {
            $('#<%=ddlStatus.ClientID %>').val(0)
          }
        else if ($('#<%=ChkOptin.ClientID%>').prop('checked') == true || $('#<%=chkpreferred.ClientID%>').prop('checked') == true) {
            $('#<%=ddlStatus.ClientID %>').val(2);
          }
    });

    // for Email Validation---------------------------------------------------------------------
    $('#<%=txtEmailAddress.ClientID %>').change(function () {
        var EmailText = $('#<%=txtEmailAddress.ClientID%>').val();
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($.trim(EmailText).length == 0) {
            return false;
        }
        if (validateEmail(EmailText)) {
            if (selectedStatus == 2) {
                $('#<%=ddlStatus.ClientID%>').val("2");
                $('#<%=ChkOptin.ClientID%>').prop('checked', true);
            }
            else if (selectedStatus == 5) {
                $('#<%=ddlStatus.ClientID%>').val("5");
                $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            }
            else if(selectedStatus == 4) {
                $('#<%=ddlStatus.ClientID%>').val("0");
                $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            }
            return true;
        }
        else {
            $('#<%=ChkOptin.ClientID%>').prop('checked', false);
            return false;
        }
    });

    function validateEmail(sEmail) {
      //  var filter = /^([\!#\$%&'\*\+/\=?\^`\{\|\}~a-zA-Z0-9_-]+[\.]?)*[\!#\$%&'\*\+/\=?\^`\{\|\}~a-zA-Z0-9_-]+@{1}((([0-9A-Za-z_-]+)([\.]{1}[0-9A-Za-z_-]+)*\.{1}([A-Za-z]){1,6})|(([0-9]{1,3}[\.]{1}){3}([0-9]{1,3}){1}))$/;
      // var filtermore = /"([\\!@ #\$%&:<>[\];,\.()\"'\*\+\/\=?\^`\{\|\}~a-zA-Z0-9_-]+[\.]?)*[\\!@ #\$%&:<>[\];,\.()\"'\*\+\/\=?\^`\{\|\}~a-zA-Z0-9_-]"@{1}((([0-9A-Za-z_-]+)([\.]{1}[0-9A-Za-z_-]+)*\.{1}([A-Za-z]){1,6})|(([0-9]{1,3}[\.]{1}){3}([0-9]{1,3}){1}))/;
        var filter = /(^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$)|(^[a-zA-Z0-9.!#$%&’*+\/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$)|(([0-9a-fA-F]{1,4}:){7,7}[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,7}:|([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2}|([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3}|([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4}|([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5}|[0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6})|:((:[0-9a-fA-F]{1,4}){1,7}|:)|fe80:(:[0-9a-fA-F]{0,4}){0,4}%[0-9a-zA-Z]{1,}|::(ffff(:0{1,4}){0,1}:){0,1}((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])|([0-9a-fA-F]{1,4}:){1,4}:((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))/;
        //   if ((filter.test(sEmail)) || (filtermore.test(sEmail))) {
        if ((filter.test(sEmail))) {
            var mySplitResult = sEmail.trim().substring(sEmail.indexOf("@") + 1);
            if ((mySplitResult.length > 63) || (sEmail.trim().length > 56) || sEmail.indexOf('..') > -1) {
                return false;
            }
            else
                return true;

        }
        else {
            return false;
        }
    }
    //----------------------------------------------------------------------------------------------------------------------

</script>