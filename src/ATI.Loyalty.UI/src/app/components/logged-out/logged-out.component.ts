import { Component, OnInit } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { closeCurrentTab, redirectOwningBrowserContext } from 'src/app/utils/logout-tab.util';
import {
  getWebAppContinueIdsLogoutUrl,
  getWebAppLoginUrl,
  getWebAppOrigin,
  getWebAppSpaLogoutUrl
} from 'src/app/utils/webapp-url.util';

@Component({
  selector: 'app-logged-out',
  templateUrl: './logged-out.component.html',
  styleUrls: ['./logged-out.component.css']
})
export class LoggedOutComponent implements OnInit {
  private readonly forcedLogoutSignalKey = 'loyaltyui.forceLogout';
  private readonly logPrefix = '[LogoutSync][LoyaltyUI][Exception]';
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
    // A returnTo URL is a WebApp handoff; avoid rebroadcasting while WebApp is
    // already completing the shared logout flow.
    const shouldBroadcastLogout = !closeTabAfterCleanup && !returnTo;
    
    if (shouldBroadcastLogout) {
      this.writeLogoutSignal(payload);
    }

    this.removeOidcStorageEntries();
    this.removeStaleLoginRedirectState();

    if (closeTabAfterCleanup) {
      this.showloader = false;
      closeCurrentTab(250);
      return;
    }

    if (shouldBroadcastLogout) {
      this.notifyAngularTabs(payload);
      this.scheduleLogoutSignalCleanup();
    }

    if (returnTo) {
      window.location.replace(returnTo);
      return;
    }

    if (shouldBroadcastLogout) {
      this.redirectToWebAppLogout();
      return;
    }

    if (window.self !== window.top) {
      return;
    }

    this.showloader = false;
  }

  private getReturnToUrl(): string | null {
    try {
      const params = new URLSearchParams(window.location.search);
      const returnTo = params.get('returnTo');

      if (!returnTo) {
        return null;
      }

      const parsedReturnTo = new URL(returnTo);
      const allowedOrigins = this.getAllowedWebAppOrigins();
      const allowedPaths = ['/sessionout.aspx', '/login.aspx'];

      const isAllowedOrigin = allowedOrigins.includes(parsedReturnTo.origin.toLowerCase());
      const isAllowedPath = allowedPaths.some((path) => parsedReturnTo.pathname.toLowerCase().endsWith(path));

      if (!isAllowedOrigin || !isAllowedPath) {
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
    } catch (error) {
      this.logException('WriteLogoutSignalFailed', error);
    }
  }

  private scheduleLogoutSignalCleanup(): void {
    window.setTimeout(() => {
      try {
        window.localStorage.removeItem(this.forcedLogoutSignalKey);
      } catch (error) {
        this.logException('CleanupLogoutSignalFailed', error);
      }
    }, 2000);
  }

  private redirectToWebAppLogout(): void {
    const logoutUrl = getWebAppSpaLogoutUrl() || getWebAppContinueIdsLogoutUrl();

    if (!logoutUrl) {
      this.showloader = false;
      return;
    }

    const returnUrl = getWebAppLoginUrl() || `${window.location.origin}/ati.loyaltyui/loggedout`;
    const separator = logoutUrl.includes('?') ? '&' : '?';
    const finalUrl = `${logoutUrl}${separator}returnUrl=${encodeURIComponent(returnUrl)}&ts=${Date.now()}`;

    if (redirectOwningBrowserContext(finalUrl)) {
      closeCurrentTab(250);
      return;
    }

    window.location.replace(finalUrl);
  }

  private notifyAngularTabs(payload: Record<string, string>): void {
    try {
      this.authService.notifyOtherTabs();
    } catch (error) {
      this.logException('NotifyOtherTabsFailed', error);
    }

    try {
      const channel = new BroadcastChannel('loyaltyui.logout');
      channel.postMessage(payload);
      channel.close();
    } catch (error) {
      this.logException('BroadcastLogoutSignalFailed', error);
    }
  }

  private removeOidcStorageEntries(): void {
    try {
      const exactKeys = ['isLoggedIn'];
      const prefixes = ['oidc.user:', 'oidc.', 'signin.', 'signout.', '_at_loyalty_ui'];

      exactKeys.forEach((key) => {
        if (window.localStorage.getItem(key) !== null) {
          window.localStorage.removeItem(key);
        }
      });

      for (let index = window.localStorage.length - 1; index >= 0; index--) {
        const key = window.localStorage.key(index);

        if (!key) {
          continue;
        }

        if (prefixes.some((prefix) => key.indexOf(prefix) === 0)) {
          window.localStorage.removeItem(key);
        }
      }

    } catch (error) {
      this.logException('RemoveOidcStorageEntriesFailed', error);
    }
  }

  private removeStaleLoginRedirectState(): void {
    try {
      const keys = ['returnUrl', 'returnTo', 'redirectUrl'];

      keys.forEach((key) => {
        if (window.sessionStorage.getItem(key) !== null) {
          window.sessionStorage.removeItem(key);
        }
      });

    } catch (error) {
      this.logException('RemoveStaleLoginRedirectStateFailed', error);
    }
  }

  private logException(context: string, error: unknown): void {
    console.error(`${this.logPrefix}[${context}]`, error);
  }
}
