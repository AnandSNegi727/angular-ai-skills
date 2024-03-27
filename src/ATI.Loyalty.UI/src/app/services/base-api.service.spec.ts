import { TestBed } from '@angular/core/testing';

import { BaseApiService } from './base-api.service';
import { ExternalService } from './external.service';
import { HttpClient } from '@angular/common/http';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { MatSnackBarModule } from '@angular/material/snack-bar';

describe('BaseApiService', () => {
  let service: BaseApiService;
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ HttpClientTestingModule,MatSnackBarModule]
    });
    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    service = TestBed.inject(ExternalService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
