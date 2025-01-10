import { TestBed } from '@angular/core/testing';

import { BulkOperationService } from './bulk-operation.service';
import { HttpClient } from '@angular/common/http';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { MatSnackBarModule } from '@angular/material/snack-bar';

describe('BulkOperationService', () => {
  let service: BulkOperationService;
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ HttpClientTestingModule,MatSnackBarModule]
    });
    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    service = TestBed.inject(BulkOperationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
