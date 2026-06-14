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
  private readonly logPrefix = '[HeartbeatSync][LoyaltyUI][HeartbeatService]';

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

      this.activitySubscription = merge(
        ...this.activityEvents.map((eventName) => fromEvent(document, eventName))
      ).pipe(
        throttleTime(1000)
      ).subscribe((event) => {
        const eventType = (event as Event)?.type || 'unknown';
        this.activityDetected = true;
        this.log('ActivityDetected', {
          eventType,
          href: window.location.href,
          timestampUtc: new Date().toISOString()
        });
      });

      this.heartbeatSubscription = timer(intervalMs, intervalMs).pipe(
        filter(() => this.consumeActivityFlag()),
        switchMap(() => {
          this.log('ActivityDetected', {
            eventType: 'batched',
            heartbeatUrl,
            webAppOrigin,
            intervalMs,
            timestampUtc: new Date().toISOString()
          });

          this.log('Heartbeat.SendAttempt', {
            heartbeatUrl,
            webAppOrigin,
            intervalMs,
            timestampUtc: new Date().toISOString()
          });

          this.notifyWebAppBrowserContexts();

          if (!heartbeatUrl) {
            this.log('Heartbeat.HttpSkipped', {
              reason: 'missing-heartbeat-url'
            });
            return EMPTY;
          }

          return this.rawHttp.post(heartbeatUrl, {}, { withCredentials: true }).pipe(
            catchError((error) => {
              this.log('Heartbeat.HttpError', {
                heartbeatUrl,
                error
              });
              return EMPTY;
            })
          );
        })
      ).subscribe((response) => {
        if (response !== undefined) {
          this.log('Heartbeat.HttpSuccess', {
            heartbeatUrl,
            response
          });
        }
      });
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

    if (!shouldSendHeartbeat) {
      this.log('Heartbeat.SendSkipped', {
        reason: 'no-activity-since-last-interval',
        timestampUtc: new Date().toISOString()
      });
    }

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
        this.log('Heartbeat.PostMessageSent', {
          target: 'parent',
          webAppOrigin,
          message
        });
      } catch {
        // Ignore. HTTP heartbeat still acts as fallback.
      }
    }

    if (window.opener && !window.opener.closed) {
      try {
        window.opener.postMessage(message, webAppOrigin);
        messageSent = true;
        this.log('Heartbeat.PostMessageSent', {
          target: 'opener',
          webAppOrigin,
          message
        });
      } catch {
        // Ignore. HTTP heartbeat still acts as fallback.
      }
    }

    if (!messageSent && !this.missingBrowserRelationshipLogged) {
      this.missingBrowserRelationshipLogged = true;
      this.log('Heartbeat.PostMessageSkipped', 'No WebApp parent/opener context available for postMessage heartbeat.');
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

      this.log('Heartbeat.PostMessageAckReceived', {
        origin: event.origin,
        data: event.data
      });
    });
  }

  private log(stage: string, payload?: unknown): void {
    if (payload === undefined) {
      console.log(`${this.logPrefix}[${stage}]`);
      return;
    }

    console.log(`${this.logPrefix}[${stage}]`, payload);
  }
}
