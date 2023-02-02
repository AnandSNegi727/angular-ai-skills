<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageFreeSlotPlayExpiration.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageFreeSlotPlayExpiration" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<asp:Panel ID="pnlFreeSlotPlayExpiration" runat="server" CssClass="GoLeft WFull">
<div class="SubHeader RevColor H26">
    <span class="GoLeft">Manage Free Slot Play Expiration Period</span>
</div>
<asp:Panel ID="pnlInnerProperty" runat="server" CssClass="P4 M2">
<b>Global Expiration Period</b><br /><br />
Expiration Method<br />
<div class="GoLeft" style="width:200px;">
    
    <asp:DropDownList ID="ddlExpirationMethod" runat="server" AutoPostBack="True" CssClass="H24" style="width:180px" OnSelectedIndexChanged="ddlExpirationMethod_SelectedIndexChanged"></asp:DropDownList>
</div>
<asp:Panel ID="pnlRelative" runat="server" class="GoLeft" style="width:460px;" Visible="true">
    <asp:Label ID="lblRelativeFrom" Text="Expires" runat="server" CssClass="GoLeft TextLeft"></asp:Label>
    <asp:TextBox ID="txtRelativeTime" runat="server" style="width:30px;margin:0px 5px"></asp:TextBox>
    <asp:DropDownList ID="ddlRelativeTimePeriod" runat="server" CssClass="H24" style="width:200px"></asp:DropDownList>
    <asp:Label runat="server" Text="after Redemption"></asp:Label>
</asp:Panel>
<asp:Panel ID="pnlFixedExpiration" runat="server" class="GoLeft" style="width:460px;" Visible="true">
    <asp:Label ID="lblFixedFrom" Text="Expires" runat="server" CssClass="NewLine GoLeft TextLeft" style="width:60px;"></asp:Label>
    <asp:TextBox ID="txtFixedDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
    <asp:Label ID="lblFixedAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:60px;"></asp:Label>
   <asp:TextBox ID="txtFixedTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlFixedRange" runat="server" class="GoLeft" style="width:460px;" Visible="true">
   <asp:Label ID="lblRangeFrom" Text="Valid From" runat="server" CssClass="NewLine GoLeft TextRight" style="width:60px;"></asp:Label>
   <asp:TextBox ID="txtRangeFromDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
   <asp:Label ID="lblRangeFromAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:60px;"></asp:Label>
   <asp:TextBox ID="txtRangeFromTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>

   <div class="NewLine H5"></div>
   <asp:Label ID="lblRangeTo" Text="To" runat="server" CssClass="NewLine GoLeft TextRight" style="width:60px;"></asp:Label>
   <asp:TextBox ID="txtRangeToDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
   <asp:Label ID="lblRangeToAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:60px;"></asp:Label>
   <asp:TextBox ID="txtRangeToTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
</asp:Panel>

<div class="NewLine H10"></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft" 
        style="padding-left:80px; margin-top:10px; color:Red;" Text="Error Message" 
        Width="229px"></asp:Label>
</asp:Panel>
</asp:Panel>

<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull">
<div>
    <asp:Button ID="btnCancel" runat="server" Text="Cancel"  
        CssClass="GoRight btn small"
        onclick="btnCancel_Click" />
    <asp:Button ID="btnSave" runat="server" Text="Save" 
        CssClass="GoRight btn small" onclick="btnSave_Click" 
         />

</div>
</asp:Panel>

<asp:HiddenField ID="hidTierID" runat="server" />
</asp:Content>
