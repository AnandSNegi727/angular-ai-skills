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

@Injectable({
  providedIn: 'root',
})
export class InitializerService {
  private readonly returnUrlSessionKey = 'returnUrl';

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
      const hostname = window.location.origin;

      let appConfig: any
      let idsurl: string;
      let eapiurl: any;

      try {
        //Fetching data from app config when deployed on cluster        
        appConfig = await lastValueFrom(this.http.get('./assets/app-config.json').pipe(data => data));        
        idsurl = 'https://' + appConfig.OIDC.authority + '/identityserver';
        eapiurl = 'https://'+ appConfig.EAPI_DNS;

      } catch (error) {
        appConfig = await lastValueFrom(this.http.get('./assets/temptokenfile.json').pipe(data => data));
        idsurl = appConfig.singlednsname + '/identityserver';
        eapiurl = appConfig.singlednsname;
      }
      environment.OIDC_CLIENT_SETTINGS.authority = idsurl;
      environment.web_api_url = eapiurl;

      //Updating IDS url which will come from Pipeline
      this.authService.updateSettings(environment.OIDC_CLIENT_SETTINGS)

      if (!this.authService.isAuthenticated()) {
        this.storeReturnUrl();
      }

      await this.appInitializer.verifyAuthentication();   

      await this.initialWork();

      if (this.authService.isAuthenticated()) {
        const returnUrl = this.getStoredReturnUrl();
        if (returnUrl) {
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
      return;
    } catch (error) {
      return Promise.reject(error);
    }
  }

  private storeReturnUrl(): void {
    if (sessionStorage.getItem(this.returnUrlSessionKey)) {
      return;
    }

    const returnUrl = this.getCurrentAppUrl();
    if (returnUrl && returnUrl !== '/') {
      sessionStorage.setItem(this.returnUrlSessionKey, returnUrl);
    }
  }

  private getStoredReturnUrl(): string | null {
    const savedReturnUrl = sessionStorage.getItem(this.returnUrlSessionKey);
    if (!savedReturnUrl) {
      return null;
    }

    sessionStorage.removeItem(this.returnUrlSessionKey);

    return this.normalizeAppUrl(savedReturnUrl) ?? '/rewardrulelist';
  }

  private getCurrentAppUrl(): string | null {
    const hashPath = window.location.hash?.replace(/^#/, '');
    if (hashPath?.startsWith('/')) {
      return this.normalizeAppUrl(hashPath);
    }

    return this.normalizeAppUrl(`${window.location.pathname}${window.location.search}`);
  }

  private normalizeAppUrl(url: string | null): string | null {
    if (!url?.startsWith('/')) {
      return null;
    }

    const basePath = '/ati.loyaltyui';
    let normalizedUrl = url;

    if (normalizedUrl.toLowerCase().startsWith(basePath)) {
      normalizedUrl = normalizedUrl.substring(basePath.length) || '/';
    }

    return normalizedUrl.startsWith('/') ? normalizedUrl : `/${normalizedUrl}`;
  }

  async initialWork() {
    if (this.authService.isAuthenticated()) {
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

      //Fetching userpermission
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

}
