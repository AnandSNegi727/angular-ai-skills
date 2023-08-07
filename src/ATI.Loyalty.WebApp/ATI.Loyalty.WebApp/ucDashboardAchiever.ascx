<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucDashboardAchiever.ascx.cs" Inherits="ATI.Loyalty.WebApp.ucDashboardAchiever" %>
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="pnlAchiever" runat="server" style="width:300px; height:150px; border: 1px solid #333333;">
                <div class="SubHeader RevColor H26">
                    <asp:Button ID="btnBack1" runat="server" Text="Back" CssClass="GoLeft " 
                        style="border-style:none; background: transparent; color: White" 
                        onclick="btnBack1_Click"  />
                    <asp:Button ID="btnNext1" runat="server" Text="Next" CssClass="GoRight " 
                        style="border-style:none; background: transparent; color: White" 
                        onclick="btnNext1_Click" />
                    <asp:Label CssClass="TextCenter W200 GoLeft" ID="lblEventName" runat="server" style="overflow:hidden; width:180px;"></asp:Label>
                </div>
                <div class="GoLeft W100" style="height:122px; ">
                    <asp:Label CssClass="TextCenter" ID="lblIndex" runat="server" style="padding-top:10px;"></asp:Label>
                    <asp:Label CssClass="TextCenter" runat="server" ID="lblRedeem" style="padding-top:60px;"></asp:Label>
                </div>
                <asp:ListBox ID="lstPrize" runat="server" CssClass="GoLeft W300" style="height:122px; width:195px;"></asp:ListBox>
            </asp:Panel>
            <asp:HiddenField ID="hidEventIndex" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
