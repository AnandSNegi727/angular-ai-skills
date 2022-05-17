<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ManageTripTabs.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_ManageTripTabs" %>

<div class="col-12 col-md-12">
    <ul class="nav nav-pills p-2">
        <li class="nav-item">
            <asp:LinkButton ID="btnTrip" runat="server"  PostBackUrl="~/ManageTripStartSetup.aspx?tab=1" CssClass="nav-link" Text="Trip" ToolTip="Trip" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripType" runat="server"  PostBackUrl="~/ManageTripStartSetup.aspx?tab=2" CssClass="nav-link" Text="Trip Type" ToolTip="Trip Type" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripCriteria" runat="server"  PostBackUrl="~/ManageTripStartSetup.aspx?tab=3"  CssClass="nav-link" Text="Trip Criteria" ToolTip="Trip Criteria" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripStart" runat="server"  PostBackUrl="~/ManageTripStartSetup.aspx?tab=4" CssClass="nav-link" Text="Trip Start" ToolTip="Trip Start" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripPropertyGroup" runat="server" PostBackUrl="~/ManageTripStartSetup.aspx?tab=5" CssClass="nav-link" Text="Property Groups" ToolTip="Property Groups" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripViews" runat="server"  PostBackUrl="~/ManageTripStartSetup.aspx?tab=6" CssClass="nav-link" Text="Trip Views" ToolTip="Trip Summary Views" />
        </li>
        <li class="nav-item">
            <asp:LinkButton ID="btnTripsDetailView" runat="server"  PostBackUrl="~/ManageTripStartSetup.aspx?tab=7" CssClass="nav-link" Text="Trip Details Views" ToolTip="Trip Details Views" />
        </li>
    </ul>
</div>
