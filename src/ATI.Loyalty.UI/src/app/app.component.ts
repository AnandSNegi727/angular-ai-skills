import { ILauncherCard } from '@aristocrat/components/molecules/card';
import { ISideNavConfig } from '@aristocrat/components/organisms/shell/sidenav';
import { NavigationEnd, Router } from '@angular/router';
import { IFooter } from '@aristocrat/components/organisms/shell/footer/src/footer.component';
import { SnackbarService } from '@aristocrat/components/services/snackbar';
import { ATStorageService } from '@aristocrat/components/services/storage';
import { IHeaderConfig, IHandleClickDataInterface, IHeaderChild } from '@aristocrat/components/organisms/shell/header';
import { CommonTranslateService } from 'src/common/services/common-translate.service';
import { TranslateService } from '@ngx-translate/core';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { filter, Subscription } from 'rxjs';
import { environment } from 'src/environments/environment';
import { WebappHeartbeatService } from './services/webapp-heartbeat.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit, OnDestroy {
  headerConfig!: IHeaderConfig;
  footerConfig!: IFooter;
  sideNavConfig!: ISideNavConfig;
  showSideNav: boolean = true;

  private readonly subscriptions = new Subscription();
  private authEventsRegistered = false;

  private readonly logoutCallbackExpectedKey = 'loyaltyui.logoutCallbackExpected';
  private readonly forcedLogoutSignalKey = 'loyaltyui.forceLogout';
  private readonly logPrefix = '[LogoutSync][LoyaltyUI][Exception]';
  private readonly tracePrefix = '[LogoutSync][LoyaltyUI][AppComponent]';

  private logoutInProgress = false;
  private logoutBroadcastChannel?: BroadcastChannel;
  private forcedLogoutMonitorId: number | null = null;

  title = 'ATI.Loyalty.UI';
  apiUrl: string = 'Comp';

  private readonly storageEventHandler = (event: StorageEvent) => {
    if (event.key !== this.forcedLogoutSignalKey || !event.newValue) {
      return;
    }

    this.trace('ForcedLogoutStorageEventReceived', {
      key: event.key,
      newValue: event.newValue,
      url: event.url,
      ...this.getCurrentNavigationTrace()
    });
    this.triggerForcedLogout('storage-event');
  };
  

  constructor(
    private translate: TranslateService,
    private storage: ATStorageService,
    private common: CommonTranslateService,
    private snackbar: SnackbarService,
    private router: Router,
    private authService: AuthService,
    private webappHeartbeatService: WebappHeartbeatService
  ) {
    this.subscriptions.add(
      this.router.events
        .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
        .subscribe((event) => {
          this.updateSideNavVisibility(event.urlAfterRedirects);
        })
    );

    this.subscriptions.add(
      this.common.postLoginNavigation$.subscribe((url) => {
        this.updateSideNavVisibility(url);
      })
    );
  }

  ngOnInit(): void {
    this.translate.get('global').subscribe((res: any) => {
      this.headerConfig = res['headerConfig'];
      this.footerConfig = res['footerConfig'];
      this.sideNavConfig = res['sideNavConfig'];
    });

    window.addEventListener('storage', this.storageEventHandler);

    this.registerLogoutBroadcastChannel();
    this.registerAuthStateHandlers();
    this.startForcedLogoutMonitor();
    this.startWebappHeartbeat();
    this.trace('InitializedLogoutListeners', this.getCurrentNavigationTrace());
  }

  ngOnDestroy(): void {
    window.removeEventListener('storage', this.storageEventHandler);

    if (this.logoutBroadcastChannel) {
      this.logoutBroadcastChannel.close();
    }
    this.webappHeartbeatService.stop();
    if (this.forcedLogoutMonitorId !== null) {
      window.clearInterval(this.forcedLogoutMonitorId);
      this.forcedLogoutMonitorId = null;
    }
    this.subscriptions.unsubscribe();
  }

  updateSideNavVisibility(url: string) {
    const hiddenRoutes = ['/loggedout', '/updateconfiguration'];
    const normalizedUrl = (url || '').split('?')[0].toLowerCase();
    this.showSideNav = !hiddenRoutes.some((route) => normalizedUrl.endsWith(route));
  }

  handleHeaderEvents(event: IHandleClickDataInterface): void {
    if (event.data?.id === 'theme') {
      this.handleChangeTheme();
    }

    if (event.data?.id === 'logout') {
      this.handleLogout();
    }

    if (event.data?.type === 'changeLanguage') {
      this.handleChangeLanguage(event.data);
      return;
    }

    if (event.type === 'link') {
      return this.handleHeaderLinks(event);
    }
  }

  handleChangeTheme() {
    const theme = window.localStorage.getItem('theme') || 'light-mode';

    const snackbarConfig = {
      type: 'success',
      message: this.common.globalTranslations.global.theme[theme],
      buttonText: 'Close',
      hideAfter: 5000,
    };

    this.snackbar.openSnackBar(snackbarConfig);
  }

  handleChangeLanguage(data: IHeaderChild) {
    this.storage.ls.setItem('language', data.value!, false);
    window.location.reload();
  }

  handleLogout() {
    // Loyalty UI logout is always routed back through the WebApp endpoint so both
    // applications converge on the same IDS logout and post-logout return flow.
    this.trace('HeaderLogoutClicked', this.getCurrentNavigationTrace());
    sessionStorage.setItem(this.logoutCallbackExpectedKey, 'true');
    this.authService.notifyOtherTabs();
    this.trace('HeaderLogoutNotifiedOtherTabs');
    this.webappHeartbeatService.stop();
    this.trace('HeaderLogoutCallingSignout');
    this.authService.signout();
  }

  handleHeaderLinks(_event: IHandleClickDataInterface) {
    if (_event.data.redirectPage) {
      window.location = _event.data.url;
    }
  }

  handleSidenavEvents(event: IHandleClickDataInterface): void {
    if (event.type === 'link') {
      this.sideNavConfig?.menu.forEach((item: any) => {
        item.selected = item.id === event.data.id;
      });

      this.handleSidenavLinks(event.data.url);
    }
  }

  navigateRouter(url: string): void {
    this.router.navigateByUrl(url);
  }

  handleSidenavLinks(url: string): void {
    this.navigateRouter(url);
  }

  private registerAuthStateHandlers() {
    this.subscriptions.add(
      this.authService.logoutFromOtherApp.subscribe(() => {
        this.handleLogoutviaids(true);
      })
    );

    if (this.authEventsRegistered || !this.authService.manager?.events) {
      return;
    }

    this.authEventsRegistered = true;
  }

  handleLogoutviaids(otherTab = false) {
    this.trace('HandleLogoutViaIdsStart', {
      otherTab,
      logoutInProgress: this.logoutInProgress,
      ...this.getCurrentNavigationTrace()
    });

    if (this.logoutInProgress) {
      this.trace('HandleLogoutViaIdsSkippedAlreadyInProgress');
      return;
    }

    if (!otherTab) {
      this.trace('HandleLogoutViaIdsDelegatingToHeaderLogout');
      this.handleLogout();
      return;
    }

    this.logoutInProgress = true;

    this.clearAuthState().finally(() => {
      const queryParams = {
        source: 'webapp-forced',
        redirectToIdsLogin: '1',
        closeLoyaltyUiTab: '1'
      };
      this.trace('NavigateForcedLogoutTabToLoggedOut', {
        route: '/loggedout',
        queryParams,
        ...this.getCurrentNavigationTrace()
      });

      this.router.navigate(['/loggedout'], {
        queryParams: {
          ...queryParams
        }
      });

      this.logoutInProgress = false;
    });
  }

  private async clearAuthState() {
    this.trace('ClearAuthStateStart', this.getCurrentNavigationTrace());
    this.webappHeartbeatService.stop();

    try {
      await this.authService.manager?.removeUser();
      this.trace('RemoveUserCompleted');
    } catch (error) {
      this.logException('RemoveUserFailed', error);
    }

    this.removeOidcStorageEntries();

    this.authService.clearSessionTimeout();
    this.authService.setUserDetails(null);

    this.storage.ls.deleteItem('isLoggedIn', true);

    sessionStorage.removeItem('returnUrl');
    sessionStorage.removeItem(this.logoutCallbackExpectedKey);

    window.localStorage.removeItem(this.forcedLogoutSignalKey);
    this.trace('ClearAuthStateCompleted', this.getCurrentNavigationTrace());
  }

  private removeOidcStorageEntries() {
    try {
      const removedKeys: string[] = [];

      const prefixes = [
        'oidc.user:',
        'oidc.',
        'signin.',
        'signout.'
      ];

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

    } catch (error) {
      this.logException('RemoveOidcStorageEntriesFailed', error);
    }
  }

  private registerLogoutBroadcastChannel() {
    if (!('BroadcastChannel' in window)) {
      this.trace('BroadcastChannelUnavailable');
      return;
    }

    this.logoutBroadcastChannel = new BroadcastChannel('loyaltyui.logout');
    this.trace('BroadcastChannelRegistered', { channel: 'loyaltyui.logout' });

    this.logoutBroadcastChannel.onmessage = (event: MessageEvent) => {
      this.trace('ForcedLogoutBroadcastReceived', {
        data: event.data,
        origin: event.origin,
        ...this.getCurrentNavigationTrace()
      });
      this.triggerForcedLogout('BroadcastChannel');
    };
  }

  private triggerForcedLogout(reason: string) {
    this.trace('TriggerForcedLogout', {
      reason,
      logoutInProgress: this.logoutInProgress,
      isLoggedOutRoute: this.isLoggedOutRoute(),
      ...this.getCurrentNavigationTrace()
    });

    if (this.logoutInProgress) {
      return;
    }

    if (this.isLoggedOutRoute()) {
      this.trace('ForcedLogoutSignalClearedOnLoggedOutRoute', { reason });
      window.localStorage.removeItem(this.forcedLogoutSignalKey);
      return;
    }

    window.localStorage.removeItem(this.forcedLogoutSignalKey);
    this.handleLogoutviaids(true);
  }

  private startForcedLogoutMonitor() {
    this.forcedLogoutMonitorId = window.setInterval(() => {
      if (this.logoutInProgress) {
        return;
      }

      const signal = window.localStorage.getItem(this.forcedLogoutSignalKey);

      if (!signal) {
        return;
      }

      this.trace('ForcedLogoutMonitorSignalDetected', {
        signal,
        ...this.getCurrentNavigationTrace()
      });

      if (this.isLoggedOutRoute()) {
        this.trace('ForcedLogoutMonitorClearedSignalOnLoggedOutRoute');
        window.localStorage.removeItem(this.forcedLogoutSignalKey);
        return;
      }

      this.triggerForcedLogout('forced-logout-monitor');
    }, 1000);
  }

  private startWebappHeartbeat() {
    if (this.isLoggedOutRoute()) {
      return;
    }

    if (!this.authService.isAuthenticated()) {
      return;
    }

    this.webappHeartbeatService.start();
  }

  private isLoggedOutRoute(): boolean {
    return window.location.pathname.toLowerCase().endsWith('/loggedout');
  }

  private logException(context: string, error: unknown): void {
    console.error(`${this.logPrefix}[${context}]`, error);
  }

  private getCurrentNavigationTrace(): Record<string, unknown> {
    return {
      href: window.location.href,
      pathname: window.location.pathname,
      search: window.location.search,
      hash: window.location.hash,
      referrer: document.referrer,
      returnUrl: sessionStorage.getItem('returnUrl'),
      logoutCallbackExpected: sessionStorage.getItem(this.logoutCallbackExpectedKey)
    };
  }

  private trace(context: string, data?: unknown): void {
    console.log(`${this.tracePrefix}[${context}]`, data || {});
  }
}
