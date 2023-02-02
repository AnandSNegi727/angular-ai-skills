<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucDiscretionartyCompMatrixTier.ascx.cs" Inherits="ATI.Loyalty.WebApp.ucDiscretionartyCompMatrixTier" %>
<link href="CSS/doorman.css" rel="stylesheet" type="text/css" />

<asp:UpdatePanel runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <div class="NewLine H5"></div>
<asp:Panel ID="pnlTier" runat="server" CssClass="WFull">
<asp:Panel ID="pnlTierList" runat="server" CssClass="GoLeft W200 ">
<div class="SubHeader RevColor H26" style="height:38px;">
    <table border="0" style="border-collapse:collapse;" cellspacing="0">
        <tr>
            <td>
                <asp:Label ID="lblFilterTitle" runat="server" Text="Discretionary Comp Management" CssClass="GoLeft" Style="font-size:12px; height:30px;padding-top:5px;"></asp:Label>
            </td>
            <td>
            </td>
        </tr>
    </table>
</div>
<div class="RevColor" style="padding:5px;">
<asp:TextBox ID="txtFilter" runat="server" CssClass="W200" style="width:160px;"></asp:TextBox>
    <asp:ImageButton ID="btnApplyFilter" runat="server" 
        AlternateText="Apply Filter"  ToolTip="Apply Filter" 
        onclick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png" 
        style="margin-left:5px;" />

</div>
<asp:ListBox ID="lstTier" runat="server" CssClass="W200" AutoPostBack="True" style="height:200px; border-top: none;" 
        onselectedindexchanged="lstTier_SelectedIndexChanged"></asp:ListBox>
</asp:Panel>
<asp:Panel ID="pnlTierDetail" runat="server" CssClass="GoLeft W500">
<div class="SubHeader RevColor H26">
    <asp:Label ID="lblMainTitle" Text="Discretionary Comp Configuration Detail" runat="server" CssClass="GoLeft"></asp:Label>
    <span class="GoRight"></span>
</div>
<div class="NewLine" style="margin:5px; padding:5px; width:530px; min-height:200px;">
<asp:Panel ID="pnlMatrix" runat="server" CssClass="P4 M2">
    <asp:Label ID="lblCompMatrixMatrix" runat="server" Text="Comp Matrix by Tier" CssClass="GoLeft" style="width:180px;font-weight:bold;padding-top:2px" /><br /><br />
        <asp:ListView ID="LVComp" runat="server">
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
                    <asp:Label ID="lblID" runat="server" Text='<%# Eval("CompMatrixID") %>' />
                    <asp:Label ID="lblADTLevelID" runat="server" Text='<%# Eval("ADTLevelID") %>' />
                    <asp:Label ID="lblRegionID" runat="server" Text='<%# Eval("RegionID") %>' />
                    <asp:Label ID="lblPropertyID" runat="server" Text='<%# Eval("PropertyID") %>' />
                    <asp:Label ID="lblTierID" runat="server" Text='<%# Eval("TierID") %>' />
                    <asp:Label ID="lblCompParameterID" runat="server" Text='<%# Eval("CompParameterID") %>' />
                </td>
                <td>
                    <asp:Label ID="lblTierName" runat="server" Text='<%# EvalADTName(Eval("ADTLevelID").ToString()) %>' />
                </td>
                <td>
                    <asp:TextBox ID="txtSlotTheoPCT" runat="server" Text='<%# Eval("SlotTheoPCT") %>' style="width:60px" />
                </td>
                <td>
                    <asp:TextBox ID="txtTableTheoPCT" runat="server" Text='<%# Eval("TableTheoPCT") %>' style="width:60px" />
                </td>
                <td>
                    <asp:TextBox ID="txtOtherTheoPCT" runat="server" Text='<%# Eval("OtherTheoPCT") %>' style="width:60px" />
                </td>
                <td>
                    <asp:TextBox ID="txtSlotActPCT" runat="server" Text='<%# Eval("SlotActPCT") %>' style="width:60px" />
                </td>
                <td>
                    <asp:TextBox ID="txtTableActPCT" runat="server" Text='<%# Eval("TableActPCT") %>' style="width:60px" />
                </td>
                <td>
                    <asp:TextBox ID="txtOtherActPCT" runat="server" Text='<%# Eval("OtherActPCT") %>' style="width:60px" />
                </td>
            </tr>
        </ItemTemplate>
        <LayoutTemplate>
            <table id="Table2" runat="server" cellpadding="10" cellspacing="0" >
                <tr id="Tr1" runat="server">
                    <td id="Td1" runat="server" class="RevColor">
                        <table ID="itemPlaceholderContainer" runat="server" border="0" style="" cellpadding="0" cellspacing="3">
                            <tr id="Tr3" runat="server" class="RevColor" style="">
                                <td id="Td2" runat="server" class="HideButton">
                                    ID</td>
                                <td id="Td3" runat="server">
                                    ADT Range</td>
                                <td id="Td4" runat="server" style="width:60px">
                                    SlotTheo</td>
                                <td id="Td5" runat="server">
                                    TableTheo</td>
                                <td id="Td6" runat="server">
                                    OthTheo</td>
                                <td id="Td7" runat="server">
                                    SlotAct</td>
                                <td id="Td8" runat="server">
                                    TableAct</td>
                                <td id="Td10" runat="server">
                                    OthAct</td>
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
</asp:Panel>
</div>
</asp:Panel>
    <asp:Button ID="btnCancel" runat="server" Text="Cancel"  
        CssClass="GoRight btn small" 
        onclick="btnCancel_Click" />
    <asp:Button ID="btnSave" runat="server" Text="Save"  
        CssClass="GoRight btn small" onclick="btnSave_Click" 
        />
    <asp:Button ID="btnReturn" Visible="false" runat="server" Text="Return to Comp Configuration"  style="margin-top:0px;" 
        CssClass="GoRight btn small width-auto"
        onclick="btnReturn_Click" />
</asp:Panel>











<div class="NewLine H10"></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft" 
        style="margin-left:220px; margin-top:10px; color:Red;" Text="Error Message" 
        Width="400px"></asp:Label>
<div class="NewLine H10"></div>
<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull">

</asp:Panel>

<asp:HiddenField ID="hidPropertyID" runat="server" />
<asp:HiddenField ID="hidID" runat="server" />
<asp:HiddenField ID="hidActiveFilter" runat="server" />

    </ContentTemplate>
</asp:UpdatePanel>

