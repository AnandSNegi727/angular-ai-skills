<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardOverflowEarnings.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashBoardOverflowEarnings" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <script type="text/javascript">
        function StopParent() {
            parent.IdStopTimer.click();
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
            $("#ViewEarningDetailsModal .modal-title").html("Earning Details");
            $("#ViewEarningDetailsModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideEarningDetailsModal() {
            $('#ViewEarningDetailsModal').modal('hide');
        }

        function ShowReinstateModal() {
            $("#ViewReinstatingModal .modal-title").html("VERIFY REINSTATE");
            $("#ViewReinstatingModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideReinstateModal() {
            $('#ViewReinstatingModal').modal('hide');
        }

        function ShowReassignModal() {
            $("#ViewReassigninigModal .modal-title").html("VERIFY REASSIGN");
            $("#ViewReassigninigModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideReassignModal() {
            $('#ViewReassigninigModal').modal('hide');
            closeModalPopup();
        }
        function ShowConfirmModal(title) {
            $("#ViewConfirmModal .modal-title").html(title);
            $("#ViewConfirmModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideConfirmModal() {
            $('#ViewConfirmModal').modal('hide');
            closeModalPopup();
        }

        function ShowAuthorisationModal() {
            $("#ViewAuthorisationModal .modal-title").html("AUTHORIZATION");
            $("#ViewAuthorisationModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideAuthorisationModal() {
            $('#ViewAuthorisationModal').modal('hide');
            closeModalPopup();
        }

        function closeModalPopup() {
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }
    </script>


</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
     <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <div class="container-fluid">

        <asp:UpdatePanel ID="updOverflowEarningTransaction" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="row">
                    <div class="col-12 col-sm-12">
                        <div class="card card-outline card-info">
                            <div class="card-header">
                                <h3 class="card-title">Overflow Earnings</h3>
                                <div class="card-tools">
                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                        <i class="fas fa-expand"></i>
                                    </button>
                                </div>
                            </div>
                            <div class="card-body">
                                <asp:UpdatePanel ID="updSearch" runat="server">
                                    <ContentTemplate>

                                <asp:Panel ID="pnlSearch" runat="server">
                                    <div class="row form-group">
                                        <div class="col-4 col-md-4 text-left">
                                            <asp:DropDownList ID="ddlBucketType" AutoPostBack="true" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlBucketType_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="col-4 col-md-4 text-left">
                                            <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                        </div>
                                        <div class="col-4 col-md-4 text-left">
                                            <div class="btn-group btn-group-sm">
                                                <asp:Button ID="btnOverflowEarningSearch" runat="server" CssClass="btn btn-info" Text="Search" OnClick="btnGetResult_Click"></asp:Button>
                                                <button type="button" class="btn btn-secondary" onclick="toggleFilter('collapseFilters','btnOverflowSearchIcon')">
                                                    <i id="btnOverflowSearchIcon" class="fa fa-chevron-circle-right"></i>
                                                </button>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row form-group" id="collapseFilters" style="display: none;">
                                        <div class="col-4 col-md-4 text-left">
                                            <asp:DropDownList ID="ddlTransactionType" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                        </div>
                                        <div class="col-4 col-md-4 text-left">
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" placeholder="<%$Resources:FromDateLabel %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-4 col-md-4 text-left">
                                            <div class="input-group date datePicker" id="toDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" placeholder="<%$Resources:ToDateLabel %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#toDate" />
                                                <div class="input-group-append" data-target="#toDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                                
                                  
                                <div class="row">
                                    <div class="col-12 text-center">
                                        <asp:Label ID="lblSearchStatus" runat="server" CssClass="error"></asp:Label>
                                    </div>
                                </div>
                             </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:UpdatePanel runat="server" ID="updOverflowEarningGrid" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div id="OverflowEarningGrid" runat="server" class="row">
                                            <div class="col table-responsive">
                                                <asp:GridView runat="server" ID="gvPlayerOverflowEarning" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="GamingDate" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" OnPageIndexChanged="gvPlayerOverflowEarning_PageIndexChanged" OnPageIndexChanging="gvPlayerOverflowEarning_PageIndexChanging" AllowPaging="True" OnRowDataBound="gvPlayerOverflowEarning_RowDataBound">
                                                    <EmptyDataTemplate>
                                                        <div class="col text-center">
                                                            <label class="text-danger font-weight-bold"><%= Localize("NoEarningsAvailableMessage") %></label>
                                                        </div>
                                                    </EmptyDataTemplate>
                                                    <Columns>
                                                        <asp:TemplateField HeaderStyle-Width="50%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                                            <HeaderTemplate>
                                                                <div>
                                                                    <%= Localize("DateLabel") %>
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
                                                                <div class="text-center">
                                                                    <%= Localize("BucketAmountLabel") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <div class="text-center">
                                                                    <asp:Label ID="lblBucketAmount" runat="server" ToolTip='<%# FormatAmount(Eval("Amount"), Eval("CurrencySymbol"), Eval("DataPrecision"))%>'>

                                                                        <%# FormatAmount(Eval("Amount"), Eval("CurrencySymbol"), Eval("DataPrecision"))%>
                                                                        <%# MyNewRow(Eval("GamingDate")) %>
                                                                        <asp:GridView runat="server" ID="gvPlayerTransactions" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="GamingDate,TransactionID" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" OnPageIndexChanged="gvPlayerTransactions_PageIndexChanged" OnPageIndexChanging="gvPlayerTransactions_PageIndexChanging" AllowPaging="True" OnRowDataBound="gvPlayerTransactions_RowDataBound" OnRowCommand="gvPlayerTransactions_RowCommand">
                                                                            <EmptyDataTemplate>
                                                                                <div class="col text-center">
                                                                                    <label class="text-danger font-weight-bold"><%= Localize("NoTransAvailableMessage") %></label>
                                                                                </div>
                                                                            </EmptyDataTemplate>
                                                                            <Columns>
                                                                                <asp:TemplateField Visible="false">
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            <%= Localize("GamingDateLabel") %>
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <div class="text-center">
                                                                                            <asp:Label ID="lblTransGamingDay" runat="server"> <%# Eval("GamingDate").ToString()%>
                                                                                            </asp:Label>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField Visible="false">
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            <%= Localize("TransactionIdLabel") %>
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblTransID" runat="server">
                                                                        <%# Eval("TransactionID").ToString()%>
                                                                                        </asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            <%= Localize("DateTimeLabel") %>
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <div class="text-center">
                                                                                            <asp:LinkButton runat="server" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' ToolTip='<%# FormatDateTime(Eval("TransactionDTO"))%>' CommandName="View" ID="lblTransDateTime" Text='<%# FormatDateTime(Eval("TransactionDTO"))%>'></asp:LinkButton>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            <%= Localize("AmountLabel") %>
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <div class="text-center">
                                                                                            <asp:Label runat="server" ID="lblAmount" ToolTip='<%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>' Text='<%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>' CommandName="RowEdit" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'></asp:Label>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            <%= Localize("TransactionTypeLabel") %>
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <div class="text-center">
                                                                                            <asp:Label ID="lblType" runat="server"
                                                                                                ToolTip='<%# Eval("TransactionInitiator") ?? Eval("TransactionType")%>'>
                                                                    <%# Eval("TransactionInitiator") ?? Eval("TransactionType")%>
                                                                                            </asp:Label>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            <%= Localize("ActionLabel") %>
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <div class="text-center">
                                                                                            <asp:Label ID="lblAction" runat="server"
                                                                                                ToolTip='<%# Eval("Action") ?? Eval("Action")%>'>
                                                                       <%# Eval("Action") ?? Eval("Action")%>
                                                                                            </asp:Label>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            <%= Localize("BucketLabel") %>
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <div class="text-center">
                                                                                            <asp:Label ID="lblBucket" runat="server"
                                                                                                ToolTip='<%# Eval("Bucket")%>'>
                                                                    <%# CheckLength(Eval("Bucket"))%>
                                                                                            </asp:Label>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField>
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            <%= Localize("PropertyLabel") %>
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <div class="text-center">
                                                                                            <asp:Label ID="lblProperty" runat="server" ToolTip='<%# Eval("Property") ?? "NA"%>'>
                                                                    <%# CheckLength(Eval("Property")) ?? "NA"%>
                                                                                            </asp:Label>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField>
                                                                                    <HeaderTemplate>
                                                                                        <div class="text-center">
                                                                                            Action
                                                                                        </div>
                                                                                    </HeaderTemplate>
                                                                                    <ItemTemplate>
                                                                                        <div class="text-center py-0 align-middle">
                                                                                            <div class="btn-group btn-group-sm">
                                                                                                <asp:LinkButton ID="lnkReassign" CssClass="btn btn-info" runat="server" ToolTip='Reassign' Text='Reassign' CommandName="RowReassign" CommandArgument='<%# Container.DataItemIndex %>' />
                                                                                                <asp:LinkButton ID="lnkReinstate" CssClass="btn btn-danger" runat="server" ToolTip='Reinstate' Text='Reinstate' CommandName="RowReinstate" CommandArgument='<%# Container.DataItemIndex %>' />
                                                                                            </div>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                                                            <SortedAscendingHeaderStyle BackColor="Gray" />
                                                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                                                            <SortedDescendingHeaderStyle BackColor="#383838" />
                                                                        </asp:GridView>
                                                                    </asp:Label>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                                    <SortedAscendingHeaderStyle BackColor="Gray" />
                                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                                    <SortedDescendingHeaderStyle BackColor="#383838" />
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <div class="row">
                                    <div class="col text-center">
                                        <asp:Label ID="lblErrorMsg" runat="server" Text="" ForeColor="Red"></asp:Label>
                                        <asp:Label ID="Label1" runat="server" Text="" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                    <div class="row pt-2" style="display: none;">
                        <div class="col">
                            <asp:Button ID="btnReassign" Width="125px" Height="40px" Text="Reassign" runat="server" CssClass="btn btn-success" OnClick="btnReassign_Click" />
                            <asp:Button ID="btnReinstate" Width="125px" Height="40px" Text="Reinstate" Style="margin-left: 20px;" runat="server" CssClass="btn btn-success" OnClick="btnReinstate_Click" />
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
                                                <asp:GridView runat="server" ID="gvEarningDetails" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                                    PageSize="6" PagerSettings-Visible="True" CssClass="table table-head-fixed text-nowrap" GridLines="None" OnRowDataBound="gvEarningDetails_RowDataBound">
                                                    <EmptyDataTemplate>
                                                        <div class="col text-center">
                                                            <label class="text-danger font-weight-bold"><%= Localize("NoTransAvailableMessage") %></label>
                                                        </div>
                                                    </EmptyDataTemplate>
                                                    <Columns>
                                                        <asp:TemplateField HeaderStyle-Width="20%">
                                                            <HeaderTemplate>
                                                                <div class="col text-left" style="padding-left: 12%;">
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
                                                                <div class="col text-left" style="padding-left: 15%;">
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
                                                                <div class="col text-left" style="padding-left: 14%;">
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
                                                                <div class="col text-left" style="padding-left: 12%;">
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
                                                        <asp:TemplateField HeaderStyle-Width="15%">
                                                            <HeaderTemplate>
                                                                <div class="col text-left" style="padding-left: 15%;">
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

                    <%--Modal for Reinstating--%>
                    <div id="ViewReinstatingModal" class="modal fade" role="dialog">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="upReinstatingModal" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div class="row">
                                                <div class="col text-center">
                                                    <asp:Label ID="lblReinstate" Text="Are you sure you want to reinstate this earning ?" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:Button ID="btnCancelReinstate" CssClass="btn btn-sm btn-secondary" runat="server" Text="Cancel" OnClick="btnCancelReinstate_Click" />
                                            <asp:Button ID="btnConfirmReinstate" CssClass="btn btn-sm btn-info" runat="server" Text="OK" OnClick="btnConfirmReinstate_Click" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <%--Modal for Reassigning--%>
                    <div id="ViewReassigninigModal" class="modal fade" role="dialog">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="upReassigningModal" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div class="row form-group">
                                                <div class="col-4"></div>
                                                <div class="col-4">
                                                    <asp:Label ID="lblReassignFrom" Style="font-weight: bold" runat="server" Text="Reassign From"></asp:Label>
                                                </div>
                                                <div class="col-4"></div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col-4">
                                                    <asp:Label ID="lblBucketName" runat="server" Text="Bucket Name"></asp:Label>
                                                </div>
                                                <div class="col-4"></div>
                                                <div class="col-4">
                                                    <asp:Label ID="lblEarning" runat="server" Text="Earning"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col-4">
                                                    <asp:Label ID="lblTextBucketName" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-4"></div>
                                                <div class="col-4">
                                                    <asp:Label ID="lblTextEarning" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col-4"></div>
                                                <div class="col-4">
                                                    <asp:Label ID="lblTo" runat="server" Style="font-weight: bold" Text="To"></asp:Label>
                                                </div>
                                                <div class="col-4"></div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col-4">
                                                    <asp:Label ID="lblToBucketName" runat="server" Text="Bucket Name"></asp:Label>
                                                </div>
                                                <div class="col-4">
                                                    <asp:Label ID="lblEarningRatio" runat="server" Text="Earning Ratio"></asp:Label>
                                                </div>
                                                <div class="col-4">
                                                    <asp:Label ID="lblToEarning" runat="server" Text="Earning"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col-4">
                                                    <asp:DropDownList AutoPostBack="true" OnSelectedIndexChanged="ddlBucketName_SelectedIndexChanged" runat="server" ID="ddlBucketName" CssClass="form-control form-control-sm"></asp:DropDownList>
                                                </div>
                                                <div class="col-4">
                                                    <asp:Label ID="lblTextEarningRatio" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-4">
                                                    <asp:Label ID="lblTextToEarning" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col text-center">
                                                    <asp:Label ID="lblReassignErrorMsg" ForeColor="Red" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:Button ID="btnCancelReassign" CssClass="btn btn-sm btn-secondary" runat="server" Text="Cancel" OnClick="btnCancelReassign_Click" />
                                            <asp:Button ID="btnConfirmReassign" CssClass="btn btn-sm btn-info" runat="server" Text="OK" OnClick="btnConfirmReassign_Click" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <%--Modal for Confirmation--%>
                    <div id="ViewConfirmModal" class="modal fade" role="dialog">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="updVerifyModal" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div class="row">
                                                <div class="col text-center">
                                                    <asp:Label ID="lblConfirmText" Text="" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:Button ID="btnConfirm" CssClass="btn btn-sm btn-info" runat="server" Text="OK" OnClick="btnConfirm_Click" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <%--  <%--Modal for Authorisation--%>
                    <div id="ViewAuthorisationModal" class="modal fade" role="dialog">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="upAuthorisationModal" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">

                                            <div id="pnlPassword" runat="server" class="row form-group">
                                                <div class="col">
                                                    <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                                                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    <asp:Label ID="lblReqdPassword" runat="server" Text="Required" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>

                                            <div id="pnlReason" runat="server" class="row form-group">
                                                <div class="col">
                                                    <asp:Label ID="lblReason" runat="server" Text="Reason"></asp:Label>
                                                    <asp:DropDownList ID="ddlreason" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                                    <asp:Label ID="lblReqdReason" runat="server" Text="Required" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>

                                            <div id="pnlComment" runat="server" class="row form-group">
                                                <div class="col">
                                                    <asp:Label ID="lblComment" runat="server" Text="Comment"></asp:Label>
                                                    <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    <asp:Label ID="lblReqdComment" runat="server" Text="Required" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col text-center">
                                                    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:Button ID="btnAuthorizeCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnAuthorizeCancel_Click" />
                                            <asp:Button ID="btnAuthorizeConfirm" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClick="btnAuthorizeConfirm_Click" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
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
    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />

    <%--<script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/datepairModified.js" type="text/javascript"></script>
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>--%>

    <script type="text/javascript">
        //todo : need to review below code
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
