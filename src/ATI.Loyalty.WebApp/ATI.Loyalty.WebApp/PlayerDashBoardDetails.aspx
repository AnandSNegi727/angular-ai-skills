<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerDashBoardDetails.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.PlayerDashBoardDetails" %>

<%@ Register Src="ucTripHisotryUserSelectGraph.ascx" TagName="ucTripHisotryUserSelectGraph" TagPrefix="ucUserSeletedGraph" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igch" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.UltraChart.Resources.Appearance" TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.UltraChart.Data" TagPrefix="igchartdata" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="igE" %>
<%@ Register Src="ucDashboardAchiever.ascx" TagName="ucDashboardAchiever" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2" Namespace="Infragistics.UltraChart.Resources.Appearance"
    TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2" Namespace="Infragistics.UltraChart.Data"
    TagPrefix="igchartdata" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags test-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/webapp-playerDashboardDetails.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <link rel="stylesheet" href="CSS/bootstrap.css" type="text/css" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <!--javascript resources-->
    <script type="text/javascript" src="js/utility.js"></script>
    <script src="js/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>    
    <script src="Scripts/webapp-playerDashboardDetails.js" type="text/javascript"></script> 
    <script src="Scripts/jquery.slimscroll.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="JS/Bootstrap/Popper.js"></script>
    <script type="text/javascript" src="JS/Bootstrap/bootstrap.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            fnTableNiceScrollWithOffset('tblBucketbalance');
        });

        function fnTableNiceScrollWithOffset(controlID) {

            $('#' + controlID).closest('.tblscroll').slimScroll({
                height: '214px',
                color: '#555',
                size: '4px',
            });
        }
    </script>
    <script type="text/javascript">
        function expandDt() {
            $('.toBeOpen').toggle(100);
            if ($('#compPlus').attr('src') == "ig_res/Default/images/ighg_Expand.gif") {
                $('#compPlus').attr('src', 'ig_res/Default/images/ighg_Collapse.gif');
            }
            else if ($('#compPlus').attr('src') == "ig_res/Default/images/ighg_Collapse.gif") {
                $('#compPlus').attr('src', 'ig_res/Default/images/ighg_Expand.gif');
            }
        }

        function expandDtPoint() {
            $('.toBeOpenPoint').toggle(100);
            if ($('#pointPlus').attr('src') == "ig_res/Default/images/ighg_Expand.gif") {
                $('#pointPlus').attr('src', 'ig_res/Default/images/ighg_Collapse.gif');
            }
            else if ($('#pointPlus').attr('src') == "ig_res/Default/images/ighg_Collapse.gif") {
                $('#pointPlus').attr('src', 'ig_res/Default/images/ighg_Expand.gif');
            }
        }

        function ShowModalPopup(type, title) {
            if (type === 'frozen') {
                $("#divModalPopup .modal-title").html(title);
                $("#divModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else {
                $("#divModalPopup").hide();
                $("#divAlertModalPopup .modal-title").html(title);
                $("#divAlertModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
        }

        function LoadPlayerDashBoard() {
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }

    </script>
    <style type="text/css">
        .subBucketFontColor {
            color: #0066CC;
        }

        .tblscroll {
            height: 243px !important;
            overflow: hidden;
            box-sizing: border-box;
        }

        .slimScrollDiv {
            height: 243px !important;
        }

        .nicescroll-cursors {
            border: none !important;
        }

        .bootstrap-iso .modal {
            top: -90px !important;
        }

        .hdpad10 {
            padding-left: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="msg1" runat="server" />
        <asp:HiddenField ID="title1" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div id="dialog2" class="window1" style="width: 300px; height: 228px;">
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
                    <input type="button" style="width: 80px" value="Ok" onclick="ImagePopUpCancel();" />
                </div>
            </div>
        </div>
        <div id="mask">
        </div>
        <table border="1" style="background-color: White; border: 0px;" cellspacing="0" cellpadding="0">
            <tr style="vertical-align: top;">
                <td valign="top" style="padding-top: 5px; height: 304px; width: 280px; border: 0px;">
                    <asp:UpdatePanel runat="server" ID="upd1" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div style="width: 315px; border: 0px;">
                                <asp:UpdatePanel runat="server" ID="updPlayerInfo">
                                    <ContentTemplate>
                                        <div id="dialog1" class="window" height="420px">
                                            <div id="popupheader" class="popup-header bg-color">
                                            </div>
                                            <div class="popup-content-page">
                                                <table align="center" valign="middle" style="display: none" id="dvPlayer">
                                                    <tr>
                                                        <td align="center" valign="middle">
                                                            <asp:HiddenField ID="hdnZoomPlayer" runat="server" />
                                                            <asp:ImageButton ID="ImgZoomPlayer" CssClass="dg-picture-zoom-large" runat="server"
                                                                OnClientClick="return ImagePopUpCancel();" Width="380px" Height="260px" BorderColor="Black"
                                                                BorderStyle="Outset" ImageUrl="~/Images/placeholderPicture.png" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblWebCamMessage" runat="server"></asp:Label><br />
                                                            <asp:HiddenField ID="hidEnrollID" Value="0" runat="server" />
                                                            <asp:HiddenField ID="hidHead" runat="server" />
                                                            <input id="btnTakeHeadShot" type="button" value="Take Headshot" class="btn small"
                                                                style="width: 120px" onclick="patrondetail()" />
                                                            <asp:Button ID="btnShowWebCam" runat="server" Text="Show" OnClick="btnShowWebCam_Click"
                                                                CssClass="btn small" Width="120" />
                                                            <asp:Button ID="btnSaveWebCam" runat="server" Text="Save" OnClick="btnSaveWebCam_Click"
                                                                CssClass="btn small" Width="120" />
                                                        </td>
                                                    </tr>
                                                </table>
                                                <table align="center" valign="middle" style="display: none" id="dvCard">
                                                    <tr>
                                                        <td align="center" valign="middle">
                                                            <asp:HiddenField ID="hdnZoomCard" runat="server" />
                                                            <asp:ImageButton ID="ImgZoomCard" CssClass="dg-picture-zoom-large" runat="server"
                                                                OnClientClick="return ImagePopUpCancel();" Width="380px" Height="260px" BorderColor="Black"
                                                                BorderStyle="Outset" ImageUrl="~/Images/placeholderPicture.png" />
                                                        </td>
                                                    </tr>
                                                </table>
                                                <table align="right" valign="bottom">
                                                    <tr>
                                                        <td align="right" valign="bottom" style="padding-top: 10px; padding-right: 20px;">
                                                            <asp:Button ID="btnOk" ForeColor="White" BackColor="#424342" runat="server" Height="18px"
                                                                Text="OK" Width="60px" BorderStyle="None" OnClientClick="return ImagePopUpCancel();" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                        <div id="dialog3" class="window" height="420px">
                                            <div id="popupheader3" class="popup-header bg-color">
                                            </div>
                                            <div class="popup-content-page">
                                                <table align="center" valign="middle" style="display: none" id="dvTheowinChart">
                                                    <tr>
                                                        <td align="center" valign="middle">
                                                            <asp:HiddenField ID="HiddenField1" runat="server" />
                                                            <iframe height="260px" width="385px" id="Iframe2" src="PlayerDashboardTheoWinZoomChart.aspx"
                                                                frameborder="0" scrolling="no"></iframe>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <table align="right" valign="bottom">
                                                    <tr>
                                                        <td align="right" valign="bottom" style="padding-top: 10px; padding-right: 20px;">
                                                            <asp:Button ID="Button1" ForeColor="White" BackColor="#424342" runat="server" Height="18px"
                                                                Text="OK" Width="60px" BorderStyle="None" OnClientClick="return ImagePopUpCancel();" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                        <div style="font: 12px Arial, Helvetica, sans-serif; height: 304px; width: 100%; background-color: #D6D5D4; font-weight: bold; border: 0px; overflow-x: hidden; overflow-y: auto; margin-bottom: 10px;">
                                            <table cellpadding="0" cellspacing="0" style="border: 0px;">
                                                <tr>
                                                    <td style="padding-top: 5px; padding-left: 5px;">
                                                        <table cellpadding="0" cellspacing="0" style="border: 0px;">
                                                            <tr>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlPlayerInfo" runat="server" CssClass="GoLeft" AutoPostBack="true"
                                                                        BackColor="White" Width="150" Height="25px" OnSelectedIndexChanged="ddlPlayerInfo_SelectedIndexChanged">
                                                                        <asp:ListItem Text="Player Info" Value="0"></asp:ListItem>
                                                                        <asp:ListItem Text="Tier Info" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="Player Images" Value="3"></asp:ListItem>
                                                                        <asp:ListItem Text="Achievers" Value="4"></asp:ListItem>
                                                                    </asp:DropDownList>
                                                                    <asp:HiddenField ID="hiPropertyId" runat="server" Value="0" />
                                                                </td>
                                                                <td style="padding-left: 10px; padding-bottom: 6px;">
                                                                    <asp:Label ID="LblShowLinks" runat="server" Text="Show Links" />
                                                                    <asp:LinkButton ID="lbLinkedPlayer" Text="(0)" runat="server" OnClick="lbLinkedPlayer_OnClick" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <asp:Panel ID="pnlAchieverInfo" runat="server" CssClass="GoLeft" Visible="false">
                                                            <asp:Label ID="lblAchieverInfo" runat="server"></asp:Label>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlVoidAchiever" runat="server" CssClass="GoLeft" Visible="false">
                                                            <asp:Button ID="btnVoidAchiever1" CssClass="btn small" runat="server" Text="Void Achiever"
                                                                OnClick="btnVoidAchiever1_Click" />
                                                        </asp:Panel>
                                            </table>
                                            <table id="tbPlayerInfo" runat="server" cellspacing="0" cellpadding="0" style="border-collapse: separate; height: 193px; width: 100%; border-width: 0;"
                                                class="grid1">
                                                <tr>
                                                    <td width="220" valign="top">
                                                        <table cellspacing="0" cellpadding="0" style="width: 100%; border-width: 0; border-collapse: separate; background-color: #D6D5D4;">
                                                            <tr>
                                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                                    <asp:Label ID="lblPlayerName" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">Player ID:&nbsp;<asp:Label ID="lblPlayerId" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr id="trEncore" runat="server" visible="false">
                                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">Encore ID:&nbsp;<asp:Button ID="btnLinkAccount" Visible="false" BorderStyle="None" CssClass="btn small" Text="Link Account" OnClick="btnLinkAccount_Click" runat="server" /><asp:Label ID="lblenrollCoreId" Visible="false" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                                    <label>
                                                                        DOB:&nbsp;</label><asp:Label ID="lblDOB" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                                    <asp:Panel ID="pnlMembersince" runat="server">
                                                                        <label>
                                                                            Member Since:&nbsp;</label><asp:Label ID="lblDoj" runat="server" />
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                                    <asp:PlaceHolder ID="pnlExpiration" runat="server">
                                                                        <label>
                                                                            Tier Expiration:&nbsp;</label><asp:Label ID="lblTierExpiration" runat="server" />
                                                                    </asp:PlaceHolder>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                                    <div id="pnlEnrolledProperty" runat="server" visible="true">
                                                                        <label>
                                                                            Enrolled At:&nbsp;</label>
                                                                        <asp:Label ID="lblEnrolledAt" runat="server" />
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                                    <div id="divAccountType" runat="server" visible="false">
                                                                        <label>
                                                                            Account Type:&nbsp;</label>
                                                                        <asp:Label ID="lblAccountType" runat="server" />
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                </tr>
                                                <%--<tr>
                                                <td valign="top" align="left" style="border-width: 0; height: 15px;">
                                                    <label>
                                                        Account Type:&nbsp;</label>
                                                    <asp:Label ID="lblAccountType" runat="server" />
                                                </td>
                                            </tr>--%>
                                            </table>
                                            </td>
                                        <td valign="top" rowspan="2">
                                            <table cellspacing="0" cellpadding="0" style="height: 100%; width: 100%; border-width: 0; border-collapse: separate; background-color: #D6D5D4;">
                                                <tr>
                                                    <td valign="top" align="center" style="border-width: 0; height: 85px;">
                                                        <asp:ImageButton ID="imgTier" runat="server" Height="55px" Width="90px" AlternateText="Next" /><br />
                                                        <asp:Label ID="imgTierLabel" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton OnClientClick="javascript:launchcard();" Text="Reprint Card" ID="lnkReprintCard"
                                                            runat="server"></asp:LinkButton><br />
                                                        <asp:LinkButton OnClientClick="javascript:launchreissuecard();" Text="Reissue Card"
                                                            ID="lnkReissueCard" runat="server"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                            </tr>
                                             <tr>
                                                 <td valign="top" align="left" style="border-width: 0; height: 15px;" colspan="2">
                                                     <div id="divOccupation" runat="server" style="margin-left: 5px; margin-top: 5px;">
                                                         <asp:Label ID="lblOccupation" Width="300px" Style="word-wrap: normal; word-break: break-word" runat="server">
                                                                            Occupation:&nbsp;</asp:Label>
                                                     </div>
                                                 </td>
                                             </tr>
                                            <tr>
                                                <td class="commentIndicator">
                                                    <asp:Button ID="btnFl" Text="Fl" OnClick ="btnFl_Click" runat="server" CssClass="playerFlag playerFlagPurple" />
                                                    <asp:Image ID="imgIsDiscreet" ImageUrl="~/Images/Icons/iconDi.png" Visible="false" runat="server" />
                                                    <asp:Button ID="btnInt" OnClick="btnInt_Click" Text="In" CssClass="playerFlag playerFlagOrange" Visible="false" runat="server" />
                                                    <asp:ImageButton ID="btnDap1" OnClick="btnDap_Click" ImageUrl="~/Images/Icons/iconEx.png" runat="server" />
                                                    <asp:Button ID="btnPropertyDap" Text="PR" OnClick="btnPropertyDap_Click" Class="playerFlag playerFlagRed" Visible="true" runat="server" />
                                                    <asp:ImageButton ID="btnMerge1" OnClick="btnMerge_Click" ImageUrl="~/Images/Icons/iconMe.png" runat="server" />
                                                    <asp:Button ID="btnAssociatedHosts" OnClick="btnAssociatedHosts_Click" Text="Hs" CssClass="playerFlag playerFlagBlue" Visible="false" runat="server" />
                                                    <asp:Button ID="btnCmntCount" OnClick="btnCmntCount_Click" Text="0" Class="playerFlag playerFlagOrange" Visible="false" runat="server" />
                                                    <asp:Button ID="btnCr" Text="Cr" OnClick="btnCr_Click" Class="playerFlag playerFlagBlack" Visible="false" runat="server" />
                                                    <asp:Button ID="btnLt" Text="Lt" OnClick="btnLt_Click" Class="playerFlag playerFlagBlack" Visible="false" runat="server" />
                                                    <asp:Button ID="btnHt" OnClick="btnHt_Click" Text="Ht" Class="playerFlag playerFlagHt" Visible="false"
                                                        runat="server" />
                                                    <asp:Button ID="btnLd" OnClick="btnLd_Click" Text="Ld" Class="playerFlag playerFlagLd" Visible="false"
                                                        runat="server" />
                                                    <asp:Button ID="btnIh" Text="Ih" Class="playerFlag playerFlagIh" Visible="false"
                                                        runat="server" />
                                                    <asp:Button ID="btnUt" OnClick="btnUt_Click" Text="Ut" Class="playerFlag playerFlagHt" Visible="false"
                                                        runat="server" />

                                                    <asp:Button ID="btnBd" OnClick="btnBd_Click" Text="Bd" Class="playerFlag playerFlagBd"
                                                        Visible="false" runat="server" />
                                                    <asp:Button ID="btnNc" OnClick="btnNc_Click" Text="Nc" Class="playerFlag playerFlagMaroon"
                                                        Visible="false" runat="server" />
                                                    <asp:Button ID="btnDe" OnClick="btnDe_Click" Text="DI" Class="playerFlag playerFlagBlack"
                                                        Visible="false" runat="server" />
                                                    <asp:Button ID="btnTr" OnClick="btnTr_Click" Text="Tr" Class="playerFlag playerFlagPurple"
                                                        Visible="false" runat="server" />
                                                    <asp:Button ID="secondryAddressFlag" OnClick="btnsecondryAddressFlag_Click" Text="Sa"
                                                        Class="playerFlag playerFlagWhiteSmoke" Visible="false" runat="server" />
                                                    <asp:Button ID="btnExpiredIDflag" Text="ID" OnClick="btnExpiredIDflag_OnClick" Class="playerFlag playerFlagRed" Visible="false"
                                                        runat="server" />
                                                    <asp:Button ID="btnTempAccountFlag" OnClick="btnTempAccountFlag_Click" Text="Tm"
                                                        Class="playerFlag playerFlagOrange" Style="text-decoration: none; color: Black; padding-left: 2px; font-weight: bold;" Visible="false"
                                                        runat="server" />
                                                    <asp:Button ID="btnPayPlus" OnClick="btnPayPlus_Click" Text="P+" CssClass="playerFlag playerFlagViolet" Visible="false" runat="server" />
                                                    <asp:Button ID="btnEp" Text="Ep" OnClick="btnEp_Click" Class="playerFlag playerFlagLd" Visible="true" runat="server" />
                                                    <asp:Button ID="btnEr" Text="Er" OnClick="btnEr_Click" Class="playerFlag playerFlagMaroon" Visible="true" runat="server" />

                                                    <asp:Button ID="btnBucketFrz" OnClick="btnBucketFrz_Click" Text="Fz" Class="playerFlag playerFlagPromoFreeze"
                                                        Visible="false" runat="server" ToolTip="Frozen Account" />
                                                    <asp:Button ID="btnPinLock" OnClick="btnPinLock_Click" Text="Bp" CssClass="playerFlag playerFlagPromoFreeze" Visible="false" runat="server" ToolTip="Bad PIN" />
                                                </td>
                                            </tr>
                                            </table>
                                        <table cellspacing="0" cellpadding="0" runat="server" id="tbClubInfo" height="100px"
                                            style="border-collapse: separate; height: 155px; width: 100%; border-width: 0; font-size: 11px; padding: 10px 5px 5px 8px;">
                                            <tr>
                                                <td style="padding: 0; width: 50%;" valign="top">
                                                    <table cellspacing="0" cellpadding="0" style="width: 100%; border-width: 0; border-collapse: separate;">
                                                        <tr>
                                                            <td style="padding: 0; padding-top: 5px;">
                                                                <asp:ImageButton ID="ImgCrntTier" Height="55px" Width="90px" runat="server" AlternateText="Next" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding: 0; padding-bottom: 2px;">
                                                                <label>
                                                                    Current
                                                                    <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>
                                                                    -
                                                                </label>
                                                                <asp:Label ID="lblcrntTier" Font-Bold="true" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding: 0;">
                                                                <label>
                                                                    Current
                                                                    <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTierPoints %>:</label>
                                                            </td>
                                                        </tr>
                                                        <tr valign="top" style="border: 0px;">
                                                            <td style="padding: 0; padding-bottom: 10px; font-weight: bold;">
                                                                <asp:Label ID="lblcrnttierpoints" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding: 0;">
                                                                <label>
                                                                    Need to Retain
                                                                    <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>:</label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding: 0;">
                                                                <asp:Label ID="lblretainTier" Font-Bold="true" runat="server"></asp:Label>
                                                                &nbsp;By&nbsp;<asp:Label ID="lblretainTierDate" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="padding: 0; width: 50%;" valign="top">
                                                    <table cellspacing="0" cellpadding="0" id="tbnextTier" runat="server" style="height: 100%; width: 100%; border-width: 0; border-collapse: separate;">
                                                        <tr>
                                                            <td style="padding: 0; padding-top: 5px;">
                                                                <asp:ImageButton ID="ImgNextTier" Height="55px" Width="90px" ImageUrl="" runat="server"
                                                                    AlternateText="Next" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding: 0; padding-bottom: 2px;">
                                                                <label>
                                                                    Next
                                                                    <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>
                                                                    -
                                                                </label>
                                                                <asp:Label ID="lblnextTier" Font-Bold="true" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding: 0;">
                                                                <label>
                                                                    Points Required:</label>
                                                            </td>
                                                        </tr>
                                                        <tr valign="top" style="border: 0px;">
                                                            <td style="padding: 0; padding-bottom: 10px; font-weight: bold;">
                                                                <asp:Label ID="lblPointsRequired" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding: 0;">
                                                                <label>
                                                                    Required to Next
                                                                    <%=ATI.Loyalty.WebApp.Global.TierDisplayName %>:</label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="padding: 0;">
                                                                <asp:Label ID="lblnextTierPoints" Font-Bold="true" runat="server"></asp:Label>
                                                                &nbsp;Points by&nbsp;<asp:Label ID="lblnextTierPointsDate" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                            <table cellspacing="0" cellpadding="0" runat="server" id="tbPlayerImages" style="border-collapse: separate; height: 155px; width: 100%; border-width: 0;">
                                                <tr>
                                                    <td style="width: 120px; padding-left: 13px;">
                                                        <table cellspacing="0" cellpadding="0" style="height: 100%; width: 100%; border-width: 0; border-collapse: separate;">
                                                            <tr>
                                                                <td style="padding: 0;">
                                                                    <img src="Images/photo.png" />
                                                                </td>
                                                                <td style="padding: 0;">
                                                                    <asp:ImageButton ID="ImgPhoto" CssClass="dg-picture-zoom" ImageUrl="~/Images/placeholderPicture.png"
                                                                        OnClientClick="return launchWindow('dialog1','PHOTO','25','dvPlayer');" Height="95"
                                                                        Width="85" runat="server" AlternateText="Next" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td style="padding-left: 15px;">
                                                        <table>
                                                            <tr>
                                                                <td style="padding: 0;" valign="bottom">
                                                                    <img src="Images/identification.png" />
                                                                </td>
                                                                <td style="padding: 0;">
                                                                    <asp:ImageButton Width="160" CssClass="dg-picture-zoom" ID="ImgIdentification" ImageUrl="~/Images/placeholderID.png"
                                                                        OnClientClick="return launchWindow('dialog1','PHOTO','25','dvCard');" Height="150"
                                                                        runat="server" AlternateText="Next" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table id="tbAchieverInfo" runat="server" cellspacing="0" cellpadding="0" style="border-collapse: separate; height: 155px; width: 100%; border-width: 0;"
                                                class="grid1">
                                                <tr>
                                                    <td>
                                                        <uc1:ucDashboardAchiever ID="ucDashboardAchiever1" runat="server" />
                                                    </td>
                                                </tr>
                                            </table>
                                            <ig:WebDialogWindow ID="wdwShowLinks" runat="server" Height="500px" InitialLocation="Centered"
                                                Modal="True" Moveable="False" Width="680px">
                                                <Header CaptionText="Player Links" CssClass="popup-header bg-color">
                                                </Header>
                                                <ContentPane>
                                                    <Template>
                                                        <asp:Repeater ID="RPShowLink" runat="server">
                                                            <HeaderTemplate>
                                                                <table style="width: 100%; table-layout: fixed;">
                                                                    <tr>
                                                                        <th class="igg_HeaderCaption grid-header" style="10%">Player ID
                                                                        </th>
                                                                        <th class="igg_HeaderCaption grid-header" style="90%">
                                                                        Player Name</td>
                                                                    </tr>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tr class="ig_Alt igg_Alt alternate-row  igg_ActiveRow">
                                                                    <td>
                                                                        <asp:LinkButton ID="lbShowDetails" runat="server" Text='<%#Eval("UniversalPlayerID")%>'
                                                                            CausesValidation="False" ToolTip="Edit" CommandArgument='<%#Eval("LinkedPlayerID")%>'
                                                                            CommandName="ShowDetails" OnCommand="IB_Click" OnClientClick="return true;"></asp:LinkButton>
                                                                    </td>
                                                                    <td>
                                                                        <%#Eval("DisplayName")%>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                </table>
                                                            </FooterTemplate>
                                                        </asp:Repeater>
                                                    </Template>
                                                </ContentPane>
                                            </ig:WebDialogWindow>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlPlayerInfo" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 6px; border: 0px;"></td>
                <td style="width: 207px; border: 0px; height: 265px; padding-top: 5px;" valign="top">
                    <table style="width: 207px; height: 25px; background-color: #424343;">
                        <tr style="color: White; padding: 0px; margin: 0px;">
                            <td align="left" style="padding-left: 6px; font-weight: bold">Balances
                            </td>
                        </tr>
                    </table>
                    <div style="background-color: #D6D5D4; line-height: 12px; padding-bottom: 5px;" class="tblscroll">
                        <table id="tblBucketbalance" cellpadding="0" cellspacing="0" style="border: 0px; font-size: 10px; background-color: #D6D5D4; width: 207px;"
                            class="grid1">
                            <asp:PlaceHolder ID="pnlTodayEarnedTierPoints" runat="server">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <label style="font-weight: bold;">
                                            <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTodayEarnedTierPoints%>
                                        :</label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblTodayEarnedTierPoints"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlTierPoints" runat="server">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <label style="font-weight: bold;">
                                            <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTierPoints %>
                                        :</label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblTierPoints"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlTodayEarnedComps" runat="server">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <label style="font-weight: bold;">
                                            <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTodayEarnedComps%>
                                        :</label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblTodayEarnedComps"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlComps" runat="server">
                                <tr id="trComps" runat="server" style="cursor: pointer;">
                                    <td valign="bottom" style="font-size: 10px;">
                                        <label style="font-weight: bold;">
                                            <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameComps %>
                                        :</label>
                                        <img title="Collapse Row" runat="server" style="margin-top: 2px;" class="ighg_ExpandButton" id="compPlus" alt="Collapse Row" src="ig_res/Default/images/ighg_Expand.gif" mkr="expColBtn" un="0" />
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblComps"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="toBeOpen">
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="Label1" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                         <%=ATI.Loyalty.WebApp.Global.DisplaySubbucketName.DisplayNameBase%> 
                                          Dollars :</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                        <asp:Label runat="server" ID="lblBaseDollar"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="toBeOpen">
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="lblBonusDollarCaption" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                         <%=ATI.Loyalty.WebApp.Global.DisplaySubbucketName.DisplayNameBonus%> 
                                          Dollars :</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                        <asp:Label runat="server" ID="lblBonusDollar"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="toBeOpen">
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="lblPromotionalDollarsCaption" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                         <%=ATI.Loyalty.WebApp.Global.DisplaySubbucketName.DisplayNamePromotional%>
                                            Dollars  :</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                        <asp:Label runat="server" ID="lblPromotionalDollars"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlBucket" runat="server">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:LinkButton ID="displayBucket" runat="server" OnClientClick="javascript:displayBucket_OnClick();"><label style="font-weight: bold;"><%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameBucket%> :</label></asp:LinkButton>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right" valign="bottom">
                                        <asp:Label runat="server" ID="lblBucket"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <tr>
                                <td colspan="2" style="font-size: 5px">&nbsp;
                                </td>
                            </tr>
                            <asp:PlaceHolder ID="pnlDeferred" runat="server">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <label style="font-weight: bold;">
                                            <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameDeferredCashback %>
                                        :</label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblDiscretionary"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlGift" runat="server">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="lblGiftCaption" Style="font-weight: bold;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameGiftPoints%> :</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblGift"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="PnlCashbackPointEaredToday" runat="server">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <label style="font-weight: bold;">
                                            <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTodayEarnedCashback%>
                                        :</label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblTodayEarnedCashback"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlCashBackPoint" runat="server">
                                <tr id="trCashBackPoint" runat="server" style="cursor: pointer;">
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="lblCashbackPointsCaption" Style="font-weight: bold;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameCashbackPoints%> :</asp:Label>
                                        <img title="Collapse Row" style="margin-top: 2px;" class="ighg_ExpandButton" runat="server" id="pointPlus" alt="Collapse Row" src="ig_res/Default/images/ighg_Expand.gif" mkr="expColBtn" un="0" />
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblCashbackPoint"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="toBeOpenPoint">
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="Label3" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplaySubbucketName.DisplayNameBase%>
                                          Points   :</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                        <asp:Label runat="server" ID="lblBasePoints"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="toBeOpenPoint">
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="lblBonusPointsCaption" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplaySubbucketName.DisplayNameBonus%>
                                          Points   :</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                        <asp:Label runat="server" ID="lblBonusPoints"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="toBeOpenPoint">
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="lblPromotionalPointsCaption" CssClass="subBucketFontColor" Style="font-weight: bold; margin-left: 10px;">
                                       <%=ATI.Loyalty.WebApp.Global.DisplaySubbucketName.DisplayNamePromotional%>
                                           Points  :</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px;" valign="bottom">
                                        <asp:Label runat="server" ID="lblPromotionalPoints"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlCompBucketAwardBalance" runat="server" Visible="false">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <label style="font-weight: bold;">
                                            <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameComps %>
                                        Awards :</label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblCompBucketAwardBalance"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlTierPointBucketAwardBalance" runat="server" Visible="false">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="Label2" Style="font-weight: bold;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameCashbackPoints%> Awards:</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right;" valign="bottom">
                                        <asp:Label runat="server" ID="lblTierPointBucketAwardBalance"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder ID="pnlBucketAwards" runat="server">
                                <tr>
                                    <td valign="bottom" style="font-size: 10px;">
                                        <asp:Label runat="server" ID="lblBucketAwards" Style="font-weight: bold;">
                                        <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameBucket%> Awards:</asp:Label>
                                    </td>
                                    <td style="font-weight: bold; font-size: 10px; text-align: right" valign="bottom">
                                        <asp:Label runat="server" ID="lblBucketAwardsBalance"></asp:Label>
                                    </td>
                                </tr>
                            </asp:PlaceHolder>
                        </table>
                    </div>
                    <div valign="bottom" style="background-color: #D6D5D4; margin-bottom: 10px;" align="center">
                        <asp:Button ID="btnIssueComp" runat="server" BorderStyle="None" Width="170px" OnClick="btnIssueComp_Click"
                            CssClass="btn small" Text="Issue Comp" />
                        <asp:Button ID="btnIssueCompInactive" runat="server" BorderStyle="None" Visible="false"
                            Width="170px" Height="27px" CssClass="btn small" Text="Issue Comp" OnClick="btnIssueCompInactive_Click" />
                        <asp:LinkButton ID="lnkTabPage" Style="display: none;" OnClick="lnkTabPage_Click"
                            runat="server"></asp:LinkButton>
                    </div>
                </td>
                <td style="width: 205px; border: 0px; height: 279px; padding-top: 5px; padding-left: 7px;"
                    valign="top" align="left">
                    <table cellspacing="0" cellpadding="0" style="width: 207px; height: 25px; background-color: #424343;">
                        <tr style="color: White; padding: 0px; margin: 0px;">
                            <td align="left" style="padding-left: 6px;">
                                <strong>
                                    <asp:Label ID="lblTheoWinTitle" runat="server"></asp:Label></strong>
                            </td>
                        </tr>
                    </table>
                    <table cellspacing="0" cellpadding="0" style="height: 279px; width: 100%; border: 2px; background-color: #D6D5D4; margin-bottom: 10px;">
                        <tr style="height: 12px; font-size: 10px;">
                            <td valign="top" style="padding-left: 5px; padding-top: 5px; font-size: 10px;">
                                <strong>Dom Property:</strong>
                            </td>
                            <td valign="top" style="padding-top: 5px; font-size: 10px;" align="left">
                                <strong>
                                    <asp:Label ID="lblDomProperty" runat="server"></asp:Label></strong>
                            </td>
                        </tr>
                        <tr style="height: 12px; font-size: 10px;">
                            <td valign="top" style="padding-left: 5px; padding-top: 5px; font-size: 10px;">
                                <strong>Dom Reason:</strong>
                            </td>
                            <td valign="top" style="padding-top: 5px; font-size: 10px;" align="left">
                                <strong>
                                    <asp:Label ID="lblDomReasonDesc" runat="server"></asp:Label></strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="bottom" colspan="2">
                                <asp:UpdatePanel runat="server" ID="upd2">
                                    <ContentTemplate>
                                        <div onclick="return launchTheoWindow();">
                                            <iframe height="175px" width="185px" id="theiframe" src="PlayerDashboardTheoWinChart.aspx"
                                                frameborder="0" scrolling="no" onload="iframeclick()"></iframe>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="height: 228px" id="trtrip" runat="server">
                <td valign="top" colspan="4">
                    <table cellspacing="0" cellpadding="0" style="height: 100%; width: 100%; border-width: 0; background-color: #D6D5D4;">
                        <tr id="trTripHistoryGraphHeader" runat="server">
                            <td height="22px" colspan="2" style="background-color: #424342; color: White; padding-left: 5px;">PLAYER TRIP HISTORY - Lifetime Trips for Slot Ratings at &nbsp;<asp:Label ID="lblDefaultProperty"
                                runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr valign="top" id="trTripHistoryGraph" runat="server">
                            <td style="width: 20%; padding-left: 10px;">
                                <table style="width: 100%;" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td style="padding-top: 18px;" colspan="2">
                                            <label style="padding-left: 2px; font-weight: bold;">
                                                Choose a Property</label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="padding-top: 8px;" valign="top" colspan="2">
                                            <asp:DropDownList ID="ddlProperty" runat="server" Width="145" Height="25px" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="padding-top: 18px;" colspan="2">
                                            <label style="padding-left: 2px; font-weight: bold;">
                                                Choose a Pre-Set View</label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="padding-top: 8px;" valign="top" colspan="2">
                                            <asp:DropDownList ID="ddlPreSetView" runat="server" Width="145" Height="25px" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlPreSetView_SelectedIndexChanged1">
                                                <asp:ListItem Text="View Last 3 Trips" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="View Last 6 Trips" Value="6"></asp:ListItem>
                                                <asp:ListItem Text="View Last 12 Trips" Value="12"></asp:ListItem>
                                                <asp:ListItem Text="View MTD" Value="MONTHTODATE"></asp:ListItem>
                                                <asp:ListItem Text="View YTD" Value="YEARTODATE"></asp:ListItem>
                                                <asp:ListItem Text="View LTD" Value="LIFETODATE"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="padding-top: 25px;" colspan="2">
                                            <label style="font-weight: bold;">
                                                Create a custom View</label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="padding-top: 8px;">
                                            <label>
                                                From</label>
                                            &nbsp;
                                        </td>
                                        <td style="padding-top: 8px;">
                                            <asp:TextBox ID="txtfrom" runat="server" Width="75" CssClass="inputDate" onchange="DisplayRefresh"></asp:TextBox>
                                            <img id="img1" runat="server" onclick="javascript:AskConfirmation1();" src="~/Images/calendar_icon.png"
                                                style="width: 22px; height: 20px; vertical-align: middle;" />
                                            <div style="z-index: 999; background-color: Aqua; position: relative;">
                                                <igE:WebMonthCalendar ID="CalendarViewmaster" runat="server" ChangeMonthToDateClicked="true"
                                                    CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                    StyleSetName="Default" Width="100px">
                                                    <ClientEvents SelectionChanged="set_str_date1" />
                                                </igE:WebMonthCalendar>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="padding-top: 8px;">
                                            <label>
                                                To</label>
                                        </td>
                                        <td style="padding-top: 8px;">
                                            <asp:TextBox ID="txtTo" runat="server" Width="75" CssClass="inputDate" onchange="DisplayRefresh"></asp:TextBox>
                                            <img id="img2" runat="server" onclick="javascript:AskConfirmation2();" src="~/Images/calendar_icon.png"
                                                style="width: 22px; height: 20px; vertical-align: middle;" />
                                            <div style="z-index: 999; background-color: Aqua; position: relative;">
                                                <igE:WebMonthCalendar ID="WebMonthCalendar1" runat="server" ChangeMonthToDateClicked="true"
                                                    CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                    StyleSetName="Default" Width="100px">
                                                    <ClientEvents SelectionChanged="set_str_date2" />
                                                </igE:WebMonthCalendar>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="padding-top: 10px;" colspan="2">
                                            <asp:Button CssClass="btn small" ID="btnLineGraph" runat="server" OnClientClick="return ValidateInputs();"
                                                BorderStyle="None" OnClick="btnLineGraph_Click" Text="Refresh Chart" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="width: 68%">
                                <asp:UpdatePanel runat="server" ID="upd3">
                                    <ContentTemplate>
                                        <div style="z-index: 1; overflow-y: scroll; overflow-x: hidden; height: 300px;">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <div id="dvMsg" style="position: absolute; width: 569px; height: 197px; background-color: white; display: none;">
                                                            <table>
                                                                <tr>
                                                                    <td align="center" valign="middle" style="height: 197px; width: 570px;">
                                                                        <h4>No Play Available for Time Period Selected.
                                                                        </h4>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </div>
                                                        <igch:UltraChart ID="UltraChart1" runat="server" ChartType="LineChart" Version="10.3"
                                                            CandleChart-HighLowVisible="True" Height="250px" Width="569px">
                                                            <Legend Visible="True" BorderThickness="0">
                                                                <Margins Left="50" Bottom="0" Right="0" Top="0" />
                                                            </Legend>
                                                            <ColorModel AlphaLevel="150">
                                                            </ColorModel>
                                                            <LineChart StartStyle="Square">
                                                                <LineAppearances>
                                                                    <igchartprop:LineAppearance>
                                                                        <LineStyle MidPointAnchors="True" />
                                                                        <IconAppearance>
                                                                            <PE ElementType="None" />
                                                                        </IconAppearance>
                                                                    </igchartprop:LineAppearance>
                                                                </LineAppearances>
                                                            </LineChart>
                                                            <Axis>
                                                                <PE ElementType="None" Fill="Cornsilk" StrokeOpacity="225" />
                                                                <X LineThickness="1" TickmarkInterval="0" Visible="True" Extent="20">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels Font="Verdana, 7pt" HorizontalAlign="Near" ItemFormatString="&lt;ITEM_LABEL&gt;"
                                                                        Orientation="Horizontal" VerticalAlign="Center">
                                                                        <SeriesLabels Font="Verdana, 7pt" HorizontalAlign="Center" Orientation="Horizontal"
                                                                            VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </X>
                                                                <Y Extent="10" LineThickness="1" TickmarkInterval="20" TickmarkStyle="Smart" Visible="True">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels Font="Verdana, 7pt" HorizontalAlign="Far" ItemFormatString="&lt;DATA_VALUE:00.##&gt;"
                                                                        Orientation="Horizontal" VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Center" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </Y>
                                                                <Y2 TickmarkInterval="0" Visible="False">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels HorizontalAlign="Near" ItemFormatString="&lt;DATA_VALUE:00.##&gt;" Orientation="Horizontal"
                                                                        VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </Y2>
                                                                <X2 TickmarkInterval="0" Visible="False">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels HorizontalAlign="Near" ItemFormatString="&lt;ITEM_LABEL&gt;" Orientation="VerticalLeftFacing"
                                                                        VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </X2>
                                                                <Z TickmarkInterval="0" Visible="True">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Horizontal" VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </Z>
                                                                <Z2 TickmarkInterval="0" Visible="True">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Horizontal" VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </Z2>
                                                            </Axis>
                                                            <TitleBottom ClipText="False" HorizontalAlign="Far" Location="Bottom">
                                                            </TitleBottom>
                                                            <Border Color="206, 207, 206" />
                                                            <Tooltips EnableFadingEffect="True" />
                                                        </igch:UltraChart>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBoxList ID="chkBoxListParameters" runat="server" AutoPostBack="True" OnSelectedIndexChanged="chkBoxListParameters_SelectedIndexChanged"
                                                            RepeatColumns="4" RepeatDirection="Horizontal" CellPadding="1" CellSpacing="5" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr id="trUserSelectedData" runat="server">
                            <td>
                                <ucUserSeletedGraph:ucTripHisotryUserSelectGraph ID="ucUserSeletedGraph" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td style="padding-top: 10px; padding-left: 10px;" colspan="2">
                                <asp:Label ID="lblPlayerMessage" runat="server" Text="" ForeColor="Red"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr id="trCompSummary" runat="server" visible="false">
                <td colspan="4" valign="top" style="height: 319px">
                    <iframe id="ifrCompContent" scrolling="no" runat="server" frameborder="0" style="height: 100%; width: 100%; border: 0"></iframe>
                </td>
            </tr>
        </table>


        <%-- Alert Frozen buckets model popup --%>
        <div class="bootstrap-iso">
            <div id="divModalPopup" class="modal fade border-success modal-lg:modal-dialog-centered" role="dialog">
                <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
                    <div class="modal-content" style="width: 590px; height: 450px;">
                        <div class="modal-header alert-success" style="font-size: small">
                            <h6 class="modal-title font-weight-bold text-dark"></h6>
                            <button type="button" onclick="LoadPlayerDashBoard();" class="close" data-dismiss="modal">&times;</button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="UpdateModelPopup" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body" id="divModelBody" runat="server">
                                    <div class="row" style="height:320px;overflow-y:scroll;">
                                        <div class="col-12">
                                            <asp:GridView runat="server" ID="gvFrozenBuckets" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                                AlternatingRowStyle-BackColor="LightGray"
                                                DataKeyNames="BucketViewId" SelectedIndex="-1" Height="100%" Width="100%" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px"
                                                ForeColor="Black" GridLines="Horizontal"
                                                Font-Bold="False" HeaderStyle-Height="5%" PagerStyle-CssClass="pagination-ys" RowStyle-CssClass="ellipsis">
                                                <Columns>
                                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" ItemStyle-CssClass="hdpad10">
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="true" OnCheckedChanged="ChkSelectAll_OnCheckedChanged" />
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="ChkSelect_OnCheckedChanged" />
                                                            <asp:HiddenField runat="server" ID="hdnBucketViewId"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "BucketViewId") != null ? DataBinder.Eval(Container.DataItem, "BucketViewId").ToString(): string.Empty %>'></asp:HiddenField>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="FrozenDateTime" HeaderText="<%$Resources:GRD_FROZEN_DATE_TIME %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="40%" ItemStyle-Width="40%" HeaderStyle-CssClass="hdpad10" ItemStyle-CssClass="hdpad10" ItemStyle-Font-Size="14px" />
                                                    <asp:BoundField DataField="BucketViewName" HeaderText="<%$Resources:GRD_BUCKET %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="40%" ItemStyle-Width="40%" HeaderStyle-CssClass="hdpad10" ItemStyle-CssClass="hdpad10" ItemStyle-Font-Size="14px" />
                                                    <asp:BoundField DataField="Property" HeaderText="<%$Resources:GRD_PROPERTY %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="40%" ItemStyle-Width="40%" HeaderStyle-CssClass="hdpad10" ItemStyle-CssClass="hdpad10" ItemStyle-Font-Size="14px" />
                                                </Columns>
                                                <EmptyDataTemplate>
                                                    <div class="row">
                                                        <div class="col" style="line-height: 25px; padding-left: 25px; font-weight: bold;">
                                                            <label class="font-weight-bold"><%Localize("GRD_NO_RECORD");%>  </label>
                                                        </div>
                                                    </div>
                                                </EmptyDataTemplate>
                                                <HeaderStyle BackColor="Black" Font-Bold="True" Font-Size="Small" Height="45px" ForeColor="White" />
                                                <AlternatingRowStyle CssClass="grid-alt-row" />
                                                <RowStyle CssClass="grid-row" Height="40" />
                                                <SelectedRowStyle CssClass="selected-row" Height="41" />

                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 text-center">
                                            <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row pt-2">
                                        <div class="col-12" style="padding-bottom: 5px;">
                                            <asp:Button ID="btnUnfreeze" Font-Size="Small" Text="<%$Resources:BTN_UNFREEZE%>" Width="108px" Height="35px" CssClass="btn btn-success" Enabled="false" Style="float: right;" runat="server" OnClick="BtnUnfreeze_OnClick" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>

        <%-- Alert model popup --%>
        <div class="bootstrap-iso">
            <div id="divAlertModalPopup" class="modal fade border-success modal-lg:modal-dialog-centered" role="dialog">
                <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
                    <div class="modal-content" style="width: 590px; height: 250px;">
                        <div class="modal-header alert-success" style="font-size: small">
                            <h6 class="modal-title font-weight-bold text-dark"></h6>
                            <button type="button" onclick="LoadPlayerDashBoard();" class="close" data-dismiss="modal">&times;</button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="UpdateAlertPopup" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body" id="div1" runat="server">
                                    <div class="row">
                                        <div class="col-12 text-center">
                                            <asp:Label ID="lblAlertMessage" runat="server" ForeColor="Green" Text="<%$Resources:MSG_SUCCESS %>"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row pt-2">
                                        <div class="col-12" style="padding-bottom: 5px; text-align:center;margin-top: 15px;">
                                            <asp:Button ID="btnPopupAlertOK" runat="server"  Text="<%$Resources:BTN_OK %>" Height="37px" CssClass="btn btn-success" OnClientClick="LoadPlayerDashBoard();" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>


        <asp:HiddenField ID="hdnPlayerID" runat="server" />
        <asp:HiddenField ID="hdnDAPPlayer" runat="server" />
        <asp:HiddenField ID="hdnExclusionMessage" runat="server" />
        <asp:HiddenField ID="hidMessage" runat="server" />
        <asp:HiddenField ID="hdnTheoId" Value="0" runat="server" />
        <asp:HiddenField ID="hdnTheoPlayerId" Value="0" runat="server" />
        <asp:HiddenField ID="hdnTheoDvId" Value="0" runat="server" />
        <asp:HiddenField ID="hdnDefaultPropId" runat="server" />
        <asp:HiddenField ID="hdnDefaultPropName" runat="server" />
        <asp:HiddenField ID="hdnPieChartTitle" runat="server" />
        <asp:LinkButton ID="lnkTheoWindow" Style="display: none;" OnClick="lnkTheoWindow_Click"
            runat="server"></asp:LinkButton>
    </form>
</body>
</html>
