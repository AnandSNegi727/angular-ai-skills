<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="webDataGrid.aspx.cs" Inherits="DoormanTest.webDataGrid" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<asp:ScriptManager ID="ScriptManager1" runat="server" />
    <ig:WebDataGrid ID="wdgBrowserList" runat="server" Height="350px" Width="600px" 
        AutoGenerateColumns="False" DataSourceID="odsList">
        <Columns>
            <ig:BoundDataField DataFieldName="EventName" Key="EventName">
                <Header Text="EventName" />
            </ig:BoundDataField>
            <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                <Header Text="UniversalPlayerID" />
            </ig:BoundDataField>
            <ig:BoundDataField DataFieldName="CriteriaName" Key="CriteriaName">
                <Header Text="CriteriaName" />
            </ig:BoundDataField>
            <ig:BoundDataField DataFieldName="CriteriaValue" Key="CriteriaValue">
                <Header Text="CriteriaValue" />
            </ig:BoundDataField>
            <ig:BoundDataField DataFieldName="RunID" Key="RunID">
                <Header Text="RunID" />
            </ig:BoundDataField>
            <ig:BoundCheckBoxField DataFieldName="BlackListed" Key="BlackListed">
                <Header Text="BlackListed" />
            </ig:BoundCheckBoxField>
        </Columns>
        <Behaviors>
            <ig:Paging PageSize="10" QuickPages="3">
            </ig:Paging>
            <ig:Filtering>
            </ig:Filtering>
        </Behaviors>
    </ig:WebDataGrid>
    <asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Button" />
    <asp:ObjectDataSource ID="odsList" runat="server" 
        SelectMethod="GetInvitedPlayers" TypeName="ATI.Loyalty.Rewards.DAL.AchieverDAL" 
        EnablePaging="True" MaximumRowsParameterName="maxRows" 
        SelectCountMethod="GetInvitedPlayersCount" 
        StartRowIndexParameterName="startRows">
        <SelectParameters>
            <asp:SessionParameter DefaultValue="10" Name="EventID" SessionField="EventID" Type="Int64" />
            <asp:SessionParameter DefaultValue="false" Name="Blacklist" 
                SessionField="BlackList" Type="Boolean" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
