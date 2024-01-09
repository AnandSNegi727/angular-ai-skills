<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_AdjustmentTransactionPopup.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_AdjustmentTransactionPopup" %>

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
                    <div class="modal-body" style="max-height:440px;overflow-y:auto;">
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
                                    <asp:Label ID="lblBucketView" runat="server" Text="<%$Resources:BUCKET_COLON %>"></asp:Label>
                                    <asp:TextBox ID="txtBucketView" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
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
                            <div class="col-md-6 col-sm-6 text-left" runat="server" id="outletDiv">
                                <div class="form-group">
                                    <asp:Label ID="lblOutlet" runat="server" Text="<%$Resources:OUTLET_EGM_COLON %>"></asp:Label>
                                    <asp:TextBox ID="txtOutlet" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6 col-sm-6 text-left" runat="server" id="externalUserDiv">
                                <div class="form-group">
                                    <asp:Label ID="lblExternalUser" runat="server" Text="<%$Resources:ExternalUser %>"></asp:Label>
                                    <asp:TextBox ID="txtExternalUser" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div id="dvComment" runat="server" class="row">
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
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</div>


<script type="text/javascript">
    function ShowNonCompModal(title, transactionType) {
        $("#ViewDetailModalNonComp .modal-title").html(title);
        $("#ViewDetailModalNonComp").modal({ backdrop: 'static', keyboard: false });
        //Show/Hide comment div based on transactionType
        if (transactionType == 'Expired') { $("div#dvComment").hide(); }
        else { $("div#dvComment").show(); }
    }

    function HideNonCompModal() {
        $('#ViewDetailModalNonComp').modal('hide');
    }

</script>

<style type="text/css">
    
</style>
