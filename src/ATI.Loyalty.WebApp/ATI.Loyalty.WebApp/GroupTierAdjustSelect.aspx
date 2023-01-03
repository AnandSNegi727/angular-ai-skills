<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    CodeBehind="GroupTierAdjustSelect.aspx.cs" Inherits="ATI.Loyalty.WebApp.GroupTierAdjustSelect" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<asp:Content ID="GroupTierContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="main-content">
        <div class="tabs wizard1">
            <ig:WebTab ID="webTabGroupTier" runat="server" Width="756px" Style="padding-bottom: 10px;"
                AutoPostBackFlags-SelectedIndexChanged="On" EnableOverlappingTabs="true" OnSelectedIndexChanged="webTabGroupTier_SelectedIndexChanged"
                StyleSetName="Office2007Silver">
                <Tabs>
                    <ig:ContentTabItem runat="server" Text="<%$ DisplayName:Select Group [TierName]%>">
                        <Template>
                            <%--  <div class="tabs-content" style="background-color: White; height: 400px; width: 745px;">--%>
                            <br />
                            <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                <tr>
                                    <td valign="top" align="right">
                                        Source File &nbsp;
                                    </td>
                                    <td>
                                        <%-- <input id="flGroupTier" name="flGroupTier" runat="server" type="file" style="width: 200px;"
                                                accept="*.csv,*.txt" enableviewstate="true" />--%>
                                        <asp:FileUpload ID="flupGroupTier" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <br />
                                        <br />
                                        <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                            <tr>
                                                <td width="25%">
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <div class="small-text">
                                                        Click the file icon above to browse to, and select your group tier adjustment source
                                                        file.
                                                        <br />
                                                        <br />
                                                        Once your source file is selected and appears above, click 'Next' to begin adjusting
                                                        the group's tiers, or click 'Cancel' to remove your file from the field.
                                                    </div>
                                                </td>
                                                <td width="45%">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                               
                                <tr>
                                    <td width="25%">
                                        &nbsp;
                                    </td>
                                    <td align="left">
                                         
                                        <asp:Button ID="btnNext" runat="server" CssClass="btn small" Text="Next" OnClick="btnNext_Click" />
                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn small mrgn-rght10px" Text="Cancel" OnClick="btnCancel_Click" />
                                    </td>
                                </tr>
                            </table>
                            <%--  <div class="clear">
                                </div>
                            </div>
                            <div class="clear">
                                &nbsp;</div>
                            <div class="clear">
                            </div>--%>
                        </Template>
                    </ig:ContentTabItem>
                    <ig:ContentTabItem runat="server" Text="Review Source File <br />Validation Results">
                        <Template>
                            <asp:LinkButton runat="server" ID="lnkTab2" OnClick="lnkGroupTierCancel_Click"></asp:LinkButton>
                            <asp:UpdateProgress runat="server" ID="Upr1">
                                <ProgressTemplate>
                                    <img src="Images/ajax-loader-black.gif" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                            <iframe id="iFrame" runat="server" scrolling="no" frameborder="0" style="height: 90%;
                                width: 100%; border: 0"></iframe>
                            </ContentTemplate>
                        </Template>
                    </ig:ContentTabItem>
                    <ig:ContentTabItem runat="server" Text="<%$ DisplayName:Confirm Valid <br/>Group [TierName] Adjustments%>">
                        <Template>
                            <asp:LinkButton runat="server" ID="lnkTab3" OnClick="lnkTab3_Click"></asp:LinkButton>
                            <asp:UpdateProgress runat="server" ID="UpdateProgress1">
                                <ProgressTemplate>
                                    <img src="Images/ajax-loader-black.gif" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                            <iframe id="iFrame1" runat="server" scrolling="no" frameborder="0" style="height: 90%;
                                width: 100%; border: 0"></iframe>
                        </Template>
                    </ig:ContentTabItem>
                    <ig:ContentTabItem runat="server" Text="<%$ DisplayName:Send Valid<br/>Group [TierName] Adjustments%>">
                        <Template>
                            <asp:LinkButton runat="server" ID="lnkGroupTierCancel" OnClick="lnkGroupTierCancel_Click"></asp:LinkButton>
                            <asp:UpdateProgress runat="server" ID="UpdateProgress2">
                                <ProgressTemplate>
                                    <img src="Images/ajax-loader-black.gif" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                            <iframe id="iFrame2" runat="server" scrolling="no" frameborder="0" style="height: 90%;
                                width: 100%; border: 0"></iframe>
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
                <AutoPostBackFlags SelectedIndexChanged="On" />
            </ig:WebTab>
        </div>
    </div>
</asp:Content>
