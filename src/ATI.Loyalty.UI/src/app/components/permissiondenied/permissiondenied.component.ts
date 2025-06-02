import { Component, OnInit } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';

@Component({
  selector: 'app-permissiondenied',
  templateUrl: './permissiondenied.component.html',
  styleUrls: ['./permissiondenied.component.css']
})
export class PermissiondeniedComponent {
  footerConfig: IFooter = {
    buttons: [
      {
        label: 'Close',
        ariaLabel: 'Cancel Form',
        disabled: false,
        color: 'secondary',
        show: true,
        actionType: 'cancel',
        form: 'myForm',
        id: 'cancel',
        type: 'secondary',
        size: 'medium'
      },
      {
        label: 'Return to Home',
        ariaLabel: 'Submit Form',
        disabled: false,
        color: 'primary',
        show: true,
        actionType: 'submit',
        form: 'myForm',
        id: 'submit',
        type: 'primary',
        size: 'medium'
      },
    ],
  };
  constructor(public authService: AuthService) { }
  handleButtonClick(footerEventConfig: IFooterEvent) {  
    this.authService.signout()
  }

}
