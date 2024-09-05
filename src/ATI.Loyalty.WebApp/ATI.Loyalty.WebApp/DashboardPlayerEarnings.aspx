<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashboardPlayerEarnings.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashboardPlayerEarnings" MaintainScrollPositionOnPostback="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <script type="text/javascript">
        function StopParent() {
            //parent.IdStopTimer.click();
        }

        function ToggleGridPanel(id) {
            var el = $("#tr" + id);
            var current = el.css('display')
            if (current == 'none') {
                el.show();
                $("#iExpndCllpse" + id).removeClass('fa fa-caret-right');
                $("#iExpndCllpse" + id).addClass('fa fa-caret-down');
            } else {
                el.hide();
                $("#iExpndCllpse" + id).removeClass('fa fa-caret-down');
                $("#iExpndCllpse" + id).addClass('fa fa-caret-right');
            }
            return false;
        }

        function ShowEarningDetailsModal() {
            $("#ViewEarningDetailsModal .modal-title").html('<%= Localize("Details") %>');
            $("#ViewEarningDetailsModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideEarningDetailsModal() {
            $('#ViewEarningDetailsModal').modal('hide');
        }

        function ShowAdjustmentDetailsModal() {
            $("#ViewAdjustmentDetailsModal .modal-title").html('<%= Localize("Details") %>');
            $("#ViewAdjustmentDetailsModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideAdjustmentDetailsModal() {
            $('#ViewAdjustmentDetailsModal').modal('hide');
        }

    </script>

</asp:Content>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
    <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">
                        <asp:Label ID="lblTitle" runat="server" />
                    </h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <asp:UpdatePanel ID="updEarningTransaction" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnGetResult">
                                <div class="row">
                                    <div class="col-3 col-md-3 col-sm-3 text-left" id="dvBucket" runat="server">
                                        <asp:Label runat="server" Style="font-weight: bold" Font-Size="Small" Text="<%$Resources:SelectBucketLabel %>" Visible="false" />
                                        <asp:DropDownList ID="ddlBucketType" AutoPostBack="true" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlBucketType_SelectedIndexChanged" />
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable" />
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <asp:DropDownList ID="ddlTransactionType" runat="server" CssClass="form-control form-control-sm searchable" />
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="btn-group btn-group-sm">
                                            <asp:Button ID="btnGetResult" runat="server" CssClass="btn btn-info" Text="Search" OnClick="btnGetResult_Click"></asp:Button>
                                            <button type="button" class="btn btn-secondary" onclick="toggleFilter('collapseFilters','btnEarningSearchIcon')">
                                                <i id="btnEarningSearchIcon" class="fa fa-chevron-circle-right"></i>
                                            </button>
                                        </div>
                                    </div>
                                </div>

                                <div class="row" id="collapseFilters" style="display:none;">
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <asp:DropDownList ID="ddlRewardRule" runat="server" CssClass="form-control form-control-sm searchable" />
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" placeholder="<%$Resources:FromDateLabel %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" placeholder="<%$Resources:ToDateLabel %>" class="form-control form-control-sm datetimepicker-input" runat="server" autocomplete="off" MaxLength="10" data-target="#endDate" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </asp:Panel>

                            <div class="row">
                                <div class="col-12 text-center">
                                    <asp:Label ID="lblSearchStatus" runat="server" ForeColor="Red" />
                                </div>
                            </div>

                            <div id="EarningGrid" runat="server" class="row">
                                <div id="dvGrid" class="col overflow-auto gridview">
                                    <asp:GridView runat="server" ID="gvPlayerEarning" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="GamingDate" Height="100%" Width="100%" OnPageIndexChanged="gvPlayerEarning_PageIndexChanged" OnPageIndexChanging="gvPlayerEarning_PageIndexChanging" AllowPaging="True" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys" OnRowDataBound="gvPlayerEarning_RowDataBound">
                                        <EmptyDataTemplate>
                                            <div class="text-center">
                                                <label class="text-danger font-weight-bold"><%= Localize("NoEarningsAvailableMessage") %></label>
                                            </div>
                                        </EmptyDataTemplate>
                                        <Columns>
                                            <asp:TemplateField HeaderStyle-Width="50%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                                <HeaderTemplate>
                                                    <div>
                                                        <%= Localize("GamingDateLabel") %>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblGamingDate" runat="server"
                                                        ToolTip='<%# FormatGamingDate(Eval("GamingDate"))%>'>
                                                    <button id='btnExpndCllpse<%# Eval("GamingDate").ToString().Split(' ')[0].Replace('/','-') %>' class="btn h-auto w-auto" style="padding:0px; padding-right: 4px;" onclick="return ToggleGridPanel('<%# Eval("GamingDate").ToString().Split(' ')[0].Replace('/','-') %>')">
                                                        <i id='iExpndCllpse<%# Eval("GamingDate").ToString().Split(' ')[0].Replace('/','-') %>' class="fa fa-caret-right" style="margin-bottom:6px;"></i>
                                                    </button>
                                                    <%# FormatGamingDate(Eval("GamingDate"))%>
                                                    </asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="50%">
                                                <HeaderTemplate>
                                                    <div>
                                                        <asp:Label ID="lblHeaderName" runat="server" Text="<%$ Resources: BucketAmountLabel %>"></asp:Label>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBucketAmount" runat="server" ToolTip='<%# FormatAmount(Eval("Amount"), Eval("CurrencySymbol"), Eval("DataPrecision"))%>'>
                                                        <%# FormatAmount(Eval("Amount"), Eval("CurrencySymbol"), Eval("DataPrecision"))%>
                                                        <%# AddChildGridRow(Eval("GamingDate")) %>
                                                        <asp:GridView runat="server" ID="gvPlayerTransactions" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="GamingDate,TransactionID" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys" OnSelectedIndexChanged="gvPlayerTransactions_SelectedIndexChanged" OnPageIndexChanged="gvPlayerTransactions_PageIndexChanged" OnPageIndexChanging="gvPlayerTransactions_PageIndexChanging" AllowPaging="True" OnRowDataBound="gvPlayerTransactions_RowDataBound">
                                                            <EmptyDataTemplate>
                                                                <div class="text-center">
                                                                    <label class="text-danger font-weight-bold"><%= Localize("NoTransAvailableMessage") %></label>
                                                                </div>
                                                            </EmptyDataTemplate>
                                                            <Columns>
                                                                <asp:TemplateField Visible="false">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("GamingDateLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>

                                                                        <asp:Label ID="lblTransGamingDay" runat="server" Visible="false" Text='<%# Eval("GamingDate").ToString()%>'>
                                                                        <%# Eval("GamingDate").ToString()%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField Visible="false">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("TransactionIdLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTransID" runat="server" Text='<%# Eval("TransactionID").ToString()%>'>
                                                                        <%# Eval("TransactionID").ToString()%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("DateTimeLabel") %>
                                                                        </div>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTransDateTime" runat="server" ToolTip='<%# FormatDateTime(Eval("TransactionDTO"))%>' Visible="false">
                                                                        <%# FormatDateTime(Eval("TransactionDTO"))%>
                                                                        </asp:Label>
                                                                        <asp:LinkButton ID="lnkTransGamingDate" runat="server" ToolTip='<%# FormatDateTime(Eval("TransactionDTO")) %>' Text='<%# FormatDateTime(Eval("TransactionDTO"))%>' CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnViewDetail_Click" />

                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("PropertyLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblProperty" runat="server"
                                                                            ToolTip='<%# Eval("Property") ?? "NA"%>'>
                                                                    <%# CheckLength(Eval("Property")) ?? "NA"%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <div>
                                                                                <%= Localize("BucketLabel") %>
                                                                            </div>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblBucket" runat="server"
                                                                            ToolTip='<%# Eval("Bucket")%>'>
                                                                    <%# CheckLength(Eval("Bucket"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>

                                                                        <div>
                                                                            <%= Localize("TransactionTypeLabel") %>
                                                                        </div>

                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblType" runat="server"
                                                                            ToolTip='<%# Eval("TransactionInitiator") ?? Eval("TransactionType")%>'>
                                                                    <%# Eval("TransactionInitiator") ?? Eval("TransactionType")%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>

                                                                        <div>
                                                                            <%= Localize("Action") %>
                                                                        </div>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAction" runat="server" ToolTip='<%# Eval("Action") ?? Eval("Action")%>' Text='<%# Eval("Action") ?? Eval("Action")%>'>
                                                                   
                                                                        </asp:Label>
                                                                        <asp:HiddenField ID="hdnIsRatingFailure" Value='<%# Eval("IsRatingFailure") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("AmountLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAmount" runat="server" ToolTip='<%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>'>
                                                                    <%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("RewardRuleLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblRuleName" runat="server" ToolTip='<%# Eval("RuleName") ?? "NA"%>'>
                                                                    <%# CheckLength(Eval("RuleName"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <%--Modal for View Earning Details--%>
                            <div id="ViewEarningDetailsModal" class="modal fade" role="dialog">
                                <div class="modal-dialog modal-lg">
                                    <div class="modal-content">
                                        <div class="modal-header bg-info">
                                            <h4 class="modal-title"></h4>
                                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                <span aria-hidden="true">&times;</span>
                                            </button>
                                        </div>
                                        <asp:UpdatePanel runat="server" ID="upEarningModal" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="modal-body">
                                                    <div>
                                                        <asp:GridView runat="server" ID="gvEarningDetails" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" CssClass="table table-head-fixed text-nowrap" GridLines="None" PageSize="6" PagerSettings-Visible="True" OnRowDataBound="gvEarningDetails_RowDataBound">
                                                            <EmptyDataTemplate>
                                                                <div class="col text-center">
                                                                    <label class="text-danger font-weight-bold"><%= Localize("NoTransAvailableMessage") %></label>
                                                                </div>
                                                            </EmptyDataTemplate>
                                                            <Columns>
                                                                <asp:TemplateField HeaderStyle-Width="20%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("DateTimeLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTransDateTime" runat="server" ToolTip='<%# FormatDateTime(Eval("TransactionDTO"))%>'>
                                                                        <%# FormatDateTime(Eval("TransactionDTO"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="15%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("PropertyLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblProperty" runat="server" ToolTip='<%# Eval("Property") ?? "NA"%>'>
                                                                    <%# CheckLength(Eval("Property")) ?? "NA"%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="15%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("BucketLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblBucket" runat="server" ToolTip='<%# Eval("Bucket")%>'>
                                                                    <%# CheckLength(Eval("Bucket"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="20%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("TransactionTypeLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblType" runat="server" ToolTip='<%# Eval("TransactionInitiator") ?? Eval("TransactionType")%>'>
                                                                    <%# Eval("TransactionInitiator") ?? Eval("TransactionType")%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="15%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("AmountLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAmount" runat="server" ToolTip='<%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>'>
                                                                    <%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField  HeaderStyle-Width="15%">
                                                                <HeaderTemplate>
                                                                    <div>
                                                                        <%= Localize("RewardRuleLabel") %>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRuleName" runat="server" ToolTip='<%# Eval("RuleName") ?? "NA"%>'>
                                                                <%# CheckLength(Eval("RuleName"))%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                    <div class="DetailView">
                                                        <div id="DivScroll">
                                                            <asp:DetailsView ID="dvRatingView" runat="server" BorderStyle="None">
                                                            </asp:DetailsView>
                                                        </div>
                                                    </div>
                                                    <div class="MemoView">
                                                        <div id="DivScrollMemo">
                                                            <asp:Literal ID="litRating" runat="server"></asp:Literal>
                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>


                            <%--Modal for View Adjustement Details--%>
                            <div id="ViewAdjustmentDetailsModal" class="modal fade" role="dialog">
                                <div class="modal-dialog modal-lg">
                                    <div class="modal-content">
                                        <div class="modal-header bg-info">
                                            <h4 class="modal-title"></h4>
                                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                <span aria-hidden="true">&times;</span>
                                            </button>
                                        </div>
                                        <asp:UpdatePanel runat="server" ID="upAdjustmentModal" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="modal-body">
                                                    <div>
                                                        <asp:GridView runat="server" ID="gvAdjustmentDetails" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" Height="100%" Width="100%" GridLines="None" HeaderStyle-Height="5%" OnRowDataBound="gvAdjustmentDetails_RowDataBound" CssClass="table table-head-fixed text-nowrap">
                                                            <EmptyDataTemplate>
                                                                <div class="col text-center">
                                                                    <label class="text-danger font-weight-bold"><%= Localize("NoTransAvailableMessage") %></label>
                                                                </div>

                                                            </EmptyDataTemplate>
                                                            <Columns>
                                                                <asp:TemplateField HeaderStyle-Width="20%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("DateTimeLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTransDateTime" runat="server" ToolTip='<%# FormatDateTime(Eval("TransactionDTO"))%>'>
                                                                        <%# FormatDateTime(Eval("TransactionDTO"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="15%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("PropertyLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblProperty" runat="server" ToolTip='<%# Eval("Property") ?? "NA"%>'>
                                                                    <%# CheckLength(Eval("Property")) ?? "NA"%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="15%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("BucketLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblBucket" runat="server" ToolTip='<%# Eval("Bucket")%>'>
                                                                    <%# CheckLength(Eval("Bucket"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="20%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("TransactionTypeLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblType" runat="server" ToolTip='<%# Eval("TransactionInitiator") ?? Eval("TransactionType")%>'>
                                                                    <%# Eval("TransactionInitiator") ?? Eval("TransactionType")%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="15%">
                                                                    <HeaderTemplate>
                                                                        <div>
                                                                            <%= Localize("AmountLabel") %>
                                                                        </div>
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAmount" runat="server"
                                                                            ToolTip='<%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>'>
                                                                    <%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                    <asp:TemplateField  HeaderStyle-Width="15%">
    <HeaderTemplate>
        <div>
            <%= Localize("RewardRuleLabel") %>
        </div>
    </HeaderTemplate>
    <ItemTemplate>
        <asp:Label ID="lblRuleName" runat="server" ToolTip='<%# Eval("RuleName") ?? "NA"%>'>
    <%# CheckLength(Eval("RuleName"))%>
        </asp:Label>
    </ItemTemplate>
</asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>

                                    </div>
                                </div>
                            </div>

                            <div class="NewLine" style="text-align: center;">
                                <asp:Label ID="lblErrorMsg" runat="server" Text="" ForeColor="Red"></asp:Label>
                            </div>

                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlBucketType"/>
                        </Triggers>
                    </asp:UpdatePanel>
                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0; right: 0; left: 0; z-index: 9999999;">
                                <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed; top: 0; left: 50%;" />
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                </div>
            </div>
        </div>
    </div>

    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/datepairModified.js" type="text/javascript"></script>
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>

    <script type="text/javascript">

        $(document).ready(function () {
            //$('#startDate').datepicker();
            //$('#endDate').datepicker();
        });

        $(document).on('click', '#startDate', function () {
            //$(this).datepicker().on('changeDate', startDateChanged);
        })

        $(document).on('click', '#endDate', function () {
            //$(this).datepicker().on('changeDate', endDateChanged);
        })

        function startDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
                var localDate = new Date(year, month - 1, day);
                document.getElementById('<%= txtStartDate.ClientID%>').value = localDate.toLocaleDateString(lang);
            }
        }

        function endDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined && !document.getElementById("<%=txtEndDate.ClientID%>").disabled) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
                var localDate = new Date(year, month - 1, day);
                document.getElementById('<%= txtEndDate.ClientID%>').value = localDate.toLocaleDateString(lang);
            }
        }

    </script>
</asp:Content>
