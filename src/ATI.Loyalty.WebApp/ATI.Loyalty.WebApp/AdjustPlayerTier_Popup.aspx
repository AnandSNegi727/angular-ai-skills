<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdjustPlayerTier_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.AdjustPlayerTier_Popup" %>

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
    <script type="text/javascript" src="js/utility.js"></script>
    <script src="JS/Ajax.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function Authentication() {
            parent.AdjustPlayer.click();
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        function doTimerDashTierPoint() {
            document.getElementById('divStop').style.display = "block";
            document.getElementById('dvProgress').style.display = "block";

            var remainderTimer;

            clearTimeout(remainderTimer);

            remainderTimer = setTimeout("TierAdjustClick()", 100);

        }
        function TierAdjustClick() {

            document.getElementById('dvProgress').style.display = "none";
            document.getElementById('<%=hdnLnkPlayer.ClientID %>').click();
        }
        function DisplayStatus(TimeExpired) {
            document.getElementById('tbadjustplayer').style.display = "none";
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:150px!important')
            document.getElementById('tbstatus').style.display = "";
            $('#divVisible3').hide();
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }

        function Cancel() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:400px!important')
            document.getElementById('tbstatus').style.display = "none";
            document.getElementById('dvProgress').style.display = "none";
            parent.hideModalPopup('lgCommonModalPopup1');
            parent.location.reload();

        }

        function Success() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:400px!important')
            parent.hideModalPopup('lgCommonModalPopup1');
            parent.location.reload();
        }

        function PumaMessage(msg, title) {
            document.getElementById("msg1").value = msg;
            document.getElementById("title1").value = title;
            //            if (itr1 == 0) {

            var id = '#dialog2';
            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(500);
            $('#mask').fadeTo("slow", 0.5);

            // call the popup inside the iframe

            //$('#FramePopUp1').Src=url;
            // $('FramePopUp1').attr("src",); 
            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', winH / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);
            itr1 = 0;
            var dvtitle = document.getElementById("popupheader2");

            var dvmsg = document.getElementById("dvpopupmsg1");

            dvmsg.innerHTML = msg;
            dvtitle.innerHTML = title;

            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });
        }
        // }

        function set_str_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtToDayMSK.ClientID %>').focus();
            document.getElementById('<%=txtToDayMSK.ClientID %>').value = Dt.format("MM/dd/yyyy");
            var button = document.getElementById('divVisible3');

            button.style.display = 'block';
        }

        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function Display3() {
            var Control = document.getElementById('<%=ddlTier.ClientID%>');
            var TexboxControl = document.getElementById('<%=txtToDayMSK.ClientID%>');
            var button = document.getElementById('divVisible3');
            if (Control.value != '' && Control.value != '0') {
                button.style.display = '';
                return false;
            }
            else {

                button.style.display = "none";
                return false;
            }
        }
        function launchWindow2(id) {

            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.8);

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', winH / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Label ID="lblDebug" runat="server"></asp:Label>
        <div id="dvProgress" style="position: absolute; top: 55%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        </td>
                        <td>
                            <div id="divStop">
                                <asp:Button CssClass="btn small" Text="Stop" ID="imgStopPlayer" Visible="true" runat="server"
                                    Width="60px" Height="32px" OnClick="imgStopPlayer_Click" />
                            </div>
                        </td>
                    </tr>
                </table>
            </center>
        </div>
        <div class="modal-body">
            <asp:HiddenField ID="msg1" runat="server" />
            <asp:HiddenField ID="title1" runat="server" />
            <asp:HiddenField runat="server" ID="hdnPlayer" Value="0" />
            <asp:HiddenField runat="server" ID="hdnDateFormat" Value="" />
            <asp:Panel runat="server" ID="pnlAdjustTier">
                <div id="tbstatus" style="display: none">
                    <div class="row form-group mt-4">
                        <div class="col-12 col-md-12 text-center">
                            <asp:Label ID="lblStatus" Font-Bold="true" runat="server"></asp:Label>
                        </div>
                    </div>                    
                    <div class="row p-3">
                        <div class="col-12 col-md-12 text-center">
                            <asp:Button ID="btnStatusOk" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClick="btnStatusOk_Click" Width="60px"/>
                        </div>
                    </div>
                </div>

                <div id="tbadjustplayer">
                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            Adjust Player <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>:
                            <asp:DropDownList runat="server" ID="ddlTier" CssClass="form-control form-control-sm searchable">
                                <asp:ListItem Text="- Select New <%=ATI.Loyalty.WebApp.Global.TierDisplayName %> -"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col-6 col-md-6">
                            Lock Type:
                            <asp:DropDownList runat="server" ID="ddlLockType" OnSelectedIndexChanged="ddlLockType_SelectedIndexChanged"
                                AutoPostBack="True" CssClass="form-control form-control-sm searchable">
                                <asp:ListItem Text="- Select New <%=ATI.Loyalty.WebApp.Global.TierDisplayName %> -"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-6 col-md-6" id="dvLockPanel" runat="server" visible="false">
                            <asp:Panel runat="server" ID="lockPanel">
                            </asp:Panel>
                            Lock Until:
                            <div class="input-group date datePicker" id="toDayMSK" data-target-input="nearest">
                                <asp:TextBox ID="txtToDayMSK" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#toDayMSK" />
                                <div class="input-group-append" data-target="#toDayMSK" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row form-group">
                    </div>
                </div>

                <div class="row">
                    <div class="col-12 col-md-12 text-center">
                        <asp:Label ID="lblMessage" runat="server" Text="" CssClass="error"></asp:Label>
                    </div>
                </div>

            </asp:Panel>
        </div>
        <div class="modal-footer text-right">
            <asp:LinkButton ID="hdnLnkPlayer" runat="server" CssClass="displayNone" OnClick="hdnLnkPlayer_Click"></asp:LinkButton>
            <div id="divVisible3">
                <asp:Button ID="btnPlayerAdjust" runat="server" Text="Adjust" CssClass="btn btn-sm btn-info"
                    OnClick="btnPlayerAdjust_Click" />
            </div>
        </div>
        <asp:HiddenField ID="hidTier" runat="server" />
        <asp:HiddenField ID="hidReason" runat="server" />
        <asp:HiddenField ID="hidLockType" runat="server" />
        <asp:HiddenField ID="hidExpireDate" runat="server" />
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

<%--    <script type="text/javascript" src="Scripts/webapp-master.js"></script>--%>

    <script type="text/javascript">
        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});

            $('.datePicker').datetimepicker({
                //format: 'MM/DD/yyyy',
                format: getLocaleDateString(),  //'MM/DD/yyyy',
                useCurrent: false
            });
        }

        $(document).ready(function () {
            $(function () {
                $('.searchable').select2({});
            });

            $('.datePicker').datetimepicker({
                //format: 'MM/DD/yyyy',
                format: getLocaleDateString(),  //'MM/DD/yyyy',
                useCurrent: false
            });

            Sys.Application.add_load(function () {
                $('.datePicker').datetimepicker({
                    format: getLocaleDateString(),
                    useCurrent: false
                });

            });
        });

        function getLocaleDateString() {
            var format = $.trim($('#hdnDateFormat').val());
            var dateFormat = format != '' ? format : "DD/MM/yyyy"
            return dateFormat;
        }

    </script>
</body>
</html>
