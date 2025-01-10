import { Component } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';

@Component({
  selector: 'app-permission-dialog',
  templateUrl: './permission-dialog.component.html',
  styleUrls: ['./permission-dialog.component.css']
})
export class PermissionDialogComponent {
  constructor(private authService: AuthService) {
  }
  logout() {
    this.authService.signout()
  }

}
