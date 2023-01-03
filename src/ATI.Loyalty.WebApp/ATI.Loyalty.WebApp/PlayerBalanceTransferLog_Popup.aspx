<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerBalanceTransferLog_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayerBalanceTransferLog_Popup" Async="true" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
    <link href="CSS/web_tabExtend.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="JS/jquery.min.js"></script>
    <style>
        .mw130 {
            min-width: 130px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="divReconsile" runat="server">
            <div id="divHiraricalGrid" runat="server">
                <asp:Label ID="lblPopUpErrorMessage" runat="server" CssClass="error" Style="margin-top: 0px;"></asp:Label>

                <ig:WebHierarchicalDataGrid ID="grdPlayerBalanceTrasferLogs" BorderStyle="Solid" runat="server" Width="100%" Height="300px"
                    EnableDataViewState="true" InitialDataBindDepth="1" DataKeyFields="TransferDateTime" EnableAjax="false" OnDataFiltering="grdPlayerBalanceTrasferLogs_DataFiltering"
                    OnColumnSorted="grdPlayerBalanceTrasferLogs_ColumnSorted" OnPageIndexChanged="grdPlayerBalanceTrasferLogs_PageIndexChanged"
                    Key="HeaderId" AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0" StyleSetName="Default">
                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto" SlideOpenDuration="300" />
                    <Columns>
                        <ig:BoundDataField DataFieldName="TransferDateTime" Key="TransferDateTime" HtmlEncode="false"
                            DataFormatString="{0:MM/dd/yyyy}" Width="100%">
                            <Header Text="Gaming Date" CssClass="grid-header"></Header>
                        </ig:BoundDataField>
                    </Columns>
                    <Bands>
                        <ig:Band DataKeyFields="TransferDateTime" Key="TransferDateTime" DataMember="Transactions" AutoGenerateColumns="false" Width="99.5%"
                            OnPageIndexChanged="whdgBandPlayerBalanceTransferLog_PageIndexChanged">
                            <Columns>
                                <ig:BoundDataField Key="DetailsId" DataFieldName="DetailsId" Header-Text="Balance Transfer ID" Width="15%">
                                    <Header Text="Balance Transfer ID" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField Key="TransferDateTime" DataFieldName="TransferDateTime" Header-Text="Transfer Date/Time"
                                    Width="20%" DataFormatString="{0:MM/dd/yyyy}">
                                    <Header Text="Transfer Date/Time" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField Key="Bucket" DataFieldName="Bucket" Hidden="false">
                                    <Header Text="Bucket" CssClass="grid-header" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Key="FromProperty" DataFieldName="FromProperty" Hidden="false">
                                    <Header Text="From Property" CssClass="grid-header" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Key="ToProperty" DataFieldName="ToProperty" Hidden="false">
                                    <Header Text="To Property" CssClass="grid-header" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Key="Amount" DataFieldName="Amount" Hidden="false" DataFormatString="{0:###,###}">
                                    <Header Text="Amount" CssClass="grid-header" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Key="Status" DataFieldName="Status" Hidden="false">
                                    <Header Text="Status" CssClass="grid-header" />
                                </ig:BoundDataField>
                            </Columns>
                            <Behaviors>
                                <ig:Paging PagerMode="NumericFirstLast" PageSize="4" QuickPages="5" Enabled="true">
                                </ig:Paging>
                            </Behaviors>
                        </ig:Band>

                    </Bands>
                    <Behaviors>
                        <ig:Sorting EnableInheritance="false">
                        </ig:Sorting>
                        <ig:Filtering EnableInheritance="false">
                        </ig:Filtering>
                        <ig:Paging EnableInheritance="false" QuickPages="5" PagerMode="NumericFirstLast" PageSize="10">
                        </ig:Paging>
                    </Behaviors>
                    <EmptyRowsTemplate>
                        <span>No data found</span>
                    </EmptyRowsTemplate>
                </ig:WebHierarchicalDataGrid>

                <br />
            </div>
            <br />

            <div class="pull-left">
                <div class="pull-left">
                    Reconcile Balances to Property:
                </div>
                <div class="clearfix"></div>
                <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="True" Width="200px" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                </asp:DropDownList>
                <asp:Button ID="btnReconsile" runat="server" Visible="true" Text="Reconcile" OnClick="btnReconsile_Click" OnClientClick="return ConfirmReconciliation();" CssClass=" btn small" Style="margin-top: 10px" />
                <asp:Button ID="btnBalanceByProperty" runat="server" Visible="true" Text="Balance by Property" OnClick="btnBalanceByProperty_Click" CssClass=" btn small mw130" Style="margin-top: 10px" />
                &nbsp;  
            </div>
            <div class="pull-left" style="margin-left: 37px; color: red;vertical-align:central;height:60px; overflow:auto">
                <asp:Literal ID="lblReconcileMsg" runat="server"></asp:Literal>
            </div>
            <%-- <div class="pull-right" style="width:500px; color:red; vertical-align:central;  overflow:auto;height:55px">
              
            </div> --%>
        </div>

        <div id="divBalanceProperty" runat="server" visible="false">
            <ig:WebHierarchicalDataGrid ID="grdPlayerBalanceProperty" BorderStyle="Solid" runat="server" Width="99.80%" Height="300px"
                EnableDataViewState="true" InitialDataBindDepth="1"
                Key="PropertyId" AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0" StyleSetName="Default">
                <Columns>
                    <ig:BoundDataField Key="PropertyName" DataFieldName="PropertyName" Header-Text="Property" Width="40%">
                    </ig:BoundDataField>
                    <ig:BoundDataField Key="SlotBalance" DataFieldName="SlotBalance" DataFormatString="{0:N0}" Header-Text="Slot Balance" Width="20%">
                    </ig:BoundDataField>
                    <ig:BoundDataField Key="TableBalance" DataFieldName="TableBalance" DataFormatString="{0:N0}" Header-Text="Table Balance" Width="20%">
                    </ig:BoundDataField>
                    <ig:BoundDataField Key="TotalBalance" DataFieldName="TotalBalance" DataFormatString="{0:N0}" Header-Text="Total Balance" Width="20%">
                    </ig:BoundDataField>
                </Columns>
                <Behaviors>
                    <%--<ig:Sorting EnableInheritance="false">
                    </ig:Sorting>--%>
                </Behaviors>
                <EmptyRowsTemplate>
                    <span>No data found</span>
                </EmptyRowsTemplate>
            </ig:WebHierarchicalDataGrid>
            <div style="width: 99.80%; height: 25px; vertical-align: middle; text-align: left; font-size: 12px; color: #000; border: 1px solid #aaa; border-top: none; padding: 10px 0px 0px 0px">
                <asp:Label ID="totalText" runat="server" Text="Total" Style="margin-left: 30px"></asp:Label>
                <asp:Label ID="totalSlotBalance" runat="server" Text="0" Style="margin-left: 300px"></asp:Label>
                <asp:Label ID="totalTableBalance" runat="server" Text="0" Style="margin-left: 130px"></asp:Label>
                <asp:Label ID="totalBalance" runat="server" Text="0" Style="margin-left: 120px"></asp:Label>
            </div>
            <asp:Button ID="btnCancel" runat="server" Visible="true" Text="Cancel" OnClick="btnCancel_Click" CssClass="float-right btn small" Style="margin-top: 10px; margin-right: 5px" />
        </div>

        <script type="text/javascript">
            function ConfirmReconciliation() {
                var propertyId = $('#<%=ddlProperty.ClientID%>').val();
                var property = $('#<%=ddlProperty.ClientID%> :selected').text();
                if (propertyId > 0)
                    return confirm("Are you sure you want to reconcile the balance? Click Ok to confirm reconciliation to " + property + " or Cancel to cancel.");
                return false;
            }
        </script>
    </form>
</body>
</html>

