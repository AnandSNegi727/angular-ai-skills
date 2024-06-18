<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdjustBucketValue_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.AdjustBucketValue_Popup" Async="true" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <script language="javascript" type="text/javascript">
        function Authentication() {
            parent.IdAdjustTierpoints.click();
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        function doTimerDashTierPoint() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;

            clearTimeout(remainderTimer);

            remainderTimer = setTimeout("TierAdjustClick()", 100);

        }
        function TierAdjustClick() {

            document.getElementById('dvProgress').style.display = "none";
            document.getElementById('<%=hdnLnkTier.ClientID %>').click();
        }
        function DisplayStatus(TimeExpired) {
            document.getElementById('dvAdjustTierPoints').style.display = "none";
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:150px!important')
            document.getElementById('tbstatus').style.display = "";
            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }

        function Success() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:250px!important;height:455px!important')
            document.getElementById('dvProgress').style.display = "none";
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        function Cancel() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:250px!important;height:455px!important')
            document.getElementById('dvProgress').style.display = "none";
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function dvProgressShow() {
            document.getElementById('dvProgress').style.display = "block";
        }

        function ShowLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("<%=btnAdjust.ClientID%>").style.display = "none";
        }

        function CheckAdjustmentValue() {
            if (document.getElementById('<%=lblMessage.ClientID%>') != null) {
                document.getElementById('<%=lblMessage.ClientID%>').value = "";
            }
            var val = document.getElementById('<%=txtBucketValue.ClientID %>').value;
            if (val == '-' || val == '.' || val == '-.')
                document.getElementById('<%=txtBucketValue.ClientID %>').value = 0;
            if (document.getElementById('<%=isUniversalPromo.ClientID%>').value == "true") {
                if (document.getElementById('txtBucketValue').value < 0) {
                    if (document.getElementById('expirationData').style.display != "none") {
                        document.getElementById('expirationData').style.display = "none";
                    }
                    if (document.getElementById('expirationHeader').style.display != "none") {
                        document.getElementById('expirationHeader').style.display = "none";
                    }
                    if (document.getElementById('<%=lblExpiration.ClientID%>').style.display != "none") {
                        document.getElementById('<%=lblExpiration.ClientID%>').style.display = "none";
                    }
                } else {
                    if (document.getElementById('expirationData').style.display != "block") {
                        document.getElementById('expirationData').style.display = "block";
                    }
                    if (document.getElementById('expirationHeader').style.display != "block") {
                        document.getElementById('expirationHeader').style.display = "block";
                    }
                    if (document.getElementById('<%=lblExpiration.ClientID%>').style.display != "block") {
                        document.getElementById('<%=lblExpiration.ClientID%>').style.display = "block";
                    }
                    document.getElementById('<%=lblExpiration.ClientID%>').style.display
                    document.getElementById('<%=chkUniversal.ClientID%>').removeAttribute('disabled');
                }
                if (document.getElementById('<%=hidLocalEnabled.ClientID %>').value == "False") {
                    document.getElementById('<%=chkUniversal.ClientID%>').setAttribute('disabled', 'disabled');
                }
                if (document.getElementById('<%=hidLocalControlledProperty.ClientID %>').value == "true") {
                    document.getElementById('<%=chkUniversal.ClientID%>').setAttribute('disabled', 'disabled');
                }

            }
            return true;
        }

        function LogoutToMain() {
            Cancel();
            parent.RedirectToLogin();
        }
        function ResetMessageLabel() {
         if (document.getElementById('<%=lblMessage.ClientID%>') != null) {
            document.getElementById('<%=lblMessage.ClientID%>').innerText = '';
        }
       }
        
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div id="dvAdjustTierPoints">
                    <div class="modal-body">
                        <div class="form-group row text-left">
                            <div class="col-6">
                                <span><%=Localize("CONSOLIDATED_BUCKET") %></span>
                                <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlBucketType" OnSelectedIndexChanged="ddlBucketType_SelectionChanged" CssClass="form-control form-control-sm searchable">
                                </asp:DropDownList>
                            </div>
                            <div id="dvBucket" class="col-6" runat="server" visible="true">
                                <asp:Label ID="lblBucketSubType" runat="server" Text="<%$Resources:BUCKET %>"></asp:Label>
                                <asp:DropDownList ID="ddlBucketSubType" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="form-group row text-left">
                            <div class="col-6">
                                <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PROPERTY %>"></asp:Label>
                                <asp:DropDownList ID="ddlProperty" runat="server" OnSelectedIndexChanged="ddlProperty_SelectionChanged" AutoPostBack="true" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                <div class="form-check">
                                    <asp:CheckBox ID="chkUniversal" runat="server" Text="<%$Resources:UNIVERSAL %>" Visible="false" OnCheckedChanged="chkUniversal_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                                </div>
                            </div>
                            <div class="col-6">
                                <span><%=Localize("ADJUSTMENT_VALUE") %></span>
                                <asp:TextBox ID="txtBucketValue" autocomplete="new-password" MaxLength="9" runat="server" onkeypress="return ValidateText(this);" onblur="CheckAdjustmentValue();" 
                                    onkeyup="return ValidateDeciamlScale(this);" onkeydown="ResetMessageLabel();" CssClass="form-control form-control-sm" placeholder="Adjustment Value"></asp:TextBox>
                            </div>
                        </div>
                        <div id="expirationHeader" class="form-group row text-left" style="display: none;">
                            <div class="col-6">
                                <asp:Label ID="lblExpiration" runat="server" Text="<%$Resources:EXPIRATION_DATE %>"></asp:Label>
                                <div class="input-group date datePicker" id="expirationDate" data-target-input="nearest" runat="server">
                                    <asp:TextBox ID="txtExpirationDate" placeholder="Expiration Date" class="SepecificPnlTextBox form-control form-control-sm datetimepicker-input manualdate" runat="server" data-target="#expirationDate" Visible="false">
                                    </asp:TextBox>
                                    <div class="input-group-append" data-target="#expirationDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div id="dvExpirationData" class="col-6" runat="server">
                                <div class="form-check">
                                    <asp:CheckBox ID="chkDefaultExpiration" runat="server" Text="<%$Resources:DEFAULT_EXPIRATION %>" Vissible="false" OnCheckedChanged="chkDefaultExpiration_CheckChanged" AutoPostBack="true" />
                                </div>
                                <div class="form-check">
                                    <asp:CheckBox ID="chkNoExpiration" runat="server" Text="<%$Resources:NO_EXPIRATION %>" Visible="false" OnCheckedChanged="chkNoExpiration_CheckChanged" AutoPostBack="true" />
                                </div>
                                <asp:HiddenField ID="hidLocalEnabled" Value="" runat="server" />
                                <asp:HiddenField ID="hidLocalControlledProperty" Value="" runat="server" />
                            </div>
                            <%-- todo :need to review below code --%>
                            <table style="width: 100%; display: none;">
                                <tr>
                                    <td>
                                        <strong></strong>
                                    </td>
                                    <td align="left" id="expirationData">

                                        <asp:ImageButton ID="ExpirationDateImage" CssClass="ImageButton" runat="server" OnClick="ExpirationDateImage_Click" ImageUrl="~/Images/calendar_icon.png" Width="20px" Height="20px" ImageAlign="Middle" />
                                        <ig:WebMonthCalendar ID="calExpirationDate" runat="server" ChangeMonthToDateClicked="true"
                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                            StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute; left: 30%; top: 65%; display: none" Visible="false" AutoPostBackFlags-SelectionChanged="On" OnSelectedDateChanged="calExpirationDate_SelectedDateChanged">
                                        </ig:WebMonthCalendar>

                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div id="dvAuthorise" class="form-group row text-left" runat="server">
                            <div id="dvPass" class="col-4" runat="server">
                                <asp:Label ID="lblPassword" Text="<%$Resources:PASSWORD %>" runat="server"></asp:Label>
                                <asp:TextBox ID="TxtAuthorisationPwd" autocomplete="new-password" runat="server" TextMode="Password" placeholder="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:Label ID="reqPass" Text="<%$Resources:REQUIRED %>" runat="server" CssClass="error"></asp:Label>
                            </div>
                            <div id="dvReason" class="col-4" runat="server">
                                <asp:Label ID="lblReason" runat="server" Text="<%$Resources:REASON %>"></asp:Label>
                                <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                <asp:Label ID="reqReason" Text="<%$Resources:REQUIRED %>" runat="server" CssClass="error"></asp:Label>
                            </div>
                            <div id="dvComment" class="col-4" runat="server">
                                <asp:Label ID="lblComment" runat="server" Text="<%$Resources:COMMENT %>"></asp:Label>
                                <asp:TextBox ID="TxtAuthComment" runat="server" TextMode="MultiLine" Rows="1" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:Label ID="reqComment" Text="<%$Resources:REQUIRED %>" runat="server" CssClass="error"></asp:Label>
                            </div>
                        </div>
                        <div id="dvMessage" class="form-group row" runat="server">
                            <div class="col-12 text-center">
                                <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-sm btn-secondary" data-dismiss="modal" onclick="parent.hideModalPopup('lgCommonModalPopup1');">Close</button>
                        <asp:LinkButton ID="hdnLnkTier" runat="server" CssClass="displayNone" OnClick="hdnLnkTier_Click"></asp:LinkButton>
                        <div id="divVisible">
                            <button class="btn btn-sm btn-info w-auto h-auto pull-right" id="authorizing" style="display: none" disabled>
                                            <span class="spinner-border spinner-border-sm"></span>
                                            <%= Localize("ADJUST") %>
                                        </button>
                            <asp:Button ID="btnAdjust" OnClientClick="dvProgressShow();ShowLoadButton();" runat="server" Text="<%$Resources:ADJUST %>" CssClass="btn btn-sm btn-info" OnClick="btnAdjust_Click" />
                        </div>
                        <asp:Button Text="<%$Resources:CANCEL %>" CssClass="btn btn-sm btn-default" Visible="false" ID="imgStopTier" runat="server" OnClick="imgStopTier_Click" />
                        <asp:HiddenField runat="server" ID="isUniversalPromo" Value="" />
                        <asp:HiddenField ID="hdnScalingLength" runat="server" />
                    </div>
                </div>
                <%--todo: need to add common for below --%>
                <table width="100%">
                    <tr>
                        <td>
                            <div id="dvProgress" style="position: absolute; top: 50%; left: 40%; width: 127px; height: auto; z-index: 500; display: none;">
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
                            <table width="100%" id="tbstatus" style="display: none;">
                                <tr valign="top" class="modal-body">
                                    <td align="center" class="text-bold" style="padding-top:30px;">
                                        <asp:Label ID="lblStatus" CssClass="TextBold" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                
                                <tr>
                                    <td align="center" style="padding-top:40px;">
                                        <asp:Button ID="btnStatusOk" runat="server" Text="<%$Resources:OK %>" CssClass="btn btn-sm btn-info" OnClick="btnStatusOk_Click" Width="60px" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>

            </ContentTemplate>
        </asp:UpdatePanel>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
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
</body>
</html>
