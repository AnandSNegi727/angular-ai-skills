import { HttpBackend, HttpClient } from '@angular/common/http';
import { Injectable, NgZone } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { EMPTY, fromEvent, merge, Subscription, timer } from 'rxjs';
import { catchError, filter, switchMap, throttleTime } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { buildWebAppUrl, getWebAppOrigin } from '../utils/webapp-url.util';

@Injectable({
  providedIn: 'root'
})
export class WebappHeartbeatService {
  private readonly rawHttp: HttpClient;
  private readonly activityEvents = ['click', 'keydown', 'mousedown', 'mouseup', 'mousemove', 'touchstart', 'scroll'];
  private readonly heartbeatMessageType = 'LOYALTY_UI_HEARTBEAT';
  private readonly heartbeatAckMessageType = 'WEBAPP_HEARTBEAT_RECEIVED';
  private readonly logPrefix = '[HeartbeatSync][LoyaltyUI][Exception]';

  private activityDetected = false;
  private heartbeatSubscription?: Subscription;
  private activitySubscription?: Subscription;
  private missingBrowserRelationshipLogged = false;
  private messageListenerRegistered = false;

  constructor(
    httpBackend: HttpBackend,
    private authService: AuthService,
    private ngZone: NgZone
  ) {
    this.rawHttp = new HttpClient(httpBackend);
  }

  start(): void {
    if (this.heartbeatSubscription) {
      return;
    }

    if (!this.authService.isAuthenticated()) {
      return;
    }

    const heartbeatUrl = this.getHeartbeatUrl();
    const webAppOrigin = this.getWebAppOrigin();

    if (!webAppOrigin && !heartbeatUrl) {
      return;
    }

    const intervalMs = this.getIntervalMs();

    this.ngZone.runOutsideAngular(() => {
      this.registerWebAppAckListener();

      // Browser activity is coalesced and then sent to WebApp on the configured interval
      // so the parent session can slide without flooding the server with requests.
      this.activitySubscription = merge(
        ...this.activityEvents.map((eventName) => fromEvent(document, eventName))
      ).pipe(
        throttleTime(1000)
      ).subscribe((event) => {
        this.activityDetected = true;
      });

      this.heartbeatSubscription = timer(intervalMs, intervalMs).pipe(
        filter(() => this.consumeActivityFlag()),
        switchMap(() => {
          this.notifyWebAppBrowserContexts();

          if (!heartbeatUrl) {
            return EMPTY;
          }

          return this.rawHttp.post(heartbeatUrl, {}, { withCredentials: true }).pipe(
            catchError((error) => {
              this.logException('HeartbeatHttpFailed', error);
              return EMPTY;
            })
          );
        })
      ).subscribe();
    });
  }

  stop(): void {
    this.heartbeatSubscription?.unsubscribe();
    this.activitySubscription?.unsubscribe();

    this.heartbeatSubscription = undefined;
    this.activitySubscription = undefined;
    this.activityDetected = false;
    this.missingBrowserRelationshipLogged = false;
  }

  private consumeActivityFlag(): boolean {
    const shouldSendHeartbeat = this.activityDetected;
    this.activityDetected = false;

    return shouldSendHeartbeat;
  }

  private getIntervalMs(): number {
    const intervalSeconds = Number(environment.heartbeat_interval_seconds);
    const safeIntervalSeconds = Number.isFinite(intervalSeconds) && intervalSeconds > 0 ? intervalSeconds : 60;

    return safeIntervalSeconds * 1000;
  }

  private getHeartbeatUrl(): string {
    return buildWebAppUrl(
      environment.urls?.webAppHeartbeatPath ||
      environment.web_app_heartbeat_path
    );
  }

  private notifyWebAppBrowserContexts(): void {
    const webAppOrigin = this.getWebAppOrigin();

    if (!webAppOrigin) {
      return;
    }

    const message = {
      type: this.heartbeatMessageType,
      source: 'LoyaltyUI',
      timestampUtc: new Date().toISOString()
    };

    let messageSent = false;

    if (window.parent && window.parent !== window) {
      try {
        window.parent.postMessage(message, webAppOrigin);
        messageSent = true;
      } catch (error) {
        this.logException('ParentPostMessageFailed', error);
      }
    }

    if (window.opener && !window.opener.closed) {
      try {
        window.opener.postMessage(message, webAppOrigin);
        messageSent = true;
      } catch (error) {
        this.logException('OpenerPostMessageFailed', error);
      }
    }

    if (!messageSent && !this.missingBrowserRelationshipLogged) {
      this.missingBrowserRelationshipLogged = true;
    }
  }

  private getWebAppOrigin(): string {
    return getWebAppOrigin();
  }

  private registerWebAppAckListener(): void {
    if (this.messageListenerRegistered) {
      return;
    }

    this.messageListenerRegistered = true;

    window.addEventListener('message', (event: MessageEvent) => {
      if (!event.data || event.data.type !== this.heartbeatAckMessageType) {
        return;
      }
    });
  }

  private logException(context: string, error: unknown): void {
    console.error(`${this.logPrefix}[${context}]`, error);
  }
}
