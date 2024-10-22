import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  AppInitializerService,
  AuthService,
} from '@aristocrat/components/auth';
import { ATStorageService } from '@aristocrat/components/services/storage';
import { environment } from '../../environments/environment';
import { lastValueFrom } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class InitializerService {
  constructor(
    private appInitializer: AppInitializerService,
    private storage: ATStorageService,
    private authService: AuthService,
    private http: HttpClient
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
        console.log(appConfig)
        idsurl = 'https://' + appConfig.OIDC.authority + '/identityserver';
        eapiurl = appConfig.EAPI_DNS;

      } catch (error) {
        appConfig = await lastValueFrom(this.http.get('./assets/temptokenfile.json').pipe(data => data));
        idsurl = appConfig.singlednsname + '/identityserver';
        eapiurl = appConfig.singlednsname;
      }
      environment.OIDC_CLIENT_SETTINGS.authority = idsurl;
      environment.web_api_url = eapiurl;

      //Updating IDS url which will come from Pipeline
      this.authService.updateSettings(environment.OIDC_CLIENT_SETTINGS)

      await this.appInitializer.verifyAuthentication();     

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

}
