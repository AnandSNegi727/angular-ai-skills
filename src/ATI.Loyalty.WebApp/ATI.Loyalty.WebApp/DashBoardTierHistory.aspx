<%@ Page Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="DashBoardTierHistory.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardTierHistory" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <script type="text/javascript">
        function StopParent() {
            //parent.IdStopTimer.click();
        }
    </script>
</asp:Content>
<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <asp:UpdatePanel runat="server" ID="upDashboardTierHistory">
    <ContentTemplate>
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Tier History</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3 col-md-3">
                            <asp:DropDownList ID="ddlTransactionType" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                        </div>
                        <div class="col-3 col-md-3">
                            <asp:DropDownList ID="ddlLockType" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                        </div>
                        <div class="col-3 col-md-3">
                            <asp:DropDownList ID="ddlFromTier" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                        </div>
                        <div class="col-3 col-md-3">

                            <div class="btn-group btn-group-sm">
                                <asp:Button ID="btnGetResult" runat="server" CssClass="btn btn-info" Text="Search" OnClick="btnGetResult_Click"></asp:Button>
                                <button type="button" class="btn btn-secondary" onclick="toggleFilter('collapseFilters','btnTierHistorySearchIcon')">
                                    <i id="btnTierHistorySearchIcon" class="fa fa-chevron-circle-right"></i>
                                </button>
                            </div>
                        </div>

                    </div>

                    <div class="row form-group" id="collapseFilters" style="display:none;">
                        <div class="col-4 col-md-4">
                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                <asp:TextBox ID="txtStartDate" placeholder="From Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>
                        <div class="col-4 col-md-4">
                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                <asp:TextBox ID="txtEndDate" placeholder="To Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>

                        </div>

                    </div>

                    <div class="row">
                        <div class="col-12 text-center">
                            <asp:Label ID="lblSearchStatus" runat="server" ForeColor="Red"></asp:Label>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col table-responsive gridview">
                            <asp:GridView runat="server" ID="grdVwTierHistory" ShowHeaderWhenEmpty="true"
                                AutoGenerateColumns="False" GridLines="None" PageSize="5" PagerSettings-Visible="True"
                                PagerSettings-PageButtonCount="5" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap"
                                OnPageIndexChanging="grdVwTierHistory_PageIndexChanging" OnRowDataBound="grdVwTierHistory_RowDataBound" OnSelectedIndexChanged="grdVwTierHistory_SelectedIndexChanged" AllowPaging="True">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="15%">
                                        <HeaderTemplate>
                                            <div>
                                                Transaction Date
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransGamingDay" runat="server">
                                            <%# Eval("Date").ToString()%>
                                            </asp:Label>
                                            <asp:Label ID="lblComments" runat ="server" Text='<%# Eval("Comments")%>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="15%">
                                        <HeaderTemplate>
                                            <div>
                                                Transaction Type
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransType" runat="server">
                                            <%# Eval("TransactionType")%>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="15%">
                                        <HeaderTemplate>
                                            <div>
                                                Previous Tier
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFromTier" runat="server">
                                            <%# Eval("FromTier")%>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="10%">
                                        <HeaderTemplate>
                                            <div>
                                                New Tier
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblToTier" runat="server">
                                            <%# Eval("ToTier").ToString()%>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="10%">
                                        <HeaderTemplate>
                                            <div>
                                                Authorizer
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCreatedBy" runat="server">
                                            <%# Eval("CreatedBy")%>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="10%">
                                        <HeaderTemplate>
                                            <div>
                                                Lock Until
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblLockUntill" runat="server">
                                            <%# Eval("LockUntil")%>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="10%">
                                        <HeaderTemplate>
                                            <div>
                                                Lock Type
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTierLockType" runat="server">
                                            <%# Eval("TierLockType")%>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="10%">
                                        <HeaderTemplate>
                                            <div>
                                                Reason
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblReason" runat="server">
                                            <%# Eval("TierReason")%>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div class="col text-center">No records found.</div>
                                </EmptyDataTemplate>
                                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                <SortedAscendingHeaderStyle BackColor="#808080" />
                                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                <SortedDescendingHeaderStyle BackColor="#383838" />
                            </asp:GridView>
                        </div>
                    </div>
                    
                    <div class="row p-1 text-right">
                        <div class="col-12">
                            <asp:Button ID="btnViewComment" CssClass="btn btn-info" runat="server" Font-Size="Small"
                                OnClick="btnViewComment_Click" Text="View Comment" Enabled="false"/>
                        </div>
                    </div>

                    <%--Modal for Comment--%>
                    <div id="dvComment" class="modal fade" role="dialog">
                        <div class="modal-dialog modal-dialog-centered">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body p-2">
                                    <div class="row form-group">
                                        <div class="col col-md h-100">
                                            <asp:TextBox ID="txtComments" CssClass="form-control form-control-sm" runat="server" TextMode="MultiLine"
                                                ReadOnly="true" Enabled="false" Height="200px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />

    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/datepairModified.js" type="text/javascript"></script>

    <script type="text/javascript">

        $(document).ready(function () {
            //$('#startDate').datepicker();
            /// $('#endDate').datepicker();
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

        //Show Comment Modal 
        function ShowCommentModal(title) {
            $("#dvComment .modal-title").html(title);
            $("#dvComment").modal({ backdrop: 'static', keyboard: false });
        }
        //Hide Comment Modal
        function HideCommentModal() {
            $('#dvComment').modal('hide');
        }

    </script>
   </ContentTemplate>
  </asp:UpdatePanel>
</asp:Content>
