<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ManageGroupRewardsTabs.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_ManageGroupRewardsTabs" %>

<div class="col col-md">
    <ul class="nav nav-pills">
        <li class="nav-item">
            <asp:LinkButton ID="btnGroup" runat="server" CssClass="nav-link" Text="Group Setup" ToolTip="Group Setup" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnContactPerson" runat="server"  CssClass="nav-link" Text="Point Of Contact" ToolTip="Point Of Contact" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnOptions" runat="server"  CssClass="nav-link" Text="Options" ToolTip="Options" OnClick="btnGroup_Click" />
        </li>                     
        <li class="nav-item">
            <asp:LinkButton ID="btnPatrons" runat="server"  CssClass="nav-link" Text="Patrons" ToolTip="Patrons" OnClick="btnGroup_Click" />
        </li>  
         <li class="nav-item">
            <asp:LinkButton ID="btnGroupBalanceRundown" runat="server"  CssClass="nav-link" Text="Balance Rundown" ToolTip="Balance Rundown" OnClick="btnGroup_Click" />
        </li>  
    </ul>
</div>

<div id="ViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title" >Manage Groups</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span>"Do you want to continue without saving your changes?"</span>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnDialogCancel_Click" OnClientClick="return HideWarningModal();" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="Ok" CssClass="btn btn-sm btn-info" OnClick="btnDialogOK_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>


<script type="text/javascript">
    function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
            $('.modal-backdrop').hide();
        };
</script>
