import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class BulkOperationService extends BaseApiService {

  constructor(private httpClient: HttpClient) {
    super("bulkoperation","", httpClient);
  }
  BulkOperationProcess(data: object): Observable<any> {
    environment.web_api_url='https://localhost:53828'
    return this.post(data);
  }

  GetBulkOperationDetail(bulkid: string): Observable<any> {
    environment.web_api_url='https://localhost:53828'
    return this.getById(bulkid);
  }

}
