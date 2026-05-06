import { Component, OnInit } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';

@Component({
  selector: 'app-logged-out',
  templateUrl: './logged-out.component.html',
  styleUrls: ['./logged-out.component.css']
})
export class LoggedOutComponent implements OnInit {
  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    this.removeOidcStorageEntries();
    try {
      this.authService.notifyOtherTabs();
    } catch (error) {
      console.error('[LogoutSync][LoyaltyUI][LoggedOutComponent][NotifyOtherTabs.Error]', error);
    }
  }

  signIn(): void {
    this.authService.login();
  }

  private removeOidcStorageEntries() {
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

    if (removedKeys.length) {
      console.log('[LogoutSync][LoyaltyUI][LoggedOutComponent][RemoveOidcStorageEntries]', removedKeys);
    }
  }
}
