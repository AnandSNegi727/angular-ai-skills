<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPatronAccount.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPatronAccount" %>

<asp:Panel ID="pnlPatronAccount" runat="server">
    <asp:HiddenField ID="hndPlayerId" runat="server" />
    <asp:HiddenField ID="hndUniversalPlayerID" runat="server" />

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card-body">
                <div class="row form-group">
                    <div class="col-6 col-md-6">
                        <span><b><%=Globalize("Account") %></b></span>
                        <asp:Label ID="lblPatronAccount" CssClass="form-control form-control-sm" runat="server"></asp:Label>
                    </div>
                    <div class="col-6 col-md-6">
                        <span><b><%=Globalize("TierLevel") %></b></span>
                        <asp:Label ID="lblTier" CssClass="form-control form-control-sm" runat="server"></asp:Label>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col-6 col-md-6">
                        <b><%=Globalize("PlayerIdentity") %></b>
                    </div>
                    <div class="col-6 col-md-6">
                        <b><%=Globalize("Telephone") %></b>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("Name") %></span>
                        <asp:TextBox ID="lblName" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("DOB") %></span>
                        <asp:TextBox ID="lbldob" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                   
                </div>

                <div class="row form-group">
                     <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("Gender") %></span>
                        <asp:TextBox ID="lblGender" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("AccountStatus") %></span>
                        <asp:TextBox ID="lblAccountStatus" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("Email") %></span>
                        <asp:TextBox ID="lblEmailType" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("Telephone") %></span>
                        <asp:TextBox ID="lblTelephone" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("Identification") %></span>
                        <asp:TextBox ID="lblIdentification" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("SocialNetwork") %></span>
                        <asp:TextBox ID="lblSocialNetwork" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("Address") %></span>
                        <asp:TextBox ID="lblAddress" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-6 col-md-6">
                        <span class="text-bold"><%=Globalize("SMS") %></span>
                        <asp:TextBox ID="lblSms" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                </div>
            </div>

            <div class="card-footer text-right">
                <asp:Button runat="server" ID="btnOK" Text="<%$Resources:Global, Ok %>" CssClass="btn btn-sm btn-info" OnClick="btnOK_Click" />
                <asp:Button runat="server" ID="bntCancelOpen" Text="<%$Resources:Global, CancelAndOpen %>" CssClass="btn btn-sm btn-secondary" OnClick="bntCancelOpen_Click" />
            </div>
        </div>
    </div>
</asp:Panel>
