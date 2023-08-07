<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ExchangeChoiceCredit.aspx.cs" Inherits="DoormanTest.ExchangeChoiceCredit" %>

<%@ Register src="UCConfig/ucExchangeSlotPlay.ascx" tagname="ucExchangeSlotPlay" tagprefix="uc1" %>

<%@ Register src="UCConfig/ucExchangeFreeTableBet.ascx" tagname="ucExchangeFreeTableBet" tagprefix="uc2" %>

<%@ Register src="UCConfig/ucExchangeComp.ascx" tagname="ucExchangeComp" tagprefix="uc3" %>

<%@ Register src="UCConfig/ucExchangeDefinition.ascx" tagname="ucExchangeDefinition" tagprefix="uc4" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <link href="CSS/FancyButton.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div style="height:6px;"></div>

     <asp:ImageButton style="float:left; padding-top:16px; padding-right:6px; " 
            ID="btnSlotPlay" runat="server" 
            ImageUrl="~/Images/buttonManageDoormanAccessCost.png" 
        onclick="btnSlotPlay_Click" />
     <asp:ImageButton style="float:left; padding-top:16px; padding-right:6px; " 
            ID="btnComp" runat="server" 
            ImageUrl="~/Images/buttonManageDoormanAccessCost.png" 
        onclick="btnComp_Click" />
     <asp:ImageButton style="float:left; padding-top:16px; padding-right:6px; " 
            ID="btnFreeTableBet" runat="server" 
            ImageUrl="~/Images/buttonManageDoormanAccessCost.png" 
        onclick="btnFreeTableBet_Click" />
     <asp:ImageButton style="float:left; padding-top:16px; padding-right:6px; " 
            ID="btnMatchPlay" runat="server" 
            ImageUrl="~/Images/buttonManageDoormanAccessCost.png" 
        onclick="btnMatchPlay_Click" />
     <asp:ImageButton style="float:left; padding-top:16px; padding-right:6px; " 
            ID="btnDefinition" runat="server" 
            ImageUrl="~/Images/buttonManageDoormanAccessCost.png" 
        onclick="btnDefinition_Click" />
    <div class="NewLine" style="height:5px;">
    </div>
    <uc1:ucExchangeSlotPlay ID="ucExchangeSlotPlay1" runat="server" />
    <uc2:ucExchangeFreeTableBet ID="ucExchangeFreeTableBet1" runat="server" />
    <uc3:ucExchangeComp ID="ucExchangeComp1" runat="server" />
    <uc4:ucExchangeDefinition ID="ucExchangeDefinition1" runat="server" />

</asp:Content>
