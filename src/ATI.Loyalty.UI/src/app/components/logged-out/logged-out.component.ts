import { Component, OnInit } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { environment } from 'src/environments/environment';
import { closeCurrentTab } from 'src/app/utils/logout-tab.util';
import { getWebAppOrigin } from 'src/app/utils/webapp-url.util';

@Component({
  selector: 'app-logged-out',
  templateUrl: './logged-out.component.html',
  styleUrls: ['./logged-out.component.css']
})
export class LoggedOutComponent implements OnInit {
  private readonly forcedLogoutSignalKey = 'loyaltyui.forceLogout';
  private readonly logPrefix = '[LogoutSync][LoyaltyUI][Exception]';
  private readonly tracePrefix = '[LogoutSync][LoyaltyUI][LoggedOut]';
  showloader: boolean;

  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    this.showloader = true;
    const returnTo = this.getReturnToUrl();

    const payload = {
      timestamp: new Date().toISOString(),
      source: 'logged-out-component',
      href: window.location.href
    };
    const closeTabAfterCleanup = this.shouldCloseTabAfterCleanup();

    this.trace('Init', {
      href: window.location.href,
      pathname: window.location.pathname,
      search: window.location.search,
      returnTo,
      closeTabAfterCleanup,
      isTopWindow: window.self === window.top,
      referrer: document.referrer,
      loyaltyUiHomeUrl: this.getLoyaltyUiHomeUrl()
    });
    
    if (!closeTabAfterCleanup) {
      this.writeLogoutSignal(payload);
    } else {
      this.trace('LogoutSignalWriteSkippedForCloseOnlyTab', payload);
    }

    this.removeOidcStorageEntries();
    this.removeStaleLoginRedirectState();

    if (closeTabAfterCleanup) {
      this.trace('CloseTabAfterCleanup', { href: window.location.href });
      this.showloader = false;
      closeCurrentTab(250);
      return;
    }

    this.notifyAngularTabs(payload);
    this.scheduleLogoutSignalCleanup();

    if (returnTo) {
      this.trace('RedirectToReturnTo', { returnTo });
      window.location.replace(returnTo);
      return;
    }

    if (window.self !== window.top) {
      this.trace('IframeCleanupCompletedWithoutRedirect', { href: window.location.href });
      return;
    }

    this.trace('TopWindowCleanupCompletedWithoutRedirect', {
      href: window.location.href,
      reason: 'No valid returnTo was supplied. Staying on /loggedout to avoid re-entering IDS login.'
    });
    this.showloader = false;
  }

  private getLoyaltyUiHomeUrl(): string {
    return environment.urls?.loyaltyUiBaseUrl || `${window.location.origin}/ati.loyaltyui`;
  }

  private getReturnToUrl(): string | null {
    try {
      const params = new URLSearchParams(window.location.search);
      const returnTo = params.get('returnTo');
      this.trace('EvaluateReturnTo', {
        rawReturnTo: returnTo,
        href: window.location.href
      });

      if (!returnTo) {
        return null;
      }

      const parsedReturnTo = new URL(returnTo);
      const allowedOrigins = this.getAllowedWebAppOrigins();
      const allowedPaths = ['/sessionout.aspx', '/login.aspx'];

      const isAllowedOrigin = allowedOrigins.includes(parsedReturnTo.origin.toLowerCase());
      const isAllowedPath = allowedPaths.some((path) => parsedReturnTo.pathname.toLowerCase().endsWith(path));
      this.trace('ReturnToValidation', {
        returnTo: parsedReturnTo.toString(),
        origin: parsedReturnTo.origin,
        pathname: parsedReturnTo.pathname,
        allowedOrigins,
        allowedPaths,
        isAllowedOrigin,
        isAllowedPath
      });

      if (!isAllowedOrigin || !isAllowedPath) {
        this.trace('ReturnToRejected', {
          returnTo: parsedReturnTo.toString(),
          allowedOrigins,
          allowedPaths
        });
        return null;
      }

      return parsedReturnTo.toString();
    } catch (error) {
      this.logException('ResolveReturnToFailed', error);
      return null;
    }
  }

  private getAllowedWebAppOrigins(): string[] {
    const webAppOrigin = getWebAppOrigin();
    const origins = webAppOrigin ? [webAppOrigin.toLowerCase()] : [];
    this.trace('AllowedWebAppOriginsResolved', { webAppOrigin, origins });

    return Array.from(new Set(origins));
  }

  private shouldCloseTabAfterCleanup(): boolean {
    const params = new URLSearchParams(window.location.search);
    return params.get('closeLoyaltyUiTab') === '1';
  }

  private writeLogoutSignal(payload: Record<string, string>): void {
    try {
      // WebApp and any additional Loyalty UI tabs use this transient signal to
      // converge on the same logged-out state.
      window.localStorage.setItem(this.forcedLogoutSignalKey, JSON.stringify(payload));
      this.trace('LogoutSignalWritten', { key: this.forcedLogoutSignalKey, payload });
    } catch (error) {
      this.logException('WriteLogoutSignalFailed', error);
    }
  }

  private scheduleLogoutSignalCleanup(): void {
    window.setTimeout(() => {
      try {
        window.localStorage.removeItem(this.forcedLogoutSignalKey);
        this.trace('LogoutSignalCleanedUp', { key: this.forcedLogoutSignalKey });
      } catch (error) {
        this.logException('CleanupLogoutSignalFailed', error);
      }
    }, 2000);
  }

  private notifyAngularTabs(payload: Record<string, string>): void {
    try {
      this.authService.notifyOtherTabs();
      this.trace('NotifyOtherTabsSent', payload);
    } catch (error) {
      this.logException('NotifyOtherTabsFailed', error);
    }

    try {
      const channel = new BroadcastChannel('loyaltyui.logout');
      channel.postMessage(payload);
      channel.close();
      this.trace('BroadcastLogoutSignalSent', payload);
    } catch (error) {
      this.logException('BroadcastLogoutSignalFailed', error);
    }
  }

  private removeOidcStorageEntries(): void {
    try {
      const removedKeys: string[] = [];
      const exactKeys = ['isLoggedIn'];
      const prefixes = ['oidc.user:', 'oidc.', 'signin.', 'signout.', '_at_loyalty_ui'];

      exactKeys.forEach((key) => {
        if (window.localStorage.getItem(key) !== null) {
          removedKeys.push(key);
          window.localStorage.removeItem(key);
        }
      });

      for (let index = window.localStorage.length - 1; index >= 0; index--) {
        const key = window.localStorage.key(index);

        if (!key) {
          continue;
        }

        if (prefixes.some((prefix) => key.indexOf(prefix) === 0)) {
          removedKeys.push(key);
          window.localStorage.removeItem(key);
        }
      }

      this.trace('LocalStorageCleared', { removedKeys });
    } catch (error) {
      this.logException('RemoveOidcStorageEntriesFailed', error);
    }
  }

  private removeStaleLoginRedirectState(): void {
    try {
      const keys = ['returnUrl', 'returnTo', 'redirectUrl'];
      const removedKeys: string[] = [];

      keys.forEach((key) => {
        if (window.sessionStorage.getItem(key) !== null) {
          removedKeys.push(key);
          window.sessionStorage.removeItem(key);
        }
      });

      this.trace('SessionRedirectStateCleared', { removedKeys });
    } catch (error) {
      this.logException('RemoveStaleLoginRedirectStateFailed', error);
    }
  }

  private trace(context: string, data?: unknown): void {
    console.log(`${this.tracePrefix}[${context}]`, data || {});
  }

  private logException(context: string, error: unknown): void {
    console.error(`${this.logPrefix}[${context}]`, error);
  }
}
