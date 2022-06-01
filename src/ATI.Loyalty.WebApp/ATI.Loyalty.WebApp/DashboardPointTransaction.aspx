<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashboardPointTransaction.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashboardPointTransaction" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">


    <%--<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />

    <script type="text/javascript" src="JS/jquery.min.js">
        function StopParent() {
            // parent.IdStopTimer.click();
        }
    </script>--%>
    <style type="text/css">
        .ig-dialog .igdw_Control {
            background: #f4f4f4;
            border: 1px solid #e6e6e6;
            width: 550px !important;
            height: 400px !important;
        }

        .ig-dialog-box {
            background: #f4f4f4;
            border: 1px solid #e6e6e6;
            width: 550px !important;
            height: 400px !important;
        }

        .ig_Header {
            text-transform: capitalize !important;
            background-color: #001F5F !important;
        }
    </style>
    <script type="text/javascript">

        function StopParent() {
            //parent.IdStopTimer.click();
        }

        function grdPoint_RowSelectionChanged(webDataGrid, evntArgs) {
            var grid = $find("wdgPointDetails");
            document.getElementById("hdnPointDetailId").value = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(0).get_value();
            document.getElementById("hdnType").value = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(7).get_value();
            document.getElementById("hdnPropertyID").value = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(3).get_value();
            $("#btnViewDetails").removeAttr('disabled');
            $("#btnViewDetails").removeClass('InactiveCommandButton');
            $("#btnViewDetails").addClass('CommandButton');
        }
    </script>
    <%--</head>--%>
</asp:Content>
<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">

    <%--<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>--%>
    <asp:HiddenField ID="hdnPointDetailId" Value="" runat="server" />
    <asp:HiddenField ID="hdnType" Value="" runat="server" />
    <asp:HiddenField ID="hdnPropertyID" Value="" runat="server" />

    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Point Transaction</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">

                    <div class="tabs-content">
                        <div>
                            <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                            <ig:WebDataGrid ID="wdgPointDetails" runat="server"  Height="310px" InitialDataBindDepth="-1"
                                AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0" StyleSetName="Default">
                                <Columns>
                                    <ig:BoundDataField DataFieldName="TransactionID" Key="TransactionID" Hidden="true">
                                        <Header Text="PointDetailID"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="TransactionDate" Key="TransactionDate" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}">
                                        <Header Text="Date/Time"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Property" Key="Property">
                                        <Header Text="Property"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="PropertyID" Key="PropertyID" Hidden="true">
                                        <Header Text="Property ID"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Outlet" Key="Outlet">
                                        <Header Text="Outlet"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Status" Key="Status">
                                        <Header Text="Status"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Amount" Key="Amount">
                                        <Header Text="Points"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Type" Key="Type" Width="30px">
                                        <Header Text="Type"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="DollarValue" Key="DollarValue" Width="80px">
                                        <Header Text="Dollar Value"></Header>
                                    </ig:BoundDataField>
                                    <ig:TemplateDataField Key="Voidable" Width="60">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="btnVoid" runat="server" Visible='<%# ShowVoidable(Convert.ToBoolean(Eval("Voidable")), Convert.ToString(Eval("Type"))) %>'
                                                ImageUrl="~/Images/buttonDeleteGrid.png" OnClick="btnVoid_Click" />
                                            <!--Visible="NotInactive() "-->
                                        </ItemTemplate>
                                        <Header Text="Voidable"></Header>
                                    </ig:TemplateDataField>
                                </Columns>
                                <Behaviors>
                                    <ig:Filtering EnableInheritance="True">
                                        <ColumnFilters>
                                        </ColumnFilters>
                                    </ig:Filtering>
                                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                        <SelectionClientEvents RowSelectionChanged="grdPoint_RowSelectionChanged" />
                                    </ig:Selection>
                                    <ig:ColumnResizing Enabled="true">
                                        <ColumnSettings>
                                            <ig:ColumnResizeSetting EnableResize="true" />
                                        </ColumnSettings>
                                    </ig:ColumnResizing>
                                    <ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" QuickPages="9" PageSize="8"
                                        FirstPageText="First" LastPageText="Last">
                                    </ig:Paging>
                                </Behaviors>
                            </ig:WebDataGrid>
                            <br />
                            <asp:Button runat="server" ID="btnViewDetails" Text="View Point Detail" CssClass="InactiveCommandButton" OnClick="btnViewDetails_Click" />
                        </div>

                    </div>
                    <div class="ig-dialog">
                        <ig:WebDialogWindow ID="wdwVoid" runat="server" Height="400px" Modal="True" Width="500px"
                            WindowState="Hidden" InitialLocation="Centered">
                            <ContentPane>
                                <Template>
                                    <asp:Panel ID="pnlVoidInfo" runat="server" Width="400" Height="300" Style="margin-top: 60px; margin-left: 50px;">
                                        <table>
                                            <tr>
                                                <td>Click Void button below to void the following
                                    <asp:Label ID="lblVoidPointTrans" runat="server"></asp:Label>
                                                    transaction, or Cancel to close this window and return to your previous screen.
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-top: 30px;">
                                                    <asp:Label ID="lblPointValue" runat="server"></asp:Label><br />
                                                    at
                                    <asp:Label ID="lblOutlet" runat="server"></asp:Label><br />
                                                    on
                                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" style="padding-top: 30px;">
                                                    <asp:Button ID="btnVoidOK" CssClass="btn small" runat="server" Width="50"
                                                        UseSubmitBehavior="False" Text="Void" OnClick="btnVoidOK_Click" />
                                                    <asp:Button ID="btnVoidCancel" CssClass="btn small" runat="server" Width="50"
                                                        Text="Cancel" OnClick="btnVoidCancel_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlPopupValidation" runat="server" Width="400" Style="margin-top: 40px; margin-left: 50px;">
                                        <div align="center">
                                            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                        <table style="width: 250px; height: 250px; vertical-align: top; margin: 0 auto;"
                                            border="0">
                                            <asp:Panel ID="pnlPassword" runat="server">
                                                <tr>
                                                    <td style="vertical-align: top; min-height: 40px;">
                                                        <strong>Password:</strong><br />
                                                        <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="230px" TextMode="Password"></asp:TextBox>
                                                    </td>
                                                    <td style="vertical-align: top; min-height: 40px;">
                                                        <asp:Label ID="PasswordRequired" runat="server" ForeColor="Red">*Required</asp:Label>
                                                    </td>
                                                </tr>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlReason" runat="server">
                                                <tr>
                                                    <td style="vertical-align: top; min-height: 40px;">
                                                        <strong>Reason:</strong><br />
                                                        <asp:DropDownList ID="ddlReason" runat="server" Width="230px" Height="24" DataTextField="Reason"
                                                            DataValueField="ID">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="vertical-align: top; min-height: 40px;">
                                                        <asp:Label ID="ReasonRequired" runat="server" ForeColor="Red">*Required</asp:Label>
                                                    </td>
                                                </tr>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlComment" runat="server">
                                                <tr>
                                                    <td style="vertical-align: top;">
                                                        <strong>Comment:</strong>
                                                        <asp:TextBox ID="TxtAuthComment" runat="server" Width="230px" TextMode="MultiLine"
                                                            Height="100px"></asp:TextBox>
                                                    </td>
                                                    <td style="vertical-align: top;">
                                                        <asp:Label ID="CommentRequired" runat="server" ForeColor="Red">*Required</asp:Label>
                                                    </td>
                                                </tr>
                                            </asp:Panel>
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btnValidateCancel" CssClass="btn small GoRight" runat="server" Width="50"
                                                        Text="Cancel" OnClick="btnValidateCancel_Click" />
                                                    <asp:Button ID="btnValidateOK" CssClass="btn small GoRight" runat="server" Width="50"
                                                        Text="OK" OnClick="btnValidateOK_Click" UseSubmitBehavior="False" />
                                                </td>
                                                <td></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlPopupMessage" runat="server" CssClass="grid" Width="400" Style="margin-top: 40px; margin-left: 50px;">
                                        <div align="center">
                                            <br />
                                            <br />
                                            <br />
                                            <asp:Label ID="lblPopupMessage" runat="server"></asp:Label>
                                            <br />
                                            <br />
                                            <asp:Button ID="btnPopupClose" CssClass="btn small" runat="server" Width="50" Style="margin-right: 20px;"
                                                Text="OK" OnClick="btnPopupClose_Click" />
                                        </div>
                                    </asp:Panel>
                                </Template>
                            </ContentPane>
                            <Header CaptionText="Validation">
                                <CloseBox Visible="false" />
                            </Header>
                            <AutoPostBackFlags WindowStateChange="On" />
                        </ig:WebDialogWindow>
                    </div>
                    <div class="ig-dialog">
                        <ig:WebDialogWindow ID="wdPointDetails" runat="server" Modal="true" Width="400" WindowState="Hidden" InitialLocation="Centered" Moveable="false">
                            <ContentPane>
                                <Template>
                                    <div style="width: 50%; display: inline-block; margin-top: 30px; margin-left: 30px; vertical-align: top;">
                                        <div class="compDetailSpacer">Transaction Type: </div>
                                        <asp:TextBox ID="txtTransactionType" Enabled="false" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Amount: </div>
                                        <asp:TextBox ID="txtAmount" Enabled="false" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Gaming Date: </div>
                                        <asp:TextBox ID="txtGamingDate" Enabled="false" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Bucket View: </div>
                                        <asp:TextBox ID="txtBucketView" Enabled="false" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Comment: </div>
                                        <asp:TextBox ID="txtComment" Enabled="false" runat="server" TextMode="MultiLine"></asp:TextBox><br />

                                    </div>
                                    <div style="display: inline-block; margin-top: 30px; vertical-align: top;">
                                        <div class="compDetailSpacer">Transaction Date: </div>
                                        <asp:TextBox ID="txtPointTrnstDate" Enabled="false" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Outlet: </div>
                                        <asp:TextBox ID="txtOutlet" Enabled="false" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Property Name: </div>
                                        <asp:TextBox ID="txtPropertyName" Enabled="false" runat="server" Width="140"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Reason: </div>
                                        <asp:TextBox ID="txtReason" Enabled="false" runat="server"></asp:TextBox><br />
                                    </div>
                                </Template>
                            </ContentPane>
                            <Header CaptionText="Point Transaction Detail" CssClass="popup-header bg-color">
                                <CloseBox Visible="true" />
                            </Header>
                        </ig:WebDialogWindow>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <%--    </form>
</body>
</html>--%>
</asp:Content>
