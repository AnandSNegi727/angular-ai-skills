import { Component } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';

@Component({
  selector: 'app-permission-dialog',
  templateUrl: './permission-dialog.component.html',
  styleUrls: ['./permission-dialog.component.css']
})
export class PermissionDialogComponent {
  constructor(private authService: AuthService) {
      const hashPath = window.location.hash;   
      const currentPath = hashPath ? hashPath.replace('#', '') : window.location.pathname;

     if (!sessionStorage.getItem('returnUrl')) {
          if (currentPath && currentPath !== '/ati.loyaltyui') {
            sessionStorage.setItem('returnUrl', currentPath);
          }
        }
  }
  logout() {
    this.authService.signout()
  }

}
