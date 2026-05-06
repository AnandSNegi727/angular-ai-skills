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
import { readLogoutTrace, writeLogoutTrace } from '../utils/logout-trace';

@Injectable({
  providedIn: 'root',
})
export class InitializerService {
  private readonly logoutLogPrefix = '[LogoutSync][LoyaltyUI][Initializer]';
  private readonly logoutCallbackExpectedKey = 'loyaltyui.logoutCallbackExpected';
  private readonly forcedLogoutSignalKey = 'loyaltyui.forceLogout';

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
      const existingTrace = readLogoutTrace();
      if (existingTrace.length) {
        console.log(`${this.logoutLogPrefix}[TraceBuffer.Replayed]`, existingTrace);
      }
      this.log('Authenticate.Start', {
        href: window.location.href,
        search: window.location.search,
        pathname: window.location.pathname
      });
      this.storage.prefix = environment.appPrefix;

      let appConfig: any
      let idsurl: string;
      let eapiurl: any;

      try {
        //Fetching data from app config when deployed on cluster        
        appConfig = await lastValueFrom(this.http.get('./assets/app-config.json').pipe(data => data));        
        idsurl = 'https://' + appConfig.OIDC.authority + '/identityserver';
        eapiurl = 'https://'+ appConfig.EAPI_DNS;
        this.log('Authenticate.AppConfig.Cluster', appConfig);

      } catch (error) {
        appConfig = await lastValueFrom(this.http.get('./assets/temptokenfile.json').pipe(data => data));
        idsurl = appConfig.singlednsname + '/identityserver';
        eapiurl = appConfig.singlednsname;
        this.log('Authenticate.AppConfig.LocalFallback', appConfig);
      }
      environment.OIDC_CLIENT_SETTINGS.authority = idsurl;
      environment.web_api_url = eapiurl;
      environment.web_app_frontchannel_logout_url = appConfig.WEBAPP_FRONTCHANNEL_LOGOUT_URL
        || appConfig.webappFrontChannelLogoutUrl
        || 'http://localhost:49773/SessionOut.aspx?spalogout=1';
      this.log('Authenticate.SettingsUpdated', {
        authority: environment.OIDC_CLIENT_SETTINGS.authority,
        postLogoutRedirectUri: environment.OIDC_CLIENT_SETTINGS.post_logout_redirect_uri,
        silentRedirectUri: environment.OIDC_CLIENT_SETTINGS.silent_redirect_uri,
        webAppFrontchannelLogoutUrl: environment.web_app_frontchannel_logout_url
      });

      //Updating IDS url which will come from Pipeline
      this.authService.updateSettings(environment.OIDC_CLIENT_SETTINGS)
      this.log('Authenticate.AuthServiceSettingsApplied');

      if (this.isLoggedOutRoute()) {
        this.log('Authenticate.LoggedOutRouteDetected');
        await this.clearLoggedOutState();
        return;
      }

      if (this.isLogoutCallback()) {
        this.log('Authenticate.LogoutCallbackDetected', this.getQueryParamsSnapshot());
        await this.handleLogoutCallback();
        return;
      }

      // 🔥 STEP 1: Capture initial URL BEFORE login redirect
      const hashPath = window.location.hash;   // 🔥 MAIN FIX
      const currentPath = hashPath ? hashPath.replace('#', '') : window.location.pathname;
      this.log('Authenticate.CurrentPathResolved', { hashPath, currentPath, isAuthenticated: this.authService.isAuthenticated() });

      if (!this.authService.isAuthenticated()) {
        if (!sessionStorage.getItem('returnUrl')) {
          if (currentPath && currentPath !== '/ati.loyaltyui' && !currentPath.endsWith('/loggedout')) {
            sessionStorage.setItem('returnUrl', currentPath);
            this.log('Authenticate.ReturnUrlCaptured', currentPath);
          }
        }
      }
      this.log('Authenticate.VerifyAuthentication.Start');
      await this.appInitializer.verifyAuthentication();   
      this.log('Authenticate.VerifyAuthentication.End', {
        isAuthenticated: this.authService.isAuthenticated(),
        userExpired: this.authService.user?.expired,
        userName: this.authService.user?.profile?.name
      });

      await this.initialWork();

      if (this.authService.isAuthenticated()) {
        let returnUrl = sessionStorage.getItem('returnUrl');
        if (returnUrl) {
          sessionStorage.removeItem('returnUrl');
          // 🔥 REMOVE BASE PATH
          if (returnUrl.startsWith('/ati.loyaltyui')) {
            returnUrl = returnUrl.replace('/ati.loyaltyui', '');
          }
          // fallback
          if (!returnUrl || returnUrl === '/' || currentPath.includes('rewardrulelist')) {
            returnUrl = '/rewardrulelist';
          }
          this.log('Authenticate.NavigatePostLogin', returnUrl);
          this.router.navigateByUrl(returnUrl).then(() => {
            this.common.postLoginNavigation$.next(returnUrl ?? ""); // notify component
          });
        }
      }

      if (!this.storage.ls.getItem('isLoggedIn', true)) {
        try {
          this.storage.ls.setItem('isLoggedIn', 'true', true);
        } catch (error) {
          console.log(error);
        }
      }

      if (this.authService.isAuthenticated()) {
        window.localStorage.removeItem(this.forcedLogoutSignalKey);
        this.log('Authenticate.ForcedLogoutSignalCleared');
      }
      this.log('Authenticate.End', {
        isAuthenticated: this.authService.isAuthenticated(),
        returnUrl: sessionStorage.getItem('returnUrl')
      });
      return;
    } catch (error) {
      this.log('Authenticate.Error', error);
      return Promise.reject(error);
    }
  }

  async initialWork() {
    if (this.authService.isAuthenticated()) {
      this.log('InitialWork.Start', {
        userName: this.authService.user?.profile?.name,
        domainName: this.authService.user?.profile['domain_name']
      });
      //Updating systemsetting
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
      this.log('InitialWork.SystemSettingUpdated', { urlname1, requestbody });

      //Fetching userpermission
      let userName: string | undefined
      userName = this.authService.user?.profile.name;
      let urlname: string = `${environment.web_backendeapi_url}UserFunction/UserFunction/${userName}/${this.authService.user?.profile['domain_name']}`
      const responsedata = this.externalservice.GetUserGroupData(urlname);
      const getallResponse: any = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { });
      this.log('InitialWork.UserGroupResponse', getallResponse);
      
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
      this.log('InitialWork.End', {
        loggedInUsername: environment.loggedinusername,
        propertyCode: environment.propertyCode,
        isAutoConfigAllowed: environment.isAutoConfigAllowed
      });
    }
  }

  private isLogoutCallback(): boolean {
    const params = new URLSearchParams(window.location.search);
    return this.isLogoutCallbackExpected() && params.has('state') && !params.has('code');
  }

  private isLoggedOutRoute(): boolean {
    return window.location.pathname.toLowerCase().endsWith('/loggedout');
  }

  private async handleLogoutCallback() {
    this.log('HandleLogoutCallback.Start', {
      href: window.location.href,
      search: window.location.search,
      params: this.getQueryParamsSnapshot()
    });
    try {
      await this.authService.manager?.signoutRedirectCallback();
      this.log('HandleLogoutCallback.SignoutRedirectCallback.Success');
    } catch (error) {
      this.log('HandleLogoutCallback.SignoutRedirectCallback.Error', error);
    }

    await this.notifyWebAppLogout();
    await this.clearLoggedOutState();
    window.history.replaceState({}, document.title, window.location.pathname);
    this.log('HandleLogoutCallback.HistoryReplaced', { pathname: window.location.pathname });
    await this.router.navigateByUrl('/loggedout');
    this.log('HandleLogoutCallback.NavigateLoggedOut');
  }

  private async notifyWebAppLogout() {
    const logoutUrl = environment.web_app_frontchannel_logout_url;
    if (!logoutUrl) {
      this.log('NotifyWebAppLogout.Skipped', 'No web_app_frontchannel_logout_url configured.');
      return;
    }

    this.log('NotifyWebAppLogout.Start', logoutUrl);
    await new Promise<void>((resolve) => {
      const iframe = document.createElement('iframe');
      const cleanup = () => {
        window.clearTimeout(timeoutId);
        iframe.remove();
        this.log('NotifyWebAppLogout.Cleanup');
        resolve();
      };
      const timeoutId = window.setTimeout(cleanup, 1500);

      iframe.style.display = 'none';
      iframe.src = `${logoutUrl}${logoutUrl.includes('?') ? '&' : '?'}ts=${Date.now()}`;
      iframe.onload = () => {
        this.log('NotifyWebAppLogout.IframeLoaded', iframe.src);
        cleanup();
      };
      iframe.onerror = (error) => {
        this.log('NotifyWebAppLogout.IframeError', error);
        cleanup();
      };
      document.body.appendChild(iframe);
      this.log('NotifyWebAppLogout.IframeAppended', iframe.src);
    });
  }

  private async clearLoggedOutState() {
    this.log('ClearLoggedOutState.Start', {
      hasUser: !!this.authService.user,
      isLoggedInFlag: this.storage.ls.getItem('isLoggedIn', true)
    });
    try {
      this.authService.notifyOtherTabs();
      this.log('ClearLoggedOutState.NotifyOtherTabs');
    } catch (error) {
      this.log('ClearLoggedOutState.NotifyOtherTabs.Error', error);
    }
    try {
      await this.authService.manager?.removeUser();
      this.log('ClearLoggedOutState.RemoveUser.Success');
    } catch (error) {
      this.log('ClearLoggedOutState.RemoveUser.Error', error);
    }

    this.removeOidcStorageEntries();
    this.authService.clearSessionTimeout();
    this.authService.setUserDetails(null);
    this.storage.ls.deleteItem('isLoggedIn', true);
    sessionStorage.removeItem('returnUrl');
    sessionStorage.removeItem(this.logoutCallbackExpectedKey);
    this.log('ClearLoggedOutState.End');
  }

  private isLogoutCallbackExpected(): boolean {
    return sessionStorage.getItem(this.logoutCallbackExpectedKey) === 'true';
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

      this.log('ClearLoggedOutState.RemoveOidcStorageEntries', removedKeys);
    } catch (error) {
      this.log('ClearLoggedOutState.RemoveOidcStorageEntries.Error', error);
    }
  }

  private getQueryParamsSnapshot() {
    return {
      state: new URLSearchParams(window.location.search).get('state'),
      code: new URLSearchParams(window.location.search).get('code'),
      error: new URLSearchParams(window.location.search).get('error'),
      error_description: new URLSearchParams(window.location.search).get('error_description'),
      id_token_hint: new URLSearchParams(window.location.search).get('id_token_hint')
    };
  }

  private log(stage: string, payload?: unknown) {
    writeLogoutTrace(this.logoutLogPrefix, stage, payload);
  }

}
