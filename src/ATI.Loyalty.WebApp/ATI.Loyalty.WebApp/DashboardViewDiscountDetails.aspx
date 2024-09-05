<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashboardViewDiscountDetails.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashboardViewDiscountDetails" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<asp:Content ID="head" runat="server" ContentPlaceHolderID="head">
    <script src="JS/jquery.min.js" type="text/javascript"> </script>
    <script type="text/javascript">
        function StopParent() {
            //parent.IdStopTimer.click();
        }

        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function CallPopUp(Title, popupHeader) {
            switch (Title) {
                case 'AVAILABLEDISCOUNT':
                    LaunchAvailableDiscountDetail(popupHeader);
                    break;
                case 'DISCOUNTHISTORY':
                    LaunchDiscountHistoryDetail(popupHeader);
                    break;
            }
        }

        function LaunchAvailableDiscountDetail(popupHeader) {
            parent.showModelPopup('Discount Details - [ ' + popupHeader + ' ]', 'ViewAvailableDiscountDetail.aspx?Child=0', '', '', '', '400px');
        }

        function LaunchDiscountHistoryDetail(popupHeader) {
            parent.showModelPopup('Discount History - [ ' + popupHeader + ' ]', 'ViewDiscountHistoryDetail.aspx?Child=0', '', '', '', '400px');
        }


    </script>
    <style type="text/css">
        .columnStyle {
            text-overflow: ellipsis;
            white-space: nowrap;
        }
    </style>

</asp:Content>

<asp:Content ID="main" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Discounts</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-4 col-md-4">
                            <div class="row">
                                <div class="col col-md">
                                    <asp:Button ID="btnAvailableDiscounts" CssClass="btn btn-sm btn-block btn-info"
                                        Text="Available Discounts" runat="server" OnClientClick="doTimerSync();" OnClick="btnAvailableDiscounts_Click" />
                                </div>
                                <div class="col col-md">
                                    <asp:Button ID="btnDiscountHistory" CssClass="btn btn-sm btn-block btn-outline-info"
                                        Text="Discount History" runat="server" OnClientClick="doTimerSync();" OnClick="btnDiscountHistory_Click" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md">
                            <asp:UpdatePanel ID="pnlDiscounts" runat="server">
                                <ContentTemplate>
                                    <ig:WebDataGrid ID="whdgAvailableDiscounts" runat="server" Height="450px" Width="100%"
                                        InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                        StyleSetName="Default" DataKeyFields="DiscountID" Key="DiscountID" EnableDataViewState="True"
                                        OnPageIndexChanged="whdgAvailableDiscounts_PageIndexChanged" OnDataFiltered="whdgAvailableDiscounts_DataFiltered" OnColumnSorted="whdgAvailableDiscounts_ColumnSorted">
                                        <Columns>
                                            <ig:BoundDataField DataFieldName="DiscountName" Key="DiscountName">
                                                <Header Text="Discount Name" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy hh:mm:ss}">
                                                <Header Text="Start Date/Time" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" DataFormatString="{0:MM/dd/yyyy hh:mm:ss}">
                                                <Header Text="End Date/Time" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="FlatAmount" Key="FlatAmount" DataFormatString="{0:C}">
                                                <Header Text="Flat Amount" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Percentage" Width="60px" Key="Percentage" DataFormatString="{0:N1}">
                                                <Header Text="%" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Property" Key="Property">
                                                <Header Text="Property/Property Groups" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Status" Width="50px" Key="Status" Hidden="true">
                                                <Header Text="Status" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="DiscountID" Key="DiscountID" Hidden="true" Header-Text="Date">
                                                <Header Text="DiscountID"></Header>
                                            </ig:BoundDataField>
                                        </Columns>
                                        <Behaviors>
                                            <ig:Sorting>
                                            </ig:Sorting>
                                            <ig:Activation Enabled="true" />
                                            <ig:Filtering EnableInheritance="True">
                                            </ig:Filtering>
                                            <ig:Paging PageSize="10">
                                            </ig:Paging>
                                            <ig:Selection CellClickAction="Row" SelectedCellCssClass="cellClass" Enabled="True"
                                                RowSelectType="Single" CellSelectType="None">
                                            </ig:Selection>
                                            <ig:ColumnResizing Enabled="true">
                                            </ig:ColumnResizing>
                                        </Behaviors>
                                    </ig:WebDataGrid>
                                    <ig:WebDataGrid ID="whdgDiscountHistory" runat="server" Height="450px" Width="100%"
                                        InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                        StyleSetName="Default" DataKeyFields="DiscountHistoryID" Key="DiscountHistoryID"
                                        EnableDataViewState="true" OnPageIndexChanged="whdgDiscountHistory_PageIndexChanged"
                                        OnDataFiltered="whdgDiscountHistory_DataFiltered" OnColumnSorted="whdgDiscountHistory_ColumnSorted">
                                        <Columns>
                                            <ig:BoundDataField DataFieldName="DiscountName" CssClass="columnStyle" Key="DiscountName">
                                                <Header Text="Discount Name" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy hh:mm:ss}">
                                                <Header Text="Date/Time" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="FlatAmount" Key="FlatAmount" DataFormatString="{0:C}">
                                                <Header Text="Flat Amount" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Percentage" Key="Percentage" Width="60px" DataFormatString="{0:N1}">
                                                <Header Text="%" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="TotalAmount" Key="TotalAmount" DataFormatString="{0:C}">
                                                <Header Text="Total Amount" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="DiscountAmount" Key="DiscountAmount" DataFormatString="{0:C}">
                                                <Header Text="Discount Amount" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Property" Key="Property">
                                                <Header Text="Property" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Status" Key="Status">
                                                <Header Text="Status" />
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="DiscountHistoryID" Width="0px" Key="DiscountHistoryID"
                                                Hidden="true">
                                                <Header Text="DiscountID"></Header>
                                            </ig:BoundDataField>
                                        </Columns>
                                        <Behaviors>
                                            <ig:Sorting>
                                            </ig:Sorting>
                                            <ig:Activation Enabled="true" />
                                            <ig:Filtering EnableInheritance="True">
                                            </ig:Filtering>
                                            <ig:Paging PageSize="10">
                                            </ig:Paging>
                                            <ig:Selection CellClickAction="Row" SelectedCellCssClass="cellClass" Enabled="True"
                                                RowSelectType="Single" CellSelectType="None">
                                            </ig:Selection>
                                            <ig:ColumnResizing Enabled="true">
                                            </ig:ColumnResizing>
                                        </Behaviors>
                                    </ig:WebDataGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <asp:Panel ID="pnlCommand" runat="server" CssClass="card-footer text-right">
                    <asp:UpdatePanel ID="updView" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnView" CssClass="btn btn-sm btn-primary" Text="View" runat="server" OnClick="btnView_Click"
                                OnClientClick="doTimerSync();" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
            </div>
        </div>
    </div>



    <div>
        <div id="dvProgress" style="position: absolute; top: 40%; left: 40%; width: 127px; height: auto; z-index: 500; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        </td>
                    </tr>
                </table>
            </center>
        </div>

    </div>
</asp:Content>
