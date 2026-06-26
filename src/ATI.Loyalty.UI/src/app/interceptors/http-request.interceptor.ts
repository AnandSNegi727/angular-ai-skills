import { Injectable } from '@angular/core';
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
    if (request.url.includes('../assets')) {
      let newUrl = request.url.replace('../assets', './assets');
      if (newUrl != undefined) {
        const modifiedReqForNewAssets = request.clone({
          url: newUrl
        });

        return next.handle(modifiedReqForNewAssets).pipe(catchError((error: HttpErrorResponse) => {
          this.errHandlerService.handleError(error);
          return throwError(() => error);
        }));

      }
    }

    const modifiedReq = this.attachAuthHeaders(request);

    return next.handle(modifiedReq).pipe(
      catchError((error: HttpErrorResponse) => {
        this.errHandlerService.handleError(error);
        return throwError(() => error);
      })
    );
  }

  private attachAuthHeaders(request: HttpRequest<any>): HttpRequest<any> {
    this.userToken = this.authService.user?.access_token;

    return request.clone({
      headers: request.headers
        .set('Authorization', `Bearer ${this.userToken ?? ''}`)
        .set('x-user-id', environment.userid.toString())
        .set('username', environment.loggedinusername)
    });
  }
}
