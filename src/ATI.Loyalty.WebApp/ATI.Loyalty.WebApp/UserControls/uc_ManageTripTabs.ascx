<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ManageTripTabs.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_ManageTripTabs" %>

<div class="col-12 col-md-12">
    <ul class="nav nav-pills p-2">
        <li class="nav-item">
            <asp:LinkButton ID="btnTrip" runat="server" CssClass="nav-link" Text="<%$Resources:TRIP %>" ToolTip="<%$Resources:TRIP %>" OnClick="btnTrip_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripType" runat="server" CssClass="nav-link" Text="<%$Resources:TRIP_TYPE %>" ToolTip="<%$Resources:TRIP_TYPE %>" OnClick="btnTrip_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripCriteria" runat="server"  CssClass="nav-link" Text="<%$Resources:TRIP_CRITERIA %>" ToolTip="<%$Resources:TRIP_CRITERIA %>" OnClick="btnTrip_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripStart" runat="server"  CssClass="nav-link" Text="<%$Resources:TRIP_START %>" ToolTip="<%$Resources:TRIP_START %>" OnClick="btnTrip_Click" OnClientClick="return LaunchAlertPopUp(this)" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripPropertyGroup" runat="server"  CssClass="nav-link" Text="<%$Resources:PROPERTY_GROUPS %>" ToolTip="<%$Resources:PROPERTY_GROUPS %>" OnClick="btnTrip_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripViews"  runat="server" CssClass="nav-link" Text="<%$Resources:TRIP_SUMMARY_VIEWS %>" ToolTip="<%$Resources:TRIP_SUMMARY_VIEWS %>" OnClick="btnTrip_Click" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripsDetailView" runat="server" CssClass="nav-link" Text="<%$Resources:TRIP_DETAILS_VIEWS %>" ToolTip="<%$Resources:TRIP_DETAILS_VIEWS %>" OnClick="btnTrip_Click" />
        </li>
    </ul>
</div>

<div id="ViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"><%= Localize("MANAGE_TRIP_DEFINITIONS") %></h4>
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
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="<%$Resources:CANCEL %>" CssClass="btn btn-sm btn-secondary" OnClick="btnDialogCancel_Click" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="<%$Resources:OK %>" CssClass="btn btn-sm btn-info" OnClick="btnDialogOK_Click" />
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
