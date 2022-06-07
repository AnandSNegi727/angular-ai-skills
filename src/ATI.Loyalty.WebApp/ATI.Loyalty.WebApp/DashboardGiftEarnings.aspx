<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashboardGiftEarnings.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashboardGiftEarnings" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>

<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">

    <%--  <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <script src="JS/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>--%>
    <script type="text/javascript">
        function StopParent() {
            //parent.IdStopTimer.click();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">

    <div>
        <asp:UpdatePanel ID="updDashTier" runat="server">
            <ContentTemplate>
                <div class="row">
                    <div class="col-12 col-sm-12">
                        <div class="card card-outline card-info">
                            <div class="card-header">
                                <h3 class="card-title">Inventory Cash Earnings</h3>
                                <div class="card-tools">
                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                        <i class="fas fa-expand"></i>
                                    </button>
                                </div>
                            </div>

                            <div class="card-body">
                                <div class="row">
                                    <div class="col-4 col-md-4">
                                        <asp:DropDownList runat="server" ID="ddlPropertyName" CssClass="form-control form-control-sm"
                                            AutoPostBack="True" OnSelectedIndexChanged="ddlPropertyName_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            
                                <asp:HiddenField ID="hdntierid" runat="server" />
                                <asp:HiddenField ID="hdnTransDate" runat="server" />
                                <asp:LinkButton ID="LinkButton1" CssClass="DisplayHirar" runat="server" Width="0px"
                                    OnClick="LinkButton1_Click"></asp:LinkButton>
                                <br />
                                <br />
                                <div class="row">
                                    <div class="col text-center">
                                        <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <ig:WebHierarchicalDataGrid ID="whdgDashTierEarnings" runat="server" Height="450px"
                                    Width="100%" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    StyleSetName="Default" DataKeyFields="TransactionDate" Key="TransactionDate" OnInitializeBand="whdgDashGiftEarnings_InitializeBand">
                                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                                        SlideOpenDuration="300" />
                                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                                        SlideOpenDuration="300" />
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="TransactionDate" Key="TransactionDate" Header-Text="Date">
                                            <Header Text="Date" />
                                            <Header Text="Date" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="GiftPoint" Key="GiftPoint" Header-Text="GiftPoint">
                                            <Header Text="<%$ DisplayName:[GiftName] %>" />
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Bands>
                                        <ig:Band DataKeyFields="TransDate1" Key="TransDate1" DataMember="Table1" AutoGenerateColumns="false">
                                            <Columns>
                                                <ig:TemplateDataField Header-Text="Date/Time" Key="BucketAdjustmentID" CssClass="hand BreadCrumb">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDate" runat="server" Text='<%#DataBinder.Eval(Container, "DataItem.TransDate") %>'></asp:Label>
                                                        <asp:HiddenField ID="hdnDetailId" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.BucketAdjustmentID") %>' />
                                                        <asp:HiddenField ID="hdnDatetime" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.TransDate") %>' />
                                                        <asp:HiddenField ID="hdnAdjusted" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.IsAdjusted") %>' />
                                                        <asp:HiddenField ID="hdnTransactionTypeDesc" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.TransactionTypeDesc") %>' />
                                                    </ItemTemplate>
                                                </ig:TemplateDataField>
                                                <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property">
                                                    <Header Text="Property" />
                                                    <Header Text="Property" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="TransactionTypeDesc" Key="TransactionTypeDesc"
                                                    Header-Text="Transaction Type">
                                                    <Header Text="Transaction Type" />
                                                    <Header Text="Transaction Type" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="GiftPoint" Key="GiftPoint" Header-Text="Gift Points">
                                                    <Header Text="<%$ DisplayName:[GiftName] %>" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="FlexRuleName" Key="FlexRuleName" Header-Text="Rewards Rule" Hidden="true">
                                                </ig:BoundDataField>
                                            </Columns>
                                        </ig:Band>
                                    </Bands>
                                    <Behaviors>
                                        <ig:Filtering EnableInheritance="True">
                                        </ig:Filtering>
                                        <ig:Paging EnableInheritance="True" PageSize="5">
                                        </ig:Paging>
                                        <ig:Selection CellSelectType="Single" ColumnSelectType="Single" Enabled="true">
                                            <SelectionClientEvents ColumnSelectionChanged="WHDG_ColumnSelectionChanged" CellSelectionChanged="WHDG_CellSelectionChanged" />
                                        </ig:Selection>
                                    </Behaviors>
                                </ig:WebHierarchicalDataGrid>
                                <br />
                                <asp:Button runat="server" ID="btnViewDetails" BackColor="WhiteSmoke" BorderColor="WhiteSmoke" BorderStyle="None" BorderWidth="0" OnClick="btnViewDetails_Click" />
                                <div class="ig-dialog">
                                    <ig:WebDialogWindow ID="wdInventoryDetails" runat="server" Modal="true" Width="400" WindowState="Hidden" InitialLocation="Centered" Moveable="false">
                                        <ContentPane>
                                            <Template>
                                                <div style="width: 50%; display: inline-block; margin-top: 30px; vertical-align: top;">
                                                    <div class="compDetailSpacer">Transaction Type: </div>
                                                    <asp:TextBox ID="txtTransactionType" Enabled="false" runat="server"></asp:TextBox><br />
                                                    <div class="compDetailSpacer">Inventory Cash: </div>
                                                    <asp:TextBox ID="txtInventoryCash" Enabled="false" runat="server"></asp:TextBox><br />
                                                    <div class="compDetailSpacer">Reason: </div>
                                                    <asp:TextBox ID="txtReason" Enabled="false" runat="server"></asp:TextBox><br />
                                                    <div class="compDetailSpacer">Prize Name: </div>
                                                    <asp:TextBox ID="txtPrizeName" Enabled="false" runat="server"></asp:TextBox><br />
                                                    <div class="compDetailSpacer">Prize Value: </div>
                                                    <asp:TextBox ID="txtPrizeValue" Enabled="false" runat="server"></asp:TextBox><br />

                                                </div>
                                                <div style="display: inline-block; margin-top: 30px; vertical-align: top;">
                                                    <div class="compDetailSpacer">Transaction Date: </div>
                                                    <asp:TextBox ID="txtInvntryPrizeTrnstDate" Enabled="false" runat="server"></asp:TextBox><br />
                                                    <div class="compDetailSpacer">Issuer: </div>
                                                    <asp:TextBox ID="txtIssuedBy" Enabled="false" runat="server"></asp:TextBox><br />
                                                    <div class="compDetailSpacer">Comments: </div>
                                                    <asp:TextBox ID="txtComment" Enabled="false" runat="server" TextMode="MultiLine" Width="140"></asp:TextBox><br />
                                                    <div class="compDetailSpacer">Prize-Actual Cost: </div>
                                                    <asp:TextBox ID="txtActualCost" Enabled="false" runat="server"></asp:TextBox><br />
                                                </div>
                                            </Template>
                                        </ContentPane>
                                        <Header CaptionText="Inventory Cash Prize Detail" CssClass="popup-header bg-color">
                                            <CloseBox Visible="true" />
                                        </Header>
                                    </ig:WebDialogWindow>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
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
                    if (cells[0]._column._key == "BucketAdjustmentID") {
                        var cellValues = document.getElementById(cells[0]._element.children[1].id).value;
                        var transType = document.getElementById(cells[0]._element.children[3].id).value;
                        var transTypeDesc = document.getElementById(cells[0]._element.children[4].id).value;
                        if (transTypeDesc != "Redemption" && transTypeDesc != "Return") {
                            parent.document.aspnetForm.hdnTierDetailId.value = cellValues;
                            parent.document.aspnetForm.hdnIsAdjusted.value = transType;
                            if (parent.document.aspnetForm.hdnTierDetailId.value != 0)
                                parent.IdGiftpopup.click();
                        }
                        else {
                            document.getElementById("hdnPrizeAdjustmentID").value = cellValues;
                            $('#btnViewDetails').click();
                        }
                    }
                }
            }
        }

        function CallPopUp() {
            parent.IdGiftpopup.click();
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
    <asp:HiddenField ID="hdnPrizeAdjustmentID" runat="server" />
</asp:Content>
