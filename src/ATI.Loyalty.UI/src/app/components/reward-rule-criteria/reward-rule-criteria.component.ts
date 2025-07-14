import { Component, EventEmitter, Input, Output } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { AuthService } from '@aristocrat/components/auth';
import { IAccordionConfig, IAccordionPanelConfig, IAccordionPanelData } from '@aristocrat/components/molecules/accordion';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { EligibilitySingle, RewardRule } from '../../models/rewardrule';
import { IDatePickerConfig } from '@aristocrat/components/atoms/date-picker';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
const minDate = new Date('1753-01-01');
const maxDate = new Date('9999-12-31');

@Component({
  selector: 'app-reward-rule-criteria',
  templateUrl: './reward-rule-criteria.component.html',
  styleUrl: './reward-rule-criteria.component.css'
})
export class RewardRuleCriteriaComponent {

  @Output() saveCriteria = new EventEmitter<RewardRule>();
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() backCriteria = new EventEmitter<void>();
  ControlsResult: EligibilitySingle[];
  snackbarConfig = {
    type: "success",
    message: "Reward rule updated successfully !!!",
    buttonText: "",
    hideAfter: 4000,
    horizontalPosition: "center",
    verticalPosition: "top"
  };
  errorSnackbarConfig = {
    type: "error",
    message: "Something went wrong.",
    buttonText: "",
    hideAfter: 0,
    horizontalPosition: "center",
    verticalPosition: "top"
  };
  criteriaSearchBarConfig: ISearchBarConfig = {
    id: "search-bar",
    placeholder: "Search",
    type: "text",
    size: "small",
    control: new FormControl()
  }
  criteriaAccordionConfig: IAccordionConfig = {
    id: "ate- title",
    multi: true,
    type: "simple",
    showExpandAll: false
  }
  criteriaAccordionDetailConfig: IAccordionPanelConfig = {
    disabled: false,
    defaultExpand: false,
    hideToggle: false,
    togglePosition: "after",
    type: "simple",
    seperator: false,
    fontSize: "16",
    font: "semibold",
    height: "20",
    showIcon: false,
    expandStateBackgroundColor: "#ffffff",
    collapseStateBackgroundColor: "#ffffff",
    icon1: "at-expand",
    icon2: "at-copy",
    iconTitle: "",
    iconLink: ""
  }
  categoriesWithUniqueDisplayNames: { category: IAccordionPanelData; uniqueDisplayNames: { label: string, isChecked: boolean }[] }[] = [];
  filteredCategories: typeof this.categoriesWithUniqueDisplayNames = [];
  singleDisplayCategories: string[] = [];
  categoryForm: FormGroup = new FormGroup({});
  selectedRadioOption: string = "AND";
  customOptions = [{ label: "Meets All Conditions", value: "AND" }, { label: "Meets Any of the Following Conditions", value: "OR" }];
  groupedCategoryDetails: any[] = [];
  checkedDisplayNamesInOrder: string[] = [];
  selectedDisplayNames: Set<string> = new Set();
  bucketEarningDisplayName: string = "Bucket Earnings";
  operatorSelectionMap: Map<string, string> = new Map();
  constructor(private router: Router, private rewardRuleService: RewardruleService, private fb: FormBuilder, public authService: AuthService) {
  }

  ngOnInit() {
    this.categoriesWithUniqueDisplayNames = [];
    this.singleDisplayCategories = [];
    this.getCriteriaControls();
    this.categoryForm.valueChanges.subscribe(() => {
      this.categoryForm.updateValueAndValidity({ emitEvent: false });
    });
  }

  groupControlsAndBuildForm() {
    const allCategoryDetails = this.ControlsResult.flatMap(item => item.categoryDetails);

    const groupedMap = new Map<string, any[]>();
    const formControls: { [key: string]: FormControl } = {};

    allCategoryDetails.forEach(detail => {
      const controlName = `${detail.name}_${detail.controlSortOrder}`;
      const formControl = new FormControl(null);
      formControls[controlName] = formControl;

      let config: any;
      let controlType = detail.controlType;
      let dataType = detail.datatype;
      let name = detail.name;

      switch (controlType) {
        case 'TextBox':
          config = {
            id: "inputField",
            size: 'large',
            disabled: false,
            showError: false,
            allowOnlyIntegers: detail.datatype == 'Int' ? true : false,
            control: formControl
          } as IInputFieldConfig;
          break;

        case 'DropDown':
          config = {
            suffixIcon: 'at-down',
            placeholder: 'Select',
            dropdownControl: formControl,
            multiple: false,
            showSearch: false,
            showSelectAll: false,
            showSearchInput: true,
            valueSelector: {
              viewValue: 'Value',
              value: 'UniqueID'
            },
            list: detail.dataValue?.sort((a, b) => a.Value.localeCompare(b.Value)) || []
          } as IDropdownConfig;
          break;

        case 'DateTime':
          config = {
            isDefaultValueBlank: true,
            id: controlName,
            placeholder: 'Select Date',
            dateFormat: 'MM/DD/YYYY',
            control: formControl
          } as IDatePickerConfig;
          break;

        default:
          config = {};
          break;
      }

      const controlItem = {
        controlName,
        controlType,
        dataType,
        name,
        displayName: detail.displayName,
        formControl,
        config
      };

      if (!groupedMap.has(detail.displayName)) {
        groupedMap.set(detail.displayName, []);
      }
      groupedMap.get(detail.displayName)?.push(controlItem);
    });

    this.groupedCategoryDetails = Array.from(groupedMap.entries()).map(([displayName, controls]) => ({
      displayName,
      controls: controls.sort((a, b) => {
        return Number(a.controlName.split('_').pop()) - Number(b.controlName.split('_').pop());
      })
    }));
    console.log("this.groupedCategoryDetails:", this.groupedCategoryDetails);
    this.categoryForm = new FormGroup(formControls);
    this.categoryForm.setValidators(this.combinedFormValidator());
    this.categoryForm.updateValueAndValidity();
    console.log("this.categoryForm:", this.categoryForm);
  }
  onOperatorChange(displayName: string, selectedValue: any): void {
    const selectedOperator = selectedValue?.data?.value;
    this.operatorSelectionMap.set(displayName, selectedOperator);

    const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
    if (!group) return;

    let visibleDateControls = 0;
    const dependentControlTypes = ['DateTime', 'TextBox'];

    group.controls
      .filter((c: any) => dependentControlTypes.includes(c.controlType))
      .forEach((controlItem: any) => {
        const control = this.categoryForm.get(controlItem.controlName);
        const willBeVisible = this.shouldShowControl(displayName, controlItem.controlName, controlItem.controlType);

        if (control) {
          if (willBeVisible) {
            control.reset();
            control.clearValidators();
            control.setErrors(null);

            if (controlItem.controlType === 'DateTime') {
              visibleDateControls++;
              control.setValidators([
                Validators.required,
                this.dateRangeValidator(minDate, maxDate)
              ]);
            } else if (controlItem.controlType === 'TextBox') {
              const validators = [Validators.required];
              if (controlItem.dataType === 'Int') {
                validators.push(Validators.pattern(/^\d+$/));
              } else if (controlItem.dataType === 'Decimal') {
                validators.push(Validators.pattern(/^\d+(\.\d{1,2})?$/));
              }
              control.setValidators(validators);
            }

            control.updateValueAndValidity();
          } else {
            control.reset();
            control.clearValidators();
            control.setErrors(null);
            control.updateValueAndValidity();
          }
        }
      });

    this.categoryForm.updateValueAndValidity();
  }


  getCriteriaControls() {
    let urlname: string = "https://localhost:15001/api/v1/rewardrule/criteria";// `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/criteria`;
    this.rewardRuleService.GetRewardRuleCriteria(urlname).subscribe({
      next: (response: any) => {
        this.ControlsResult = response?.result?.single;
        this.groupControlsAndBuildForm();
        this.ControlsResult.forEach(category => {
          const details = category.categoryDetails;
          if (
            details.length === 1 &&
            details[0].displayName.trim().toLowerCase() === category.category.trim().toLowerCase()
          ) {
            this.singleDisplayCategories.push(category.category);
          } else {
            var uniqueDisplayNames: { label: string, isChecked: boolean }[] = [];
            const displayNames = Array.from(new Set(details.map(d => d.displayName)));
            displayNames.sort((a, b) => a.localeCompare(b));
            displayNames?.forEach(item => {
              uniqueDisplayNames.push({ label: item, isChecked: false });
            })
            this.categoriesWithUniqueDisplayNames.push({
              category: { id: 1, title: category.category },
              uniqueDisplayNames
            });
          }
        });
        this.filteredCategories = this.categoriesWithUniqueDisplayNames;
        console.log("this.categoriesWithUniqueDisplayNames:", this.categoriesWithUniqueDisplayNames);
        console.log("this.singleDisplayCategories:", this.singleDisplayCategories);
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
      }
    });
  }
  dateRangeValidator(min: Date, max: Date): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.value) return null;

      const value = new Date(control.value);
      if (isNaN(value.getTime())) return { invalidDate: true };

      if (value < min || value > max) return { dateOutOfRange: true };

      return null;
    };
  }
  toggleDisplayName(displayName: string, checked: boolean): void {
    if (checked) {
      this.selectedDisplayNames.add(displayName);
      if (!this.checkedDisplayNamesInOrder.includes(displayName)) {
        this.checkedDisplayNamesInOrder.push(displayName);
      }

      const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
      let dateTimeCount = 0;
      let textBoxCount = 0;

      group?.controls.forEach((controlItem: any) => {
        const control = this.categoryForm.get(controlItem.controlName);
        if (controlItem.controlType == 'DateTime') {
          control?.setValidators([Validators.required, this.dateRangeValidator(minDate, maxDate)]);
          dateTimeCount++;
        }
        else if (controlItem.controlType === 'TextBox') {
          const validators = [Validators.required];
          if (controlItem.dataType === 'Int') {
            validators.push(Validators.pattern(/^\d+$/));
          } else if (controlItem.dataType === 'Decimal') {
            validators.push(Validators.pattern(/^\d+(\.\d{1,2})?$/));
          }
          control?.setValidators(validators);
          textBoxCount++;
        }
        else {
          control?.setValidators(Validators.required);
        }

        control?.updateValueAndValidity();
      });

      this.categoryForm.updateValueAndValidity();
    } else {
      this.selectedDisplayNames.delete(displayName);
      const index = this.checkedDisplayNamesInOrder.indexOf(displayName);
      if (index > -1) {
        this.checkedDisplayNamesInOrder.splice(index, 1);
      }

      const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
      group?.controls.forEach((controlItem: any) => {
        const control = this.categoryForm.get(controlItem.controlName);
        control?.reset();
        control?.clearValidators();
        control?.setErrors(null);
        control?.updateValueAndValidity();
      });

      this.categoryForm.updateValueAndValidity();
    }
  }


  removeDisplayName(label: string): void {
    this.selectedDisplayNames.delete(label);
    for (const category of this.categoriesWithUniqueDisplayNames) {
      const item = category.uniqueDisplayNames.find(d => d.label === label);
      if (item) {
        item.isChecked = false;
        break;
      }
    }
    const group = this.groupedCategoryDetails.find(g => g.displayName === label);
    group?.controls.forEach((controlItem: any) => {
      const control = this.categoryForm.get(controlItem.controlName);
      control?.reset();
      control?.clearValidators();
      control?.setErrors(null);
      control?.updateValueAndValidity();
    });
  }

  onSearch(data: any): void {
    if (!data?.data || !data.data.trim()) {
      this.filteredCategories = this.categoriesWithUniqueDisplayNames;
    } else {
      this.filteredCategories = this.categoriesWithUniqueDisplayNames
        .filter(category =>
          category.uniqueDisplayNames.some(dn =>
            dn.label.toLowerCase().includes(data.data.toString().trim().toLowerCase())
          )
        )
        .map(category => ({
          category: category.category,
          uniqueDisplayNames: category.uniqueDisplayNames.filter(dn =>
            dn.label.toLowerCase().includes(data.data.toString().trim().toLowerCase())
          )
        }));
    }
  }

  getColumnClass(displayName: string, controlType: string): string {
    if (displayName === this.bucketEarningDisplayName) {
      return 'col-md-2';
    } else {
      return 'col-md-3';
    }
  }
  isGroupInvalid(group: any): boolean {
    return group.controls.some((controlItem: any) => {
      const control = this.categoryForm.get(controlItem.controlName);
      return control?.hasError('required') && (control.touched || control.dirty);
    });
  }

  shouldShowControl(displayName: string, controlName: string, controlType: string): boolean {
    const operator = this.operatorSelectionMap.get(displayName);

    const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
    if (!group) return false;

    const matchingControls = group.controls.filter((c: any) => c.controlType === controlType && c.controlName);

    if (!operator || matchingControls.length === 0) return true;

    const sorted = matchingControls
      .map((c: any) => {
        const parts = c.controlName.split('_').pop() //c.controlName?.split('_');
        const sortOrder = parts ? +parts[parts.length - 1] : NaN;
        return {
          controlName: c.controlName,
          sortOrder
        };
      })
      .filter((c: any) => !isNaN(c.sortOrder))
      .sort((a: { sortOrder: number }, b: { sortOrder: number }) => a.sortOrder - b.sortOrder);

    const controlParts = controlName.split('_').pop(); //controlName?.split('_');
    const currentSortOrder = controlParts ? +controlParts[controlParts.length - 1] : NaN;

    if (isNaN(currentSortOrder) || sorted.length === 0) return true;

    switch (operator.toLowerCase()) {
      case 'in between':
        return true;
      case '=':
      case '>':
      case '<':
        return currentSortOrder === sorted[0].sortOrder;
      default:
        return true;
    }
  }

  enforceDecimalRule(controlName: any, event: any): void {
    let value = event.target.value;
    value = value.replace(/[^0-9.]/g, '');
    const parts = value.split('.');
    if (parts.length > 2) {
      value = parts[0] + '.' + parts[1];
    }
    if (parts.length === 2) {
      parts[1] = parts[1].substring(0, 2);
      value = parts[0] + '.' + parts[1];
    }
    event.target.value = value;
    const inputControl = event.target.getAttribute(controlName);
    if (inputControl && this.categoryForm.controls[inputControl]) {
      this.categoryForm.controls[inputControl].setValue(value, { emitEvent: false });
    }
  }

  hasDateInvalidError(group: any): boolean {
    return group.controls.some((controlItem: any) => {
      const control = this.categoryForm.get(controlItem.controlName);
      return control?.hasError('dateOutOfRange');
    });
  }

  combinedFormValidator(): ValidatorFn {
    return (formGroup: AbstractControl): ValidationErrors | null => {
      if (this.selectedDisplayNames.size === 0) return null;

      const errors: any = {};

      this.selectedDisplayNames.forEach(displayName => {
        const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
        if (!group) return;

        const dateTimeControls = group.controls.filter((c: any) => c.controlType === 'DateTime');
        if (dateTimeControls.length === 2) {
          const control1 = formGroup.get(dateTimeControls[0].controlName);
          const control2 = formGroup.get(dateTimeControls[1].controlName);

          const val1 = control1?.value ? new Date(control1.value) : null;
          const val2 = control2?.value ? new Date(control2.value) : null;

          if (val1 && val2 && !isNaN(val1.getTime()) && !isNaN(val2.getTime())) {
            if (val1 > val2) {
              errors[`dateOrderInvalid_${displayName}`] = true;
            }
          }
        }

        const textBoxControls = group.controls.filter((c: any) => c.controlType === 'TextBox');
        if (textBoxControls.length === 2) {
          const control1 = formGroup.get(textBoxControls[0].controlName);
          const control2 = formGroup.get(textBoxControls[1].controlName);

          const val1 = parseFloat(control1?.value);
          const val2 = parseFloat(control2?.value);

          if (!isNaN(val1) && !isNaN(val2)) {
            if (val1 > val2) {
              errors[`numericOrderInvalid_${displayName}`] = true;
            }
          }
        }
      });

      return Object.keys(errors).length > 0 ? errors : null;
    };
  }
  buildEligibilityPayload(): any {
    const criteriaList: string[] = [];

    this.groupedCategoryDetails.forEach(group => {
      const displayName = group.displayName;
      const operator = this.operatorSelectionMap.get(displayName) || null;
      const fieldName = `@${displayName.replace(/\s+/g, '')}`;

      let dropDownValue: any = null;
      const textBoxValues: any[] = [];
      const dateValues: string[] = [];

      group.controls.forEach((controlItem: any) => {
        const control = this.categoryForm.get(controlItem.controlName);
        const isVisible = this.shouldShowControl(displayName, controlItem.controlName, controlItem.controlType);

        if (control && isVisible && control.value !== null && control.value !== '') {
          const value = controlItem.controlType === 'DateTime'
            ? new Date(control.value).toISOString().split('T')[0]
            : control.value;

          if (controlItem.controlType === 'DropDown') {
            dropDownValue = value;
          } else if (controlItem.controlType === 'TextBox') {
            textBoxValues.push(value);
          } else if (controlItem.controlType === 'DateTime') {
            dateValues.push(value);
          }
        }
      });

      const conditions: string[] = [];

      // 1. Only Dropdown selected (Scenario 2)
      if (dropDownValue !== null && !operator && textBoxValues.length === 0 && dateValues.length === 0) {
        conditions.push(`${fieldName} = ${dropDownValue}`);
      }

      // 2. Dropdown + Operator + 2 TextBox (Scenario 1)
      if (dropDownValue !== null && operator?.toLowerCase() === 'in between' && textBoxValues.length === 2) {
        conditions.push(`${fieldName} = ${dropDownValue}`);
        conditions.push(`${fieldName} < ${textBoxValues[0]}`);
        conditions.push(`${fieldName} > ${textBoxValues[1]}`);
      }

      // 3. Only Operator + 2 Dates (Scenario 3)
      if (operator?.toLowerCase() === 'in between' && dateValues.length === 2) {
        const date1 = new Date(dateValues[0]).toISOString().split('T')[0];
        const date2 = new Date(dateValues[1]).toISOString().split('T')[0];
        conditions.push(`${fieldName} > ${date1}`);
        conditions.push(`${fieldName} < ${date2}`);
      }

      // 4. Only Operator + 2 TextBoxes (Scenario 4)
      if (operator?.toLowerCase() === 'in between' && textBoxValues.length === 2) {
        conditions.push(`${fieldName} > ${textBoxValues[0]}`);
        conditions.push(`${fieldName} < ${textBoxValues[1]}`);
      }

      // 5. Only one Date (Scenario 5)
      if (!operator && dateValues.length === 1) {
        const date = new Date(dateValues[0]).toISOString().split('T')[0];
        conditions.push(`${fieldName} = ${date}`);
      }

      // 6. Only one TextBox (Scenario 6)
      if (!operator && textBoxValues.length === 1) {
        conditions.push(`${fieldName} = ${textBoxValues[0]}`);
      }

      // 7. Single Operator with one date or textbox
      if (operator?.toLowerCase() !== 'in between') {
        if (textBoxValues.length === 1) {
          conditions.push(`${fieldName} ${operator} ${textBoxValues[0]}`);
        } else if (dateValues.length === 1) {
          const date = new Date(dateValues[0]).toISOString().split('T')[0];
          conditions.push(`${fieldName} ${operator} ${date}`);
        }
      }

      if (conditions.length > 0) {
        criteriaList.push(conditions.join(' AND '));
      }
    });
    console.log("criteriaList:", criteriaList);
    return {
      meetsAllConditions: true,
      playerEligibilityCriterias: criteriaList
    };
  }

  SaveCriterias() {
    this.saveCriteria.emit(this.rewardRuleData);
  }

  backFromCriertia() {
    this.backCriteria.emit();
  }
}
