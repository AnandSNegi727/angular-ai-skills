<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucAVCriteria.ascx.cs" Inherits="DoormanTest.ucAVCriteria" %>
<div style="padding-left:80px; padding-top:40px; padding-bottom:30px;">

<asp:Label ID="lblAVCriteriaType" runat="server" Text="Criteria Type" CssClass="WEXFieldMiddle"></asp:Label>
<asp:DropDownList ID="ddlAVCriteriaType" runat="server" CssClass="WEXFieldMiddle H24" 
        AutoPostBack="True" 
    onselectedindexchanged="ddlAVCriteriaType_SelectedIndexChanged" ></asp:DropDownList>
<asp:Label ID="lblACCriteria" runat="server" Text="Frequency" CssClass="WEXFieldMiddle"></asp:Label>
<asp:DropDownList ID="ddlAVCriteria" runat="server" CssClass="WEXFieldMiddle H24" 
        AutoPostBack="True" 
    onselectedindexchanged="ddlAVCriteria_SelectedIndexChanged" ></asp:DropDownList>
<asp:Label ID="lblAVCriteriaValue" runat="server" Text="Value" CssClass="WEXFieldMiddle"></asp:Label>
<asp:DropDownList ID="ddlAVCriteriaValue" runat="server" CssClass="WEXFieldMiddle H24"></asp:DropDownList>
<asp:TextBox ID="txtAVCriteriaValue" runat="server"></asp:TextBox>
</div>
<asp:Panel ID="pnlAVCriteriaCommand" runat="server" CssClass="panelCommand">
    <div>
    <asp:Label ID="lblAVCriteriaMessage" runat="server" style=""></asp:Label>
    <div class="NewLine H5"></div>
    <asp:ImageButton ID="btnAVCriteriaCancel" runat="server" AlternateText="Cancel" style="padding-right:120px;" 
        CssClass="GoRight" ImageUrl="~/Images/buttonCancel.png" 
            onclick="btnAVCriteriaCancel_Click" />
    <asp:ImageButton ID="btnAVCriteriaSave" runat="server" AlternateText="Save"  style="padding-right:10px;" 
        CssClass="GoRight" ImageUrl="~/Images/buttonSave.png" 
            onclick="btnAVCriteriaSave_Click1" />
    </div>
    <asp:HiddenField ID="hidAchieverID" runat="server" />
    <asp:HiddenField ID="hidID" runat="server" />
</asp:Panel>
