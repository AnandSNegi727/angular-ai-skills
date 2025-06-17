import { Component, EventEmitter, OnInit, Output, ViewEncapsulation } from '@angular/core';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { AbstractControl, FormArray, FormBuilder, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { CombinedDateFilter, IDatePickerConfig } from '@aristocrat/components/atoms/date-picker';
import { DatePipe } from '@angular/common';
import { ActivationSchedule, Properties, PropertySingle, RewardRule, RewardRuleResponse, RewardRuleRestriction } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { Observable, catchError, map, of, throwError } from 'rxjs';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { Router } from '@angular/router';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';

@Component({
  selector: 'app-rewardruleform',
  templateUrl: './rewardruleform.component.html',
  styleUrls: ['./rewardruleform.component.css'],
  providers: [RewardRuleHelper, DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardruleformComponent implements OnInit {
  @Output() saveOverview = new EventEmitter<RewardRule>();
  ruleId: number = 0;
  errorSnackbarConfig = {
    type: "error",
    message: "Something went wrong.",
    buttonText: "",
    hideAfter: 4000,
  };
  propertyProfiles: Observable<PropertySingle[]>;
  weekdaysBetween: string[];
  isAllSelected: boolean = false;
  isAddDayWiseSchedule: boolean = false;
  isAddRestriction: boolean = false;
  disableSelectAllCheckbox: boolean = true;
  checkboxLabel: string = "Select All";
  scheduleLabel: string = "Add Daily Schedule";
  restrictLabel: string = "Add Restriction Period";
  inputConfig: IInputFieldConfig = {
    id: "inputField",
    size: "large",
    disabled: false,
    showError: false,
    control: new FormControl(),
  }
  originalProperties: any[];
  dropdownConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    showSelectAll: true,
    showSearchInput:true,
    placeholder: "Select Properties",
    dropdownControl: new FormControl(),
    multiple: true,
    showSearch: true,
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: []
  }
  rewardRuleStartDtConfig: IDatePickerConfig = {
    isDefaultValueBlank: true,
    id: "datepicker",
    placeholder: "Select",
    dateFormat: "MM/DD/YYYY",
    control: new FormControl()
  }
  rewardRuleEndDtConfig: IDatePickerConfig = {
    isDefaultValueBlank: true,
    id: "datepicker",
    placeholder: "Select",
    dateFormat: "MM/DD/YYYY",
    control: new FormControl()
  }
  rewardRuleOverviewForm: FormGroup;
  restriction1StartDtConfig: IDatePickerConfig;
  restriction1EndDtConfig: IDatePickerConfig;
  restriction2StartDtConfig: IDatePickerConfig;
  restriction2EndDtConfig: IDatePickerConfig;
  restriction3StartDtConfig: IDatePickerConfig;
  restriction3EndDtConfig: IDatePickerConfig;
  restriction4StartDtConfig: IDatePickerConfig;
  restriction4EndDtConfig: IDatePickerConfig;
  restriction5StartDtConfig: IDatePickerConfig;
  restriction5EndDtConfig: IDatePickerConfig;
  restriction6StartDtConfig: IDatePickerConfig;
  restriction6EndDtConfig: IDatePickerConfig;
  restriction7StartDtConfig: IDatePickerConfig;
  restriction7EndDtConfig: IDatePickerConfig;
  restriction8StartDtConfig: IDatePickerConfig;
  restriction8EndDtConfig: IDatePickerConfig;
  restriction9StartDtConfig: IDatePickerConfig;
  restriction9EndDtConfig: IDatePickerConfig;
  restriction10StartDtConfig: IDatePickerConfig;
  restriction10EndDtConfig: IDatePickerConfig;
  maxLength: number = 150;
  visibleRestrictionRows: boolean[] = [false, false, false, false, false, false, false, false, false, false];
  enabledDays: string[] = [];
  buildRulePermission: boolean;
  ruleName: FormControl;
  overviewCancelPopupModelConfig: IPopUpDialogData = {
    crossIcon: true,
    popupTitleIcon: "at-popup-danger",
    title: "Are you sure you want to cancel?",
    body: "All your progress will be lost.",
    buttons: [
      {
        label: "Yes",
        disabled: false,
        color: "primary",
        show: true,
        actionType: "cancel",
        id: "cancel",
        type: "primary",
        size: "medium"
      }, {
        label: "Save as Draft",
        disabled: false,
        color: "primary",
        show: true,
        actionType: "saveasdraft",
        id: "saveasdraft",
        type: "primary",
        size: "medium"
      }
    ],
    mobileButtonAlignment: "horizontal",
    projectedContent: false,
    popUpType: "Message"
  }
  isBuildRewardRulePermission: boolean = false;
  footerConfig: IFooter =
    {
      buttons: [
        {
          label: "Cancel",
          ariaLabel: "Cancel Form",
          disabled: false,
          color: "secondary",
          show: true,
          actionType: "overview-cancel",
          form: "myForm",
          id: "overview-cancel",
          type: "secondary",
          size: "medium"
        },
        {
          label: "Save & Next",
          ariaLabel: "Submit Form",
          disabled: false,
          color: "primary",
          show: true,
          actionType: "overview-submit",
          form: "myForm",
          id: "overview-submit",
          type: "primary",
          size: "medium"
        }
      ]
    };
  constructor(private router: Router, private datePipe: DatePipe, private rewardRuleService: RewardruleService, private fb: FormBuilder, public rewardruleHelper: RewardRuleHelper) {
  }

  ngOnInit() {
    this.isBuildRewardRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    if (this.isBuildRewardRulePermission) {
      this.getProperties();
      this.rewardRuleOverviewForm = this.fb.group({
        ruleName: ['', [
          Validators.required,
          Validators.maxLength(this.maxLength)
        ]],
        corprop: [[], Validators.required],
        rewardRuleStartDate: ['', [Validators.required, this.validDateValidator]],
        rewardRuleEndDate: ['', [Validators.required, this.validDateValidator]],
        rewardRuleStartTime: ['', Validators.required],
        rewardRuleEndTime: ['', Validators.required],
        activationSchedule: this.fb.array(this.getWeekdaysFullName().map(day => this.fb.group({
          day: [day],
          isActive: [false],
          isDisable: [true],
          startTime: [''],
          endTime: ['']
        })),
          {
            validators: this.atLeastOneEnabledDayActiveValidator.bind(this)
          }),
        rewardRuleRestrictions: this.fb.array([
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
          this.createRestrictionGroup(),
        ], this.dateTimeOverlapValidator.bind(this))
      },
        {
          validators: [this.rewardRuleStartAndEndDateRangeValidator.bind(this)]
        });
      this.rewardRuleOverviewForm.get('ruleName')?.valueChanges.subscribe((value: string) => {
        if (value && value.length > this.maxLength) {
          this.rewardRuleOverviewForm.get('ruleName')?.setValue(value.slice(0, this.maxLength), { emitEvent: false });
        }
      });
      this.inputConfig.control = this.rewardRuleOverviewForm.get('ruleName') as FormControl;
      this.ruleName = this.inputConfig.control;
      this.dropdownConfig.dropdownControl = this.rewardRuleOverviewForm.get('corprop') as FormControl;
      this.rewardRuleStartDtConfig.control = this.rewardRuleOverviewForm.get('rewardRuleStartDate') as FormControl;
      this.rewardRuleEndDtConfig.control = this.rewardRuleOverviewForm.get('rewardRuleEndDate') as FormControl;
      const controls = this.rewardRuleRestrictions.controls;
      this.restriction1StartDtConfig = this.buildConfig(controls[0], 'restrictionStartDateTime', 'restrictionStartDateTime1');
      this.restriction1EndDtConfig = this.buildConfig(controls[0], 'restrictionEndDateTime', 'restrictionEndDateTime1');
      this.restriction2StartDtConfig = this.buildConfig(controls[1], 'restrictionStartDateTime', 'restrictionStartDateTime2');
      this.restriction2EndDtConfig = this.buildConfig(controls[1], 'restrictionEndDateTime', 'restrictionEndDateTime2');
      this.restriction3StartDtConfig = this.buildConfig(controls[2], 'restrictionStartDateTime', 'restrictionStartDateTime3');
      this.restriction3EndDtConfig = this.buildConfig(controls[2], 'restrictionEndDateTime', 'restrictionEndDateTime3');
      this.restriction4StartDtConfig = this.buildConfig(controls[3], 'restrictionStartDateTime', 'restrictionStartDateTime4');
      this.restriction4EndDtConfig = this.buildConfig(controls[3], 'restrictionEndDateTime', 'restrictionEndDateTime4');
      this.restriction5StartDtConfig = this.buildConfig(controls[4], 'restrictionStartDateTime', 'restrictionStartDateTime5');
      this.restriction5EndDtConfig = this.buildConfig(controls[4], 'restrictionEndDateTime', 'restrictionEndDateTime5');
      this.restriction6StartDtConfig = this.buildConfig(controls[5], 'restrictionStartDateTime', 'restrictionStartDateTime6');
      this.restriction6EndDtConfig = this.buildConfig(controls[5], 'restrictionEndDateTime', 'restrictionEndDateTime6');
      this.restriction7StartDtConfig = this.buildConfig(controls[6], 'restrictionStartDateTime', 'restrictionStartDateTime7');
      this.restriction7EndDtConfig = this.buildConfig(controls[6], 'restrictionEndDateTime', 'restrictionEndDateTime7');
      this.restriction8StartDtConfig = this.buildConfig(controls[7], 'restrictionStartDateTime', 'restrictionStartDateTime8');
      this.restriction8EndDtConfig = this.buildConfig(controls[7], 'restrictionEndDateTime', 'restrictionEndDateTime8');
      this.restriction9StartDtConfig = this.buildConfig(controls[8], 'restrictionStartDateTime', 'restrictionStartDateTime9');
      this.restriction9EndDtConfig = this.buildConfig(controls[8], 'restrictionEndDateTime', 'restrictionEndDateTime9');
      this.restriction10StartDtConfig = this.buildConfig(controls[9], 'restrictionStartDateTime', 'restrictionStartDateTime10');
      this.restriction10EndDtConfig = this.buildConfig(controls[9], 'restrictionEndDateTime', 'restrictionEndDateTime10');
      this.rewardRuleOverviewForm.get('rewardRuleStartDate')?.valueChanges.subscribe(() => {
        this.revalidateRestrictions();
        this.updateActivationDays();
      });

      this.rewardRuleOverviewForm.get('rewardRuleEndDate')?.valueChanges.subscribe(() => {
        this.revalidateRestrictions();
        this.updateActivationDays();
      });
      this.rewardRuleOverviewForm.get('rewardRuleStartTime')?.valueChanges.subscribe(() => {
        this.revalidateRestrictions();
        this.updateActivationDays();
      });

      this.rewardRuleOverviewForm.get('rewardRuleEndTime')?.valueChanges.subscribe(() => {
        this.revalidateRestrictions();
        this.updateActivationDays();
      });
    }
  }

  revalidateRestrictions() {
    const restrictions = this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray;
    restrictions.controls.forEach((group: AbstractControl) => {
      group.updateValueAndValidity({ onlySelf: true });
    });
  }

  validDateValidator(control: AbstractControl): ValidationErrors | null {
    const value = control?.value?.value ?? control.value;
    if (!value) return null;

    const date = new Date(value);
    if (isNaN(date.getTime())) {
      return { invalidDate: true };
    }

    const minDate = new Date('1753-01-01');
    const maxDate = new Date('9999-12-31');

    if (date < minDate || date > maxDate) {
      return { invalidDate: true };
    }

    return null;
  }

  atLeastOneEnabledDayActiveValidator(control: AbstractControl): { [key: string]: any } | null {
    const formArray = control as FormArray;
    const hasActiveEnabledDay = formArray.controls.some(group =>
      group.get('isActive')?.value === true
    );

    return hasActiveEnabledDay ? null : { noDayActive: true };
  }

  rewardRuleStartAndEndDateRangeValidator(group: AbstractControl) {
    if (group.get('rewardRuleStartTime')?.value != "" && group.get('rewardRuleEndTime')?.value != "") {
      const start = `${this.datePipe.transform(group.get('rewardRuleStartDate')?.value, 'YYYY-MM-dd')}T${group.get('rewardRuleStartTime')?.value}`;
      const end = `${this.datePipe.transform(group.get('rewardRuleEndDate')?.value, 'YYYY-MM-dd')}T${group.get('rewardRuleEndTime')?.value}`;

      if (group.get('rewardRuleStartDate')?.errors?.['invalidDate'] || group.get('rewardRuleEndDate')?.errors?.['invalidDate'] || !start || !end) {
        return null;
      }

      if (start && end && new Date(start) >= new Date(end)) {
        return { dateRangeInvalid: true };
      }
    }
    return null;
  }
  buildConfig(group: AbstractControl, field: string, id: string): IDatePickerConfig {
    return {
      isDefaultValueBlank: true,
      id,
      placeholder: 'Select',
      control: group.get(field) as FormControl,
      dateFormat: 'MM/DD/YYYY',
    };
  }

  createRestrictionGroup(): FormGroup {
    return this.fb.group({
      isActive: [false],
      restrictionStartDateTime: [''],
      restrictionEndDateTime: [''],
      restrictionStartTime: [''],
      restrictionEndTime: ['']
    });
  }

  restrictionStartAndEndDateRangeValidator(group: AbstractControl) {
    if (group.get('restrictionStartTime')?.value != "" && group.get('restrictionEndTime')?.value != "") {
      const start = `${this.datePipe.transform(group.get('restrictionStartDateTime')?.value?.value ?? group.get('restrictionStartDateTime')?.value, 'YYYY-MM-dd')}T${group.get('restrictionStartTime')?.value}`;
      const end = `${this.datePipe.transform(group.get('restrictionEndDateTime')?.value?.value ?? group.get('restrictionEndDateTime')?.value, 'YYYY-MM-dd')}T${group.get('restrictionEndTime')?.value}`;
      if (group.get('restrictionStartDateTime')?.errors?.['invalidDate'] || group.get('restrictionEndDateTime')?.errors?.['invalidDate'] || !start || !end) {
        return null;
      }
      if (start && end && new Date(start) >= new Date(end)) {
        return { resdateRangeInvalid: true };
      }
    }
    return null;
  }

  dateWithinParentRange(group: AbstractControl): { [key: string]: any } | null {
    if (this.rewardRuleOverviewForm?.get('rewardRuleStartDate')?.value != "" && this.rewardRuleOverviewForm?.get('rewardRuleEndDate')?.value != "" &&
      this.rewardRuleOverviewForm?.get('rewardRuleStartTime')?.value != "" && this.rewardRuleOverviewForm?.get('rewardRuleEndTime')?.value != "" &&
      (!this.isEmptyValue(group.get('restrictionStartDateTime')?.value?.value) || !this.isEmptyValue(group.get('restrictionStartDateTime')?.value)) &&
      (!this.isEmptyValue(group.get('restrictionEndDateTime')?.value?.value) || !this.isEmptyValue(group.get('restrictionEndDateTime')?.value)) &&
      group.get('restrictionStartTime')?.value != "" && group.get('restrictionEndTime')?.value != "") {

      const parentDate1 = `${this.datePipe.transform(this.rewardRuleOverviewForm?.get('rewardRuleStartDate')?.value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm?.get('rewardRuleStartTime')?.value}`;
      const parentDate2 = `${this.datePipe.transform(this.rewardRuleOverviewForm?.get('rewardRuleEndDate')?.value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm?.get('rewardRuleEndTime')?.value}`;
      const childDate1 = `${this.datePipe.transform(group.get('restrictionStartDateTime')?.value?.value ?? group.get('restrictionStartDateTime')?.value, 'YYYY-MM-dd')}T${group.get('restrictionStartTime')?.value}`;
      const childDate2 = `${this.datePipe.transform(group.get('restrictionEndDateTime')?.value?.value ?? group.get('restrictionEndDateTime')?.value, 'YYYY-MM-dd')}T${group.get('restrictionEndTime')?.value}`;
      if (group.get('restrictionStartDateTime')?.errors?.['invalidDate'] || group.get('restrictionEndDateTime')?.errors?.['invalidDate'] || !childDate1 || !childDate2) {
        return null;
      }
      if (!parentDate1 || !parentDate2 || !childDate1 || !childDate2) {
        return null;
      }

      if (childDate1 < parentDate1 || childDate2 > parentDate2) {
        return { outOfRange: true };
      }
    }
    return null;
  }

  timeRangeValidator(group: AbstractControl) {
    const start = group.get('startTime')?.value;
    const end = group.get('endTime')?.value;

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

  dateTimeOverlapValidator() {
    const ranges = this.visibleRestrictionRows.lastIndexOf(true) + 1;
    for (let i = 0; i < ranges; i++) {
      const start = `${this.datePipe.transform(this.rewardRuleRestrictions.controls[i].get('restrictionStartDateTime')?.value?.value ?? this.rewardRuleRestrictions.controls[i].get('restrictionStartDateTime')?.value, 'YYYY-MM-dd')}T${this.rewardRuleRestrictions.controls[i].get('restrictionStartTime')?.value}`;
      const end = `${this.datePipe.transform(this.rewardRuleRestrictions.controls[i].get('restrictionEndDateTime')?.value?.value ?? this.rewardRuleRestrictions.controls[i].get('restrictionEndDateTime')?.value, 'YYYY-MM-dd')}T${this.rewardRuleRestrictions.controls[i].get('restrictionEndTime')?.value}`;
      if (this.rewardRuleRestrictions.controls[i].get('restrictionStartDateTime')?.errors?.['invalidDate'] || this.rewardRuleRestrictions.controls[i].get('restrictionEndDateTime')?.errors?.['invalidDate'] || !start || !end) {
        return null;
      }
      const aStart = new Date(start);
      const aEnd = new Date(end);

      for (let j = i + 1; j < ranges; j++) {
        const start = `${this.datePipe.transform(this.rewardRuleRestrictions.controls[j].get('restrictionStartDateTime')?.value?.value ?? this.rewardRuleRestrictions.controls[j].get('restrictionStartDateTime')?.value, 'YYYY-MM-dd')}T${this.rewardRuleRestrictions.controls[j].get('restrictionStartTime')?.value}`;
        const end = `${this.datePipe.transform(this.rewardRuleRestrictions.controls[j].get('restrictionEndDateTime')?.value?.value ?? this.rewardRuleRestrictions.controls[j].get('restrictionEndDateTime')?.value, 'YYYY-MM-dd')}T${this.rewardRuleRestrictions.controls[j].get('restrictionEndTime')?.value}`;
        const bStart = new Date(start);
        const bEnd = new Date(end);

        if (aStart <= bEnd && bStart <= aEnd) {
          return { overlap: true };;
        }
      }
    }
    return null;
  }
  get rewardRuleRestrictions(): FormArray {
    return (this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray);
  }
  get activationSchedule(): FormArray {
    return this.rewardRuleOverviewForm.get("activationSchedule") as FormArray
  }

  addRestriction() {
    const nextIndex = this.visibleRestrictionRows.findIndex(v => !v);
    if (nextIndex !== -1) {
      this.visibleRestrictionRows[nextIndex] = true;
      var restrictionGroup: FormControl = this.rewardRuleRestrictions.controls[nextIndex] as FormControl;
      restrictionGroup.reset();
      (this as any)[`restriction${nextIndex + 1}StartDtConfig`].control.reset();
      (this as any)[`restriction${nextIndex + 1}EndDtConfig`].control.reset();
      this.setValidatorForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[nextIndex] as FormControl);
      this.updateValueAndValidityForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[nextIndex] as FormControl);

    }
  }
  get activeRowCount(): number {
    return this.visibleRestrictionRows.filter(v => v).length;
  }

  removeRestriction(index: number) {
    if (this.visibleRestrictionRows.filter(v => v).length > 1) {
      this.visibleRestrictionRows[index] = false;
      var restrictionGroup: FormControl = this.rewardRuleRestrictions.controls[index] as FormControl;
      restrictionGroup.reset();
      (this as any)[`restriction${index + 1}StartDtConfig`].control.reset();
      (this as any)[`restriction${index + 1}EndDtConfig`].control.reset();
      this.clearValidatorForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[index] as FormControl);
      this.updateValueAndValidityForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[index] as FormControl);
    }
  }

  getWeekdaysFullName() {
    return ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
  }

  getWeekdays() {
    return ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
  }

  getCorprops(value: IDropdownEvent) {
    this.rewardRuleOverviewForm.get('corprop')?.setValue(value?.data?.value);
    this.rewardRuleOverviewForm.get('corprop')?.markAsDirty();
    this.rewardRuleOverviewForm.get('corprop')?.markAsTouched();
  }

  selectAll(event: any) {
    this.isAllSelected = event;
    if (this.isAllSelected) {
      this.activationSchedule.controls.forEach(x => {
        if (!x.get('isDisable')?.value) {
          x.get('isActive')?.setValue(true);
          x.get('startTime')?.setValue("00:00");
          x.get('endTime')?.setValue("23:59");
          this.setValidatorForActivationStartEndTime(x as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
        }
      })
    } else {
      this.activationSchedule.controls.forEach(x => {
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
  }

  get corprops() {
    return this.rewardRuleOverviewForm.get('corprop') as FormArray;
  }

  addDayWiseSchedule(event: any) {
    this.isAddDayWiseSchedule = event;
  }

  addBlackoutDays(event: any) {
    this.isAddRestriction = event;
    const nextIndex = this.visibleRestrictionRows.findIndex(v => !v);
    if (this.isAddRestriction) {
      if (nextIndex !== -1) {
        this.visibleRestrictionRows[nextIndex] = true;
        this.setValidatorForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[nextIndex] as FormControl);
        this.updateValueAndValidityForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[nextIndex] as FormControl);
      }
    }
    else {
      this.resetRestrictionSection();
      for (var i = 0; i < nextIndex; i++) {
        this.clearValidatorForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[i] as FormControl);
        this.updateValueAndValidityForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[i] as FormControl);
      }
    }
  }

  setRewardRuleStartDate(value: any) {
    this.rewardRuleOverviewForm.controls['rewardRuleStartDate'].setValue(value?.value);
  }
  setRewardRuleEndDate(value: any) {
    this.rewardRuleOverviewForm.controls['rewardRuleEndDate'].setValue(value?.value);
  }

  onSubmit(isFromCancelButton: boolean = false) {
    if (this.rewardRuleOverviewForm.valid) {
      if (this.isAddRestriction) {
        this.visibleRestrictionRows.forEach((x, i) => {
          if (x == true) {
            this.setValidatorForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[i] as FormControl);
            this.updateValueAndValidityForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[i] as FormControl);
          }
        })
        this.rewardRuleRestrictions.setValidators([this.dateTimeOverlapValidator.bind(this)]);
        this.rewardRuleRestrictions.updateValueAndValidity();
      }
      if (this.rewardRuleOverviewForm.valid) {
        this.saveRewardRule(isFromCancelButton);
      }
    } else {
      this.rewardRuleOverviewForm.get('ruleName')?.markAsTouched();
      this.rewardRuleOverviewForm.get('corprop')?.markAsTouched();
      this.rewardRuleStartDtConfig.control.markAsTouched();
      this.rewardRuleEndDtConfig.control.markAsTouched();
      this.rewardRuleOverviewForm.get('rewardRuleStartDate')?.markAsTouched();
      this.rewardRuleOverviewForm.get('rewardRuleStartTime')?.markAsTouched();
      this.rewardRuleOverviewForm.get('rewardRuleEndDate')?.markAsTouched();
      this.rewardRuleOverviewForm.get('rewardRuleEndTime')?.markAsTouched();

      const hasActiveEnabledDay = this.activationSchedule.controls.some(group =>
        group.get('isActive')?.value === true
      );
      if (!hasActiveEnabledDay) {
        this.activationSchedule.markAsTouched();
        this.activationSchedule.setValidators([this.atLeastOneEnabledDayActiveValidator.bind(this)]);
        this.activationSchedule.updateValueAndValidity();
      }
      if (this.isAddRestriction) {
        this.visibleRestrictionRows.forEach((x, i) => {
          if (x == true) {
            (this as any)[`restriction${i + 1}StartDtConfig`].control.markAsTouched();
            (this as any)[`restriction${i + 1}EndDtConfig`].control.markAsTouched();
            this.rewardRuleRestrictions.controls[i].get("restrictionStartDateTime")?.markAsTouched();
            this.rewardRuleRestrictions.controls[i].get("restrictionStartTime")?.markAsTouched();
            this.rewardRuleRestrictions.controls[i].get("restrictionEndDateTime")?.markAsTouched();
            this.rewardRuleRestrictions.controls[i].get("restrictionEndTime")?.markAsTouched();
            this.setValidatorForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[i] as FormControl);
            this.updateValueAndValidityForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[i] as FormControl);

          }
        })
        this.rewardRuleRestrictions.setValidators([this.dateTimeOverlapValidator.bind(this)]);
        this.rewardRuleRestrictions.updateValueAndValidity();
      }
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

  setValidatorForRestrictionStartEndTime(control: FormControl) {
    control?.setValidators([this.restrictionStartAndEndDateRangeValidator.bind(this), this.dateWithinParentRange.bind(this)]);
    control?.get('restrictionStartDateTime')?.setValidators([Validators.required, this.validDateValidator, this.dateFilterValidator(this.dateFilter)]);
    control?.get('restrictionEndDateTime')?.setValidators([Validators.required, this.validDateValidator, this.dateFilterValidator(this.dateFilter)]);
    control?.get('restrictionStartTime')?.setValidators(Validators.required);
    control?.get('restrictionEndTime')?.setValidators(Validators.required);
  }

  clearValidatorForRestrictionStartEndTime(control: FormControl) {
    control?.clearValidators();
    control?.get('restrictionStartDateTime')?.clearValidators();
    control?.get('restrictionEndDateTime')?.clearValidators();
    control?.get('restrictionStartTime')?.clearValidators();
    control?.get('restrictionEndTime')?.clearValidators();
  }

  updateValueAndValidityForRestrictionStartEndTime(control: FormControl) {
    control?.updateValueAndValidity();
    control?.get('restrictionStartDateTime')?.updateValueAndValidity();
    control?.get('restrictionEndDateTime')?.updateValueAndValidity();
    control?.get('restrictionStartTime')?.updateValueAndValidity();
    control?.get('restrictionEndTime')?.updateValueAndValidity();
  }

  toggleDayActive(index: number) {
    this.activationSchedule.controls[index].get('isActive')?.setValue(!this.activationSchedule.controls[index].get('isActive')?.value);
    this.rewardRuleOverviewForm.get('activationSchedule')?.markAsTouched();
    if (!this.activationSchedule.controls[index].get('isActive')?.value) {
      this.isAllSelected = false;
      this.activationSchedule.controls[index]?.get('startTime')?.setValue("");
      this.activationSchedule.controls[index]?.get('endTime')?.setValue("");
    }
    if (this.activationSchedule.controls[index].get('isActive')?.value) {
      this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
      this.activationSchedule.controls[index]?.get('startTime')?.setValue("00:00");
      this.activationSchedule.controls[index]?.get('endTime')?.setValue("23:59");
    } else {
      this.clearValidatorForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
    }
    this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
  }

  onDateChange(value: any, index: number, controlName: string) {
    const control = this.rewardRuleRestrictions.at(index).get(controlName);
    if (control) {
      control.setValue(value);
      control.markAsTouched();
    }
  }
  get lastVisibleRowIndex(): number {
    return this.visibleRestrictionRows.lastIndexOf(true);
  }

  resetRestrictionSection() {
    this.rewardRuleRestrictions.controls.forEach((group: AbstractControl) => {
      (group as FormGroup).reset();
    });
    this.visibleRestrictionRows = [false, false, false, false, false, false, false, false, false, false];
    this.restriction1StartDtConfig.control.reset();
    this.restriction1EndDtConfig.control.reset();
    this.restriction2StartDtConfig.control.reset();
    this.restriction2EndDtConfig.control.reset();
    this.restriction3StartDtConfig.control.reset();
    this.restriction3EndDtConfig.control.reset();
    this.restriction4StartDtConfig.control.reset();
    this.restriction4EndDtConfig.control.reset();
    this.restriction5StartDtConfig.control.reset();
    this.restriction5EndDtConfig.control.reset();
    this.restriction6StartDtConfig.control.reset();
    this.restriction6EndDtConfig.control.reset();
    this.restriction7StartDtConfig.control.reset();
    this.restriction7EndDtConfig.control.reset();
    this.restriction8StartDtConfig.control.reset();
    this.restriction8EndDtConfig.control.reset();
    this.restriction9StartDtConfig.control.reset();
    this.restriction9EndDtConfig.control.reset();
    this.restriction10StartDtConfig.control.reset();
    this.restriction10EndDtConfig.control.reset();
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
        if (y.propertyProfile.propertyName != "Loyalty Universe")
            this.dropdownConfig.list?.push({ label: y.propertyProfile.propertyName, value: y.propertyProfile.propertyName });
      })
    })
    this.originalProperties = this.dropdownConfig.list ?? [];
  }

  saveRewardRule(isFromCancelButton: boolean = false) {
    var rewardRuleObj: RewardRule = {} as RewardRule;

    var activationSchedule: ActivationSchedule[] = [] as ActivationSchedule[];
    this.activationSchedule.controls.forEach(x => {
      if (x.get("isActive")?.value) {
        var activationScheduleObj: ActivationSchedule = {} as ActivationSchedule;
        activationScheduleObj.day = x.get("day")?.value;
        activationScheduleObj.isActive = x.get("isActive")?.value;
        activationScheduleObj.startTime = x.get("startTime")?.value;
        activationScheduleObj.endTime = x.get("endTime")?.value == "23:59" ? "23:59:59" : x.get("endTime")?.value;;
        activationSchedule.push(activationScheduleObj);
      }
    })

    var restrictionSchedule: RewardRuleRestriction[] = [] as RewardRuleRestriction[];
    if (this.isAddRestriction) {
      this.visibleRestrictionRows.forEach((x, i) => {
        if (x == true) {
          var restrictionScheduleeObj: RewardRuleRestriction = {} as RewardRuleRestriction;
          const startDateIsoString = `${this.datePipe.transform(this.rewardRuleRestrictions.controls[i].get("restrictionStartDateTime")?.value?.value ?? this.rewardRuleRestrictions.controls[i].get("restrictionStartDateTime")?.value, 'YYYY-MM-dd')}T${this.rewardRuleRestrictions.controls[i].get("restrictionStartTime")?.value}`;
          restrictionScheduleeObj.restrictionStartDateTime = startDateIsoString;
          const endDateIsoString = `${this.datePipe.transform(this.rewardRuleRestrictions.controls[i].get("restrictionEndDateTime")?.value?.value ?? this.rewardRuleRestrictions.controls[i].get("restrictionEndDateTime")?.value, 'YYYY-MM-dd')}T${this.rewardRuleRestrictions.controls[i].get("restrictionEndTime")?.value}`;
          restrictionScheduleeObj.restrictionEndDateTime = endDateIsoString;
          restrictionSchedule.push(restrictionScheduleeObj);
        }
      })
    }

    rewardRuleObj.ruleName = this.rewardRuleOverviewForm.controls['ruleName'].value;
    rewardRuleObj.properties = this.rewardRuleOverviewForm.controls['corprop'].value;
    const rewardStartDateIsoString = `${this.datePipe.transform(this.rewardRuleOverviewForm.controls['rewardRuleStartDate'].value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm.controls['rewardRuleStartTime'].value}`;
    rewardRuleObj.rewardRuleStartDateTime = rewardStartDateIsoString;
    const rewardEndDateIsoString = `${this.datePipe.transform(this.rewardRuleOverviewForm.controls['rewardRuleEndDate'].value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm.controls['rewardRuleEndTime'].value}`;
    rewardRuleObj.rewardRuleEndDateTime = rewardEndDateIsoString;
    rewardRuleObj.activationSchedule = activationSchedule;
    rewardRuleObj.rewardRuleRestrictions = restrictionSchedule;
    if (this.rewardRuleOverviewForm.dirty && this.rewardRuleOverviewForm.touched) {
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
    } else {
      rewardRuleObj.ruleId = this.ruleId;
      this.saveOverview.emit(rewardRuleObj);
    }
  }

  addCustomClassForRewardRuleStartDate(): boolean {
    return this.rewardRuleOverviewForm.get('rewardRuleStartDate')?.hasError('required') ||
      this.rewardRuleOverviewForm.get('rewardRuleStartDate')?.errors?.['invalidDate'] ||
      this.rewardRuleOverviewForm.errors?.['dateRangeInvalid']
  }

  addCustomClassForRewardRuleEndDate(): boolean {
    return this.rewardRuleOverviewForm.get('rewardRuleEndDate')?.hasError('required') ||
      this.rewardRuleOverviewForm.get('rewardRuleEndDate')?.errors?.['invalidDate'] ||
      this.rewardRuleOverviewForm.errors?.['dateRangeInvalid']
  }

  addCustomClassForRestrictionStartDate(i: number): boolean {
    return this.rewardRuleRestrictions.controls[i].get('restrictionStartDateTime')?.hasError('required') ||
      this.rewardRuleRestrictions.controls[i].get('restrictionStartDateTime')?.errors?.['invalidDate'] ||
      this.rewardRuleRestrictions.controls[i].get('restrictionStartDateTime')?.errors?.['restrictedDate'] ||
      this.rewardRuleRestrictions.controls[i].errors?.['resdateRangeInvalid'] ||
      this.rewardRuleRestrictions.controls[i].errors?.['outOfRange']
  }

  addCustomClassForRestrictionStartTime(i: number): boolean {
    return this.rewardRuleRestrictions.controls[i].get('restrictionStartTime')?.hasError('required') ||
      this.rewardRuleRestrictions.controls[i].errors?.['resdateRangeInvalid'] ||
      this.rewardRuleRestrictions.controls[i].errors?.['outOfRange']
  }

  addCustomClassForRestrictionEndDate(i: number): boolean {
    return this.rewardRuleRestrictions.controls[i].get('restrictionEndDateTime')?.hasError('required') ||
      this.rewardRuleRestrictions.controls[i].get('restrictionEndDateTime')?.errors?.['invalidDate'] ||
      this.rewardRuleRestrictions.controls[i].get('restrictionEndDateTime')?.errors?.['restrictedDate'] ||
      this.rewardRuleRestrictions.controls[i].errors?.['resdateRangeInvalid'] ||
      this.rewardRuleRestrictions.controls[i].errors?.['outOfRange']
  }

  addCustomClassForRestrictionEndTime(i: number): boolean {
    return this.rewardRuleRestrictions.controls[i].get('restrictionEndTime')?.hasError('required') ||
      this.rewardRuleRestrictions.controls[i].errors?.['resdateRangeInvalid'] ||
      this.rewardRuleRestrictions.controls[i].errors?.['outOfRange']
  }
  atLeastOneRowVisible() {
    if (this.visibleRestrictionRows.lastIndexOf(true) > -1) {
      return true;
    } else {
      return false;
    }
  }

  atLeastOneDaySelected() {
    const hasActiveEnabledDay = this.activationSchedule.controls.some(group =>
      group.get('isActive')?.value === true
    );
    return hasActiveEnabledDay;
  }


  updateActivationDays() {
    if (this.rewardRuleOverviewForm.get('rewardRuleStartTime')?.value != "" && this.rewardRuleOverviewForm.get('rewardRuleEndTime')?.value != "") {
      const startDate = `${this.datePipe.transform(this.rewardRuleOverviewForm.get('rewardRuleStartDate')?.value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm.get('rewardRuleStartTime')?.value}`;
      const endDate = `${this.datePipe.transform(this.rewardRuleOverviewForm.get('rewardRuleEndDate')?.value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm.get('rewardRuleEndTime')?.value}`;

      if (!startDate || !endDate) {
        return;
      }
      const start = new Date(startDate);
      const end = new Date(endDate);
      const startDt = new Date(start.getFullYear(), start.getMonth(), start.getDate());
      const endDt = new Date(end.getFullYear(), end.getMonth(), end.getDate());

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
          dayGroup.get('startTime')?.setValue("00:00");
          dayGroup.get('endTime')?.setValue("23:59");
          this.setValidatorForActivationStartEndTime(dayGroup as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(dayGroup as FormControl);
        } else {
          dayGroup.get('isDisable')?.setValue(true);
          dayGroup.get('isActive')?.setValue(false);
          dayGroup.get('startTime')?.setValue("");
          dayGroup.get('endTime')?.setValue("");
          this.clearValidatorForActivationStartEndTime(dayGroup as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(dayGroup as FormControl);
        }
      });
      this.getAllSelectedValue();
    }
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

  getCalendarConfig() {
    var calenderDateFilterConfig: CombinedDateFilter = {
      weekDays: this.getActiveDays(),
      range: {
        fromDate: this.rewardRuleOverviewForm.get('rewardRuleStartDate')?.value,
        toDate: this.rewardRuleOverviewForm.get('rewardRuleEndDate')?.value
      }
    }
    return calenderDateFilterConfig;
  }

  getActiveDays(): number[] {
    var activeDays: number[] = [];
    this.activationSchedule.controls.forEach(x => {
      if (x.get('isActive')?.value) {
        activeDays.push(this.getWeekdayIndex(x.get('day')?.value));
      }
    })
    return activeDays;
  }
  isEmptyValue(value: any): boolean {
    return value === null || value === undefined || (typeof value === 'string' && value.trim() === '');
  }

  dateFilterValidator(filterFn: (date: Date | null) => boolean) {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value?.value ?? control.value;

      if (!value) return null;

      const date = value instanceof Date ? value : new Date(value);


      if (!filterFn(date)) {
        return { restrictedDate: true };
      }

      return null;
    };
  }


  dateFilter = (date: Date | null): boolean => {
    if (!date || !this.getCalendarConfig()) return true;

    const { range, weekDays, months, years } = this.getCalendarConfig();

    if (range) {
      const from = new Date(range.fromDate.setHours(0, 0, 0, 0));
      const to = new Date(range.toDate.setHours(23, 59, 59, 999));
      if (date < from || date > to) return false;
    }

    if (weekDays && !weekDays.includes(date.getDay())) return false;
    if (months && !months.includes(date.getMonth())) return false;
    if (years && !years.includes(date.getFullYear())) return false;

    return true;
  };

  overviewCancelConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.router.navigate(['/rewardrulelist']);
        break;
      case 'Save as Draft':
        this.onSubmit(true);
        break;
    }
  }

  cancelFromOverview() {
    (document.querySelector('#overview-cancel-button-modal button') as HTMLElement).click();
  }

  searchDropdownItems(event: any) {
    const text = event?.data.trim().toLowerCase();
    if (text === '') {
      this.dropdownConfig.list = this.originalProperties;
    } else {
      this.dropdownConfig.list = this.originalProperties?.filter(item =>
        item.label.toLowerCase().includes(text)
      ) ?? [];
    }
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
}
