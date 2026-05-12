import { Component, OnInit } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';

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

    if (returnTo) {
      console.log('[LogoutSync][LoyaltyUI][LoggedOutComponent][RedirectToReturnTo]', returnTo);
      window.location.href = returnTo;
    }
  }

  signIn(): void {
    this.authService.login();
  }

  private getReturnToUrl(): string | null {
    try {
      const params = new URLSearchParams(window.location.search);
      const returnTo = params.get('returnTo');

      if (!returnTo) {
        return null;
      }

      // Keep this intentionally strict for logout redirects.
      // Add other trusted local/dev origins here only when needed.
      const allowedReturnPrefixes = [
        'http://localhost:49773/',
        'https://localhost:49773/'
      ];

      if (!allowedReturnPrefixes.some((prefix) => returnTo.startsWith(prefix))) {
        console.warn('[LogoutSync][LoyaltyUI][LoggedOutComponent][ReturnToRejected]', returnTo);
        return null;
      }

      return returnTo;
    } catch (error) {
      console.error('[LogoutSync][LoyaltyUI][LoggedOutComponent][ReturnToParseError]', error);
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
      const prefixes = ['oidc.user:', 'oidc.', 'signin.', 'signout.', '_at_loyalty_ui'];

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
