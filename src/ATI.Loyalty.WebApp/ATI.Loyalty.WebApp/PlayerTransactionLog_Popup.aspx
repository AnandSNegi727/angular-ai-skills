<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerTransactionLog_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayerTransactionLog_Popup" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="divForm" class="modal-body">
            <div class="row form-group">
                <div class="col col-md">
                    <ig:WebHierarchicalDataGrid ID="grdPlayerTransactionLogs" BorderStyle="Solid" runat="server" Width="100%" Height="395px"
                        InitialExpandDepth="0" InitialDataBindDepth="0" DataKeyFields="UserTransactionLogId"
                        Key="EventScheduleId" AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0" StyleSetName="Default"
                        OnDataFiltering="grdPlayerTransactionLogs_DataFiltering" OnPageIndexChanged="grdPlayerTransactionLogs_PageIndexChanged" OnColumnSorted="grdPlayerTransactionLogs_ColumnSorted">
                        <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto" SlideOpenDuration="300" />
                        <Columns>
                            <ig:BoundDataField DataFieldName="TransactionDate" Key="TransactionDate" HtmlEncode="false"
                                DataFormatString="{0:MM/dd/yyyy hh:mm tt}" Width="25%">
                                <Header Text="Transaction Date/Time" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="Transaction" Key="Transaction" HtmlEncode="false" Width="40%">
                                <Header Text="Transaction" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="UserId" Key="User Name" HtmlEncode="false" Width="20%">
                                <Header Text="User Name" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" HtmlEncode="false" Width="15%">
                                <Header Text="Property Name" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField CssClass="displayNone" DataFieldName="UserTransactionLogId" Key="UserTransactionLogId">
                                <Header />
                            </ig:BoundDataField>
                        </Columns>
                        <Behaviors>
                            <ig:Sorting EnableInheritance="false">
                            </ig:Sorting>
                            <ig:Filtering EnableInheritance="false">
                            </ig:Filtering>
                            <ig:Paging EnableInheritance="false" PageSize="10">
                            </ig:Paging>
                        </Behaviors>
                        <EmptyRowsTemplate>
                            <span>No data found</span>
                        </EmptyRowsTemplate>
                    </ig:WebHierarchicalDataGrid>
                </div>
            </div>
        </div>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    </form>
</body>
</html>
