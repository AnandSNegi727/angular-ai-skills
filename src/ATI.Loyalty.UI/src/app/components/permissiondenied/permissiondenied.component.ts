import { Component } from '@angular/core';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';
import { Router } from '@angular/router';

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
  constructor(private router: Router) { }
  handleButtonClick(footerEventConfig: IFooterEvent) {
    switch (footerEventConfig?.button?.actionType) {
      case 'cancel':
        window.close();
        break;
      case 'submit':
        void this.router.navigateByUrl('/rewardrulelist');
        break;
    }
  }

}
