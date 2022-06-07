<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_PromoTransaction.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_PromoTransaction" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<script>
    $(document).ready(function () {
        $('.numeric').keydown(function (event) {
            if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                || event.keyCode == 27 || event.keyCode == 13
                || (event.keyCode == 65 && event.ctrlKey === true)
                || (event.keyCode >= 35 && event.keyCode <= 39)) {
                return;
            }
            else {
                if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                    event.preventDefault();
                }
            }
        });
        $(".numeric").bind("paste", function (e) {
            return false;
        });
        $(".numeric").bind("drop", function (e) {
            return false;
        });

        $('#<%=chkNoExpiration.ClientID %>').change(function () {
            if ($(this).is(':checked')) {
                $('#<%=txtGamingDay.ClientID %>').prop("disabled", true);
                document.getElementById('<%=hdnExpirationDay.ClientID %>').value = document.getElementById('<%=txtGamingDay.ClientID %>').value;
                document.getElementById('<%=txtGamingDay.ClientID %>').value = '';
            }
            else {
                $('#<%=txtGamingDay.ClientID %>').prop("disabled", false);
                document.getElementById('<%=txtGamingDay.ClientID %>').value = document.getElementById('<%=hdnExpirationDay.ClientID %>').value;
            }
        });
    });
</script>

<asp:Panel ID="pnlAddTransactions" runat="server">
    <asp:Panel ID="pnlRelative" runat="server" class="row form-group pt-2" Visible="true">
        <asp:HiddenField ID="hdnTransactionTypeId" runat="server" />
        <div class="col-3 col-md-3">
            <asp:Label ID="lblExpires" Text="Expires" runat="server"></asp:Label>
        </div>
        <div class="col col-md">
            <asp:TextBox ID="txtGamingDay" CssClass="form-control form-control-sm mr-1 numeric" runat="server" Style="width: 40px;"></asp:TextBox>
            <asp:Label ID="lblGamingDay" Text="Gaming Day(s)" runat="server"></asp:Label>
        </div>

        <div class="col col-md form-check">
            <asp:CheckBox ID="chkNoExpiration" CssClass="chkExpiration" runat="server" Text="No Expiration" />
        </div>
        <asp:HiddenField ID="hdnExpirationRuleID" runat="server" />
        <asp:HiddenField ID="hdnExpirationDay" runat="server" />
    </asp:Panel>
</asp:Panel>
