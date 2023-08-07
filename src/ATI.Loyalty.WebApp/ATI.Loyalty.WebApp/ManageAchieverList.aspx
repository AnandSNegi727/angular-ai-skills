<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageAchieverList.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageAchieverList" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="height: 6px;" class="NewLine">
    </div>
    <asp:Button  ID="btnActive" runat="server"
        CssClass="btn large" Text="Active" OnClick="btnActive_Click" />
    <asp:Button  ID="btnPendingApproval"
        runat="server" CssClass="btn large" Text="Awaiting Approval" OnClick="btnPendingApproval_Click" />
    <asp:Button  ID="btnInDevelopment"
        runat="server" CssClass="btn large" Text="In Development" OnClick="btnInDevelopment_Click" />
    <asp:Button ID="btnInactive"
        runat="server" CssClass="btn large" Text="Inactive" OnClick="btnInactive_Click" />
    <div style="height: 6px;" class="NewLine">
    </div>
    <div class="SubHeader RevColor H26">
        <div class="GoLeft" style="width: 220px;">
            <span class="GoLeft">Manage Achievers</span>
        </div>
        <asp:ImageButton ID="btnAddAchiever" runat="server" Style="float: right;" ImageUrl="~/Images/AddEvent.png"
            Height="20px" Width="20px" OnClick="btnAddAchiever_Click" />
    </div>
    <div>
        <ig:WebDataGrid ID="wdgList" runat="server" Height="410px" Style="width: 99.8%;"
            AutoGenerateColumns="False">
            <Columns>
                <ig:BoundDataField DataFieldName="ID" Key="RuleID">
                    <Header Text="ID" />
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="Name" Key="Name">
                    <Header Text="Name" />
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="Active" Key="Active">
                    <Header Text="Active" />
                </ig:BoundDataField>
                <ig:TemplateDataField Key="TemplateField_0" Width="60">
                    <ItemTemplate>
                        <asp:ImageButton ID="btnAchieverEdit" runat="server" ImageUrl="<%# EditIcon() %>"
                            OnClick="btnAchieverEdit_Click" Visible="true" />
                        <asp:ImageButton ID="btnAchieverDelete" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png"
                            OnClick="btnAchieverDelete_Click" Visible="<%# NotInactive() %>" />
                    </ItemTemplate>
                    <Header Text="Command" />
                </ig:TemplateDataField>
            </Columns>
            <Behaviors>
                <ig:Filtering>
                </ig:Filtering>
            </Behaviors>
        </ig:WebDataGrid>
        &nbsp;
    </div>
    <asp:HiddenField ID="hidStatus" runat="server" />
</asp:Content>
