import { TestBed } from '@angular/core/testing';
import { RewardRuleEligibilityComponent } from './reward-rule-eligibility.component';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { AuthService } from '@aristocrat/components/auth';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';

describe('RewardRuleEligibilityComponent', () => {
  let component: RewardRuleEligibilityComponent;
  let fixture;

  const mockAuthService = {
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [RewardRuleEligibilityComponent],
      imports: [ReactiveFormsModule, HttpClientTestingModule],
      schemas: [CUSTOM_ELEMENTS_SCHEMA],
      providers: [{ provide: AuthService, useValue: mockAuthService }]
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(RewardRuleEligibilityComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
