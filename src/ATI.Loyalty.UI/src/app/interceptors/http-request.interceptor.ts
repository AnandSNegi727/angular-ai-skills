import { Injectable, isDevMode } from '@angular/core';
import { environment } from 'src/environments/environment';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse
} from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';

@Injectable()
export class HttpRequestInterceptor implements HttpInterceptor {
  public userToken: string | null = null;
  constructor() {}

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    // if(this.authService.isAuthenticated1())
    // {
    //   this.userToken = this.authService.getAuthorizationHeaderValue();
    //  }
    this.userToken=environment.token;
    const modifiedReq = request.clone({
      headers: request.headers.set('Authorization', `Bearer ${this.userToken}`)
    });
    return next.handle(modifiedReq).pipe(catchError((error: HttpErrorResponse) => {

      debugger;
      if (isDevMode()) {
        let errorMsg = '';
        if (error.error instanceof ErrorEvent) {
          console.log('Client side error');
          errorMsg = `Error: ${error.error.message}`;
        } else {
          console.log('Server side error');
          errorMsg = `Error Code: ${error.status},  Message: ${error.message}`;
        }
        console.log(errorMsg);
      }
      return throwError(error);
    }));
    
  }
}
