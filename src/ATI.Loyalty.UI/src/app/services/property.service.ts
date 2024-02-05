import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root'
})
export class PropertyService extends BaseApiService {
    constructor(private httpClient: HttpClient) {
      super("propertyinfo","loyalty.propertyinfoapi",httpClient);
  }

  GetAllProperty(): Observable<any> {
    return this.getAll();
  }
}
