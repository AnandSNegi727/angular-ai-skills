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
  private readonly forcedLogoutSignalMaxAgeMs = 15000;

  private authStateMonitorId: number | null = null;
  private logoutInProgress = false;
  private logoutBroadcastChannel?: BroadcastChannel;

  title = 'ATI.Loyalty.UI';
  apiUrl: string = 'Comp';

  private readonly storageEventHandler = (event: StorageEvent) => {
    if (event.key !== this.forcedLogoutSignalKey || !event.newValue) {
      return;
    }

    this.log('StorageEvent.ForcedLogout', event.newValue);

    if (this.shouldHandleForcedLogoutSignal(event.newValue)) {
      this.triggerForcedLogout('storage-event');
    }
  };

  constructor(
    private translate: TranslateService,
    private storage: ATStorageService,
    private common: CommonTranslateService,
    private snackbar: SnackbarService,
    private router: Router,
    private authService: AuthService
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
    this.startAuthStateMonitor();
  }

  ngOnDestroy(): void {
    window.removeEventListener('storage', this.storageEventHandler);

    if (this.authStateMonitorId !== null) {
      window.clearInterval(this.authStateMonitorId);
      this.authStateMonitorId = null;
    }

    if (this.logoutBroadcastChannel) {
      this.logoutBroadcastChannel.close();
    }

    this.subscriptions.unsubscribe();
  }

  updateSideNavVisibility(url: string) {
    const hiddenRoutes = ['/loggedout', '/updateconfiguration'];
    this.showSideNav = !hiddenRoutes.includes(url);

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
      this.handleLogoutviaids(true);
    });

    this.authService.manager.events.addAccessTokenExpired(() => {
      this.log('RegisterAuthStateHandlers.AccessTokenExpired.Event');
      this.handleLogoutviaids(true);
    });

    this.authService.manager.events.addSilentRenewError((error: unknown) => {
      this.log('RegisterAuthStateHandlers.SilentRenewError.Event', error);
      this.handleLogoutviaids(true);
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
      this.log('HandleLogoutViaIds.NavigateLoggedOut');
      this.router.navigateByUrl('/loggedout');
      this.logoutInProgress = false;
    });
  }

  private async clearAuthState() {
    this.log('ClearAuthState.Start', {
      hasUser: !!this.authService.user,
      isLoggedInFlag: this.storage.ls.getItem('isLoggedIn', true)
    });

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

  private startAuthStateMonitor() {
    this.authStateMonitorId = window.setInterval(() => {
      this.checkForForcedLogout();
    }, 1000);

    this.checkForForcedLogout();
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

  private checkForForcedLogout() {
    if (this.logoutInProgress) {
      return;
    }

    const forcedLogoutSignal = window.localStorage.getItem(this.forcedLogoutSignalKey);

    if (this.shouldHandleForcedLogoutSignal(forcedLogoutSignal)) {
      this.log('AuthStateMonitor.ForcedLogoutSignalDetected', forcedLogoutSignal);
      this.triggerForcedLogout('signal-present');
    }
  }

  private triggerForcedLogout(reason: string) {
    if (this.logoutInProgress) {
      this.log('TriggerForcedLogout.SkippedAlreadyInProgress', reason);
      return;
    }

    this.log('TriggerForcedLogout', {
      reason,
      href: window.location.href,
      hasUser: !!this.authService.user,
      isLoggedInFlag: this.storage.ls.getItem('isLoggedIn', true)
    });

    this.handleLogoutviaids(true);
  }

  private shouldHandleForcedLogoutSignal(forcedLogoutSignal: string | null): boolean {
    if (!forcedLogoutSignal) {
      return false;
    }

    try {
      const parsedSignal = JSON.parse(forcedLogoutSignal);
      const timestamp = parsedSignal?.timestamp ? Date.parse(parsedSignal.timestamp) : NaN;

      if (Number.isNaN(timestamp)) {
        window.localStorage.removeItem(this.forcedLogoutSignalKey);

        this.log('AuthStateMonitor.InvalidForcedLogoutSignalRemoved', forcedLogoutSignal);

        return false;
      }

      const isRecent = Date.now() - timestamp <= this.forcedLogoutSignalMaxAgeMs;

      if (!isRecent) {
        window.localStorage.removeItem(this.forcedLogoutSignalKey);

        this.log('AuthStateMonitor.StaleForcedLogoutSignalRemoved', forcedLogoutSignal);

        return false;
      }

      return true;
    } catch (error) {
      window.localStorage.removeItem(this.forcedLogoutSignalKey);

      this.log('AuthStateMonitor.ForcedLogoutSignalParseError', error);

      return false;
    }
  }

  private log(stage: string, payload?: unknown) {
    writeLogoutTrace(this.logoutLogPrefix, stage, payload);
  }
}