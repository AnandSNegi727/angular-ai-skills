import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthService } from '@aristocrat/components/auth';
import { environment } from 'src/environments/environment';
import { ExternalService } from './services/external.service';
import { lastValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { Configuiconstant } from './shared/constants/Configuiconstant';
@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'ATI.Loyalty.UI';
  apiUrl: string = 'Comp'
  constructor(private authService: AuthService, private route: ActivatedRoute, private externalservice: ExternalService) {
    if (authService.isAuthenticated()) {
      this.route.queryParams.subscribe(params => {
        console.log(params['propertycode'])
        environment.propertyCode = params['propertycode'] == undefined ? 'PS' : params['propertycode'];
      });
      this.initialWork();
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
      let urlname: string = `${environment.web_backendeapi_url}UserFunction/UserFunction/${userName}/${this.authService.user?.profile.email?.split('@')[1]}`
      const responsedata = this.externalservice.GetUserGroupData(urlname);
      const getallResponse: any = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { });

      if (getallResponse != undefined) {
        let permission = getallResponse.Result.UserFunctions.find((x: any) => x.FunctionName === Configuiconstant.VIEWAUTOCONFIGURATION)
        if (permission != undefined) {
          environment.userid = getallResponse.Result.UserId;
          environment.isAutoConfigAllowed = true;
        }
      }
    }
  }

  ngOnInIt() {
    this.authService.logoutFromOtherApp.subscribe(() => {
      this.handleLogout(true);
      this.authService.verifyAuthentication();
    });
  }

  handleLogout(otherTab = false) {
    if (!otherTab) {
      this.authService.notifyOtherTabs();
      this.authService.signout();
    }
  }

}
