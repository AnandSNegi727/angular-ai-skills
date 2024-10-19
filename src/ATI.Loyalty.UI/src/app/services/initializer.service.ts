import { HttpClient } from '@angular/common/http';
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

  loadAppConfig() {
    //return this.http.get('./assets/temptokenfile.json').pipe(data => data);

    try {
      return this.http.get('./assets/config/app-config.json').pipe(data => data);
    } catch (error) {
      return this.http.get('./assets/temptokenfile.json').pipe(data => data);
    }
    

  }

  async authenticate() {
    try {
      this.storage.prefix = environment.appPrefix;
      const hostname = window.location.origin;

      let appConfig: any 
      
      try {
        appConfig= await lastValueFrom(this.http.get('./assets/config/app-config.json').pipe(data => data));
      } catch (error) {
        appConfig=await lastValueFrom(this.http.get('./assets/temptokenfile.json').pipe(data => data));
      }
      

      
      console.log(hostname);
      console.log(appConfig)

      environment.OIDC_CLIENT_SETTINGS.authority = appConfig.singlednsname+'/identityserver';
      environment.web_api_url = appConfig.singlednsname;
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
