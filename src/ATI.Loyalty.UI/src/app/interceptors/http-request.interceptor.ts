import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse
} from '@angular/common/http';
import { Observable, catchError, from, lastValueFrom, throwError } from 'rxjs';
import { ErrorhandlerService } from '../services/errorhandler.service';
import { AuthService } from '@aristocrat/components/auth';

@Injectable()
export class HttpRequestInterceptor implements HttpInterceptor {
  private static readonly renewAttemptHeader = 'x-auth-renew-attempt';
  private readonly logoutLogPrefix = '[LogoutSync][LoyaltyUI][HttpInterceptor]';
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
        if (this.shouldAttemptSilentRenew(error, modifiedReq)) {
          this.log('Intercept.401Detected', {
            url: modifiedReq.url,
            status: error.status,
            statusText: error.statusText
          });
          return from(this.renewAndRetry(modifiedReq, next, error));
        }

        this.log('Intercept.ErrorPassThrough', {
          url: modifiedReq.url,
          status: error.status,
          statusText: error.statusText
        });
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

  private shouldAttemptSilentRenew(error: HttpErrorResponse, request: HttpRequest<any>): boolean {
    return error.status === 401 &&
      !request.headers.has(HttpRequestInterceptor.renewAttemptHeader) &&
      !!this.authService.manager?.signinSilent;
  }

  private async renewAndRetry(
    request: HttpRequest<any>,
    next: HttpHandler,
    originalError: HttpErrorResponse
  ): Promise<HttpEvent<any>> {
    try {
      this.log('RenewAndRetry.Start', {
        url: request.url,
        state: 'calling signinSilent'
      });
      const renewedUser = await this.authService.manager.signinSilent();
      this.authService.setUserDetails(renewedUser ?? null);
      this.log('RenewAndRetry.SigninSilent.Success', {
        userName: renewedUser?.profile?.name,
        expired: renewedUser?.expired
      });

      const retriedRequest = this.attachAuthHeaders(
        request.clone({
          headers: request.headers.set(HttpRequestInterceptor.renewAttemptHeader, '1')
        })
      );

      this.log('RenewAndRetry.RequestRetry', {
        url: retriedRequest.url,
        renewedTokenPresent: !!this.authService.user?.access_token
      });
      return await lastValueFrom(next.handle(retriedRequest));
    } catch (error) {
      this.log('RenewAndRetry.Error', error);
      this.errHandlerService.handleError(originalError);
      throw originalError;
    }
  }

  private log(stage: string, payload?: unknown) {
    if (payload !== undefined) {
      console.log(`${this.logoutLogPrefix}[${stage}]`, payload);
      return;
    }

    console.log(`${this.logoutLogPrefix}[${stage}]`);
  }
}
