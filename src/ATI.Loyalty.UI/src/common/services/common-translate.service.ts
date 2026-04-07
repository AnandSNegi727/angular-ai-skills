import { Injectable } from '@angular/core';
import { BehaviorSubject, ReplaySubject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class CommonTranslateService {
  constructor() {}
  globalTranslations: any = {};
  postLoginNavigation$ = new ReplaySubject<string>();

  commonTranslations = new BehaviorSubject({});

  getCommonTranslations(): any {
    return this.commonTranslations;
  }

  setCommonTranslations(val: any) {
    this.globalTranslations = { ...this.globalTranslations, ...val };
    this.commonTranslations.next(this.globalTranslations);
  }
}
