import { Component, EventEmitter, OnInit, Output, ViewEncapsulation } from '@angular/core';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { AbstractControl, AsyncValidatorFn, FormArray, FormBuilder, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { ActivationSchedule, Properties, PropertySingle, RewardRule, RewardRuleResponse, RewardRuleRestriction } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { Observable, catchError, distinctUntilChanged, lastValueFrom, map, of, throwError } from 'rxjs';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { Router } from '@angular/router';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';
import { EnumRewardType, RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { AuthService } from '@aristocrat/components/auth';
import { HttpErrorResponse } from '@angular/common/http';
import { IDateTimePickerConfig } from '@aristocrat/components/atoms/date-time-picker';

@Component({
  selector: 'app-rewardruleform',
  templateUrl: './rewardruleform.component.html',
  styleUrls: ['./rewardruleform.component.css'],
  providers: [RewardRuleHelper, DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardruleformComponent implements OnInit {
  @Output() saveOverview = new EventEmitter<RewardRule>();
  @Output() confirmNavigation = new EventEmitter<boolean>();
  @Output() savedAfterPopup = new EventEmitter<{ saved: boolean, isvalid?: string }>();
  @Output() proceedWithDontsave = new EventEmitter<any>();
  endTimeDefaultValue: string = "11:59 PM";
  startTimeDefaultValue: string = "12:00 AM";
  ruleId: number = 0;
  propertyProfiles: Observable<PropertySingle[]>;
  weekdaysBetween: string[];
  isAllSelected: boolean = false;
  disableSelectAllCheckbox: boolean = true;
  checkboxLabel: string = "Select All";
  scheduleLabel: string = "Add Daily Schedule";
  restrictLabel: string = "Add Restriction Period";
  isUniverseValue:string='IsUniverseProperty';
  errorSnackbarConfig: any = {};
  editResponseData:RewardRule;
  cancelButtonPopUpLabel:string|undefined=undefined;
  ruleNameConfig: IInputFieldConfig = {
    id: "ruleName",
    label: "Rule Name",
    extraLabel: "required",
    width: "100%",
    height: "44px",
    type: "text",
    value: "string",
    size: "medium",
    bgcolor: "gray",
    minLength: 1,
    maxLength: 150,
  }
  originalProperties: any[];
  propertyDdConfig: IDropdownConfig = {
    id: "properties",
    placeholder: "Select Properties",
    label: "Properties",
    extraLabel: "required",
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    showSearch: true,
    multiple: true,
    colorVariation: "gray",
    size: "medium",
    noResultFoundMessage: "No result found.",
    selectAll: true,
    selectAllLabel: 'Select all',
    suffixIcon: "dropdown-icon"
  }
  rewardRuleStartDtTimeConfig: IDateTimePickerConfig = {
    id: "rewardRuleStartDt",
    label: "Start Date & Time",
    extraLabel: "required",
    placeholder: "",
    control: new FormControl,
    required: true,
    readonly: false,
    disabled: false,
    datePickerOnly: false, // 👈 Date + Time
    rangeMode: false,
    dateFormat: 'MM/DD/YYYY hh:mm A',
    size: 'medium',
    backgroundColor: "grey",
    customErrorMessage: "Reward Rule Start Date & Time is required."
  }
  rewardRuleEndDtTimeConfig: IDateTimePickerConfig = {
    id: "rewardRuleEndDt",
    label: "End Date & Time",
    extraLabel: "required",
    placeholder: "",
    control: new FormControl,
    required: true,
    readonly: false,
    disabled: false,
    datePickerOnly: false, // 👈 Date + Time
    rangeMode: false,
    dateFormat: 'MM/DD/YYYY hh:mm A',
    size: 'medium',
    backgroundColor: "grey",
    customErrorMessage: "Reward Rule End Date & Time is required."
  }
  rewardRuleOverviewForm: FormGroup;
  maxLength: number = 150;
  enabledDays: string[] = [];
  buildRulePermission: boolean;
  ruleName: FormControl;
  overviewCancelPopupModelConfig: IPopUpDialogData;
  backPopupModelConfig: IPopUpDialogData;
  isBuildRewardRulePermission: boolean = false;
  footerConfig: IFooter;
  isload: boolean=false;
  showLoader: boolean=false;
  isStepperClick: boolean | undefined = undefined;
  isEditDataBindingInProgress: boolean = false;
  isEditMode = false;
  restrictionRows: RestrictionRows[] = [];
  properties: any[] = [];
  ruleNameErrorMessages: { [key: string]: any } = {};
  propertyErrorMessages: { [key: string]: any } = {};
  constructor(private router: Router, private datePipe: DatePipe, private rewardRuleService: RewardruleService, 
    private fb: FormBuilder, public rewardruleHelper: RewardRuleHelper,public authService: AuthService) {
  }

  getRuleNameFormControl(): FormControl {
    return this.rewardRuleOverviewForm.get('ruleName') as FormControl;
  }

  getPropertiesFormControl(): FormControl {
    return this.rewardRuleOverviewForm.get('corprop') as FormControl;
  }
  get rewardRuleRestrictions(): FormArray {
    return (this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray);
  }
  get activationSchedule(): FormArray {
    return this.rewardRuleOverviewForm.get("activationSchedule") as FormArray
  }
  get isAddDayWiseScheduleControl(): FormControl {
    return this.rewardRuleOverviewForm.get('isAddDayWiseSchedule') as FormControl;
  }

  get isAddRestrictionControl(): FormControl {
    return this.rewardRuleOverviewForm.get('isAddRestriction') as FormControl;
  }

  isAddDayWiseSchedule(): boolean {
    return this.isAddDayWiseScheduleControl?.value;
  }

  isAddRestriction(): boolean {
    return this.isAddRestrictionControl?.value;
  }

  // #region restriction section
  onCheckboxChange(event: any) {
    if (event) {
      if (this.rewardRuleRestrictions.length === 0) {
        this.addRewardRuleRow();
      }
    } else {
      this.rewardRuleRestrictions.clear();
      this.restrictionRows = [];

    }
  }

  ngOnInit() {
    this.footerConfig = this.rewardruleHelper.createFooterConfig("rewardRuleOverviewForm", "overview", false);
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE, 0);
    this.overviewCancelPopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();
    this.backPopupModelConfig = this.rewardruleHelper.getDefaultbackPopUpConfig();
    this.isBuildRewardRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    if (this.isBuildRewardRulePermission) {      
      this.isload=true;
      this.getProperties();
      this.rewardRuleOverviewForm = this.fb.group({
        isAddDayWiseSchedule: [false],
        isAddRestriction:[false],
        ruleName: ['', [
          Validators.required,
          Validators.maxLength(this.maxLength)
        ]],
        corprop: [[], Validators.required],
        rewardRuleStartDateTime: [null, [Validators.required, this.validDateValidator], [this.yearRangeValidator()]],
        rewardRuleEndDateTime: [null, [Validators.required, this.validDateValidator], [this.yearRangeValidator()]],
        rewardRuleRestrictions: this.fb.array([]),
        activationSchedule: this.fb.array(this.getWeekdaysFullName().map(day => this.fb.group({
          day: [day],
          isActive: [false],
          isDisable: [true],
          startTime: [''],
          endTime: ['']
        })),
          {
            validators: this.atLeastOneEnabledDayActiveValidator.bind(this)
          })
      },
        {
          validators: [this.rewardRuleStartAndEndDateRangeValidator.bind(this)]
        });
      this.rewardRuleOverviewForm.get('isAddRestriction')?.disable();
      this.rewardRuleStartDtTimeConfig.control = this.rewardRuleOverviewForm.get('rewardRuleStartDateTime') as FormControl;
      this.rewardRuleEndDtTimeConfig.control = this.rewardRuleOverviewForm.get('rewardRuleEndDateTime') as FormControl;
      this.ruleNameErrorMessages = {
        required: RewardRuleConstant.RULENAMEREQUIREDERRORMESSAGE,
        maxlength: RewardRuleConstant.RULENAMEMAXLENGTHERRORMESSAGE
      };
      this.propertyErrorMessages = {
        required: 'Property Name is required.'
      };
      this.isEditMode = this.rewardRuleService.isEditOrCopyModeEnable();
      if (this.rewardRuleService.isEditOrCopyModeEnable()) {
        this.propertyProfiles.subscribe((x: any[]) => {
          if (x != undefined && x.length > 0) {
            this.isload = false;
            this.editModeProcessInOverviewForm().then(() => {
             this.initializeCustomValidators();
            });
          }
        })
      }

    }
  }

  addRewardRuleRow() {
    if (this.restrictionRows.length >= 50) return;
    const group = this.createRewardRuleGroup();
    group.valueChanges.subscribe(() => {

      if (
        !this.isAddRestrictionControl.value ||
        this.rewardRuleRestrictions.length <= 1
      ) {
        return;
      }

      this.rewardRuleRestrictions.controls.forEach(ctrl => {

        ctrl.updateValueAndValidity({
          onlySelf: true,
          emitEvent: false
        });

      });

    });


    const startCtrl = group.get('restrictionStartDateTime') as FormControl;
    const endCtrl = group.get('restrictionEndDateTime') as FormControl;
    const startConfig = this.getStartDateConfig(startCtrl);
    const endConfig = this.getEndDateConfig(endCtrl);
    startCtrl.statusChanges.subscribe(() => {
      startCtrl?.markAsDirty();
      startCtrl?.markAsTouched();
      this.updateRestrictionStartDateErrorMsg(startCtrl, startConfig);
    });
    endCtrl.statusChanges.subscribe(() => {
      endCtrl?.markAsDirty();
      endCtrl?.markAsTouched();
      this.updateRestrictionEndDateErrorMsg(endCtrl, endConfig);
    });
    this.restrictionRows.push({
      formGroup: group,
      startConfig,
      endConfig
    });
    this.rewardRuleRestrictions.push(group);
    this.setupOverlapValidation();
    // reset default value after render
    setTimeout(() => {

      group.get('restrictionStartDateTime')?.reset(null, {
        emitEvent: false,
        onlySelf: true
      });
      group.get('restrictionEndDateTime')?.reset(null, {
        emitEvent: false,
        onlySelf: true
      });
      this.setRestrictionMinMaxDates();
      this.disableWeekDaysForRestrictionCalender();
      group.setValidators(
        this.startEndDateValidatorFactory(this.rewardRuleOverviewForm)
      );
      group.updateValueAndValidity();
    });
  }

  createRewardRuleGroup(): FormGroup {
    const group = this.fb.group({
      blackOutId:[null],
      restrictionStartDateTime: [null, [Validators.required, this.validDateValidator], [this.yearRangeValidator()]],
      restrictionEndDateTime: [null, [Validators.required, this.validDateValidator], [this.yearRangeValidator()]]
    },
      {
        validators: [
          this.startEndDateValidatorFactory(this.rewardRuleOverviewForm), // example for start < end
        ]
      });
    return group;
  }

  removeRewardRuleRow(index: number) {
    this.rewardRuleRestrictions.removeAt(index);
    this.restrictionRows.splice(index, 1);
      this.setupOverlapValidation();
  }

  setRestrictionMinMaxDates(): void {
    const parentStart = this.rewardRuleOverviewForm.get('rewardRuleStartDateTime')?.value;
    const parentEnd = this.rewardRuleOverviewForm.get('rewardRuleEndDateTime')?.value;
    if (!parentStart || !parentEnd) return;
    const startDate = new Date(parentStart);
    const endDate = new Date(parentEnd);
    this.restrictionRows.forEach(row => {
      row.startConfig.minDate = startDate;
      row.startConfig.maxDate = endDate;
      row.endConfig.minDate = startDate;
      row.endConfig.maxDate = endDate;
    });
  }

  disableWeekDaysForRestrictionCalender() {
    const disabledDays = this.getActiveDays();
    this.restrictionRows.forEach(row => {
      row.startConfig.disabledWeekdays = disabledDays;
      row.endConfig.disabledWeekdays = disabledDays;
    });
  }

  updateRestrictionStartDateErrorMsg(control: FormControl, config: IDateTimePickerConfig) {
    const errors = control.errors;
    if (!errors) return;
    if (errors['required']) {
      config.customErrorMessage = 'Restriction Start Date & Time is required.';
    } else if (errors['invalidLeapYear']) {
      // Let the shared date-time picker render its built-in leap-year message.
      config.customErrorMessage = undefined;
    } else if (errors['endBeforeStart']) {
      config.customErrorMessage = 'End Date & Time must be after Start Date & Time.';
    } else if (errors['invalidDate']) {
      config.customErrorMessage = 'Invalid date format. Expected: ' + config.dateFormat;
    } else {
      config.customErrorMessage = 'Invalid Date';
    }
  }

  updateRestrictionEndDateErrorMsg(control: FormControl, config: IDateTimePickerConfig) {
    const errors = control.errors;
    if (!errors) return;
    if (errors['required']) {
      config.customErrorMessage = 'Restriction End Date & Time is required.';
    } else if (errors['invalidLeapYear']) {
      // Let the shared date-time picker render its built-in leap-year message.
      config.customErrorMessage = undefined;
    } else if (errors['invalidDate']) {
      config.customErrorMessage = 'Invalid date format. Expected: ' + config.dateFormat;
    } else {
      config.customErrorMessage = 'Invalid Date';
    }
  }

  validDateValidator(control: AbstractControl): ValidationErrors | null {
    const rawValue = control?.value?.value ?? control.value;
    if (!rawValue) return null;
    const regex = /^(\d{2})\/(\d{2})\/(\d{4})\s+\d{1,2}:\d{2}\s+[AP]M$/i;
    const match = rawValue.match(regex);
    if (!match) return { invalidDate: true };

    // Leap-year validation (minimal): ensure Feb 29 is only allowed in leap years.
    const month = Number(match[1]);
    const day = Number(match[2]);
    const year = Number(match[3]);
    if (month === 2 && day === 29) {
      const isLeapYear = (year % 4 === 0 && year % 100 !== 0) || year % 400 === 0;
      if (!isLeapYear) return { invalidLeapYear: true };
    }
    return null;
  }

  yearRangeValidator(): AsyncValidatorFn {
    return (control: AbstractControl) => {
      return new Promise<ValidationErrors | null>((resolve) => {
        setTimeout(() => {
          const rawValue = control?.value?.value ?? control.value;
          if (!rawValue) {
            resolve(null);
            return;
          }
          const match = rawValue.match(/^(\d{2})\/(\d{2})\/(\d{4})/);
          if (!match) {
            resolve(null);
            return;
          }
          const year = parseInt(match[3], 10);
          if (year < 1753) {
            resolve({ minDate: true });
          } else if (year > 9999) {
            resolve({ maxDate: true });
          } else {
            resolve(null);
          }
        }); // no delay needed, just async cycle
      });
    };
  }

  startEndDateValidatorFactory(parentForm: FormGroup) {
    return (group: AbstractControl): ValidationErrors | null => {
      const startControl = group.get('restrictionStartDateTime');
      const endControl = group.get('restrictionEndDateTime');
      if (!startControl || !endControl) return null;

      const startValue = startControl.value?.value ?? startControl.value;
      const endValue = endControl.value?.value ?? endControl.value;
      const startDate = startValue ? new Date(startValue) : null;
      const endDate = endValue ? new Date(endValue) : null;
      if (
        (startDate && isNaN(startDate.getTime())) ||
        (endDate && isNaN(endDate.getTime()))
      ) {
        return null;
      }
      const isStartValid = startControl && startDate && !startControl.errors;
      const isEndValid = endControl && endDate && !endControl.errors;

      const errors: any = {};

      if (isStartValid && !this.isWeekdayAllowed(startDate, parentForm)) {
        errors.startRuleOutsidePeriod = true;
      }

      if (isEndValid && !this.isWeekdayAllowed(endDate, parentForm)) {
        errors.endRuleOutsidePeriod = true;
      }

      if (Object.keys(errors).length > 0) {
        return errors;
      }
      if (!startControl || !endControl || !startDate || !endDate) {
        return null;
      }
      const minDate = new Date(1753, 0, 1, 0, 0);
      const maxDate = new Date(9999, 11, 31, 23, 59);
      if (
        startDate <= minDate ||
        endDate <= minDate ||
        startDate >= maxDate ||
        endDate >= maxDate
      ) {
        return null;
      }
      if (!startControl.errors && !endControl.errors) {
        if (startDate >= endDate) {
          return { endBeforeStart: true };
        }
      }
      const parentStart =
        parentForm?.get('rewardRuleStartDateTime')?.value;
      const parentEnd =
        parentForm?.get('rewardRuleEndDateTime')?.value;
      if (!parentStart || !parentEnd) return null;
      const parentStartDate = new Date(parentStart);
      const parentEndDate = new Date(parentEnd);
      if (isNaN(parentStartDate.getTime()) || isNaN(parentEndDate.getTime())) {
        return null;
      }
      if (!startControl.errors && !endControl.errors) {
        if (startDate < parentStartDate || endDate > parentEndDate) {
          return { outOfParentRange: true };
        }
      }
      return null;
    };
  }

  getStartDateConfig(control: FormControl): IDateTimePickerConfig {
    return {
      id: 'restrictionStartDtTime',
      label: 'Start Date & Time Restriction',
      extraLabel: 'required',
      placeholder: "",
      control: control,
      required: true,
      readonly: false,
      datePickerOnly: false,
      rangeMode: false,
      dateFormat: 'MM/DD/YYYY hh:mm A',
      size: 'medium',
      backgroundColor: 'grey',
      customErrorMessage: 'Restriction Start Date & Time is required.'
    };
  }

  getEndDateConfig(control: FormControl): IDateTimePickerConfig {
    return {
      id: 'restrictionEndDtTime',
      label: 'End Date & Time Restriction',
      extraLabel: 'required',
      placeholder: "",
      control: control,
      required: true,
      readonly: false,
      datePickerOnly: false,
      rangeMode: false,
      dateFormat: 'MM/DD/YYYY hh:mm A',
      size: 'medium',
      backgroundColor: 'grey',
      customErrorMessage: 'Restriction End Date & Time is required.'
    };
  }

  revalidateAllRestrictions(): void {
    const restrictions = this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray;
    restrictions.controls.forEach((ctrl: any) => {
      const startCtrl = ctrl.get('restrictionStartDateTime');
      const endCtrl = ctrl.get('restrictionEndDateTime');
      if (startCtrl) {
        startCtrl.setValidators([
          Validators.required,
          this.validDateValidator.bind(this),
        ]);
        startCtrl.updateValueAndValidity({ onlySelf: true, emitEvent: false });
      }
      if (endCtrl) {
        endCtrl.setValidators([
          Validators.required,
          this.validDateValidator.bind(this),
        ]);
        endCtrl.updateValueAndValidity({ onlySelf: true, emitEvent: false });
      }
      ctrl.setValidators([
        this.startEndDateValidatorFactory(this.rewardRuleOverviewForm), // start < end
      ]);
      ctrl.updateValueAndValidity({ onlySelf: true, emitEvent: false });
    });
    restrictions.updateValueAndValidity({ onlySelf: true, emitEvent: false });
    this.rewardRuleOverviewForm.updateValueAndValidity({ onlySelf: true, emitEvent: false });
  }
  // #endregion

  ngAfterViewInit() {
    setTimeout(() => {
      if (this.isEditMode) return; 
      this.rewardRuleOverviewForm.get('rewardRuleStartDateTime')?.reset(null, {
        emitEvent: false,
        onlySelf: false
      });
      this.rewardRuleOverviewForm.get('rewardRuleEndDateTime')?.reset(null, {
        emitEvent: false,
        onlySelf: false
      });
      this.initializeCustomValidators();
    });
  }

  initializeCustomValidators() {
    this.rewardRuleOverviewForm.get('rewardRuleStartDateTime')?.statusChanges.subscribe((v: any) => {
      this.rewardRuleOverviewForm.get('rewardRuleStartDateTime')?.markAsDirty();
      this.rewardRuleOverviewForm.get('rewardRuleStartDateTime')?.markAsTouched();
      this.updateCustomErrorMsgForRewardRuleStartDtTime();
      this.setRestrictionMinMaxDates();
      this.updateActivationDays();
    });
    this.rewardRuleOverviewForm.get('rewardRuleEndDateTime')?.statusChanges.subscribe((v: any) => {
      this.rewardRuleOverviewForm.get('rewardRuleEndDateTime')?.markAsDirty();
      this.rewardRuleOverviewForm.get('rewardRuleEndDateTime')?.markAsTouched();
      this.updateCustomErrorMsgForRewardRuleEndDtTime();
      this.setRestrictionMinMaxDates();
      this.updateActivationDays();
    });
    this.activationSchedule.valueChanges.subscribe(val => {
      this.disableWeekDaysForRestrictionCalender();
      this.revalidateAllRestrictions();
    });
    this.rewardRuleOverviewForm.get('activationSchedule')?.valueChanges
      .pipe(
        map(() =>
          this.activationSchedule.controls.some(
            (g: any) => {
              return g.get('isActive')?.value === true;
            }
          )
        ),
        distinctUntilChanged()
      )
      .subscribe((hasActiveEnabledDay: any) => {
        const addRestrictionCtrl =
          this.rewardRuleOverviewForm.get('isAddRestriction');
        hasActiveEnabledDay
          ? addRestrictionCtrl?.enable({ emitEvent: false })
          : addRestrictionCtrl?.disable({ emitEvent: false });
        if (!hasActiveEnabledDay) {
          addRestrictionCtrl?.setValue(false);
          this.onCheckboxChange(false);
        }
        else {
          this.setRestrictionMinMaxDates();
          this.disableWeekDaysForRestrictionCalender();
          this.revalidateAllRestrictions();
        }

      });

    this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.valueChanges.subscribe((isChecked: any) => {
      this.addDayWiseSchedule(isChecked);
    });
    this.rewardRuleOverviewForm
      .get('isAddRestriction')
      ?.valueChanges
      .pipe(distinctUntilChanged())
      .subscribe((isChecked: any) => {
        this.onCheckboxChange(isChecked);
        this.setupOverlapValidation();
      });
  }

  updateCustomErrorMsgForRewardRuleStartDtTime() {
    const control = this.rewardRuleStartDtTimeConfig.control;
    const errors = control.errors;
    if (!errors) {
      return;
    }
    if (errors['invalidLeapYear']) {
      // Let SharedUI show its built-in leap-year message.
      this.rewardRuleStartDtTimeConfig.customErrorMessage = undefined;
    }else if (errors['required']) {
      this.rewardRuleStartDtTimeConfig.customErrorMessage = 'Reward Rule Start Date & Time is required.';
    } else if (errors['invalidDate']) {
      this.rewardRuleStartDtTimeConfig.customErrorMessage = 'Invalid date format. Expected: ' + this.rewardRuleStartDtTimeConfig.dateFormat;
    } else if (errors['minDate']) {
      this.rewardRuleStartDtTimeConfig.customErrorMessage = 'Invalid Date';
    } else if (errors['maxDate']) {
      this.rewardRuleStartDtTimeConfig.customErrorMessage = 'Invalid Date';
    } else if (errors['outOfBoundry']) {
      this.rewardRuleStartDtTimeConfig.customErrorMessage = 'Invalid Date';
    }
  }

  updateCustomErrorMsgForRewardRuleEndDtTime() {
    const control = this.rewardRuleEndDtTimeConfig.control;
    const errors = control.errors;
    if (!errors) {
      return;
    }
    if (errors['invalidLeapYear']) {
      // Let SharedUI show its built-in leap-year message.
      this.rewardRuleEndDtTimeConfig.customErrorMessage = undefined;
    }else if (errors['required']) {
      this.rewardRuleEndDtTimeConfig.customErrorMessage = 'Reward Rule End Date & Time is required.';
    } else if (errors['invalidDate']) {
      this.rewardRuleEndDtTimeConfig.customErrorMessage = 'Invalid date format. Expected: ' + this.rewardRuleEndDtTimeConfig.dateFormat;
    } else if (errors['minDate']) {
      this.rewardRuleEndDtTimeConfig.customErrorMessage = 'Invalid Date';
    } else if (errors['maxDate']) {
      this.rewardRuleEndDtTimeConfig.customErrorMessage = 'Invalid Date';
    } else if (errors['outOfBoundry']) {
      this.rewardRuleEndDtTimeConfig.customErrorMessage = 'Invalid Date';
    }
  }

  rewardRuleStartAndEndDateRangeValidator(group: AbstractControl) {
    const startControl = group.get('rewardRuleStartDateTime');
    const endControl = group.get('rewardRuleEndDateTime');
    if (!startControl || !endControl) return null;
    if (!startControl.touched || !startControl.dirty || !endControl.touched || !endControl.dirty) return null;
    // 👉 NEW: Skip if either control already has errors
    if (startControl.errors || endControl.errors) {
      return null;
    }
    const startValue = startControl.value?.value ?? startControl.value;
    const endValue = endControl.value?.value ?? endControl.value;
    // 1️⃣ Values must exist
    if (!startValue || !endValue) return null;
    const startDate = new Date(startValue);
    const endDate = new Date(endValue);
    if (isNaN(startDate.getTime()) || isNaN(endDate.getTime())) {
      return null;
    }
    if (startDate >= endDate) {
      return { dateRangeInvalid: true };
    }
    return null;
  }

  // #region Activation Schedule Section
  getWeekdays() {
    return ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
  }

  private getWeekdayName(date: Date): string {
    return date.toLocaleDateString('en-US', { weekday: 'long' });
  }

  private isWeekdayAllowed(date: Date, parentForm: FormGroup): boolean {
    const dayName = this.getWeekdayName(date);
    const schedule = parentForm.get('activationSchedule') as FormArray;
    const dayControl = schedule.controls.find(
      (c: any) => c.get('day')!.value === dayName
    );
    return !!dayControl && dayControl.get('isActive')!.value === true;
  }

  atLeastOneEnabledDayActiveValidator(control: AbstractControl): { [key: string]: any } | null {
    const formArray = control as FormArray;
    const hasActiveEnabledDay = formArray.controls.some((group: any) =>
      group.get('isActive')?.value === true
    );
    return hasActiveEnabledDay ? null : { noDayActive: true };
  }

  timeRangeValidator(group: AbstractControl) {
    const start = this.convertTo24HourFormat(group.get('startTime')?.value);
    const end = this.convertTo24HourFormat(group.get('endTime')?.value);
    if (!start || !end) return null;
    const [startHour, startMin] = start.split(':').map(Number);
    const [endHour, endMin] = end.split(':').map(Number);
    const startTotalMinutes = startHour * 60 + startMin;
    const endTotalMinutes = endHour * 60 + endMin;
    if (startTotalMinutes >= endTotalMinutes) {
      return { timeRangeInvalid: true };
    }
    return null;
  }

  getWeekdaysFullName() {
    return ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
  }

  selectAll(event: any) {
    this.isAllSelected = event;
    if (this.isAllSelected) {
      this.activationSchedule.controls.forEach((x: any) => {
        if (!x.get('isDisable')?.value) {
          x.get('isActive')?.setValue(true);
          if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
            x.get('startTime')?.setValue(this.startTimeDefaultValue);
            x.get('endTime')?.setValue(this.endTimeDefaultValue);
            this.setValidatorForActivationStartEndTime(x as FormControl);
          } else {
            x.get('startTime')?.setValue("");
            x.get('endTime')?.setValue("");
            this.clearValidatorForActivationStartEndTime(x as FormControl);
          }
          this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
        }
      })
    } else {
      this.activationSchedule.controls.forEach((x: any) => {
        if (!x.get('isDisable')?.value) {
          x.get('isActive')?.setValue(false);
          x.get('startTime')?.setValue("");
          x.get('endTime')?.setValue("");
          this.clearValidatorForActivationStartEndTime(x as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
        }
      })
    }
    this.rewardRuleOverviewForm.get('activationSchedule')?.markAsTouched();
    this.rewardRuleOverviewForm.get('activationSchedule')?.markAsDirty();
  }

  addDayWiseSchedule(isAddDayWiseScheduleChecked: boolean) {
    if (!isAddDayWiseScheduleChecked) {
      this.activationSchedule.controls.forEach((x: any) => {
        x.get("startTime")?.setValue("");
        x.get("endTime")?.setValue("");
        this.clearValidatorForActivationStartEndTime(x as FormControl);
        this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
      })
    } else {
      this.activationSchedule.controls.forEach((x: any) => {
        x.get("startTime")?.setValue(this.startTimeDefaultValue);
        x.get("endTime")?.setValue(this.endTimeDefaultValue);
        this.setValidatorForActivationStartEndTime(x as FormControl);
        this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
      })
    }
  }

  setValidatorForActivationStartEndTime(control: FormControl) {
    control?.setValidators([this.timeRangeValidator.bind(this)]);
    control?.get('startTime')?.setValidators(Validators.required);
    control?.get('endTime')?.setValidators(Validators.required);
  }

  clearValidatorForActivationStartEndTime(control: FormControl) {
    control?.clearValidators();
    control?.get('startTime')?.clearValidators();
    control?.get('endTime')?.clearValidators();
  }

  updateValueAndValidityForActivationStartEndTime(control: FormControl) {
    control?.updateValueAndValidity();
    control?.get('startTime')?.updateValueAndValidity();
    control?.get('endTime')?.updateValueAndValidity();
  }

  toggleDayActive(index: number) {
    this.activationSchedule.controls[index].get('isActive')?.setValue(!this.activationSchedule.controls[index].get('isActive')?.value);
    this.rewardRuleOverviewForm.get('activationSchedule')?.markAsTouched();
    if (!this.activationSchedule.controls[index].get('isActive')?.value) {
      this.isAllSelected = false;
      this.activationSchedule.controls[index]?.get('startTime')?.setValue("");
      this.activationSchedule.controls[index]?.get('endTime')?.setValue("");
      this.clearValidatorForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
    }
    if (this.activationSchedule.controls[index].get('isActive')?.value) {
      if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
        this.activationSchedule.controls[index]?.get('startTime')?.setValue(this.startTimeDefaultValue);
        this.activationSchedule.controls[index]?.get('endTime')?.setValue(this.endTimeDefaultValue);
        this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
      } else {
        this.activationSchedule.controls[index]?.get('startTime')?.setValue("");
        this.activationSchedule.controls[index]?.get('endTime')?.setValue("");
        this.clearValidatorForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
      }
    } else {
      this.clearValidatorForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
    }
    this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
    this.rewardRuleOverviewForm.get('activationSchedule')?.markAsTouched();
    this.rewardRuleOverviewForm.get('activationSchedule')?.markAsDirty();
    const allActive = this.activationSchedule.controls.every(
      (ctrl: any) => (ctrl as FormGroup).get('isActive')?.value === true
    );
    this.isAllSelected = allActive;
    this.activationSchedule.updateValueAndValidity({ emitEvent: true });
  }

  atLeastOneDaySelected() {
    const hasActiveEnabledDay = this.activationSchedule.controls.some((group: any) =>
      group.get('isActive')?.value === true
    );
    return hasActiveEnabledDay;
  }

  private resetActivationDays(): void {
    const weekDays = this.rewardRuleOverviewForm.get('activationSchedule') as FormArray;
    if (!weekDays) return;
    weekDays.controls.forEach((dayGroup: AbstractControl) => {
      dayGroup.get('isDisable')?.setValue(true);
      dayGroup.get('isActive')?.setValue(false);
      dayGroup.get('startTime')?.setValue('');
      dayGroup.get('endTime')?.setValue('');
      this.clearValidatorForActivationStartEndTime(dayGroup as FormControl);
      this.updateValueAndValidityForActivationStartEndTime(dayGroup as FormControl);
    });
    this.isAllSelected = false;
  }

  updateActivationDays() {
    if (this.isEditDataBindingInProgress) return;
    const startControl = this.rewardRuleOverviewForm.get('rewardRuleStartDateTime');
    const endControl = this.rewardRuleOverviewForm.get('rewardRuleEndDateTime');
    if (!startControl || !endControl) {
      this.resetActivationDays();
      return;
    }
    if (startControl.invalid || endControl.invalid) {
      this.resetActivationDays();
      return;
    }
    if (this.rewardRuleOverviewForm.hasError('daterangeinvalid')) {
      this.resetActivationDays();
      return;
    }
    const startValue = startControl.value?.value ?? startControl.value;
    const endValue = endControl.value?.value ?? endControl.value;
    if (!startValue || !endValue) {
      this.resetActivationDays();
      return;
    }
    const startDate = new Date(startValue);
    const endDate = new Date(endValue);
    if (isNaN(startDate.getTime()) || isNaN(endDate.getTime())) {
      this.resetActivationDays();
      return;
    }
    const minDate = this.rewardRuleStartDtTimeConfig.minDate;
    const maxDate = this.rewardRuleStartDtTimeConfig.maxDate;
    if (
      (minDate && (startDate.getTime() === minDate.getTime() || endDate.getTime() === minDate.getTime())) ||
      (maxDate && (startDate.getTime() === maxDate.getTime() || endDate.getTime() === maxDate.getTime()))
    ) {
      this.resetActivationDays();
      return;
    }
    if (startDate > endDate) {
      this.resetActivationDays();
      return;
    }
    const startDt = new Date(startDate.getFullYear(), startDate.getMonth(), startDate.getDate());
    const endDt = new Date(endDate.getFullYear(), endDate.getMonth(), endDate.getDate());
    const daysInRange = new Set<number>();
    for (let d = new Date(startDt); d <= endDt; d.setDate(d.getDate() + 1)) {
      daysInRange.add(d.getDay());
    }
    const weekDays = this.rewardRuleOverviewForm.get('activationSchedule') as FormArray;
    weekDays.controls.forEach((dayGroup: AbstractControl) => {
      const weekdayName = dayGroup.get('day')?.value;
      const weekdayIndex = this.getWeekdayIndex(weekdayName);
      if (daysInRange.has(weekdayIndex)) {
        dayGroup.get('isDisable')?.setValue(false);
        dayGroup.get('isActive')?.setValue(true);
        if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
          dayGroup.get('startTime')?.setValue(dayGroup.get('startTime')?.value || this.startTimeDefaultValue);
          dayGroup.get('endTime')?.setValue(dayGroup.get('endTime')?.value || this.endTimeDefaultValue);
          this.setValidatorForActivationStartEndTime(dayGroup as FormControl);
        } else {
          dayGroup.get('startTime')?.setValue('');
          dayGroup.get('endTime')?.setValue('');
          this.clearValidatorForActivationStartEndTime(dayGroup as FormControl);
        }
      } else {
        dayGroup.get('isDisable')?.setValue(true);
        dayGroup.get('isActive')?.setValue(false);
        dayGroup.get('startTime')?.setValue('');
        dayGroup.get('endTime')?.setValue('');
        this.clearValidatorForActivationStartEndTime(dayGroup as FormControl);
      }
      this.updateValueAndValidityForActivationStartEndTime(dayGroup as FormControl);
    });
    this.getAllSelectedValue();
  }

  getWeekdayIndex(day: string): number {
    const days = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
    return days.indexOf(day);
  }

  getAllSelectedValue() {
    const weekDays = this.rewardRuleOverviewForm.get('activationSchedule') as FormArray;
    if (weekDays.controls.filter((dayGroup: AbstractControl) => dayGroup.get('isActive')?.value == true)?.length == 7) {
      this.isAllSelected = true;
    } else
      this.isAllSelected = false;
  }

  isDisableSelectAll(): boolean {
    const weekDays = this.rewardRuleOverviewForm.get('activationSchedule') as FormArray;
    if (weekDays.controls.filter((dayGroup: AbstractControl) => dayGroup.get('isDisable')?.value == false)?.length == 7) {
      return false;
    } else
      return true;
  }

  getActiveDays(): number[] {
    var activeDays: number[] = [];
    this.activationSchedule.controls.forEach((x: any) => {
      if (!x.get('isActive')?.value) {
        activeDays.push(this.getWeekdayIndex(x.get('day')?.value));
      }
    })
    return activeDays;
  }

  getProperties() {
    let urlname: string = `${environment.web_api_url}${environment.web_propertyeapi_url}propertyinfo`;
    this.propertyProfiles = this.rewardRuleService.GetAllProperty(urlname).pipe(
      map((res: Properties) => {
        const first = res;
        return first?.result?.single ?? [];
      }),
      catchError(err => {
        return of([]);
      })
    );
    this.propertyProfiles.forEach(x => {
      x.forEach(y => {
        const isUniverseValues = y.extensions?.filter(item => item.name === this.isUniverseValue)?.map(item => item.value);
        const isUniverse: boolean = Boolean(isUniverseValues?.[0]);
        if (!isUniverse)
          this.properties?.push({ label: y.propertyProfile.propertyName, value: y.propertyProfile.propertyName });
      })
      this.properties = this.properties.sort((a, b) =>
        a.label.toLowerCase().localeCompare(b.label.toLowerCase())
      );
    })
  }

  setRewardRuleStartDate(value: any) {
    this.rewardRuleOverviewForm.controls['rewardRuleStartDateTime'].setValue(this.datePipe.transform(value, RewardRuleConstant.DATETIMEFORMAT), { emitEvent: false });
  }
  setRewardRuleEndDate(value: any) {
    this.rewardRuleOverviewForm.controls['rewardRuleEndDateTime'].setValue(this.datePipe.transform(value, RewardRuleConstant.DATETIMEFORMAT), { emitEvent: false });
  }
  onSubmit(isFromCancelButton: boolean = false) {
    this.rewardRuleOverviewForm.markAllAsTouched();
    if (this.rewardRuleOverviewForm.valid) {
      this.saveRewardRule(isFromCancelButton);
    }
  }

  saveRewardRule(isFromCancelButton: boolean = false) {
    var rewardRuleObj: RewardRule = {} as RewardRule;

    var activationSchedule: ActivationSchedule[] = [] as ActivationSchedule[];
    this.activationSchedule.controls.forEach(x => {
      if (x.get("isActive")?.value) {
        var activationScheduleObj: ActivationSchedule = {} as ActivationSchedule;
        activationScheduleObj.day = x.get("day")?.value;
        if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
          activationScheduleObj.startTime = this.convertTo24HourFormat(x.get("startTime")?.value);
          activationScheduleObj.endTime = this.convertTo24HourFormat(x.get("endTime")?.value);
        } else {
          activationScheduleObj.startTime = "";
          activationScheduleObj.endTime = "";
        }
        activationSchedule.push(activationScheduleObj);
      }
    })

    var restrictionSchedule: RewardRuleRestriction[] = [] as RewardRuleRestriction[];
    if (this.rewardRuleOverviewForm.get('isAddRestriction')?.value) {
      const slots = this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray;
      slots.controls.forEach(slot => {
        var restrictionScheduleeObj: RewardRuleRestriction = {} as RewardRuleRestriction;
        restrictionScheduleeObj.ruleBlackOutId = slot.get("blackOutId")?.value;
        restrictionScheduleeObj.restrictionStartDateTime = this.datePipe.transform(slot.get("restrictionStartDateTime")?.value?.value ?? slot.get("restrictionStartDateTime")?.value, 'yyyy-MM-ddTHH:mm') ?? "";
        restrictionScheduleeObj.restrictionEndDateTime = this.datePipe.transform(slot.get("restrictionEndDateTime")?.value?.value ?? slot.get("restrictionEndDateTime")?.value, 'yyyy-MM-ddTHH:mm') ?? "";
        restrictionSchedule.push(restrictionScheduleeObj);
      });
    }

    rewardRuleObj.ruleName = (this.rewardRuleOverviewForm.controls['ruleName'].value).trim();
    rewardRuleObj.properties = this.rewardRuleOverviewForm.controls['corprop'].value;
    rewardRuleObj.rewardRuleStartDateTime = this.datePipe.transform(this.rewardRuleOverviewForm.controls['rewardRuleStartDateTime'].value, 'yyyy-MM-ddTHH:mm') ?? "";
    rewardRuleObj.rewardRuleEndDateTime = this.datePipe.transform(this.rewardRuleOverviewForm.controls['rewardRuleEndDateTime'].value, 'yyyy-MM-ddTHH:mm') ?? "";
    rewardRuleObj.activationSchedule = activationSchedule;
    rewardRuleObj.rewardRuleRestrictions = restrictionSchedule;
    if (this.ruleId <= 0 && !this.rewardRuleService.isEditOrCopyModeEnable()) {

      rewardRuleObj.extensions = [
        { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
        { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
        { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: RewardRuleConstant.DRAFT }
      ]
      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
      this.rewardRuleService.postRewardRule(urlname, rewardRuleObj).pipe(
        catchError((error) => {
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: RewardRuleResponse) => {
          this.rewardRuleOverviewForm.markAsPristine();
          this.rewardRuleOverviewForm.markAsUntouched();
          this.rewardRuleOverviewForm.updateValueAndValidity();
          rewardRuleObj.ruleId = res?.result?.single[0]?.right.ruleId;
          this.ruleId = rewardRuleObj.ruleId;
        /*  ----------------------------------------------------------*/
          if (res?.result?.single[0]?.right.rewardRuleRestrictions != undefined && res?.result?.single[0]?.right.rewardRuleRestrictions != null && res?.result?.single[0]?.right.rewardRuleRestrictions.length > 0) {
            this.setRestrictionData(res?.result?.single[0]?.right.rewardRuleRestrictions);
          }
       /*  ----------------------------------------------------------*/
          if (isFromCancelButton)
            this.router.navigate(['/rewardrulelist']);
          else
            this.saveOverview.emit(res?.result?.single[0]?.right);
        },
        error: (err: any) => {
          if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
            if (err.error.errors?.length > 0) {
              this.errorSnackbarConfig.message = err.error.errors[0].detail;
            }
          }
          (document.querySelector('#error-snackbar-wrapper button') as HTMLElement)?.click();
        }
      });
    }
    else {
      let { ruleid, rulestatus }: { ruleid: number; rulestatus: string; } = this.getRuleIdAndStatus();
      const runAsync = async () => {
        let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;      
        
        const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
        const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
          error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
            this.authService.signout() : this.showLoader = false; null;
        });
        if (getallResponse.result.single != undefined) {
          this.editResponseData = {} as RewardRule
          this.editResponseData = getallResponse.result.single;
          this.editResponseData.ruleStatus = rulestatus;
          if (this.editResponseData.reward != null) {
            switch (this.editResponseData.reward.rewardType) {
              case RewardRuleConstant.BUCKETEARNING:
                this.editResponseData.reward.rewardType = EnumRewardType.BucketEarning;
                break;
              case RewardRuleConstant.PERIODICAWARD:
                this.editResponseData.reward.rewardType = EnumRewardType.PeriodicAward;
                break;
              case RewardRuleConstant.MULTIPLIER:
                this.editResponseData.reward.rewardType = EnumRewardType.Multiplier;
                break;
            }
          }
        }
      };
      runAsync().then(x => {       
        rewardRuleObj.ruleId = this.editResponseData.ruleId;
        rewardRuleObj.playerEligibility = this.editResponseData.playerEligibility;
        rewardRuleObj.criteria = this.editResponseData.criteria;
        rewardRuleObj.reward = this.editResponseData.reward;
        rewardRuleObj.extensions = [
          { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
          { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
          { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: this.editResponseData.ruleStatus }
        ]
        let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${rewardRuleObj.ruleId}`;
        this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
          catchError((error) => {
            return throwError(() => error);
          })
        ).subscribe({
          next: (res: RewardRuleResponse) => {
            this.rewardRuleOverviewForm.markAsPristine();
            this.rewardRuleOverviewForm.markAsUntouched();
            this.rewardRuleOverviewForm.updateValueAndValidity();
            if (isFromCancelButton)
              this.router.navigate(['/rewardrulelist']);
            else
              this.saveOverview.emit(res?.result?.single[0]?.right);
          },
          error: (err: any) => {
            if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
              this.authService.signout();
            }
            else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
              if (err.error.errors?.length > 0) {
                this.errorSnackbarConfig.message = err.error.errors[0].detail;
              }
            }
            (document.querySelector('#error-snackbar-wrapper button') as HTMLElement)?.click();
          }
        });
      });
    }
  }

  private getRuleIdAndStatus() {
    let ruleid: number;
    let ruleDetails: any;
    let rulestatus: string;

    if (this.ruleId != undefined && this.ruleId != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
      ruleid = this.ruleId;
      rulestatus = RewardRuleConstant.DRAFT;
    }
    else {
      ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromSessionStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]));
      ruleid = ruleDetails.ruleId;
      rulestatus = ruleDetails.ruleStatus;
    }
    return { ruleid, rulestatus };
  }
  isEmptyValue(value: any): boolean {
    return value === null || value === undefined || (typeof value === 'string' && value.trim() === '');
  }

  overviewCancelConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.router.navigate(['/rewardrulelist']);
        break;
      case this.cancelButtonPopUpLabel == undefined ? 'Save as Draft' : this.cancelButtonPopUpLabel:
        this.onSubmit(true);
        break;
    }
  }

  public checkDirtyAndConfirmNavigation() {
    if (this.rewardRuleOverviewForm.dirty) {
      (document.querySelector('#overview-back-button-modal button') as HTMLElement).click();
      this.isStepperClick=true;
      this.confirmNavigation.emit(false);
      return false;
    } else {      
      this.confirmNavigation.emit(true);
      return true;
    }
  }

   proceedConfirmation(value: any) {
     switch (value?.Action?.actionType) {
      case '':
        this.savedAfterPopup.emit({ saved: false });
        break;
       case "dontSave":   
        this.editModeProcessInOverviewForm().then(x=>{
          this.proceedWithDontsave.emit({backCall:false});
        })  
        break;
       case 'save':
        if(this.rewardRuleOverviewForm.invalid)
        {
          this.onSubmit();   
          this.savedAfterPopup.emit({ saved: false, isvalid: 'invalid' });
        }
        else
        {
          this.onSubmit()    
          this.savedAfterPopup.emit({ saved: true });    
        }
        break;
        case '':
        this.savedAfterPopup.emit({ saved: false });
        break;
    }
  }

  cancelFromOverview() {
    (document.querySelector('#overview-cancel-button-modal button') as HTMLElement).click();
  }


  handleFooterClick(event: IFooterEvent) {
    switch (event?.button?.actionType) {
      case 'overview-submit':
        this.onSubmit();
        break;
      case 'overview-cancel':
        this.cancelFromOverview();
        break;
    }
  }


  async editModeProcessInOverviewForm() {
    this.isEditDataBindingInProgress = true;
    try {
      let ruleid: number;
      let ruleDetails: any;
      let rulestatus: string;

      if (this.ruleId != undefined && this.ruleId != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
        ruleid = this.ruleId;
        rulestatus = RewardRuleConstant.DRAFT;
      }
      else {
        ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromSessionStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
        ruleid = ruleDetails.ruleId;
        rulestatus = ruleDetails.ruleStatus;
      } 

      this.showLoader = true;      
      let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
      const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
      const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
        error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
        this.authService.signout() : this.showLoader = false; null;
      });

      if (getallResponse.result.single != undefined) {
        this.editResponseData={} as RewardRule
        this.editResponseData = getallResponse.result.single;
        this.editResponseData.ruleStatus = rulestatus;
        if (this.editResponseData.reward != null) {
          switch (this.editResponseData.reward.rewardType) {
            case RewardRuleConstant.BUCKETEARNING:
              this.editResponseData.reward.rewardType = EnumRewardType.BucketEarning;
              break;
            case RewardRuleConstant.PERIODICAWARD:
              this.editResponseData.reward.rewardType = EnumRewardType.PeriodicAward;
              break;
            case RewardRuleConstant.MULTIPLIER:
              this.editResponseData.reward.rewardType = EnumRewardType.Multiplier;
              break;
          }
        }
        if (this.overviewCancelPopupModelConfig.buttons != undefined) {
          this.overviewCancelPopupModelConfig.buttons[0].label = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
          this.cancelButtonPopUpLabel = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
        }

        let output: any[] = []
        for (let index = 0; index < this.editResponseData.properties[0].split(',').length; index++) {
          const element = this.editResponseData.properties[0].split(',')[index];
          output.push(element.trim())
        }
        this.rewardRuleOverviewForm.get('corprop')?.setValue(output);
        this.rewardRuleOverviewForm.get('ruleName')?.setValue(this.editResponseData.ruleName);
        this.setRewardRuleStartDate(this.editResponseData.rewardRuleStartDateTime)
        this.setRewardRuleEndDate(this.editResponseData.rewardRuleEndDateTime)
        //------------------set daily scheduling---------------------------
        const activationSchedule = this.activationSchedule;
        this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.setValue(false);
        const startDate = new Date(this.rewardRuleOverviewForm.controls['rewardRuleStartDateTime']?.value);
        const endDate = new Date(this.rewardRuleOverviewForm.controls['rewardRuleEndDateTime']?.value);
        const startDt = new Date(startDate.getFullYear(), startDate.getMonth(), startDate.getDate());
        const endDt = new Date(endDate.getFullYear(), endDate.getMonth(), endDate.getDate());
        const daysInRange = new Set<number>();
        for (let d = new Date(startDt); d <= endDt; d.setDate(d.getDate() + 1)) {
          daysInRange.add(d.getDay());
        }
        const weekDays = this.rewardRuleOverviewForm.get('activationSchedule') as FormArray;
        weekDays.controls.forEach((dayGroup: AbstractControl) => {
          const weekdayName = dayGroup.get('day')?.value;
          const weekdayIndex = this.getWeekdayIndex(weekdayName);
          if (daysInRange.has(weekdayIndex)) {
            dayGroup.get('isDisable')?.setValue(false);
          } else {
            dayGroup.get('isDisable')?.setValue(true);
          }
          this.updateValueAndValidityForActivationStartEndTime(dayGroup as FormControl);
        });

        for (let index = 0; index < activationSchedule.controls.length; index++) {
          const element = activationSchedule.controls[index];
          let dayvalue: any = element.get('day')?.value;
          let result = this.editResponseData.activationSchedule.filter(x => x.day === dayvalue)
          if (result != undefined && result.length > 0) {
            if (!this.isEmptyValue(result[0].startTime) && !this.isEmptyValue(result[0].endTime)) {
              element.get('isActive')?.setValue(false);
              this.toggleDayActive(index);
              element.get('endTime')?.setValue(this.convertToAmPm(result[0].endTime.slice(0, 5)))
              element.get('startTime')?.setValue(this.convertToAmPm(result[0].startTime.slice(0, 5)))
              this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.setValue(true);
            }
            else {
              element.get('isActive')?.setValue(false);
              this.toggleDayActive(index);
            }
          }
          else {
            element.get('isActive')?.setValue(true);
            this.toggleDayActive(index);
          }
        }
        if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
          for (let index = 0; index < activationSchedule.controls.length; index++) {
            const element = activationSchedule.controls[index];
            const start = element.get('startTime')?.value;
            const end = element.get('endTime')?.value;
            if (!start || !end) {
              element.get('startTime')?.setValue(this.startTimeDefaultValue);
              element.get('endTime')?.setValue(this.endTimeDefaultValue);
            }
            this.setValidatorForActivationStartEndTime(element as FormControl);
          }
        }

        if (this.atLeastOneDaySelected()) {
          this.rewardRuleOverviewForm.get('isAddRestriction')?.enable();
        }
        if (this.editResponseData.rewardRuleRestrictions != undefined && this.editResponseData.rewardRuleRestrictions != null && this.editResponseData.rewardRuleRestrictions.length > 0) { 
          this.rewardRuleOverviewForm.get('isAddRestriction')?.setValue(true);
          this.rewardRuleOverviewForm.get('isAddRestriction')?.enable();
          this.setRestrictionData(this.editResponseData.rewardRuleRestrictions);
        }
        this.showLoader = false;
        setTimeout(() => {
          this.rewardRuleOverviewForm.markAsPristine();
          this.rewardRuleOverviewForm.markAsUntouched();
          this.rewardRuleOverviewForm.updateValueAndValidity({ emitEvent: false });
          this.activationSchedule
          this.isEditDataBindingInProgress = false; 
        }, 0);
      }
    }
    catch (error) {
      if (this.authService.isAuthenticated()) {
        this.showLoader = false;
        this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
        (document.querySelector('#error-snackbar-wrapper button') as HTMLElement)?.click();
      }
    }
  }

  setRestrictionData(data: any[]) {
    this.rewardRuleRestrictions.clear();
    this.restrictionRows = [];

    data.forEach(item => {
      const group = this.createRewardRuleGroup();

      const blackOutIdCtrl = group.get('blackOutId') as FormControl;
      const startCtrl = group.get('restrictionStartDateTime') as FormControl;
      const endCtrl = group.get('restrictionEndDateTime') as FormControl;

      const startConfig = this.getStartDateConfig(startCtrl);
      const endConfig = this.getEndDateConfig(endCtrl);

      // ✅ VALUE SET
      startCtrl.setValue(this.datePipe.transform(item.restrictionStartDateTime, RewardRuleConstant.DATETIMEFORMAT));
      endCtrl.setValue(this.datePipe.transform(item.restrictionEndDateTime, RewardRuleConstant.DATETIMEFORMAT));
      blackOutIdCtrl.setValue(item.ruleBlackOutId);

      this.restrictionRows.push({
        formGroup: group,
        startConfig,
        endConfig
      });

      this.rewardRuleRestrictions.push(group);
    });

    setTimeout(() => {
      this.setRestrictionMinMaxDates();
      this.disableWeekDaysForRestrictionCalender();
    });
  }

  convertToAmPm(time: string): string {
    if (!time) return '';

    if (time.includes('AM') || time.includes('PM')) {
      return time;
    }

    let [hours, minutes] = time.split(':').map(Number);

    const modifier = hours >= 12 ? 'PM' : 'AM';

    hours = hours % 12;
    hours = hours === 0 ? 12 : hours;

    const hh = hours.toString().padStart(2, '0');
    const mm = minutes.toString().padStart(2, '0');

    return `${hh}:${mm} ${modifier}`;
  }

  convertTo24HourFormat(time: string): string {
    if (!time) return '';

    if (!time.includes('AM') && !time.includes('PM')) {
      return time;
    }

    const [timePart, modifier] = time.split(' ');
    let [hours, minutes] = timePart.split(':').map(Number);

    if (modifier?.toUpperCase() === 'PM' && hours < 12) hours += 12;
    if (modifier?.toUpperCase() === 'AM' && hours === 12) hours = 0;

    return `${hours.toString().padStart(2, '0')}:${minutes.toString().padStart(2, '0')}`;
  }

  private setupOverlapValidation(): void {
    const restrictions = this.rewardRuleRestrictions;
    if (!this.isAddRestrictionControl.value) {
      restrictions.controls.forEach(ctrl => {
        ctrl.clearValidators();
        ctrl.setValidators([
          this.startEndDateValidatorFactory(this.rewardRuleOverviewForm)
        ]);
        ctrl.updateValueAndValidity({
          emitEvent: false
        });
      });
      return;
    }

    if (restrictions.length <= 1) {
      restrictions.controls.forEach(ctrl => {
        ctrl.clearValidators();
        ctrl.setValidators([
          this.startEndDateValidatorFactory(this.rewardRuleOverviewForm)
        ]);
        ctrl.updateValueAndValidity({
          emitEvent: false
        });
      });
      return;
    }

    restrictions.controls.forEach(ctrl => {
      ctrl.clearValidators();
      ctrl.setValidators([
        this.startEndDateValidatorFactory(this.rewardRuleOverviewForm),
        this.dateTimeOverlapValidator.bind(this)
      ]);
      ctrl.updateValueAndValidity({
        emitEvent: false
      });
    });
  }

  dateTimeOverlapValidator(group: AbstractControl): ValidationErrors | null {
    if (!this.isAddRestrictionControl.value) {
      return null;
    }
    if (this.rewardRuleRestrictions.length <= 1) {
      return null;
    }
    const index = this.rewardRuleRestrictions.controls.indexOf(group as FormGroup);
    const currentStart = group.get('restrictionStartDateTime')?.value
    const currentEnd = group.get('restrictionEndDateTime')?.value
    if (!currentStart || !currentEnd) {
      return null;
    }
    for (let i = 0; i < this.rewardRuleRestrictions.length; i++) {
      if (i === index) continue;
      const other = this.rewardRuleRestrictions.at(i);
      const otherStart = other.get('restrictionStartDateTime')?.value
      const otherEnd = other.get('restrictionEndDateTime')?.value
      if (!otherStart || !otherEnd) {
        continue;
      }
      const overlap =
        currentStart < otherEnd &&
        currentEnd > otherStart;

      if (overlap) {
        return {
          overlapWithAnother: true
        };
      }
    }
    return null;
  }
}
interface RestrictionRows {
  formGroup: FormGroup;
  startConfig: IDateTimePickerConfig;
  endConfig: IDateTimePickerConfig;
}
