import { booleanAttribute, Component, EventEmitter, OnInit, Output, ViewEncapsulation } from '@angular/core';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { AbstractControl, FormArray, FormBuilder, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { CombinedDateFilter, IDatePickerConfig } from '@aristocrat/components/atoms/date-picker';
import { DatePipe } from '@angular/common';
import { ActivationSchedule, Properties, PropertySingle, RewardRule, RewardRuleResponse, RewardRuleRestriction } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { Observable, catchError, lastValueFrom, map, of, throwError } from 'rxjs';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { Router } from '@angular/router';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';
import { EnumRewardType, RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { ExternalService } from 'src/app/services/external.service';
import { AuthService } from '@aristocrat/components/auth';
import { HttpErrorResponse } from '@angular/common/http';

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


  ruleId: number = 0;
  propertyProfiles: Observable<PropertySingle[]>;
  weekdaysBetween: string[];
  isAllSelected: boolean = false;
  disableSelectAllCheckbox: boolean = true;
  checkboxLabel: string = "Select All";
  scheduleLabel: string = "Add Daily Schedule";
  restrictLabel: string = "Add Restriction Period";
  errorSnackbarConfig: any = {};
  editResponseData:RewardRule;
  cancelButtonPopUpLabel:string|undefined=undefined;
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
    placeholder: "Select Properties",
    dropdownControl: new FormControl(),
    multiple: true,
    showSearch: true,
    showSelectAll: true,
    showSearchInput: true,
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
  maxLength: number = 150;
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
        color: "secondary",
        show: true,
        actionType: "saveasdraft",
        id: "saveasdraft",
        type: "secondary",
        size: "medium"
      }
    ],
    mobileButtonAlignment: "horizontal",
    projectedContent: false,
    popUpType: "Message"
  }
   backPopupModelConfig: IPopUpDialogData = {
    crossIcon: true,
    popupTitleIcon: "at-popup-danger",
    title: "Save your changes?",
    body: "Your changes will be lost if you don’t save them.",
    buttons: [
      {
        label: "Save",
        disabled: false,
        color: "primary",
        show: true,
        actionType: "save",
        id: "save",
        type: "primary",
        size: "medium"
      }, {
        label: "Don't Save",
        disabled: false,
        color: "secondary",
        show: true,
        actionType: "discard",
        id: "discard",
        type: "secondary",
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
  dummyConfigs: any[] = []; 
  isload: boolean=false;
  showLoader: boolean=false;
  isStepperClick:boolean|undefined=undefined;
  rewardRuleStartDateTime:string='';
  rewardRuleEndDateTime:string='';
  constructor(private router: Router, private datePipe: DatePipe, private rewardRuleService: RewardruleService, 
    private fb: FormBuilder, public rewardruleHelper: RewardRuleHelper,private externalService: ExternalService,public authService: AuthService) {
  }
  get timeSlots(): FormArray {
    return this.rewardRuleOverviewForm.get('rewardRuleRestrictions')! as FormArray;
  }
  addSlot(): void {
    const timeSlots = this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray;

    if (timeSlots.length >= 50) {
      return;
    }

    const startCtrl = this.fb.control('', [Validators.required, this.validDateValidator.bind(this), this.dateFilterValidator(this.dateFilter)]);
    const endCtrl = this.fb.control('', [Validators.required, this.validDateValidator.bind(this), this.dateFilterValidator(this.dateFilter)]);
    const blackOutIdCtrl = this.fb.control(null);
    const group = this.fb.group({
      blackOutId: blackOutIdCtrl,
      restrictionStartDateTime: startCtrl,
      restrictionStartTime: ['', Validators.required],
      restrictionEndDateTime: endCtrl,
      restrictionEndTime: ['', Validators.required],
      startDateConfig: this.getDatepickerConfig(startCtrl),
      endDateConfig: this.getDatepickerConfig(endCtrl)
    }, {
      validators: [
        this.restrictionStartAndEndDateRangeValidator.bind(this),
        this.dateWithinParentRange.bind(this),
        this.dateTimeOverlapValidator.bind(this)
      ]
    });

    this.timeSlots.push(group);
    this.dummyConfigs.push({
      startConfig: this.getDatepickerConfig(startCtrl),
      endConfig: this.getDatepickerConfig(endCtrl)
    });
  }

  removeSlot(index: number) {
    this.timeSlots.removeAt(index);
    this.dummyConfigs.splice(index, 1);
  }

  getDatepickerConfig(control: any) {
    return {
      isDefaultValueBlank: true,
      id: "datepicker",
      placeholder: "Select",
      dateFormat: "MM/DD/YYYY",
      control: control,
      change: (value: any) => {
        if (value) {
          control.setValue(value);
          control.markAsTouched();
          control.markAsDirty();
          control.updateValueAndValidity();
        }
      }
    };
  }

  onCheckboxChange(event: any) {
    if (event) {
      this.addSlot();
    } else {
      this.resetRestrictionSection();
      this.timeSlots.clear();
    }
  }

  ngOnInit() {
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE, 0);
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
        rewardRuleStartDate: ['', [Validators.required, this.validDateValidator]],
        rewardRuleEndDate: ['', [Validators.required, this.validDateValidator]],
        rewardRuleStartTime: ['', Validators.required],
        rewardRuleEndTime: ['', Validators.required],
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
      this.rewardRuleOverviewForm.get('ruleName')?.valueChanges.subscribe((value: string) => {
        if (value && value.length > this.maxLength) {
          this.rewardRuleOverviewForm.get('ruleName')?.setValue(value.slice(0, this.maxLength), { emitEvent: false });
        }
      });
      const parentFields = [
        'rewardRuleStartDate',
        'rewardRuleStartTime',
        'rewardRuleEndDate',
        'rewardRuleEndTime'
      ];
      parentFields.forEach(field => {
        this.rewardRuleOverviewForm.get(field)?.valueChanges.subscribe(() => {
          this.updateActivationDays();
          this.isAddRestrictionDisable();
        });
      });

      this.inputConfig.control = this.rewardRuleOverviewForm.get('ruleName') as FormControl;
      this.ruleName = this.inputConfig.control;
      this.dropdownConfig.dropdownControl = this.rewardRuleOverviewForm.get('corprop') as FormControl;
      this.rewardRuleStartDtConfig.control = this.rewardRuleOverviewForm.get('rewardRuleStartDate') as FormControl;
      this.rewardRuleEndDtConfig.control = this.rewardRuleOverviewForm.get('rewardRuleEndDate') as FormControl;

      this.rewardRuleOverviewForm.get('activationSchedule')?.valueChanges.subscribe(() => {
        this.getCalendarConfig();
        this.revalidateAllRestrictions();
      });

      if (this.rewardRuleService.isEditOrCopyModeEnable()) {
        this.propertyProfiles.subscribe((x: any[]) => {
          if (x != undefined && x.length > 0) {
            this.isload = false;
            this.editModeProcessInOverviewForm();            
          }
        })
      }

    }
  }

  revalidateAllRestrictions(): void {
    const restrictions = this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray;

    restrictions.controls.forEach(ctrl => {
      const startCtrl = ctrl.get('restrictionStartDateTime');
      const endCtrl = ctrl.get('restrictionEndDateTime');

      if (startCtrl) {
        startCtrl.setValidators([
          Validators.required,
          this.validDateValidator.bind(this),
          this.dateFilterValidator(this.dateFilter)  // pass current dateFilter fn
        ]);
        startCtrl.updateValueAndValidity({ onlySelf: true, emitEvent: false });
      }
      if (endCtrl) {
        endCtrl.setValidators([
          Validators.required,
          this.validDateValidator.bind(this),
          this.dateFilterValidator(this.dateFilter)
        ]);
        endCtrl.updateValueAndValidity({ onlySelf: true, emitEvent: false });
      }
      ctrl.updateValueAndValidity({ onlySelf: false, emitEvent: true });
    });
    restrictions.updateValueAndValidity({ onlySelf: false, emitEvent: true });
    this.rewardRuleOverviewForm.updateValueAndValidity();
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
      blackOutId:[null],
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

  dateTimeOverlapValidator(group: AbstractControl) {
    const index = this.timeSlots.controls.indexOf(group as FormGroup);
    const currentStart = new Date(`${this.datePipe.transform(group.get('restrictionStartDateTime')?.value?.value ?? group.get('restrictionStartDateTime')?.value, 'YYYY-MM-dd')}T${group.get('restrictionStartTime')?.value}`);
    const currentEnd = new Date(`${this.datePipe.transform(group.get('restrictionEndDateTime')?.value?.value ?? group.get('restrictionEndDateTime')?.value, 'YYYY-MM-dd')}T${group.get('restrictionEndTime')?.value}`);
    if (!currentStart || !currentEnd) return null;
    for (let i = 0; i < this.timeSlots.length; i++) {
      if (i === index) continue;
      const other = this.timeSlots.at(i);
      const oStart = new Date(`${this.datePipe.transform(other.get('restrictionStartDateTime')?.value?.value ?? other.get('restrictionStartDateTime')?.value, 'YYYY-MM-dd')}T${other.get('restrictionStartTime')?.value}`);
      const oEnd = new Date(`${this.datePipe.transform(other.get('restrictionEndDateTime')?.value?.value ?? other.get('restrictionEndDateTime')?.value, 'YYYY-MM-dd')}T${other.get('restrictionEndTime')?.value}`);
      if (!oStart || !oEnd) continue;

      const overlap = currentStart < oEnd && currentEnd > oStart;
      if (overlap) return { overlapWithAnother: true };
    }
    return null;
  }
  get rewardRuleRestrictions(): FormArray {
    return (this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray);
  }
  get activationSchedule(): FormArray {
    return this.rewardRuleOverviewForm.get("activationSchedule") as FormArray
  }

  getWeekdaysFullName() {
    return ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
  }

  getWeekdays() {
    return ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
  }

  getCorprops(value: IDropdownEvent) {
    if (value?.type != "SEARCH") {
      if (this.editResponseData != undefined && value.data == '') {
        let output: any[]=[]
        for (let index = 0; index < this.editResponseData.properties[0].split(',').length; index++) {
          const element = this.editResponseData.properties[0].split(',')[index];
          output.push(element.trim())
        }
        this.rewardRuleOverviewForm.get('corprop')?.setValue(output);
      }
      else {
        this.rewardRuleOverviewForm.get('corprop')?.setValue(value?.data?.value);
      }
    }
  }

  selectAll(event: any) {
    this.isAllSelected = event;
    if (this.isAllSelected) {
      this.activationSchedule.controls.forEach(x => {
        if (!x.get('isDisable')?.value) {
          x.get('isActive')?.setValue(true);
          if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
            x.get('startTime')?.setValue("00:00");
            x.get('endTime')?.setValue("23:59");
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
    this.rewardRuleOverviewForm.get('activationSchedule')?.markAsDirty();
  }

  get corprops() {
    return this.rewardRuleOverviewForm.get('corprop') as FormArray;
  }

  addDayWiseSchedule(event: any) {
    const control = this.rewardRuleOverviewForm.get('isAddDayWiseSchedule');
    control?.setValue(event);
    control?.markAsTouched();
    control?.markAsDirty();
    if (!control?.value) {
      this.activationSchedule.controls.forEach(x => {
        x.get("startTime")?.setValue("");
        x.get("endTime")?.setValue("");

        this.clearValidatorForActivationStartEndTime(x as FormControl);

        this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
      })
    } else {
      this.activationSchedule.controls.forEach(x => {
        x.get("startTime")?.setValue("00:00");
        x.get("endTime")?.setValue("23:59");

        this.setValidatorForActivationStartEndTime(x as FormControl);

        this.updateValueAndValidityForActivationStartEndTime(x as FormControl);
      })

    }
  }

  addBlackoutDays(event: any) {
    const control = this.rewardRuleOverviewForm.get('isAddRestriction');
    control?.setValue(event);
    control?.markAsTouched();
    control?.markAsDirty();
    this.onCheckboxChange(event);
  }

  setRewardRuleStartDate(value: any) {
    this.rewardRuleOverviewForm.controls['rewardRuleStartDate'].setValue(value?.value);
  }
  setRewardRuleEndDate(value: any) {
    this.rewardRuleOverviewForm.controls['rewardRuleEndDate'].setValue(value?.value);
  }

  onSubmit(isFromCancelButton: boolean = false) {
    if (this.rewardRuleOverviewForm.valid) {
      if (this.rewardRuleOverviewForm.get('isAddRestriction')?.value) {
        const slots = this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray;
        slots.controls.forEach(slot => {
          slot.updateValueAndValidity({ onlySelf: false, emitEvent: true });
        });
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
      if (this.rewardRuleOverviewForm.get('isAddRestriction')?.value) {
        const slots = this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray;
        slots.controls.forEach((x, i) => {
          this.dummyConfigs[i]?.startConfig.control.markAsTouched();
          this.dummyConfigs[i]?.endConfig.control.markAsTouched();
          x.get("restrictionStartDateTime")?.markAsTouched();
          x.get("restrictionStartTime")?.markAsTouched();
          x.get("restrictionEndDateTime")?.markAsTouched();
          x.get("restrictionEndTime")?.markAsTouched();
          x.updateValueAndValidity({ onlySelf: false, emitEvent: true });
        });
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
        this.activationSchedule.controls[index]?.get('startTime')?.setValue("00:00");
        this.activationSchedule.controls[index]?.get('endTime')?.setValue("23:59");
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
      (ctrl) => (ctrl as FormGroup).get('isActive')?.value === true
    );
    this.isAllSelected = allActive;
  }
  resetRestrictionSection() {
    this.rewardRuleRestrictions.controls.forEach((group: AbstractControl,i) => {
      (group as FormGroup).reset();
      this.dummyConfigs[i].startConfig.control.reset();
      this.dummyConfigs[i].endConfig.control.reset();
    });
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
        if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
          activationScheduleObj.startTime = x.get("startTime")?.value;
          activationScheduleObj.endTime = x.get("endTime")?.value;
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
        const startDateIsoString = `${this.datePipe.transform(slot.get("restrictionStartDateTime")?.value?.value ?? slot.get("restrictionStartDateTime")?.value, 'YYYY-MM-dd')}T${slot.get("restrictionStartTime")?.value}`;
        restrictionScheduleeObj.restrictionStartDateTime = startDateIsoString;
        const endDateIsoString = `${this.datePipe.transform(slot.get("restrictionEndDateTime")?.value?.value ?? slot.get("restrictionEndDateTime")?.value, 'YYYY-MM-dd')}T${slot.get("restrictionEndTime")?.value}`;
        restrictionScheduleeObj.restrictionEndDateTime = endDateIsoString;
        restrictionSchedule.push(restrictionScheduleeObj);
      });
    }

    rewardRuleObj.ruleName = (this.rewardRuleOverviewForm.controls['ruleName'].value).trim();
    rewardRuleObj.properties = this.rewardRuleOverviewForm.controls['corprop'].value;
    const rewardStartDateIsoString = `${this.datePipe.transform(this.rewardRuleOverviewForm.controls['rewardRuleStartDate'].value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm.controls['rewardRuleStartTime'].value}`;
    rewardRuleObj.rewardRuleStartDateTime = rewardStartDateIsoString;
    const rewardEndDateIsoString = `${this.datePipe.transform(this.rewardRuleOverviewForm.controls['rewardRuleEndDate'].value, 'YYYY-MM-dd')}T${this.rewardRuleOverviewForm.controls['rewardRuleEndTime'].value}`;
    rewardRuleObj.rewardRuleEndDateTime = rewardEndDateIsoString;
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
            for (let index = 0; index < res?.result?.single[0]?.right.rewardRuleRestrictions.length; index++) {
              const element = res?.result?.single[0]?.right.rewardRuleRestrictions[index];
              let restrictionStartDateTime = this.getDateAndTimePart(element.restrictionStartDateTime);
              let restrictionEndDateTime = this.getDateAndTimePart(element.restrictionEndDateTime);
              this.removeSlot(index);
              this.addSlot();
              let slots = this.rewardRuleRestrictions;
              slots.controls[index].get('restrictionStartDateTime')?.setValue(new Date(restrictionStartDateTime.formattedDate));

              slots.controls[index].get('blackOutId')?.setValue(element.ruleBlackOutId);
              if (restrictionStartDateTime.timePart.includes(RewardRuleConstant.TIMEFORMAT)) {
                slots.controls[index].get('restrictionStartTime')?.setValue(this.extractTimeValue(element.restrictionStartDateTime));
              }
              else {
                slots.controls[index].get('restrictionStartTime')?.setValue(restrictionStartDateTime.timePart);
              }

              slots.controls[index].get('restrictionEndDateTime')?.setValue(new Date(restrictionEndDateTime.formattedDate));

              if (restrictionEndDateTime.timePart.includes(RewardRuleConstant.TIMEFORMAT)) {
                slots.controls[index].get('restrictionEndTime')?.setValue(this.extractTimeValue(element.restrictionEndDateTime));
              }
              else {
                slots.controls[index].get('restrictionEndTime')?.setValue(restrictionEndDateTime.timePart);
              }
            }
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
      ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]));
      ruleid = ruleDetails.ruleId;
      rulestatus = ruleDetails.ruleStatus;
    }
    return { ruleid, rulestatus };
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

  addCustomClassForRestrictionStartDate(slot: any): boolean {
    return slot.get('restrictionStartDateTime')?.hasError('required') ||
      slot.get('restrictionStartDateTime')?.errors?.['invalidDate'] ||
      slot.get('restrictionStartDateTime')?.errors?.['restrictedDate'] ||
      slot.errors?.['resdateRangeInvalid'] ||
      slot.errors?.['outOfRange']
  }

  addCustomClassForRestrictionEndDate(slot: any): boolean {
    return slot.get('restrictionEndDateTime')?.hasError('required') ||
      slot.get('restrictionEndDateTime')?.errors?.['invalidDate'] ||
      slot.get('restrictionEndDateTime')?.errors?.['restrictedDate'] ||
      slot.errors?.['resdateRangeInvalid'] ||
      slot.errors?.['outOfRange']
  }

  addCustomClassForRestrictionStartTime(slot: any): boolean {
    return slot.get('restrictionStartTime')?.hasError('required') ||
      slot.errors?.['resdateRangeInvalid'] ||
      slot.errors?.['outOfRange']
  }

  addCustomClassForRestrictionEndTime(slot: any): boolean {
    return slot.get('restrictionEndTime')?.hasError('required') ||
      slot.errors?.['resdateRangeInvalid'] ||
      slot.errors?.['outOfRange']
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
      let isEditMode:boolean=this.rewardRuleService.isEditOrCopyModeEnable();

      let isResetRequired:boolean=false;

      if ((this.rewardRuleStartDateTime != '' && this.getDateAndTimePart(this.rewardRuleStartDateTime).formattedDate != this.getDateAndTimePart(startDate).formattedDate)
        || (this.rewardRuleEndDateTime != '' && this.getDateAndTimePart(this.rewardRuleEndDateTime).formattedDate != this.getDateAndTimePart(endDate).formattedDate)) {
        isResetRequired = true;       
      }

       this.rewardRuleStartDateTime = startDate;
       this.rewardRuleEndDateTime = endDate;     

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
        const activeDays = dayGroup.get('isActive')?.value;
        const disableActive = dayGroup.get('isDisable')?.value;
        
        const weekdayIndex = this.getWeekdayIndex(weekdayName);

        if (daysInRange.has(weekdayIndex)) {
          dayGroup.get('isDisable')?.setValue(false);

          if (activeDays == false && disableActive == false && !isResetRequired) {
            dayGroup.get('isActive')?.setValue(false);
          }
          else {
            dayGroup.get('isActive')?.setValue(true);
          }

          if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
            dayGroup.get('startTime')?.setValue(dayGroup.get('startTime')?.value == "" ? "00:00" : dayGroup.get('startTime')?.value);
            dayGroup.get('endTime')?.setValue(dayGroup.get('endTime')?.value == "" ? "23:59" : dayGroup.get('endTime')?.value);
            this.setValidatorForActivationStartEndTime(dayGroup as FormControl);
          } else {
            dayGroup.get('startTime')?.setValue("");
            dayGroup.get('endTime')?.setValue("");
            this.clearValidatorForActivationStartEndTime(dayGroup as FormControl);
          }
        } else {
          dayGroup.get('isDisable')?.setValue(true);
          dayGroup.get('isActive')?.setValue(false);
          dayGroup.get('startTime')?.setValue("");
          dayGroup.get('endTime')?.setValue("");
          this.clearValidatorForActivationStartEndTime(dayGroup as FormControl);
        }
        this.updateValueAndValidityForActivationStartEndTime(dayGroup as FormControl);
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
    switch (value?.Action) {
      case 'Cancel':
        this.savedAfterPopup.emit({ saved: false });
        break;
      case "Don't Save":   
        this.editModeProcessInOverviewForm().then(x=>{
          this.proceedWithDontsave.emit({backCall:false});
        })  
        break;
      case 'Save':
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
  async editModeProcessInOverviewForm() {
    try {
      let ruleid: number;
      let ruleDetails: any;
      let rulestatus: string;

      if (this.ruleId != undefined && this.ruleId != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
        ruleid = this.ruleId;
        rulestatus = RewardRuleConstant.DRAFT;
      }
      else {
        ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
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
          this.overviewCancelPopupModelConfig.buttons[1].label = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
          this.cancelButtonPopUpLabel = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
        }

        let output: any[] = []
        for (let index = 0; index < this.editResponseData.properties[0].split(',').length; index++) {
          const element = this.editResponseData.properties[0].split(',')[index];
          output.push(element.trim())
        }
        this.rewardRuleOverviewForm.get('corprop')?.setValue(output);
        this.ruleName.setValue(this.editResponseData.ruleName)
        const startDateTimeValue = this.editResponseData.rewardRuleStartDateTime;
        const endDateTimeValue = this.editResponseData.rewardRuleEndDateTime;
        const { formattedDate, timePart } = this.getDateAndTimePart(startDateTimeValue);
        const dateObj = new Date(formattedDate);
        this.setRewardRuleStartDate({ value: dateObj })
        if (timePart.includes(RewardRuleConstant.TIMEFORMAT)) {
          this.rewardRuleOverviewForm.get('rewardRuleStartTime')?.setValue(this.extractTimeValue(startDateTimeValue));
        }
        else {
          this.rewardRuleOverviewForm.get('rewardRuleStartTime')?.setValue(timePart);
        }
        let endDateAndTime = this.getDateAndTimePart(endDateTimeValue);

        if (endDateAndTime.timePart.includes(RewardRuleConstant.TIMEFORMAT)) {
          this.rewardRuleOverviewForm.get('rewardRuleEndTime')?.setValue(this.extractTimeValue(endDateTimeValue));
        }
        else {
          this.rewardRuleOverviewForm.get('rewardRuleEndTime')?.setValue(endDateAndTime.timePart);
        }
        this.setRewardRuleEndDate({ value: new Date(endDateAndTime.formattedDate) })
        //------------------set daily scheduling---------------------------
        const activationSchedule = this.activationSchedule;
        this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.setValue(false);
        for (let index = 0; index < activationSchedule.controls.length; index++) {
          const element = activationSchedule.controls[index];
          let dayvalue: any = element.get('day')?.value;
          let result = this.editResponseData.activationSchedule.filter(x => x.day === dayvalue)
          if (result != undefined && result.length > 0) {
            if (!this.isEmptyValue(result[0].startTime) && !this.isEmptyValue(result[0].endTime)) {
              element.get('endTime')?.setValue(result[0].endTime.slice(0, 5))
              element.get('startTime')?.setValue(result[0].startTime.slice(0, 5))
              this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.setValue(true);
            }
          }
          else {
            element.get('isActive')?.setValue(true);
            this.toggleDayActive(index);
          }
        }
        if (this.rewardRuleOverviewForm.get('isAddDayWiseSchedule')?.value) {
          const defaultStart = '00:00';
          const defaultEnd = '23:59';
          for (let index = 0; index < activationSchedule.controls.length; index++) {
            const element = activationSchedule.controls[index];
            const start = element.get('startTime')?.value;
            const end = element.get('endTime')?.value;
            if (!start || !end) {
              element.get('startTime')?.setValue(defaultStart);
              element.get('endTime')?.setValue(defaultEnd);
            }
          }
        }
        if (this.editResponseData.rewardRuleRestrictions != undefined && this.editResponseData.rewardRuleRestrictions != null && this.editResponseData.rewardRuleRestrictions.length > 0) { 
          this.rewardRuleOverviewForm.get('isAddRestriction')?.setValue(true);         
          for (let index = 0; index < this.editResponseData.rewardRuleRestrictions.length; index++) {
            const element = this.editResponseData.rewardRuleRestrictions[index];
            let restrictionStartDateTime = this.getDateAndTimePart(element.restrictionStartDateTime);
            let restrictionEndDateTime = this.getDateAndTimePart(element.restrictionEndDateTime);            
            this.removeSlot(index);
            this.addSlot();
            let slots = this.rewardRuleRestrictions;// this.rewardRuleOverviewForm.get('rewardRuleRestrictions') as FormArray;
            slots.controls[index].get('restrictionStartDateTime')?.setValue(new Date(restrictionStartDateTime.formattedDate));

            slots.controls[index].get('blackOutId')?.setValue(element.ruleBlackOutId);
            if (restrictionStartDateTime.timePart.includes(RewardRuleConstant.TIMEFORMAT)) {
              slots.controls[index].get('restrictionStartTime')?.setValue(this.extractTimeValue(element.restrictionStartDateTime));
            }
            else {
              slots.controls[index].get('restrictionStartTime')?.setValue(restrictionStartDateTime.timePart);
            }

            slots.controls[index].get('restrictionEndDateTime')?.setValue(new Date(restrictionEndDateTime.formattedDate));

            if (restrictionEndDateTime.timePart.includes(RewardRuleConstant.TIMEFORMAT)) {
              slots.controls[index].get('restrictionEndTime')?.setValue(this.extractTimeValue(element.restrictionEndDateTime));
            }
            else {
              slots.controls[index].get('restrictionEndTime')?.setValue(restrictionEndDateTime.timePart);
            }
          }
        }
        this.rewardRuleOverviewForm.markAsPristine();
        this.rewardRuleOverviewForm.markAsUntouched();
        this.rewardRuleOverviewForm.updateValueAndValidity();
        this.showLoader = false;
      }
    }
    catch (error) {
      this.showLoader = false;
      this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
      (document.querySelector('#error-snackbar-wrapper button') as HTMLElement)?.click();
    }
  }
  private getDateAndTimePart(input: any): any {
    const dateObj =
    // input
    new Date(input);    
    const datePart = dateObj.toLocaleDateString('en-US');
    // Extract time components
    const timePart = dateObj.toLocaleTimeString('en-US', {
      hour: '2-digit',
      minute: '2-digit',
      hourCycle: 'h24'
    }); // e.g., "02:00 AM"
    const dateObNew = new Date(datePart);
    // Extract year, month, and day
    const year = dateObNew.getFullYear();
    const month = String(dateObNew.getMonth() + 1).padStart(2, '0');
    const day = String(dateObNew.getDate()).padStart(2, '0');
    const formattedDate = `${year}-${month}-${day}`;   
    return { formattedDate, timePart };
  }

  private extractTimeValue(input: any):any {
    const isoString = input;

    // Parse into a Date object
    const dateObj = new Date(isoString);

    // Get hours and minutes in 24-hour format
    const hours = String(dateObj.getHours()).padStart(2, '0');
    const minutes = String(dateObj.getMinutes()).padStart(2, '0');

    // Format as "HH:mm"
    const time24 = `${hours}:${minutes}`;
    return time24;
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
  isAddRestrictionDisable(): boolean | undefined {
    if (this.activationSchedule.errors?.['noDayActive']) {
      this.rewardRuleOverviewForm.get('isAddRestriction')?.disable();
      return this.rewardRuleOverviewForm.get('isAddRestriction')?.disabled;
    } else {
      this.rewardRuleOverviewForm.get('isAddRestriction')?.enable();
      return false;
    }
  }
}
