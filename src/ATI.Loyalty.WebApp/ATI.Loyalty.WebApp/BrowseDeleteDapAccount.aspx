<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BrowseDeleteDapAccount.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.BrowseDeleteDapAccount" EnableEventValidation="false"
    MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="content4" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="main-content">
        <table width="100%" border="0">
            <tr>
                <td>
                    <table width="100%" height="120" border="0">
                        <tr>
                            <td width="25%">
                                <table width="100%" height="116" border="0">
                                    <tr>
                                        <td height="26">
                                            <b>Browse Deleted DAP Account</b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" height="29" border="0">
                                                <tr>
                                                    <td width="81%">
                                                        <asp:TextBox ID="txtPlayerID" runat="server" Width="120"></asp:TextBox>
                                                    </td>
                                                    <td width="19%">
                                                        <asp:ImageButton Visible="true" runat="server" ID="ImgSearch" ImageUrl="images/search-btn.jpg"
                                                            ToolTip="Search" OnClick="ImgSearch_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlArchive" runat="server" Width="200px" Height="30px" Visible="false"
                                                        OnSelectedIndexChanged="ddlArchive_SelectedIndexChanged" AutoPostBack="True">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="75%">
                                <table width="100%" height="121" border="0">
                                    <tr>
                                        <td height="61">
                                            <table width="100%" border="0">
                                                <tr>
                                                    <td>
                                                        Name :
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblPlayerName" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        Delete ID:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDleletedByID" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        Player ID:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblPlayerID" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        Deleted On:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lbldeletedDate" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        Deleted By:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDeletedByName" runat="server"></asp:Label>
                                                    </td>
                                                    <td>
                                                        Delete Type:
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDeleteType" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table width="100%" height="43" border="0">
                                                <tr>
                                                    <td width="12%" valign="top">
                                                        Comment:
                                                    </td>
                                                    <td width="88%">
                                                        <asp:TextBox ID="txtComments" runat="server" Width="99%" TextMode="MultiLine"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <div style="width: 100%; height: 400px; background: #FFFFFF;" id="divInfragetics">
                                <ig:WebDataGrid ID="wdgTable" runat="server" Width="100%" Height="100%" Border="0"
                                    CellSpacing="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1"
                                    OnPageIndexChanged="WebDataGrid_PageIndexChanged" AutoGenerateBands="False" AutoGenerateColumns="true"
                                    DefaultColumnWidth="100px">
                                    <%--<Columns>
                    <ig:BoundDataField DataFieldName="ApplicationName" Key="Component" Header-Text="Component"
                        Width="40%">
                        <Header Text="Component"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="Version" Key="Version" Header-Text="Version" Width="30%">
                        <Header Text="Version"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="ReleaseDate" Key="InstallationDate" Header-Text="Installation Date/Time"
                        Width="30%">
                        <Header Text="Installation Date/Time"></Header>
                    </ig:BoundDataField>
                </Columns>--%>
                                    <Behaviors>
                                        <ig:Filtering EnableInheritance="True">
                                            <ColumnFilters>
                                            </ColumnFilters>
                                        </ig:Filtering>
                                        <ig:ColumnResizing Enabled="true" />
                                        <ig:Sorting>
                                        </ig:Sorting>
                                        <ig:Activation Enabled="true" />
                                        <ig:Paging PageSize="10" QuickPages="2">
                                        </ig:Paging>
                                    </Behaviors>
                                </ig:WebDataGrid>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlArchive" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <br />
    </div>
</asp:Content>
