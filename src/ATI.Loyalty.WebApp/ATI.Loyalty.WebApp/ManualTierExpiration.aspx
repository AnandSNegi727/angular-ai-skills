<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    CodeBehind="ManualTierExpiration.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManualTierExpiration" %>

<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="ATI.Loyalty.WebApp.Business" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>
<%@ Register TagPrefix="PBControl" Namespace="ATI.Loyalty.WebApp.PBServerControl" Assembly="ATI.Loyalty.WebApp.PBServerControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function TierExpirationPopup() {

            launchWindow('#dialog1', 'ManualTierExpiration_popup.aspx?Child=0', 'Tier Expiration Processing', 1);
        }

        function Reload() {
            window.location.href = 'ManualTierExpiration.aspx';
        }
        
    </script>
    <style type="text/css">
        .window
        {
            width: 600px !important;
            height: 480px !important;
        }
        .popup-content-page
        {
            height: 450px !important;
            padding: 0 !important;
        }
        .marginbottom {
            margin-bottom: 10px;
        }
        .dnone {
            display: none;
        }
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight ,.igdw_BodyCornerBottomLeft, .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }
        .window .close-link{ display: none;}
        
    </style>
    <asp:Panel ID="pnlManualTier" runat="server" CssClass="WFull WFull2">
        <div class="SubHeader RevColor H26">
            <span class="GoLeft">Manual Tier Expiration</span>
        </div>
        <asp:Panel ID="pnlInnerTier" runat="server" CssClass="P4 M2">
            <table>
                <br />
                <br />
                <tr>
                    <td class="W20">
                    </td>
                    <td style="vertical-align: top">
                        <asp:Label runat="server" ID="ManualTierExpirationReq" Text="Manual Tier Expiration Required?"
                            Font-Bold="true"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtTierExpirationReq" ReadOnly="true" Style="margin-left: 25px; text-align:center;
                            width: 80px; margin-top: -5px;"></asp:TextBox>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td style="vertical-align: top">
                        <asp:Label runat="server" ID="lblTeirExpirationThres" Text="Tier Expiration Threshold Crossed?"
                            Font-Bold="true"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="txtTierExpirationThres" ReadOnly="true" Style="margin-left: 25px; text-align:center;
                            width: 80px; margin-top: -5px;"></asp:TextBox>
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <div class="NewLine H20" />
    </asp:Panel>
    <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull WFull2">
        <div style="margin-left: 25px;">
            <asp:Button ID="btnTierExpiration" runat="server" Text="Begin Tier Expiration" CssClass="GoLeft btn small marginbottom" 
                Width="315px" OnClick="btnTierExpiration_OnClick" />
               
        </div>
    </asp:Panel>
    <ig:WebDialogWindow ID="wdgOverride" runat="server" Height="500px" Modal="True" Width="520px"
        WindowState="Normal" InitialLocation="Centered">
        <ContentPane>
            <Template>
                <div style="clear: both;">
                    <uc1:ucOverride ID="ucOverride1" runat="server" OnOnCancel="ucOverride1_OnCancel"
                        OnOnOK="ucOverride1_OnOK" />
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Validation" CssClass="popup-header bg-color backgr">
            <CloseBox Visible="True"></CloseBox>
        </Header>
        <AutoPostBackFlags WindowStateChange="On" />
        <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdgValidPopup" runat="server" Height="400px" Modal="True"
        Width="520px" WindowState="Normal" InitialLocation="Centered" CssClass="">
        <ContentPane>
            <Template>
                <div style="clear: both; height: 130px;">
                </div>
                <div style="clear: both; text-align: center; height: 150px;">
                    <b>Are you sure you want to proceed with Tier Expiration?</b>
                </div>
                <div style="float: right;margin:30px 10px 0 0;">
                    <table>
                        <tr>
                            <td>
                                <asp:Button CssClass="GoRight btn small" ID="btnProceed" Text="OK" runat="server"
                                    OnClick="btnProceed_OnClick" />
                            </td>
                            <td>
                                <asp:Button CssClass="GoRight btn small" ID="btnProceedCancel" Text="Cancel" runat="server"
                                    OnClick="btnProceedCancel_OnClick" />
                            </td>
                        </tr>
                    </table>
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Validation" CssClass="popup-header bg-color backgr">
            <CloseBox Visible="True"></CloseBox>
        </Header>
        <AutoPostBackFlags WindowStateChange="On" />
        <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
    </ig:WebDialogWindow>
    <div id="dialogDefinitionPopUp" class="window" style="width: 800px; height: 560px;">
        <div id="popupheader1" class="popup-header bg-color">
        </div>
        <div class="popup-content-page">
            <iframe id="ifrmPreviewPrize" frameborder="0" scrolling="no" style="width: 100%;
                min-height: 520px;"></iframe>
        </div>
    </div>
    <ig:WebDialogWindow ID="wdgExpireTierConfiramation" runat="server" Height="400px"
        Modal="True" Width="520px" WindowState="Hidden" InitialLocation="Centered" CssClass="">
        <ContentPane>
            <Template>
                <div style="clear: both; height: 150px;">
                </div>
                <div style="clear: both; text-align: center; height: 150px;">
                    <asp:Label runat="server" ID="lblconfirmText" Font-Bold="True" Text="There are no expired tiers available."></asp:Label>
                </div>
                <div style="float: right">
                    <table>
                        <tr>
                            <td>
                                <asp:Button CssClass="GoRight btn small" ID="btnConfirm" Text="OK" runat="server"
                                    OnClick="btnConfirm_OnClick" />
                            </td>
                        </tr>
                    </table>
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Confirmation" CssClass="popup-header bg-color backgr">
            <CloseBox Visible="True"></CloseBox>
        </Header>
        <AutoPostBackFlags WindowStateChange="On" />
        <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
    </ig:WebDialogWindow>
</asp:Content>
