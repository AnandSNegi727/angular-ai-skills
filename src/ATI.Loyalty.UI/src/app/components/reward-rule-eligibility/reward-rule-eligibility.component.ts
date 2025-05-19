import { Component, EventEmitter, Output, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { CategoryDetail, DataValue } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
const dropdownControlType: string = "DropDown";
const textControlType: string = "TextBox";
const dateTimeControlType: string = "DateTime";

@Component({
  selector: 'app-reward-rule-eligibility',
  templateUrl: './reward-rule-eligibility.component.html',
  styleUrls: ['./reward-rule-eligibility.component.css'],
  encapsulation: ViewEncapsulation.None
})
export class RewardRuleEligibilityComponent {
  @Output() backEligibility = new EventEmitter<void>();
  selectedRadioOption: string = "AND";
  eligibilitySearchBarConfig: ISearchBarConfig = {
    id: "search-bar",
    placeholder: "Search",
    type: "text",
    size: "medium",
    control: new FormControl()
  }
  cancelPopupModelConfig: IPopUpDialogData = {
    crossIcon: true,
    popupTitleIcon: "at-popup-danger",
    title: "Are you sure you want to cancel",
    body: "All your progress will be deleted",
    buttons: [
      {
        label: "Yes Cancel",
        disabled: false,
        color: "primary",
        show: true,
        actionType: "cancel",
        id: "cancel",
        type: "primary",
        size: "medium"
      },{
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
    popUpType :"Message"
  }
  backPopupModelConfig: IPopUpDialogData = {
    crossIcon: true,
    popupTitleIcon: "at-popup-danger",
    title: "Unsaved Changes",
    body: "Do you want to save changes before leaving ?",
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
      },{
      label: "Discard",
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
  configureselection: any[] = [];
  categoryName: string = "";
  customOptions = [{ label: "Meets All Conditions", value: "AND" }, { label: "Meets Any of the Following Conditions", value: "OR" }];
  checkboxItems: { label: string, isChecked: boolean }[] = [];
  originalCheckboxItems: { label: string, isChecked: boolean }[] = [];
  CategoryDetail: CategoryDetail[];
  groupedFields: { [displayName: string]: CategoryDetail[] } = {};
  eligibilityDynamicForm!: FormGroup;
  constructor(private rewardRuleService: RewardruleService, private fb: FormBuilder) {
  }

  ngOnInit() {
    this.eligibilityDynamicForm = this.fb.group({});
    this.getPlayerProfileControl();
  }

  buildEligibilityDynamicForm() {
    this.CategoryDetail.forEach((field, index) => {
      const uniqueControlName = `${field.name}_${field.controlSortOrder}`;
      this.controlNames.push(uniqueControlName);
      if (field.controlType == 'DateTime')
        this.eligibilityDynamicForm.addControl(uniqueControlName, new FormControl('', [Validators.required, this.validDateValidator]));
      else
        this.eligibilityDynamicForm.addControl(uniqueControlName, new FormControl('', Validators.required));
    });
    this.applyDateRangeValidators();
  }


  getPlayerProfileControl() {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/eligibility`;
    this.rewardRuleService.GetRewardRuleEligibility(urlname).subscribe(response => {
      this.CategoryDetail = response?.result?.single[0]?.categoryDetails;
      this.categoryName = response?.result?.single[0]?.category;
      this.CategoryDetail?.forEach(item => {
        if (item.controlType == dropdownControlType) {
          item.dataValueCustom = item.dataValue?.map(itm => ({
            label: itm.Value,
            value: itm.UniqueID
          })) ?? null;
        }
        item.isChecked = false;
        if (item.controlType == dropdownControlType) {
          item.dropdownConfig = {
            suffixIcon: "at-down",
            placeholder: "Select",
            dropdownControl: new FormControl(),
            multiple: (item.name == '@Tier' || item.name == '@DominantProperty' || item.name == '@fn_IsPlayerInGroup') ? true : false,
            showSearch: true,
            valueSelector: {
              viewValue: "label",
              value: "value"
            },
            list: item.dataValueCustom
          };
        }
        if (item.controlType == textControlType) {
          item.inputConfig = {
            id: "inputField",
            size: "large",
            disabled: false,
            showError: false,
            control: new FormControl(),
          }
        }
        if (item.controlType == dateTimeControlType) {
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
        if (x.controlType == dropdownControlType) {
          x.dropdownConfig.dropdownControl = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
        }
        if (x.controlType == dateTimeControlType) {
          x.dtConfig.control = this.eligibilityDynamicForm?.get(`${x.name}_${x.controlSortOrder}`) as FormControl;
        }
      })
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


  getSelectedItems() {
    this.CategoryDetail.forEach(field => {
      const match = this.checkboxItems.find(cf => cf.label === field.displayName && cf.isChecked === true);
      field.isChecked = match ? match.isChecked : false;
      if (!field.isChecked) {
        const filteredData: CategoryDetail = this.filterByMultipleFields(this.CategoryDetail, { name: field.name, controlSortOrder: field.controlSortOrder, controlType: dateTimeControlType })[0] as CategoryDetail;
        filteredData?.dtConfig.control.reset();
        var control: FormControl = this.eligibilityDynamicForm?.get(`${field.name}_${field.controlSortOrder}`) as FormControl;
        control.reset();
      }
    });
  }

  getColumnClass(displayName: string,controlType:string): string {
    if (['Birthday', 'Last Play Date', 'Age'].includes(displayName)) {
      return 'col-md-3 mt-3';
    }
    if (['Trip Count'].includes(displayName)) {
      if (controlType === textControlType) {
        return 'col-md-2 mt-3';
      }
      if (controlType === dropdownControlType || controlType === dateTimeControlType) {
        return 'col-md-3 mt-3';
      }
    }
    if (displayName === 'Club Enrollment Date') {
      return 'col-md-3 enrollClass';
    }
    return 'col-md-6 mt-3';
  }

  removeEligibilityControl(key: string) {
    this.CategoryDetail?.forEach(field => {
      if (field.displayName === key) {
        field.isChecked = false;
        const filteredData: CategoryDetail = this.filterByMultipleFields(this.CategoryDetail, { name: field.name, controlSortOrder: field.controlSortOrder, controlType: dateTimeControlType })[0] as CategoryDetail;
        filteredData?.dtConfig.control.reset();
        var control: FormControl = this.eligibilityDynamicForm?.get(`${field.name}_${field.controlSortOrder}`) as FormControl;
        control.reset();
      }
    });
    const index = this.checkboxItems?.findIndex(item =>
      item.label === key && item.isChecked === true
    );
    this.checkboxItems[index].isChecked = false;
    if (this.eligibilityDynamicForm.contains(key)) {
      this.eligibilityDynamicForm.removeControl(key);
    }
  }

  submitForm() {
    if (this.eligibilityDynamicForm.valid) {

    } else {
      this.eligibilityDynamicForm.markAllAsTouched();
    }
  }

  getControlName(field: any) {
    return this.eligibilityDynamicForm?.get(`${field.name}_${field.controlSortOrder}`) as FormControl;
  }

  getControlNamesString(field:any){
    return `${field.name}_${field.controlSortOrder}`;
  }

  dateChange(field: CategoryDetail, value: any) {
    var control: FormControl = this.eligibilityDynamicForm?.get(`${field.name}_${field.controlSortOrder}`) as FormControl;
    control.setValue(value?.value);
  }

  getDtConfigTouchedValue(field: CategoryDetail): boolean {
    const filteredData: CategoryDetail = this.filterByMultipleFields(this.CategoryDetail, { name: field.name, controlSortOrder: field.controlSortOrder, controlType: dateTimeControlType })[0] as CategoryDetail;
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

  setCustomLabel(name:string,controlSortOrder:string):string {
    if (name == '@Age') {
      var controls: CategoryDetail[] = this.CategoryDetail.filter(x => x.name == name && x.controlType == textControlType);
      controls.sort((a, b) => Number(a.controlSortOrder) - Number(b.controlSortOrder));
      if (controls.length === 2) {
        if (controls[0].name == name && controls[0].controlSortOrder == controlSortOrder)
          return 'From';
        if (controls[1].name == name && controls[1].controlSortOrder == controlSortOrder)
          return 'To';
      }
    } else if (name == '@EnrollmentDate' || name == '@Birthday' || name == '@LastPlayDate' || name == '@fn_NumberOfTrips') {
      var controls: CategoryDetail[] = this.CategoryDetail.filter(x => x.name == name && x.controlType == dateTimeControlType);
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
      if (data?.invalid && (matchedField.controlType == dateTimeControlType ? matchedField.dtConfig.control.touched : data?.touched))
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
    const dateRangeFields = ['Birthday', 'Last Play Date', 'Club Enrollment Date', 'Trip Count'];

    dateRangeFields.forEach((label) => {
      const fields = this.CategoryDetail
        .filter(f => f.displayName === label && f.controlType === dateTimeControlType);

      if (fields.length === 2) {
        const sortedFields = [...fields].sort((a, b) => +a.controlSortOrder - +b.controlSortOrder);
        const fromKey = `${sortedFields[0].name}_${sortedFields[0].controlSortOrder}`;
        const toKey = `${sortedFields[1].name}_${sortedFields[1].controlSortOrder}`;

        this.applyFlatDateRangeValidator(fromKey, toKey);
      }
    });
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
    /*need to implement*/
  }

  cancelConfirmation(value: any) {
    /*need to implement*/
  }

  backConfirmation(value: any) {
    /*need to implement*/
  }

  backFromEligibility() {
    (document.querySelector('#back-button-modal button') as HTMLElement).click();
    this.backEligibility.emit();
  }

  cancelFromEligibility() {
    (document.querySelector('#cancel-button-modal button') as HTMLElement).click();
    this.backEligibility.emit();
  }
}
