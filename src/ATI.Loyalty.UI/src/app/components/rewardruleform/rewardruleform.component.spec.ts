import { ComponentFixture, TestBed, fakeAsync, tick } from '@angular/core/testing';
import { RewardruleformComponent } from './rewardruleform.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { of, throwError } from 'rxjs';
import { Properties, RewardRuleResponse } from '../../models/rewardrule';
import { IndexedPage } from '../../models/common';
import { RewardruleService } from '../../services/rewardrule.service';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { ATCheckboxModule } from '@aristocrat/components/atoms/checkbox';
class MockRewardruleService {
  GetAllProperty(apiUrl: string) {
    const mockProperties: Properties = {
      correlationId: 'PropertiesModel',
      success: true,
      errors: [],
      result: {
        modelType: 'PropertiesModel',
        single: [
          
        ],
        indexedPage: {} as IndexedPage
      }
    };
    return of(mockProperties);
  }
  postRewardRule(data: any) {
    return of(mockRewardRuleResponse);
  }
}

class MockAuthService {
  isLoggedIn = jasmine.createSpy().and.returnValue(true);
  getUser = jasmine.createSpy().and.returnValue(of({ name: 'Test User' }));
}
let rewardRuleServiceSpy: jasmine.SpyObj<RewardruleService>;
describe('RewardRuleFormComponent', () => {
  let component: RewardruleformComponent;
  let fixture: ComponentFixture<RewardruleformComponent>;
  let rewardRuleService: jasmine.SpyObj<RewardruleService>;
  let routerSpy = jasmine.createSpyObj('Router', ['navigate']);

  beforeEach(async () => {
    rewardRuleServiceSpy = jasmine.createSpyObj('RewardRuleService', [
      'GetAllProperty',
      'postRewardRule'
    ]);

    await TestBed.configureTestingModule({
      declarations: [RewardruleformComponent],
      imports: [ReactiveFormsModule, FormsModule, HttpClientTestingModule, MatCheckboxModule, ATCheckboxModule],
      providers: [
        { provide: RewardruleService, useClass: MockRewardruleService },
        { provide: Router, useValue: routerSpy },
        { provide: AuthService, useClass: MockAuthService },
        DatePipe
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA]
    }).compileComponents();

    fixture = TestBed.createComponent(RewardruleformComponent);
    component = fixture.componentInstance;
    rewardRuleService = TestBed.inject(RewardruleService) as jasmine.SpyObj<RewardruleService>;

    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('toggleDayActive', () => {
    it('should activate and set default times when day is toggled on', () => {
      const formGroup = component.activationSchedule.controls[0];
      formGroup.get('isActive')?.setValue(false);

      component.toggleDayActive(0);

      expect(formGroup.get('isActive')?.value).toBeTrue();
      expect(formGroup.get('startTime')?.value).toBe('00:00');
      expect(formGroup.get('endTime')?.value).toBe('23:59');
    });

    it('should clear times when day is toggled off', () => {
      const formGroup = component.activationSchedule.controls[0];
      formGroup.get('isActive')?.setValue(true);

      component.toggleDayActive(0);

      expect(formGroup.get('isActive')?.value).toBeFalse();
      expect(formGroup.get('startTime')?.value).toBe('');
      expect(formGroup.get('endTime')?.value).toBe('');
    });
  });

  describe('resetRestrictionSection', () => {
    it('should reset all restriction form controls', () => {
      component.rewardRuleRestrictions.controls[0].get('restrictionStartDateTime')?.setValue('2024-01-01');
      component.resetRestrictionSection();
      expect(component.rewardRuleRestrictions.controls[0].get('restrictionStartDateTime')?.value).toBeNull();
    });
  });

  describe('saveRewardRule', () => {
    beforeEach(() => {
      component.rewardRuleOverviewForm.get('ruleName')?.setValue('Test Rule');
      component.rewardRuleOverviewForm.get('corprop')?.setValue(['TestProp']);
      component.rewardRuleOverviewForm.get('rewardRuleStartDate')?.setValue(new Date());
      component.rewardRuleOverviewForm.get('rewardRuleEndDate')?.setValue(new Date());
      component.rewardRuleOverviewForm.get('rewardRuleStartTime')?.setValue('00:00');
      component.rewardRuleOverviewForm.get('rewardRuleEndTime')?.setValue('23:59');

      component.rewardRuleOverviewForm.markAsDirty();
      component.rewardRuleOverviewForm.markAsTouched();
    });

    it('should call postRewardRule and emit result on success', () => {
      spyOn(rewardRuleService, 'postRewardRule').and.returnValue(of(mockRewardRuleResponse));

      spyOn(component.saveOverview, 'emit');

      component.saveRewardRule();

      expect(rewardRuleService.postRewardRule).toHaveBeenCalled();
      expect(component.saveOverview.emit).toHaveBeenCalledWith(mockRewardRuleResponse.result.single[0].right);
    });


    it('should handle API error gracefully', () => {
      const mockErrorResponse = {
        status: ErrorStatusCode.BADREQUESTSTATUSCODE,
        error: {
          errors: [
            { detail: 'Mock error detail message' }
          ]
        }
      };
      spyOn(rewardRuleService, 'postRewardRule').and.returnValue(throwError(() => mockErrorResponse));
      component.rewardRuleOverviewForm.markAsDirty();
      component.rewardRuleOverviewForm.markAsTouched();
      component.rewardRuleOverviewForm.controls['ruleName'].setValue('Test Rule');
      component.rewardRuleOverviewForm.controls['rewardRuleStartDate'].setValue(new Date());
      component.rewardRuleOverviewForm.controls['rewardRuleEndDate'].setValue(new Date());
      component.rewardRuleOverviewForm.controls['rewardRuleStartTime'].setValue('00:00');
      component.rewardRuleOverviewForm.controls['rewardRuleEndTime'].setValue('23:59');
      component.rewardRuleOverviewForm.controls['corprop'].setValue('Some property');
      component.saveRewardRule();
      expect(component.errorSnackbarConfig.message).toBe('Mock error detail message');
    });


  });

  describe('atLeastOneDaySelected', () => {
    it('should return true if at least one day is active', () => {
      component.activationSchedule.controls[0].get('isActive')?.setValue(true);
      expect(component.atLeastOneDaySelected()).toBeTrue();
    });

    it('should return false if no days are active', () => {
      component.activationSchedule.controls.forEach(ctrl => ctrl.get('isActive')?.setValue(false));
      expect(component.atLeastOneDaySelected()).toBeFalse();
    });
  });

  describe('searchDropdownItems', () => {
    it('should filter dropdown items based on search input', () => {
      component.originalProperties = [
        { label: 'Property A', value: 'A' },
        { label: 'Property B', value: 'B' }
      ];
      component.searchDropdownItems({ data: 'A' });
      expect(component.dropdownConfig.list?.length).toBe(1);
      expect(component.dropdownConfig.list?.[0].label).toBe('Property A');
    });
  });

  describe('dateFilter', () => {
    it('should allow dates within active range and days', () => {
      const today = new Date();
      const todayDateOnly = new Date(today.getFullYear(), today.getMonth(), today.getDate());
      component.rewardRuleOverviewForm.get('rewardRuleStartDate')?.setValue(todayDateOnly);
      component.rewardRuleOverviewForm.get('rewardRuleEndDate')?.setValue(todayDateOnly);
      const todayIndex = todayDateOnly.getDay();
      component.activationSchedule.controls[todayIndex].get('isActive')?.setValue(true);
      spyOn(component, 'getCalendarConfig').and.returnValue({
        range: {
          fromDate: new Date(todayDateOnly),
          toDate: new Date(todayDateOnly)
        },
        weekDays: [todayDateOnly.getDay()],
        months: [todayDateOnly.getMonth()],
        years: [todayDateOnly.getFullYear()]
      });
      const isValid = component.dateFilter(todayDateOnly);
      expect(isValid).toBeTrue();
    });

    it('should block dates outside configured range', () => {
      const today = new Date();
      const invalidDate = new Date(today.getFullYear(), today.getMonth(), today.getDate() - 10);

      component.rewardRuleOverviewForm.get('rewardRuleStartDate')?.setValue(today);
      component.rewardRuleOverviewForm.get('rewardRuleEndDate')?.setValue(today);

      const isValid = component.dateFilter(invalidDate);
      expect(isValid).toBeFalse();
    });
  });
});

export const mockRewardRuleResponse: RewardRuleResponse = {
  correlationId: '123e4567-e89b-12d3-a456-426614174000',
  success: true,
  errors:[],
  result: {
    modelType: 'RewardRuleResult',
    single: [
      {
        state: 'Active',
        right: {
          ruleId: 101,
          ruleName: 'Test Reward Rule',
          properties: ['Test Property'],
          rewardRuleStartDateTime: '2025-06-01T00:00:00',
          rewardRuleEndDateTime: '2025-06-30T23:59:59',
          activationSchedule: [
            {
              day: 'Monday',
              isActive: true,
              startTime: '00:00',
              endTime: '23:59:59'
            },
            {
              day: 'Tuesday',
              isActive: true,
              startTime: '00:00',
              endTime: '23:59:59'
            }
          ],
          rewardRuleRestrictions: [
            {
              ruleBlackOutId: 1,
              restrictionStartDateTime: '2025-06-10T00:00:00',
              restrictionEndDateTime: '2025-06-10T23:59:59'
            }
          ],
          playerEligibility: {
            meetsAllConditions: true,
            playerEligibilityCriterias: ['ActiveMembers']
          },
          criteria: {
            meetsAllConditions: true,
            ruleCriterias: ['GamePlayed', 'TierLevel']
          },
          reward: {
            bucketEarningReward: {
              isPendingEarning: true,
              pendingHours: 24,
              bucketViewId: 5,
              isBucketEarningFixed: false,
              value: 100,
              earningTimeframe: 'Week',
              valueType: 'Points'
            },
            multiPlierReward: {
              multiplierPoints: 2,
              maxBaseEarning: 500,
              earningTimeframe: 'Month',
              baseBucketViewId: 3,
              targetBucketViewId: 6,
              defineForEachTier: true,
              tierMultiplierDefinitionsValue: [
                {
                  tierId: 1,
                  maxEarning: 200
                },
                {
                  tierId: 2,
                  maxEarning: 400
                }
              ]
            }
          },
          extensions: []
        },
        left: null
      }
    ],
    indexedPage: {
      pageNumber: 1,
      pageSize: 10,
      totalElements: 1,
      totalPages: 1
    }
  }
};
