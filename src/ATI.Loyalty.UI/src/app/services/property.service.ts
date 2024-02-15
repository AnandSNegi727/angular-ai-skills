import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root'
})
export class PropertyService extends BaseApiService {
    constructor(private httpClient: HttpClient) {
      super("","loyalty.propertyinfoapi",httpClient);
  }

  GetAllProperty(): Observable<any> {
    return this.getAll("/propertyinfo");
  }
  GetAllOutlet(): Observable<any> {
    return this.getAll("/outlet");
  }

  GetAllData(apiurl:string):Observable<any>{
    return this.getAll(apiurl);
  }
}
