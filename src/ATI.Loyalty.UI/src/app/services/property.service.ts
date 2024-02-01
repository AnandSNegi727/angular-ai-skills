import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PropertyService extends BaseApiService {
  constructor(private httpClient: HttpClient) {
    super("propertyinfo", httpClient);
  }

  GetAllProperty():Observable<any> {
    environment.web_api_url='https://localhost:53856';
    return this.getAll();
  }
}
