<%@ Page Title="Outbound Transaction Types" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageOutboundTransactionDetail.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageOutboundTransactionDetail" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("OUTBOUND_TRANS")%> </h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">                       
                        <div class="col col-md">
                            <div class="btn-sm btn-block btn-info text-center">
                               <%=Localize("SET_OUTBOUND_TO_LIVE") %> 
                            </div>
                            </div>
                    </div>
                    <div class="row">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlOutboundTransactionList" runat="server" DefaultButton="btnApplyFilter">
                                
                                <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm" OnSelectedIndexChanged="DdlStatus_SelectedIndexChanged">
                                    <asp:ListItem Text="All" Value="<%$Resources:Global, ALL%>" />
                                    <asp:ListItem Text="Active" Value="<%$Resources:Global, Active%>" />
                                    <asp:ListItem Text="Inactive" Value="<%$Resources:Global, Inactive%>" />
                                </asp:DropDownList>
                                <asp:TextBox ID="txtFilter" runat="server" CssClass="form-control form-control-sm mt-1" placeholder="<%$Resources:Global, Search%>"></asp:TextBox>
                                <asp:ImageButton ID="btnApplyFilter" runat="server"
                                    AlternateText="<%$Resources:Global, ApplyFilter%>" ToolTip="<%$Resources:Global, ApplyFilter%>"
                                    OnClick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png"
                                    Style="margin-left: 5px; display: none;" />

                                <asp:ListBox ID="lstOutboundTransactions" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True" Style="height: 250px;" OnSelectedIndexChanged="lstOutboundTransactions_SelectedIndexChanged"></asp:ListBox>

                            </asp:Panel>
                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <%=Localize("OUTBOUND_TRANS_DETAIL") %>
                                </div>
                                <div class="card-body">
                                    <asp:Panel ID="pnlOutboundTransactionDetail" runat="server">
                                        <asp:Panel ID="pnlInbound" runat="server">
                                        </asp:Panel>
                                        <asp:Panel ID="pnlOutbound" runat="server" CssClass="row form-group">
                                            <div class="col col-md">
                                                <asp:Label ID="lblOutboundTransaction" runat="server" Text="<%$Resources: OUTBOUND_TRANS%>" CssClass="GoLeft"></asp:Label>
                                                <asp:TextBox ID="txtOutboundTransaction" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col col-md">
                                                <asp:Label ID="lblTimeToLive" runat="server" Text="<%$Resources: TIME_TO_LIVE_IN_MS%>"></asp:Label>
                                                <asp:TextBox ID="txtTimeToLive" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </asp:Panel>
                                    </asp:Panel>
                                    <div class="row">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblMessage" runat="server" CssClass="error" Text=""></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <asp:Panel ID="pnlCommand" runat="server" CssClass="card-footer text-right">

                    <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel%>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                    <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save%>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />

                </asp:Panel>

            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidOutboundTransactionID" runat="server" />
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
