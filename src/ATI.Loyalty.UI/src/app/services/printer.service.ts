import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PrinterService extends BaseApiService {
  constructor(private httpClient: HttpClient) {
    super("Printer", httpClient);
  }
  GetAllPrinter():Observable<any> {
    environment.web_api_url='https://localhost:53848';
    return this.getAll();
  }
}
