import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  AppInitializerService,
  AuthService,
} from '@aristocrat/components/auth';
import { ATStorageService } from '@aristocrat/components/services/storage';
import { environment } from '../../environments/environment';
import { lastValueFrom } from 'rxjs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { ExternalService } from './external.service';
import { Router } from '@angular/router';
import { CommonTranslateService } from '../../common/services/common-translate.service';
import {
  getWebAppBaseUrl,
  getWebAppContinueIdsLogoutUrl,
  getWebAppHeartbeatUrl,
  getWebAppLoginUrl,
  getWebAppOrigin,
  getWebAppSpaLogoutUrl
} from '../utils/webapp-url.util';
import { closeCurrentTab, redirectOwningBrowserContext } from '../utils/logout-tab.util';

@Injectable({
  providedIn: 'root',
})
export class InitializerService {
  private readonly logoutCallbackExpectedKey = 'loyaltyui.logoutCallbackExpected';
  private readonly forcedLogoutSignalKey = 'loyaltyui.forceLogout';
  private readonly authServiceSignoutPatchedKey = '__loyaltyUiSignoutPatched';
  private readonly logPrefix = '[LogoutSync][LoyaltyUI][Exception]';
  private readonly tracePrefix = '[LogoutSync][LoyaltyUI][Initializer]';

  constructor(
    private router: Router,
    private common: CommonTranslateService,
    private appInitializer: AppInitializerService,
    private storage: ATStorageService,
    private authService: AuthService,
    private http: HttpClient,
    private externalservice: ExternalService
  ) { }

  async authenticate() {
    try {
      this.storage.prefix = environment.appPrefix;

      let appConfig: any
      let idsurl: string;
      let eapiurl: any;

      try {
        //Fetching data from app config when deployed on cluster        
        appConfig = await lastValueFrom(this.http.get('./assets/app-config.json').pipe(data => data));        
        idsurl = 'https://' + appConfig.OIDC.authority + '/identityserver';
        eapiurl = 'https://'+ appConfig.EAPI_DNS;
        this.trace('AppConfigLoaded', {
          source: 'app-config.json',
          ...this.getRawAppConfigUrlTrace(appConfig)
        });

      } catch (error) {
        this.logException('LoadClusterAppConfigFailed', error);
        appConfig = await lastValueFrom(this.http.get('./assets/temptokenfile.json').pipe(data => data));
        idsurl = appConfig.singlednsname + '/identityserver';
        eapiurl = appConfig.singlednsname;
        this.trace('AppConfigLoaded', {
          source: 'temptokenfile.json',
          ...this.getRawAppConfigUrlTrace(appConfig)
        });
      }
      environment.OIDC_CLIENT_SETTINGS.authority = idsurl;
      environment.urls.idsAuthority = idsurl;
      environment.web_api_url = eapiurl;

      environment.urls.webAppBaseUrl = appConfig.WEBAPP_URL || environment.urls.webAppBaseUrl;
      environment.urls.webAppHeartbeatPath = appConfig.WEBAPP_HEARTBEAT_PATH || environment.urls.webAppHeartbeatPath;
      environment.heartbeat_interval_seconds = Number(appConfig.HEARTBEAT_INTERVAL_SECONDS) || 30;

      environment.urls.webAppContinueIdsLogoutPath = appConfig.WEBAPP_CONTINUE_IDS_LOGOUT_PATH || environment.urls.webAppContinueIdsLogoutPath;
      environment.urls.webAppSpaLogoutPath = appConfig.webappFrontChannelLogoutUrl || appConfig.WEBAPP_SPA_LOGOUT_PATH || environment.urls.webAppSpaLogoutPath;
      environment.urls.webAppLoginPath = appConfig.WEBAPP_LOGIN_PATH || environment.urls.webAppLoginPath;

      this.trace('ResolvedRuntimeUrls', this.getLogoutUrlTrace());

      this.authService.updateSettings(environment.OIDC_CLIENT_SETTINGS);
      this.patchAuthServiceSignout();

      if (this.isLogoutCallback()) {
        this.trace('LogoutCallbackDetected', this.getCurrentNavigationTrace());
        await this.handleLogoutCallback();
        return;
      }

      if (this.isLoggedOutRoute()) {
        this.trace('LoggedOutRouteDetected', this.getCurrentNavigationTrace());
        await this.clearLoggedOutState();
        return;
      }

      // Keep the original Angular route so IDS login can return the user to the
      // same Loyalty UI view instead of always landing on the shell root.
      const hashPath = window.location.hash;
      const currentPath = hashPath ? hashPath.replace('#', '') : window.location.pathname;

      // Capture the originally requested Loyalty UI route before IDS redirects to
      // its login page. Without this, a first-time visit to a deep link such as
      // /updateconfiguration comes back to the app root and Angular applies the
      // default rewardrulelist redirect instead of restoring the requested page.
      if (!sessionStorage.getItem('returnUrl')) {
        const normalizedCurrentPath = (currentPath || '').replace(/\/+$/, '');
        if (!this.authService.isAuthenticated() &&
          normalizedCurrentPath &&
          normalizedCurrentPath !== '/ati.loyaltyui' &&
          !normalizedCurrentPath.endsWith('/loggedout')) {
          sessionStorage.setItem('returnUrl', currentPath);
          this.trace('CapturedReturnUrlBeforeLogin', { currentPath, normalizedCurrentPath });
        }
      }
      await this.appInitializer.verifyAuthentication();

      await this.initialWork();

      if (this.authService.isAuthenticated()) {
        let returnUrl = sessionStorage.getItem('returnUrl');
        if (returnUrl) {
          sessionStorage.removeItem('returnUrl');
          if (returnUrl.startsWith('/ati.loyaltyui')) {
            returnUrl = returnUrl.replace('/ati.loyaltyui', '');
          }
          // Only fall back to the default landing page when the stored route is
          // empty. Valid deep links such as /updateconfiguration must win here.
          if (!returnUrl || returnUrl === '/') {
            returnUrl = '/rewardrulelist';
          }
          this.trace('PostLoginNavigateToStoredReturnUrl', { returnUrl });
          this.router.navigateByUrl(returnUrl).then(() => {
            this.common.postLoginNavigation$.next(returnUrl ?? "");
          });
        }
      }

      if (!this.storage.ls.getItem('isLoggedIn', true)) {
        try {
          this.storage.ls.setItem('isLoggedIn', 'true', true);
        } catch (error) {
          this.logException('PersistIsLoggedInFailed', error);
        }
      }

      this.clearForcedLogoutSignalAfterBootstrap();
      return;
    } catch (error) {
      this.logException('AuthenticateFailed', error);
      return Promise.reject(error);
    }
  }

  async initialWork() {
    if (this.authService.isAuthenticated()) {
      let autoconfigUrl: string | undefined
      autoconfigUrl = environment.web_api_url + '/ati.loyaltyui';
      let urlname1: string = `${environment.web_api_url}${environment.web_backendeapi_url}SystemSetting`
      let requestbody: any = [
        {
          "settingKey": "AutoConfig.Address",
          "value": '' + autoconfigUrl + ''

        }
      ];
      const responsedata1 = this.externalservice.UpdateSystemSetting(urlname1, requestbody)// TO DO
      await lastValueFrom(responsedata1).catch((error: HttpErrorResponse) => { });

      let userName: string | undefined
      userName = this.authService.user?.profile.name;
      let urlname: string = `${environment.web_backendeapi_url}UserFunction/UserFunction/${userName}/${this.authService.user?.profile['domain_name']}`
      const responsedata = this.externalservice.GetUserGroupData(urlname);
      const getallResponse: any = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { });
      
      if (getallResponse != undefined) {
        environment.usergroupPermission=getallResponse.Result.UserFunctions;        
        let permission = getallResponse.Result.UserFunctions.find((x: any) => x.FunctionName === Configuiconstant.VIEWAUTOCONFIGURATION)
        if (permission != undefined) {          
          environment.userid = getallResponse.Result.UserId;          
          if(this.authService.user!=null)
          {
            let profilename=this.authService.user.profile.name;
            if(profilename!=undefined)
            {             
              environment.loggedinusername=profilename;
            }
          }     
          
          environment.isAutoConfigAllowed = true;
          environment.propertyCode=getallResponse.Result.DefaultCorpProp;
          environment.domainname=this.authService.user?.profile['domain_name'];
        }
      }
    }
  }

  private isLogoutCallback(): boolean {
    const params = new URLSearchParams(window.location.search);
    const isCallback = this.isLogoutCallbackExpected() && params.has('state') && !params.has('code');
    this.trace('EvaluateLogoutCallback', {
      isCallback,
      logoutCallbackExpected: this.isLogoutCallbackExpected(),
      hasState: params.has('state'),
      hasCode: params.has('code'),
      ...this.getCurrentNavigationTrace()
    });

    return isCallback;
  }

  private isLoggedOutRoute(): boolean {
    return window.location.pathname.toLowerCase().endsWith('/loggedout');
  }

  private async handleLogoutCallback() {
    this.trace('HandleLogoutCallbackStart', {
      ...this.getCurrentNavigationTrace(),
      ...this.getLogoutUrlTrace()
    });

    try {
      await this.authService.manager?.signoutRedirectCallback();
      this.trace('SignoutRedirectCallbackCompleted', this.getCurrentNavigationTrace());
    } catch (error) {
      this.logException('SignoutRedirectCallbackFailed', error);
    }

    await this.clearLoggedOutState();
    this.redirectToWebAppLogout();
  }

  private redirectToWebAppLogout() {
    const logoutUrl = getWebAppSpaLogoutUrl() || getWebAppContinueIdsLogoutUrl();
    if (!logoutUrl) {
      this.trace('RedirectToWebAppLogoutSkippedNoLogoutUrl', this.getLogoutUrlTrace());
      window.history.replaceState({}, document.title, window.location.pathname);
      this.trace('NavigateToLoggedOutRoute', { route: '/loggedout' });
      this.router.navigateByUrl('/loggedout');
      return;
    }

    // After Loyalty UI finishes its own callback cleanup, hand control back to the
    // WebApp logout endpoint so the shared IDS session can finish consistently.
    const returnUrl = getWebAppLoginUrl() || `${window.location.origin}/ati.loyaltyui/loggedout`;
    const separator = logoutUrl.includes('?') ? '&' : '?';
    const finalUrl = `${logoutUrl}${separator}returnUrl=${encodeURIComponent(returnUrl)}&ts=${Date.now()}`;
    const traceData = {
      logoutUrl,
      returnUrl,
      finalUrl,
      hasOpener: !!window.opener,
      openerClosed: window.opener ? window.opener.closed : undefined,
      ...this.getLogoutUrlTrace()
    };

    if (redirectOwningBrowserContext(finalUrl)) {
      this.trace('RedirectWebAppViaOpenerAndCloseCurrentTab', traceData);
      closeCurrentTab(250);
      return;
    }

    this.trace('RedirectCurrentTabToWebAppLogout', traceData);
    window.location.replace(finalUrl);
  }

  private async clearLoggedOutState() {
    this.trace('ClearLoggedOutStateStart', this.getCurrentNavigationTrace());
    try {
      this.authService.notifyOtherTabs();
      this.trace('NotifyOtherTabsCompleted');
    } catch (error) {
      this.logException('NotifyOtherTabsFailed', error);
    }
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
    this.trace('ClearLoggedOutStateCompleted', this.getCurrentNavigationTrace());
  }

  private isLogoutCallbackExpected(): boolean {
    return sessionStorage.getItem(this.logoutCallbackExpectedKey) === 'true';
  }

  private patchAuthServiceSignout() {
    const authServiceWithPatchState = this.authService as AuthService & {
      [key: string]: unknown;
    };

    if (authServiceWithPatchState[this.authServiceSignoutPatchedKey]) {
      return;
    }

    authServiceWithPatchState[this.authServiceSignoutPatchedKey] = true;
    this.authService.signout = () => {
      void this.handlePatchedSignout();
    };
  }

  private async handlePatchedSignout() {
    const expectsLogoutCallback = this.isLogoutCallbackExpected();
    this.trace('PatchedSignoutStart', {
      expectsLogoutCallback,
      ...this.getCurrentNavigationTrace(),
      ...this.getLogoutUrlTrace()
    });

    if (expectsLogoutCallback) {
      try {
        const user = await this.authService.manager?.getUser();
        const idToken = user?.id_token || this.authService.user?.id_token;

        await this.authService.manager?.clearStaleState();
        this.trace('SignoutRedirectStart', {
          hasIdTokenHint: !!idToken,
          authority: environment.OIDC_CLIENT_SETTINGS.authority,
          redirectUri: environment.OIDC_CLIENT_SETTINGS.redirect_uri,
          postLogoutRedirectUri: environment.OIDC_CLIENT_SETTINGS.post_logout_redirect_uri
        });

        await this.authService.manager?.signoutRedirect(
          idToken ? { id_token_hint: idToken } : undefined
        );
        return;
      } catch (error) {
        this.logException('PatchedSignoutRedirectFailed', error);
      }
    }

    await this.clearLoggedOutState();

    const fallbackUrl = getWebAppContinueIdsLogoutUrl() || getWebAppLoginUrl() || `${window.location.origin}/ati.loyaltyui`;
    this.trace('PatchedSignoutFallbackRedirect', { fallbackUrl, ...this.getLogoutUrlTrace() });
    window.location.replace(fallbackUrl);
  }

  private removeOidcStorageEntries() {
    try {
      const removedKeys: string[] = [];
      const prefixes = ['oidc.user:', 'oidc.', 'signin.', 'signout.'];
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

  private clearForcedLogoutSignalAfterBootstrap() {
    const signal = window.localStorage.getItem(this.forcedLogoutSignalKey);
    if (!signal) {
      return;
    }

    try {
      const parsedSignal = JSON.parse(signal);
      const timestamp = parsedSignal?.timestamp ? Date.parse(parsedSignal.timestamp) : NaN;

      if (Number.isNaN(timestamp)) {
        this.trace('ClearForcedLogoutSignalInvalidTimestamp', { signal });
        window.localStorage.removeItem(this.forcedLogoutSignalKey);
        return;
      }

      if (this.isLoggedOutRoute()) {
        this.trace('KeepForcedLogoutSignalOnLoggedOutRoute', { signal: parsedSignal });
        return;
      }

      this.trace('ClearForcedLogoutSignalAfterBootstrap', { signal: parsedSignal });
      window.localStorage.removeItem(this.forcedLogoutSignalKey);
    } catch (error) {
      this.logException('ClearForcedLogoutSignalFailed', error);
      window.localStorage.removeItem(this.forcedLogoutSignalKey);
    }
  }

  private getRawAppConfigUrlTrace(appConfig: any): Record<string, unknown> {
    return {
      oidcAuthority: appConfig?.OIDC?.authority,
      eapiDns: appConfig?.EAPI_DNS,
      webAppUrl: appConfig?.WEBAPP_URL,
      webAppHeartbeatPath: appConfig?.WEBAPP_HEARTBEAT_PATH,
      heartbeatIntervalSeconds: appConfig?.HEARTBEAT_INTERVAL_SECONDS,
      webAppContinueIdsLogoutPath: appConfig?.WEBAPP_CONTINUE_IDS_LOGOUT_PATH,
      webAppSpaLogoutPath: appConfig?.WEBAPP_SPA_LOGOUT_PATH,
      webAppFrontChannelLogoutUrl: appConfig?.webappFrontChannelLogoutUrl,
      webAppLoginPath: appConfig?.WEBAPP_LOGIN_PATH
    };
  }

  private getLogoutUrlTrace(): Record<string, unknown> {
    return {
      idsAuthority: environment.urls.idsAuthority,
      oidcAuthority: environment.OIDC_CLIENT_SETTINGS.authority,
      oidcRedirectUri: environment.OIDC_CLIENT_SETTINGS.redirect_uri,
      oidcPostLogoutRedirectUri: environment.OIDC_CLIENT_SETTINGS.post_logout_redirect_uri,
      webApiUrl: environment.web_api_url,
      webAppBaseUrl: getWebAppBaseUrl(),
      webAppOrigin: getWebAppOrigin(),
      webAppHeartbeatUrl: getWebAppHeartbeatUrl(),
      webAppContinueIdsLogoutUrl: getWebAppContinueIdsLogoutUrl(),
      webAppSpaLogoutUrl: getWebAppSpaLogoutUrl(),
      webAppLoginUrl: getWebAppLoginUrl(),
      configuredUrlSet: environment.urls
    };
  }

  private getCurrentNavigationTrace(): Record<string, unknown> {
    return {
      href: window.location.href,
      origin: window.location.origin,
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

  private logException(context: string, error: unknown): void {
    console.error(`${this.logPrefix}[${context}]`, error);
  }
}
