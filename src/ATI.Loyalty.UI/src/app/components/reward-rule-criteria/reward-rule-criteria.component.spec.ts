import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RewardRuleCriteriaComponent } from './reward-rule-criteria.component';

describe('RewardRuleCriteriaComponent', () => {
  let component: RewardRuleCriteriaComponent;
  let fixture: ComponentFixture<RewardRuleCriteriaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RewardRuleCriteriaComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RewardRuleCriteriaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
