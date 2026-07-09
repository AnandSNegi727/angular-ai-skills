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
import { LoaderService } from '../services/loader.service';
import { finalize } from 'rxjs';

@Injectable()
export class HttpRequestInterceptor implements HttpInterceptor {
  public userToken: string | null |undefined = null;
  constructor(private errHandlerService: ErrorhandlerService, private authService: AuthService, private loaderService: LoaderService) {}

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    if (request.url.includes('../assets')) {
      let newUrl = request.url.replace('../assets', './assets');
      if (newUrl != undefined) {
        const modifiedReqForNewAssets = request.clone({
          url: newUrl
        });

        return this.handleRequest(modifiedReqForNewAssets, next);

      }
    }

    const modifiedReq = this.attachAuthHeaders(request);

    return this.handleRequest(modifiedReq, next);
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

  private handleRequest(request: HttpRequest<any>, next: HttpHandler) {

    const shouldShowLoader = ['GET', 'POST', 'PUT', 'PATCH'].includes(request.method);

    if (shouldShowLoader) {
      this.loaderService.show();
    }

    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => {
        this.errHandlerService.handleError(error);
        return throwError(() => error);
      }),
      finalize(() => {
        if (shouldShowLoader) {
          this.loaderService.hide();
        }
      })
    );
  }
}
