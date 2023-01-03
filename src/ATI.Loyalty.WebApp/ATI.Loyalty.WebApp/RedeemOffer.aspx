<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RedeemOffer.aspx.cs" Inherits="ATI.Loyalty.WebApp.RedeemOffer" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <!--stylesheets-->
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>    
    <script type="text/javascript" src="Scripts/webapp-master.js"></script>
    <script language="javascript" type="text/javascript">

        function controlshide() {
            parent.dialog1.style.display = 'None';
            document.getElementById('divAuthorizeRedeem').style.display = "block";
        }

        function doTimerOfferRedeemOffer() {
            document.getElementById('divStop').style.display = "block";
            document.getElementById('dvProgress').style.display = "block";
            document.getElementById('<%=AuthorizationPanel.ClientID %>').style.display = "none";
            var remainderTimer;
            clearTimeout(remainderTimer);
            remainderTimer = setTimeout("ProcessClick()", 5000);
        }

        function ProcessClick() {
            document.getElementById('dvProgress').style.display = "none";
            document.getElementById('<%=hdnLnkPlayer.ClientID %>').click();
        }

        function DisplayStatus(timeExpired) {
            document.getElementById('tbadjustplayer').style.display = "none";
            document.getElementById('tbstatus').style.display = "block";
            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            remainderTimer = setTimeout("Cancel()", 5000);
        }

        function Cancel() {
            parent.location.reload();
            parent.hideModalPopup('lgCommonModalPopup1');
            window.location.reload();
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


        function ClickData() {
            if ($('#hdnRedeemCount').val() == "True") {
                return false;
            }
        }
        $(document).ready(function () {
            $(".numeric").limitkeypress({ rexp: /^\d*\.?\d*$/ });
        });

    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="hidkey" Value="" runat="server" />
        <asp:HiddenField ID="hidplayer" Value="" runat="server" />
        <script type="text/javascript">
            function ReplacePopupHeader(mode) {
                if (mode == 1) {
                    window.parent.document.getElementById('popupheader').innerHTML = 'REDEEM OFFER' + "<a id='close' onclick='CancelRedeemOffer();' title='Close' tabindex='' class='close-link'>Close</a>";
                }
                else {
                    window.parent.document.getElementById('popupheader').innerHTML = 'AUTHORIZATION' + "<a id='close' onclick='CancelRedeemOffer();' title='Close' tabindex='' class='close-link'>Close</a>";
                }
            }

            function CallPopUp() {
                parent.IdRedeemOfferPopup.click();
            }
        </script>
        <asp:ScriptManager ID="scriptManager1" runat="server">
        </asp:ScriptManager>        
        <asp:HiddenField ID="hdnScalingLength" runat="server" />
        <div id="mask1">
        </div>

        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 300px; height: auto; z-index: 500; display: none;">
            <center>
                <table>
                    <tr>
                        <td width="300px">
                            <img src="Images/ajax-loader-black.gif" alt="" />
                        </td>
                        <td width="300px">
                            <div id="divStop">
                                <asp:ImageButton ImageUrl="~/Images/Stop-btn.png" CssClass="btn btn-sm btn-danger" ID="imgStopPlayer" Visible="false"
                                    runat="server" Width="60px" Height="32px" OnClick="imgStopPlayer_Click" />
                            </div>
                        </td>
                    </tr>
                </table>
            </center>
        </div>

        <div id="tbstatus" style="display:none;" class="card-body">
            <div class="row form-group">
                <div class="col col-md text-center">
                    <asp:Label ID="lblStatus" Font-Bold="true" runat="server"></asp:Label>
                </div>
            </div>

            <div class="row form-group">
                <div class="col col-md text-center">
                    <asp:Button ID="btnStatusOk" runat="server" CssClass="btn btn-sm btn-info" Text="OK" OnClick="btnStatusOk_Click" />
                </div>
            </div>
        </div>

        <asp:Panel ID="RedeemPanel" runat="server" Visible="true">
            <asp:Panel ID="RedeemArea" runat="server">
                <div class="row" id="tbadjustplayer">
                    <div class="col-12 col-md-12 col-sm-12">
                        <div class="card-body">
                            <div class="row form-group">
                                <div class="col-12 col-md-12 text-bold text-center">
                                    <asp:Label ID="lblstatusRedeem" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-8 col-md-8">
                                    <asp:Label ID="lblOfferValue" runat="server" Text="Offer Value:"></asp:Label>
                                    <asp:TextBox ID="txtoffervalue" runat="server" Text="" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-8 col-md-8">
                                    <asp:Label ID="lblAmountRedeem" runat="server" Text="Amount To Redeem"></asp:Label>
                                    <asp:TextBox ID="txtValueToRedeem" CssClass="form-control form-control-sm" runat="server" Text="" MaxLength="9" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-12 col-md-12 text-center">
                                    <asp:Label ID="lblRedeemMessage" ForeColor="Red" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="card-footer text-right">
                            <asp:LinkButton ID="BtnRedeem" runat="server" Text="Redeem" OnClientClick="return ClickData()" CssClass="btn btn-sm btn-info" ClientIDMode="Static" OnClick="BtnRedeem_OnClick" />
                            <asp:LinkButton ID="BtnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick="Cancel();" />
                        </div>
                    </div>
                    <asp:HiddenField ID="hdnRedeemCount" runat="server" ClientIDMode="Static" />
                </div>
            </asp:Panel>

            <asp:Panel ID="OverrideConfirmationPanel" runat="server">
                <div class="row">
                    <div class="col-12 col-md-12 col-sm-12">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-12 col-md-12 text-center">
                                    <asp:Label ID="lblOverrideConfirmText" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="card-footer text-center">
                            <asp:Button ID="imgConfirmOverride" runat="server" CssClass="btn btn-sm btn-info" Text="Ok" OnClientClick="Cancel();" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>

        <asp:LinkButton ID="hdnLnkPlayer" runat="server" CssClass="displayNone" OnClick="btnProcess_OnClick"></asp:LinkButton>

        <asp:Panel runat="server" ID="AuthorizationPanel" Visible="false">
            <div class="row">
                <div class="col-12 col-md-12 col-sm-12">
                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <span>Login</span>
                                <asp:TextBox ID="txtLogin" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <span>Password</span>
                                <asp:TextBox ID="Txtpwd" runat="server" CssClass="form-control form-control-sm" TextMode="Password"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-6 col-md-6">
                                <span>Reason</span>
                                <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12 text-center">
                                <asp:Label ID="lblOverrideMessage" ForeColor="Red" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="card-footer text-right">
                        <asp:LinkButton ID="LinkButton1" runat="server" Text="Override" CssClass="btn btn-sm btn-info" OnClick="btnRedeemPopupSubmit_Click" />
                        <asp:LinkButton ID="LinkButton2" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="ImageButton2_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>
    </form>
</body>
</html>
