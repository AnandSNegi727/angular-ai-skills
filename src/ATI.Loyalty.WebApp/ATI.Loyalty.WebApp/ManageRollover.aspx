<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageRollover.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageRollover" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<asp:Panel ID="pnlTier" runat="server" CssClass="WFull WFull2">
<asp:Panel ID="pnlTierList" runat="server" CssClass="GoLeft W200 ">
<div class="SubHeader RevColor H26">
    <span class="GoLeft"><%=ATI.Loyalty.WebApp.Global.TierDisplayName %></span>
</div>
<div class="RevColor" style="padding:5px;">
<asp:TextBox ID="txtFilter" runat="server" CssClass="W200" style="width:160px;"></asp:TextBox>
    <asp:ImageButton ID="btnApplyFilter" runat="server" 
        AlternateText="Apply Filter"  ToolTip="Apply Filter" 
        onclick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png" 
        style="margin-left:5px;" />
</div>
<asp:ListBox ID="lstTier" runat="server" CssClass="W200" AutoPostBack="True" style="height:250px; border-top: none;" 
        onselectedindexchanged="lstTier_SelectedIndexChanged"></asp:ListBox>
</asp:Panel>
<asp:Panel ID="pnlTierDetail" runat="server" CssClass="GoLeft W500 W5002">
<div class="SubHeader RevColor H26">
    <span class="GoLeft"><%=ATI.Loyalty.WebApp.Global.TierDisplayName %> Rollover Detail</span>
</div>
<asp:Panel ID="pnlInnerProperty" runat="server" CssClass="M2 P10">
<div class="GoLeft" style="width:320px;">
<asp:Label ID="lblTierName" runat="server" Text="Tier" CssClass="GoLeft" style="width:300px;"></asp:Label>
<asp:TextBox ID="txtTierName" runat="server" CssClass="GoLeft" style="width:300px;" 
        Enabled="False"></asp:TextBox>
<asp:Label ID="lblThreshold" runat="server" Text="Tier Point Threshold" CssClass="GoLeft" style="width:300px;"></asp:Label>
<asp:TextBox ID="txtThreshold" runat="server" CssClass="GoLeft" style="width:300px;"></asp:TextBox>
<asp:Label ID="lblSortOrder" runat="server" Text="Rollover Tier Point Cap" CssClass="GoLeft" style="width:300px;"></asp:Label>
<asp:TextBox ID="txtRolloverCap" runat="server" CssClass="GoLeft" style="width:300px;"></asp:TextBox>
</div>
<div class="NewLine H10"></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft" 
        style="padding-left:80px; margin-top:10px; color:Red;" Text="Error Message" 
        Width="229px"></asp:Label>
</asp:Panel>
</asp:Panel>
</asp:Panel>

<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull2">
<div>
    <asp:Button ID="btnCancel" runat="server" Text="Cancel"  
        CssClass="GoRight btn small"
        onclick="btnCancel_Click" />
    <asp:Button ID="btnSave" runat="server" Text="Save" 
        CssClass="GoRight btn small" onclick="btnSave_Click" />

</div>
</asp:Panel>

<asp:HiddenField ID="hidTierID" runat="server" />
<asp:HiddenField ID="hidRolloverID" runat="server" />
</asp:Content>
