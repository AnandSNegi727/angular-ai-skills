<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardCashbackEarnings.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardCashbackEarnings" %>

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
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <script type="text/javascript" src="JS/jquery.min.js"></script>
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <style type="text/css">
        .compDetailSpacer {
            text-align: right;
            width: 120px;
            margin-top: 5px;
            display: inline-block;
        }
    </style>
    <script type="text/javascript">
        function StopParent() {
            parent.IdStopTimer.click();
        }
    </script>
</head>
<body>
    <form id="frmDashBoardCashbackEarnings" runat="server">
        <asp:ScriptManager ID="ScriptManagerCashBack" EnablePageMethods="true" runat="server">
        </asp:ScriptManager>
        <div class="tabs-content">
            <%--  <div align="center">--%>
            <asp:UpdatePanel ID="UpdCashbackEarnings" runat="server" UpdateMode="Always">
                <ContentTemplate>
                    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                    <ig:WebHierarchicalDataGrid ID="whdgCashBackEarnings" runat="server" Height="490px"
                    Width="700Px" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                    StyleSetName="Default" DataKeyFields="TransactionDate" Key="TransactionDate" OnInitializeBand="whdgCashBackEarnings_InitializeBand" 
                    OnPageIndexChanged="whdgCashBackEarnings_PageIndexChanged"   OnDataFiltering="whdgCashBackEarnings_DataFiltering"  EnableDataViewState="True" EnableAjax="false">
                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                        SlideOpenDuration="300" />
                    <Columns>
                        <ig:BoundDataField DataFieldName="TransactionDate" Key="TransactionDate" Header-Text="Date">
                            <Header Text="Date" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="Earned" Key="Earned" Header-Text="Points Earned "
                            DataFormatString="<%$ DisplayName:[CashbackPointFormat] %>">
                            <Header Text="<%$ DisplayName:[CashbackPointName] %>" />
                        </ig:BoundDataField>
                    </Columns>
                    <Bands>
                        <ig:Band DataKeyFields="TransDate,DetailId" Key="TransDate" DataMember="Table1" AutoGenerateColumns="false">
                            <Columns>
                                <ig:TemplateDataField Header-Text="Date/Time" Key="Temp">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDate" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.TransDate") %>' CssClass='<%# DataBinder.Eval(Container, "DataItem.DetailId").ToString().Equals("0") ? "" : "hand BreadCrumb" %>'></asp:Label>
                                        <asp:HiddenField ID="hdnDetailId" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.DetailId") %>' />
                                        <asp:HiddenField ID="hdnTransactionType" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.TransactionTypeName") %>' />
                                    </ItemTemplate>
                                </ig:TemplateDataField>
                                <ig:BoundDataField DataFieldName="DetailId" Key="DetailId" Header-Text="DetailId" Hidden="true">
                                        <Header Text="DetailId" />
                                    </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property">
                                    <Header Text="Property" />
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="TransactionTypeName" Key="TransactionTypeName"
                                    Header-Text="Transaction Type">
                                    <Header Text="Transaction Type" />
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="Earned" Key="Earned" Header-Text="Points Earned"
                                    DataFormatString="<%$ DisplayName:[CashbackPointFormat] %>">
                                    <Header Text="<%$ DisplayName:[CashbackPointName] %>" />
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="FlexRuleName" Key="FlexRuleName" Header-Text="Rewards Rule" Hidden="true">
                                </ig:BoundDataField>
                            </Columns>
                        </ig:Band>
                    </Bands>
                    <Behaviors>
                        <ig:Filtering EnableInheritance="True">
                        </ig:Filtering>
                        <ig:Paging EnableInheritance="True" PageSize="20" Enabled="true">
                        </ig:Paging>
                        <ig:Selection CellSelectType="Single" ColumnSelectType="Single" Enabled="true">
                                <SelectionClientEvents ColumnSelectionChanged="WHDG_ColumnSelectionChanged" CellSelectionChanged="WHDG_CellSelectionChanged" RowSelectionChanged="WHDG_RowSelectionChanged"/>
                            </ig:Selection>
                    </Behaviors>
                </ig:WebHierarchicalDataGrid>
                    <br />
                    <asp:Button runat="server" ID="btnViewDetails" BackColor="WhiteSmoke" BorderColor="WhiteSmoke" BorderStyle="None" BorderWidth="0" OnClick="btnViewDetails_Click" />

                    <div class="ig-dialog">
                        <ig:WebDialogWindow ID="wdCompDetails" runat="server" Modal="true" Width="400" WindowState="Hidden" InitialLocation="Centered">
                            <ContentPane>
                                <Template>
                                    <div style="width: 50%; display: inline-block; margin-top: 30px;">
                                        <div class="compDetailSpacer">Transaction Date: </div>
                                        <asp:TextBox ID="txtTransactionDate" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Redeemed Amount: </div>
                                        <asp:TextBox ID="txtRedeemedAmount" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Outlet: </div>
                                        <asp:TextBox ID="txtOutlet" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Comp Name: </div>
                                        <asp:TextBox ID="txtCompName" runat="server"></asp:TextBox><br />
                                    </div>
                                    <div style="display: inline-block; margin-top: 30px;">
                                        <div class="compDetailSpacer">Gaming Date: </div>
                                        <asp:TextBox ID="txtGamingDate" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Property Name: </div>
                                        <asp:TextBox ID="txtPropertyName" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Bucket View: </div>
                                        <asp:TextBox ID="txtBucketView" runat="server"></asp:TextBox><br />
                                        <div class="compDetailSpacer">Comp Memo: </div>
                                        <asp:TextBox ID="txtCompMemo" runat="server"></asp:TextBox><br />
                                    </div>
                                    <div>
                                        <div class="compDetailSpacer">Comp Description: </div>
                                        <asp:TextBox ID="txtCompDescription" TextMode="MultiLine" runat="server" Width="434px" Height="80px"></asp:TextBox><br />
                                    </div>
                                </Template>
                            </ContentPane>
                            <Header CaptionText="View Redemption Details" CssClass="popup-header bg-color">
                                <CloseBox Visible="true" />
                            </Header>
                        </ig:WebDialogWindow>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            <%--     <script type="text/javascript" language="javascript">
                function DeleteParentRow() {
                    var grid = $find('<%= this.whgrdProperty.ClientID %>');
                    var gridRows = grid.get_gridView().get_rows();

                    var selectedRows = grid.get_gridView().get_behaviors().get_selection().get_selectedRows();
                    for (var i = selectedRows.get_length() - 1; i >= 0; i--) {
                        var row = selectedRows.getItem(i);
                        gridRows.remove(row);
                    }
                }

            </script>--%>
            <%-- </div>--%>
        </div>
        <script type="text/javascript">
            function WHDG_ColumnSelectionChanged(webDataGrid, evntArgs) {
                Count(webDataGrid);
            }
            function WHDG_RowSelectionChanged(webDataGrid, evntArgs)
            {
                if (evntArgs._collection._grid._columns._items[0] != undefined) {
                    if (evntArgs._collection._grid._columns._items[0]._key != null) {
                        var rows = webDataGrid.get_behaviors().get_selection().get_selectedRowsResolved();
                        if (rows.length == 0)
                            return;
                        if (rows[0]._element.cells.length < 4)
                            return;
                        var btn = document.getElementById("btnViewDetails");
                        var TransactionType = rows[0].get_cell(3).get_value();
                        var DetailId = rows[0].get_cell(1).get_value();
                        document.getElementById("hdnPointRedeemDatailID").value = DetailId;
                        if (TransactionType == "REDEMPTION") {
                            $("#btnViewDetails").removeAttr('disabled');
                            $("#btnViewDetails").removeClass('InactiveCommandButton');
                            $("#btnViewDetails").addClass('CommandButton');
                        }
                        else {
                            btn.setAttribute("disabled", "disabled");
                            $("#btnViewDetails").addClass('InactiveCommandButton');
                            $("#btnViewDetails").removeClass('CommandButton');
                           
                        }
                     
                    }
                }
            }

            function WHDG_CellSelectionChanged(webDataGrid, evntArgs) {
                if (evntArgs._collection._grid._columns._items[0] != undefined) {
                    if (evntArgs._collection._grid._columns._items[0]._key != null) {

                        var cells = webDataGrid.get_behaviors().get_selection().get_selectedCellsResolved();
                        var rows = webDataGrid.get_behaviors().get_selection().get_selectedRowsResolved();

                        if (cells.length == 0)
                            return;
                        if (cells[0]._column._key == "Temp") {
                            var cellValues = document.getElementById(cells[0]._element.children[1].id).value;
                            var TransactionType = document.getElementById(cells[0]._element.children[2].id).value.toUpperCase();
                            var btn = document.getElementById("btnViewDetails");
                            if (TransactionType != "REDEMPTION" && TransactionType != "VOID" && TransactionType != "KIOSK-PROMOTION")
                            {                             
                                 parent.document.aspnetForm.hdnTierDetailId.value = cellValues;
                            if (parent.document.aspnetForm.hdnTierDetailId.value != 0)
                                parent.IdCashbackpopup.click();
                        }
                        else
                            {
                                document.getElementById("hdnPointRedeemDatailID").value = cellValues;                             
                                $('#btnViewDetails').click();
                        }
                               
                        }
                    }
                }
                //Count(webDataGrid);
            }

            function CallPopUp() {
                parent.IdCashbackpopup.click();
            }


            //function Count(webDataGrid) {
            //    var selectedCells = webDataGrid.get_behaviors().get_selection().get_selectedCells().get_length();
            //    var selectedColumns = webDataGrid.get_behaviors().get_selection().get_selectedColumns().get_length();

            //    if (selectedCells == 0) {
            //        if (document.getElementById("bandSelectedRowLabel")) {
            //            document.getElementById("bandSelectedRowLabel").innerHTML = '';
            //        }

            //    }
            //    else {

            //        document.getElementById("selectedCellCountLabel").innerHTML = selectedCells;
            //        document.getElementById("selectedColumnCountLabel").innerHTML = selectedColumns;
            //    }


            //}

        </script>
        <asp:HiddenField ID="hdnPointRedeemDatailID" runat="server" />
    </form>
</body>
</html>
