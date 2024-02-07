import { Injectable } from '@angular/core';
import { BaseApiService } from './base-api.service';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { OutletType } from '../models/outlet-type';

@Injectable({
  providedIn: 'root'
})
export class OutletTypeService extends BaseApiService {
  constructor(private httpClient: HttpClient) {
    super("OutletType", httpClient);
  }
  GetAllOutletType(): Observable<OutletType[][]> {
    return this.getAll<OutletType[]>();
  }


}
