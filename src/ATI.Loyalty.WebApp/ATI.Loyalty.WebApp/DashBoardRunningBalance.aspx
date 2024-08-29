<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardRunningBalance.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardRunningBalance" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>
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
            $("#ViewEarningDetailsModal .modal-title").html('<%= Localize("DETAILS") %>');
            $("#ViewEarningDetailsModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideEarningDetailsModal() {
            $('#ViewEarningDetailsModal').modal('hide');
        }

        function ShowAdjustmentDetailsModal() {
            $("#ViewAdjustmentDetailsModal .modal-title").html('<%= Localize("DETAILS") %>');
            $("#ViewAdjustmentDetailsModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideAdjustmentDetailsModal() {
            $('#ViewAdjustmentDetailsModal').modal('hide');
        }

    </script>

</asp:Content>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
    <uc1:ucMessage runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("RUNNING_BALANCES") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <asp:UpdatePanel ID="updRunningBalance" runat="server" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnGetResult">
                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <span><%= Localize("BUCKETS") %></span>
                                        <asp:DropDownList runat="server" ID="ddlBucketType" AutoPostBack="True"
                                            CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlBucketType_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-3 col-md-3">
                                        <span><%= Localize("START_DATE") %></span>
                                        <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                            <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-3 col-md-3">
                                        <span><%= Localize("END_DATE") %></span>
                                        <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                            <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-3 col-md-3 mt-3">
                                        <asp:Button ID="btnGetResult" runat="server" CssClass="btn btn-info btn-info" Text="<%$Resources:SEARCH %>" OnClick="btnGetResult_Click"></asp:Button>
                                    </div>
                                </div>
                            </asp:Panel>

                            <div class="row">
                                <div class="col-12 text-center">
                                    <asp:Label ID="lblSearchStatus" runat="server" ForeColor="Red" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <div id="RunningBalanceGrid" runat="server" class="row">
                                        <div id="dvGrid" class="col overflow-auto gridview">
                                            <asp:GridView runat="server" ID="gvNetRunningBalance" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6"
                                                PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="GamingDate" Height="100%"
                                                Width="100%" AllowPaging="True" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys"
                                                OnPageIndexChanged="gvNetRunningBalance_PageIndexChanged" OnPageIndexChanging="gvNetRunningBalance_PageIndexChanging"
                                                OnRowDataBound="gvNetRunningBalance_RowDataBound">
                                                <EmptyDataTemplate>
                                                    <div class="text-center">
                                                        <label class="text-danger font-weight-bold"><%= Localize("NO_RUNNING_BALANCE_AVAILABLE") %></label>
                                                    </div>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                                        <HeaderTemplate>
                                                            <div>
                                                                <%= Localize("DATE") %>
                                                            </div>
                                                        </HeaderTemplate>

                                                        <ItemTemplate>
                                                            <asp:Label ID="lblGamingDate" runat="server" ToolTip='<%# FormatGamingDate(Eval("GamingDate"))%>'>
                                                            <button id='btnExpndCllpse<%# Eval("GamingDate").ToString().Split(' ')[0].Replace('/','-') %>' class="btn h-auto w-auto" style="padding:0px; padding-right: 4px;" 
                                                                onclick="return ToggleGridPanel('<%# Eval("GamingDate").ToString().Split(' ')[0].Replace('/','-') %>')">
                                                                <i id='iExpndCllpse<%# Eval("GamingDate").ToString().Split(' ')[0].Replace('/','-') %>' class="fa fa-caret-right" style="margin-bottom:6px;"></i>
                                                            </button>
                                                            <%# FormatGamingDate(Eval("GamingDate"))%>
                                                            </asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                                        <HeaderTemplate>
                                                            <div>
                                                                <asp:Label ID="lblTierPointsNetCngehd" runat="server" Text="<%$Resources:TIERPOINTS_NET_CHANGE%>"></asp:Label>
                                                            </div>
                                                        </HeaderTemplate>

                                                        <ItemTemplate>

                                                            <asp:HiddenField runat="server" ID="hdnTierPointNetChange"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "TierPointNetChange").ToString() != null ? DataBinder.Eval(Container.DataItem, "TierPointNetChange").ToString(): "0" %>'></asp:HiddenField>

                                                            <asp:HiddenField runat="server" ID="hdnPrecisionTierPtChg"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "DataPrecision").ToString() != null ? DataBinder.Eval(Container.DataItem, "DataPrecision").ToString(): "0" %>'></asp:HiddenField>

                                                            <asp:Label runat="server" ID="lblTierPointNtChnge"></asp:Label>

                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                                        <HeaderTemplate>
                                                            <div>
                                                                <asp:Label ID="lblTierPointsBalance" runat="server" Text="<%$Resources:TIERPOINTS_BALANCE %>"></asp:Label>
                                                            </div>
                                                        </HeaderTemplate>

                                                        <ItemTemplate>

                                                            <asp:HiddenField runat="server" ID="hdnTierPointBln"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "TierPointBalance").ToString() != null ? DataBinder.Eval(Container.DataItem, "TierPointBalance").ToString(): "0" %>'></asp:HiddenField>

                                                            <asp:HiddenField runat="server" ID="hdnPrecisionTierPointBln"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "DataPrecision").ToString() != null ? DataBinder.Eval(Container.DataItem, "DataPrecision").ToString(): "0" %>'></asp:HiddenField>

                                                            <asp:Label runat="server" ID="lblTierPointBlnce"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                                        <HeaderTemplate>
                                                            <div>
                                                                <asp:Label ID="lblPointsNetCngehd" runat="server" Text="<%$Resources:BUCKET_NET_CHANGE %>"></asp:Label>
                                                            </div>
                                                        </HeaderTemplate>

                                                        <ItemTemplate>
                                                            <asp:HiddenField runat="server" ID="hdnCurrencyBucketChg"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString(): string.Empty %>'></asp:HiddenField>

                                                            <asp:HiddenField runat="server" ID="hdnBucketNetChange"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "BucketNetChange").ToString() != null ? DataBinder.Eval(Container.DataItem, "BucketNetChange").ToString(): "0" %>'></asp:HiddenField>

                                                            <asp:HiddenField runat="server" ID="hdnPrecisionBucketChg"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "DataPrecision").ToString() != null ? DataBinder.Eval(Container.DataItem, "DataPrecision").ToString(): "0" %>'></asp:HiddenField>


                                                            <asp:Label runat="server" ID="lblPointsNetCnge"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderStyle-Width="20%">
                                                        <HeaderTemplate>
                                                            <div>
                                                                <asp:Label ID="lblPntBlncehd" runat="server" Text="<%$Resources:BUCKET_BALANCE %>"></asp:Label>
                                                            </div>
                                                        </HeaderTemplate>

                                                        <ItemTemplate>

                                                            <asp:HiddenField runat="server" ID="hdnCurrencyBucketBln"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString(): string.Empty %>'></asp:HiddenField>

                                                            <asp:HiddenField runat="server" ID="hdnBucketBln"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "BucketBalance").ToString() != null ? DataBinder.Eval(Container.DataItem, "BucketBalance").ToString(): "0" %>'></asp:HiddenField>

                                                            <asp:HiddenField runat="server" ID="hdnPrecisionBucketBln"
                                                                Value='<%# DataBinder.Eval(Container.DataItem, "DataPrecision").ToString() != null ? DataBinder.Eval(Container.DataItem, "DataPrecision").ToString(): "0" %>'></asp:HiddenField>

                                                            <asp:Label runat="server" ID="lblPntBlnce"></asp:Label>

                                                            <%# AddChildGridRow(Eval("GamingDate")) %>
                                                            <asp:GridView runat="server" ID="gvRunningBalance" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                                                PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                                                DataKeyNames="TransactionDateTime,TransactionId,GamingDate,TransactionType" GridLines="None" CssClass="table table-head-fixed text-nowrap"
                                                                PagerStyle-CssClass="pagination-ys" OnPageIndexChanged="gvRunningBalance_PageIndexChanged"
                                                                OnPageIndexChanging="gvRunningBalance_PageIndexChanging" AllowPaging="True" OnRowDataBound="gvRunningBalance_RowDataBound"
                                                                OnSelectedIndexChanged="gvRunningBalance_SelectedIndexChanged">
                                                                <EmptyDataTemplate>
                                                                    <div class="text-center">
                                                                        <label class="text-danger font-weight-bold"><%= Localize("NoTransAvailableMessage") %></label>
                                                                    </div>
                                                                </EmptyDataTemplate>
                                                                <Columns>
                                                                    <asp:TemplateField Visible="false">
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <%= Localize("TransactionIdLabel") %>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblTransID" runat="server" Text='<%# Eval("TransactionId").ToString()%>'>
                                                                        <%# Eval("TransactionId").ToString()%>
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderStyle-Width="10%">
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <%= Localize("DateTimeLabel") %>
                                                                            </div>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="lnkTransactionDateTime" runat="server" ToolTip='<%# Eval("TransactionDateTime")%>' Text='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>' CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnViewDetail_Click" />
                                                                            <asp:Label ID="lblTransDateTime" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>' Visible="false">
                                                                                             <%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderStyle-Width="12%">
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <%= Localize("TransactionTypeLabel") %>
                                                                            </div>

                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblType" runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderStyle-Width="12%">
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <%= Localize("ORIGINATOR") %>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblOriginator" runat="server">
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <%= Localize("TIER_POINTS") %>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField runat="server" ID="hdnTierPointAmount"
                                                                                Value='<%# DataBinder.Eval(Container.DataItem, "TierPointAmount").ToString() != null ? DataBinder.Eval(Container.DataItem, "TierPointAmount").ToString(): "0" %>'></asp:HiddenField>

                                                                            <asp:Label runat="server" ID="lblTierPoint">
                                                                            </asp:Label>

                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <%= Localize("TIERPOINTS_BALANCE") %>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField runat="server" ID="hdnTierPointRunningTotal"
                                                                                Value='<%# DataBinder.Eval(Container.DataItem, "TierPointRunningTotal").ToString() != null ? DataBinder.Eval(Container.DataItem, "TierPointRunningTotal").ToString(): "0" %>'> </asp:HiddenField>

                                                                            <asp:Label runat="server" ID="lblTierPointBlce">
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
                                                                            <asp:Label ID="lblBucketName" runat="server" Text='<%# Eval("BucketName").ToString()%>'>
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <asp:Label ID="lblbuckethd" runat="server"></asp:Label>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>

                                                                            <asp:HiddenField runat="server" ID="hdnCurrBucketAmount"
                                                                                Value='<%# DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString(): string.Empty %>'></asp:HiddenField>

                                                                            <asp:HiddenField runat="server" ID="hdnBucketAmount"
                                                                                Value='<%# DataBinder.Eval(Container.DataItem, "BucketAmount").ToString() != null ? DataBinder.Eval(Container.DataItem, "BucketAmount").ToString(): "0" %>'></asp:HiddenField>

                                                                            <asp:Label runat="server" ID="lblPoint">
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <%= Localize("BALANCE") %>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>

                                                                            <asp:HiddenField runat="server" ID="hdnCurrBucketRunningTotal"
                                                                                Value='<%# DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString(): string.Empty %>'></asp:HiddenField>

                                                                            <asp:HiddenField runat="server" ID="hdnBucketRunningTotal"
                                                                                Value='<%# DataBinder.Eval(Container.DataItem, "BucketRunningTotal").ToString() != null ? DataBinder.Eval(Container.DataItem, "BucketRunningTotal").ToString(): "0" %>'></asp:HiddenField>

                                                                            <asp:Label runat="server" ID="lblBalance">
                                                                            </asp:Label>

                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div>
                                                                                <%= Localize("Action") %>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label runat="server" ID="lblAction"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>

                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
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
                                                                        <asp:Label ID="lblAmount" runat="server" ToolTip='<%# FormatAmountForTooltip(Eval("Amount"), null, null, Eval("GamingDate"))%>'>
                                                                    <%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                    <asp:TemplateField HeaderStyle-Width="15%">
    <HeaderTemplate>
        <div>
            <%= Localize("InterfaceLabel") %>
        </div>
    </HeaderTemplate>
    <ItemTemplate>
        <asp:Label ID="lblOriginator" runat="server" ToolTip='<%# Eval("InterfaceName")%>'>
            <%# Eval("InterfaceName")%>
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
                                                                        <asp:Label ID="lblType" runat="server" >                                                                   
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
                                                                            ToolTip='<%# FormatAmountForTooltip(Eval("Amount"), null, null, Eval("GamingDate"))%>'>
                                                                    <%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>
                                                                        </asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderStyle-Width="15%">
                                                                <HeaderTemplate>
                                                                    <div>
                                                                        <%= Localize("InterfaceLabel") %>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblOriginator" runat="server" ToolTip='<%# Eval("InterfaceName")%>'>
                                                                        <%# Eval("InterfaceName")%>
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

                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                </div>
                            </div>
                        </ContentTemplate>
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

