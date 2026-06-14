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
import { writeLogoutTrace } from './utils/logout-trace';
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

  private readonly logoutLogPrefix = '[LogoutSync][LoyaltyUI][AppComponent]';
  private readonly logoutCallbackExpectedKey = 'loyaltyui.logoutCallbackExpected';
  private readonly forcedLogoutSignalKey = 'loyaltyui.forceLogout';
  private readonly sessionRecheckMinIntervalMs = 30000;

  private logoutInProgress = false;
  private logoutBroadcastChannel?: BroadcastChannel;
  private sessionRecheckIntervalId: number | null = null;
  private sessionRecheckInProgress = false;
  private lastSessionRecheckAt = 0;
  private forcedLogoutMonitorId: number | null = null;

  title = 'ATI.Loyalty.UI';
  apiUrl: string = 'Comp';

  private readonly storageEventHandler = (event: StorageEvent) => {
    if (event.key !== this.forcedLogoutSignalKey || !event.newValue) {
      return;
    }

    this.log('StorageEvent.ForcedLogout', event.newValue);
    this.triggerForcedLogout('storage-event');
  };

  private readonly windowFocusHandler = () => {
    this.revalidateAuthSession('window-focus');
  };

  private readonly visibilityChangeHandler = () => {
    if (document.visibilityState === 'visible') {
      this.revalidateAuthSession('visibility-visible');
    }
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
    //window.addEventListener('focus', this.windowFocusHandler);
    //document.addEventListener('visibilitychange', this.visibilityChangeHandler);

    this.registerLogoutBroadcastChannel();
    this.registerAuthStateHandlers();
    //this.startSessionRecheck();
    this.startForcedLogoutMonitor();
    this.startWebappHeartbeat();
  }

  ngOnDestroy(): void {
    window.removeEventListener('storage', this.storageEventHandler);
    window.removeEventListener('focus', this.windowFocusHandler);
    document.removeEventListener('visibilitychange', this.visibilityChangeHandler);

    if (this.logoutBroadcastChannel) {
      this.logoutBroadcastChannel.close();
    }

    if (this.sessionRecheckIntervalId !== null) {
      window.clearInterval(this.sessionRecheckIntervalId);
      this.sessionRecheckIntervalId = null;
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

    this.log('UpdateSideNavVisibility', {
      url,
      showSideNav: this.showSideNav
    });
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
    this.log('HandleLogout.Start', {
      userName: this.authService.user?.profile?.name,
      href: window.location.href
    });

    sessionStorage.setItem(this.logoutCallbackExpectedKey, 'true');

    this.log('HandleLogout.LogoutCallbackMarked');

    this.authService.notifyOtherTabs();

    this.log('HandleLogout.NotifyOtherTabs');

    this.webappHeartbeatService.stop();

    this.authService.signout();

    this.log('HandleLogout.SignoutRedirectTriggered');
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
        this.log('RegisterAuthStateHandlers.LogoutFromOtherApp.Event');
        this.handleLogoutviaids(true);
      })
    );

    if (this.authEventsRegistered || !this.authService.manager?.events) {
      return;
    }

    this.authEventsRegistered = true;

    this.log('RegisterAuthStateHandlers.UserManagerEventsRegistered');

    this.authService.manager.events.addUserSignedOut(() => {
      this.log('RegisterAuthStateHandlers.UserSignedOut.Event');
    });

    this.authService.manager.events.addAccessTokenExpired(() => {
      this.log('RegisterAuthStateHandlers.AccessTokenExpired.Event');
    });

    this.authService.manager.events.addSilentRenewError((error: unknown) => {
      this.log('RegisterAuthStateHandlers.SilentRenewError.Event', error);
    });
  }

  handleLogoutviaids(otherTab = false) {
    if (this.logoutInProgress) {
      this.log('HandleLogoutViaIds.Skipped', {
        otherTab,
        reason: 'logoutInProgress'
      });
      return;
    }

    this.log('HandleLogoutViaIds.Start', {
      otherTab,
      href: window.location.href
    });

    if (!otherTab) {
      this.handleLogout();
      return;
    }

    this.logoutInProgress = true;

    this.clearAuthState().finally(() => {
  this.log('HandleLogoutViaIds.NavigateLoggedOutForIdsLogin');

  this.router.navigate(['/loggedout'], {
    queryParams: {
      source: 'webapp-forced',
      redirectToIdsLogin: '1'
    }
  });

  this.logoutInProgress = false;
});
  }

  private async clearAuthState() {
    this.log('ClearAuthState.Start', {
      hasUser: !!this.authService.user,
      isLoggedInFlag: this.storage.ls.getItem('isLoggedIn', true)
    });

    this.webappHeartbeatService.stop();

    try {
      await this.authService.manager?.removeUser();
      this.log('ClearAuthState.RemoveUser.Success');
    } catch (error) {
      this.log('ClearAuthState.RemoveUser.Error', error);
    }

    this.removeOidcStorageEntries();

    this.authService.clearSessionTimeout();
    this.authService.setUserDetails(null);

    this.storage.ls.deleteItem('isLoggedIn', true);

    sessionStorage.removeItem('returnUrl');
    sessionStorage.removeItem(this.logoutCallbackExpectedKey);

    window.localStorage.removeItem(this.forcedLogoutSignalKey);

    this.log('ClearAuthState.End');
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

      this.log('ClearAuthState.RemoveOidcStorageEntries', removedKeys);
    } catch (error) {
      this.log('ClearAuthState.RemoveOidcStorageEntries.Error', error);
    }
  }

  private registerLogoutBroadcastChannel() {
    if (!('BroadcastChannel' in window)) {
      this.log('BroadcastChannel.NotSupported');
      return;
    }

    this.logoutBroadcastChannel = new BroadcastChannel('loyaltyui.logout');

    this.logoutBroadcastChannel.onmessage = (event: MessageEvent) => {
      this.log('BroadcastChannel.LogoutReceived', event.data);
      this.triggerForcedLogout('BroadcastChannel');
    };

    this.log('BroadcastChannel.Registered');
  }

  private startSessionRecheck() {
    this.sessionRecheckIntervalId = window.setInterval(() => {
      if (document.visibilityState === 'visible') {
        this.revalidateAuthSession('interval');
      }
    }, this.sessionRecheckMinIntervalMs);

    this.log('SessionRecheck.Started', {
      intervalMs: this.sessionRecheckMinIntervalMs
    });
  }

  private async revalidateAuthSession(reason: string) {
    if (this.logoutInProgress || this.sessionRecheckInProgress) {
      this.log('SessionRecheck.Skipped', {
        reason,
        logoutInProgress: this.logoutInProgress,
        sessionRecheckInProgress: this.sessionRecheckInProgress
      });
      return;
    }

    if (!this.authService.isAuthenticated() || !this.authService.manager?.signinSilent) {
      this.log('SessionRecheck.SkippedNotAuthenticated', {
        reason,
        isAuthenticated: this.authService.isAuthenticated()
      });
      return;
    }

    const now = Date.now();
    if (now - this.lastSessionRecheckAt < this.sessionRecheckMinIntervalMs) {
      this.log('SessionRecheck.SkippedThrottled', {
        reason,
        msSinceLastCheck: now - this.lastSessionRecheckAt
      });
      return;
    }

    this.sessionRecheckInProgress = true;
    this.lastSessionRecheckAt = now;

    this.log('SessionRecheck.Start', {
      reason,
      href: window.location.href,
      userName: this.authService.user?.profile?.name
    });

    try {
      await this.authService.manager.signinSilent();
      this.log('SessionRecheck.Success', reason);
    } catch (error) {
      this.log('SessionRecheck.Error', {
        reason,
        error: error
      });
      //this.triggerForcedLogout('session-recheck-failed:' + reason);
    } finally {
      this.sessionRecheckInProgress = false;
    }
  }

  private triggerForcedLogout(reason: string) {
    if (this.logoutInProgress) {
      this.log('TriggerForcedLogout.SkippedAlreadyInProgress', reason);
      return;
    }

    if (this.isLoggedOutRoute()) {
      this.log('TriggerForcedLogout.SkippedLoggedOutRoute', reason);
      window.localStorage.removeItem(this.forcedLogoutSignalKey);
      return;
    }

    this.log('TriggerForcedLogout', {
      reason,
      href: window.location.href,
      hasUser: !!this.authService.user,
      isLoggedInFlag: this.storage.ls.getItem('isLoggedIn', true)
    });

    window.localStorage.removeItem(this.forcedLogoutSignalKey);
    this.log('TriggerForcedLogout.SignalCleared', reason);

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

      if (this.isLoggedOutRoute()) {
        this.log('ForcedLogoutMonitor.ClearSignalOnLoggedOutRoute', signal);
        window.localStorage.removeItem(this.forcedLogoutSignalKey);
        return;
      }

      this.log('ForcedLogoutMonitor.SignalDetected', signal);
      this.triggerForcedLogout('forced-logout-monitor');
    }, 1000);

    this.log('ForcedLogoutMonitor.Started');
  }

  private startWebappHeartbeat() {
    if (this.isLoggedOutRoute()) {
      this.log('WebappHeartbeat.SkippedLoggedOutRoute');
      return;
    }

    if (!this.authService.isAuthenticated()) {
      this.log('WebappHeartbeat.SkippedNotAuthenticated');
      return;
    }

    this.webappHeartbeatService.start();
    this.log('WebappHeartbeat.Started', {
      intervalSeconds: environment.heartbeat_interval_seconds,
      webAppUrl: environment.urls?.webAppBaseUrl || environment.web_app_url,
      heartbeatPath: environment.urls?.webAppHeartbeatPath || environment.web_app_heartbeat_path
    });
  }

  private isLoggedOutRoute(): boolean {
    return window.location.pathname.toLowerCase().endsWith('/loggedout');
  }

  private log(stage: string, payload?: unknown) {
    writeLogoutTrace(this.logoutLogPrefix, stage, payload);
  }
}
