<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TierExpirationRule.aspx.cs"
    MasterPageFile="~/ATI.Loyalty.WebApp.Master" Inherits="ATI.Loyalty.WebApp.TierExpirationRule" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .tdOne
        {
            font-weight: bold;
            text-align: right;
        }
        .inputBox
        {
            font: 12px arial, helvetica, sans-serif;
            color: #666;
            padding: 3px;
            border: 1px solid #d5d5d5;
            resize: none;
            background: url(../images/input-bg.jpg) top left repeat-x #fafafa;
            width: 260px;
        }
        .ddlinputbox
        {
            width: 268px;
            height: 25px;
        }
    </style>
    <script language="javascript">
        function ValidateRules() {
            var Msg = '';
            var atLeast = 7
            var txtExpirationRule = document.getElementById("ctl00_ContentPlaceHolder1_webTabTierExpirationRules_tmpl0_txtExpirationRule");

            if (txtExpirationRule.value == '')
                Msg = "Expiration Rule Name not found";

            if (Msg != '') {
                PumaMessage(Msg, "Define Rule");
                return false;
            }
            else {
                return true;
            }
        }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<div class="container">--%>
            <div class="SubHeader RevColor H26 clear">
                <span>Expiration Rules</span>
            </div>
            <table cellpadding="0" cellspacing="0" border="0" width="100%" style="
                background-color: #ffffff;">
                <tr>
                    <td style="width: 20%;" height="535px" valign="top">
                        <table cellpadding="0" cellspacing="0" border="0" width="100%">
                            <tr>
                                <td>
                                    <asp:ListBox ID="lstExpirationRules" runat="server" Width="100%" Height="470px" AutoPostBack="true"
                                        OnSelectedIndexChanged="lstExpirationRules_SelectedIndexChanged"></asp:ListBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td style="width: 1%">
                        &nbsp;
                    </td>
                    <td valign="top">
                    <div class="selectHATier">
                        <ig:WebTab ID="webTabTierExpirationRules" runat="server" Height="530px" Width="100%"
                            AutoPostBackFlags-SelectedIndexChanged="On" EnableOverlappingTabs="false" OnSelectedIndexChanged="webTabTierExpirationRules_SelectedIndexChanged"
                            StyleSetName="Office2007Silver">
                            <Tabs>
                                <ig:ContentTabItem runat="server" Text="<%$ DisplayName:<br/>Select [TierName]<br/>Expiration Rule%>">
                                    <Template>
                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                            <tr>
                                                <td colspan="3">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                                <td>
                                                    Expiration Rule Name
                                                    <asp:TextBox ID="txtExpirationRule" runat="server" CssClass="inputBox" Enabled="false"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    &nbsp;
                                                </td>
                                                <td style="text-align: left;">
                                                  <%--  <asp:ImageButton ID="btnEdit" Visible = "false" runat="server" AlternateText="Edit" ImageUrl="~/Images/edit-btn.png"
                                                        OnClick="btnEdit_Click" />&nbsp;&nbsp;&nbsp;--%>
                                                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn small"
                                                        OnClick="btnAdd_Click" />&nbsp;&nbsp;&nbsp;
                                                    <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn small"
                                                        OnClick="btnNext_Click" OnClientClick = "return ValidateRules();" />
                                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn small"
                                                        OnClick="btnCancel_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </Template>
                                </ig:ContentTabItem>
                                
                                <ig:ContentTabItem runat="server" Text="<%$ DisplayName:<br/>Define [TierName]<br/> Expiration Rule%>">
                                    <Template>
                                        <asp:LinkButton runat="server" ID="lnkTab2" OnClick="lnkTab2_Click"></asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="lnkTierExpiration" OnClick="lnkTierExpiration_Click"></asp:LinkButton>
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
              
                                <ig:ContentTabItem runat="server" Text="<br/>Validate and Save<br/>Expiration Rule">
                                    <Template>
                                        <asp:LinkButton runat="server" ID="lnkTab3" OnClick="lnkTab2_Click "></asp:LinkButton>
                                        <asp:UpdateProgress runat="server" ID="UpdateProgress1">
                                            <ProgressTemplate>
                                                <img src="Images/ajax-loader-black.gif" />
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                        <iframe id="iFrame1" runat="server" scrolling="no" frameborder="0" style="height: 90%;
                                            width: 100%; border: 0;"></iframe>
                                    </Template>
                                </ig:ContentTabItem>
                            </Tabs>
                            <AutoPostBackFlags SelectedIndexChanged="On" />
                        </ig:WebTab>
                        </div>
                    </td>
                </tr>
            </table>
    <%--</div>--%>
</asp:Content>
