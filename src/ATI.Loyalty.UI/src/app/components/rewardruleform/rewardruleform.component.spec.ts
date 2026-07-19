import { ComponentFixture, TestBed, fakeAsync, tick, flushMicrotasks } from '@angular/core/testing';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthService } from '@aristocrat/components/auth';
import { RewardruleformComponent } from './rewardruleform.component';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { RewardruleService } from '../../services/rewardrule.service';
import { InitializerService } from '../../services/initializer.service';
import { RewardRuleResponse } from '../../models/rewardrule';

const rewardRuleResponse = {
  result: {
    single: [{ right: { ruleId: 101, rewardRuleRestrictions: [] } }]
  }
} as unknown as RewardRuleResponse;

describe('RewardruleformComponent', () => {
  let component: RewardruleformComponent;
  let fixture: ComponentFixture<RewardruleformComponent>;
  let rewardRuleService: jasmine.SpyObj<RewardruleService>;
  let router: jasmine.SpyObj<Router>;

  beforeEach(async () => {
    rewardRuleService = jasmine.createSpyObj<RewardruleService>('RewardruleService', [
      'isEditOrCopyModeEnable',
      'postRewardRule',
      'putRewardRule',
      'getRewardRuleById',
      'getRewardRuleEditDataFromSessionStorage',
      'redirectToListPage'
    ]);
    rewardRuleService.isEditOrCopyModeEnable.and.returnValue(false);

    router = jasmine.createSpyObj<Router>('Router', ['navigate']);
    const rewardRuleHelper = jasmine.createSpyObj<RewardRuleHelper>('RewardRuleHelper', [
      'createFooterConfig',
      'getDefaultErrorSnabarConfig',
      'getDefaultCancelPopUpConfig',
      'getDefaultbackPopUpConfig',
      'cancelButtonTextModifyByRuleStatus'
    ]);
    rewardRuleHelper.createFooterConfig.and.returnValue({ buttons: [] });
    rewardRuleHelper.getDefaultErrorSnabarConfig.and.returnValue({
      type: 'error', message: '', buttonText: '', hideAfter: 0
    });
    const popupConfig = {
      crossIcon: true, popupTitleIcon: '', title: '', body: '',
      buttons: [{ label: '', disabled: false, color: '', show: true, actionType: '', id: '', type: '', size: '' }], mobileButtonAlignment: 'horizontal', projectedContent: false, popUpType: 'Message'
    } as ReturnType<RewardRuleHelper['getDefaultCancelPopUpConfig']>;
    rewardRuleHelper.getDefaultCancelPopUpConfig.and.returnValue(popupConfig);
    rewardRuleHelper.getDefaultbackPopUpConfig.and.returnValue(popupConfig);
    rewardRuleHelper.cancelButtonTextModifyByRuleStatus.and.returnValue('Save as Draft');

    await TestBed.configureTestingModule({
      declarations: [RewardruleformComponent],
      imports: [ReactiveFormsModule],
      providers: [
        { provide: RewardruleService, useValue: rewardRuleService },
        { provide: Router, useValue: router },
        { provide: AuthService, useValue: { isAuthenticated: jasmine.createSpy().and.returnValue(true) } },
        { provide: InitializerService, useValue: { properties: [] } }
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA]
    })
      .overrideComponent(RewardruleformComponent, {
        set: {
          providers: [
            { provide: RewardRuleHelper, useValue: rewardRuleHelper },
            DatePipe
          ]
        }
      })
      .compileComponents();

    fixture = TestBed.createComponent(RewardruleformComponent);
    component = fixture.componentInstance;
    component.ngOnInit();
  });

  it('initializes the overview form and seven disabled weekday rows', () => {
    expect(component.rewardRuleOverviewForm).toBeTruthy();
    expect(component.activationSchedule.length).toBe(7);
    expect(component.activationSchedule.controls.every(day => day.get('isDisable')?.value)).toBeTrue();
    expect(rewardRuleService.isEditOrCopyModeEnable).toHaveBeenCalled();
  });

  it('validates malformed and non-leap-year date-time values', () => {
    const control = component.rewardRuleOverviewForm.get('rewardRuleStartDateTime')!;

    control.setValue('2025-06-01');
    expect(component.validDateValidator(control)).toEqual({ invalidDate: true });

    control.setValue('02/29/2025 10:00 AM');
    expect(component.validDateValidator(control)).toEqual({ invalidLeapYear: true });
  });

  it('flags an end date-time that is not after the start date-time', () => {
    const start = component.rewardRuleOverviewForm.get('rewardRuleStartDateTime')!;
    const end = component.rewardRuleOverviewForm.get('rewardRuleEndDateTime')!;
    start.setValue('06/02/2025 10:00 AM');
    end.setValue('06/02/2025 09:00 AM');
    start.markAsDirty();
    start.markAsTouched();
    end.markAsDirty();
    end.markAsTouched();

    expect(component.rewardRuleStartAndEndDateRangeValidator(component.rewardRuleOverviewForm))
      .toEqual({ dateRangeInvalid: true });
  });

  it('adds and clears a restriction row when the restriction checkbox changes', fakeAsync(() => {
    component.onCheckboxChange(true);
    tick();

    expect(component.rewardRuleRestrictions.length).toBe(1);
    expect(component.restrictionRows.length).toBe(1);

    component.onCheckboxChange(false);

    expect(component.rewardRuleRestrictions.length).toBe(0);
    expect(component.restrictionRows).toEqual([]);
  }));

  it('does not add a restriction row after the fifty-row limit', () => {
    component.restrictionRows = new Array(50) as typeof component.restrictionRows;

    component.addRewardRuleRow();

    expect(component.rewardRuleRestrictions.length).toBe(0);
  });

  it('selects available days and applies day-wise default times', () => {
    component.activationSchedule.controls.slice(0, 2).forEach(day => {
      day.get('isDisable')?.setValue(false);
    });
    component.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.setValue(true, { emitEvent: false });

    component.selectAll(true);

    component.activationSchedule.controls.slice(0, 2).forEach(day => {
      expect(day.get('isActive')?.value).toBeTrue();
      expect(day.get('startTime')?.value).toBe(component.startTimeDefaultValue);
      expect(day.get('endTime')?.value).toBe(component.endTimeDefaultValue);
    });
  });

  it('toggles an active day off and clears its schedule', () => {
    const day = component.activationSchedule.at(0);
    day.get('isActive')?.setValue(true);
    day.get('startTime')?.setValue('12:00 AM');
    day.get('endTime')?.setValue('11:59 PM');

    component.toggleDayActive(0);

    expect(day.get('isActive')?.value).toBeFalse();
    expect(day.get('startTime')?.value).toBe('');
    expect(day.get('endTime')?.value).toBe('');
  });

  it('converts times between 24-hour and AM/PM representations', () => {
    expect(component.convertToAmPm('00:05')).toBe('12:05 AM');
    expect(component.convertToAmPm('13:30')).toBe('01:30 PM');
    expect(component.convertTo24HourFormat('12:00 AM')).toBe('00:00');
    expect(component.convertTo24HourFormat('01:30 PM')).toBe('13:30');
  });

  it('posts a normalized reward rule and emits the saved result', () => {
    rewardRuleService.postRewardRule.and.returnValue(of(rewardRuleResponse));
    spyOn(component.saveOverview, 'emit');
    component.rewardRuleOverviewForm.patchValue({
      ruleName: '  Weekend Rule  ',
      corprop: ['Property A'],
      rewardRuleStartDateTime: '06/01/2025 12:00 AM',
      rewardRuleEndDateTime: '06/30/2025 11:59 PM'
    });
    const activeDay = component.activationSchedule.at(0);
    activeDay.get('isActive')?.setValue(true);
    component.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.setValue(true, { emitEvent: false });
    activeDay.get('startTime')?.setValue('12:00 AM');
    activeDay.get('endTime')?.setValue('11:59 PM');

    component.saveRewardRule();

    expect(rewardRuleService.postRewardRule).toHaveBeenCalledWith(
      jasmine.any(String),
      jasmine.objectContaining({
        ruleName: 'Weekend Rule',
        properties: ['Property A'],
        activationSchedule: [jasmine.objectContaining({ day: 'Monday', startTime: '00:00', endTime: '23:59' })]
      })
    );
    expect(component.saveOverview.emit).toHaveBeenCalledWith(rewardRuleResponse.result.single[0].right);
  });

  it('shows the API error detail when saving a new reward rule fails', () => {
    rewardRuleService.postRewardRule.and.returnValue(throwError(() => ({
      status: 400,
      error: { errors: [{ detail: 'A rule with this name already exists.' }] }
    })));

    component.saveRewardRule();

    expect(component.errorSnackbarConfig.message).toBe('A rule with this name already exists.');
  });

  it('emits navigation approval only when the form is pristine', () => {
    spyOn(component.confirmNavigation, 'emit');

    const canNavigate = component.checkDirtyAndConfirmNavigation();

    expect(canNavigate).toBeTrue();
    expect(component.confirmNavigation.emit).toHaveBeenCalledWith(true);
  });
  it('maps validation errors to configured messages and validates restriction ordering', () => {
    const restriction = component.createRewardRuleGroup();
    const startControl = restriction.get('restrictionStartDateTime') as any;
    const config = component.getStartDateConfig(startControl);
    startControl.setErrors({ required: true });
    component.updateRestrictionStartDateErrorMsg(startControl, config);
    expect(config.customErrorMessage).toContain('required');

    startControl.setErrors({ invalidDate: true });
    component.updateRestrictionStartDateErrorMsg(startControl, config);
    expect(config.customErrorMessage).toContain(config.dateFormat);

    component.rewardRuleStartDtTimeConfig.control.setErrors({ invalidDate: true });
    component.updateCustomErrorMsgForRewardRuleStartDtTime();
    expect(component.rewardRuleStartDtTimeConfig.customErrorMessage).toContain('Invalid date format');

    component.rewardRuleOverviewForm.patchValue({
      rewardRuleStartDateTime: '06/02/2025 12:00 AM',
      rewardRuleEndDateTime: '06/06/2025 11:59 PM'
    });
    component.activationSchedule.controls.forEach(day => day.get('isActive')?.setValue(true));
    restriction.patchValue({
      restrictionStartDateTime: '06/04/2025 03:00 PM',
      restrictionEndDateTime: '06/04/2025 02:00 PM'
    });
    expect(component.startEndDateValidatorFactory(component.rewardRuleOverviewForm)(restriction))
      .toEqual({ endBeforeStart: true });
  });

  it('updates selectable days from valid ranges and resets them for invalid ranges', () => {
    component.rewardRuleOverviewForm.patchValue({
      rewardRuleStartDateTime: '06/02/2025 12:00 AM',
      rewardRuleEndDateTime: '06/03/2025 11:59 PM',
      isAddDayWiseSchedule: true
    });
    component.updateActivationDays();

    expect(component.activationSchedule.at(0).get('isActive')?.value).toBeTrue();
    expect(component.activationSchedule.at(1).get('isActive')?.value).toBeTrue();
    expect(component.activationSchedule.at(2).get('isDisable')?.value).toBeTrue();
    expect(component.activationSchedule.at(0).get('startTime')?.value).toBe(component.startTimeDefaultValue);

    component.rewardRuleOverviewForm.patchValue({ rewardRuleEndDateTime: '06/01/2025 11:59 PM' });
    component.updateActivationDays();
    expect(component.activationSchedule.controls.every(day => day.get('isDisable')?.value)).toBeTrue();
  });

  it('covers schedule, selection, time, submit, footer and dirty-navigation behavior', () => {
    component.activationSchedule.controls.forEach(day => day.get('isDisable')?.setValue(false));
    component.addDayWiseSchedule(true);
    component.selectAll(false);
    expect(component.activationSchedule.controls.every(day => !day.get('isActive')?.value)).toBeTrue();
    expect(component.isDisableSelectAll()).toBeFalse();
    expect(component.atLeastOneEnabledDayActiveValidator(component.activationSchedule)).toEqual({ noDayActive: true });

    const monday = component.activationSchedule.at(0);
    monday.patchValue({ startTime: '02:00 PM', endTime: '01:00 PM' });
    expect(component.timeRangeValidator(monday)).toEqual({ timeRangeInvalid: true });
    monday.patchValue({ endTime: '03:00 PM' });
    expect(component.timeRangeValidator(monday)).toBeNull();
    expect(component.convertToAmPm('01:30 PM')).toBe('01:30 PM');
    expect(component.convertTo24HourFormat('13:30')).toBe('13:30');
    expect(component.getWeekdayIndex('Missing')).toBe(-1);
    expect(component.isEmptyValue('  ')).toBeTrue();

    spyOn(component, 'saveRewardRule');
    component.onSubmit();
    expect(component.saveRewardRule).not.toHaveBeenCalled();


    const button = document.createElement('button');
    const modal = document.createElement('div');
    modal.id = 'overview-back-button-modal';
    modal.appendChild(button);
    document.body.appendChild(modal);
    spyOn(button, 'click');
    spyOn(component.confirmNavigation, 'emit');
    component.rewardRuleOverviewForm.markAsDirty();
    expect(component.checkDirtyAndConfirmNavigation()).toBeFalse();
    expect(button.click).toHaveBeenCalled();
    document.body.removeChild(modal);
  });
  it('maintains restriction rows, date bounds, overlap validation, and async year validation', fakeAsync(() => {
    component.rewardRuleOverviewForm.patchValue({
      rewardRuleStartDateTime: '06/02/2025 12:00 AM',
      rewardRuleEndDateTime: '06/06/2025 11:59 PM'
    });
    component.activationSchedule.controls.forEach(day => {
      day.get('isDisable')?.setValue(false);
      day.get('isActive')?.setValue(true);
    });
    component.rewardRuleOverviewForm.get('isAddRestriction')?.enable();
    component.rewardRuleOverviewForm.get('isAddRestriction')?.setValue(true, { emitEvent: false });
    component.addRewardRuleRow();
    component.addRewardRuleRow();
    tick();

    expect(component.restrictionRows).toHaveSize(2);
    expect(component.restrictionRows[0].startConfig.minDate).toEqual(new Date('06/02/2025 12:00 AM'));
    const first = component.rewardRuleRestrictions.at(0);
    const second = component.rewardRuleRestrictions.at(1);
    first.patchValue({ restrictionStartDateTime: '06/03/2025 10:00 AM', restrictionEndDateTime: '06/03/2025 11:00 AM' });
    second.patchValue({ restrictionStartDateTime: '06/03/2025 10:30 AM', restrictionEndDateTime: '06/03/2025 11:30 AM' });
    expect(component.dateTimeOverlapValidator(first)).toEqual({ overlapWithAnother: true });

    component.removeRewardRuleRow(1);
    expect(component.restrictionRows).toHaveSize(1);

    let yearError: any;
    const validationResult = component.yearRangeValidator()(new FormControl('01/01/1700 10:00 AM'));
    (validationResult as Promise<ValidationErrors | null>).then((value: ValidationErrors | null) => yearError = value);
    tick();
    expect(yearError).toEqual({ minDate: true });
  }));

  it('hydrates an existing reward rule through the mocked edit API', fakeAsync(() => {
    const existingRule = {
      ruleId: 77,
      ruleName: 'Existing Rule',
      ruleStatus: 'Draft',
      properties: ['Property A, Property B'],
      rewardRuleStartDateTime: '2025-06-02T00:00:00',
      rewardRuleEndDateTime: '2025-06-03T23:59:00',
      reward: { rewardType: 'Bucket Earning' },
      activationSchedule: [
        { day: 'Monday', startTime: '00:00', endTime: '23:59' },
        { day: 'Tuesday', startTime: '', endTime: '' }
      ],
      rewardRuleRestrictions: [{ ruleBlackOutId: 4, restrictionStartDateTime: '2025-06-02T10:00:00', restrictionEndDateTime: '2025-06-02T11:00:00' }]
    };
    component.ruleId = 77;
    rewardRuleService.getRewardRuleById.and.returnValue(of({ result: { single: existingRule } } as any));

    component.editModeProcessInOverviewForm();
    flushMicrotasks();
    tick();

    expect(rewardRuleService.getRewardRuleById).toHaveBeenCalled();
    expect(component.rewardRuleOverviewForm.get('ruleName')?.value).toBe('Existing Rule');
    expect(component.rewardRuleOverviewForm.get('corprop')?.value).toEqual(['Property A', 'Property B']);
    expect(component.editResponseData.reward?.rewardType).toBe('BucketEarning');
    expect(component.rewardRuleRestrictions).toHaveSize(1);
    expect(component.rewardRuleOverviewForm.pristine).toBeTrue();
  }));

  it('updates an existing rule through mocked read and write services', fakeAsync(() => {
    const existingRule = {
      ruleId: 77,
      ruleStatus: 'Active',
      playerEligibility: { type: 'all' },
      criteria: { groups: [] },
      reward: { rewardType: 'Multiplier' }
    };
    component.ruleId = 77;
    component.rewardRuleOverviewForm.patchValue({
      ruleName: 'Updated Rule', corprop: ['Property A'],
      rewardRuleStartDateTime: '06/02/2025 12:00 AM', rewardRuleEndDateTime: '06/03/2025 11:59 PM'
    });
    component.activationSchedule.at(0).get('isActive')?.setValue(true);
    rewardRuleService.getRewardRuleById.and.returnValue(of({ result: { single: existingRule } } as any));
    rewardRuleService.putRewardRule.and.returnValue(of(rewardRuleResponse));
    spyOn(component.saveOverview, 'emit');

    component.saveRewardRule();
    flushMicrotasks();
    tick();

    expect(rewardRuleService.putRewardRule).toHaveBeenCalledWith(jasmine.any(String), jasmine.objectContaining({
      ruleId: 77, ruleName: 'Updated Rule', playerEligibility: existingRule.playerEligibility
    }));
    expect(component.saveOverview.emit).toHaveBeenCalledWith(rewardRuleResponse.result.single[0].right);
  }));

  it('handles cancel, proceed, footer, and after-view public action branches', fakeAsync(() => {
    spyOn(component, 'onSubmit');
    spyOn(component, 'editModeProcessInOverviewForm').and.returnValue(Promise.resolve());
    spyOn(component.savedAfterPopup, 'emit');
    spyOn(component.proceedWithDontsave, 'emit');

    component.overviewCancelConfirmation({ Action: 'Save as Draft' });
    expect(component.onSubmit).toHaveBeenCalledWith(true);
    component.proceedConfirmation({ Action: { actionType: '' } });
    expect(component.savedAfterPopup.emit).toHaveBeenCalledWith({ saved: false });
    component.proceedConfirmation({ Action: { actionType: 'dontSave' } });
    flushMicrotasks();
    expect(component.proceedWithDontsave.emit).toHaveBeenCalledWith({ backCall: false });

    component.isEditMode = false;
    component.rewardRuleOverviewForm.patchValue({ rewardRuleStartDateTime: '06/03/2025 10:00 AM', rewardRuleEndDateTime: '06/04/2025 10:00 AM' });
    component.ngAfterViewInit();
    tick();
    expect(component.rewardRuleOverviewForm.get('rewardRuleStartDateTime')?.value).toBeNull();
  }));

  it('binds form change subscriptions to restriction enablement and day-wise scheduling', () => {
    component.initializeCustomValidators();
    const monday = component.activationSchedule.at(0);
    monday.get('isDisable')?.setValue(false);
    monday.get('isActive')?.setValue(true);
    component.activationSchedule.updateValueAndValidity({ emitEvent: true });
    expect(component.rewardRuleOverviewForm.get('isAddRestriction')?.enabled).toBeTrue();

    component.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.setValue(true);
    expect(monday.get('startTime')?.value).toBe(component.startTimeDefaultValue);
    monday.get('isActive')?.setValue(false);
    component.activationSchedule.updateValueAndValidity({ emitEvent: true });
    expect(component.rewardRuleOverviewForm.get('isAddRestriction')?.disabled).toBeTrue();
  });
  it('covers form accessors, edit initialization, and validator early-return branches', fakeAsync(() => {
    expect(component.getRuleNameFormControl()).toBe(component.rewardRuleOverviewForm.get('ruleName') as FormControl);
    expect(component.getPropertiesFormControl()).toBe(component.rewardRuleOverviewForm.get('corprop') as FormControl);
    expect(component.isAddDayWiseSchedule()).toBeFalse();
    expect(component.isAddRestriction()).toBeFalse();
    expect(component.getWeekdays()).toEqual(['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun']);

    rewardRuleService.isEditOrCopyModeEnable.and.returnValue(true);
    spyOn(component, 'editModeProcessInOverviewForm').and.returnValue(Promise.resolve());
    component.ngOnInit();
    flushMicrotasks();
    expect(component.isEditMode).toBeTrue();
    expect(component.editModeProcessInOverviewForm).toHaveBeenCalled();

    const dateValidator = component.rewardRuleStartAndEndDateRangeValidator.bind(component);
    expect(dateValidator(new FormGroup({}))).toBeNull();
    const start = component.rewardRuleOverviewForm.get('rewardRuleStartDateTime')!;
    const end = component.rewardRuleOverviewForm.get('rewardRuleEndDateTime')!;
    start.setValue('not a date');
    end.setValue('06/04/2025 10:00 AM');
    start.markAsDirty(); start.markAsTouched(); end.markAsDirty(); end.markAsTouched();
    expect(dateValidator(component.rewardRuleOverviewForm)).toBeNull();
    tick();
  }));

  it('maps every public date error message and revalidates existing restrictions', fakeAsync(() => {
    component.onCheckboxChange(true);
    tick();
    const row = component.restrictionRows[0];
    const start = row.formGroup.get('restrictionStartDateTime') as FormControl;
    const end = row.formGroup.get('restrictionEndDateTime') as FormControl;
    const startCases: Array<[ValidationErrors, string | undefined]> = [
      [{ invalidLeapYear: true }, undefined],
      [{ endBeforeStart: true }, 'End Date & Time must be after Start Date & Time.'],
      [{ custom: true }, 'Invalid Date']
    ];
    startCases.forEach(([errors, expected]) => {
      start.setErrors(errors);
      component.updateRestrictionStartDateErrorMsg(start, row.startConfig);
      expect(row.startConfig.customErrorMessage).toBe(expected);
    });
    const endCases: Array<[ValidationErrors, string | undefined]> = [
      [{ required: true }, 'Restriction End Date & Time is required.'],
      [{ invalidLeapYear: true }, undefined],
      [{ invalidDate: true }, 'Invalid date format. Expected: ' + row.endConfig.dateFormat],
      [{ custom: true }, 'Invalid Date']
    ];
    endCases.forEach(([errors, expected]) => {
      end.setErrors(errors);
      component.updateRestrictionEndDateErrorMsg(end, row.endConfig);
      expect(row.endConfig.customErrorMessage).toBe(expected);
    });

    component.revalidateAllRestrictions();
    expect(start.hasValidator(Validators.required)).toBeTrue();
    component.rewardRuleStartDtTimeConfig.control.setErrors({ required: true });
    component.updateCustomErrorMsgForRewardRuleStartDtTime();
    expect(component.rewardRuleStartDtTimeConfig.customErrorMessage).toContain('required');
    component.rewardRuleEndDtTimeConfig.control.setErrors({ maxDate: true });
    component.updateCustomErrorMsgForRewardRuleEndDtTime();
    expect(component.rewardRuleEndDtTimeConfig.customErrorMessage).toBe('Invalid Date');
  }));

  it('posts restrictions, handles cancel-save success, and resets schedules for invalid activation input', fakeAsync(() => {
    const snackbarButton = document.createElement('button');
    const snackbar = document.createElement('div');
    snackbar.id = 'error-snackbar-wrapper'; snackbar.appendChild(snackbarButton); document.body.appendChild(snackbar);
    spyOn(snackbarButton, 'click');
    component.rewardRuleOverviewForm.patchValue({
      ruleName: 'Restricted Rule', corprop: ['Property A'],
      rewardRuleStartDateTime: '06/02/2025 12:00 AM', rewardRuleEndDateTime: '06/03/2025 11:59 PM',
      isAddRestriction: true
    });
    component.activationSchedule.at(0).get('isActive')?.setValue(true);
    component.addRewardRuleRow(); tick();
    component.rewardRuleRestrictions.at(0).patchValue({
      blackOutId: 9, restrictionStartDateTime: '06/02/2025 10:00 AM', restrictionEndDateTime: '06/02/2025 11:00 AM'
    });
    const savedWithRestriction = { result: { single: [{ right: { ruleId: 111, rewardRuleRestrictions: [{ ruleBlackOutId: 9, restrictionStartDateTime: '2025-06-02T10:00:00', restrictionEndDateTime: '2025-06-02T11:00:00' }] } }] } } as any;
    rewardRuleService.postRewardRule.and.returnValue(of(savedWithRestriction));

    component.saveRewardRule(true);
    tick();

    expect(rewardRuleService.postRewardRule).toHaveBeenCalledWith(jasmine.any(String), jasmine.objectContaining({ rewardRuleRestrictions: [jasmine.objectContaining({ ruleBlackOutId: 9 })] }));
    expect(rewardRuleService.redirectToListPage).toHaveBeenCalled();
    component.rewardRuleOverviewForm.get('rewardRuleStartDateTime')?.setErrors({ required: true });
    component.updateActivationDays();
    expect(component.activationSchedule.controls.every(day => day.get('isDisable')?.value)).toBeTrue();
    document.body.removeChild(snackbar);
  }));

  it('reports mocked edit and update API failures without performing network calls', fakeAsync(() => {
    const snackbarButton = document.createElement('button');
    const snackbar = document.createElement('div');
    snackbar.id = 'error-snackbar-wrapper'; snackbar.appendChild(snackbarButton); document.body.appendChild(snackbar);
    spyOn(snackbarButton, 'click');
    component.ruleId = 77;
    rewardRuleService.getRewardRuleById.and.returnValue(throwError(() => ({ status: 401, error: {} })) as any);
    component.editModeProcessInOverviewForm();
    flushMicrotasks();
    expect(snackbarButton.click).toHaveBeenCalled();

    const existingRule = { ruleId: 77, ruleStatus: 'Active', playerEligibility: {}, criteria: {}, reward: null };
    rewardRuleService.getRewardRuleById.and.returnValue(of({ result: { single: existingRule } } as any));
    rewardRuleService.putRewardRule.and.returnValue(throwError(() => ({ status: 401, error: {} })) as any);
    component.saveRewardRule();
    flushMicrotasks(); tick();
    expect(snackbarButton.click).toHaveBeenCalled();
    document.body.removeChild(snackbar);
  }));

  it('covers remaining modal, overlap, schedule, and selection alternatives', () => {
    spyOn(component, 'onSubmit');
    spyOn(component.savedAfterPopup, 'emit');
    component.rewardRuleOverviewForm.setErrors({ invalid: true });
    component.proceedConfirmation({ Action: { actionType: 'save' } });
    expect(component.savedAfterPopup.emit).toHaveBeenCalledWith({ saved: false, isvalid: 'invalid' });
    const start = component.rewardRuleOverviewForm.get('rewardRuleStartDateTime')!;
    const end = component.rewardRuleOverviewForm.get('rewardRuleEndDateTime')!;
    start.clearAsyncValidators();
    end.clearAsyncValidators();
    component.rewardRuleOverviewForm.patchValue({
      ruleName: 'Ready to save', corprop: ['Property A'],
      rewardRuleStartDateTime: '06/02/2025 12:00 AM', rewardRuleEndDateTime: '06/03/2025 11:59 PM'
    });
    component.activationSchedule.at(0).get('isActive')?.setValue(true);
    start.updateValueAndValidity();
    end.updateValueAndValidity();
    component.rewardRuleOverviewForm.updateValueAndValidity();
    component.proceedConfirmation({ Action: { actionType: 'save' } });
    expect(component.savedAfterPopup.emit).toHaveBeenCalledWith({ saved: true });

    component.activationSchedule.at(0).get('isDisable')?.setValue(false);
    component.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.setValue(false, { emitEvent: false });
    component.selectAll(true);
    expect(component.activationSchedule.at(0).get('startTime')?.value).toBe('');
    component.addDayWiseSchedule(false);
    expect(component.atLeastOneDaySelected()).toBeTrue();
    component.getAllSelectedValue();
    expect(component.isAllSelected).toBeFalse();
    component.rewardRuleOverviewForm.get('isAddRestriction')?.setValue(false, { emitEvent: false });
    expect(component.dateTimeOverlapValidator(component.createRewardRuleGroup())).toBeNull();
  });
});
