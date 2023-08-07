<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="BcoBookingType.aspx.cs" Inherits="ATI.Loyalty.WebApp.BcoBookingType" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="contentHead" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <style>
        .openpopup.ig-dialog .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }

        .CommandButton {
            height: 30px;
        }


        .ig-dialog.openpopup .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }

        .txtBarcodeCss {
            height: 30px;
        }
        .style2
        {
            height: 227px;
        }
    </style>

    <script>
        $(document).ready(function () {
            $('.ig-dialog .ig_Header').addClass('bg-color');
        });
    </script>
</asp:Content>

<asp:Content ID="contentBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlBcoBookingType" runat="server" CssClass="WFull WFull2" Style="margin-bottom: 10px;">
        <asp:Panel ID="pnlBcoType" runat="server" CssClass="GoLeft W200 " DefaultButton="btnApplyFilter">
            <div class="SubHeader RevColor H26">
                <span class="GoLeft">BCO Booking Type</span>
                <asp:ImageButton ID="btnAddType" runat="server" AlternateText="Add" CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" ToolTip="Add BCO Type" OnClick="btnAddType_Click"/>
            </div>
            <div class="RevColor" style="padding: 5px;">
                <asp:TextBox ID="txtFilter" runat="server" CssClass="W200" Style="width: 160px;"></asp:TextBox>
                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                    ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px;" OnClick="btnApplyFilter_Click" />
            </div>
            <asp:ListBox ID="lstType" runat="server" CssClass="W200" OnSelectedIndexChanged="lstType_SelectedIndexChanged" AutoPostBack="True" Style="height: 250px; border-top: none;"></asp:ListBox>
            <div class="RevColor" style="padding: 5px;">
                <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" Style="margin-left: 20px; margin-right: 10px;" OnClick="btnActive_Click">Active</asp:LinkButton>|
            <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;" OnClick="btnInactive_Click">Inactive</asp:LinkButton>|
            <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;" OnClick="btnAll_Click">All</asp:LinkButton>
            </div>
            <asp:HiddenField ID="hidActiveFilter" runat="server" />
            <asp:HiddenField ID="hdnBCOTypeId" runat="server" />
        </asp:Panel>
        <asp:Panel ID="pnlBcoTypeDetail" runat="server" CssClass="GoLeft W500 W5002">
            <div class="SubHeader RevColor H26">
                <span class="GoLeft">BCO Booking Type Detail</span> <span></span>
            </div>
            <asp:Panel ID="pnlBcoInnerTypeDetail" runat="server" CssClass="P10 M4">
                <div>
                    <table>
                        <tr>
                            <td style="padding-bottom: 10px;">
                                <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtName" runat="server" CssClass="W200" Enabled="false" MaxLength="50" style="width: 372px;"></asp:TextBox>
                            </td>
                            <td style="padding-left: 20px; padding-bottom: 10px;">
                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" Enabled="false" />
                            </td>
                        </tr>
                        <tr>
                            <td style="vertical-align:top" class="style2">
                                <asp:Label ID="lblDesctype" runat="server" Text="Description:"></asp:Label>
                            </td>
                            <td class="style2">
                                <asp:TextBox ID="txtBcoDesc" runat="server" TextMode="MultiLine" style="width: 368px; height: 215px;" CssClass="W200" Enabled="false"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label runat="server" ID="lblBcoTypeErrorMsg" CssClass="GoLeft error" Style="margin-top:15px;"></asp:Label>
                            </td>
                        </tr>
                    </table></div>
            </asp:Panel>
        </asp:Panel>
        <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
            <div class="GoRight mrgn-rght10px">
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn small" OnClick="btnCancel_Click" />
                <asp:Button ID="btnSave" runat="server" Visible="true" Text="Save" CssClass="btn small mrgn-rght5px" OnClick="btnSave_Click" />
            </div>
        </asp:Panel>
    </asp:Panel>
    <asp:HiddenField ID="hdnBookingTypeId" runat="server" />
    <asp:HiddenField ID="title1" runat="server" />
</asp:Content>
