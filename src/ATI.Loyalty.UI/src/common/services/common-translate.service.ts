import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class CommonTranslateService {
  constructor() {}
  globalTranslations: any = {};

  commonTranslations = new BehaviorSubject({});

  getCommonTranslations(): any {
    return this.commonTranslations;
  }

  setCommonTranslations(val: any) {
    this.globalTranslations = { ...this.globalTranslations, ...val };
    this.commonTranslations.next(this.globalTranslations);
  }
}