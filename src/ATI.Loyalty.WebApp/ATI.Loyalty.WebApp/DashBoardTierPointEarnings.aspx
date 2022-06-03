<%@ Page Language="C#" AutoEventWireup="true"  CodeBehind="DashBoardTierPointEarnings.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardTierPointEarnings" %>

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
    <script src="JS/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript" id="igClientScript">

        function StopParent() {
            parent.IdStopTimer.click();
        }

        function gmdoubleClick(whg, evntArgs) {


            var rows = whg.get_behaviors().get_selection().get_selectedRows();

            if (rows.get_length() > 0) {  //Make sure a row is selected

                curRow = rows.getItem(0);
                alert(curRow);
            }
        }
        function RowSelectionChangedHandler(sender, eventArgs) {

            var cell1value = eventArgs.getSelectedRows(0).getItem(0).get_cell(0).get_text();
            //alert(cell1value);
            var cell2value = eventArgs.getSelectedRows(0).getItem(0).get_cell(1).get_text();
            //alert(cell2value);
            $('#WebTextEditor1').val(cell1value);

            $('#WebTextEditor2').val(cell2value);

        }


        function whdgDashTierEarnings_Selection_CellSelectionChanged(sender, eventArgs) {

            if (eventArgs._collection._grid._columns._items[4] != undefined)
                if (eventArgs._collection._grid._columns._items[4]._key != null)
                    if (eventArgs._collection._grid._columns._items[4]._key == "TierPointDetailID") {

                        var newSelectedCell = eventArgs.getSelectedCells().getItem(0);
                    }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" EnablePageMethods="true" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="updDashTier" runat="server" UpdateMode="Always">
        <ContentTemplate>
         <asp:HiddenField runat="server" ID="hidoldproperty" Value="0" />
            <asp:DropDownList runat="server" ID="ddlPropertyName" Width="160px" Height="25px" 
                AutoPostBack="True" onselectedindexchanged="ddlPropertyName_SelectedIndexChanged"> </asp:DropDownList>
                <asp:HiddenField ID="hdntierid" runat="server" />
                <asp:LinkButton ID="LinkButton1" CssClass = "DisplayHirar"  runat="server" Width="0px" OnClick="LinkButton1_Click"></asp:LinkButton>
                <br />
                <br />               
            <asp:Label ID="MessageLabel" runat="server"></asp:Label>
            <ig:WebHierarchicalDataGrid ID="whdgDashTierEarnings" runat="server" Height="450px"
                Width="700px" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False" 
                StyleSetName="Default" DataKeyFields="TransactionDate"  OnPageIndexChanged="whdgDashTierEarnings_PageIndexChanged" OnInitializeBand="whdgDashTierEarnings_InitializeBand"
                Key="TransactionDate" EnableAjax="false" OnDataFiltering="whdgDashTierEarnings_DataFiltering"   EnableDataViewState="True">
                <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                    SlideOpenDuration="300" />
                <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                    SlideOpenDuration="300" /><Columns>
                    <ig:BoundDataField DataFieldName="TransactionDate" Key="TransactionDate" Header-Text="Date">
                        <Header Text="Date" />
                    <Header Text="Date" /></ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="TierPoint" Key="TierPoint" Header-Text="Tier Point"  DataFormatString="<%$ DisplayName:[TierPointFormat] %>">
                        <Header Text="<%$ DisplayName:[TierPointName] %>" />
                    </ig:BoundDataField>
                </Columns>
                <Bands>
                    <ig:Band DataKeyFields="TierPointDetailId" Key="TierPointDetailId" DataMember="Table1"
                        AutoGenerateColumns="false">
                        <Columns>
                        <ig:TemplateDataField Header-Text = "Date/Time" Key = "TierPointDetailId" CssClass="hand BreadCrumb">
                            <ItemTemplate>
                            <asp:Label  ID="lblDate" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.TransDate") %>'></asp:Label>
                            <asp:HiddenField ID = "hdnDetailId" runat = "server" Value = '<%#DataBinder.Eval(Container, "DataItem.TierPointDetailId") %>' />
                            </ItemTemplate>                            
                            </ig:TemplateDataField>
                            <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property">
                                <Header Text="Property" />
                            <Header Text="Property" /></ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="TransactionTypeName" Key="TransactionTypeName"
                                Header-Text="Transaction Type">
                                <Header Text="Transaction Type" />
                            <Header Text="Transaction Type" /></ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="TierPoint" Key="TierPoint" Header-Text="Tier Point" DataFormatString="<%$ DisplayName:[TierPointFormat] %>">
                                <Header Text="<%$ DisplayName:[TierPointName] %>" /></ig:BoundDataField>
                            <ig:BoundDataField  DataFieldName="FlexRuleName" Key="FlexRuleName" Header-Text="Rewards Rule" Hidden="true">
                                </ig:BoundDataField>
                        </Columns>                     
                    </ig:Band>
                </Bands>
                <Behaviors>                    
                    <ig:Filtering EnableInheritance="True">
                    </ig:Filtering>
                    <ig:Paging EnableInheritance="True" PageSize="5" QuickPages="2" PagerMode="NumericFirstLast">
                    </ig:Paging>   
                    <ig:Selection CellSelectType="Single" ColumnSelectType="Single" Enabled="true">
                    <SelectionClientEvents ColumnSelectionChanged="WHDG_ColumnSelectionChanged" CellSelectionChanged="WHDG_CellSelectionChanged" />
                <SelectionClientEvents ColumnSelectionChanged="WHDG_ColumnSelectionChanged" CellSelectionChanged="WHDG_CellSelectionChanged" /></ig:Selection>                 
                  <%-- <ig:Selection CellClickAction="Row" RowSelectType="Single">   
                             
                        <SelectionClientEvents RowSelectionChanged="whdgDashTierEarnings_Selection_CellSelectionChanged" />   

                      
                    </ig:Selection>--%>
                    
                    <%--<ig:Selection SelectionClientEvents-RowSelectionChanged = "RowSelectionChangedHandler"></ig:Selection>--%>
               
                                 
                </Behaviors>
            </ig:WebHierarchicalDataGrid>
          <%--<asp:LinkButton runat="server" CssClass = "DisplayHirar"  ID="lnkTab2" OnClick="lnkTab2_Click"></asp:LinkButton>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
      
    <%--<asp:HiddenField runat = "server"   ID = "hdntierid" />--%>
    <script type="text/javascript">
        function WHDG_ColumnSelectionChanged(webDataGrid, evntArgs) {
            Count(webDataGrid);
        }

        function WHDG_CellSelectionChanged(webDataGrid, evntArgs) {
            if (evntArgs._collection._grid._columns._items[0] != undefined) {
                if (evntArgs._collection._grid._columns._items[0]._key != null) {

                    var cells = webDataGrid.get_behaviors().get_selection().get_selectedCellsResolved();

                    if (cells.length == 0)
                        return;
                    if (cells[0]._column._key == "TierPointDetailId") {
                        //var cellValues = cells[0].get_value();
                        var strpath = document.getElementById(cells[0]._element.children[1].id).value;
                        //parent.hdnTierDetailId.value = cellValues();
                        document.getElementById('<%=hdntierid.ClientID%>').value = strpath;
                        $.ajax({
                            type: "POST",
                            url: "DashBoardTierPointEarnings.aspx/SetDownloadPath",
                            data: "{strpath: '" + strpath + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                parent.IdTierPointpopup.click();
                            },
                            error: function (response) {

                            }
                        });
                    }
                }
            }
            //Count(webDataGrid);
        }

        function CallPopUp() {
            parent.IdTierPointpopup.click();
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
