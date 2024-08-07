import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';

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
  //Below method comes into role when logging impalemented
  private handleServerError(error: HttpErrorResponse): void {
    switch (error.status) {
      case 401:
        // Handle unauthorized error
        break;
      case 403:
        // Handle forbidden error
        break;
      case 404:
        // Handle not found error
        break;
      case 500:
        // Handle internal server error
        break;
      // Add more cases as needed
      default:
        // Handle other errors
        break;
    }
  }
}
