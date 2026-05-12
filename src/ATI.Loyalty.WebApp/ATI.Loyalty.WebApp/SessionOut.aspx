<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SessionOut.aspx.cs" Inherits="ATI.Loyalty.WebApp.SessionOut" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="HeadSessionOut" runat="server">
<script language="javascript" type="text/javascript">
    var query = window.location.search.toLowerCase();
    var shouldRedirectToLogin = query.indexOf('frontchannel=1') === -1 && query.indexOf('spalogout=1') === -1 && query.indexOf('continueidslogout=1') === -1;
    var returnUrl = '';
    var logoutSignalKey = 'logout-initiated-from';
    var logoutSignalValue = 'OasisLoyaltyWebApp';
    var loyaltyUiLoggedOutUrl = '<%= LoyaltyUiLoggedOutUrl %>';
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

    function initializeReturnUrl() {
        try {
            var params = new URLSearchParams(window.location.search);
            returnUrl = params.get('returnUrl') || '';
            logSessionOut('InitializeReturnUrl', returnUrl);
        } catch (e) {
            logSessionOut('InitializeReturnUrl.Error', e);
        }
    }

    function notifyLoyaltyUiLogout() {
        try {
            if (!window.localStorage) {
                logSessionOut('NotifyLoyaltyUiLogout.NoLocalStorage');
            } else {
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
            }
        } catch (e) {
            logSessionOut('NotifyLoyaltyUiLogout.Error', e);
        }
    }

    function notifyLoyaltyUiByIframe(callback) {
        if (!loyaltyUiLoggedOutUrl) {
            logSessionOut('NotifyLoyaltyUiByIframe.Skipped', 'No LoyaltyUiLoggedOutUrl configured.');
            callback();
            return;
        }

        if (!document.body) {
            logSessionOut('NotifyLoyaltyUiByIframe.NoBodyYet');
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

                logSessionOut(stage, payload);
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
            logSessionOut('NotifyLoyaltyUiByIframe.Appended', syncUrl);
        } catch (e) {
            logSessionOut('NotifyLoyaltyUiByIframe.Exception', e);
            callback();
        }
    }

    initializeReturnUrl();
    notifyLoyaltyUiLogout();

    logSessionOut('BeforeRedirectDecision', {
        href: window.location.href,
        referrer: document.referrer,
        shouldRedirectToLogin: shouldRedirectToLogin,
        loyaltyUiLoggedOutUrl: loyaltyUiLoggedOutUrl
    });

    window.history.forward(1);

    if (query.indexOf('continueidslogout=1') === -1 &&
        query.indexOf('frontchannel=1') === -1 &&
        query.indexOf('idslogout=1') === -1 &&
        query.indexOf('spalogout=1') === -1) {

        var syncBeforeIdsUrl = loyaltyUiLoggedOutUrl +
            (loyaltyUiLoggedOutUrl.indexOf('?') >= 0 ? '&' : '?') +
            'returnTo=' + encodeURIComponent('http://localhost:49773/SessionOut.aspx?continueIdsLogout=1') +
            '&ts=' + new Date().getTime();

        logSessionOut('RedirectTopLevelToLoyaltyUiSyncBeforeIdsLogout', syncBeforeIdsUrl);
        window.location.href = syncBeforeIdsUrl;
    } else if (query.indexOf('idslogout=1') >= 0) {
        var syncAfterIdsUrl = loyaltyUiLoggedOutUrl +
            (loyaltyUiLoggedOutUrl.indexOf('?') >= 0 ? '&' : '?') +
            'returnTo=' + encodeURIComponent('http://localhost:49773/Login.aspx') +
            '&ts=' + new Date().getTime();

        logSessionOut('RedirectTopLevelToLoyaltyUiSyncAfterIdsLogout', syncAfterIdsUrl);
        window.location.href = syncAfterIdsUrl;
    } else if (query.indexOf('spalogout=1') >= 0 && returnUrl) {
        notifyLoyaltyUiByIframe(function () {
            logSessionOut('RedirectToReturnUrl', returnUrl);
            window.location.href = returnUrl;
        });
    } else {
        notifyLoyaltyUiByIframe(function () {
            logSessionOut('FrontChannelComplete', 'Angular logout notification attempted without top-level redirect.');

            if (shouldRedirectToLogin) {
                logSessionOut('RedirectToLogin', 'Login.aspx');
                window.location.href = 'Login.aspx';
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
