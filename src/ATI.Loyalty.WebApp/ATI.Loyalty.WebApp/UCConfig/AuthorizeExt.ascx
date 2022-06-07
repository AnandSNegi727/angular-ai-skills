<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AuthorizeExt.ascx.cs"
    Inherits="ATI.Loyalty.WebApp.UCConfig.AuthorizeExt" %>
<%--<asp:UpdatePanel ID="UpdatePanel2" runat="server">
    <ContentTemplate>--%>
<div class="modal-body">
    <div class="popup-content" id="AuthBox" runat="server">
        <asp:Panel ID="pnlPass" runat="server" CssClass="row form-group">
            <div class="col col-md">
                <asp:Label ID="Label1" Text="Password" runat="server"></asp:Label>
                <asp:TextBox ID="TxtAuthorisationPwd" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                <asp:Label ID="reqPass" Text="Required" runat="server" CssClass="error"></asp:Label>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlReason" runat="server" CssClass="row form-group">
            <div class="col col-md">
                <asp:Label ID="Label2" Text="Reason" runat="server"></asp:Label>
                <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control form-control-sm">
                </asp:DropDownList>
                <asp:Label ID="reqReason" Text="Required" runat="server" CssClass="error"></asp:Label>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlComment" runat="server" CssClass="row form-group">
            <div class="col col-md">
                <asp:Label ID="Label4" Text="Comment" runat="server"></asp:Label>
                <asp:TextBox ID="TxtAuthComment" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine"
                    Height="113px"></asp:TextBox>
                <asp:Label ID="reqComment" Text="Required" runat="server" CssClass="error"></asp:Label>
            </div>
        </asp:Panel>

    </div>
    <div class="row">
        <div class="col col-md text-center">
            <asp:Label runat="server" ID="lblMessage"></asp:Label>
            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </div>
</div>
<div class="modal-footer text-right">
    <div class="popup-content" id="MsgBox" runat="server" visible="false">
        <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="btn btn-sm btn-secondary" OnClick="btnClose_OnClick" />
        <asp:Button ID="btnOk" runat="server" Text="Ok" CssClass="btn btn-sm btn-info" OnClick="btnClose_OnClick" Visible="false" />
    </div>
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_OnClick" />
    <asp:Button ID="btnSubmit" Text="Submit" runat="server" CssClass="btn btn-sm btn-info" OnClick="btnSubmit_OnClick" />
</div>

<%--    </ContentTemplate>
</asp:UpdatePanel>--%>
