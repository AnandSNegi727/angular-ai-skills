<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WebGrid.aspx.cs" Inherits="DoormanTest.WebGrid" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.GridControls" tagprefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <ig:WebDataGrid ID="WebDataGrid1" runat="server" Height="450px" Width="650px" 
        StyleSetName="Default" >
        <Behaviors>
            <ig:Filtering>
            </ig:Filtering>
            <ig:RowSelectors>
            </ig:RowSelectors>
            <ig:Selection CellClickAction="Row" CellSelectType="None" 
                RowSelectType="Single">
            </ig:Selection>
        </Behaviors>
    </ig:WebDataGrid>
</asp:Content>
