<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardPendingEarning.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashBoardPendingEarning" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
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

        function ShowPendingEarningDetailsModal() {
            $("#ViewPendingEarningDetailsModal .modal-title").html("UPDATE PENDING EARNING STATUS");
            $("#ViewPendingEarningDetailsModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HidePendingEarningDetailsModal() {
            $('#ViewPendingEarningDetailsModal').modal('hide');
        }
        function ShowConfirmModal(title) {
            $("#ViewConfirmModal .modal-title").html(title);
            $("#ViewConfirmModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideConfirmModal() {
            $('#ViewConfirmModal').modal('hide');
        }

        function ShowAuthorisationModal() {
            $("#ViewAuthorisationModal .modal-title").html("AUTHORIZATION");
            $("#ViewAuthorisationModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideAuthorisationModal() {
            $('#ViewAuthorisationModal').modal('hide');
        }

    </script>
</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
    <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <div>
        <asp:UpdatePanel ID="updPendingEarningTransaction" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="row">
                    <div class="col-12 col-sm-12">
                        <div class="card card-outline card-info">
                            <div class="card-header">
                                <h3 class="card-title">Pending Earnings</h3>
                                <div class="card-tools">
                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                        <i class="fas fa-expand"></i>
                                    </button>
                                </div>
                            </div>
                            <div class="card-body">
                                <asp:UpdatePanel ID="UpdSearch" runat="server" >
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnPendingEarningSearch">
                                            <div class="row form-group">
                                                <div class="col-4 col-md-4 text-left">
                                                    <asp:DropDownList ID="ddlBucketType" AutoPostBack="true" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlBucketType_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                                <div class="col-4 col-md-4 text-left">
                                                    <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                                </div>
                                                <div class="col-4 col-md-4 text-left">
                                                    <div class="btn-group btn-group-sm">
                                                        <asp:Button ID="btnPendingEarningSearch" runat="server" CssClass="btn btn-info" Text="Search" OnClick="btnGetResult_Click"></asp:Button>
                                                        <button type="button" class="btn btn-secondary" onclick="toggleFilter('collapseFilters1','btnEarningSearchIcon')">
                                                            <i id="btnEarningSearchIcon" class="fa fa-chevron-circle-right"></i>
                                                        </button>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row form-group" id="collapseFilters1" style="display: none;">
                                                <div class="col-4 col-md-4 text-left">
                                                    <asp:DropDownList ID="ddlTransactionType" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                                </div>
                                                <div class="col-4 col-md-4 text-left">
                                                    <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtStartDate" placeholder="From Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                        <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-4 col-md-4 text-left">
                                                    <div class="input-group date datePicker" id="toDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtEndDate" placeholder="To Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#toDate" />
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
                                <asp:UpdatePanel runat="server" ID="updPendingEarningGrid" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div id="PendingEarningGrid" runat="server" class="row">
                                            <div class="col table-responsive gridview">
                                                <asp:GridView runat="server" ID="gvPlayerPendingEarning" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="GamingDate" GridLines="None" Width="100%" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" OnPageIndexChanged="gvPlayerPendingEarning_PageIndexChanged" OnPageIndexChanging="gvPlayerPendingEarning_PageIndexChanging" AllowPaging="True" OnRowDataBound="gvPlayerPendingEarning_RowDataBound">
                                                    <EmptyDataTemplate>
                                                        <div class="col text-center">
                                                            <label class="text-danger font-weight-bold"><%= Localize("NoPendingEarningsAvailableMessage") %></label>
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
                                                                <div>
                                                                    <%= Localize("PendingBucketAmountLabel") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBucketAmount" runat="server" ToolTip='<%# FormatAmount(Eval("Amount"), Eval("CurrencySymbol"), Eval("DataPrecision"))%>'>
                                                                    <%# FormatAmount(Eval("Amount"), Eval("CurrencySymbol"), Eval("DataPrecision"))%>
                                                                    <%# MyNewRow(Eval("GamingDate")) %>
                                                                    <asp:GridView runat="server" ID="gvPlayerPendingTransactions" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="GamingDate,TransactionID" Width="97%" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" OnPageIndexChanged="gvPlayerPendingTransactions_PageIndexChanged" OnPageIndexChanging="gvPlayerPendingTransactions_PageIndexChanging" AllowPaging="True" OnRowDataBound="gvPlayerPendingTransactions_RowDataBound" OnRowCommand="gvPlayerPendingTransactions_RowCommand">
                                                                        <EmptyDataTemplate>
                                                                            <div class="col text-center">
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
                                                                                        <asp:Label ID="lblTransGamingDay" runat="server">
                                                                        <%# FormatDateTime(Eval("TransactionDTO")).ToString()%>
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
                                                                                        <asp:Label ID="lblProperty" runat="server"
                                                                                            ToolTip='<%# Eval("Property") ?? "NA"%>'>
                                                                    <%# CheckLength(Eval("Property")) ?? "NA"%>
                                                                                        </asp:Label>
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
                                                                                            ToolTip='<%# Eval("TransactionType")%>'>
                                                                    <%# Eval("TransactionType")%>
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
                                                                                        <asp:Label ID="lblAction" runat="server" ToolTip='<%# Eval("Action")%>'> <%# Eval("Action")%>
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
                                                                                        <asp:Label ID="lblBucket" runat="server" ToolTip='<%# Eval("Bucket")%>'>
                                                                    <%# CheckLength(Eval("Bucket"))%>
                                                                                        </asp:Label>
                                                                                    </div>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="text-center">
                                                                                        <%= Localize("EarnedOnLabel") %>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <div class="text-center">
                                                                                        <asp:Label ID="lblTransDateTime" runat="server" ToolTip='<%# Convert.ToDateTime(FormatDateTime(Eval("TransactionDTO"))).ToShortDateString().ToString()%>'>
                                                                        <%# Convert.ToDateTime(FormatDateTime(Eval("TransactionDTO"))).ToShortDateString().ToString()%>
                                                                                        </asp:Label>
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
                                                                                        <asp:Label ID="lblAmount" runat="server"
                                                                                            ToolTip='<%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>'>
                                                                    <%# FormatAmount(Eval("Amount"), null, null, Eval("GamingDate"))%>
                                                                                        </asp:Label>
                                                                                    </div>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="text-center">
                                                                                        <%= Localize("StatusLabel") %>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:LinkButton ID="lnkUpdateStatus" Enabled='<%#Eval("Status").ToString().Equals("V")?false:true%>' ToolTip="Update Pending Status" runat="server" Text='<%#Eval("Status").ToString().Equals("V")?"Inactive":"Pending"%>' CommandName="EditData" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'></asp:LinkButton>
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
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div class="row">
                                    <div class="col text-center">
                                        <asp:Label ID="lblErrorMsg" runat="server" Text="" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>

                                <%--Modal for Pending Earning Details--%>
                                <div id="ViewPendingEarningDetailsModal" class="modal fade" role="dialog">
                                    <div class="modal-dialog">
                                        <div class="modal-content">
                                            <div class="modal-header bg-info">
                                                <h4 class="modal-title"></h4>
                                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                    <span aria-hidden="true">&times;</span>
                                                </button>
                                            </div>
                                            <asp:UpdatePanel runat="server" ID="upPendingEarningModal" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <div class="modal-body">
                                                        <div class="row form-group">
                                                            <div class="col">
                                                                <asp:Label ID="lblDateTime" Text="Date/Time" runat="server" />
                                                                <asp:TextBox ID="txtDateTime" runat="server" ReadOnly="true" CssClass="form-control form-control-sm" />
                                                            </div>
                                                            <div class="col">
                                                                <asp:Label ID="lblLocation" Text="Location" runat="server"></asp:Label>
                                                                <asp:TextBox ID="txtLocation" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="row form-group">
                                                            <div class="col">
                                                                <asp:Label ID="lblTransactionType" Text="Transaction Type" runat="server"></asp:Label>
                                                                <asp:TextBox ID="txtTransactionType" runat="server" ReadOnly="true" CssClass="form-control form-control-sm"></asp:TextBox>
                                                            </div>
                                                            <div class="col">
                                                                <asp:Label ID="lblEarnedOn" Text="Earned On" runat="server"></asp:Label>
                                                                <asp:TextBox ID="txtEarnedOn" runat="server" CssClass="form-control form-control-sm" ReadOnly="true"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="row form-group">
                                                            <div class="col">
                                                                <asp:Label ID="lblValue" Text="Value" runat="server"></asp:Label>
                                                                <asp:TextBox ID="txtValue" runat="server" CssClass="form-control form-control-sm" ReadOnly="true"></asp:TextBox>
                                                            </div>
                                                            <div class="col">
                                                                <asp:Label ID="lblStatus" Text="Status" runat="server" CssClass=" TextRight"></asp:Label>
                                                                <asp:DropDownList runat="server" ID="ddlStatus" AutoPostBack="False" CssClass="form-control form-control-sm searchable">
                                                                    <asp:ListItem Value="O">Pending</asp:ListItem>
                                                                    <asp:ListItem Value="P">Active</asp:ListItem>
                                                                    <asp:ListItem Value="V">Inactive</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>

                                                    </div>
                                                    <div class="modal-footer">
                                                        <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                                                        <asp:Button ID="btnOk" CssClass="btn btn-sm btn-info" runat="server" Text="OK" OnClick="btnOk_Click" />
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div>

                                <%--Modal for Authorisation--%>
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
                                                        <div class="row form-group">
                                                            <div class="col" id="pnlPassword" runat="server">
                                                                <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                                                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                <asp:Label ID="lblReqdPassword" runat="server" Text="Required" CssClass="error"></asp:Label>
                                                            </div>
                                                            <div class="col" id="pnlReason" runat="server">
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason"></asp:Label>
                                                                <asp:DropDownList ID="ddlreason" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                                                <asp:Label ID="lblReqdReason" runat="server" Text="Required" CssClass="error"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row form-group" id="pnlComment" runat="server">
                                                            <div class="col">
                                                                <asp:Label ID="lblComment" runat="server" Text="Comment"></asp:Label>
                                                                <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                <asp:Label ID="lblReqdComment" runat="server" Text="Required" CssClass="error"></asp:Label>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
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
                                    /div>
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
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
    </div>

    <script type="text/javascript">

        //todo :need to review below code 
        $(document).ready(function () {
            //$('#startDate').datepicker();
            //$('#endDate').datepicker();

            $('.modal-dialog').draggable({
                handle: ".modal-header"
            });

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
