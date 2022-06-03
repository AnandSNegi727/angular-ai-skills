<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AwardsUploadEngine.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.AwardsUploadEngine" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <!--stylesheets-->
    <link href="Themes/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/ionicons.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>
    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>




</head>
<body>
    <form id="form" runat="server" enctype="multipart/form-data">
        <asp:ScriptManager ID="scriptManager" runat="server" />
        <script type="text/javascript"> 

            // Add the following code if you want the name of the file appear on select

            function showFileName(event) {
                var infoArea = document.getElementById('lblFileName');
                // the change event gives us the input it occurred in 
                var input = event.srcElement;
                // the input has an array of files in the `files` property, each one has a name that you can use. We're just using the name here.
                var fileName = input.files[0].name;
                // use fileName however fits your app best, i.e. add it into a div          
                infoArea.innerHTML = fileName;
            }

            function OpenDialog() {
                var infoArea = document.getElementById('lblFileName');
                infoArea.innerHTML = "Choose File";
                document.getElementById('fileUpload').trigger('click');
            }


            function pageLoad(sender, args) {
                //Register the form and upload elements
                window.parent.register(
                    $get('<%= this.form.ClientID %>'),
                $get('<%= this.fileUpload.ClientID %>')
            );
            }

        </script>
        <div class="custom-file">
            <asp:FileUpload ID="fileUpload" runat="server" CssClass="custom-file-input" accept=".csv,.xlsx" onchange="showFileName(event);" onclick="OpenDialog();" /><br />
            <label id="lblFileName" class="custom-file-label" for="fileUpload"><%= Localize("CHOOSE_FILE") %></label>
        </div>
        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="* Only Files with CSV/XLSX extensions are allowed!"
            ValidationExpression="(.*\.([cC][sS][vV]|xlsx)$)" ControlToValidate="fileUpload"
            SetFocusOnError="true" CssClass="red small-text" Display="Dynamic"></asp:RegularExpressionValidator>
    </form>
</body>
</html>
