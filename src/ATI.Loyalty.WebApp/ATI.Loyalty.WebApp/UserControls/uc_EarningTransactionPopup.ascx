<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_EarningTransactionPopup.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_EarningTransactionPopup" %>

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
<asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />


<script type="text/javascript">
    function ShowEarningDetailsModal() {
        $("#ViewEarningDetailsModal .modal-title").html('<%= Localize("Details") %>');
        $("#ViewEarningDetailsModal").modal({ backdrop: 'static', keyboard: false });
    }

    function HideEarningDetailsModal() {
        $('#ViewEarningDetailsModal').modal('hide');
    }

</script>

<style type="text/css">
    
</style>
