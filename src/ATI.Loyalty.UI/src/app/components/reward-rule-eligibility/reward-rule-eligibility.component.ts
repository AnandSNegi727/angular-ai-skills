import { Component, EventEmitter, Input, Output, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { CategoryDetail, PlayerEligibility, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { DatePipe } from '@angular/common';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';

@Component({
  selector: 'app-reward-rule-eligibility',
  templateUrl: './reward-rule-eligibility.component.html',
  styleUrls: ['./reward-rule-eligibility.component.css'],
  providers: [DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardRuleEligibilityComponent {
  maxlength: number = 3;

  @Output() saveEligibility = new EventEmitter<RewardRule>();
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() backEligibility = new EventEmitter<boolean>();
  @Output() confirmNavigation = new EventEmitter<boolean>();
  @Output() savedAfterPopup = new EventEmitter<{ saved: boolean, isvalid?: string }>();
  selectedRadioOption: string = "AND";
  minimumEnrollmentAge: number = 18;
  minimumNumericValue: number = 1;
  errorSnackbarConfig: any = {};
  eligibilitySearchBarConfig: ISearchBarConfig = {
    id: "search-bar",
    placeholder: "Search",
    type: "text",
    size: "small",
    control: new FormControl()
  }
  finalSaveString: string[] = [];
  cancelPopupModelConfig: IPopUpDialogData = {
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
        color: "primary",
        show: true,
        actionType: "discard",
        id: "discard",
        type: "primary",
        size: "medium"
      }
    ],
    mobileButtonAlignment: "horizontal",
    projectedContent: false,
    popUpType: "Message"
  }
  controlNames: string[] = [];
  categoryName: string = "";
  customOptions = [{ label: "Meets All Conditions", value: "AND" }, { label: "Meets Any of the Following Conditions", value: "OR" }];
  checkboxItems: { label: string, isChecked: boolean }[] = [];
  originalCheckboxItems: { label: string, isChecked: boolean }[] = [];
  CategoryDetail: CategoryDetail[];
  groupedFields: { [displayName: string]: CategoryDetail[] } = {};
  eligibilityDynamicForm!: FormGroup;
  dropdownControlType: string = "DropDown";
  textControlType: string = "TextBox";
  dateTimeControlType: string = "DateTime";
  currentTier: string = "@Tier";
  dominantProperty: string = "@DominantProperty";
  groupName: string = "@fn_IsPlayerInGroup";
  age: string = "@Age";
  birthday: string = "@Birthday";
  lastPlayDate: string = "@LastPlayDate";
  tripCount: string = "@fn_NumberOfTrips";
  enrollmentDate: string = "@EnrollmentDate";
  birthdayDisplayName: string = "Birthday";
  lastPlayDateDisplayName: string = "Last Play Date";
  ageDisplayName: string = "Age";
  clubEnrollmentDateDisplayName: string = "Club Enrollment Date";
  tripCountDisplayName: string = "Trip Count";
  constructor(public rewardruleHelper: RewardRuleHelper, private router: Router, private datePipe: DatePipe, private rewardRuleService: RewardruleService, private fb: FormBuilder, public authService: AuthService) {
  }
  ngOnInit() {
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE, 0);
    this.eligibilityDynamicForm = this.fb.group({});
    this.getPlayerProfileControl();
    this.getEnrollmentOtherConfiguration();
  }

  getEnrollmentOtherConfiguration() {
    let urlname: string = `${environment.web_api_url}${environment.web_backendeapi_url}MetaData/EnrollmentOtherConfiguration`;
    this.rewardRuleService.GetEnrollmentOtherConfiguration(urlname).subscribe({
      next: (response: any) => {
        this.minimumEnrollmentAge = response?.Result[0]?.MinEnrollmentAge;
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
      }
    });
  }
  buildEligibilityDynamicForm() {
    this.CategoryDetail.forEach((field, index) => {
      const uniqueControlName = `${field.name}_${field.controlSortOrder}`;
      this.controlNames.push(uniqueControlName);
      this.eligibilityDynamicForm.addControl(uniqueControlName, new FormControl(''));
      if (field.controlType == this.textControlType) {
        this.eligibilityDynamicForm.get(uniqueControlName)?.valueChanges.subscribe((value: string) => {
          const numericValue = value?.replace(/[^0-9]/g, '');
          const trimmedValue = numericValue?.slice(0, this.maxlength);
          if (value !== trimmedValue) {
            this.eligibilityDynamicForm.get(uniqueControlName)?.setValue(trimmedValue, { emitEvent: false });
          }
        });

      }
    });
    this.applyDateRangeValidators();
  }


  getPlayerProfileControl() {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/eligibility`;
    this.rewardRuleService.GetRewardRuleEligibility(urlname).subscribe({
      next: (response: any) => {
        this.CategoryDetail = response?.result?.single[0]?.categoryDetails;
        this.categoryName = response?.result?.single[0]?.category;
        this.CategoryDetail?.forEach(item => {
          if (item.controlType == this.dropdownControlType) {
            item.dataValueCustom = item.dataValue?.map(itm => ({
              label: itm.Value,
              value: itm.UniqueID
            })) ?? null;
          }
          item.isChecked = false;
          if (item.controlType == this.dropdownControlType) {
            item.dropdownConfig = {
              suffixIcon: "at-down",
              placeholder: "Select",
              dropdownControl: new FormControl(),
              multiple: (item.name == this.currentTier || item.name == this.dominantProperty || item.name == this.groupName) ? true : false,
              showSearch: true,
              valueSelector: {
                viewValue: "label",
                value: "value"
              },
              list: item.dataValueCustom?.sort((a, b) => a.label.localeCompare(b.label)) ?? null
            };
          }
          if (item.controlType == this.textControlType) {
            item.inputConfig = {
              id: "inputField",
              size: "large",
              disabled: false,
              showError: false,
              control: new FormControl(),
            }
          }
          if (item.controlType == this.dateTimeControlType) {
            item.dtConfig = {
              isDefaultValueBlank: true,
              id: "datepicker",
              placeholder: "Select",
              dateFormat: "MM/DD/YYYY",
              control: new FormControl(),
            }
          }
        });

        this.CategoryDetail?.forEach(item => {
          if (this.checkboxItems.filter(x => x.label === item.displayName)?.length == 0)
            this.checkboxItems.push({ label: item.displayName, isChecked: false });
        })
        this.originalCheckboxItems = this.checkboxItems;
        this.groupAndSortCategoryDetails(this.CategoryDetail);


        this.buildEligibilityDynamicForm();
        this.CategoryDetail.forEach(x => {
          if (x.controlType == this.dropdownControlType) {
            x.dropdownConfig.dropdownControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
          }
          if (x.controlType == this.dateTimeControlType) {
            x.dtConfig.control = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
          }
          if (x.controlType == this.textControlType) {
            x.inputConfig.control = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
          }
        })
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
      }
    });
  }

  groupAndSortCategoryDetails(details: CategoryDetail[]) {
    const grouped: { [displayName: string]: CategoryDetail[] } = {};

    for (const item of details) {
      const key = item.displayName;
      if (!grouped[key]) {
        grouped[key] = [];
      }
      grouped[key].push(item);
    }
    for (const key in grouped) {
      grouped[key].sort((a, b) => Number(a.controlSortOrder) - Number(b.controlSortOrder));
    }

    this.groupedFields = grouped;
  }

  getGroupedKeys(): string[] {
    return Object.keys(this.groupedFields);
  }

  getFilteredGroupedKeys(): string[] {
    return this.getGroupedKeys().filter(key =>
      this.groupedFields[key]?.some(field => field.isChecked)
    );
  }

  getCheckedFields(groupKey: string): CategoryDetail[] {
    return this.groupedFields[groupKey]?.filter(field => field.isChecked);
  }

  addCustomValidators(controlType: string, controlName: FormControl) {
    if (controlType == this.dateTimeControlType) {
      controlName.setValidators([Validators.required, this.validDateValidator]);
      controlName.updateValueAndValidity();
    }
    else if (controlType == this.textControlType) {
      controlName.setValidators([Validators.required, Validators.maxLength(3)])
      controlName.updateValueAndValidity();
    } else {
      controlName.setValidators([Validators.required])
      controlName.updateValueAndValidity();
    }
  }

  minValueValidator(min: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = Number(control.value);
      if (isNaN(value)) return { minValue: { requiredMin: min, actual: control.value } };

      return value < min ? { minValue: { requiredMin: min, actual: value } } : null;
    };
  }

  removeCustomValidators(controlType: string, controlName: FormControl) {
    controlName.clearValidators();
    controlName.updateValueAndValidity();
  }

  getSelectedItems(displayname: string, isChecked: boolean) {
    var categoryItems: CategoryDetail[] = this.CategoryDetail.filter(item => item.displayName == displayname);
    if (isChecked) {
      if (displayname == this.birthdayDisplayName || displayname == this.lastPlayDateDisplayName) {
        categoryItems.forEach(x => {
          if (x.controlType == this.dateTimeControlType) {
            x.isChecked = false;
            x.dtConfig.control?.reset();
            var control: FormControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
            control.reset();
            this.removeCustomValidators(x.controlType, control);
          } else if (x.controlType == this.dropdownControlType) {
            x.isChecked = true;
            x.dropdownConfig.dropdownControl?.reset();
            var control: FormControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
            control.reset();
            this.addCustomValidators(x.controlType, control);
          }
        })
      } else if (displayname == this.ageDisplayName) {
        categoryItems.forEach(x => {
          x.isChecked = true;
          if (x.controlType == this.dateTimeControlType)
            x.dtConfig.control.reset();
          else if (x.controlType == this.dropdownControlType)
            x.dropdownConfig.dropdownControl?.reset();
          var control: FormControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
          control.reset();
          this.addCustomValidators(x.controlType, control);
        })
        categoryItems.sort((a, b) => Number(a.controlSortOrder) - Number(b.controlSortOrder));
        if (categoryItems.length === 2) {
          var control: FormControl = this.eligibilityDynamicForm?.get(`${categoryItems[0].name}_${categoryItems[0].controlSortOrder}`) as FormControl;
          control.reset();
          const existingValidators = control.validator ? [control.validator] : [];
          control.setValidators([
            ...existingValidators,
            this.minValueValidator(this.minimumEnrollmentAge)
          ]);
          control.updateValueAndValidity();
        }
      } else if (displayname == this.tripCountDisplayName) {

        categoryItems.forEach(x => {
          x.isChecked = true;
          if (x.controlType == this.dateTimeControlType)
            x.dtConfig.control.reset();
          else if (x.controlType == this.dropdownControlType)
            x.dropdownConfig.dropdownControl?.reset();
          var control: FormControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
          control.reset();
          this.addCustomValidators(x.controlType, control);
          if (x.controlType == this.textControlType && x.displayName == this.tripCountDisplayName) {
            const existingValidators = control.validator ? [control.validator] : [];
            control.setValidators([
              ...existingValidators,
              this.minValueValidator(this.minimumNumericValue)
            ]);
            control.updateValueAndValidity();
          }
        })
      } else {
        categoryItems.forEach(x => {
          x.isChecked = true;
          if (x.controlType == this.dateTimeControlType)
            x.dtConfig.control.reset();
          else if (x.controlType == this.dropdownControlType)
            x.dropdownConfig.dropdownControl?.reset();
          var control: FormControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
          control.reset();
          this.addCustomValidators(x.controlType, control);
        })
      }
    } else {
      categoryItems.forEach(x => {
        x.isChecked = false;
        var control: FormControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
        control.reset();
        this.removeCustomValidators(x.controlType, control);
        control.clearValidators();
        control.updateValueAndValidity();
      })
    }
  }

  getColumnClass(displayName: string, controlType: string): string {
    if (displayName === this.tripCountDisplayName && controlType === this.dateTimeControlType) {
      return 'col-md-2';
    } else {
      return 'col-md-3';
    }
  }

  removeEligibilityControl(key: string) {
    this.CategoryDetail?.forEach(field => {
      if (field.displayName === key) {
        field.isChecked = false;
        const filteredData: CategoryDetail = this.filterByMultipleFields(this.CategoryDetail, { name: field.name, controlSortOrder: field.controlSortOrder, controlType: this.dateTimeControlType })[0] as CategoryDetail;
        filteredData?.dtConfig.control.reset();
        filteredData?.dtConfig.control.updateValueAndValidity();
        var control: FormControl = this.eligibilityDynamicForm?.get(`${field.name}_${field.controlSortOrder}`) as FormControl;
        control.reset();
        control.updateValueAndValidity();
        this.removeCustomValidators(field.controlType, control);
      }
    });
    const index = this.checkboxItems?.findIndex(item =>
      item.label === key && item.isChecked === true
    );
    this.checkboxItems[index].isChecked = false;
  }

  submitForm(isFromCancelButton: boolean = false, isFromBackButton: boolean = false) {
    if (this.eligibilityDynamicForm.valid) {
      this.setDataForSave(isFromCancelButton, isFromBackButton);
    } else {
      this.CategoryDetail.forEach(item => {
        if (item.isChecked) {
          if (item.controlType == this.dateTimeControlType) {
            item.dtConfig.control.markAllAsTouched();
          }
          var control: FormControl = this.eligibilityDynamicForm?.get(`${item.name}_${item.controlSortOrder}`) as FormControl;
          control.markAllAsTouched();
        }
      })
    }
  }

  getControlName(field: any) {
    return this.eligibilityDynamicForm?.get(`${field.name}_${field.controlSortOrder}`) as FormControl;
  }

  dateChange(field: CategoryDetail, value: any) {
    var control: FormControl = this.eligibilityDynamicForm?.get(`${field.name}_${field.controlSortOrder}`) as FormControl;
    control.setValue(value?.value);
  }

  getDtConfigTouchedValue(field: CategoryDetail): boolean {
    const filteredData: CategoryDetail = this.filterByMultipleFields(this.CategoryDetail, { name: field.name, controlSortOrder: field.controlSortOrder, controlType: this.dateTimeControlType })[0] as CategoryDetail;
    return filteredData?.dtConfig.control.touched;
  }

  filterByMultipleFields(array: any[], criteria: { [key: string]: any }) {
    return array.filter(item =>
      Object.entries(criteria).every(([key, value]) => item[key] === value)
    );
  }

  validDateValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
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

  onSearch(data: any) {
    if (!data?.data || !data.data.trim()) {
      this.checkboxItems = [...this.originalCheckboxItems];
    } else {
      this.checkboxItems = this.originalCheckboxItems.filter(item =>
        item.label.trim().toLowerCase().includes(data.data.toString().trim().toLowerCase())
      );
    }
  }

  setCustomLabel(name: string, controlSortOrder: string): string {
    if (name == this.age || name == this.enrollmentDate) {
      var controls: CategoryDetail[] = this.CategoryDetail.filter(x => x.name == name);
      controls.sort((a, b) => Number(a.controlSortOrder) - Number(b.controlSortOrder));
      if (controls.length === 2) {
        if (controls[0].name == name && controls[0].controlSortOrder == controlSortOrder)
          return `${controls[0].displayName}` + ' - From ';
        if (controls[1].name == name && controls[1].controlSortOrder == controlSortOrder)
          return `${controls[0].displayName}` + ' - To ';
      }
    } else if (name == this.birthday || name == this.lastPlayDate || name == this.tripCount) {
      var controls: CategoryDetail[] = this.CategoryDetail.filter(x => x.name == name && x.controlType == this.dateTimeControlType);
      controls.sort((a, b) => Number(a.controlSortOrder) - Number(b.controlSortOrder));
      if (controls.length === 2) {
        if (controls[0].name == name && controls[0].controlSortOrder == controlSortOrder)
          return 'From';
        if (controls[1].name == name && controls[1].controlSortOrder == controlSortOrder)
          return 'To';
      }

    }
    return '';
  }

  getControlByDisplayName(displayName: string): boolean {
    const matchedField = this.CategoryDetail.find(field => field.displayName === displayName);

    if (matchedField && matchedField.name) {
      var data: FormControl = this.eligibilityDynamicForm.get(`${matchedField.name}_${matchedField.controlSortOrder}`) as FormControl;
      if (data?.invalid && (matchedField.controlType == this.dateTimeControlType ? matchedField.dtConfig.control.touched : data?.touched))
        return true;
    }

    return false;
  }


  getFormControlByDisplay(displayName: string): FormControl {
    var control: FormControl = new FormControl();
    const matchedField = this.CategoryDetail.find(field => field.displayName === displayName);
    if (matchedField && matchedField.name)
      return this.eligibilityDynamicForm.get(`${matchedField.name}_${matchedField.controlSortOrder}`) as FormControl;
    return control;
  }

  applyDateRangeValidators() {
    const dateRangeFields = [this.birthdayDisplayName, this.lastPlayDateDisplayName, this.clubEnrollmentDateDisplayName, this.tripCountDisplayName];

    dateRangeFields.forEach((label) => {
      const fields = this.CategoryDetail
        .filter(f => f.displayName === label && f.controlType === this.dateTimeControlType);

      if (fields.length === 2) {
        const sortedFields = [...fields].sort((a, b) => +a.controlSortOrder - +b.controlSortOrder);
        const fromKey = `${sortedFields[0].name}_${sortedFields[0].controlSortOrder}`;
        const toKey = `${sortedFields[1].name}_${sortedFields[1].controlSortOrder}`;

        this.applyFlatDateRangeValidator(fromKey, toKey);
      }
    });

    const ageFields = this.CategoryDetail.filter(x => x.displayName == this.ageDisplayName && x.controlType == this.textControlType)
    if (ageFields?.length == 2) {
      const sortedFields = [...ageFields].sort((a, b) => +a.controlSortOrder - +b.controlSortOrder);
      const fromKey = `${sortedFields[0].name}_${sortedFields[0].controlSortOrder}`;
      const toKey = `${sortedFields[1].name}_${sortedFields[1].controlSortOrder}`;
      this.ageRangeValidator(fromKey, toKey);
    }
  }

  applyFlatDateRangeValidator(fromKey: string, toKey: string) {
    this.eligibilityDynamicForm.valueChanges.subscribe(() => {
      const fromCtrl = this.eligibilityDynamicForm.get(fromKey);
      const toCtrl = this.eligibilityDynamicForm.get(toKey);

      const fromValue = fromCtrl?.value;
      const toValue = toCtrl?.value;

      if (!fromValue || !toValue) {
        if (fromCtrl?.errors?.['dateRangeInvalid']) {
          const updatedFromErrors = { ...fromCtrl.errors };
          delete updatedFromErrors['dateRangeInvalid'];
          fromCtrl.setErrors(Object.keys(updatedFromErrors).length ? updatedFromErrors : null);
        }

        if (toCtrl?.errors?.['dateRangeInvalid']) {
          const updatedToErrors = { ...toCtrl.errors };
          delete updatedToErrors['dateRangeInvalid'];
          toCtrl.setErrors(Object.keys(updatedToErrors).length ? updatedToErrors : null);
        }

        return;
      }

      const fromDate = new Date(fromValue);
      const toDate = new Date(toValue);

      if (fromDate > toDate) {
        fromCtrl?.setErrors({ ...fromCtrl.errors, dateRangeInvalid: true });
        toCtrl?.setErrors({ ...toCtrl.errors, dateRangeInvalid: true });
      } else {
        if (fromCtrl?.errors?.['dateRangeInvalid']) {
          const updatedFromErrors = { ...fromCtrl.errors };
          delete updatedFromErrors['dateRangeInvalid'];
          fromCtrl.setErrors(Object.keys(updatedFromErrors).length ? updatedFromErrors : null);
        }

        if (toCtrl?.errors?.['dateRangeInvalid']) {
          const updatedToErrors = { ...toCtrl.errors };
          delete updatedToErrors['dateRangeInvalid'];
          toCtrl.setErrors(Object.keys(updatedToErrors).length ? updatedToErrors : null);
        }
      }
    });
  }

  onChangeDropdownValue(field: CategoryDetail, data: any): any {
    switch (field.name) {
      case this.birthday:
        if (field.dropdownConfig.dropdownControl?.value == 'Select date range') {
          this.CategoryDetail?.forEach(item => {
            if (item.name == field.name && item.controlType == this.dateTimeControlType) {
              item.isChecked = true;
              const filteredData: CategoryDetail = this.filterByMultipleFields(this.CategoryDetail, { name: item.name, controlSortOrder: item.controlSortOrder, controlType: this.dateTimeControlType })[0] as CategoryDetail;
              filteredData?.dtConfig.control.reset();
              var control: FormControl = this.eligibilityDynamicForm?.get(`${item.name}_${item.controlSortOrder}`) as FormControl;
              control.reset();
              this.addCustomValidators(item.controlType, control);
            }
          });
        } else {
          this.CategoryDetail?.forEach(item => {
            if (item.displayName == field.displayName && item.controlType == this.dateTimeControlType) {
              item.isChecked = false;
              const filteredData: CategoryDetail = this.filterByMultipleFields(this.CategoryDetail, { name: item.name, controlSortOrder: item.controlSortOrder, controlType: this.dateTimeControlType })[0] as CategoryDetail;
              filteredData?.dtConfig.control.reset();
              var control: FormControl = this.eligibilityDynamicForm?.get(`${item.name}_${item.controlSortOrder}`) as FormControl;
              control.reset();
              this.removeCustomValidators(item.controlType, control);
            }
          });
        }
        break;
      case this.lastPlayDate:
        if (field.dropdownConfig.dropdownControl?.value == 'In-between') {
          this.CategoryDetail?.forEach(item => {
            if (item.name == field.name && item.controlType == this.dateTimeControlType) {
              item.isChecked = true;
              const filteredData: CategoryDetail = this.filterByMultipleFields(this.CategoryDetail, { name: item.name, controlSortOrder: item.controlSortOrder, controlType: this.dateTimeControlType })[0] as CategoryDetail;
              filteredData?.dtConfig.control.reset();
              var control: FormControl = this.eligibilityDynamicForm?.get(`${item.name}_${item.controlSortOrder}`) as FormControl;
              control.reset();
              this.addCustomValidators(item.controlType, control);
            }
          });
        } else {
          var filteredData: CategoryDetail[] = this.CategoryDetail.filter(x => x.name == field.name && x.controlType == this.dateTimeControlType);
          filteredData.sort((a, b) => Number(a.controlSortOrder) - Number(b.controlSortOrder));
          if (filteredData.length === 2) {
            filteredData[0].isChecked = true;
            filteredData[0]?.dtConfig.control.reset();
            var control: FormControl = this.eligibilityDynamicForm?.get(`${filteredData[0].name}_${filteredData[0].controlSortOrder}`) as FormControl;
            control.reset();
            this.addCustomValidators(filteredData[0].controlType, control);
            //second field will show in case of between
            filteredData[1].isChecked = false;
            filteredData[1]?.dtConfig.control.reset();
            var control: FormControl = this.eligibilityDynamicForm?.get(`${filteredData[1].name}_${filteredData[1].controlSortOrder}`) as FormControl;
            control.reset();
            this.removeCustomValidators(filteredData[1].controlType, control);
          }
        }
        break;
      case this.tripCount:
        if (field.dropdownConfig.dropdownControl?.value == '=' || field.dropdownConfig.dropdownControl?.value == '<') {
          this.updateMinValueForTripCount(1);
        } else {
          this.updateMinValueForTripCount(0);
        }
        break;

    }
  }

  cancelConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.router.navigate(['/rewardrulelist']);
        break;
      case 'Save as Draft':
        this.submitForm(true, false);
        break;
    }
  }

  backConfirmation(value: any) {
    switch (value?.Action) {
      case 'Cancel':
        this.savedAfterPopup.emit({ saved: false });
        break;
      case "Don't Save":
        this.backEligibility.emit(false);
        break;
      case 'Save':
        this.CategoryDetail.forEach(item => {
          if (item.isChecked) {
            if (item.controlType === this.dateTimeControlType && item.dtConfig?.control) {
              item.dtConfig.control.markAllAsTouched();
            }

            const control = this.eligibilityDynamicForm.get(`${item.name}_${item.controlSortOrder}`) as FormControl;
            if (control) {
              control.markAllAsTouched();
            }
          }
        });
        if (this.eligibilityDynamicForm.invalid) {
          this.savedAfterPopup.emit({ saved: false, isvalid: 'invalid' });
        } else {
          this.submitForm(false, true);
          this.savedAfterPopup.emit({ saved: true });
        }
        break;
      case '':
        this.savedAfterPopup.emit({ saved: false });
        break;
    }
  }

  backFromEligibility() {
    const hasUnsavedChanges = this.hasVisibleDirtyOrInvalidControls();
    if (hasUnsavedChanges || this.eligibilityDynamicForm.touched) {
      (document.querySelector('#back-button-modal button') as HTMLElement).click();
    } else {
      this.backEligibility.emit();
    }
  }

  public checkDirtyAndConfirmNavigation() {
    const hasUnsavedChanges = this.hasVisibleDirtyOrInvalidControls();
    if (hasUnsavedChanges || this.eligibilityDynamicForm.touched) {
      (document.querySelector('#back-button-modal button') as HTMLElement).click();
      this.confirmNavigation.emit(false);
      return false;
    } else {
      this.confirmNavigation.emit(true);
      return true;
    }
  }

  private hasVisibleDirtyOrInvalidControls(): boolean {
    return this.CategoryDetail.some(item => {
      if (item.isChecked) {
        let control: FormControl;
        if (item.controlType === this.dateTimeControlType) {
          if (item.dtConfig && item.dtConfig.control) {
            const dtControl = item.dtConfig.control;
            return dtControl.dirty || dtControl.invalid;
          }
        }
        control = this.eligibilityDynamicForm.get(`${item.name}_${item.controlSortOrder}`) as FormControl;
        if (control) {
          return control.dirty || control.invalid;
        }
      }

      return false;
    });
  }

  cancelFromEligibility() {
    (document.querySelector('#cancel-button-modal button') as HTMLElement).click();
  }

  setDataForSave(isFromCancelButton: boolean = false, isFromBackButton: boolean = false) {
    this.finalSaveString = [];
    this.groupAndSortCategoryDetails(this.CategoryDetail);

    const handledFields = new Set<string>();

    for (const displayName in this.groupedFields) {
      const categoryDetails = this.groupedFields[displayName];

      for (const field of categoryDetails) {
        if (!field.isChecked || handledFields.has(field.name)) continue;

        const condition = this.buildCondition(field);
        if (condition) {
          this.finalSaveString.push(condition);
          handledFields.add(field.name);
        }
      }
    }

    this.savePlayerEligibility(this.finalSaveString, isFromCancelButton, isFromBackButton);
    const value = this.finalSaveString.map(cond => `(${cond})`).join(` ${this.selectedRadioOption} `);
  }

  buildCondition(field: any): string {
    const controlKey = `${field.name}_${field.controlSortOrder}`;
    const value = this.eligibilityDynamicForm.get(controlKey)?.value;
    if (!value) return '';

    switch (field.name) {
      case this.currentTier:
      case this.dominantProperty:
      case this.groupName:
        if (Array.isArray(value) && value.length > 0) {
          return value.map(v => `${field.name} = ${v}`).join(' OR ');
        }
        break;

      case this.birthday: {
        const dropdownVal = this.eligibilityDynamicForm.get(`@Birthday_2`)?.value;
        const from = this.datePipe.transform(this.eligibilityDynamicForm.get(`@Birthday_3`)?.value, 'YYYY-MM-dd');
        const to = this.datePipe.transform(this.eligibilityDynamicForm.get(`@Birthday_4`)?.value, 'YYYY-MM-dd');

        if (dropdownVal === 'Select date range' && from && to) {
          return `${this.birthday} > ${from} AND ${this.birthday} < ${to}`;
        } else if (dropdownVal) {
          return `${this.birthday} = ${dropdownVal}`;
        }
        break;
      }

      case this.lastPlayDate: {
        const operator = this.eligibilityDynamicForm.get(`@LastPlayDate_2`)?.value;
        const date = this.datePipe.transform(this.eligibilityDynamicForm.get(`@LastPlayDate_3`)?.value, 'YYYY-MM-dd');
        if (operator && date) {
          return `${this.lastPlayDate} ${operator} ${date}`;
        }
        break;
      }

      case this.tripCount: {
        const operator = this.eligibilityDynamicForm.get(`@fn_NumberOfTrips_2`)?.value;
        const textValue = this.eligibilityDynamicForm.get(`@fn_NumberOfTrips_3`)?.value;
        const from = this.datePipe.transform(this.eligibilityDynamicForm.get(`@fn_NumberOfTrips_4`)?.value, 'YYYY-MM-dd');
        const to = this.datePipe.transform(this.eligibilityDynamicForm.get(`@fn_NumberOfTrips_5`)?.value, 'YYYY-MM-dd');
        if (from && to && operator && textValue) {
          return `${this.tripCount} > ${from} AND ${this.tripCount} < ${to} AND ${this.tripCount} ${operator} ${textValue}`;
        }
        break;
      }

      case this.enrollmentDate: {
        const from = this.datePipe.transform(this.eligibilityDynamicForm.get(`@EnrollmentDate_2`)?.value, 'YYYY-MM-dd');
        const to = this.datePipe.transform(this.eligibilityDynamicForm.get(`@EnrollmentDate_3`)?.value, 'YYYY-MM-dd');
        if (from && to) {
          return `${this.enrollmentDate} > ${from} AND ${this.enrollmentDate} < ${to}`;
        }
        break;
      }

      case this.age: {
        const from = this.eligibilityDynamicForm.get(`@Age_2`)?.value;
        const to = this.eligibilityDynamicForm.get(`@Age_3`)?.value;
        if (from && to) {
          return `${this.age} > ${from} AND ${this.age} < ${to}`;
        }
        break;
      }

      default:
        return `${field.name} = ${value}`;
    }

    return '';
  }

  isGroupRequiredInvalid(groupKeys: string[]): boolean {
    return groupKeys.some(key => {
      const control = this.eligibilityDynamicForm.get(key);
      const lastUnderscoreIndex = key.lastIndexOf("_");
      const fieldName = key.substring(0, lastUnderscoreIndex);
      const sortOrder = key.substring(lastUnderscoreIndex + 1);
      const matchedField = this.CategoryDetail.find(field => field.name === fieldName && field.controlSortOrder == sortOrder) ?? {} as CategoryDetail;

      const isTouched = matchedField.controlType === this.dateTimeControlType
        ? this.getDtConfigTouchedValue(matchedField)
        : control?.touched;

      return control && isTouched && control.hasError('required');
    });
  }

  isGroupInvalidDate(groupKeys: string[]): boolean {
    return groupKeys.some(key => {
      const control = this.eligibilityDynamicForm.get(key);
      const lastUnderscoreIndex = key.lastIndexOf("_");
      const fieldName = key.substring(0, lastUnderscoreIndex);
      const sortOrder = key.substring(lastUnderscoreIndex + 1);
      const matchedField = this.CategoryDetail.find(field => field.name === fieldName && field.controlSortOrder == sortOrder) ?? {} as CategoryDetail;

      const isTouched = matchedField.controlType === this.dateTimeControlType
        ? this.getDtConfigTouchedValue(matchedField)
        : control?.touched;

      return control && isTouched && !control.hasError('required') && control.hasError('invalidDate');
    });
  }

  isAgeMinimum(groupKeys: string[]): boolean {
    return groupKeys.some(key => {
      const control = this.eligibilityDynamicForm.get(key);
      const lastUnderscoreIndex = key.lastIndexOf("_");
      const fieldName = key.substring(0, lastUnderscoreIndex);
      const sortOrder = key.substring(lastUnderscoreIndex + 1);
      const matchedField = this.CategoryDetail.find(field => field.name === fieldName && field.controlSortOrder == sortOrder) ?? {} as CategoryDetail;

      const isTouched = control?.touched;

      return control && isTouched && !control.hasError('required') && control.hasError('minValue');
    });
  }

  isMinimumNumericValue(groupKeys: string[]): boolean {
    return groupKeys.some(key => {
      const control = this.eligibilityDynamicForm.get(key);
      const lastUnderscoreIndex = key.lastIndexOf("_");
      const fieldName = key.substring(0, lastUnderscoreIndex);
      const sortOrder = key.substring(lastUnderscoreIndex + 1);
      const matchedField = this.CategoryDetail.find(field => field.name === fieldName && field.controlSortOrder == sortOrder) ?? {} as CategoryDetail;

      const isTouched = control?.touched;

      return control && isTouched && !control.hasError('required') && control.hasError('minValue');
    });
  }

  getControlGroupKeys(baseName: string): string[] {
    const matchedField = this.CategoryDetail.find(field => field.displayName === baseName) ?? {} as CategoryDetail;
    const keys = Object.keys(this.eligibilityDynamicForm.controls).filter(key => key.startsWith(matchedField?.name ?? ""));
    return keys;
  }

  savePlayerEligibility(data: string[], isFromCancelButton: boolean = false, isFromBackButton: boolean = false) {
    var rewardRuleObj: RewardRule = {} as RewardRule;
    rewardRuleObj = this.rewardRuleData;
    var playerEligibilityObj: PlayerEligibility = {} as PlayerEligibility;
    playerEligibilityObj.meetsAllConditions = this.selectedRadioOption == 'AND' ? true : false;
    playerEligibilityObj.playerEligibilityCriterias = data;
    rewardRuleObj.playerEligibility = playerEligibilityObj;
    rewardRuleObj.reward = {} as Reward;
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
    this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
      catchError((error) => {
        return throwError(() => error);
      })
    ).subscribe({
      next: (res: RewardRuleResponse) => {
        this.eligibilityDynamicForm.markAsPristine();
        this.eligibilityDynamicForm.markAsUntouched();
        this.eligibilityDynamicForm.updateValueAndValidity();
        if (isFromCancelButton)
          this.router.navigate(['/rewardrulelist']);
        else if (isFromBackButton)
          this.backEligibility.emit();
        else
          this.saveEligibility.emit(res?.result?.single[0]?.right);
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
        (document.querySelector('#error-eligibility-snackbar-wrapper button') as HTMLElement).click();
      }
    });
  }

  ageRangeValidator(fromKey: string, toKey: string) {
    this.eligibilityDynamicForm.valueChanges.subscribe(() => {
      const fromCtrl = this.eligibilityDynamicForm.get(fromKey);
      const toCtrl = this.eligibilityDynamicForm.get(toKey);
      const min = fromCtrl?.value;
      const max = toCtrl?.value;
      if (!min || !max) {
        if (fromCtrl?.errors?.['minGreaterThanMax']) {
          const updatedFromErrors = { ...fromCtrl.errors };
          delete updatedFromErrors['minGreaterThanMax'];
          fromCtrl.setErrors(Object.keys(updatedFromErrors).length ? updatedFromErrors : null);
        }

        if (toCtrl?.errors?.['minGreaterThanMax']) {
          const updatedToErrors = { ...toCtrl.errors };
          delete updatedToErrors['minGreaterThanMax'];
          toCtrl.setErrors(Object.keys(updatedToErrors).length ? updatedToErrors : null);
        }
        return;
      }


      if (min > max) {
        fromCtrl?.setErrors({ ...fromCtrl.errors, minGreaterThanMax: true });
        toCtrl?.setErrors({ ...toCtrl.errors, minGreaterThanMax: true });
      } else {
        if (fromCtrl?.errors?.['minGreaterThanMax']) {
          const updatedFromErrors = { ...fromCtrl.errors };
          delete updatedFromErrors['minGreaterThanMax'];
          fromCtrl.setErrors(Object.keys(updatedFromErrors).length ? updatedFromErrors : null);
        }

        if (toCtrl?.errors?.['minGreaterThanMax']) {
          const updatedToErrors = { ...toCtrl.errors };
          delete updatedToErrors['minGreaterThanMax'];
          toCtrl.setErrors(Object.keys(updatedToErrors).length ? updatedToErrors : null);
        }
      }
    })
  }

  onInput(field: CategoryDetail, event: any) {
    const input = event.target;
    let value = input.value;

    value = value.replace(/\D/g, '');

    if (value.length > 3) {
      value = value.slice(0, 3);
    }

    const numValue = Number(value);
    if (numValue > 999) {
      value = '999';
    }

    input.value = value;

    var control: FormControl = this.eligibilityDynamicForm?.get(`${field.name}_${field.controlSortOrder}`) as FormControl;
    control.setValue(input.value, {
      emitEvent: false,
      emitModelToViewChange: false
    });
  }

  updateMinValueForTripCount(newMin: number) {
    var categoryItems: CategoryDetail[] = this.CategoryDetail.filter(item => item.displayName == this.tripCountDisplayName);
    this.minimumNumericValue = newMin;
    categoryItems.forEach(x => {
      if (x.controlType == this.textControlType) {
        var control: FormControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
        control.clearValidators();
        this.addCustomValidators(x.controlType, control);
        const existingValidators = control.validator ? [control.validator] : [];
        control.setValidators([
          ...existingValidators,
          this.minValueValidator(this.minimumNumericValue)
        ]);
        control.updateValueAndValidity();
      }
    })
  }
}
