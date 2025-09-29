import { HttpClient } from '@angular/common/http';
import { TranslateLoader } from '@ngx-translate/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { take } from 'rxjs/operators';
import { CommonTranslateService } from './services/common-translate.service';

export class AtiTranslationLoader implements TranslateLoader {
  private sub = new BehaviorSubject({});
  baseUrl = '';

  constructor(
    private http: HttpClient,
    public prefix: string = '/assets/i18n',
    public suffix: string = '/global/',
    public commonTranslate: CommonTranslateService
  ) {}

  public getTranslation(lang: string): Observable<Object> {
    return this._getTranslation(lang);
  }

  private _getTranslation(lang: string): Observable<Object> {
    lang = lang.replace(/"|'/g, '');
    const url = `${this.baseUrl}${this.prefix}${this.suffix}${lang}.json`;

    return this.loadFromUrl(url, this.suffix);
  }

  private loadFromUrl(url: string, suffix: string): Observable<Object> {
    return new Observable(observer => {
      if (url) {
        this.http
          .get(url)
          .pipe(take(1))
          .subscribe(
            (response: any) => {
              if (suffix === '/global/') {
                this.commonTranslate.setCommonTranslations(response);
              }

              const globalTranslations = this.commonTranslate && this.commonTranslate.globalTranslations
                ? { ...this.commonTranslate.globalTranslations }
                : {};

              const currentTranslations = !!response ? response : {};
              const newTranslations = {
                ...globalTranslations,
                ...currentTranslations,
              };
              observer.next(newTranslations);
            },
            err => {}
          );
      }
    });
  }
}