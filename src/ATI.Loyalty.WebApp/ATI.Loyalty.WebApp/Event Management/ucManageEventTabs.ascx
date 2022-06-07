<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucManageEventTabs.ascx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.UcManageEventTabs" %>

<div class="card">
    <div class="card-header">
        <ul class="card-title nav nav-pills ml-auto p-2">
            <li class="nav-item">
                <asp:LinkButton ID="btnMasterEvent" runat="server" CssClass="nav-link" Text="Master Event" OnClick="btnCommon_Click" />
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="btnSchedule" runat="server" CssClass="nav-link" Text="Schedule" OnClick="btnCommon_Click" />
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="btnEventType" runat="server" CssClass="nav-link" Text="Event Type" OnClick="btnCommon_Click" />
            </li>
        </ul>

        <div class="card-tools mt-4 p-2">
            <asp:LinkButton ID="lnkRefresh" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Refresh">
                                            <i class="fas fa-sync-alt"></i>     
            </asp:LinkButton>
        </div>
    </div>
</div>
