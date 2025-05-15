import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RewardRuleEligibilityComponent } from './reward-rule-eligibility.component';

describe('RewardRuleEligibilityComponent', () => {
  let component: RewardRuleEligibilityComponent;
  let fixture: ComponentFixture<RewardRuleEligibilityComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [RewardRuleEligibilityComponent]
    });
    fixture = TestBed.createComponent(RewardRuleEligibilityComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
