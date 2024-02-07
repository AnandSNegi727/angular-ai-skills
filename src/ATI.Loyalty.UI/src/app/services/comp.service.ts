import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CompService extends BaseApiService{

  constructor(private httpClient: HttpClient) {
    super('Comp','loyalty.backendapi', httpClient);
  }

  getCompItems():Observable<any>{
    return this.getAll();
  }
}
