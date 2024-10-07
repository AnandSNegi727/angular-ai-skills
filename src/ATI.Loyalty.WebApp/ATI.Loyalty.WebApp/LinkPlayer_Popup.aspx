<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LinkPlayer_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.LinkPlayer_Popup" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <title></title>
    <script language="javascript" type="text/javascript">
        function Authentication() {
            parent.AdjustPlayer.click();
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }
        function doTimerDashTierPoint() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;
            clearTimeout(remainderTimer);
            remainderTimer = setTimeout("TierAdjustClick()", 1000);
        }
        function TierAdjustClick() {
            document.getElementById('dvProgress').style.display = "none";
            document.getElementById('<%=hdnLnkPlayer.ClientID %>').click();
        }
        function DisplayStatus(TimeExpired) {
            document.getElementById('tbadjustplayer').style.display = "none";
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:150px!important')
            document.getElementById('tbstatus').style.display = "";
            document.getElementById('divVisible3').style.display = 'none';

            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }
        function Success() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:250px!important;height:400px!important')
            parent.IdPlayerDetails.click();
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            document.getElementById('dvProgress').style.display = "none";
        }
        function Cancel() {
            parent.IdPlayerDetails.click();
            document.getElementById('tbstatus').style.display = "none";
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            document.getElementById('dvProgress').style.display = "none";
        }
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function searchLinkPlayer() {
            $('#btnLookupPlayer').click();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager runat="server">
        </asp:ScriptManager>
        <div id="dvProgress" style="position: absolute; top: 55%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        </td>
                        <td></td>
                    </tr>
                </table>
            </center>
        </div>
        <%--  <div id="dialog2" class="window1">
        <div id="popupheader2" class="popup-header bg-color">
        </div>
        <div class="popup-content">
            <div class="popup-img">
                <img src="images/icon_exclamation.png" />
            </div>
            <div class="popup-text" id="dvpopupmsg1">
            </div>
            <div class="clear">
            </div>
            <div class="popup-button">
                <input type="button" style="width: 80px" value="Ok" onclick="PopUpCancel();" />
            </div>
        </div>
    </div>--%>

        <asp:HiddenField ID="msg1" runat="server" />
        <asp:HiddenField ID="title1" runat="server" />
        <asp:HiddenField runat="server" ID="hdnPlayer" Value="0" />
        <asp:LinkButton ID="hdnLnkPlayer" runat="server" CssClass="displayNone" OnClick="hdnLnkPlayer_Click"></asp:LinkButton>
        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="modal-body">
                    <div id="tbstatus" style="display: none;">
                        <div class="row form-group mt-4">
                            <div class="col col-md text-center">
                                <asp:Label ID="lblStatus" Font-Bold="true"  runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row p-3">
                            <div class="col text-center">
                                <asp:Button ID="btnStatusOk" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClick="btnStatusOk_Click" Width="60px"/>
                            </div>
                        </div>
                    </div>

                    <div id="tbadjustplayer">
                        <div class="row form-group">
                            <asp:Panel runat="server" DefaultButton="btnLookupPlayer" CssClass="col-6 col-md-6">
                                <% =Localize("EnterPlayerID") %>
                                <asp:HiddenField runat="server" ID="hidPlayerID" />
                                <div class="input-group mb-3">
                                    <asp:TextBox runat="server" ID="txtLinkedPlayer" CssClass="form-control form-control-sm"></asp:TextBox>
                                    <div class="input-group-append" onclick="searchLinkPlayer();">
                                        <span class="input-group-text"><i class="fas fa-search"></i></span>
                                    </div>
                                </div>
                                <asp:ImageButton ID="btnLookupPlayer" runat="server" ImageUrl="~/Images/search-btn.jpg" OnClick="btnLookupPlayer_Click" Style="display: none;" />
                            </asp:Panel>
                            <div class="col-6 col-md-6">
                                <% =Localize("PlayerName") %>
                                <asp:TextBox runat="server" ID="txtPlayerName" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <%=Localize("PlayerStatus") %>
                                <asp:TextBox runat="server" ID="txtPlayerStatus" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-6 col-md-6">
                                <%=Localize("LinkTypeName") %>
                                <asp:DropDownList runat="server" ID="ddlLinkType" CssClass="form-control form-control-sm searchable">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md text-center">
                                <asp:Label ID="lblMessage" runat="server" Text="" CssClass="error"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer text-right">
                    <div id="divVisible3">
                        <asp:Button ID="Button1" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick="parent.hideModalPopup('lgCommonModalPopup1');" />
                        <asp:Button ID="btnPlayerAdjust" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClick="btnPlayerAdjust_Click" />
                        <asp:Button Text="Stop" CssClass="btn btn-sm btn-danger" Visible="false" ID="imgStopTier" runat="server" OnClick="imgStopTier_Click" />
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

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
        }

        $(document).ready(function () {
            $('.searchable').select2({});
        });
    </script>

</body>
</html>
