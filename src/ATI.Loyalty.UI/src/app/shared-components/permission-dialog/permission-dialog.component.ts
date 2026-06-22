import { Component } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { Router } from '@angular/router';

@Component({
  selector: 'app-permission-dialog',
  templateUrl: './permission-dialog.component.html',
  styleUrls: ['./permission-dialog.component.css']
})
export class PermissionDialogComponent {
  constructor(
    private dialogRef: MatDialogRef<PermissionDialogComponent>,
    private router: Router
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
    void this.router.navigateByUrl('/rewardrulelist');
  }

}
