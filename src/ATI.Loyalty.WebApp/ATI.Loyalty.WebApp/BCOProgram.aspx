<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="BCOProgram.aspx.cs" Inherits="ATI.Loyalty.WebApp.BCOProgram" %>

<asp:Content ID="contentHead" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="contentBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlBCOProgramTypes" runat="server" CssClass="WFull WFull2" Style="margin-bottom: 10px;">
        <asp:Panel ID="pnlProgramTypes" runat="server" CssClass="GoLeft W200 " DefaultButton="btnApplyFilter">
            <div class="SubHeader RevColor H26">
                <span class="GoLeft">BCO Program Type</span>
                <asp:ImageButton ID="btnAddType" runat="server" AlternateText="Add" CssClass="GoRight"
                    ImageUrl="~/Images/AddEvent.png" ToolTip="Add BCO Program Type" OnClick="btnAddType_Click" />
            </div>
            <div class="RevColor" style="padding: 5px;">
                <asp:TextBox ID="txtFilter" runat="server" CssClass="W200" Style="width: 160px;"></asp:TextBox>
                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter" OnClick="btnApplyFilter_Click"
                    ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px;" />
            </div>
            <asp:ListBox ID="lstBCOProgramType" runat="server" CssClass="W200" AutoPostBack="True" OnSelectedIndexChanged="lstBCOProgramType_SelectedIndexChanged"
                Style="height: 350px; border-top: none;"></asp:ListBox>
            <div class="RevColor" style="padding: 5px;">
                <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" Style="margin-left: 20px; margin-right: 10px;" OnClick="btnActive_Click">Active</asp:LinkButton>|
            <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;" OnClick="btnInactive_Click">Inactive</asp:LinkButton>|
            <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;" OnClick="btnAll_Click">All</asp:LinkButton>
            </div>
            <asp:HiddenField ID="hidActiveFilter" runat="server" />
            <asp:HiddenField ID="hdnBCOProgramTypeId" runat="server" />
        </asp:Panel>
        <asp:Panel ID="pnlProgramDetail" runat="server" CssClass="GoLeft W500 W5002">
            <div class="SubHeader RevColor H26">
                <span class="GoLeft">BCO Program Detail</span> <span></span>
            </div>
            <asp:Panel ID="pnlInnerProgramDetail" runat="server" CssClass="P10 M4">
                <div>
                    <table>
                        <tr>
                            <td style="width: 65px; padding-bottom: 10px;">
                                <asp:Label ID="lblName" runat="server" Text="Name:" ></asp:Label></td>
                            <td>
                                <asp:TextBox ID="txtName" runat="server" Style="width:360px;" MaxLength="50"></asp:TextBox>
                            </td>
                            <td style="padding-left: 10px; padding-bottom: 10px;">
                                <asp:CheckBox ID="chkActive" runat="server" Text="Active"/>
                            </td>
                        </tr>
                        <tr  class="NewLine H20">
                            <td colspan="3"></td>
                        </tr>
                        <tr>
                            <td style="padding-bottom:145px;">
                                <asp:Label ID="lblDescription" runat="server" Text="Description:"></asp:Label></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" Style="width: 355px; height: 145px;" MaxLength="500"></asp:TextBox>
                            </td>
                        </tr>
                       <tr>
                            <td colspan="3">
                                <asp:Label ID="lblErrorMsg" runat="server" CssClass="GoLeft error"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>
        </asp:Panel>
        <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
            <div class="GoRight mrgn-rght10px">
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"
                    CssClass="btn small" />
                <asp:Button ID="btnSave" runat="server" Visible="true" Text="Save" OnClick="btnSave_Click"
                    CssClass="btn small mrgn-rght5px" />
            </div>
        </asp:Panel>
    </asp:Panel>
</asp:Content>
