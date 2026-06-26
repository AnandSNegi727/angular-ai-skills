<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SessionOut.aspx.cs" Inherits="ATI.Loyalty.WebApp.SessionOut" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="HeadSessionOut" runat="server">
<script language="javascript" type="text/javascript">
    var isIdsLoginEnabled = <%= IsIdsLoginEnabledForScript %>;
    var query = window.location.search.toLowerCase();
    var shouldRedirectToLogin = query.indexOf('frontchannel=1') === -1 && query.indexOf('spalogout=1') === -1 && query.indexOf('continueidslogout=1') === -1;
    var returnUrl = '';
    var loyaltyUiLoggedOutUrl = '<%= LoyaltyUiLoggedOutUrl %>';

    function initializeReturnUrl() {
        try {
            var params = new URLSearchParams(window.location.search);
            returnUrl = params.get('returnUrl') || '';
        } catch (e) {
            console.error('[LogoutSync][WebApp][Exception][InitializeReturnUrlFailed]', e);
        }
    }

    function notifyLoyaltyUiLogout() {
        try {
            if (window.localStorage) {
                for (var i = window.localStorage.length - 1; i >= 0; i--) {
                    var key = window.localStorage.key(i);
                    if (key && key.indexOf('oidc.user:') === 0) {
                        window.localStorage.removeItem(key);
                    }
                }

            }
        } catch (e) {
            console.error('[LogoutSync][WebApp][Exception][NotifyLoyaltyUiLogoutFailed]', e);
        }
    }

    function notifyLoyaltyUiByIframe(callback) {
        if (!loyaltyUiLoggedOutUrl) {
            callback();
            return;
        }

        if (!document.body) {
            window.setTimeout(function () {
                notifyLoyaltyUiByIframe(callback);
            }, 0);
            return;
        }

        try {
            var syncUrl = loyaltyUiLoggedOutUrl +
                (loyaltyUiLoggedOutUrl.indexOf('?') >= 0 ? '&' : '?') +
                'ts=' + new Date().getTime();

            var iframe = document.createElement('iframe');
            var completed = false;
            var timeoutId = null;

            var cleanup = function (stage, payload) {
                if (completed) {
                    return;
                }

                completed = true;

                if (timeoutId !== null) {
                    window.clearTimeout(timeoutId);
                }

                if (iframe.parentNode) {
                    iframe.parentNode.removeChild(iframe);
                }

                callback();
            };

            timeoutId = window.setTimeout(function () {
                cleanup('NotifyLoyaltyUiByIframe.Timeout', syncUrl);
            }, 1500);

            iframe.style.display = 'none';
            iframe.src = syncUrl;

            iframe.onload = function () {
                cleanup('NotifyLoyaltyUiByIframe.Load', syncUrl);
            };

            iframe.onerror = function (error) {
                cleanup('NotifyLoyaltyUiByIframe.Error', error);
            };

            document.body.appendChild(iframe);
        } catch (e) {
            console.error('[LogoutSync][WebApp][Exception][NotifyLoyaltyUiByIframeFailed]', e);
            callback();
        }
    }

    initializeReturnUrl();

    window.history.forward(1);

    if (!isIdsLoginEnabled) {
        // IDS-off tenants keep the legacy WebApp logout behavior and do not
        // route through the Loyalty UI logout coordination flow.
        if (shouldRedirectToLogin) {
            window.location.href = '<%= WebAppLoginUrl %>';
        }
    } else if (query.indexOf('continueidslogout=1') === -1 &&
        query.indexOf('frontchannel=1') === -1 &&
        query.indexOf('idslogout=1') === -1 &&
        query.indexOf('spalogout=1') === -1) {

        notifyLoyaltyUiLogout();

        var syncBeforeIdsUrl = loyaltyUiLoggedOutUrl +
            (loyaltyUiLoggedOutUrl.indexOf('?') >= 0 ? '&' : '?') +
            'returnTo=' + encodeURIComponent('<%= ContinueIdsLogoutUrl %>') +
            '&ts=' + new Date().getTime();

        window.location.href = syncBeforeIdsUrl;
    } else if (query.indexOf('idslogout=1') >= 0) {
        var syncAfterIdsUrl = loyaltyUiLoggedOutUrl +
            (loyaltyUiLoggedOutUrl.indexOf('?') >= 0 ? '&' : '?') +
            'returnTo=' + encodeURIComponent('<%= WebAppLoginUrl %>') +
            '&ts=' + new Date().getTime();

        window.location.href = syncAfterIdsUrl;
    } else if (query.indexOf('spalogout=1') >= 0 && returnUrl) {
        notifyLoyaltyUiLogout();
        notifyLoyaltyUiByIframe(function () {
            window.location.href = returnUrl;
        });
    } else {
        notifyLoyaltyUiLogout();
        notifyLoyaltyUiByIframe(function () {
            if (shouldRedirectToLogin) {
                window.location.href = '<%= WebAppLoginUrl %>';
            }
        });
    }

    document.onkeydown = my_onkeydown_handler;
    function my_onkeydown_handler() {
        switch (event.keyCode) {
            case 116:
                event.returnValue = false;
                event.keyCode = 0;
                break;
        }
    }

    document.onmousedown = disableclick;
    status = 'Right Click is not allowed';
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
