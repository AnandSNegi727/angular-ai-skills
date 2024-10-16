import { Component } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'ATI.Loyalty.UI';
  apiUrl:string='Comp'
  constructor(private authService: AuthService)
  {
  
  }
  ngOnInIt()
  {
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
