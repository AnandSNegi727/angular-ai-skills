import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthService } from '@aristocrat/components/auth';
import { environment } from 'src/environments/environment';
@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'ATI.Loyalty.UI';
  apiUrl: string = 'Comp'
  constructor(private authService: AuthService, private route: ActivatedRoute) {
    if (authService.isAuthenticated()) {
      this.route.queryParams.subscribe(params => {           
        environment.propertyCode = params['propertycode'] == undefined ? 'MC' : params['propertycode'];                        
      });    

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
