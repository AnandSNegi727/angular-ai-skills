<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ContactVerificationPopup.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_ContactVerificationPopup" %>

<div id="ContactVerificationPopup" class="modal fade">
    <div class="modal-dialog modal-lg">
        <div class="modal-content" style="width: 820px;">
            <div class="modal-header alert-info">
                <h4 class="modal-title"></h4>
            </div>
            <asp:UpdatePanel runat="server" ID="upContactVerification" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-body">
                        <asp:Panel ID="pnlContactVerification" runat="server" CssClass="pnlEUniversalLimits mt-2">

                            <div class="row" style="width: 810px; max-height:500px;overflow-y:auto;">
                                <div class="col-12 col-md-12">
                                    <asp:GridView ID="gvContactVerification" runat="server" RowStyle-Wrap="true" GridLines="None" OnRowDataBound="gvContactVerification_RowDataBound"
                                        AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap" ShowHeaderWhenEmpty="true">
                                        <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                            NextPageText="Next" LastPageText="Last" />
                                        <EmptyDataTemplate>
                                            <div class="error" align="center">No Data Exist</div>
                                        </EmptyDataTemplate>
                                        <Columns>      
                                            <asp:BoundField HeaderText="" DataField="ReferenceNumber" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol" />
                                            <asp:BoundField HeaderText="Type" DataField="Type" ItemStyle-CssClass="text-wrap borderright borderleft borderbottom" HeaderStyle-CssClass="borderright borderleft" ItemStyle-Width="10%" />
                                            <asp:BoundField HeaderText="Current" DataField="CurrentAddress" ItemStyle-CssClass="text-wrap borderright borderbottom" HeaderStyle-CssClass="borderright" ItemStyle-Width="30%" />
                                            <asp:BoundField HeaderText="Suggested" DataField="SuggestedAddress" ItemStyle-CssClass="text-wrap borderright borderbottom" HeaderStyle-CssClass="borderright" ItemStyle-Width="30%" />
                                            <asp:BoundField HeaderText="Remark" DataField="Remark" ItemStyle-CssClass="text-wrap borderright borderbottom" HeaderStyle-CssClass="borderright" ItemStyle-Width="25%"/>
                                            <asp:BoundField HeaderText="" DataField="ResultCode" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol" />
                                            <asp:TemplateField HeaderStyle-Width="5%" ItemStyle-Width="5%" HeaderText="Accept" ItemStyle-CssClass="borderright borderbottom" HeaderStyle-CssClass="borderright">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkAccept" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="text-right mt-3 mr-2">
                                <div class="col-col-11 col-md-col-11 offset-md-9">
                                    <asp:Button ID="btnCancelContactVerification" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" Font-Size="Small" OnClick="btnCancelContactVerification_Click" />
                                    <asp:Button ID="btnOkContactVerification" runat="server" Text="Ok & Enroll" CssClass="btn btn-sm btn-info" Font-Size="Small" OnClick="btnOkContactVerification_Click" />
                                </div>
                            </div>


                            <div class="text-right mt-3 mr-2" style="margin-top: 15px;">
                                <div class="col-col-12 col-md-col-12">
                                    <asp:Label ID="lblMessage" ForeColor="Red" runat="server"></asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</div>


<script type="text/javascript">
    function ContactVerificationPopupModal(title) {
        $("#ContactVerificationPopup .modal-title").html(title);
        $("#ContactVerificationPopup").modal({ backdrop: 'static', keyboard: false });
    }

    function HideContactVerificationPopupModal() {       
        $('#ContactVerificationPopup').modal('hide');
        $('body').removeClass('modal-open');
        $('body').css('paddingRight', 0);
        $('.modal-backdrop').remove();
    }

</script>

<style type="text/css">
    .hiddencol {
        display: none;
    }

    .borderright{
        border-right: 1px solid #dee2e6;
    }

    .borderleft{
        border-left : 1px solid #dee2e6;
    }

    .borderbottom { 
        border-bottom: 1px solid #dee2e6;
    }

</style>
