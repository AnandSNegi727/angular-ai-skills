import { Component } from '@angular/core';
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
    ],
  };
  constructor() { }

  handleButtonClick(footerEventConfig: IFooterEvent) {
    switch (footerEventConfig?.button?.actionType) {
      case 'cancel':
        window.close();
        break;
    }
  }

}
