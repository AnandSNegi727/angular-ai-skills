<%@ Page Language="C#" CodeBehind="DashBoardPBTAward.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashBoardPBTAward" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <script type="text/javascript">
        function StopParent() {
            //parent.IdStopTimer.click();
        }

        function ShowPromoModal(title) {
            $("#ViewDetailModalPromo .modal-title").html(title);
            $("#ViewDetailModalPromo").modal({ backdrop: 'static', keyboard: false });
        }

        function HideCompModal() {
            $('#ViewDetailModalPromo').modal('hide');
        }
    </script>
</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
    <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <div class="bootstrap-iso">
        <div class="container-fluid">
            <asp:UpdatePanel ID="updDashPromoTransaction" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="row">
                        <div class="col-12 col-sm-12">
                            <div class="card card-outline card-info">
                                <div class="card-header">
                                    <h3 class="card-title"><%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameUniversalPromo %> Transactions</h3>
                                    <div class="card-tools">
                                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                            <i class="fas fa-expand"></i>
                                        </button>
                                    </div>
                                </div>

                                <div class="card-body">
                                    <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnGetResult">
                                        <div class="row">
                                            <div class="col-4 col-md-4 col-sm-4 text-left">
                                                <div class="form-group">
                                                    <asp:Label runat="server" Text="<%$Resources:TRANSACTION_TYPE %>" Visible="false" />
                                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm searchable" />
                                                </div>
                                            </div>
                                            <div class="col-4 col-md-4 col-sm-4 text-left">
                                                <div class="form-group">
                                                    <asp:Label runat="server" Text="<%$Resources:PROPERTY %>" Visible="false" />
                                                    <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable" />
                                                </div>
                                            </div>

                                            <div class="col-4 col-md-4 text-left">
                                                <div class="btn-group btn-group-sm">
                                                    <asp:Button runat="server" CssClass="btn btn-info" Text="<%$Resources:GET_RESULTS %>" ID="btnGetResult" OnClick="btnGetResult_Click"></asp:Button>
                                                    <button type="button" class="btn btn-secondary" onclick="toggleFilter('collapseFilters','btnOverflowSearchIcon')">
                                                        <i id="btnOverflowSearchIcon" class="fa fa-chevron-circle-right"></i>
                                                    </button>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row" id="collapseFilters" style="display: none;">
                                            <div class="col-4 col-md-4 col-sm-4 text-left">
                                                <div class="form-group">
                                                    <asp:Label runat="server" Text="<%$Resources:SOURCE %>" Visible="false" />
                                                    <asp:DropDownList ID="ddlSource" runat="server" CssClass="form-control form-control-sm searchable" />
                                                </div>
                                            </div>
                                            <div class="col-4 col-md-4 col-sm-4 text-left">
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
                                            <div class="col-4 col-md-4 col-sm-4 text-left">
                                                <div class="form-group">
                                                    <asp:Label runat="server" Text="<%$Resources: TO_DATE %>" Visible="false" />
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
                                <div class="col-12 text-center">
                                    <asp:Label ID="lblSearchStatus" runat="server" ForeColor="Red" />
                                </div>
                            </div>
                                    <div id="PromoTransactionGrid" runat="server" class="row">
                                        <div class="col overflow-auto">
                                            <asp:GridView runat="server" ID="playerPromoTransactionsGrid" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="TransactionDateTime,TransactionTypeName" Height="100%" Width="100%" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys" AllowPaging="True" OnRowCommand="playerPromoTransactionsGrid_RowCommand" OnPageIndexChanged="playerPromoTransactionsGrid_PageIndexChanged" OnPageIndexChanging="playerPromoTransactionsGrid_PageIndexChanging" OnRowDataBound="playerPromoTransactionsGrid_RowDataBound">
                                                <EmptyDataTemplate>
                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <label class="text-danger font-weight-bold"><%= Localize("NO_TRANS_AVAILABLE") %></label>
                                                        </div>
                                                    </div>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderStyle-Width="5%" Visible="false">
                                                        <HeaderTemplate>
                                                            <div class="text-center">
                                                                <%=Localize("TRANSACTION_ID") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblTransID" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "TransactionID").ToString()%>'><%# DataBinder.Eval(Container.DataItem, "TransactionID").ToString()%>
                                                                </asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="text-center">
                                                                <%=Localize("DATE_TIME") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblTransDateTime" ToolTip='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>
                                                                </asp:Label>
                                                                <asp:LinkButton ID="lnklblTransDateTime" ToolTip='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>' runat="server" CommandName="view" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "TransactionID").ToString()%>'>
                                             <%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="text-center" title="<%= Globalize("AssetNumberMessage") %>">
                                                                <%=Localize("PROPERTY") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblProperty" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Property").ToString() %>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Property").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Property").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Property").ToString()%>
                                                                </asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="col text-center">
                                                                <%=Localize("TRANSACTION_TYPE") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblOutlet" ToolTip='<%#DataBinder.Eval(Container.DataItem, "TransactionTypeName") != null ? DataBinder.Eval(Container.DataItem, "TransactionTypeName").ToString() : "N/A" %>'>
                                    <%#DataBinder.Eval(Container.DataItem, "TransactionTypeName") != null ? DataBinder.Eval(Container.DataItem, "TransactionTypeName").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "TransactionTypeName").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "TransactionTypeName").ToString() : string.Empty%>
                                                                </asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="col text-center">
                                                                <%=Localize("ORIGINATOR") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblOriginator" ToolTip='<%#DataBinder.Eval(Container.DataItem, "Originator") != null ? DataBinder.Eval(Container.DataItem, "Originator").ToString() : "N/A" %>'>
                                    <%#DataBinder.Eval(Container.DataItem, "Originator") != null ? DataBinder.Eval(Container.DataItem, "Originator").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Originator").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Originator").ToString() : string.Empty%>
                                                                </asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="col text-center">
                                                                <%=Localize("SOURCE") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblUser" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Source").ToString() %>'><%# DataBinder.Eval(Container.DataItem, "Source").ToString().Length > 10 ?  DataBinder.Eval(Container.DataItem, "Source").ToString().Substring(0,10)+ "..." :  DataBinder.Eval(Container.DataItem, "Source").ToString()%>
                                                                </asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="col text-center">
                                                                <%=Localize("USER") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblStatus" ToolTip='<%#DataBinder.Eval(Container.DataItem, "UserName").ToString() %>'>
                                    <%# DataBinder.Eval(Container.DataItem, "UserName").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "UserName").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "UserName").ToString()%>
                                                                </asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="col text-center">
                                                                <%=Localize("AMOUNT") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblAmount" ToolTip='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount")) >= 0 ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) +  DataBinder.Eval(Container.DataItem, "Amount").ToString() : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString() + ")" %>'>
                                       <%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount")) >= 0 ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (DataBinder.Eval(Container.DataItem, "Amount").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Amount").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Amount").ToString()) : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + ((Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))* -1).ToString().Length > 10 ? (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString().Substring(0,10) + "..." : (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString()) + ")" %>            
                                                                </asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="col text-center">
                                                                <%=Localize("EXPIRES_ON") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label runat="server" ID="lblValue" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "ExpirationDateTime") != null ?  DataBinder.Eval(Container.DataItem, "ExpirationDateTime").ToString() : "NA"%>'>
                                 <%# DataBinder.Eval(Container.DataItem, "ExpirationDateTime") != null ? DataBinder.Eval(Container.DataItem, "ExpirationDateTime").ToString() :  "NA" %>
                                                                </asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <div class="col text-center">
                                                                <%=Localize("UNIVERSAL") %>
                                                            </div>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <div class="text-center">
                                                                <asp:Label ID="lblIsUniversal" runat="server"></asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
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
            <div class="bootstrap-iso">
                <div id="ViewDetailModalPromo" class="modal fade">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header bg-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                            <asp:UpdatePanel runat="server" ID="upPromoModal" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-12" style="height: 370px !important; overflow-x: auto;">
                                                <asp:GridView runat="server" ID="promoDetailsGridView" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="TransactionDateTime,TransactionType" Height="100%" Width="100%" GridLines="None" CssClass="table table-head-fixed text-nowrap" HeaderStyle-Height="5%" AllowPaging="True" OnRowDataBound="promoDetailsGridView_RowDataBound" OnPageIndexChanged="promoDetailsGridView_PageIndexChanged" OnPageIndexChanging="promoDetailsGridView_PageIndexChanging">
                                                    <EmptyDataTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <label class="text-danger font-weight-bold"><%=Localize("NO_TRANS_AVAILABLE") %></label>
                                                            </div>
                                                        </div>
                                                    </EmptyDataTemplate>
                                                    <Columns>
                                                        <asp:TemplateField HeaderStyle-Width="10%">
                                                            <HeaderTemplate>
                                                                <div class="col text-center">
                                                                    <%=Localize("DATE_TIME") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <div class="col text-center">
                                                                    <asp:Label runat="server" ID="lblTransDateTime" ToolTip='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>
                                                                    </asp:Label>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-Width="10%">
                                                            <HeaderTemplate>
                                                                <div class="col text-center" title="<%= Globalize("AssetNumberMessage") %>">
                                                                    <%=Localize("PROPERTY") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <div class="col text-center">
                                                                    <asp:Label runat="server" ID="lblProperty" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Property").ToString() %>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Property").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Property").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Property").ToString()%>
                                                                    </asp:Label>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-Width="10%">
                                                            <HeaderTemplate>
                                                                <div class="col text-center">
                                                                    <%=Localize("TRANSACTION_TYPE") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <div class="col text-center">
                                                                    <asp:Label runat="server" ID="lblOutlet" ToolTip='<%#DataBinder.Eval(Container.DataItem, "TransactionType") != null ? DataBinder.Eval(Container.DataItem, "TransactionType").ToString() : "N/A" %>'>
                                    <%#DataBinder.Eval(Container.DataItem, "TransactionType") != null ? DataBinder.Eval(Container.DataItem, "TransactionType").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "TransactionType").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "TransactionType").ToString() : string.Empty%>
                                                                    </asp:Label>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-Width="10%">
                                                            <HeaderTemplate>
                                                                <div class="col text-center">
                                                                    <%=Localize("SOURCE") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <div class="col text-center">
                                                                    <asp:Label runat="server" ID="lblUser" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Source").ToString() %>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Source").ToString().Length > 10 ?  DataBinder.Eval(Container.DataItem, "Source").ToString().Substring(0,10)+ "..." :  DataBinder.Eval(Container.DataItem, "Source").ToString()%>
                                                                    </asp:Label>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderStyle-Width="12%">
                                                            <HeaderTemplate>
                                                                <div class="col text-center">
                                                                    <%=Localize("AMOUNT") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <div class="col text-center">
                                                                    <asp:Label runat="server" ID="lblAmount" ToolTip='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount")) >= 0 ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) +  DataBinder.Eval(Container.DataItem, "Amount").ToString() : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString() + ")" %>'>
                                       <%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount")) >= 0 ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (DataBinder.Eval(Container.DataItem, "Amount").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Amount").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Amount").ToString()) : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + ((Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))* -1).ToString().Length > 10 ? (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString().Substring(0,10) + "..." : (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString()) + ")" %>            
                                                                    </asp:Label>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-Width="12%">
                                                            <HeaderTemplate>
                                                                <div class="col text-center">
                                                                    <%=Localize("EXPIRES_ON") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <div class="text-center">
                                                                    <asp:Label runat="server" ID="lblExpirationDate" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "ExpirationDateTime") != null ?  DataBinder.Eval(Container.DataItem, "ExpirationDateTime").ToString() : "NA"%>'>
                                 <%# DataBinder.Eval(Container.DataItem, "ExpirationDateTime") != null ?  DataBinder.Eval(Container.DataItem, "ExpirationDateTime").ToString() : "NA"%>
                                                                    </asp:Label>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-Width="10%">
                                                            <HeaderTemplate>
                                                                <div class="col text-center">
                                                                    <%=Localize("UNIVERSAL") %>
                                                                </div>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <div class="col text-center">
                                                                    <asp:Label runat="server" ID="lblIsUniversal" ToolTip='<%# Convert.ToInt32(DataBinder.Eval(Container.DataItem, "PropertyGroupID").ToString()) == 0 ?  "Y" :  string.Empty%>'>
                                    <%# Convert.ToInt32(DataBinder.Eval(Container.DataItem, "PropertyGroupID").ToString()) == 0 ?  "Y" :  "N"%>
                                                                    </asp:Label>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>

                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%-- </form>--%>
    <%--<script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>--%>
    <script type="text/javascript">

        function RenderDatePicker() {
            $("#startDate").datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true
            }).on('clearDate', function (selected) {
                $('#endDate').datepicker('setStartDate', null);
            });

            $("#endDate").datepicker({
                format: 'dd-mm-yyyy',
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

        $(document).ready(function () {
            //RenderDatePicker();
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                //RenderDatePicker();
            });
        });

    </script>
    <%--</body>
</html>--%>
</asp:Content>
