<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SessionOut.aspx.cs" Inherits="ATI.Loyalty.WebApp.SessionOut" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >

<head id="HeadSessionOut"  runat="server">
<script language = "javascript" type ="text/javascript">
    var shouldRedirectToLogin = window.location.search.toLowerCase().indexOf('frontchannel=1') === -1;
   
//     function ClearHistory()
// {
//   var backlen=history.length;
//   history.go(-backlen);
//   window.history.back();
//   window.location.href = "Login.aspx";
// }
    window.history.forward(1);
    if (shouldRedirectToLogin) {
        window.location.href = "Login.aspx";
    }
 document.onkeydown = my_onkeydown_handler;
 function my_onkeydown_handler() {
     switch (event.keyCode) {
         case 116: // 'F5'
             event.returnValue = false;
             event.keyCode = 0;
             //window.status = "We have disabled F5";
             break;
     }
 }
 document.onmousedown = disableclick;
 status = "Right Click is not allowed";
 function disableclick(e) {
     if (event.button == 2) {
         alert(status);
         return false;
     }
 }

</script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
    </form>
</body>
</html>
