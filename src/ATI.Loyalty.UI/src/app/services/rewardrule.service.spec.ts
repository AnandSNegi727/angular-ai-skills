import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';

import { RewardruleService } from './rewardrule.service';

describe('RewardruleService', () => {
  let service: RewardruleService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],  // <-- Add this
      providers: [RewardruleService]
    });
    service = TestBed.inject(RewardruleService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
