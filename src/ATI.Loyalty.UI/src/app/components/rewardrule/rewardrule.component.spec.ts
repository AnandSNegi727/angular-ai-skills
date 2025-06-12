import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RewardruleComponent } from './rewardrule.component';
import { RewardruleformComponent } from '../rewardruleform/rewardruleform.component';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { RewardRuleEligibilityComponent } from '../reward-rule-eligibility/reward-rule-eligibility.component';
import { of } from 'rxjs';
import { AuthService } from '@aristocrat/components/auth';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { RouterTestingModule } from '@angular/router/testing';
import { ReactiveFormsModule } from '@angular/forms';
class MockAuthService {
  isLoggedIn = jasmine.createSpy().and.returnValue(true);
  getUser = jasmine.createSpy().and.returnValue(of({ name: 'Test User' }));
}
describe('RewardruleComponent', () => {
  let component: RewardruleComponent;
  let fixture: ComponentFixture<RewardruleComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [RewardruleComponent,
        RewardruleformComponent, RewardRuleEligibilityComponent],
      imports: [HttpClientTestingModule, ReactiveFormsModule,RouterTestingModule],
      schemas: [CUSTOM_ELEMENTS_SCHEMA],
      providers: [
        { provide: AuthService, useClass: MockAuthService }
      ],
    });
    fixture = TestBed.createComponent(RewardruleComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
