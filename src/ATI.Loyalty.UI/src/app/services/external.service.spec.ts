import { TestBed } from '@angular/core/testing';

import { ExternalService } from './external.service';
import { HttpClient } from '@angular/common/http';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';

describe('ExternalService', () => {
  let service: ExternalService;
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ HttpClientTestingModule]
    });
    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    service = TestBed.inject(ExternalService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should be created1', () => {

    service.GetAllData('dummyurl')

    service.UpdateSystemSetting('dummyurl','testdata')

    service.GetUserGroupData('dummyurl')

    expect(service).toBeTruthy();
  });

});
