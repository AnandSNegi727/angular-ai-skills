import { TestBed } from '@angular/core/testing';

import { OutletTypeService } from './outlet-type.service';

describe('OutletTypeService', () => {
  let service: OutletTypeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OutletTypeService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
