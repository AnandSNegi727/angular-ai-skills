import { Component, OnInit } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { environment } from 'src/environments/environment';
import { UserManager } from 'oidc-client';

@Component({
  selector: 'app-logged-out',
  templateUrl: './logged-out.component.html',
  styleUrls: ['./logged-out.component.css']
})
export class LoggedOutComponent implements OnInit {
  private readonly forcedLogoutSignalKey = 'loyaltyui.forceLogout';
  private readonly logoutSyncDebugKey = 'loyaltyui.logoutSyncDebug';

  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    const returnTo = this.getReturnToUrl();

    const payload = {
      timestamp: new Date().toISOString(),
      source: 'logged-out-component',
      href: window.location.href
    };

    this.writeLogoutSignal(payload);
    this.removeOidcStorageEntries();
    this.notifyAngularTabs(payload);
    this.scheduleLogoutSignalCleanup();

    if (returnTo) {
      window.location.replace(returnTo);
      return;
    }

    const redirectToIdsLogin =
      new URLSearchParams(window.location.search).get('redirectToIdsLogin') === '1';

    if (redirectToIdsLogin) {
      this.redirectToIdsLogin();
      return;
    }
  }

  private redirectToIdsLogin(): void {
  if (window.self !== window.top) {
    return;
  }

  window.sessionStorage.setItem('loyaltyui.redirectingToIdsLogin', 'true');

  const userManager = new UserManager(environment.OIDC_CLIENT_SETTINGS);

  userManager.signinRedirect({
    prompt: 'login'
  }).catch(error => {
    console.error('Failed to redirect Loyalty UI to IDS login.', error);
  });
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
        console.warn('[LogoutSync][LoyaltyUI][LoggedOutComponent][ReturnToRejected]', {
          returnTo,
          allowedOrigins,
          allowedPaths
        });
        return null;
      }

      return parsedReturnTo.toString();
    } catch (error) {
      console.error('[LogoutSync][LoyaltyUI][LoggedOutComponent][ReturnToParseError]', error);
      return null;
    }
  }

  private getAllowedWebAppOrigins(): string[] {
    const configuredUrls = [
      environment.urls?.webAppBaseUrl,
      environment.web_app_url,
      environment.web_app_logout_url,
      environment.web_app_spa_logout_url,
      environment.web_app_login_url
    ];

    const origins = configuredUrls
      .filter((url): url is string => !!url)
      .map((url) => this.toOrigin(url))
      .filter((origin): origin is string => !!origin)
      .map((origin) => origin.toLowerCase());

    return Array.from(new Set(origins));
  }

  private toOrigin(url: string): string | null {
    try {
      if (/^https?:\/\//i.test(url)) {
        return new URL(url).origin;
      }

      const webAppBaseUrl = environment.urls?.webAppBaseUrl || environment.web_app_url;
      if (!webAppBaseUrl) {
        return null;
      }

      return new URL(webAppBaseUrl).origin;
    } catch {
      return null;
    }
  }

  private writeLogoutSignal(payload: Record<string, string>): void {
    try {
      window.localStorage.setItem(this.forcedLogoutSignalKey, JSON.stringify(payload));
      window.localStorage.setItem(this.logoutSyncDebugKey, JSON.stringify(payload));

      console.log('[LogoutSync][LoyaltyUI][LoggedOutComponent][LogoutSignalWritten]', payload);
    } catch (error) {
      console.error('[LogoutSync][LoyaltyUI][LoggedOutComponent][LogoutSignalWriteError]', error);
    }
  }

  private scheduleLogoutSignalCleanup(): void {
    window.setTimeout(() => {
      try {
        window.localStorage.removeItem(this.forcedLogoutSignalKey);
        console.log('[LogoutSync][LoyaltyUI][LoggedOutComponent][LogoutSignalCleared]');
      } catch (error) {
        console.error('[LogoutSync][LoyaltyUI][LoggedOutComponent][LogoutSignalClearError]', error);
      }
    }, 2000);
  }

  private notifyAngularTabs(payload: Record<string, string>): void {
    try {
      this.authService.notifyOtherTabs();
      console.log('[LogoutSync][LoyaltyUI][LoggedOutComponent][NotifyOtherTabs.Success]');
    } catch (error) {
      console.error('[LogoutSync][LoyaltyUI][LoggedOutComponent][NotifyOtherTabs.Error]', error);
    }

    try {
      const channel = new BroadcastChannel('loyaltyui.logout');
      channel.postMessage(payload);
      channel.close();

      console.log('[LogoutSync][LoyaltyUI][LoggedOutComponent][BroadcastChannel.Success]', payload);
    } catch (error) {
      console.warn('[LogoutSync][LoyaltyUI][LoggedOutComponent][BroadcastChannel.Error]', error);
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

      console.log('[LogoutSync][LoyaltyUI][LoggedOutComponent][RemoveOidcStorageEntries]', removedKeys);
    } catch (error) {
      console.error('[LogoutSync][LoyaltyUI][LoggedOutComponent][RemoveOidcStorageEntries.Error]', error);
    }
  }
}
