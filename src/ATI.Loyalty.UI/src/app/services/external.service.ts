import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root'
})
export class ExternalService extends BaseApiService {
  constructor(private httpClient: HttpClient) {
    super("", "loyalty.propertyinfoapi", httpClient);
  }
  GetAllData(apiurl: string): Observable<any> {
    return this.getAll(apiurl);
  }

  UpdateSystemSetting(data: any): Observable<any> {
    return this.post(data);
  }
  GetUserGroupData(apiurl: string): Observable<any> {
    return this.getAll(apiurl);
  }

}
