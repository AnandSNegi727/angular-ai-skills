import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  AppInitializerService,
  AuthService,
} from '@aristocrat/components/auth';
import { ATStorageService } from '@aristocrat/components/services/storage';
import { environment } from '../../environments/environment';
import { lastValueFrom } from 'rxjs';
import { ExternalService } from './external.service';

@Injectable({
  providedIn: 'root',
})
export class InitializerService {
  constructor(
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
      let idsurl:string;
      let eapiurl:any;
      
      try {        
        appConfig= await lastValueFrom(this.http.get('./assets/app-config.json').pipe(data => data));
        idsurl='https://'+appConfig.OIDC.authority+'/identityserver';
        console.log(appConfig)
        eapiurl=appConfig.EAPI_DNS;
        
      } catch (error) {
        appConfig=await lastValueFrom(this.http.get('./assets/temptokenfile.json').pipe(data => data));
        idsurl=appConfig.singlednsname+'/identityserver';
        eapiurl=appConfig.singlednsname;
      }      
      environment.OIDC_CLIENT_SETTINGS.authority =  idsurl;
      environment.web_api_url =eapiurl;
      //Updating IDS url which will come from Pipeline
      this.authService.updateSettings(environment.OIDC_CLIENT_SETTINGS)
      let d1 = this.authService.isAuthenticated();        

      await this.appInitializer.verifyAuthentication();
      //   await firstValueFrom(this.appService.fetchConfiguration());
      if (!this.storage.ls.getItem('isLoggedIn', true)) {
        try {
          //  await firstValueFrom(this.appService.logActivity(0));
          this.storage.ls.setItem('isLoggedIn', 'true', true);
        } catch (error) {
          console.log(error);
        }
      }
      return;
    } catch (error) {
      //this.appService.clearCorelationId();
      return Promise.reject(error);
    }
  }
}
