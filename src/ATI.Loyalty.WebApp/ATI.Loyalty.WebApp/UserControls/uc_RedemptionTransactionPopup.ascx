<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_RedemptionTransactionPopup.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_RedemptionTransactionPopup" %>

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


<script type="text/javascript">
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

</script>