import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PrinterService extends BaseApiService {
  constructor(private httpClient: HttpClient) {
    super("","loyalty.backendapi", httpClient);
  }
  GetAllPrinter(): Observable<any> {
    return this.getAll("/Printer");
  }
  GetAllOutletType(): Observable<any> {
    return this.getAll("/OutletType");
  }
}
