<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ManageGroupRewardsTabs.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_ManageGroupRewardsTabs" %>

<style>
    .backbutton
    {
        margin-left : auto;
        margin-right : 0;
    }
</style>
<div class="col col-md">
    <ul class="nav nav-pills">
        <li class="nav-item">
            <asp:LinkButton ID="btnGroup" runat="server" CssClass="nav-link" Text="<%$Resources:GROUPSETUP%>" ToolTip="<%$Resources:GROUPSETUP%>" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnContactPerson" runat="server" CssClass="nav-link" Text="<%$Resources:POINTOFCONTACT %>" ToolTip="<%$Resources:POINTOFCONTACT %>" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnOptions" runat="server" CssClass="nav-link" Text="<%$Resources:OPTIONS %>" ToolTip="<%$Resources:OPTIONS %>" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnPatrons" runat="server" CssClass="nav-link" Text="<%$Resources:PATRONS %>" ToolTip="<%$Resources:PATRONS %>" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnGroupBalanceRundown" runat="server" CssClass="nav-link" Text="<%$Resources:BALANCERUNDOWN %>" ToolTip="<%$Resources:BALANCERUNDOWN %>" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnGroupGamingStatistics" runat="server" CssClass="nav-link" Text="<%$Resources:GROUP_GAMING_STATISTICS %>" ToolTip="<%$Resources:GROUP_GAMING_STATISTICS %>" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnGroupProfitability" runat="server" CssClass="nav-link" Text="<%$Resources:GROUP_PROFITABILITY%>" ToolTip="<%$Resources:GROUP_PROFITABILITY%>" OnClick="btnGroup_Click" />
        </li>
        <li class="nav-item backbutton">
            <asp:LinkButton ID="btnBacktoGroupManagement" runat="server" CssClass="nav-link active" Text="Back" ToolTip="<%$Resources:BACK_TO_GROUP_MANAGEMENT %>" OnClick="btnBacktoGroupManagement_Click" />
        </li>         
    </ul>
</div>

<div id="ViewWarningModal" class="modal fade">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header bg-warning">
                <h4 class="modal-title"><%= Localize("MANAGE_GROUPS") %></h4>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-body">
                        <div class="row">
                            <div class="form-group col-12 col-md-12 text-center">
                                <span><%=Localize("CONTINUE_TEXT") %></span>
                            </div>
                        </div>

                    </div>

                    <div class="modal-footer">
                        <div class="row pt-2">
                            <div class="col-12">
                                <asp:Button ID="btnDialogCancel" runat="server" Text="<%$Resources:CANCEL%>" CssClass="btn btn-sm btn-secondary" OnClick="btnDialogCancel_Click" OnClientClick="return HideWarningModal();" />
                                <asp:Button ID="btnDialogOK" runat="server" Text="<%$Resources:OK%>" CssClass="btn btn-sm btn-info" OnClick="btnDialogOK_Click" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</div>

<div id="ViewGroupWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title" ><%= Localize("MANAGE_GROUPS") %></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span><%=Localize("GROUP_TEXT") %></span>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                   <asp:Button ID="btnGroupOk" runat="server" Text="<%$Resources:OK%>" CssClass="btn btn-sm btn-info" OnClientClick="return HideGroupWarningModal();" />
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
    function ShowGroupWarningModal() {
        setTimeout(function () { $("#ViewGroupWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
    };

    function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
            $('.modal-backdrop').hide();
    };
    function HideGroupWarningModal() {
        $('#ViewGroupWarningModal').modal('hide');
        $('.modal-backdrop').hide();
    };
</script>
