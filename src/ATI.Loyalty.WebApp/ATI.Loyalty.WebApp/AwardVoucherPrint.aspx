<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AwardVoucherPrint.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.AwardVoucherPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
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

    <style type="text/css">
        @media print {
            #printbtn {
                display: none;
            }

            .slimScrollDiv,
            #PrintDiv {
                overflow: visible !important;
            }

            .pgbreak {
                page-break-after: always;
            }
        }
    </style>
    <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="JS/scroll.js"></script>
    <script type="text/javascript" src="JS/jquery.slimscroll.js"></script>
    <script type="text/javascript" >

        function printAwardRedeemPrize(printTemplate) {
            ATILoyaltyAssistInie("ATI.Loyalty.Assist:PRN[" + document.getElementById('hidkey').value + "] [" + printTemplate + "] [A]");
        }

        function ATILoyaltyAssistInie(url) {
            var myWindow, success = false;
            myWindow = window.open('', '', 'width=550,height=200');
            myWindow.document.write("<iframe width=10 height=10 style='visibility:hidden;display:none' src='" + url + "'></iframe>");
            setTimeout(function () {
                try {
                    myWindow.location.href;
                    success = true;
                    myWindow.close();
                } catch (ex) {
                    myWindow.close();
                    alert("Protocol is not defined to launch required application.");
                }
            }, 5000);
        }
    </script>
    <script language="JavaScript">
        function printPartOfPage(elementId) {
            var printContent = document.getElementById(elementId);
            var windowUrl = 'about:blank';
            var uniqueName = new Date();
            var windowName = 'Print' + uniqueName.getTime();
            var printWindow = window.open(windowUrl, uniqueName, 'left=50000,top=50000,width=0,height=0');

            printWindow.document.write(printContent.innerHTML);
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
            printWindow.close();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="PrintDiv" align="center">
            <div id="divPrint" runat="server"></div>
            <img src="Images/print-btn.png" onclick="JavaScript:printPartOfPage('divPrint');" id="printbtn" alt="Print Btn" />
             <asp:HiddenField runat="server" ID="hidkey" />
        </div>
    </form>
    <script type="text/javascript">
        $(function () {
            $('#PrintDiv').slimScroll({
                alwaysVisible: true,
                height: '445px',
            });
        });
    </script>
</body>
</html>
