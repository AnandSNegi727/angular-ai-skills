<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardCompEarnings.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardCompEarnings" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <style type="text/css">
        tr.red td { color:#BA0202;}
    </style>
    <script type="text/javascript">
            function StopParent() {
                parent.IdStopTimer.click();
            }
              </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Label ID="MessageLabel" runat="server"></asp:Label>
            <ig:WebHierarchicalDataGrid ID="whdgCompEarnings" runat="server" Height="490px" Width="700px"
                InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                StyleSetName="Default" DataKeyFields="TransactionDate"  OnInitializeRow="whdgCompEarnings_InitializeRow"  OnInitializeBand="whdgCompEarnings_InitializeBand"
                Key="TransactionDate">
                <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                    SlideOpenDuration="300" />
                <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                    SlideOpenDuration="300" /><Columns>
                    <ig:BoundDataField DataFieldName="TransactionDateString" Key="TransactionDateString" Header-Text="Date">
                        <Header Text="Date" />
                    <Header Text="Date" /></ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="Earned" Key="Earned" DataFormatString="<%$ DisplayName:[CompFormat] %>" >
                    <Header Text="<%$ DisplayName:[CompName] %>" /></ig:BoundDataField>
                </Columns>
                <Bands>
                    <ig:Band DataKeyFields="TransDate,DetailId" Key="TransDate" DataMember="Table1"
                        AutoGenerateColumns="false">
                        <Columns>
                            
                             <ig:TemplateDataField Header-Text = "Date/Time" Key = "DetailId" CssClass="hand BreadCrumb">
                                <ItemTemplate>
                                    <asp:Label  ID="lblDate" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.TransactionDateString") %>' ></asp:Label>
                                    <asp:HiddenField ID = "hdnDetailId" runat = "server" Value = '<%#DataBinder.Eval(Container, "DataItem.DetailId") %>' />
                                </ItemTemplate>                            
                            </ig:TemplateDataField>
                           
                         
                            <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property">
                                <Header Text="Property" />
                            <Header Text="Property" /></ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="TransactionTypeName" Key="TransactionTypeName"
                                Header-Text="Transaction Type">
                                <Header Text="Transaction Type" />
                            <Header Text="Transaction Type" /></ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="Earned" Key="Earned" Header-Text="Comp Earnings" DataFormatString="<%$ DisplayName:[CompFormat] %>">
                            <Header Text="<%$ DisplayName:[CompName] Earnings%>" /></ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="FlexRuleName" Key="FlexRuleName" Header-Text="Rewards Rule" Hidden="true">
                            </ig:BoundDataField>
                        </Columns>
                    </ig:Band>
                </Bands>
                <Behaviors>
                    <ig:Filtering EnableInheritance="True">
                    </ig:Filtering>
                    <ig:Paging EnableInheritance="True" PageSize="10">
                    </ig:Paging>
                    
                     <ig:Selection CellSelectType="Single" ColumnSelectType="Single" Enabled="true">
                        <SelectionClientEvents ColumnSelectionChanged="WHDG_ColumnSelectionChanged" CellSelectionChanged="WHDG_CellSelectionChanged" />
                    </ig:Selection> 
                </Behaviors>
            </ig:WebHierarchicalDataGrid>
        </ContentTemplate>
    </asp:UpdatePanel>
    
     <script type="text/javascript">
            function WHDG_ColumnSelectionChanged(webDataGrid, evntArgs) {
                Count(webDataGrid);
            }

            function WHDG_CellSelectionChanged(webDataGrid, evntArgs) {
              // debugger;
                if (evntArgs._collection._grid._columns._items[0] != undefined) {
                    if (evntArgs._collection._grid._columns._items[0]._key != null) {

                        var cells = webDataGrid.get_behaviors().get_selection().get_selectedCellsResolved();

                        if (cells.length == 0)
                            return;
                        if (cells[0]._column._key == "DetailId") {
                            var cellValues = document.getElementById(cells[0]._element.children[1].id).value;
                            parent.document.aspnetForm.hdnTierDetailId.value = cellValues;
                            parent.IdCompPopUp.click();
                        }
                    }
                }
                //Count(webDataGrid);
            }

            function CallPopUp() {
                parent.IdCompPopUp.click();
            }

            function Count(webDataGrid) {
                var selectedCells = webDataGrid.get_behaviors().get_selection().get_selectedCells().get_length();
                var selectedColumns = webDataGrid.get_behaviors().get_selection().get_selectedColumns().get_length();

                if (selectedCells == 0) {
                    if (document.getElementById("bandSelectedRowLabel")) {
                        document.getElementById("bandSelectedRowLabel").innerHTML = '';
                    }

                }
                else {

                    document.getElementById("selectedCellCountLabel").innerHTML = selectedCells;
                    document.getElementById("selectedColumnCountLabel").innerHTML = selectedColumns;
                }


            }
            </script>
    </form>
</body>
</html>