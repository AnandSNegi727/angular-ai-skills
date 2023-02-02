<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintCompIssued.aspx.cs" Inherits="ATI.Loyalty.WebApp.PrintCompIssued" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
     <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    
	<!--stylesheets-->
	<link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <!--<link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />-->
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />

	<!--[if IE 7]>
<link rel="stylesheet" href="styles/layout-ie7.css" type="text/css">
<![endif]-->

	<!--javascript-->
	<script src="JS/script.js" language="javascript" type="text/javascript"></script>
	<!--Model window script-->

<%--    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.6.2/jquery.min.js"></script>
--%>    

    <script src="JS/jquery.min.js" type="text/javascript"></script>

    <!--Model window script-->
    <script language ="javascript" type="text/javascript">

        function printPartOfPage(elementId) {
            var printContent = document.getElementById(elementId);
            var windowUrl = 'about:blank';
            var uniqueName = new Date();
            var windowName = 'Print' + uniqueName.getTime();
            var printWindow = window.open(windowUrl, windowName, 'left=50000,top=50000,width=0,height=0');

            printWindow.document.write(printContent.innerHTML);
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
            printWindow.close();
        }
        
        function Cancel() 
        {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }
        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }
        
      $(document).ready(function() {

            //Put in the DIV id you want to display
            //		launchWindow('#dialog1');

            //if Close button is clicked
            $('.window #close').click(function() {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function() {
                $('#mask').hide();
                $('.window').hide();
            });

            //if mask is clicked
            //		$('#mask').click(function () {
            //			$(this).hide();
            //			$('.window').hide();
            //		});
        });
        </script>
</head>
<body>
    <form id="form1" runat="server">
    <div style = "padding-left:20px;">
    <table >
    <tr>
    <td></td>
    </tr>
    <tr>
    <td><asp:Label ID="lblamt"  runat="server"></asp:Label></td>
    </tr>
     <tr>
    <td><asp:Label ID="lblcompitem" runat="server"></asp:Label></td>
    </tr>
     <tr>
    <td><asp:Label ID="lblsuccess"  runat="server"></asp:Label></td>
    </tr>
     <tr>
    <td><asp:Label ID="lblname"  runat="server"></asp:Label></td>
    </tr>
    <tr>
    <td><asp:Label ID="lblCompIdNo"  runat="server"></asp:Label></td>
    </tr>
    <tr>
    <td>
    <div id="divPrint" runat="server" style="display:none"></div>
    </td>
    </tr>
        <tr>
    <td style = "padding-left:100px;">
    <img src="Images/PrintOk-btn.png" onclick="closePopUp();" alt="Close"
                                    width="70" height="30" />
    </td>
    </tr>
    </table>
    </div>
    </form>
</body>
</html>
