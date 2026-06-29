import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  AppInitializerService,
  AuthService,
} from '@aristocrat/components/auth';
import { ATStorageService } from '@aristocrat/components/services/storage';
import { environment } from '../../environments/environment';
import { firstValueFrom, lastValueFrom } from 'rxjs';
import { Configuiconstant } from '../shared/constants/Configuiconstant';
import { ExternalService } from './external.service';
import { Router } from '@angular/router';
import { CommonTranslateService } from '../../common/services/common-translate.service';
import {
  getWebAppContinueIdsLogoutUrl,
  getWebAppLoginUrl,
  getWebAppSpaLogoutUrl
} from '../utils/webapp-url.util';
import { closeCurrentTab, redirectOwningBrowserContext } from '../utils/logout-tab.util';
import { RewardruleService } from './rewardrule.service';

@Injectable({
  providedIn: 'root',
})
export class InitializerService {
  properties: any[] = [];
  masterPropertyData: any[] = [];
  private readonly logoutCallbackExpectedKey = 'loyaltyui.logoutCallbackExpected';
  private readonly forcedLogoutSignalKey = 'loyaltyui.forceLogout';
  private readonly authServiceSignoutPatchedKey = '__loyaltyUiSignoutPatched';
  private readonly logPrefix = '[LogoutSync][LoyaltyUI][Exception]';
  private readonly actualUrlStorageKey = 'actualurl';
  private readonly returnUrlStorageKey = 'returnUrl';
  private readonly loyaltyBasePath = '/ati.loyaltyui';
  private readonly defaultLandingRoute = '/rewardrulelist';
  private readonly preservedQueryParams = ['GroupAndReward'];

  constructor(
    private router: Router,
    private common: CommonTranslateService,
    private appInitializer: AppInitializerService,
    private storage: ATStorageService,
    private authService: AuthService,
    private http: HttpClient,
    private externalservice: ExternalService,
    private rewardRuleService: RewardruleService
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

      } catch (error) {
        this.logException('LoadClusterAppConfigFailed', error);
        appConfig = await lastValueFrom(this.http.get('./assets/temptokenfile.json').pipe(data => data));
        idsurl = appConfig.singlednsname + '/identityserver';
        eapiurl = appConfig.singlednsname;
      }
      environment.OIDC_CLIENT_SETTINGS.authority = idsurl;
      environment.urls.idsAuthority = idsurl;
      environment.web_api_url = eapiurl;

      environment.urls.webAppBaseUrl = appConfig.WEBAPP_URL || environment.urls.webAppBaseUrl;
      environment.heartbeat_interval_seconds = Number(appConfig.HEARTBEAT_INTERVAL_SECONDS) || 30;

      this.authService.updateSettings(environment.OIDC_CLIENT_SETTINGS);
      this.patchAuthServiceSignout();

      if (this.isLogoutCallback()) {
        await this.handleLogoutCallback();
        return;
      }

      if (this.isLoggedOutRoute()) {
        const shouldNotifyTabs = !this.isLoggedOutHandoffRoute();
        await this.clearLoggedOutState(shouldNotifyTabs);
        return;
      }

      // Keep the original Angular route so IDS login can return the user to the
      // same Loyalty UI view instead of always landing on the shell root.
      const hashPath = window.location.hash;
      const currentPath = hashPath ? hashPath.replace('#', '') : window.location.pathname;

      this.captureActualUrl();

      // Capture the originally requested Loyalty UI route before IDS redirects to
      // its login page. Without this, a first-time visit to a deep link such as
      // /updateconfiguration comes back to the app root and Angular applies the
      // default rewardrulelist redirect instead of restoring the requested page.

      this.captureReturnUrl(currentPath);
      
      await this.appInitializer.verifyAuthentication();

      await this.initialWork();
      
      if (this.authService.isAuthenticated()) {
        await this.loadProperties();
        await this.handlePostLoginNavigation();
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

  private captureActualUrl(): void {
    const params = new URLSearchParams(window.location.search);
    const shouldPreserveUrl = this.preservedQueryParams.some((param) => params.has(param));

    if (!shouldPreserveUrl) {
      return;
    }

    sessionStorage.setItem(this.actualUrlStorageKey, this.getCurrentLoyaltyRoute());
  }

  private captureReturnUrl(currentPath: string): void {
    if (sessionStorage.getItem(this.returnUrlStorageKey)) {
      return;
    }

    const normalizedCurrentPath = (currentPath || '').replace(/\/+$/, '');
    if (
      this.authService.user?.expired === true &&
      normalizedCurrentPath &&
      normalizedCurrentPath !== this.loyaltyBasePath &&
      !normalizedCurrentPath.endsWith('/loggedout')) {
      sessionStorage.setItem(this.returnUrlStorageKey, currentPath);
    }
  }

  private async handlePostLoginNavigation(): Promise<void> {
    const actualUrl = sessionStorage.getItem(this.actualUrlStorageKey);

    if (actualUrl) {
      if (sessionStorage.getItem(this.returnUrlStorageKey)) {
        sessionStorage.removeItem(this.returnUrlStorageKey);
      }

      try {
        await this.router.navigateByUrl(actualUrl);
        this.common.postLoginNavigation$.next(actualUrl);
      } finally {
        sessionStorage.removeItem(this.actualUrlStorageKey);
      }

      return;
    }

    let returnUrl = sessionStorage.getItem(this.returnUrlStorageKey);
    if (!returnUrl) {
      return;
    }

    sessionStorage.removeItem(this.returnUrlStorageKey);
    returnUrl = this.normalizeReturnUrl(returnUrl);

    await this.router.navigateByUrl(returnUrl);
    this.common.postLoginNavigation$.next(returnUrl);
  }

  private getCurrentLoyaltyRoute(): string {
    const currentPath = window.location.pathname;
    const basePathLength = this.loyaltyBasePath.length;
    const relativePath = currentPath.toLowerCase().startsWith(this.loyaltyBasePath)
      ? currentPath.slice(basePathLength) || '/'
      : currentPath;

    return `${relativePath}${window.location.search}`;
  }

  private normalizeReturnUrl(returnUrl: string): string {
    if (returnUrl.startsWith(this.loyaltyBasePath)) {
      returnUrl = returnUrl.replace(this.loyaltyBasePath, '');
    }

    // Only fall back to the default landing page when the stored route is
    // empty. Valid deep links such as /updateconfiguration must win here.
    if (!returnUrl || returnUrl === '/') {
      returnUrl = this.defaultLandingRoute;
    }

    return returnUrl;
  }

  private isLogoutCallback(): boolean {
    const params = new URLSearchParams(window.location.search);
    return this.isLogoutCallbackExpected() && params.has('state') && !params.has('code');
  }

  private isLoggedOutRoute(): boolean {
    return window.location.pathname.toLowerCase().endsWith('/loggedout');
  }

  private async handleLogoutCallback() {
    try {
      await this.authService.manager?.signoutRedirectCallback();
    } catch (error) {
      this.logException('SignoutRedirectCallbackFailed', error);
    }

    await this.clearLoggedOutState();
    this.redirectToWebAppLogout();
  }

  private redirectToWebAppLogout() {
    const logoutUrl = getWebAppSpaLogoutUrl() || getWebAppContinueIdsLogoutUrl();
    if (!logoutUrl) {
      window.history.replaceState({}, document.title, window.location.pathname);
      this.router.navigateByUrl('/loggedout');
      return;
    }

    // After Loyalty UI finishes its own callback cleanup, hand control back to the
    // WebApp logout endpoint so the shared IDS session can finish consistently.
    const returnUrl = getWebAppLoginUrl() || `${window.location.origin}/ati.loyaltyui/loggedout`;
    const separator = logoutUrl.includes('?') ? '&' : '?';
    const finalUrl = `${logoutUrl}${separator}returnUrl=${encodeURIComponent(returnUrl)}&ts=${Date.now()}`;

    if (redirectOwningBrowserContext(finalUrl)) {
      closeCurrentTab(250);
      return;
    }

    window.location.replace(finalUrl);
  }

  private async clearLoggedOutState(notifyTabs = true) {
    if (notifyTabs) {
      try {
        this.authService.notifyOtherTabs();
      } catch (error) {
        this.logException('NotifyOtherTabsFailed', error);
      }
    }

    try {
      await this.authService.manager?.removeUser();
    } catch (error) {
      this.logException('RemoveUserFailed', error);
    }

    this.removeOidcStorageEntries();
    this.authService.clearSessionTimeout();
    this.authService.setUserDetails(null);
    this.storage.ls.deleteItem('isLoggedIn', true);
    sessionStorage.removeItem(this.returnUrlStorageKey);
    sessionStorage.removeItem(this.actualUrlStorageKey);
    sessionStorage.removeItem(this.logoutCallbackExpectedKey);
  }

  private isLogoutCallbackExpected(): boolean {
    return sessionStorage.getItem(this.logoutCallbackExpectedKey) === 'true';
  }

  private isLoggedOutHandoffRoute(): boolean {
    const params = new URLSearchParams(window.location.search);
    // WebApp handoff and close-only tabs are already in their final logout path;
    // notifying other tabs here can create an extra visible /loggedout pass.
    return params.has('returnTo') || params.get('closeLoyaltyUiTab') === '1';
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

    if (expectsLogoutCallback) {
      try {
        const user = await this.authService.manager?.getUser();
        const idToken = user?.id_token || this.authService.user?.id_token;

        await this.authService.manager?.clearStaleState();

        await this.authService.manager?.signoutRedirect(
          idToken ? { id_token_hint: idToken } : undefined
        );
        return;
      } catch (error) {
        this.logException('PatchedSignoutRedirectFailed', error);
      }
    }

    await this.clearLoggedOutState();

    const fallbackUrl = getWebAppLoginUrl() || `${window.location.origin}/ati.loyaltyui`;
    window.location.replace(fallbackUrl);
  }

  private removeOidcStorageEntries() {
    try {
      const prefixes = ['oidc.user:', 'oidc.', 'signin.', 'signout.'];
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

  async loadProperties(): Promise<void> {

    const url =
      `${environment.web_api_url}${environment.web_propertyeapi_url}propertyinfo`;

    try {

      const res = await firstValueFrom(
        this.rewardRuleService.GetAllProperty(url)
      );

      const profiles = res?.result?.single ?? [];

      profiles.forEach(y => {

        const isUniverse = Boolean(
          y.extensions?.find(x => x.name === 'IsUniverseProperty')?.value
        );

        if (!isUniverse) {

          const propertyId = y.extensions?.find(
            x => x.name === 'PropertyId'
          )?.value;

          const propertyName = y.propertyProfile?.propertyName?.trim();

          const corpProp = y.propertyProfile?.corpProp;

          this.properties.push({
            label: propertyName,
            value: propertyName
          });

          this.masterPropertyData.push({
            id: propertyId,
            name: propertyName,
            corpProp: corpProp
          });
        }
      });

      this.properties.sort((a, b) =>
        a.label.toLowerCase().localeCompare(b.label.toLowerCase())
      );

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
        window.localStorage.removeItem(this.forcedLogoutSignalKey);
        return;
      }

      if (this.isLoggedOutRoute()) {
        return;
      }

      window.localStorage.removeItem(this.forcedLogoutSignalKey);
    } catch (error) {
      this.logException('ClearForcedLogoutSignalFailed', error);
      window.localStorage.removeItem(this.forcedLogoutSignalKey);
    }
  }

  private logException(context: string, error: unknown): void {
    console.error(`${this.logPrefix}[${context}]`, error);
  }
}
