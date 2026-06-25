<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_MainHeaderControl.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.MainHeaderControl" %>

<style>
    .navbar-nav > .user-menu > .dropdown-menu {
        min-width: 0 !important;
        width: 98px;
    }
</style>

<!-- Navbar -->
<nav class="main-header navbar navbar-expand navbar-white navbar-light">
    <!-- Left navbar links -->
    <ul class="navbar-nav">
        <li class="nav-item">
            <a class="nav-link" data-widget="pushmenu" href="#" role="button"><i class="fas fa-bars"></i></a>
        </li>
        <%-- <li class="nav-item d-none d-sm-inline-block">
                <a href="index3.html" class="nav-link">Home</a>
              </li>--%>
    </ul>

    <!-- Right navbar links -->
    <ul class="navbar-nav ml-auto">
      
       
        
        <%-- Logged in user's property start  --%>
        
        <li class="nav-item dropdown user-menu">
            <a id="userProperty1" runat="server" href="#" class="nav-link dropdown-toggle" data-toggle="dropdown" aria-expanded="false">
                 <i class="fas fa-bookmark"></i>
                <span class="badge bg-danger">Scarlet PB</span>
                <asp:Image ID="ImgBadge" runat="server" class="user-image img-circle elevation-2" Visible="false" />
            </a>
        </li>


        <%-- Logged in user start --%>
        <li class="nav-item dropdown user-menu">
            <a id="dropdownSubMenu1" href="#" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false" class="nav-link dropdown-toggle">
                <i class="fas fa-user"></i>
                <span id="loggedInUserName" runat="server"></span>
            </a>
            <ul aria-labelledby="dropdownSubMenu1" class="dropdown-menu border-0 shadow" style="left: 0px; right: inherit;">
                <li>
                    <a href="~/SessionOut.aspx" class="dropdown-item">
                        <i class="fas fa-sign-out-alt"></i>
                        Logout
                    </a>
                </li>
            </ul>
        </li>
        <%-- Logged in user end --%>



        <li class="nav-item dropdown user-menu" style="display: none;">

            <a href="#" class="nav-link dropdown-toggle" data-toggle="dropdown" aria-expanded="false">
                <i class="fas fa-user"></i>
                <%-- <span class="d-none d-md-inline" id="loggedInUserName" runat="server"></span>--%>
            </a>
            <ul class="dropdown-menu dropdown-menu-right" style="left: inherit; right: 0px;">
                <!-- User image -->
                <%--<li class="user-header bg-primary">
                    <img src="themes/dist/img/user2-160x160.jpg" class="img-circle elevation-2" alt="User Image" />
                    <p>
                        Oladmin - Aadministrator
                       <small>Member since Nov. 2012</small>
                    </p>
                </li>--%>
                <!-- Menu Body -->
                <%-- <li class="user-body" style="display: none;">
                    <div class="row">
                        <div class="col-4 text-center">
                            <a href="#">Followers</a>
                        </div>
                        <div class="col-4 text-center">
                            <a href="#">Sales</a>
                        </div>
                        <div class="col-4 text-center">
                            <a href="#">Friends</a>
                        </div>
                    </div>
                </li>--%>
                <!-- Menu Footer-->
                <li class="user-footer">
                    <%--<a href="#" class="btn btn-default btn-flat">Profile</a>
                     <a href="#" class="btn btn-default btn-flat float-right">Sign out</a>--%>
                    <%-- <asp:LinkButton ID="lnkLogout" CssClass="btn btn-default btn-flat float-right" runat="server" PostBackUrl="~/SessionOut.aspx" Text="Logout"> 
                    </asp:LinkButton>--%>
                </li>
            </ul>
        </li>
    </ul>
</nav>
<!-- /.navbar -->
