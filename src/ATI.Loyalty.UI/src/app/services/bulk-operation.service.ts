import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class BulkOperationService extends BaseApiService {

  constructor(private httpClient: HttpClient) {
    super("bulkoperation","loyalty.marketingapi", httpClient);
  }
  BulkOperationProcess(data: object): Observable<any> {
    return this.post(data);
  }

  GetBulkOperationDetail(bulkid: string): Observable<any> {
    return this.getById(bulkid);
  }

}
