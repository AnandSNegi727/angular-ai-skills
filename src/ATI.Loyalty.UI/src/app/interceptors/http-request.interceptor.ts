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

@Injectable()
export class HttpRequestInterceptor implements HttpInterceptor {
  public userToken: string | null = null;
  constructor(private errHandlerService: ErrorhandlerService) {}

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    this.userToken=environment.token;
    const modifiedReq = request.clone({
      headers: request.headers.set('Authorization', `Bearer ${this.userToken}`).set('x-user-id', '1')
    });
    return next.handle(modifiedReq).pipe(catchError((error: HttpErrorResponse) => {
      this.errHandlerService.handleError(error);
      return throwError(() => error);
    }));
  }
}
