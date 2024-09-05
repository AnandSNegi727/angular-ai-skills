<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="UserTransactionLog.aspx.cs" Inherits="ATI.Loyalty.WebApp.UserTransactionLog" Async="true" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <%--AuutoCompleteData--%>
    <link href="JS/jquery-ui.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(function () {
            var availableTags = [ <%= SuggestionList %> ];
            $( "#<%= txtUserID.ClientID %>").autocomplete({
                source: availableTags
            });
        });
    </script>

    <style type="text/css">
        tr th {
            text-align: left;
            padding: 10px 0px 0px 10px;
        }

        th.igg_HeaderCaption {
            padding: 0px 5px !important;
        }

        .grid table tr td table {
            border: none !important;
        }

            .grid table tr td table tr {
                border: none !important;
            }

        .dbEventsEntireBox {
            background: #D6D5D4;
        }

        .dbEventsHeader {
            background-color: #001F5F;
            color: White;
            height: 20px;
            padding-top: 5px;
            padding-left: 10px;
            font-weight: bold;
        }

        .input_groupaddone input {
            border: 1px solid #ccc;
            text-align: left;
        }

        .ui-datepicker-prev span {
            background: url(images/ui_icon_left.png) no-repeat center center !important;
        }

        .ui-datepicker-next span {
            background: url(images/ui_icon_right.png) no-repeat center center !important;
        }
        .card {
            word-wrap: normal !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">User Transaction Log</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-2 col-md-2">
                            <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control form-control-sm autosuggest" placeholder="User ID"></asp:TextBox>
                        </div>
                        <div class="col-2 col-md-2">
                            <asp:DropDownList ID="ddlPropCode" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                        </div>
                        <div class="col-2 col-md-2">
                            <asp:DropDownList ID="ddlDateRange" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlDateRange_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                        <div class="col-2 col-md-2" id="dvStartDate" runat="server">
                            <div class="input-group date datePicker" id="startdatepicker" data-target-input="nearest">
                                <asp:TextBox ID="txtStartDateFilter" placeholder="Start Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startdatepicker" />
                                <div class="input-group-append" data-target="#startdatepicker" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>
                        <div class="col-2 col-md-2" id="dvEndDate" runat="server">
                            <div class="input-group date datePicker" id="enddatepicker" data-target-input="nearest">
                                <asp:TextBox ID="txtEndDateFilter" placeholder="Start Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#enddatepicker" />
                                <div class="input-group-append" data-target="#enddatepicker" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>
                        <div class="col-2 col-md-2">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-sm btn-info" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-sm btn-secondary" OnClick="btnClear_Click" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col text-center">
                            <asp:Label runat="server" ID="lblErrorMsg" CssClass="error"></asp:Label>
                            <asp:Label ID="lblPopUpErrorMessage" runat="server" CssClass="error"></asp:Label>
                        </div>
                    </div>
                    <div id="divHiraricalGrid" runat="server" class="row">
                        <div class="col col-md">
                            <ig:WebHierarchicalDataGrid ID="whdgUserTransaction" runat="server" AutoGenerateColumns="false"
                                AutoGenerateBands="false" InitialExpandDepth="0" InitialDataBindDepth="0" Height="450"
                                Width="100%" DataKeyFields="UserTransactionLogId"
                                OnPageIndexChanged="whdgUserTransaction_PageIndexChanged" OnDataFiltering="whdgUserTransaction_DataFiltering" OnColumnSorted="whdgUserTransaction_ColumnSorted">
                                <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto" SlideOpenDuration="300" />
                                <Columns>
                                    <ig:BoundDataField DataFieldName="TransactionDate" Key="TransactionDate" HtmlEncode="false"
                                        DataFormatString="{0:MM/dd/yyyy hh:mm tt}" Width="20%">
                                        <Header Text="Transaction Date/Time" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="PlayerID" Key="PlayerID" HtmlEncode="false" Width="15%">
                                        <Header Text="Player ID" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Transaction" Key="Transaction" HtmlEncode="false" Width="30%">
                                        <Header Text="Transaction" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="UserId" Key="UserId" HtmlEncode="false" Width="15%">
                                        <Header Text="User ID" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" HtmlEncode="false" Width="20%">
                                        <Header Text="Property" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField CssClass="hiddencol" DataFieldName="UserTransactionLogId" Key="UserTransactionLogId" Width="0%">
                                        <Header />
                                    </ig:BoundDataField>
                                </Columns>
                                <%-- <Bands>
                <ig:Band DataKeyFields="UserTransactionLogDetailsId" Key="UserTransactionLogDetailsId" DataMember="Transactions" AutoGenerateColumns="false" Width="99.5%">
                    <Columns>
                        <ig:BoundDataField Key="From" DataFieldName="From" Header-Text="Value Before"
                            Width="25%">
                            <Header Text="Value Before" CssClass="grid-header"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="To" DataFieldName="To" Hidden="false">
                            <Header Text="Value After" CssClass="grid-header" />
                        </ig:BoundDataField>
                        <ig:BoundDataField Key="ApprovedBy" DataFieldName="ApprovedBy" Hidden="false">
                            <Header Text="Approved By" CssClass="grid-header" />
                        </ig:BoundDataField>
                    </Columns>
                </ig:Band>
            </Bands>--%>
                                <Behaviors>
                                    <ig:Sorting EnableInheritance="false">
                                    </ig:Sorting>
                                    <ig:Filtering EnableInheritance="false">
                                    </ig:Filtering>
                                    <ig:Paging EnableInheritance="false" QuickPages="5" PagerMode="NumericFirstLast" PageSize="15">
                                    </ig:Paging>
                                </Behaviors>
                            </ig:WebHierarchicalDataGrid>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $('tr td .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
