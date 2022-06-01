<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PageNotFound.aspx.cs" Inherits="ATI.Loyalty.WebApp.PageNotFound" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=11" />
    <title>OASIS LOYALTY</title>
    <link rel="icon" type="image/png" href="Images/Logo/logo.ico"/>

    <!--meta tags-->
    <meta name="keywords" content="Oasis Loyalty" />
    <meta name="keywords" content="Oasis Loyalty" />
    <meta name="description" content="Oasis Loyalty Web App" />
    <!--stylesheets-->
    <link href="Themes/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/ionicons.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/overlayScrollbars/css/OverlayScrollbars.min.css" rel="stylesheet" />    
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <!-- summernote -->
    <link href="Themes/plugins/summernote/summernote-bs4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="CSS/CustomGridView.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
<style>
    body { background-image: url(data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABoAAAAaCAYAAACpSkzOAAAABHNCSVQICAgIfAhkiAAAAAlwSFlzAAALEgAACxIB0t1+/AAAABZ0RVh0Q3JlYXRpb24gVGltZQAxMC8yOS8xMiKqq3kAAAAcdEVYdFNvZnR3YXJlAEFkb2JlIEZpcmV3b3JrcyBDUzVxteM2AAABHklEQVRIib2Vyw6EIAxFW5idr///Qx9sfG3pLEyJ3tAwi5EmBqRo7vHawiEEERHS6x7MTMxMVv6+z3tPMUYSkfTM/R0fEaG2bbMv+Gc4nZzn+dN4HAcREa3r+hi3bcuu68jLskhVIlW073tWaYlQ9+F9IpqmSfq+fwskhdO/AwmUTJXrOuaRQNeRkOd5lq7rXmS5InmERKoER/QMvUAPlZDHcZRhGN4CSeGY+aHMqgcks5RrHv/eeh455x5KrMq2yHQdibDO6ncG/KZWL7M8xDyS1/MIO0NJqdULLS81X6/X6aR0nqBSJcPeZnlZrzN477NKURn2Nus8sjzmEII0TfMiyxUuxphVWjpJkbx0btUnshRihVv70Bv8ItXq6Asoi/ZiCbU6YgAAAABJRU5ErkJggg==);}
    .error-template {padding: 40px 15px;text-align: center;}
    .error-actions {margin-top:15px;margin-bottom:15px;}
    .error-actions .btn { margin-right:10px; }
</style>
</head>
<body>
    <div class="container">
        <div class="row align-items-center">
            <div class="col-md-12 align-self-center">
                <div class="error-template">
                    <h1><%= Localize("PageHeader") %></h1>
                    <div class="error-details">
                       <%= Localize("PageText") %>
                    </div>
                    <div class="error-actions">
                        <a href="home.aspx" class="btn btn-info btn-lg"><span class="fa fa-home"></span><%= Localize("HomeText") %></a>
                        <a href="javascript: history.go(-1)" class="btn btn-default btn-lg"><span class="fa fa-arrow-left"></span><%= Localize("BackText") %></a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</body>
</html>
