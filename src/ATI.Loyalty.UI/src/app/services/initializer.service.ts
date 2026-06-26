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
import { RewardruleService } from './rewardrule.service';

@Injectable({
  providedIn: 'root',
})
export class InitializerService {
  properties: any[] = [];
  masterPropertyData: any[] = [];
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

      // 🔥 STEP 1: Capture initial URL BEFORE login redirect
      const hashPath = window.location.hash;   // 🔥 MAIN FIX
      const currentPath = hashPath ? hashPath.replace('#', '') : window.location.pathname;

      if (this.authService.user && this.authService.user.expired) {
        if (!sessionStorage.getItem('returnUrl')) {
          if (currentPath && currentPath !== '/ati.loyaltyui') {
            sessionStorage.setItem('returnUrl', currentPath);
          }
        }
      }
      await this.appInitializer.verifyAuthentication();   

      await this.initialWork();
      if (this.authService.isAuthenticated()) {
        await this.loadProperties();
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
      console.error('Property API failed', error);
    }
  }
}
