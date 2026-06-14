import { HttpBackend, HttpClient } from '@angular/common/http';
import { Injectable, NgZone } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { EMPTY, fromEvent, merge, Subscription, timer } from 'rxjs';
import { catchError, filter, switchMap, throttleTime } from 'rxjs/operators';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class WebappHeartbeatService {
  private readonly rawHttp: HttpClient;
  private readonly activityEvents = ['click', 'keydown', 'mousedown', 'mouseup', 'mousemove', 'touchstart', 'scroll'];

  private activityDetected = false;
  private heartbeatSubscription?: Subscription;
  private activitySubscription?: Subscription;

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
    if (!heartbeatUrl) {
      return;
    }

    const intervalMs = this.getIntervalMs();

    this.ngZone.runOutsideAngular(() => {
      this.activitySubscription = merge(
        ...this.activityEvents.map((eventName) => fromEvent(document, eventName))
      ).pipe(
        throttleTime(1000)
      ).subscribe(() => {
        this.activityDetected = true;
      });

      this.heartbeatSubscription = timer(intervalMs, intervalMs).pipe(
        filter(() => this.consumeActivityFlag()),
        switchMap(() => this.rawHttp.post(heartbeatUrl, {}, { withCredentials: true }).pipe(
          catchError(() => EMPTY)
        ))
      ).subscribe();
    });
  }

  stop(): void {
    this.heartbeatSubscription?.unsubscribe();
    this.activitySubscription?.unsubscribe();

    this.heartbeatSubscription = undefined;
    this.activitySubscription = undefined;
    this.activityDetected = false;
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
    const webAppUrl = (environment.urls?.webAppBaseUrl || environment.web_app_url || '').replace(/\/+$/, '');
    const heartbeatPath = environment.urls?.webAppHeartbeatPath || environment.web_app_heartbeat_path || '';

    if (!webAppUrl || !heartbeatPath) {
      return '';
    }

    if (/^https?:\/\//i.test(heartbeatPath)) {
      return heartbeatPath;
    }

    return `${webAppUrl}/${heartbeatPath.replace(/^\/+/, '')}`;
  }
}
