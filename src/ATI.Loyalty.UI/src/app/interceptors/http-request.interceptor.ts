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
import { ErrorhandlerService } from '../services/errorhandler.service';
import { AuthService } from '@aristocrat/components/auth';

@Injectable()
export class HttpRequestInterceptor implements HttpInterceptor {
  public userToken: string | null |undefined = null;
  constructor(private errHandlerService: ErrorhandlerService,private authService: AuthService) {}

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    this.userToken=this.authService.user?.access_token;
    const modifiedReq = request.clone({
      headers: request.headers.set('Authorization', `Bearer ${this.userToken}`).set('x-user-id', environment.userid.toString())
    });


    if (request.url.includes('../assets')) {
      let newUrl = request.url.replace('../assets', './assets');
      if (newUrl != undefined) {
        const modifiedReqForNewAssets = request.clone({
          url: newUrl
        });

        return next.handle(modifiedReqForNewAssets).pipe(catchError((error: HttpErrorResponse) => {
          this.handleError(error);
          return throwError(() => error);
        }));

      }
    }

    return next.handle(modifiedReq).pipe(catchError((error: HttpErrorResponse) => {
      this.handleError(error);
      return throwError(() => error);
    }));
  }

  private handleError(error: HttpErrorResponse) {
    if (error.status === 401) {
      this.authService.signout(); // moved from AuthInterceptor
    }
    this.errHandlerService.handleError(error);
  }
}
