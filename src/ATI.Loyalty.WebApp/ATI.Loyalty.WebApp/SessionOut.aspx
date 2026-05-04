<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SessionOut.aspx.cs" Inherits="ATI.Loyalty.WebApp.SessionOut" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >

<head id="HeadSessionOut"  runat="server">
<script language = "javascript" type ="text/javascript">
    var shouldRedirectToLogin = window.location.search.toLowerCase().indexOf('frontchannel=1') === -1;
<<<<<<< Updated upstream
    var logoutSignalKey = 'logout-initiated-from';
    var logoutSignalValue = 'OasisLoyaltyWebApp';
    var logoutLogPrefix = '[LogoutSync][WebApp][SessionOutJs]';

    function logSessionOut(stage, payload) {
        try {
            if (payload !== undefined) {
                console.log(logoutLogPrefix + '[' + stage + ']', payload);
            } else {
                console.log(logoutLogPrefix + '[' + stage + ']');
            }
        } catch (e) {
        }
    }

    function notifyLoyaltyUiLogout() {
        try {
            if (!window.localStorage) {
                logSessionOut('NotifyLoyaltyUiLogout.NoLocalStorage');
                return;
            }

            logSessionOut('NotifyLoyaltyUiLogout.Start', {
                href: window.location.href,
                search: window.location.search,
                shouldRedirectToLogin: shouldRedirectToLogin
            });

            for (var i = window.localStorage.length - 1; i >= 0; i--) {
                var key = window.localStorage.key(i);
                if (key && key.indexOf('oidc.user:') === 0) {
                    logSessionOut('NotifyLoyaltyUiLogout.RemoveOidcUser', key);
                    window.localStorage.removeItem(key);
                }
            }

            window.localStorage.setItem(logoutSignalKey, logoutSignalValue);
            logSessionOut('NotifyLoyaltyUiLogout.SignalWritten', {
                key: logoutSignalKey,
                value: logoutSignalValue
            });
        } catch (e) {
            logSessionOut('NotifyLoyaltyUiLogout.Error', e);
        }
    }
=======
>>>>>>> Stashed changes
   
//     function ClearHistory()
// {
//   var backlen=history.length;
//   history.go(-backlen);
//   window.history.back();
//   window.location.href = "Login.aspx";
// }
    notifyLoyaltyUiLogout();
    logSessionOut('BeforeRedirectDecision', {
        href: window.location.href,
        referrer: document.referrer,
        shouldRedirectToLogin: shouldRedirectToLogin
    });
    window.history.forward(1);
    if (shouldRedirectToLogin) {
<<<<<<< Updated upstream
        logSessionOut('RedirectToLogin', 'Login.aspx');
=======
>>>>>>> Stashed changes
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
