<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigPointToCash.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigPointToCash" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="SubHeader RevColor H26">
    <span class="GoLeft">Manage Point to Cash Conversion Ratio</span>
</div>
<asp:Panel ID="pnlTier" runat="server">
    <asp:ListView ID="LVTier" runat="server" DataSourceID="odsTier">
    
        <EmptyDataTemplate>
            <table id="Table1" runat="server" style="">
                <tr>
                    <td>
                        No data was returned.</td>
                </tr>
            </table>
        </EmptyDataTemplate>
        <ItemTemplate>
            <tr style="">
                <td class="HideButton">
                    <asp:Label ID="lblID" runat="server" Text='<%# Eval("ID") %>' />
                    <asp:Label ID="lblTierID" runat="server" Text='<%# Eval(&quot;TierID&quot;) %>' />
                </td>
                <td>
                    <asp:Label ID="lblTierName" runat="server" Text='<%# Eval("TierName") %>' />
                </td>
                <td>
                    <asp:TextBox ID="txtBasis" runat="server" Text='<%# Eval("Basis") %>' style="width:60px" />
                </td>
                <td>
                    <asp:TextBox ID="txtFactor" runat="server" Text='<%# Eval("Factor") %>' style="width:60px" />
                </td>
                <td>
                    <asp:TextBox ID="txtMinRedemptionTransValue" runat="server" Text='<%# Eval("MinRedemptionTransValue") %>' style="width:80px" />
                </td>
                <td>
                    <asp:TextBox ID="txtMaxRedemptionTransValue" runat="server" Text='<%# Eval("MaxRedemptionTransValue") %>' style="width:80px" />
                </td>
                <td>
                    <asp:TextBox ID="txtMaxDailyRedemptionValue" runat="server" Text='<%# Eval("MaxDailyRedemptionValue") %>' style="width:80px"/>
                </td>
            </tr>
        </ItemTemplate>
        <LayoutTemplate>
            <table id="Table2" runat="server" cellpadding="10" cellspacing="0" width="100%" >
                <tr id="Tr1" runat="server">
                    <td id="Td1" runat="server" class="">
                        <table ID="itemPlaceholderContainer" runat="server" border="0" style="" cellpadding="0" cellspacing="10" width="90%">
                            <tr id="Tr2" runat="server" style="">
                                <td colspan="5">Conversion Matrix</td>
                            </tr>
                            <tr id="Tr3" runat="server" style="">
                                <td id="Td2" runat="server" class="HideButton">
                                    ID</td>
                                <td id="Td3" runat="server">
                                    <br /><br />TierName</td>
                                <td id="Td4" runat="server" style="width:60px">
                                    <br /><br />Point Basis</td>
                                <td id="Td5" runat="server">
                                    <br /><br />Cash Factor</td>
                                <td id="Td6" runat="server">
                                    Minimum<br />Conversion<br />Transaction<br />Value</td>
                                <td id="Td7" runat="server">
                                    Maximum<br />Conversion<br />Transaction<br />Value</td>
                                <td id="Td8" runat="server">
                                    Maximum<br />Conversion<br />Redemption<br />Value</td>
                            </tr>
                            <tr ID="itemPlaceholder" runat="server">
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr id="Tr4" runat="server">
                    <td id="Td9" runat="server" style="">
                    </td>
                </tr>
            </table>
        </LayoutTemplate>
    </asp:ListView>
    <asp:ObjectDataSource ID="odsTier" runat="server" 
        SelectMethod="GetPointToCashTierList" 
        TypeName="ATI.Loyalty.Rewards.DAL.PointToCashDAL">
    </asp:ObjectDataSource>
    <br />
    <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft" 
        style="padding-left:80px; margin-top:10px; color:Red;" Text="Error Message" 
        Width="229px"></asp:Label>
</asp:Panel>


<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull">
<div>
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" 
        CssClass="GoRight btn small" onclick="btnCancel_Click" />
    <asp:Button ID="btnSave" runat="server" Text="Save" 
        CssClass="GoRight btn small" onclick="btnSave_Click"  />
</div>
</asp:Panel>

</asp:Content>
