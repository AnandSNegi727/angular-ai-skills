import { Component } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';

@Component({
  selector: 'app-logged-out',
  templateUrl: './logged-out.component.html',
  styleUrls: ['./logged-out.component.css']
})
export class LoggedOutComponent {
  constructor(private authService: AuthService) {}

  signIn(): void {
    this.authService.login();
  }
}
