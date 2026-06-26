import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { closeCurrentTab } from '../utils/logout-tab.util';

@Injectable({
  providedIn: 'root'
})
export class ErrorhandlerService {
  constructor() { }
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

  private handleUnauthorized(): void {
    try {
      document.body.classList.remove('no-action');
      closeCurrentTab(250);

    } catch (error) {
      console.error('Tab close error:', error);
    }
  }
}
