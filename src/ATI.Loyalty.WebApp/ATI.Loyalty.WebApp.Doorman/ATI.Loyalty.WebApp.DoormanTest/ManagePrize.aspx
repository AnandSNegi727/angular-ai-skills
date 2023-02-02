<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManagePrize.aspx.cs" Inherits="DoormanTest.ManagePrize" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<asp:Panel ID="pnlFilter" runat="server" CssClass="WFull">
<div class="SubHeader RevColor H26">
    <span>Manage Prize Inventory</span>
    <asp:ImageButton ID="btnApplyFilter" runat="server" 
        AlternateText="Apply Filter" CssClass="GoRight" 
        onclick="btnApplyFilter_Click" ImageUrl="~/Images/AddEvent.png" />
</div>
<asp:Panel ID="pnlInnerFilter" runat="server" CssClass="P4 M2">
<asp:Label ID="lblPrizeNameFilter" runat="server" Text="Prize Name" CssClass="GoLeft" style="width:250px;"></asp:Label>
<asp:Label ID="lblPrizeDescriptionFilter" runat="server" Text="Prize Description" CssClass="GoLeft" style="width:250px; margin-left:16px"></asp:Label>
<asp:Label ID="lblPrizeTypeFilter" runat="server" Text="Prize Type" CssClass="GoLeft" style="width:150px; margin-left:18px"></asp:Label>
<asp:TextBox ID="txtPrizeNameFilter" runat="server" CssClass="GoLeft" style="width:250px; "></asp:TextBox>
<asp:TextBox ID="txtPrizeDescriptionFilter" runat="server" CssClass="GoLeft" style="width:250px; margin-left:10px"></asp:TextBox>
<asp:DropDownList ID="ddlPrizeTypeFilter" runat="server" AutoPostBack="True" CssClass="GoLeft" style="width:150px; height:24px; margin-left:12px"></asp:DropDownList>
<asp:Label ID="lblPrizeDisclaimerFilter" runat="server" Text="Prize Disclaimer" CssClass="GoLeft" style="width:518px;"></asp:Label>
<asp:Label ID="lblPrizeCodeFilter" runat="server" Text="Prize Code" CssClass="GoLeft" style="width:150px; margin-left:16px;"></asp:Label>
<asp:TextBox ID="txtPrizeDisclaimerFilter" runat="server" CssClass="GoLeft" style="width:516px; "></asp:TextBox>
<asp:TextBox ID="txtPrizeCodeFilter" runat="server" CssClass="GoLeft" style="width:146px; margin-left:12px;"></asp:TextBox>
<div class="NewLine H10"></div>
</asp:Panel>
</asp:Panel>

<asp:Panel ID="pnlPrize" runat="server" CssClass="WFull">
<asp:Panel ID="pnlPrizeList" runat="server" CssClass="GoLeft W200 ">
<div class="SubHeader RevColor H26">
    <span>Prize Inventory List</span>
    <asp:ImageButton ID="btnAddPrize" runat="server" AlternateText="Add" 
        CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" 
        onclick="btnAddPrize_Click" />
</div>
<asp:ListBox ID="lstPrize" runat="server" CssClass="W200" AutoPostBack="True" style="height:250px; border-top: none;" 
        onselectedindexchanged="lstPrize_SelectedIndexChanged"></asp:ListBox>
</asp:Panel>
<asp:Panel ID="pnlPrizeDetail" runat="server" CssClass="GoLeft W500">
<div class="SubHeader RevColor H26">
    <span>Prize Inventory Detail</span>
    <asp:ImageButton ID="btnDeletePrize" runat="server" AlternateText="Delete" 
        CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" 
        onclick="btnDeletePrize_Click" />
</div>
<asp:Panel ID="pnlInnerPrize" runat="server" CssClass="P4 M2">
<asp:Label ID="lblPrizeName" runat="server" Text="Prize Name" CssClass="GoLeft" style="width:330px;"></asp:Label>
<asp:Label ID="lblPrizeType" runat="server" Text="Prize Type" CssClass="GoLeft" style="width:150px; margin-left:16px;"></asp:Label>
<asp:TextBox ID="txtPrizeName" runat="server" CssClass="GoLeft" style="width:330px;"></asp:TextBox>
<asp:DropDownList ID="ddlPrizeType" runat="server" AutoPostBack="True" CssClass="GoLeft" style="width:146px; margin-left:10px;"></asp:DropDownList>
<asp:Label ID="lblPrizeDescription" runat="server" Text="Prize Description" CssClass="GoLeft" style="width:330px;"></asp:Label>
<asp:Label ID="lblPrizeCode" runat="server" Text="Prize Code" CssClass="GoLeft" style="width:130px; margin-left:16px"></asp:Label>
<asp:TextBox ID="txtPrizeDescription" runat="server" CssClass="GoLeft" style="width:330px;"></asp:TextBox>
<asp:TextBox ID="txtPrizeCode" runat="server" CssClass="GoLeft" style="width:142px; margin-left:10px;"></asp:TextBox>
<asp:Label ID="lblPrizeDisclaimer" runat="server" Text="Prize Disclaimer" CssClass="GoLeft" style="width:450px;"></asp:Label>
<asp:TextBox ID="txtPrizeDisclaimer" runat="server" CssClass="GoLeft" style="width:490px;"></asp:TextBox>
<div class="NewLine H10"></div>
<asp:Panel ID="pnlPrizeQuantityANDValue" runat="server" CssClass="GoLeft" style="width:80px;">
<asp:Label ID="lblPrizeQuantity" runat="server" Text="Prize Quantity" CssClass="GoLeft"></asp:Label>
<asp:TextBox ID="txtPrizeQuantity" runat="server" CssClass="GoLeft" Width="50px"></asp:TextBox>
<asp:Label ID="lblPrizeValue" runat="server" Text="Prize Value" CssClass="GoLeft"></asp:Label>
<asp:TextBox ID="txtPrizeValue" runat="server" CssClass="GoLeft" Width="50px"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlExpiration" runat="server" CssClass="GoLeft P4 GreyColor" style=" width:410px; height:80px; border: 1px solid black;">
<asp:Label ID="lblExpiration" runat="server" Text="Expiration" CssClass="Newline"></asp:Label>
<div class="NewLine"></div>
<asp:Panel ID="pnlExpirationType" runat="server" CssClass="GoLeft W100">
<asp:DropDownList ID="ddlPrizeExpirationType" runat="server" AutoPostBack="True" 
        CssClass="W100" 
        onselectedindexchanged="ddlPrizeExpirationType_SelectedIndexChanged"></asp:DropDownList>
</asp:Panel>
<asp:Panel ID="pnlExpirationDetail" runat="server" CssClass="GoLeft W300">
<asp:Panel ID="pnlNone" runat="server" CssClass="panelExpiration P4">
</asp:Panel>
<asp:Panel ID="pnlRolling" runat="server" CssClass="panelExpiration P4">
    <asp:Label ID="lblRollingExpired" Text="Expires" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRollingValue" runat="server" CssClass="GoLeft" style="width:30px;"></asp:TextBox>
    <asp:DropDownList ID="ddlRollingPeriodType" runat="server" AutoPostBack="True" CssClass="GoLeft" style="width:50px;"></asp:DropDownList>
    <asp:DropDownList ID="ddlRollingStartType" runat="server" AutoPostBack="True" CssClass="GoLeft" style="width:120px;"></asp:DropDownList>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblRollingAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRollingEndTime" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlUntil" runat="server" CssClass="panelExpiration P4">
    <asp:Label ID="lblUntilFrom" Text="Valid From" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:DropDownList ID="ddlUntilFrom" runat="server" AutoPostBack="True" CssClass="GoLeft" style="width:120px;"></asp:DropDownList>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblUntilUntil" Text="Valid Until" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtUntilDate" runat="server" CssClass="GoLeft" style="width:70px;"></asp:TextBox>
    <asp:Label ID="lblUntilAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtUntilTime" runat="server" CssClass="GoLeft" style="width:70px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlFixed" runat="server" CssClass="panelExpiration P4">
    <asp:Label ID="lblFixedFrom" Text="Valid From" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtFixedFromDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
    <asp:Label ID="lblFixedFromAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtFixedFromTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblFixedTo" Text="Valid Until" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtFixedToDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
    <asp:Label ID="lblFixedToAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtFixedToTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlRelative" runat="server" CssClass="panelExpiration P4">
    <asp:Label ID="lblRelaiveFrom" Text="Valid From Day" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRelativeFromValue" runat="server" CssClass="GoLeft" style="width:20px;"></asp:TextBox>
    <asp:Label ID="lblRelativeFromOf" Text="of" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:DropDownList ID="ddlRelativeFromPeriod" runat="server" AutoPostBack="True" CssClass="GoLeft" style="width:80px;"></asp:DropDownList>
    <asp:Label ID="lblRelativeFromAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtRelativeFromEndTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblRelaiveTo" Text="Until Day" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRelativeToValue" runat="server" CssClass="GoLeft" style="width:20px;"></asp:TextBox>
    <asp:Label ID="lblRelativeToOf" Text="of" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:DropDownList ID="ddlRelativeToPeriod" runat="server" AutoPostBack="True" CssClass="GoLeft" style="width:80px;"></asp:DropDownList>
    <asp:Label ID="lblRelativeToAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtRelativeToEndTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
</asp:Panel>
</asp:Panel>
</asp:Panel>
</asp:Panel>
</asp:Panel>
</asp:Panel>

<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull">
<div>
    <asp:ImageButton ID="btnCancel" runat="server" AlternateText="Cancel" style="padding-right:10px;" 
        CssClass="GoRight" ImageUrl="~/Images/buttonCancel.png" 
        onclick="btnCancel_Click" />
    <asp:ImageButton ID="btnSave" runat="server" AlternateText="Save"  style="padding-right:10px;" 
        CssClass="GoRight" onclick="btnSave_Click" 
        ImageUrl="~/Images/buttonSave.png" />
    <asp:Label ID="lblMessage" runat="server" CssClass="GoRight"></asp:Label>
</div>
</asp:Panel>

<asp:HiddenField ID="hidPrizeID" runat="server" />

</asp:Content>
