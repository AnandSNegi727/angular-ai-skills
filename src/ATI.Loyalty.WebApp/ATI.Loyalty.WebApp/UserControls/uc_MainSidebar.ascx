<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_MainSidebar.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_MainSidebar" %>
<aside class="main-sidebar sidebar-dark-primary elevation-4">
    <style type="text/css">
        .sidebar{
            padding-left:0px!important;
            padding-right:0px!important;
        }
        .brand-link.text-sm .brand-image, .text-sm .brand-link .brand-image {
            height: 33px;
            width: 33px;
        }
    </style>
    <!-- Brand Logo -->
    <%-- option 1 --%>
    <a href="home.aspx" class="brand-link">
        <img src="Images/Logo/logo-icon-option-2.png" alt="OASIS LOYALTY" class="brand-image img-circle">
        <div style="padding-top: 1px;">
            <span class="brand-text font-weight-light">OASIS LOYALTY</span>
        </div>
    </a>

    <%-- option 2 --%>
    <a href="home.aspx" class="brand-link displayNone">
        <img src="Images/Logo/logo-option-2-small.png" alt="OASIS LOYALTY" class="brand-image" style="opacity: .8">
        <span class="brand-text font-weight-light">&nbsp;</span>
    </a>

    <%-- option 3 --%>
    <a href="home.aspx" class="brand-link displayNone">
        <img src="Images/Logo/logo-option-2.png" alt="OASIS LOYALTY" class="brand-image" style="opacity: .8">
        <img src="Images/Logo/logo-option-259.png" alt="OASIS LOYALTY" class="brand-image displayNone" style="opacity: .8">
        <span class="brand-text font-weight-light">&nbsp;</span>
    </a>

    <!-- Sidebar -->
    <div id="dvSideBar" runat="server" class="sidebar">
        <!-- Sidebar user panel (optional) -->
        <div class="user-panel mt-3 mb-1 d-flex">
            <div class="form-inline">
                <div class="input-group" data-widget="sidebar-search">
                    <input id="txtMenuSearch" class="form-control form-control-sidebar" readonly style="background-color:#3f474e !important;" onfocus="this.removeAttribute('readonly');" autocomplete="off" type="search" placeholder="Search" aria-label="Search">
                    <div class="input-group-append">
                        <button class="btn btn-sidebar">
                            <i class="fas fa-search fa-fw"></i>
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Sidebar Menu -->
        <nav class="mt-2">
            <ul id="sideMenus" class="nav nav-pills nav-sidebar nav-collapse-hide-child nav-child-indent flex-column" data-widget="treeview" role="menu" data-accordion="false">

                <%
                    var menuDetailsInfos = (List<ATI.Loyalty.WebApp.Entity.MenuDetailsInfo>)Session["MenuDetails"];
                    var parentMenus = menuDetailsInfos.Where(menu => menu.ParentAccessMenuId.Equals(0) && menu.HasAccess.Equals("Y"));
                    foreach (var menu in parentMenus)
                    {
                        string menuToolTip = menu.DisplayName;
                        string cssClass = string.Empty;
                        string bottomMargin = string.Empty;
                        if (menu.MenuName.Equals("PLAYER"))
                        {
                            cssClass = "fa-user";
                        }
                        else if (menu.MenuName.Equals("CONFIGMENU"))
                        {
                            cssClass = "fa-cog";
                        }
                        else if (menu.MenuName.Equals("ADMIN"))
                        {
                            cssClass = "fa-lock";
                            bottomMargin = "margin-bottom:10%;";
                        }
                        var childMenus = menuDetailsInfos.Where(cmenu => cmenu.ParentAccessMenuId.Equals(menu.AccessMenuId)
                        && (cmenu.HasAccess.Equals("Y") || cmenu.MenuName.Equals("PlayerArchivalStatus_Popup", StringComparison.InvariantCultureIgnoreCase)));

                %>
                <li class="nav-item" id="nav_<%:menu.MenuName%>" menutype="parent" style="margin-top:1px;<%: bottomMargin%>">
                    <a href="#" class="nav-link">
                        <i class="nav-icon fas <%: cssClass %>"></i>
                        <p>
                            <%: menu.DisplayName %>
                            <i class="fas fa-angle-right right"></i>
                        </p>
                    </a>

                    <% if (menu.HasSubMenu)
                        { %>
                    <ul class="nav nav-treeview" style="display: none;">
                        <% foreach (var childMenu in childMenus)
                            {%>
                        <%= HttpUtility.HtmlDecode(RenderChildMenu(childMenu)) %>
                        <%} %>
                    </ul>
                </li>
                <%} %>

                <%} %>
            </ul>
        </nav>
    </div>
</aside>


<script type="text/javascript">
    function LoadPlayerDashBoard() {
        self.parent.location = parent.document.URL;
    }
</script>
