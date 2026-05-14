import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { ATStorageService } from '@aristocrat/components/services/storage';

@Injectable({
  providedIn: 'root'
})
export class ErrorhandlerService {
  constructor(private authService: AuthService,private storage: ATStorageService) { }
  public handleError(error: HttpErrorResponse): void {
    let errorMsg = '';
    if (error.error instanceof ErrorEvent) {
      // Client-side or network error
      console.error('An error occurred:', error.error.message);
    } else {
      // Backend returned an unsuccessful response code
      //console.error(`Backend returned code ${error.status}, body was: `, error.error);
      errorMsg = `Error Code: ${error.status},  Message: ${error.message}`;
      console.error(errorMsg);
      this.handleServerError(error);
    }
  }
  //Below method comes into role when logging impalemented
  private handleServerError(error: HttpErrorResponse): void {
    switch (error.status) {
      case 401:
        console.error('Authentication failed '+error.message);
        this.handleUnauthorized();
        break;
      case 403:
        console.error('Forbidden error '+error.message);
        break;
      case 404:
        console.error('Not Found '+error.message);
        break;
      case 500:
        console.error('Internal server error '+error.message);
        break;
      default:
        console.error('Exception occured '+error.message);
        break;
    }
  }

  private async handleUnauthorized(): Promise<void> {
    try {
      const user = await this.authService.manager.getUser();
      const idToken = user?.id_token;

      await this.authService.manager.clearStaleState();
      await new Promise(resolve => setTimeout(resolve, 500));
      this.storage.ls.deleteItem('logout-initiated-from', false);
      document.body.classList.remove('no-action');

      await this.authService.manager.signoutRedirect({
        id_token_hint: idToken
      });

    } catch (error) {
      console.error('Signout error:', error);
      await this.authService.manager.removeUser();
      await this.authService.manager.clearStaleState();
    }
  }
}
