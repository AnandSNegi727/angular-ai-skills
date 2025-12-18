<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucOverride.ascx.cs" Inherits="ATI.Loyalty.WebApp.ucOverride" %>

<div id="divFunctnAuthorizeModalPopup" class="col-12 col-sm-12" style="z-index: 9999 !important">
    <div class="card-body">
        <div class="row">
            <div class="col col-md text-center">
                <asp:Label ID="lblError" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
            </div>
        </div>
        <div class="row p-1 justify-content-center">
            <div class="col-1 align-self-center">
                <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                    <span class="sr-only">Loading...</span>
                </div>
            </div>
        </div>
        <div class="row form-group">
            <asp:Panel ID="pnlLoginName" runat="server" CssClass="col-6 col-md-6 text-left" ClientIDMode="Static">
                <asp:Label ID="lblUserId" Text="UserID:" runat="server"></asp:Label>
                <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                <asp:Label ID="reqUsername" Text="Required" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
            </asp:Panel>
            <asp:Panel ID="pnlPass" runat="server" CssClass="col-6 col-md-6 text-left" ClientIDMode="Static">
                <asp:Label ID="Label1" Text="Password:" runat="server"></asp:Label>
                <asp:TextBox ID="TxtAuthorisationPwd" runat="server" TextMode="Password" CssClass="form-control form-control-sm" />
                <asp:Label ID="reqPass" Text="Required" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
            </asp:Panel>
        </div>
        <div class="row form-group">
            <asp:Panel ID="pnlReason" runat="server" CssClass="col-6 col-md-6 text-left" ClientIDMode="Static">
                <asp:Label ID="Label2" Text="Reason:" runat="server"></asp:Label>
                <asp:DropDownList ID="ddlReason" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm"></asp:DropDownList>
                <asp:Label ID="reqReason" Text="Required" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
            </asp:Panel>
            <asp:Panel ID="pnlComment" runat="server" CssClass="col-6 col-md-6 text-left" ClientIDMode="Static">
                <asp:Label ID="Label4" Text="Comment:" runat="server"></asp:Label>
                <asp:TextBox ID="TxtAuthComment" runat="server" TextMode="MultiLine" Rows="1" CssClass="form-control form-control-sm"></asp:TextBox>
                <asp:Label ID="reqComment" Text="Required" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
            </asp:Panel>
        </div>
        <div class="row form-group">
            <asp:Panel ID="pnlPlayerPIN" runat="server" class="col-6 col-md-6 text-left" Visible="false" ClientIDMode="Static">
                <asp:Label ID="Label8" Text="Player PIN" runat="server"></asp:Label>
                <asp:TextBox ID="txtPlayerPIN" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                <asp:Label ID="reqPlayerPIN" Text="Required" CssClass="error" runat="server"></asp:Label>
            </asp:Panel>
        </div>
    </div>

    <div class="card-footer text-right">
        <asp:Button ID="btnpopupCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnPopupCancel_Click" />
        <asp:Button ID="btnPopupSubmit" runat="server" OnClientClick="ShowProgress();" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnPopupSubmit_Click" />
    </div>
</div>
<script type="text/javascript">
    function ShowProgress() {
        // Show loader
        var spinner = document.getElementById("page-spinner");
        if (spinner) spinner.style.display = "block";

        // Disable buttons **after a tiny delay** to allow postback to start
        setTimeout(function () {
            var btnSubmit = document.getElementById("<%= btnPopupSubmit.ClientID %>");
        var btnCancel = document.getElementById("<%= btnpopupCancel.ClientID %>");
        if (btnSubmit) btnSubmit.disabled = true;
        if (btnCancel) btnCancel.disabled = true;
    }, 10); // 10ms is enough

        return true; // allow postback
    }

</script>

