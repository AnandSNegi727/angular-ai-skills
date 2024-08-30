<%@ Page Language="C#" EnableEventValidation="false" EnableViewStateMac="false" AutoEventWireup="true" CodeBehind="DashboardPlayerTransaction.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashboardPlayerTransaction" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>


    <script type="text/javascript">
        function StopParent() {
            //parent.IdStopTimer.click();
        }
        function ShowNonCompModal(title) {
            $("#ViewDetailModalNonComp .modal-title").html(title);
            $("#ViewDetailModalNonComp").modal({ backdrop: 'static', keyboard: false });
        }

        function HideNonCompModal() {
            $('#ViewDetailModalNonComp').modal('hide');
        }
        function ShowCompModal(title) {
            $("#ViewDetailModalComp .modal-title").html(title);
            $("#ViewDetailModalComp").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowCompModalPopup(popupType, title) {
            if (popupType == "redeem") {
                $("#redeemCompModalPopup .modal-title").html(title);
                $("#redeemCompModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (popupType == "void") {
                $("#voidCompModalPopup .modal-title").html(title);
                $("#voidCompModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (popupType == 'alert') {
                $('#voidCompModalPopup').modal('hide');
                $('#redeemCompModalPopup').modal('hide');
            }
        }

        function HideCompModalPopup(popupType) {
            if (popupType == "redeem") {
                $('#redeemCompModalPopup').modal('hide');
            }
            else if (popupType == "void") {
                $('#voidCompModalPopup').modal('hide');
            }
            else if (popupType == 'alert') {
                $('#alertModalPopup').modal('hide');
            }
        }

        function reloadPlayerTransactions() {
            window.location.reload();
        }

        function HideCompModal() {
            $('#ViewDetailModalComp').modal('hide');
        }

        function formatedRedeemAmount(object) {
            var curSymbol = $.trim($("#hdnRedeemCurSymbol").val());
            if (curSymbol != ""
                && object.value.indexOf(curSymbol) < 0) {
                object.value = curSymbol + object.value;
            }
        }

        function allowOnlyDecimal(object, e) {
            var regex = new RegExp("^[0-9\.]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            e.preventDefault();
            return false;
        }

    </script>

</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
    <style type="text/css">
        .multiselect-container {
            width: 100% !important;
        }
    </style>
    <uc1:ucMessage runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <asp:UpdatePanel ID="updDashTransaction" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title">Player Transactions</h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>

                        <div class="card-body">
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnGetResult">
                                <div class="row ">
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <asp:UpdatePanel runat="server" ID="UpdatePanel1" CssClass="form-group">
                                            <ContentTemplate>
                                                <asp:Label runat="server" Text="<%$Resources:SELECT_CONSOLIDATED_BUCKET %>" Visible="false" />
                                                <asp:DropDownList ID="ddlBucketType" AutoPostBack="true" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlBucketType_SelectedIndexChanged" Width="100%" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:STATUS %>" Visible="false" />
                                        <asp:ListBox ID="lstStatus" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <asp:Label runat="server" Text="<%$Resources:PROPERTY %>" Visible="false" />
                                            <asp:ListBox ID="lstProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                            <asp:Button ID="OutletBtn" runat="server" OnClick="OutletBtn_Click" Style="display: none" />
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left ">
                                        <div class="btn-group btn-group-sm">
                                            <asp:Button ID="btnGetResult" runat="server" CssClass="btn btn-info" Text="Search" OnClick="btnGetResult_Click" ToolTip="<%$Resources:GetResultTooltip %>"></asp:Button>
                                            <button type="button" class="btn btn-secondary" onclick="toggleFilter('dvCollapseFilters','btnEarningSearchIcon')">
                                                <i id="btnEarningSearchIcon" class="fa fa-chevron-circle-right"></i>
                                            </button>
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="dvCollapseFilters" style="display: none;">
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <asp:UpdatePanel runat="server" ID="UpdatePanel2" CssClass="form-group">
                                            <ContentTemplate>
                                                <asp:Label runat="server" Text="<%$Resources:Outlet %>" Visible="false" />
                                                <asp:DropDownList ID="ddlOutlet" runat="server" CssClass="form-control form-control-sm searchable" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <asp:UpdatePanel runat="server" ID="UpdatePanel3" CssClass="form-group">
                                            <ContentTemplate>
                                                <asp:Label runat="server" Font-Size="Small" Style="font-weight: bold" Text="<%$Resources:DATE_RANGE %>" Visible="false"></asp:Label>
                                                <asp:DropDownList ID="ddlDateRange" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="false"></asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left" id="dvFromDate" runat="server" style="display: none;">
                                        <div class="form-group">
                                            <asp:Label runat="server" Text="<%$Resources:FROM_DATE %>" Visible="false" />
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" placeholder="<%$Resources:FROM_DATE %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left" id="dvToDate" runat="server" style="display: none;">
                                        <div class="form-group">
                                            <asp:Label runat="server" Text="<%$Resources:TO_DATE %>" Visible="false" />
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" placeholder="<%$Resources:TO_DATE %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="row">
                                <div class="form-group text-center">
                                    <asp:Label ID="lblSearchStatus" runat="server" ForeColor="Red" />
                                </div>
                            </div>

                            <div class="row">
                                <div id="CompGrid" runat="server" visible="false" class="w-100">
                                    <div id="dvGrid" class="table-responsive p-0 gridview">
                                        <asp:GridView runat="server" ID="playerTransactionsGrid_Comp" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="TransactionDateTime" Height="100%" Width="100%" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys" OnSelectedIndexChanged="OnSelectedIndexChanged" OnPageIndexChanged="playerTransactionsGrid_Comp_PageIndexChanged" OnPageIndexChanging="playerTransactionsGrid_Comp_PageIndexChanging" AllowPaging="True" OnRowDataBound="playerTransactionsGrid_Comp_RowDataBound">
                                            <EmptyDataTemplate>
                                                <div class="text-center">
                                                    <label class="text-danger font-weight-bold"><%= Localize("NO_TRANS_AVAILABLE") %></label>
                                                </div>
                                            </EmptyDataTemplate>
                                            <Columns>
                                                <asp:TemplateField Visible="false">
                                                    <HeaderTemplate>
                                                        <div class="col text-center">
                                                            <%= Localize("TRANSACTION_ID") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkTransactionID" runat="server" ToolTip='<%# Eval("TransactionID")%>' Text='<%# DataBinder.Eval(Container.DataItem, "TransactionID").ToString()%>' />
                                                        <asp:Label ID="lblTransactionID" runat="server"
                                                            ToolTip='<%# Eval("TransactionID")%>' Visible="false">
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionID").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("TRANSACTION_DATETIME") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkTransactionDateTime" runat="server" ToolTip='<%# Eval("TransactionDateTime")%>' Text='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>' CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnViewDetail_Click" />
                                                        <asp:Label ID="lblTransactionDateTime" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>' Visible="false">
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("Bucket") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Bucket").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Bucket").ToString().Length > 18 ? DataBinder.Eval(Container.DataItem, "Bucket").ToString().Substring(0,15) + "..." : DataBinder.Eval(Container.DataItem, "Bucket")%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("PROPERTY") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProperty" runat="server" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "Property").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Property").ToString().Length > 15 ?  DataBinder.Eval(Container.DataItem, "Property").ToString().Substring(0,15)+ "..." : DataBinder.Eval(Container.DataItem, "Property").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="col text-center" title="<%= Globalize("AssetNumberMessage") %>">
                                                            <%= Localize("OUTLET_EGM") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOutlet" runat="server" Font-Size="Small" ToolTip='<%#DataBinder.Eval(Container.DataItem,"Outlet") != null ? DataBinder.Eval(Container.DataItem, "Outlet").ToString(): "N/A"%>'>
                                    <%#DataBinder.Eval(Container.DataItem,"Outlet") != null ? DataBinder.Eval(Container.DataItem, "Outlet").ToString().Length > 15 ? DataBinder.Eval(Container.DataItem, "Outlet").ToString().Substring(0,15) + "..." : DataBinder.Eval(Container.DataItem, "Outlet").ToString() : "N/A"%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("USER") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUserName" runat="server" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "UserName").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "UserName").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "UserName").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "UserName").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("ComporId") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "ApprovedBy").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "ApprovedBy").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "ApprovedBy").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "ApprovedBy").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("TRANSACTION_INITIATOR") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInitiatorStatus" ToolTip='<%# DataBinder.Eval(Container.DataItem, "TransactionType").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionType").ToString().Length > 20 ? DataBinder.Eval(Container.DataItem, "TransactionType").ToString().Substring(0,20) + "..." : DataBinder.Eval(Container.DataItem, "TransactionType").ToString()%>
                                                        </asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("STATUS") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblTransType" ToolTip='<%# DataBinder.Eval(Container.DataItem, "TransactionType").ToString() ==  DataBinder.Eval(Container.DataItem, "Status").ToString() ? "N/A" : DataBinder.Eval(Container.DataItem, "Status").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionType").ToString() ==  DataBinder.Eval(Container.DataItem, "Status").ToString() ? "N/A" : DataBinder.Eval(Container.DataItem, "Status").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Status").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Status").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("COMP_VALUE_HEADER") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblActualCompValue"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("BUCKET_AMOUNT") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hdnCurrencySymbol"
                                                            Value='<%# DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString(): string.Empty %>'></asp:HiddenField>

                                                        <asp:HiddenField runat="server" ID="hdnCompAmount"
                                                            Value='<%# DataBinder.Eval(Container.DataItem, "CompAmount").ToString() != null ? DataBinder.Eval(Container.DataItem, "CompAmount").ToString(): "0" %>'></asp:HiddenField>

                                                        <asp:HiddenField runat="server" ID="hdnDataPrecision"
                                                            Value='<%# DataBinder.Eval(Container.DataItem, "DataPrecision").ToString() != null ? DataBinder.Eval(Container.DataItem, "DataPrecision").ToString(): "0" %>'></asp:HiddenField>

                                                        <asp:HiddenField runat="server" ID="hdnInterfaceName"
                                                            Value='<%# DataBinder.Eval(Container.DataItem, "InterfaceName").ToString() != null ? DataBinder.Eval(Container.DataItem, "InterfaceName").ToString(): string.Empty %>'></asp:HiddenField>

                                                        <asp:Label runat="server" ID="lblCompValue" ToolTip='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "CompAmount")) >= 0 ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) +  DataBinder.Eval(Container.DataItem, "CompAmount").ToString() : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "CompAmount"))*-1).ToString() + ")" %>'>
                                    <%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "CompAmount")) >= 0 ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (DataBinder.Eval(Container.DataItem, "CompAmount").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "CompAmount").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "CompAmount").ToString()) : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + ((Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "CompAmount"))* -1).ToString().Length > 10 ? (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "CompAmount"))*-1).ToString().Substring(0,10) + "..." : (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "CompAmount"))*-1).ToString()) + ")" %>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        <div>
                                                            <%= Localize("ACTION_HEADER") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <div class="text-center py-0 align-middle">
                                                            <div class="btn-group btn-group-sm">
                                                                <asp:LinkButton ID="lnkRedeem" CssClass="btn btn-info" runat="server" ToolTip='Redeem' Text='Redeem' CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnRedeemComp_Click" />
                                                                <asp:LinkButton ID="lnkVoid" CssClass="btn btn-danger" runat="server" ToolTip='Void' Text='Void' CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnVoidComp_Click" />
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div id="NonCompGrid" runat="server" visible="false" class="w-100">
                                    <div class="table-responsive p-0 gridview">
                                        <asp:GridView runat="server" BorderWidth="0" GridLines="None" ID="playerTransactionsGrid_NonComp" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                            PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                            DataKeyNames="TransactionDateTime " Height="100%" Width="100%" AllowPaging="True" OnSelectedIndexChanged="playerTransactionsGrid_NonComp_SelectedIndexChanged" OnRowDataBound="playerTransactionsGrid_NonComp_RowDataBound"
                                            OnPageIndexChanged="playerTransactionsGrid_NonComp_PageIndexChanged" OnPageIndexChanging="playerTransactionsGrid_NonComp_PageIndexChanging"
                                            CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys">
                                            <EmptyDataTemplate>
                                                <div class="text-center">
                                                    <label class="text-danger font-weight-bold"><%= Localize("NO_TRANS_AVAILABLE") %></label>
                                                </div>
                                            </EmptyDataTemplate>
                                            <Columns>
                                                <asp:TemplateField Visible="false">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("TRANSACTION_ID") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblTransID" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "TransactionID").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionID").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="false">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("INTERFACE_NAME") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" Font-Size="Small" ID="lblInterfaceName" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "InterfaceName").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "InterfaceName").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("TRANSACTION_DATETIME") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkTransactionDateTime" runat="server" ToolTip='<%# Eval("TransactionDateTime")%>' Text='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>' CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnViewDetail_Click" />
                                                        <asp:Label runat="server" ID="lblTransDateTime" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>' Visible="false">
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="12%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("BUCKET") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblBucket" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Bucket").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Bucket").ToString().Length > 20 ?  DataBinder.Eval(Container.DataItem, "Bucket").ToString().Substring(0,20) + "..." : DataBinder.Eval(Container.DataItem, "Bucket").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("PROPERTY") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblProperty" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Property").ToString() %>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Property").ToString().Length > 15 ? DataBinder.Eval(Container.DataItem, "Property").ToString().Substring(0,15) + "..." : DataBinder.Eval(Container.DataItem, "Property").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="text-center" title="<%= Globalize("AssetNumberMessage") %>">
                                                            <%= Localize("OUTLET_EGM") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblOutlet" ToolTip='<%#DataBinder.Eval(Container.DataItem, "Outlet") != null ? DataBinder.Eval(Container.DataItem, "Outlet").ToString() : "N/A" %>'>
                                    <%#DataBinder.Eval(Container.DataItem, "Outlet") != null ? DataBinder.Eval(Container.DataItem, "Outlet").ToString().Length > 15 ? DataBinder.Eval(Container.DataItem, "Outlet").ToString().Substring(0,15) + "..." : DataBinder.Eval(Container.DataItem, "Outlet").ToString() : "N/A"%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="7%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("USER") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblUser" ToolTip='<%# DataBinder.Eval(Container.DataItem, "UserName").ToString() %>'>
                                    <%# DataBinder.Eval(Container.DataItem, "UserName").ToString().Length > 10 ?  DataBinder.Eval(Container.DataItem, "UserName").ToString().Substring(0,10)+ "..." :  DataBinder.Eval(Container.DataItem, "UserName").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("ComporId") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblApprovedBy" ToolTip='<%# DataBinder.Eval(Container.DataItem, "ApprovedBy").ToString() %>'>
                                    <%# DataBinder.Eval(Container.DataItem, "ApprovedBy").ToString().Length > 10 ?  DataBinder.Eval(Container.DataItem, "ApprovedBy").ToString().Substring(0,10)+ "..." :  DataBinder.Eval(Container.DataItem, "ApprovedBy").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("TRANSACTION_INITIATOR") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInitiatorStatus" ToolTip='<%# DataBinder.Eval(Container.DataItem, "TransactionType").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionType").ToString().Length > 20 ? DataBinder.Eval(Container.DataItem, "TransactionType").ToString().Substring(0,20) + "..." : DataBinder.Eval(Container.DataItem, "TransactionType").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="7%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("STATUS") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblStatus" ToolTip='<%#DataBinder.Eval(Container.DataItem, "TransactionType").ToString() ==  DataBinder.Eval(Container.DataItem, "Status").ToString() ? "N/A" :DataBinder.Eval(Container.DataItem, "Status").ToString() %>'>
                                    <%#DataBinder.Eval(Container.DataItem, "TransactionType").ToString() ==  DataBinder.Eval(Container.DataItem, "Status").ToString() ? "N/A" : DataBinder.Eval(Container.DataItem, "Status").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Status").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Status").ToString()%>
                                                        </asp:Label>
                                                        <asp:HiddenField ID="hdnInitiatorStatusId" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("AMOUNT") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblAmount" ToolTip='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount")) >= 0 ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) +  DataBinder.Eval(Container.DataItem, "Amount").ToString() : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString() + ")" %>'>
                                        <%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount")) >= 0 ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (DataBinder.Eval(Container.DataItem, "Amount").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Amount").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Amount").ToString()) : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + ((Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))* -1).ToString().Length > 10 ? (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString().Substring(0,10) + "..." : (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString()) + ")" %>            
                                                        </asp:Label>
                                                        <asp:HiddenField runat="server" ID="hdnCurrencySymbol"
                                                            Value='<%# DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString(): string.Empty %>'></asp:HiddenField>

                                                        <asp:HiddenField runat="server" ID="hdnCompAmount"
                                                            Value='<%# DataBinder.Eval(Container.DataItem, "Amount").ToString() != null ? DataBinder.Eval(Container.DataItem, "Amount").ToString(): "0" %>'></asp:HiddenField>

                                                        <asp:HiddenField runat="server" ID="hdnDataPrecision"
                                                            Value='<%# DataBinder.Eval(Container.DataItem, "DataPrecision").ToString() != null ? DataBinder.Eval(Container.DataItem, "DataPrecision").ToString(): "0" %>'></asp:HiddenField>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="9%">
                                                    <HeaderTemplate>
                                                        <div class="text-center">
                                                            <%= Localize("VALUE") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblValue"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField Visible="false">
                                                    <HeaderTemplate>
                                                        <div class=" text-center">
                                                            <%= Localize("GAMINGDATETIME") %>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblGamingDate" ToolTip='<%# DataBinder.Eval(Container.DataItem, "GamingDate").ToString() %>'>
                                    <%# DataBinder.Eval(Container.DataItem, "GamingDate").ToString().Length > 10 ?  DataBinder.Eval(Container.DataItem, "GamingDate").ToString().Substring(0,10) + "..." :  DataBinder.Eval(Container.DataItem, "GamingDate").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        Action
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <div class="text-center py-0 align-middle">
                                                            <div class="btn-group btn-group-sm">
                                                                <asp:LinkButton ID="lnkRedeem" CssClass="btn btn-info" runat="server" ToolTip='Redeem' Text='Redeem' CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnRedeemComp_Click" />
                                                                <asp:LinkButton ID="lnkVoid" CssClass="btn btn-danger" runat="server" ToolTip='Void' Text='Void' CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnVoidComp_Click" />
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                            <div class="row pt-2" style="display: none;">
                                <div class="col-12">
                                    <asp:Button ID="btnViewDetail" Font-Size="Small" Text="<%$Resources:VIEW_DETAIL %>" Width="200px" CssClass="btn btn-success" Style="margin-left: 30px;" runat="server" OnClick="btnViewDetail_Click" />
                                    <asp:Button ID="btnRedeem" Font-Size="Small" Text="<%$Resources:REDEEM %>" Width="200px" CssClass="btn btn-success" Enabled="false" Style="margin-left: 20px;" runat="server" OnClick="btnRedeemComp_Click" />
                                    <asp:Button ID="btnVoid" Font-Size="Small" Text="<%$Resources:VOID %>" Width="200px" CssClass="btn btn-success" Enabled="false" Style="margin-left: 20px;" runat="server" OnClick="btnVoidComp_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="bootstrap-iso">
                <div class="container-fluid">

                    <%--Modal for View Detail button Non Comp--%>
                    <div id="ViewDetailModalNonComp" class="modal fade" role="dialog">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>

                                <asp:UpdatePanel runat="server" ID="upNonCompModal" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div class="row">
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblTransactionType" runat="server" Text="<%$Resources:TRANSACTION_TYPE %>"></asp:Label>
                                                        <asp:TextBox ID="txtTransactionType" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblTransactionDate" runat="server" Text="<%$Resources:TRANSACTION_DATE %>"></asp:Label>
                                                        <asp:TextBox ID="txtTransactionDate" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="Label1" runat="server" Text="<%$Resources:AMOUNT_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtAmount" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="Label2" runat="server" ToolTip="For Oasis Versions below 15.2 Asset Number will display SlotMastID" Text="<%$Resources:OUTLET_EGM_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtOutlet" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="Label3" runat="server" Text="<%$Resources:GAMINGDATE_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtGamingDate" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="Label4" runat="server" Text="<%$Resources:PROPERTYNAME_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtProperty" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>

                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblBucketView" runat="server" Text="<%$Resources:BUCKET_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtBucketView" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblExternalUser" runat="server" Text="<%$Resources:ExternalUser %>"></asp:Label>
                                                        <asp:TextBox ID="txtExternalUser" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblComment" runat="server" Text="<%$Resources:COMMENT_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtComment" ReadOnly="true" CssClass="form-control form-control-sm" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-6 col-sm-6 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblReason" runat="server" Text="<%$Resources:REASON_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtReason" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <div class="form-group">
                                                    <asp:Label ID="lblUser" runat="server" Text="<%$Resources:USER_NAME %>"></asp:Label>
                                                    <asp:TextBox ID="txtUserName" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <div class="form-group">
                                                    
                                                </div>
                                            </div>
                                          </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <%--Modal for View Detail button Comp modal-dialog-scrollable--%>

                    <div id="ViewDetailModalComp" class="modal fade">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header alert-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="upCompModal" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">

                                            <div class="row">
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblOutletType_Comp" runat="server" Text="<%$Resources:OUTLET_TYPE_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtOutletType_Comp" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblCompItem" runat="server" Text="<%$Resources:COMP_ITEM_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtCompItem" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="Label5" runat="server" Text="<%$Resources:STATUS_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtStatus" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblIssueDate" runat="server" Text="<%$Resources:ISSUED_DATE %>"></asp:Label>
                                                        <asp:TextBox ID="txtIssuedDate" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblIssuedAmount" runat="server" Text="<%$Resources:ISSUED_AMOUNT %>"></asp:Label>
                                                        <div class="input-group">
                                                            <div class="input-group-prepend">
                                                                <asp:Label ID="lblActualIssuedAmount" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                            </div>
                                                            <asp:TextBox ID="txtIssuedAmount" ReadOnly="true" CssClass="form-control form-control-sm text-align-right left-radius" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblIssuedy" runat="server" Text="<%$Resources:ISSUED_BY %>"></asp:Label>
                                                        <asp:TextBox ID="txtIssuedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblRedeemedDate" runat="server" Text="<%$Resources:REDEEMED_DATE%>"></asp:Label>
                                                        <asp:TextBox ID="txtRedeemedDate" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblRedeemedAmount" runat="server" Text="<%$Resources:REDEEMED_AMOUNT %>"></asp:Label>
                                                        <div class="input-group">
                                                            <div class="input-group-prepend">
                                                                <asp:Label ID="lblActualRedeemedAmount" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                            </div>
                                                            <asp:TextBox ID="txtRedeemedAmount" ReadOnly="true" CssClass="form-control form-control-sm text-align-right left-radius" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblRedeemedBy" runat="server" Text="<%$Resources:REDEEMED_BY %>"></asp:Label>
                                                        <asp:TextBox ID="txtRedeemedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblProperty_Comp" runat="server" Text="<%$Resources:PROPERTY_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtProperty_Comp" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblCompRemaining" runat="server" Text="<%$Resources:COMP_REMAINING %>"></asp:Label>
                                                        <div class="input-group">
                                                            <div class="input-group-prepend">
                                                                <asp:Label ID="lblActualCompRemaining" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                            </div>
                                                            <asp:TextBox ID="txtCompRemaining" ReadOnly="true" CssClass="form-control form-control-sm text-align-right left-radius" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblOutletName_Comp" runat="server" Text="<%$Resources:OUTLET_EGM_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtOutletName_Comp" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblExpirationDate" runat="server" Text="<%$Resources:EXPIRATION_DATE %>"></asp:Label>
                                                        <asp:TextBox ID="txtExpirationDate" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="Label6" runat="server" Text="<%$Resources:COMP_VALUE %>"></asp:Label>
                                                        <asp:TextBox ID="txtCompValue" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblCostToPlayer" runat="server" Text="<%$Resources:COST_TO_PLAYER %>"></asp:Label>
                                                        <div class="input-group">
                                                            <div class="input-group-prepend">
                                                                <asp:Label ID="lblActualCostToPlayer" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                            </div>
                                                            <asp:TextBox ID="txtCostToPlayer" ReadOnly="true" CssClass="form-control form-control-sm text-align-right left-radius" runat="server"></asp:TextBox>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblVoidedBy" runat="server" Text="<%$Resources:VOIDED_BY %>"></asp:Label>
                                                        <asp:TextBox ID="txtVoidedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblVoidedDate" runat="server" Text="<%$Resources:VOIDED_DATE %>"></asp:Label>
                                                        <asp:TextBox ID="txtVoidedDate" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblReason_Comp" runat="server" Text="<%$Resources:REASON_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtReason_Comp" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblCompNumber" runat="server" Text="<%$Resources:COMP_NUMBER %>"></asp:Label>
                                                        <asp:TextBox ID="txtCompNumber" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblExternalIssuedBy" runat="server" Text="<%$Resources:ExternalIssuedBy %>"></asp:Label>
                                                        <asp:TextBox ID="txtExternalIssuedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblExternalRedeemedBy" runat="server" Text="<%$Resources:ExternalRedeemedBy %>"></asp:Label>
                                                        <asp:TextBox ID="txtExternalRedeemedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblComments_Comp" runat="server" Text="<%$Resources:COMMENT_COLON %>"></asp:Label>
                                                        <asp:TextBox ID="txtComments_Comp" ReadOnly="true" CssClass="form-control form-control-sm" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-4 text-left">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblExternalVoidedBy" runat="server" Text="<%$Resources:ExternalVoidedBy %>"></asp:Label>
                                                        <asp:TextBox ID="txtExternalVoidedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <%-- Model for redeem comp --%>

                    <div id="redeemCompModalPopup" class="modal fade">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header  bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="pnlRedeemCompModalPopup" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div class="row">
                                                <asp:Panel ID="redeemcomp" runat="server" Width="75%" Height="100%" Style="margin-left: 50px;">
                                                    <div>
                                                        <input type="hidden" id="hdnTransactionID" runat="server" />
                                                        <input type="hidden" id="hdnRedeemCompItem" runat="server" />
                                                        <asp:Label ID="lblRedeemCompItem" runat="server"></asp:Label>
                                                    </div>
                                                    <table class="grid width-auto" style="margin-top: 30px; width: 100%">
                                                        <tr>
                                                            <td style="width: 150px;">
                                                                <%=Localize("LBL_COST_TO_PLAYER") %>
                                                            </td>
                                                            <td>

                                                                <div class="input-group">
                                                                    <div class="input-group-prepend">
                                                                        <asp:Label ID="lblActualIssueCompValue" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                                    </div>
                                                                    <asp:TextBox ID="txtrCompValue" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" Enabled="false"></asp:TextBox>
                                                                </div>
                                                                <input type="hidden" id="hdnRedeemCurSymbol" runat="server" />
                                                                <input type="hidden" id="hdnRedeemDataPrecision" runat="server" />
                                                                <input type="hidden" id="hdnRedeemCompValue" runat="server" />
                                                                <input type="hidden" id="hdnRedeemNumericCurrency" runat="server" />
                                                                <input type="hidden" id="hdnRedeemCoversionRate" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px; padding-top: 20px;">
                                                                <%=Localize("LBL_AMOUNT_TO_REDEEM") %>
                                                            </td>
                                                            <td style="padding-top: 20px;">
                                                                <div class="input-group">
                                                                    <div class="input-group-prepend">
                                                                        <asp:Label ID="lblActualAmountToRedeem" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                                    </div>
                                                                    <asp:TextBox ID="txtAmounttoRedeem" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" MaxLength="10" onfocusout="return formatedRedeemAmount(this);"
                                                                        onpaste="return allowOnlyDecimal(this,event);" onkeypress="return allowOnlyDecimal(this,event);" onkeyup="return ValidateDeciamlScale(this);" onchange="return ActualAmountToRedeem(this);"></asp:TextBox>
                                                                </div>

                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <div align="left" style="padding-top: 5px">
                                                        <asp:Label ID="lblRedeemError" runat="server" ForeColor="Red">
                                                        </asp:Label>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:Button ID="btnRedeemCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                                            <asp:Button ID="btnRedeemOK" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnRedeemOK_Click" Text="<%$Resources:LBL_REDEEM_OK %>" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <%-- Model for void comp --%>
                    <div id="voidCompModalPopup" class="modal fade">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="pnlVoidCompModalPopup" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div class="row">
                                                <asp:Panel ID="pnlVoidInfo" runat="server" Width="75%" Style="margin-left: 50px;">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <input type="hidden" id="lblTransStatusType" runat="server" />
                                                                <input type="hidden" id="hdnVoidTransactionId" runat="server" />
                                                                <input type="hidden" id="hdnVoidCompValue" runat="server" />
                                                                <input type="hidden" id="hdnNonComp" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblCompDesc" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>

                                                    </table>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlPopupValidation" runat="server" Width="100%" Style="margin-left: 50px; margin-top: 20px;" Visible="false">
                                                    <table style="vertical-align: top; margin: 0 auto; width: 100%"
                                                        border="0">
                                                        <tr id="trPassword" runat="server" visible="false">
                                                            <td style="vertical-align: top; min-height: 40px;">
                                                                <%=Localize("LBL_PASSWORD_COLON") %>
                                                            </td>
                                                            <td style="vertical-align: top; min-height: 40px; padding-bottom: 15px;">
                                                                <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="300px" TextMode="Password"></asp:TextBox>
                                                                <asp:Label ID="PasswordRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                                            </td>
                                                        </tr>

                                                        <tr id="trReason" runat="server" visible="false">
                                                            <td style="vertical-align: top; min-height: 40px;">
                                                                <%=Localize("REASON_COLON") %>
                                                            </td>
                                                            <td style="vertical-align: top; min-height: 40px; padding-bottom: 15px;">
                                                                <asp:DropDownList ID="ddlReason" runat="server" Width="300px" Height="28" DataTextField="Reason"
                                                                    DataValueField="ID">
                                                                </asp:DropDownList>
                                                                <asp:Label ID="ReasonRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                                            </td>
                                                        </tr>

                                                        <tr id="trComment" runat="server" visible="false">
                                                            <td style="vertical-align: top;">
                                                                <%=Localize("COMMENT_COLON") %>
                                                            </td>
                                                            <td style="vertical-align: top; padding-bottom: 15px;">
                                                                <asp:TextBox ID="TxtAuthComment" runat="server" Width="300px" TextMode="MultiLine" Height="70px"></asp:TextBox>
                                                                <asp:Label ID="CommentRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                                            </td>
                                                        </tr>

                                                    </table>
                                                </asp:Panel>
                                            </div>
                                            <div class="row pt-2" style="padding-left: 40px;">
                                                <div class="col text-danger">
                                                    <asp:Label ID="lblVoidError" runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:Button ID="btnVoidCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                                            <asp:Button ID="btnVoidOK" CssClass="btn btn-sm btn-info" runat="server" OnClick="BtnVoidOK_Click" UseSubmitBehavior="False" Text="<%$Resources:VOID %>" OnClientClick="showLoadButton();" />
                                            <button class="btn btn-success w-auto h-auto" id="authorizing" style="display: none;" disabled>
                                                <span class="spinner-border spinner-border-sm"></span>
                                                <%=Localize("VOID") %>
                                            </button>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <%-- Alert model popup --%>
                    <div id="alertModalPopup" class="modal fade" role="dialog">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h6 class="modal-title"></h6>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="UpdateAlertModelPopup" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div style="margin-left: 10px; text-align: center;">
                                                <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
                                            </div>
                                            <div style="text-align: center; padding-top: 25px;">
                                                <asp:Button ID="btnStatusOk" runat="server" class="btn btn-info" Text="OK"
                                                    OnClientClick="reloadPlayerTransactions();" Width="60px" />
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                    <asp:UpdatePanel runat="server" ID="upAlertMessage">
                        <ContentTemplate>
                            <uc1:ucMessage ID="ucAlert" runat="server" OnProceed="ucAlertProceed_Click" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>

            <asp:UpdateProgress ID="updateProgress" runat="server">
                <ProgressTemplate>
                    <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                        <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>

        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">
        var hidePropertyDropdown = false;
        function showLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("btnVoidOK").style.display = "none";
        }

        function RenderDatePicker() {
            $("#startDate").datepicker({
                format: 'mm/dd/yyyy',
                autoclose: true
            }).on('clearDate', function (selected) {
                $('#endDate').datepicker('setStartDate', null);
            });

            $("#endDate").datepicker({
                format: 'mm/dd/yyyy',
                autoclose: true
            }).on('clearDate', function (selected) {
                $('#startDate').datepicker('setEndDate', null);
            });

            var startDate = $("#txtStartDate").val();
            if (startDate != undefined && startDate != '') {
                var selectedStartDate = startDate.split('-').reverse().join('/');
                var newDate = new Date(selectedStartDate);
                newDate.setDate(newDate.getDate() + 1)
            }

            var endDate = $("#txtEndDate").val();
            if (endDate != undefined && endDate != '') {
                var selectedEndDate = endDate.split('-').reverse().join('/');
                var newDate = new Date(selectedEndDate);
                newDate.setDate(newDate.getDate() - 1)
            }
        }

        $('.modal-dialog').draggable({
            handle: ".modal-header"
        });

        function DateRangeOnChnage() {
            $("#ddlDateRange").change(function () {
                $('#txtStartDate').val('');
                $('#txtEndDate').val('');
                $('#dvFromDate').hide();
                $('#dvToDate').hide();
                ShowdvDatesForCustomDateRange();
            });
        }

        function ShowdvDatesForCustomDateRange() {
            var selectedText = $.trim($("#ddlDateRange option:selected").text());
            var selectedVal = $.trim($("#ddlDateRange option:selected").val());
            if (selectedVal != "0" && selectedText == 'Custom') {
                $('#dvFromDate').show();
                $('#dvToDate').show();
            }
        }

        function RenderMultiSelectDropDown() {
            $('#<%=lstStatus.ClientID%>').multiselect({
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                nonSelectedText: '<%=Localize("NoneSelectedStatus") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllStatusSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });


            $('#<%=lstProperty.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left property-class',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                nonSelectedText: '<%=Localize("NoneSelectedProperty") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllPropertySelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });

            $('.property-class').click(function (e) {
                hidePropertyDropdown = true;
                $('#<%=btnGetResult.ClientID%>').prop("disabled", true);
                $(this).next('.dropdown-menu').show();
                e.stopPropagation();
            })

            $('.property-class').next('.dropdown-menu').mouseleave(function () {
                t = setTimeout(function () {
                    hidePropertyDropdown = true;
                }, 100);
            })

            $("html").click(function () {
                if (hidePropertyDropdown) {
                    hidePropertyDropdown = false;
                    $('.dropdown-menu').hide();
                    $('#<%=OutletBtn.ClientID%>').click();
                }
            });
        }

        function SetMultiselectDropdown() {
            $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
            $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
        }

        function ActualAmountToRedeem(e) {
            if ($("#lblActualIssueCompValue").length > 0 && $("#lblActualIssueCompValue").text().length > 0 && e.value.length > 0 && e.value != ".") {
                var numericCurrencySymbol = $.trim($("#hdnRedeemNumericCurrency").val());
                var numericDataPrecision = $.trim($("#hdnRedeemDataPrecision").val());
                var numericCoversionRate = $.trim($("#hdnRedeemCoversionRate").val());
                var amount = parseFloat(e.value) * parseFloat(numericCoversionRate);
                var param = "{'currency': '" + numericCurrencySymbol + "','amount': '" + amount + "','precision': '" + numericDataPrecision + "'}";
                try {
                    $.ajax({
                        type: "POST",
                        url: 'DashboardPlayerTransaction.aspx/GetFormattedAmount',
                        data: param,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.d != null) {
                                $('#lblActualAmountToRedeem').text(data.d);
                            }
                        }
                    });
                }
                catch (e) {
                }
            }
        }

        $(document).ready(function () {
            DateRangeOnChnage();
            RenderMultiSelectDropDown();
            SetMultiselectDropdown();
            $("#<%=lstStatus.ClientID%>").multiselect('updateButtonText');
            $("#<%=lstProperty.ClientID%>").multiselect('updateButtonText');
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                DateRangeOnChnage();
                ShowdvDatesForCustomDateRange();
                RenderMultiSelectDropDown();
                SetMultiselectDropdown();

            });
        });

    </script>


</asp:Content>
