<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="DiscretionaryCompMatrix.aspx.cs" Inherits="ATI.Loyalty.WebApp.DiscretionaryCompMatrix" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.LayoutControls" tagprefix="ig" %>
<%@ Register src="ucDiscretionartyCompMatrixTier.ascx" tagname="ucDiscretionartyCompMatrixTier" tagprefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
     <style type="text/css">
        .customBtn {
            height: 40px !important;
            width: 104px !important;
            font-size: 11px !important;
            margin-left: -3px !important
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<asp:Panel ID="pnlProperty" runat="server" CssClass="WFull">
<asp:Panel ID="pnlPropertyList" runat="server" CssClass="GoLeft W200 ">
<div class="SubHeader RevColor H26" style="height:38px;">
    <table border="0" style="border-collapse:collapse;" cellspacing="0">
        <tr>
            <td>
                <asp:Label ID="lblFilterTitle" runat="server" Text="<%$Resources:DiscCompManagement %>" CssClass="GoLeft" Style="font-size:12px; height:30px;padding-top:5px;"></asp:Label>
            </td>
            <td>
            </td>
        </tr>
    </table>
</div>
<div class="RevColor" style="padding:5px;">
<asp:TextBox ID="txtFilter" runat="server" CssClass="W200" style="width:160px;"></asp:TextBox>
    <asp:ImageButton ID="btnApplyFilter" runat="server" 
        AlternateText="<%$Resources:Global, ApplyFilter %>"  ToolTip="<%$Resources:Global, ApplyFilter %>" 
        onclick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png" 
        style="margin-left:5px;" />

</div>
<asp:ListBox ID="lstProperty" runat="server" CssClass="W200" AutoPostBack="True" style="height:250px; border-top: none;" 
        onselectedindexchanged="lstProperty_SelectedIndexChanged"></asp:ListBox>
<div class="RevColor" style="padding:5px;">
    <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" 
        style=" margin-left:20px; margin-right:10px;" onclick="btnActive_Click"><%= Globalize("Active") %></asp:LinkButton>|
    <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON" 
        style=" margin-left:10px; margin-right:10px;" onclick="btnInactive_Click"><%= Globalize("InActive") %></asp:LinkButton>|
    <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" 
        style=" margin-left:10px; margin-right:10px;" onclick="btnAll_Click"><%= Globalize("All") %></asp:LinkButton>
</div>
</asp:Panel>
<asp:Panel ID="pnlPropertyDetail" runat="server" CssClass="GoLeft W500">
<div class="SubHeader RevColor H26">
    <asp:Label ID="lblMainTitle" Text="<%$Resources:DiscretionaryCompConfigurationDetail%>" runat="server" CssClass="GoLeft"></asp:Label>
    <asp:ImageButton ID="btnDeleteProperty" runat="server" AlternateText="<%$Resources:Global, Delete %>" 
        CssClass="GoRight" ImageUrl="~/Images/iconDelete.png" ToolTip="<%$Resources:DeleteProperty %>"
        onclick="btnDeleteProperty_Click" style="padding:4px;" />
    <span class="GoRight"></span>
</div>
<div class="bootstrap-iso">
          <div class="row p-1">
                    <div class="col">
    <asp:Button  
            ID="btnManageADTRanges" runat="server" onclick="btnManageADTRanges_Click" 
            Text="<%$Resources:ManageADTRanges %>" CssClass="customBtn btn btn-secondary text-wrap" />
    <asp:Button  
            ID="btnMatrix" runat="server" onclick="btnMatrix_Click" 
            Text="<%$Resources:ManageMatrix %>" CssClass="customBtn btn btn-secondary text-wrap" />
     <asp:Button  
            ID="btnConfiguration" runat="server" onclick="btnConfiguration_Click" 
            Text="<%$Resources:ManageConfiguration %>" CssClass="customBtn btn btn-secondary text-wrap" />
     </div>
               </div>
     </div>
<div class="NewLine" style="margin:6px; padding:5px; width:530px; min-height:370px;">
    <div>
        <asp:Label ID="lblCompConfigurationMatrix" runat="server" Text="<%$Resources:CompMatrix %>" CssClass="GoLeft" style="width:80px;" />
        <asp:CheckBox ID="chkUseDiscretionaryComp" runat="server" Text=" " CssClass="GoRight" Enabled="false" style="height:20px;width:20px;" />
        <asp:Label ID="lblUseDiscretionaryComp" runat="server" Text="<%$Resources:UseDiscretionaryComp %>" CssClass="GoRight" style="padding-top:2px;" />
    </div>
    <div class="NewLine H5"></div>

        <asp:CheckBox ID="chkConfigureByTier" runat="server" Text=" " Enabled="false" CssClass="GoRight" />
        <asp:Label ID="lblConfigureByTier" runat="server" Text="<%$Resources:ConfigureByTier %>" CssClass="GoRight" style="padding-top:2px;" />
    <br /><br />
<asp:Panel ID="pnlConfiguration" runat="server" CssClass="P4 M2" Visible="false">
    <asp:Label ID="lblCompBasis" runat="server" Text="<%$Resources:CompBasis %>" CssClass="GoLeft" style="width:450px;" />
    <asp:DropDownList ID="ddlCompBasis" runat="server" CssClass="GoLeft" style="width:275px;height:25px" /><br /><br />
    <asp:Label ID="lblCompMethod" runat="server" Text="<%$Resources:CompMethod %>" CssClass="GoLeft" style="width:450px;" />
    <asp:DropDownList ID="ddlCompMethod" runat="server" CssClass="GoLeft" style="width:275px;height:25px" /><br /><br />
    <asp:Label ID="lblConsiderQuantity" runat="server" Text="<%$Resources:ConsiderQuantity %>" CssClass="GoLeft" style="width:450px;" />
    <asp:TextBox ID="txtConsiderQuantity" runat="server" CssClass="GoLeft" style="width:275px;" /><br /><br />
    <asp:Label ID="lblBasisQuantity" runat="server" Text="<%$Resources:BasisQuantity %>" CssClass="GoLeft" style="width:450px;" />
    <asp:TextBox ID="txtBasisQuantity" runat="server" CssClass="GoLeft" style="width:275px;" />
</asp:Panel>
<asp:Panel ID="pnlMatrix" runat="server" CssClass="P4 M2">
    <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:Global, Property %>" CssClass="GoLeft" style="font-weight:bold; width:168px;" />
    <asp:Label ID="lblDiscretionaryCompMethod" runat="server" Text="<%$Resources:DiscretionaryCompMethod %>" CssClass="GoLeft"  />
    <div class="NewLine H5"></div>
    <asp:TextBox ID="txtProperty" runat="server" CssClass="GoLeft W150" Enabled="false" />
    <asp:TextBox ID="txtDiscretionaryCompMethod" runat="server" CssClass="GoLeft W200" Enabled="false" style="margin-left:10px;" />
    <div class="NewLine H10"></div>
        <asp:ListView ID="LVComp" runat="server">
        <EmptyDataTemplate>
            <table id="Table1" runat="server" style="">
                <tr>
                    <td><%= Localize("NoDataWasReturned") %></td>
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
                                    <%= Localize("ADTRange") %></td>
                                <td id="Td4" runat="server" style="width:60px">
                                    <%= Localize("SlotTheo") %></td>
                                <td id="Td5" runat="server">
                                    <%= Localize("TableTheo") %></td>
                                <td id="Td6" runat="server">
                                    <%= Localize("OthTheo") %></td>
                                <td id="Td7" runat="server">
                                    <%= Localize("SlotAct") %></td>
                                <td id="Td8" runat="server">
                                    <%= Localize("TableAct") %></td>
                                <td id="Td10" runat="server">
                                   <%= Localize("OthAct") %> </td>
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
</asp:Panel>

<div class="NewLine H10"></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft" 
        style="margin-left:220px; margin-top:10px; color:Red;" Text="Error Message" 
        Width="429px"></asp:Label>
<div class="NewLine H10"></div>
<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull">
<div>
    <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>"  
        CssClass="GoRight btn small"
        onclick="btnCancel_Click" />
    <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" 
        CssClass="GoRight btn small" onclick="btnSave_Click" />
    <asp:Button ID="btnManageTier" Visible="false" runat="server" Text="<%$Resources:GoToTierConfigurationDetail %>"  style="width:170px" 
        CssClass="GoRight btn small"
        onclick="btnManageTier_Click" /></div>
</asp:Panel>

<asp:HiddenField ID="hidCompParameterID" runat="server" />
<asp:HiddenField ID="hidID" runat="server" />
<asp:HiddenField ID="hidTabName" runat="server" />
<asp:HiddenField ID="hidActiveFilter" runat="server" />

<script language="javascript">
    $(document).ready(function () {
        $('.ig-dialog .ig_Header').addClass('bg-color');
        $('.ig-dialog .igdw_HeaderContent:nth-child(2)').text('Tier Configuration Detail');
        
    })
</script>
<div class="ig-dialog">
<ig:WebDialogWindow ID="wdwTier" runat="server" InitialLocation="Centered" WindowState="Hidden" Modal="true">
    <ContentPane>
        <Template>
            <uc1:ucDiscretionartyCompMatrixTier ID="ucDiscretionartyCompMatrixTier1" runat="server" OnClosed="ucMatrixTier_Closed"  />
        </Template>
    </ContentPane>
</ig:WebDialogWindow>
</div>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
