<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomContent.aspx.cs" Inherits="ATI.Loyalty.WebApp.CustomContent"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script type="text/javascript">

         function OpenCustomContent(menuOption) {
           //closing the parent dialog box
           //parent.dialog1.style.display = 'None';
           //parent.mask.style.display = 'None';

           //checking current browser is Internet Explorer
           var isIE = !!document.documentMode || (navigator.userAgent.indexOf("MSIE") != -1) || false;
           var isOpenInChrome = ("<%=IsOpenInChrome%>" === 'True');

           //If current browser is IE and new tab open in Chrome
           if (isIE && isOpenInChrome) {
               try {
                   var shell = new window.ActiveXObject("WScript.Shell");
                   shell.run("chrome <%=CustomURL%>");
               }
               catch (e) {
                   if (e.name === "TypeError" || e.name === "Error") {
                       if (e.number == "-2147024894") {
                           window.alert("Google chrome is not installed. Please contact your IT Administrator to install that.");
                       }
                       else {
                           window.alert("ActiveX control is disabled. Please contact your IT Administrator to add  OasisLoyalty Web App Website as a Trusted Site under Internet Options\\Security Settings.");
                       }
                   }
               }
           }
           else {
               var win = window.open("<%=CustomURL%>", '_blank');
               win.focus();
             }


             if (menuOption == "False") {                
                 location.href = document.referrer;
             }
           
        }
     </script>
</head>
<body>
    <form id="form1" runat="server">
    </form>
</body>
</html>
