<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManualTierExpiration_popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ManualTierExpiration_popup" %>

<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <title></title>
    <script language="javascript" type="text/javascript">
        function CancelPopup() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            parent.Reload();

        }
    </script>
    <style type="text/css">
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight ,.igdw_BodyCornerBottomLeft, .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:UpdatePanel ID="up" runat="server">
        <ContentTemplate>
            <div>
                <table>
                    <tr>
                        <td>
                            <asp:HiddenField runat="server" ID="hdncancel" />
                            <asp:HiddenField runat="server" ID="hdnReprocess" />
                            <asp:ScriptManager runat="server" ScriptMode="Auto" ID="ScriptManager1" />
                            <table align="center" style="height: 20px" width="100%">
                                <tr style="height: 100px">
                                    <td>
                                        <div class="H10 NewLine">
                                        </div>
                                        <asp:Timer ID="Timer1" runat="server" Enabled="False" Interval="500" OnTick="timer_Ticked" />
                                        <div id="progress" runat="server" style="width: 300px; height: 20px; float: left;
                                                                                                                                                      margin-left: 40px; border: 1px solid black;">
                                            <div id="bar" runat="server" style="width: 0px; height: 20px; background-color: green;">
                                            </div>
                                        </div>
                                        <div style="padding-top: 4px;">
                                            <asp:Label ID="BarCount" runat="server" Text="0/0   0%" Style="padding-left: 10px;" />
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 100px">
                                        <table>
                                            <tr style="height: 25px">
                                                <td style="width: 40px">
                                                </td>
                                                <td style="width: 160px">
                                                    Total Club
                                                </td>
                                                <td>
                                                    <asp:Label runat="server" ID="lblTotalClub" Text="0"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr style="height: 25px">
                                                <td style="width: 40px">
                                                </td>
                                                <td style="width: 160px">
                                                    Up for Expiration
                                                </td>
                                                <td>
                                                    <asp:Label runat="server" ID="lblUpforExpiration" Text="0"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr style="height: 25px">
                                                <td style="width: 40px">
                                                </td>
                                                <td style="width: 160px">
                                                    Processed and Updated:
                                                </td>
                                                <td>
                                                    <asp:Label runat="server" ID="lblProcessedandUpdated" Text="0"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr style="height: 25px">
                                                <td style="width: 40px">
                                                </td>
                                                <td style="width: 160px">
                                                    Failed to Update
                                                </td>
                                                <td>
                                                    <asp:Label runat="server" ID="lblFailedToUpdate" Text="0"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table>
                                <tr style="height: 50px">
                                    <td style="width: 40px">
                                    </td>
                                    <td style="width: 125px">
                                        <asp:Button runat="server" ID="btnCancelProcessing" Text="Cancel Processing" Width="110px"
                                            Height="26px" CssClass="btn large-btn" OnClick="btnCancelProcessing_OnClick" />
                                    </td>
                                    <td style="width: 230px">
                                        Click the Cancel Processing button to stop processing Tier Expirations
                                    </td>
                                </tr>
                                <tr style="height: 50px">
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Button runat="server" Width="110px" Height="26px" ID="btnClose" Text="Close"
                                            CssClass="btn large-btn" OnClick="btnClose_OnClick" />
                                    </td>
                                    <td>
                                        Click Close to continue process records in the background, but close this window.
                                    </td>
                                </tr>
                                <tr style="height: 50px">
                                    <td>
                                    </td>
                                    <td>
                                    </td>
                                    <td>
                                        Please note that once this window is closed, progress can no longer be tracked or
                                        stopped.
                                    </td>
                                </tr>
                                <tr style="height: 50px">
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Button runat="server" ID="btnReprocesFailures" Text="Reprocess Failures" CssClass="btn large-btn"
                                            Width="110px" Height="26px" OnClick="btnReprocesFailures_OnClick" Enabled="False" />
                                    </td>
                                    <td>
                                        Click the Reprocess Failures button to reprocess failed updates.
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
            <div>
                <ig:WebDialogWindow ID="wdgConfiramationPopup" runat="server" Height="400px" Modal="True"
                    Width="520px" WindowState="Hidden" InitialLocation="Centered" CssClass="">
                    <ContentPane>
                        <Template>
                            <div style="clear: both; height: 150px;">
                            </div>
                            <div style="clear: both; text-align: center; height: 150px;">
                                <asp:Label runat="server" ID="lblconfirmText" Font-Bold="True" Text=""></asp:Label>
                            </div>
                            <div style="float: right">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Button CssClass="GoRight btn small" ID="btnNo" Text="No" runat="server" OnClick="btnNo_OnClick" />
                                            <asp:Button CssClass="GoRight btn small" ID="btnConfirm" Text="Yes" runat="server"
                                                OnClick="btnConfirm_OnClick" />
                                        </td>
                                    </tr>
                                </table>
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
        </ContentTemplate>
    </asp:UpdatePanel>
    </form>
</body>
</html>
