import { AfterViewInit, Component, OnInit, Renderer2, ViewEncapsulation } from '@angular/core';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { AuthService } from '@aristocrat/components/auth';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { AbstractControl, FormArray, FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { IDatePickerConfig } from '@aristocrat/components/atoms/date-picker';
import { DatePipe } from '@angular/common';
import { ActivationSchedule, Properties, RewardRule, RewardRuleRestriction, RewardruleService, Single } from '../../services/rewardrule.service';
import { environment } from '../../../environments/environment';
import { Observable, catchError, map, of, throwError } from 'rxjs';
import { SnackbarService } from '@aristocrat/components/services/snackbar';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';
import { NavigationEnd, Router } from '@angular/router';

@Component({
  selector: 'app-rewardruleform',
  templateUrl: './rewardruleform.component.html',
  styleUrls: ['./rewardruleform.component.css'],
  providers: [RewardRuleHelper, DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardruleformComponent implements OnInit {
  snackbarConfig = {
    type: "success",
    message: "Reward rule created successfully !!!",
    buttonText: "Savita",
    hideAfter: 4000,
  };
  errorSnackbarConfig = {
    type: "error",
    message: "Something went wrong.",
    buttonText: "",
    hideAfter: 4000,
  };
  propertyProfiles$: Observable<Single[]>;
  weekdaysBetween: string[];
  isAllSelected: boolean = false;
  isAddDayWiseSchedule: boolean = false;
  isAddRestriction: boolean = false;
  disableSelectAllCheckbox: boolean = true;
  checkboxLabel: string = "Select All";
  scheduleLabel: string = "Add Day wise schedule";
  restrictLabel: string = "Add Restriction period";
  inputConfig: IInputFieldConfig = {
    "id": "inputField",
    "size": "large",
    "disabled": false,
    "showError": false,
    "control": new FormControl(),
  }
  dropdownConfig: IDropdownConfig = {
    "suffixIcon": "at-down",
    "placeholder": "Select",
    "dropdownControl": new FormControl(),
    "multiple": true,
    "showSearch": true,
    "valueSelector": {
      viewValue: "label",
      value: "value"
    },
    "list": []
  }
  rewardRuleStartDtConfig: IDatePickerConfig = {
    "id": "datepicker",
    "placeholder": "Select Date",
    "dateFormat": "MM/DD/YYYY",
    "control": new FormControl()
  }
  rewardRuleEndDtConfig: IDatePickerConfig = {
    "id": "datepicker",
    "placeholder": "Select Date",
    "dateFormat": "MM/DD/YYYY",
    "control": new FormControl()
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
  visibleRestrictionRows: boolean[] = [true, false, false, false, false, false, false, false, false, false];
  enabledDays: string[] = [];
  buildRulePermission: boolean;
  constructor(private renderer: Renderer2, private router: Router, private snackbar: SnackbarService, private datePipe: DatePipe, private rewardRuleService: RewardruleService, private fb: FormBuilder, public rewardruleHelper: RewardRuleHelper, public authService: AuthService) {
  }

  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    this.getProperties();
    this.rewardRuleOverviewForm = this.fb.group({
      ruleName: ['', [
        Validators.required,
        Validators.maxLength(150)
      ]],
      corprop: [[], Validators.required],
      rewardRuleStartDate: ['', Validators.required],
      rewardRuleEndDate: ['', Validators.required],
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
  }

  onDateRangeChange(from: Date, to: Date) {
    const enabledDays = this.getDistinctWeekdaysBetweenDates(from, to); // e.g. ['Mon', 'Wed', 'Fri']

    this.activationSchedule.controls.forEach((group: AbstractControl) => {
      const day = group.get('day')?.value;

      const isDisabled = !enabledDays.includes(day);
      group.get('isDisable')?.setValue(isDisabled);
      if (isDisabled) {
        group.get('isActive')?.setValue(false);
      }
    });

    this.activationSchedule.updateValueAndValidity();
  }

  atLeastOneEnabledDayActiveValidator(control: AbstractControl): { [key: string]: any } | null {
    const formArray = control as FormArray;
    const parent = control.parent as FormGroup;
    if (!parent) return null;

    const fromDate = `${this.datePipe.transform(parent?.get('rewardRuleStartDate')?.value, 'YYYY-MM-dd')}T${parent?.get('rewardRuleStartTime')?.value}`;
    const toDate = `${this.datePipe.transform(parent?.get('rewardRuleEndDate')?.value, 'YYYY-MM-dd')}T${parent?.get('rewardRuleEndTime')?.value}`;
    if (!fromDate || !toDate) {
      return null;
    }
    const hasActiveEnabledDay = formArray.controls.some(group =>
      group.get('isActive')?.value === true && group.get('isDisable')?.value === false
    );

    return hasActiveEnabledDay ? null : { noDayActive: true };
  }

  rewardRuleStartAndEndDateRangeValidator(group: AbstractControl) {
    const start = `${this.datePipe.transform(group.get('rewardRuleStartDate')?.value, 'YYYY-MM-dd')}T${group.get('rewardRuleStartTime')?.value}`;
    const end = `${this.datePipe.transform(group.get('rewardRuleEndDate')?.value, 'YYYY-MM-dd')}T${group.get('rewardRuleEndTime')?.value}`;
    if (start && end && new Date(start) >= new Date(end)) {
      return { dateRangeInvalid: true };
    }
    return null;
  }

  buildConfig(group: AbstractControl, field: string, id: string): IDatePickerConfig {
    return {
      id,
      placeholder: 'Select date',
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
    const start = `${this.datePipe.transform(group.get('restrictionStartDateTime')?.value?.value, 'YYYY-MM-dd')}T${group.get('restrictionStartTime')?.value}`;
    const end = `${this.datePipe.transform(group.get('restrictionEndDateTime')?.value?.value, 'YYYY-MM-dd')}T${group.get('restrictionEndTime')?.value}`;
    if (start && end && new Date(start) >= new Date(end)) {
      return { resdateRangeInvalid: true };
    }
    return null;
  }

  dateWithinParentRange(group: AbstractControl): { [key: string]: any } | null {
    const parentDate1 = `${this.datePipe.transform(this.rewardRuleOverviewForm?.get('rewardRuleStartDate')?.value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm?.get('rewardRuleStartTime')?.value}`;
    const parentDate2 = `${this.datePipe.transform(this.rewardRuleOverviewForm?.get('rewardRuleEndDate')?.value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm?.get('rewardRuleEndTime')?.value}`;
    const childDate1 = `${this.datePipe.transform(group.get('restrictionStartDateTime')?.value?.value, 'YYYY-MM-dd')}T${group.get('restrictionStartTime')?.value}`;
    const childDate2 = `${this.datePipe.transform(group.get('restrictionEndDateTime')?.value?.value, 'YYYY-MM-dd')}T${group.get('restrictionEndTime')?.value}`;

    if (!parentDate1 || !parentDate2 || !childDate1 || !childDate2) {
      return null;
    }

    if (childDate1 < parentDate1 || childDate2 > parentDate2) {
      return { outOfRange: true };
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

  dateTimeOverlapValidator(formArray: AbstractControl) {
    const ranges = (formArray as FormArray).controls.map(group => {
      const start = `${this.datePipe.transform(group.get('restrictionStartDateTime')?.value?.value, 'YYYY-MM-dd')}T${group.get('restrictionStartTime')?.value}`;
      const end = `${this.datePipe.transform(group.get('restrictionEndDateTime')?.value?.value, 'YYYY-MM-dd')}T${group.get('restrictionEndTime')?.value}`;
      if (!start || !end) return null;

      const startDate = new Date(start);
      const endDate = new Date(end);

      return { start: startDate, end: endDate };
    });

    for (let i = 0; i < ranges.length; i++) {
      const current = ranges[i];
      if (!current) continue;

      for (let j = i + 1; j < ranges.length; j++) {
        const compare = ranges[j];
        if (!compare) continue;
        if (
          current.start < compare.end &&
          compare.start < current.end
        ) {
          return { overlap: true };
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
        x.get('isActive')?.setValue(true);
        this.setValidatorForActivationStartEndTime(x as FormControl);
        this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
      })
      this.isAddDayWiseSchedule = true;
    } else {
      this.activationSchedule.controls.forEach(x => {
        x.get('isActive')?.setValue(false);
        this.clearValidatorForActivationStartEndTime(x as FormControl);
        this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
      })
      this.isAddDayWiseSchedule = false;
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
    if (!this.isAddRestriction) {
      this.resetRestrictionSection();
      this.clearValidatorForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[0] as FormControl);
      this.updateValueAndValidityForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[0] as FormControl);
    }
    else {
      this.setValidatorForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[0] as FormControl);
      this.updateValueAndValidityForRestrictionStartEndTime(this.rewardRuleRestrictions.controls[0] as FormControl);
    }
  }

  setRewardRuleStartDate(value: any) {
    this.rewardRuleOverviewForm.controls['rewardRuleStartDate'].setValue(value?.value);
    this.weekdaysBetween = this.getDistinctWeekdaysBetweenDates(this.rewardRuleOverviewForm.controls['rewardRuleStartDate'].value, this.rewardRuleOverviewForm.controls['rewardRuleEndDate'].value);
    if (this.weekdaysBetween?.length > 0) {
      this.selectAll(false);
      this.setActiveDaysBasedOnRewardRuleDates();
    } else {
      this.selectAll(false);
    }
  }

  setRewardRuleEndDate(value: any) {
    this.rewardRuleOverviewForm.controls['rewardRuleEndDate'].setValue(value?.value);
    this.weekdaysBetween = this.getDistinctWeekdaysBetweenDates(this.rewardRuleOverviewForm.controls['rewardRuleStartDate'].value, this.rewardRuleOverviewForm.controls['rewardRuleEndDate'].value);
    if (this.weekdaysBetween?.length > 0) {
      this.selectAll(false);
      this.setActiveDaysBasedOnRewardRuleDates();
    } else {
      this.selectAll(false);
    }
  }

  setActiveDaysBasedOnRewardRuleDates() {
    const resultArray = this.getWeekdaysFullName().filter(item => !this.weekdaysBetween.includes(item));
    this.weekdaysBetween.forEach(x => {
      switch (x) {
        case "Monday":
          this.activationSchedule.controls[0].get('isDisable')?.setValue(false);
          this.activationSchedule.controls[0].get('isActive')?.setValue(true);
          this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[0] as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[0] as FormControl);
          break;
        case "Tuesday":
          this.activationSchedule.controls[1].get('isDisable')?.setValue(false);
          this.activationSchedule.controls[1].get('isActive')?.setValue(true);
          this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[1] as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[1] as FormControl);
          break;
        case "Wednesday":
          this.activationSchedule.controls[2].get('isDisable')?.setValue(false);
          this.activationSchedule.controls[2].get('isActive')?.setValue(true);
          this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[2] as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[2] as FormControl);
          break;
        case "Thursday":
          this.activationSchedule.controls[3].get('isDisable')?.setValue(false);
          this.activationSchedule.controls[3].get('isActive')?.setValue(true);
          this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[3] as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[3] as FormControl);
          break;
        case "Friday":
          this.activationSchedule.controls[4].get('isDisable')?.setValue(false);
          this.activationSchedule.controls[4].get('isActive')?.setValue(true);
          this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[4] as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[4] as FormControl);
          break;
        case "Saturday":
          this.activationSchedule.controls[5].get('isDisable')?.setValue(false);
          this.activationSchedule.controls[5].get('isActive')?.setValue(true);
          this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[5] as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[5] as FormControl);
          break;
        case "Sunday":
          this.activationSchedule.controls[6].get('isDisable')?.setValue(false);
          this.activationSchedule.controls[6].get('isActive')?.setValue(true);
          this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[6] as FormControl);
          this.updateValueAndValidityForActivationStartEndTime(this.activationSchedule.controls[6] as FormControl);
          break;
      }
    })
    resultArray?.forEach(x => {
      switch (x) {
        case "Monday":
          this.activationSchedule.controls[0].get('isDisable')?.setValue(true);
          break;
        case "Tuesday":
          this.activationSchedule.controls[1].get('isDisable')?.setValue(true);
          break;
        case "Wednesday":
          this.activationSchedule.controls[2].get('isDisable')?.setValue(true);
          break;
        case "Thursday":
          this.activationSchedule.controls[3].get('isDisable')?.setValue(true);
          break;
        case "Friday":
          this.activationSchedule.controls[4].get('isDisable')?.setValue(true);
          break;
        case "Saturday":
          this.activationSchedule.controls[5].get('isDisable')?.setValue(true);
          break;
        case "Sunday":
          this.activationSchedule.controls[6].get('isDisable')?.setValue(true);
          break;
      }
    })

    if (resultArray?.length == 0) {
      this.isAllSelected = true;
      this.disableSelectAllCheckbox = false;
    }
    else {
      this.isAllSelected = false;
      this.disableSelectAllCheckbox = true;
    }

    if (this.weekdaysBetween?.length > 0)
      this.isAddDayWiseSchedule = true;
    else
      this.isAddDayWiseSchedule = false;
  }

  getDistinctWeekdaysBetweenDates(startDate: Date, endDate: Date): string[] {
    const start = startDate;
    const end = endDate;
    const weekdays: string[] = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
    const uniqueDays = new Set<string>();
    let currentDate = new Date(start);
    while (currentDate <= end) {
      const dayOfWeek = currentDate.getDay();
      uniqueDays.add(weekdays[dayOfWeek]);
      currentDate.setDate(currentDate.getDate() + 1);
      if (uniqueDays.size === 7) {
        break;
      }
    }
    return Array.from(uniqueDays);
  }

  onSubmit() {
    if (this.rewardRuleOverviewForm.valid) {
      console.log('valid Form submitted:', this.rewardRuleOverviewForm.value);
      this.saveRewardRule();
    } else {
      this.rewardRuleOverviewForm.markAllAsTouched();
      console.log('Invalid Form submitted:', this.rewardRuleOverviewForm.value);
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
    control?.get('restrictionStartDateTime')?.setValidators(Validators.required);
    control?.get('restrictionEndDateTime')?.setValidators(Validators.required);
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
    }
    if (this.activationSchedule.controls[index].get('isActive')?.value) {
      this.setValidatorForActivationStartEndTime(this.activationSchedule.controls[index] as FormControl);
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
    this.visibleRestrictionRows = [true, false, false, false, false, false, false, false, false, false];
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
    this.propertyProfiles$ = this.rewardRuleService.GetAllProperty(urlname).pipe(
      map((res: Properties) => {
        const first = res;
        return first?.result?.single ?? [];
      }),
      catchError(err => {
        return of([]);
      })
    );
    this.propertyProfiles$.forEach(x => {
      x.forEach(y => {
        this.dropdownConfig.list?.push({ label: y.propertyProfile.propertyName, value: y.propertyProfile.propertyName });
      })
    })
  }

  saveRewardRule() {
    var rewardRuleObj: RewardRule = {} as RewardRule;

    var activationSchedule: ActivationSchedule[] = [] as ActivationSchedule[];
    this.activationSchedule.controls.forEach(x => {
      if (x.get("isActive")?.value) {
        var activationScheduleObj: ActivationSchedule = {} as ActivationSchedule;
        activationScheduleObj.day = x.get("day")?.value;
        activationScheduleObj.isActive = x.get("isActive")?.value;
        activationScheduleObj.startTime = x.get("startTime")?.value;
        activationScheduleObj.endTime = x.get("endTime")?.value;
        activationSchedule.push(activationScheduleObj);
      }
    })

    var restrictionSchedule: RewardRuleRestriction[] = [] as RewardRuleRestriction[];
    if (this.isAddRestriction) {
      this.visibleRestrictionRows.forEach((x, i) => {
        if (x == true) {
          var restrictionScheduleeObj: RewardRuleRestriction = {} as RewardRuleRestriction;
          const startDateIsoString = `${this.datePipe.transform(this.rewardRuleRestrictions.controls[i].get("restrictionStartDateTime")?.value?.value, 'YYYY-MM-dd')}T${this.rewardRuleRestrictions.controls[i].get("restrictionStartTime")?.value}`;
          restrictionScheduleeObj.restrictionStartDateTime = startDateIsoString;
          const endDateIsoString = `${this.datePipe.transform(this.rewardRuleRestrictions.controls[i].get("restrictionEndDateTime")?.value?.value, 'YYYY-MM-dd')}T${this.rewardRuleRestrictions.controls[i].get("restrictionEndTime")?.value}`;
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
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
    console.log("rewardRuleObj:", rewardRuleObj);
    this.rewardRuleService.postRewardRule(urlname, rewardRuleObj).pipe(
      catchError((error) => {
        return throwError(() => error);
      })
    ).subscribe({
      next: (res) => {
        (document.querySelector('#save-snackbar-wrapper button') as HTMLElement).click();
      },
      error: (err) => {
        (document.querySelector('#error-snackbar-wrapper button') as HTMLElement).click();
      }
    });
  }

}
