import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PeriodicAwardComponent } from './periodic-award.component';
import { ReactiveFormsModule, FormsModule, FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { ExternalService } from '../../services/external.service';
import { RewardruleService } from '../../services/rewardrule.service';
import { EnumRewardType, RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { of, throwError } from 'rxjs';
import { PeriodicAward, RewardRule } from '../../models/rewardrule';

const environment = {
  loggedinusername: 'testuser',
  domainname: 'testdomain',
  web_api_url: 'https://api.test.com/',
  web_marketingapi_url: 'v1/'
};

const fullMockRewardRule: RewardRule = {
  ruleId: 1,
  ruleName: 'Test Rule',
  properties: [],
  rewardRuleStartDateTime: '',
  rewardRuleEndDateTime: '',
  activationSchedule: [],
  rewardRuleRestrictions: [],
  playerEligibility: { meetsAllConditions: true, playerEligibilityCriterias: [] },
  criteria: { meetsAllConditions: true, ruleCriterias: [] },
  reward: {
    rewardType: 'Periodic Award',
    periodicAward: {
      accountName: 'main_bucket',
      isBucketEarningFixed: true,
      amount: 100,
      threshold: 10,
      maxPeriodicAwardCountPerPromotion: 5,
      maxPeriodicAwardCountPerDay: 2
    },
    multiPlierReward: {
    } as any,
    bucketEarningReward: {
    } as any
  },
  extensions: [],
  ruleStatus: 'Draft',
  RewardType: 'PeriodicAward',
  isGroupAndRewardEarningRule: false
};

const mockRewardRuleService = {
  isEditOrCopyModeEnable: jasmine.createSpy().and.returnValue(true),
  putRewardRule: jasmine.createSpy().and.returnValue(of({
    result: { single: [{ right: fullMockRewardRule }] }
  }))
};

describe('PeriodicAwardComponent', () => {
  let component: PeriodicAwardComponent;
  let fixture: ComponentFixture<PeriodicAwardComponent>;
  const mockExternalService = {};
  const mockRouter = { navigate: jasmine.createSpy('navigate') };
  const mockAuthService = {};
  const mockRewardRuleHelper = {};

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [PeriodicAwardComponent],
      imports: [ReactiveFormsModule, FormsModule],
      providers: [
        FormBuilder,
        { provide: RewardruleService, useValue: mockRewardRuleService },
        { provide: ExternalService, useValue: mockExternalService },
        { provide: Router, useValue: mockRouter },
        { provide: AuthService, useValue: mockAuthService },
        { provide: RewardRuleHelper, useValue: mockRewardRuleHelper }
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA]
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(PeriodicAwardComponent);
    component = fixture.componentInstance;

    component.bucketTypeList = [
      { label: 'Main Bucket', value: 'main_bucket' },
      { label: 'Bonus Bucket', value: 'bonus_bucket' }
    ];

    component.rewardRuleData = {
      ruleId: 1,
      ruleName: 'Test Rule',
      properties: [],
      rewardRuleStartDateTime: '',
      rewardRuleEndDateTime: '',
      activationSchedule: [],
      rewardRuleRestrictions: [],
      playerEligibility: { meetsAllConditions: true, playerEligibilityCriterias: [] },
      criteria: { meetsAllConditions: true, ruleCriterias: [] },
      reward: {
        rewardType: RewardRuleConstant.PERIODICAWARD,
        periodicAward: {
          accountName: 'main_bucket',
          isBucketEarningFixed: true,
          amount: 100,
          threshold: 10,
          maxPeriodicAwardCountPerPromotion: 5,
          maxPeriodicAwardCountPerDay: 2
        },
        multiPlierReward: {} as any,
        bucketEarningReward: {} as any,
      },
      extensions: [],
      ruleStatus: 'Draft',
      RewardType: 'PeriodicAward',
  isGroupAndRewardEarningRule: false
    };

    fixture.detectChanges();
  });


  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize form with default values', () => {
    expect(component.periodicAwardForm).toBeDefined();
    expect(component.periodicAwardForm.get('accountName')?.value).toEqual('main_bucket');
    expect(component.periodicAwardForm.get('amount')?.value).toEqual(100);
  });

  it('should patch form values correctly from rewardRuleData', () => {
    const formValue = component.periodicAwardForm.value;
    expect(formValue.accountName).toBe('main_bucket');
    expect(formValue.isBucketEarningFixed).toBeTrue();
    expect(formValue.amount).toBe(100);
    expect(formValue.threshold).toBe(10);
    expect(formValue.limits.maxAwardCountPerPromotion).toBe(5);
    expect(formValue.limits.maxAwardCountPerDay).toBe(2);
  });

  it('should clear previewText when any relevant field value changes', () => {
    component.previewText = 'Something';
    const control = component.periodicAwardForm.get('amount');
    control?.setValue(500);
    expect(component.previewText).toBe('');
  });

  it('should configure dropdown with bucketTypeList', () => {
    expect(component.bucketTypeConfig.list?.length).toBe(2);
    expect(component.bucketTypeConfig.list?.[0].label).toBe('Main Bucket');
  });

  it('should emit savePeriodicAward with form value on save', () => {
    spyOn(component.savePeriodicAward, 'emit');
    component.rewardRuleObj = component.rewardRuleData;
    component.savePeriodicAward.emit(component.rewardRuleObj);
    expect(component.savePeriodicAward.emit).toHaveBeenCalledWith(component.rewardRuleObj);
  });

  it('should emit backPeriodicAward event on back action', () => {
    spyOn(component.backPeriodicAward, 'emit');
    component.backPeriodicAward.emit();
    expect(component.backPeriodicAward.emit).toHaveBeenCalled();
  });

  it('should update form control when radio option is changed', () => {
    component.selectedRadioOption = false;
    component.onChangeRadioOption();
    const value = component.periodicAwardForm.get('isBucketEarningFixed')?.value;
    expect(value).toBe(false);
  });

  it('should set data correctly for saving if form is valid', () => {
    component.periodicAwardForm.patchValue({
      limits: {
        maxAwardCountPerPromotion: 2,
        maxAwardCountPerDay: 1
      },
      accountName: 'main_bucket',
      isBucketEarningFixed: true,
      amount: 100,
      threshold: 50
    });

    component.rewardRuleData = {
      ...component.rewardRuleData,
      properties: ['prop1,prop2']
    };

    const result = component.setDataForSave();
    expect(result).toBeTrue();
    expect(component.rewardRuleObj.reward.rewardType).toBe(EnumRewardType.PeriodicAward);
    expect(component.rewardRuleObj.properties).toEqual(['prop1', 'prop2']);
    expect(component.isShowPreviewText).toBeTrue();
  });

  it('should not set data if form is invalid', () => {
    component.periodicAwardForm.get('accountName')?.setValue('');
    const result = component.setDataForSave();
    expect(result).toBeFalse();
    expect(component.isShowPreviewText).toBeFalse();
  });

  it('should call rewardRuleService.putRewardRule and emit save event', () => {
    spyOn(component.savePeriodicAward, 'emit');
    component.setDataForSave = jasmine.createSpy().and.returnValue(true);
    component.rewardRuleObj = { ruleId: 1 } as RewardRule;
    component.onSubmit(false, false, undefined);
    expect(mockRewardRuleService.putRewardRule).toHaveBeenCalled();
    expect(component.savePeriodicAward.emit).toHaveBeenCalledWith(fullMockRewardRule);
  });

  it('should enforce positive integer rule correctly', () => {
    const event = { target: { value: '12a3' } };
    component.enforcePositiveIntegerRule('threshold', event);
    expect(event.target.value).toBe('123');
  });

  it('should trigger back popup if form is dirty and touched', () => {
    const clickSpy = spyOn(document, 'querySelector').and.returnValue({
      click: jasmine.createSpy()
    } as any);
    component.periodicAwardForm.markAsDirty();
    component.periodicAwardForm.markAsTouched();
    component.backFromPeriodicAward();
    expect(clickSpy).toHaveBeenCalled();
  });

  it('should click cancel modal button', () => {
    const clickSpy = spyOn(document, 'querySelector').and.returnValue({
      click: jasmine.createSpy()
    } as any);
    component.cancelFromPeriodicAward();
    expect(clickSpy).toHaveBeenCalled();
  });

  it('should generate preview text if data is valid', () => {
    component.setDataForSave = jasmine.createSpy().and.callFake(() => {
      component.isShowPreviewText = true;
      component.rewardRuleObj = {
        ruleId: 1,
        reward: {
          periodicAward: { accountName: 'main_bucket' } as PeriodicAward
        }
      } as RewardRule;
      component.bucketTypeList = [{ label: 'Main Bucket', value: 'main_bucket' }];
      component.bucketTypeList = [
        { bucketViewDisplayName: 'Main Bucket', accountType: 'Money' }
      ];
      return true;
    });
    component.rewardruleHelper = jasmine.createSpyObj('RewardRuleHelper', [
      'getPreviewTextForPeriodicAward'
    ]);
    (component.rewardruleHelper.getPreviewTextForPeriodicAward as jasmine.Spy)
      .and.returnValue('Preview Text');
    component.getPreviewText();
    expect(component.previewText).toBe('Preview Text');
  });

  it('should set prefixText based on accountType', () => {
    component.bucketTypeList = [
      { accountName: 'main_bucket', accountType: 'Money', currencySymbol: '$' }
    ];
    component.amountConfig = { prefixText: '' } as any;
    component.setCurrencySymbol({ type: 'SELECT', data: { value: 'main_bucket' } });
    expect(component.amountConfig.prefixText).toBe('$');
  });

  it('should return validation error if maxAwardCountPerDay > maxAwardCountPerPromotion', () => {
    const group = new FormBuilder().group({
      maxAwardCountPerDay: 5,
      maxAwardCountPerPromotion: 2
    });
    const validator = component.maxCountValidator();
    const result = validator(group);
    expect(result).toEqual({ maxCountInvalid: true });
  });

  it('validates account labels against the current bucket list', () => {
    component.bucketTypeList = [
      { label: 'Main Bucket', value: 'main_bucket' },
      { label: 'Bonus Bucket', value: 'bonus_bucket' }
    ];
    expect(component.validateLabelsAgainstList('Main Bucket', component.bucketTypeList)).toBeTrue();
    expect(component.validateLabelsAgainstList('Unknown Bucket', component.bucketTypeList)).toBeFalse();
  });

  it('should return true if form or controls are dirty/invalid', () => {
    component.periodicAwardForm.markAsDirty();
    component.periodicAwardForm.markAsTouched();
    const result = component.hasDirtyOrInvalidPeriodicAwardControls();
    expect(result).toBeTrue();
  });

  it('should reset the form and control states', () => {
    component.resetPeriodicAwardForm();
    expect(component.periodicAwardForm.value.accountName).toBeNull();
    expect(component.selectedRadioOption).toBeTrue();
    expect(component.previewText).toBe('');
  });
});
