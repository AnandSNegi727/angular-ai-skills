<%--<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageAchieverList.aspx.cs" Inherits="DoormanTest.ManageAchieverList" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

<div class="WFull HFull">
     <asp:ImageButton style="float:left; padding-top:0px; margin-left:0px; " 
            ID="btnActive" runat="server" 
            ImageUrl="~/Images/buttonActive.png" onclick="btnActive_Click" />
     <asp:ImageButton style="float:left; padding-top:0px; margin-left:-40px;  " 
            ID="btnPendingApproval" runat="server" 
            ImageUrl="~/Images/buttonAwaitingApproval.png" 
        onclick="btnPendingApproval_Click" />
     <asp:ImageButton style="float:left; padding-top:0px; margin-left:-40px;  " 
            ID="btnInDevelopment" runat="server" 
            ImageUrl="~/Images/buttonInDevelopment.png" 
        onclick="btnInDevelopment_Click" />
     <asp:ImageButton style="float:left; padding-top:0px; margin-left:-48px;  " 
            ID="btnInactive" runat="server" 
            ImageUrl="~/Images/buttonInactive.png" onclick="btnInactive_Click" />
    <div class="NewLine"></div>
    <div class="SubHeader RevColor H26">
    <div class="GoLeft" style="width:220px;">
    <span>Manage Achievers</span>
    </div>

     <asp:ImageButton ID="btnAddAchiever" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" onclick="btnAddAchiever_Click" 
        />
</div>

    <div class>
        <ig:WebDataGrid ID="wdgList" runat="server" Height="350px" Width="100%" 
            AutoGenerateColumns="False" DataSourceID="odsAchievers" 
            oninitializerow="wdgList_InitializeRow">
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
                        <asp:ImageButton ID="btnAchieverEdit" runat="server" ImageUrl="~/Images/buttonEdit.png" OnClick="btnAchieverEdit_Click" Visible="<%# NotActive() %>" />
                        <asp:ImageButton ID="btnAchieverDelete" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png" OnClick="btnAchieverDelete_Click" Visible="<%# NotInactive() %>" />
                    </ItemTemplate>
                    <Header Text="Command" />
                </ig:TemplateDataField>
            </Columns>
            <Behaviors>
                <ig:Filtering>
                </ig:Filtering>
                <ig:Paging>
                </ig:Paging>
            </Behaviors>
        </ig:WebDataGrid>

    </div>
</div>
<asp:HiddenField ID="hidStatus" runat="server" />

        <asp:ObjectDataSource ID="odsAchievers" runat="server" 
            SelectMethod="ListAchievers" TypeName="ATI.Loyalty.Rewards.DAL.AchieverDAL">
            <SelectParameters>
                <asp:SessionParameter DefaultValue="4" Name="status" 
                    SessionField="AchieverStatus" Type="Int64" />
            </SelectParameters>
        </asp:ObjectDataSource>

</asp:Content>--%>
