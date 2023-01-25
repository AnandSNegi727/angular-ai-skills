<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucExchangeDefinition.ascx.cs" Inherits="DoormanTest.ucExchangeDefinition" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.LayoutControls" tagprefix="ig" %>
<link href="../CSS/doorman.css" rel="stylesheet" type="text/css" />
<asp:Panel ID="pnlObject" runat="server" CssClass="WFull">
<asp:Panel ID="pnlObjectList" runat="server" CssClass="GoLeft W200 ">
<div class="SubHeader RevColor H26">
    <span>Exchange Definitions</span>
    <asp:ImageButton ID="btnAddObject" runat="server" AlternateText="Add" 
        CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" 
        onclick="btnAddObject_Click" />
</div>
<asp:ListBox ID="lstObject" runat="server" CssClass="W200" AutoPostBack="True" style="height:250px; border-top: none;" 
        onselectedindexchanged="lstObject_SelectedIndexChanged"></asp:ListBox>
</asp:Panel>
<asp:Panel ID="pnlObjectDetail" runat="server" CssClass="GoLeft W500">
<div class="SubHeader RevColor H26">
    <span>Exchange Definition</span>
</div>

    <div class="W400 GoLeft">
        <asp:Label ID="Label30" Text="Tier" runat="server" CssClass="GoLeft TextRight W150" ></asp:Label>
        <asp:DropDownList ID="ddlTier" runat="server" CssClass="H24 WEXFieldMiddle"></asp:DropDownList>
        <div class="NewLine H5"></div>
        <asp:Label ID="Label2" Text="Maximum Monthly Exchange" runat="server" CssClass="GoLeft TextRight W150" ></asp:Label>
        <asp:TextBox ID="txtMaxPeriodExchange" runat="server" CssClass="WEXFieldMiddle H24"></asp:TextBox>
        
    </div>
<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
<div>
    <div class="NewLine"></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft H22" style="padding-left:20px;"></asp:Label>
    <div class="NewLine"></div>
    <asp:ImageButton ID="btnCancel" runat="server" AlternateText="Cancel" style="padding-right:10px;" 
        CssClass="GoRight" ImageUrl="~/Images/buttonCancel.png" 
        onclick="btnCancel_Click" />
    <asp:ImageButton ID="btnSave" runat="server" AlternateText="Save"  style="padding-right:10px;" 
        CssClass="GoRight" onclick="btnSave_Click" 
        ImageUrl="~/Images/buttonSave.png" />
    <asp:ImageButton ID="btnDelete" runat="server" AlternateText="Save"  style="padding-right:10px;" 
        CssClass="GoRight" onclick="btnDelete_Click" 
        ImageUrl="~/Images/buttonDelete.png" />
</div>
</asp:Panel>
</asp:Panel>
</asp:Panel>
<asp:HiddenField ID="hidID" runat="server" />
<asp:HiddenField ID="hidIcon" runat="server" />

