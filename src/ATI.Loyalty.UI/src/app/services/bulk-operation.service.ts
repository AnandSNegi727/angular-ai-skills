import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class BulkOperationService  extends BaseApiService {

  constructor(private httpClient: HttpClient) {
    environment.web_api_url='https://localhost:53828';// 'https://loyalty.dev15v2.dev.local/loyalty.marketingapi';//'https://localhost:53828';
    super("bulkoperation", httpClient);
  }
  BulkOperationProcess(data:object):Observable<any>
  {
    return this.post(data);
  }

  GetBulkOperationDetail(bulkid:string):Observable<any>
  {
    return this.getById(bulkid);
  }

}
