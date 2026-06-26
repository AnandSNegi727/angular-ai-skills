import { Component } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-permission-dialog',
  templateUrl: './permission-dialog.component.html',
  styleUrls: ['./permission-dialog.component.css']
})
export class PermissionDialogComponent {
  constructor(
    private dialogRef: MatDialogRef<PermissionDialogComponent>
  ) {
    const hashPath = window.location.hash;   
      const currentPath = hashPath ? hashPath.replace('#', '') : window.location.pathname;

     if (!sessionStorage.getItem('returnUrl')) {
          if (currentPath && currentPath !== '/ati.loyaltyui') {
            sessionStorage.setItem('returnUrl', currentPath);
          }
        }
  }

  close() {
    this.dialogRef.close();
    window.setTimeout(() => {
      window.close();
    }, 250);
  }

}
