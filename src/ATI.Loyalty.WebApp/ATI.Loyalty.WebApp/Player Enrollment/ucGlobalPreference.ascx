<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucGlobalPreference.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucGlobalPreference" %>

<style type="text/css">
    .tableLabel {
        border-color: #dcdcdc;
        border-width: 1px 1px 0 0;
        border-style: solid;
        border-collapse: collapse;
        margin: 0;
    }

    .tableControl {
        border-color: #dcdcdc;
        border-width: 1px 1px 0 0;
        border-style: solid;
        border-collapse: collapse;
        margin: 0;
        text-align: center;
    }
</style>

<div>
    <div>
        <asp:Panel ID="pnlGlobalContactPre" runat="server">
            <asp:CheckBox runat="server" ID="chckDoNotContact" Text="Do Not Contact" />
            <table cellpadding="3" cellspacing="0" width="100%" style="border-color: #dcdcdc; border-width: 0 0 0px 0px; border-style: solid; border-collapse: collapse;">
                <thead>
                    <tr>
                        <td class="SubHeader RevColor" style="width: 25%">Preferred Contact Type
                        </td>
                        <td class="SubHeader RevColor" style="width: 10%; text-align: center">Preferred
                        </td>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td class="tableLabel">
                            <asp:Label ID="lblAddress" runat="server" Text="Address" CssClass="mrgn-lft5px" />
                        </td>
                        <td class="tableControl">
                            <asp:RadioButton ID="rbAddress" runat="server" GroupName="rbPreferred" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tableLabel">
                            <asp:Label ID="lblEmail" runat="server" Text="Email Address" CssClass="mrgn-lft5px" />
                        </td>
                        <td class="tableControl">
                            <asp:RadioButton ID="rbEmail" runat="server" GroupName="rbPreferred" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tableLabel">
                            <asp:Label ID="lblTelephone" runat="server" Text="Telephone" CssClass="mrgn-lft5px" />
                        </td>
                        <td class="tableControl">
                            <asp:RadioButton ID="rbTelephone" runat="server" GroupName="rbPreferred" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tableLabel">
                            <asp:Label ID="lblSocial" runat="server" Text="Social Network" CssClass="mrgn-lft5px" />
                        </td>
                        <td class="tableControl">
                            <asp:RadioButton ID="rbSocial" runat="server" GroupName="rbPreferred" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tableLabel">
                            <asp:Label ID="lblSMS" runat="server" Text="SMS" CssClass="mrgn-lft5px" />
                        </td>
                        <td class="tableControl">
                            <asp:RadioButton ID="rbSMS" runat="server" GroupName="rbPreferred" />
                        </td>
                    </tr>
                </tbody>
            </table>
        </asp:Panel>
    </div>
</div>
