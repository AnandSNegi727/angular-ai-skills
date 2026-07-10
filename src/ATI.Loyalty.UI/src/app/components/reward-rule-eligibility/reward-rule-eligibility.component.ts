import { Component, EventEmitter, Input, Output, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { ControlsSingle, DataValue, PlayerEligibility, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { DatePipe } from '@angular/common';
import { catchError, lastValueFrom, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { EnumRewardType, RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { IDatePickerConfig } from '@aristocrat/components/atoms/date-picker';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { IAccordionPanelData } from '@aristocrat/components/molecules/accordion';
import { ExternalService } from 'src/app/services/external.service';
import { HttpErrorResponse } from '@angular/common/http';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';
import { InitializerService } from '../../services/initializer.service';
import { getUnauthorizedErrorMessage } from 'src/app/utils/unauthorized-error.util';

@Component({
  selector: 'app-reward-rule-eligibility',
  templateUrl: './reward-rule-eligibility.component.html',
  styleUrls: ['./reward-rule-eligibility.component.css'],
  providers: [DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardRuleEligibilityComponent {
  @Output() saveEligibility = new EventEmitter<RewardRule>();
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() backEligibility = new EventEmitter<any>();
  @Output() confirmNavigation = new EventEmitter<boolean>();
  @Output() savedAfterPopup = new EventEmitter<{ saved: boolean, isvalid?: string }>();
  ControlsResult: ControlsSingle[];
  tripCountDisplayName: string = RewardRuleConstant.TRIPCOUNTDISPLAYNAME;
  groupDisplayName: string = RewardRuleConstant.GROUPDISPLAYNAME;
  operatorValues: DataValue[] = [
    { UniqueID: "=", Value: "equals to" },
    { UniqueID: ">", Value: "greater than" },
    { UniqueID: "<", Value: "less than" },
    { UniqueID: "in between", Value: "in between" },
    { UniqueID: "Select date range", Value: "Select date range" },
    { UniqueID: "This week", Value: "This week" },
    { UniqueID: "This month", Value: "This month" },
    { UniqueID: "This day", Value: "This day" }]
  errorSnackbarConfig: any = {};
  eligibilitySearchBarConfig: ISearchBarConfig = {
    id: "search-bar",
    placeholder: "Search",
    type: "text",
    size: "small",
    disabled: false,
    color: "gray",
    control: new FormControl()
  }
  eligibilityWithUniqueDisplayNames: { category: IAccordionPanelData; uniqueDisplayNames: { label: string, isChecked: boolean }[] }[] = [];
  filteredCategories: typeof this.eligibilityWithUniqueDisplayNames = [];
  eligibilityForm: FormGroup = new FormGroup({});
  customOptions = [{ label: "Meets All Conditions", value: "AND" }, { label: "Meets Any of the Following Conditions", value: "OR" }];
  groupedEligibilityDetails: any[] = [];  
  checkedDisplayNamesInOrder: string[] = [];
  selectedDisplayNames: Set<string> = new Set();
  operatorSelectionMap: Map<string, string> = new Map();
  eligibilityCancelPopupModelConfig: IPopUpDialogData;
  eligibilityBackPopupModelConfig: IPopUpDialogData;
  dropdownOriginalLists: { [controlName: string]: any[] } = {};
  minimumEnrollmentAge: number = 18;
  tempGroupedByDisplayAndType: { [key: string]: any[] } = {};
  cancelButtonPopUpLabel:string|undefined=undefined;
  editResponseData:RewardRule;
  isBackRoute:boolean=false;
  isStepperClick: boolean | undefined = undefined;
  footerConfig: IFooter;
  properties: any[] = [];
  constructor(public rewardruleHelper: RewardRuleHelper, private router: Router, private datePipe: DatePipe, 
    private rewardRuleService: RewardruleService, private fb: FormBuilder, public authService: AuthService, private externalService: ExternalService, private initializerService: InitializerService) {
  }
  ngOnInit() {
    this.properties = this.initializerService.masterPropertyData;
    this.footerConfig = this.rewardruleHelper.createFooterConfig("eligibilityForm", "eligibility", true);
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE, 0);
    this.eligibilityCancelPopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();
    this.eligibilityBackPopupModelConfig = this.rewardruleHelper.getDefaultbackPopUpConfig();
    this.eligibilityWithUniqueDisplayNames = [];
    this.getEligibilityControls();
    this.getEnrollmentOtherConfiguration();
    this.eligibilityForm.valueChanges.subscribe(() => {
      this.eligibilityForm.updateValueAndValidity({ emitEvent: false });
    });
  }

  getEnrollmentOtherConfiguration() {
    let urlname: string = `${environment.web_api_url}${environment.web_backendeapi_url}MetaData/EnrollmentOtherConfiguration`;
    this.rewardRuleService.GetEnrollmentOtherConfiguration(urlname).subscribe({
      next: (response: any) => {
        this.minimumEnrollmentAge = response?.Result[0]?.MinEnrollmentAge;
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.showUnauthorizedError(err);
        }
      }
    });
  }

  isOperator(dropdown: DataValue[]): boolean {
    return dropdown?.every(opt => ['=', '>', '<', 'in between', 'Select date range', 'This week', 'This month', 'This day'].includes(opt.UniqueID));
  }

  groupControlsAndBuildForm() {    
    const allCategoryDetails = this.ControlsResult.flatMap(item => item.categoryDetails);

    const groupedMap = new Map<string, any[]>();
    const formControls: { [key: string]: FormControl } = {};
    formControls['selectedRadioOption'] = new FormControl('AND');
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
            id: 'inputField',
            bgcolor: "gray",
            placeholder: '',
            allowOnlyIntegers: false,
            suppressRequiredError: true,
          } as IInputFieldConfig;
          break;

        case 'DropDown':
          const isOperator = this.isOperator(detail.dataValue ?? []);
          let originalList: any[] = [];

          if (Array.isArray(detail.dataValue) && detail.dataValue.length > 0) {
            const sampleValue = detail.dataValue.find(item => item?.Value != null)?.Value;
            const isNumeric = !isNaN(Number(sampleValue));

            originalList = detail.dataValue.sort((a, b) => {
              const aVal = a.Value ?? '';
              const bVal = b.Value ?? '';

              return isNumeric
                ? Number(aVal) - Number(bVal)
                : aVal.toString().localeCompare(bVal.toString());
            });
          }
          this.dropdownOriginalLists[controlName] = originalList;
          const isBirthday = detail.displayName === RewardRuleConstant.BIRTHDAYDISPLAYNAME;

          config = {
            multiple: !isOperator && !isBirthday,
            showSearch: !isOperator && !isBirthday,
            selectAll: !isOperator && !isBirthday,
            placeholder: 'Select',
            colorVariation: "gray",
            valueSelector: {
              viewValue: 'Value',
              value: 'UniqueID'
            },
            suffixIcon: "dropdown-icon"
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

    this.groupedEligibilityDetails = Array.from(groupedMap.entries()).map(([displayName, controls]) => ({
      displayName,
      controls: controls.sort((a, b) => {
        return Number(a.controlName.split('_').pop()) - Number(b.controlName.split('_').pop());
      })
    }));
    this.groupedEligibilityDetails = Array.from(groupedMap.entries()).map(([displayName, controls]) => {
      const controlTypeGroups = controls.reduce((acc, control) => {
        const type = control.controlType;
        if (!acc[type]) acc[type] = [];
        acc[type].push(control);
        return acc;
      }, {} as { [type: string]: any[] });

      Object.values(controlTypeGroups).forEach((group: any) => {
        if (group.length === 2) {
          const [first, second] = group.sort((a: any, b: any) => {
            return Number(a.controlName.split('_').pop()) - Number(b.controlName.split('_').pop());
          });

          if (first?.config) {
            if ('placeholder' in first.config) first.config.placeholder = 'From';
          }
          if (second?.config) {
            if ('placeholder' in second.config) second.config.placeholder = 'To';
          }
        }
      });

      return {
        displayName,
        controls: controls.sort((a, b) => {
          return Number(a.controlName.split('_').pop()) - Number(b.controlName.split('_').pop());
        })
      };
    });

    this.eligibilityForm = new FormGroup(formControls);
    this.eligibilityForm.setValidators(this.combinedFormValidator());
    this.eligibilityForm.updateValueAndValidity();
  }

  onOperatorChange(displayName: string, selectedValue: any, controlName: string = ""): void {
    if (this.operatorValues.find(x => x.UniqueID == selectedValue?.data?.value)?.UniqueID) {
      const selectedOperator = selectedValue?.data?.value;
      this.operatorSelectionMap.set(displayName, selectedOperator);      

      const group = this.groupedEligibilityDetails.find(g => g.displayName === displayName);
      if (!group) return;

      let visibleDateControls = 0;
      var dependentControlTypes: any[] = [];
      if (displayName === RewardRuleConstant.TRIPCOUNTDISPLAYNAME)
        dependentControlTypes = ['TextBox'];
      else
        dependentControlTypes = ['DateTime', 'TextBox'];

      const visibleControlsByType: { [type: string]: any[] } = {};
      group.controls
        .filter((c: any) => dependentControlTypes.includes(c.controlType))
        .forEach((controlItem: any) => {
          const control = this.eligibilityForm.get(controlItem.controlName);
          const willBeVisible = this.shouldShowControl(displayName, controlItem.controlName, controlItem.controlType);

          if (control) {
            if (willBeVisible) { 
              control.reset();
              control.clearValidators();
              control.setErrors(null);

              if (!visibleControlsByType[controlItem.controlType]) {
                visibleControlsByType[controlItem.controlType] = [];
              }
              visibleControlsByType[controlItem.controlType].push(controlItem);

              if (controlItem.controlType === 'DateTime') {
                visibleDateControls++;
                control.setValidators([
                  Validators.required,
                  this.dateRangeValidator(RewardRuleConstant.MINDATE, RewardRuleConstant.MAXDATE)
                ]);
              } else if (controlItem.controlType === 'TextBox' && controlItem.displayName.includes(RewardRuleConstant.TRIPCOUNTDISPLAYNAME)) {
                var validators: ValidatorFn[] = [];
                if (selectedOperator == "=") {
                  validators = [Validators.required, Validators.min(1)];
                } else if (selectedOperator == "in between") {
                  validators = [Validators.required, Validators.min(1)];

                } else if (selectedOperator == ">") {
                  validators = [Validators.required, Validators.min(0)];

                } else if (selectedOperator == "<") {
                  validators = [Validators.required, Validators.min(2)];
                }
                control.setValidators(validators);
              } else if (controlItem.controlType === 'TextBox' && !controlItem.displayName.includes(RewardRuleConstant.TRIPCOUNTDISPLAYNAME)) {
                const validators = [Validators.required];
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

      if (selectedOperator === 'in between' || selectedOperator == 'Select date range') {
        for (const controlType in visibleControlsByType) {
          const visibleGroup = visibleControlsByType[controlType];

          if (visibleGroup.length === 2) {
            const sortedGroup = visibleGroup.sort((a, b) => {
              return Number(a.controlName.split('_').pop()) - Number(b.controlName.split('_').pop());
            });

            const [first, second] = sortedGroup;

            if (first?.config && 'placeholder' in first.config) {
              first.config.placeholder = 'From';
            }

            if (second?.config && 'placeholder' in second.config) {
              second.config.placeholder = 'To';
            }
          }
        }
      } else {

        for (const controlType in visibleControlsByType) {
          const visibleGroup = visibleControlsByType[controlType];
          visibleGroup.forEach(controlItem => {
            if (controlItem?.config && 'placeholder' in controlItem.config) {
              controlItem.config.placeholder = ''; 
            }
          });
        }
      }
      this.eligibilityForm.updateValueAndValidity();
    }
    else if (displayName == RewardRuleConstant.GROUPDISPLAYNAME) {
      if (selectedValue?.type == RewardRuleConstant.ONBLUR) {
        if (this.rewardRuleData?.reward?.rewardType == RewardRuleConstant.MULTIPLIER)
          this.validateGroups(selectedValue?.data, controlName);
      }
    }
  }

  validateGroups(selectedGroupIds: number[], controlName: string) {
    const selectedGroups = this.dropdownOriginalLists[controlName]?.filter(x =>
      selectedGroupIds.includes(x.UniqueID)
    );
    const control = this.eligibilityForm.get(controlName);
    this.eligibilityForm.setErrors(null);
    control?.setErrors(null);

    if (!selectedGroups?.length) {
      return;
    }

    // ----------------------------------
    // Helper: normalize YYYY-MM-DD to timestamp
    // ----------------------------------
    const toDate = (dateStr: string) =>
      new Date(dateStr).getTime();

    const firstGroupStart = toDate(selectedGroups[0].StartDate);
    const firstGroupEnd = toDate(selectedGroups[0].EndDate);

    const firstGroupProps = (selectedGroups[0].CorpProps || '')
      .split(',')
      .map((x: any) => x.trim())
      .filter(Boolean)
      .sort();

    // ----------------------------------
    // GROUP VALIDATION (only if multiple groups selected)
    // ----------------------------------
    if (selectedGroups.length > 1) {

      // Date mismatch check
      const hasGroupDateMismatch = selectedGroups.some(group =>
        toDate(group.StartDate) !== firstGroupStart ||
        toDate(group.EndDate) !== firstGroupEnd
      );

      if (hasGroupDateMismatch) {
        this.eligibilityForm.setErrors({ groupDateMismatch: true });
        control?.setErrors({ groupDateMismatch: true });
        return;
      }

      // Property mismatch check
      const hasGroupPropertyMismatch = selectedGroups.some(group => {
        const props = (group.CorpProps || '')
          .split(',')
          .map((x: any) => x.trim())
          .filter(Boolean)
          .sort();

        return JSON.stringify(props) !== JSON.stringify(firstGroupProps);
      });

      if (hasGroupPropertyMismatch) {
        this.eligibilityForm.setErrors({ groupPropertyMismatch: true });
        control?.setErrors({ groupPropertyMismatch: true });
        return;
      }
    }

    // ----------------------------------
    // PARENT DATE VALIDATION
    // ----------------------------------
    const parentStartRaw = this.rewardRuleData?.rewardRuleStartDateTime;
    const parentEndRaw = this.rewardRuleData?.rewardRuleEndDateTime;

    const parentStart = toDate(parentStartRaw?.split('T')[0]);
    const parentEnd = toDate(parentEndRaw?.split('T')[0]);

    const parentOutsideGroupRange =
      parentStart < firstGroupStart ||
      parentEnd > firstGroupEnd;

    if (parentOutsideGroupRange) {
      this.eligibilityForm.setErrors({ parentDateRangeMismatch: true });
      control?.setErrors({ parentDateRangeMismatch: true });
      return;
    }

    // ----------------------------------
    // PARENT PROPERTY VALIDATION
    // ----------------------------------
    const parentPropertyNames = (this.rewardRuleData?.properties || [])
      .flatMap(x => x.split(','))
      .map(x => x.trim())
      .filter(Boolean);
    const parentCorpProps = parentPropertyNames
      .map(name =>
        this.properties?.find(
          p => p.name?.trim() === name
        )?.corpProp
      )
      .filter(Boolean)
      .map(x => x.toString().trim());
    const isParentPropertySubset = parentCorpProps.every(prop =>
      firstGroupProps.includes(prop)
    );

    if (!isParentPropertySubset) {
      this.eligibilityForm.setErrors({ parentPropertyMismatch: true });
      control?.setErrors({ parentPropertyMismatch: true });
      return;
    }
  }  

  getEligibilityControls() {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/eligibility`;
    this.rewardRuleService.GetRewardRuleCriteria(urlname).subscribe({
      next: (response: any) => {
        this.ControlsResult = response?.result?.single;
        this.groupControlsAndBuildForm();
        this.ControlsResult.forEach(category => {
          const details = category.categoryDetails;
          var uniqueDisplayNames: { label: string, isChecked: boolean }[] = [];
          const displayNames = Array.from(new Set(details.map(d => d.displayName)));
          displayNames.sort((a, b) => a.localeCompare(b));
          displayNames?.forEach(item => {
            uniqueDisplayNames.push({ label: item, isChecked: false });
          })
          this.eligibilityWithUniqueDisplayNames.push({
            category: { id: 1, title: category.category },
            uniqueDisplayNames
          });
        });
        this.filteredCategories = this.eligibilityWithUniqueDisplayNames;
        if (this.rewardRuleService.isEditOrCopyModeEnable())
          this.editModeProcessInEligibilityForm();
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.showUnauthorizedError(err);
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

  minValueValidator(min: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (control.value === null || control.value === '') return null;
      const value = Number(control.value);
      return isNaN(value) || value < min ? { minValue: { requiredMin: min } } : null;
    };
  }

  toggleDisplayName(displayName: string, checked: boolean): void {
    if (checked) {
      this.selectedDisplayNames.add(displayName);
      if (!this.checkedDisplayNamesInOrder.includes(displayName)) {
        this.checkedDisplayNamesInOrder.push(displayName);
      }

      const group = this.groupedEligibilityDetails.find(g => g.displayName === displayName);
      let dateTimeCount = 0;
      let textBoxCount = 0;

      group?.controls.forEach((controlItem: any) => {
        const control = this.eligibilityForm.get(controlItem.controlName);
        if (controlItem.controlType == 'DateTime') {
          control?.setValidators([Validators.required, this.dateRangeValidator(RewardRuleConstant.MINDATE, RewardRuleConstant.MAXDATE)]);
          dateTimeCount++;
        }
        else if (controlItem.controlType === 'TextBox') {
          var validators: ValidatorFn[] = [];
          if (controlItem.displayName.includes(RewardRuleConstant.TRIPCOUNTDISPLAYNAME)) {
            var selectedOperator = group.controls.find((x: any) => x.controlType == "DropDown")?.formControl.value;
            if (selectedOperator == "=") {
              validators = [Validators.required, Validators.min(1)];
            } else if (selectedOperator == "in between") {
              validators = [Validators.required, Validators.min(1)];

            } else if (selectedOperator == ">") {
              validators = [Validators.required, Validators.min(0)];

            } else if (selectedOperator == "<") {
              validators = [Validators.required, Validators.min(2)];
            }
          } else {
            validators = [Validators.required];
          }
          const sortOrder = +controlItem.controlName.split('_').pop();
          if (displayName === 'Age') {
            const textBoxControls = group.controls
              .filter((c: any) => c.controlType === 'TextBox');

            const sortedBySortOrder = textBoxControls.sort((a: any, b: any) => {
              const sortA = +a.controlName.split('_').pop();
              const sortB = +b.controlName.split('_').pop();
              return sortA - sortB;
            });

            const lowestSortOrderControlName = sortedBySortOrder[0]?.controlName;

            if (controlItem.controlName === lowestSortOrderControlName) {
              validators.push(this.minValueValidator(this.minimumEnrollmentAge)); // 👈 Your custom min value
            }
          }
          control?.setValidators(validators);
          textBoxCount++;
        }
        else {
          control?.setValidators(Validators.required);
        }

        control?.updateValueAndValidity();
      });
      this.eligibilityForm.markAsPristine();
      this.eligibilityForm.markAsUntouched();

      this.eligibilityForm.updateValueAndValidity();
    } else {
      this.selectedDisplayNames.delete(displayName);
      const index = this.checkedDisplayNamesInOrder.indexOf(displayName);
      if (index > -1) {
        this.checkedDisplayNamesInOrder.splice(index, 1);
      }
      this.operatorSelectionMap.delete(displayName);
      const group = this.groupedEligibilityDetails.find(g => g.displayName === displayName);
      group?.controls.forEach((controlItem: any) => {
        const control = this.eligibilityForm.get(controlItem.controlName);
        control?.reset();
        control?.clearValidators();
        control?.setErrors(null);
        control?.markAsDirty();
        control?.markAsTouched();
        control?.updateValueAndValidity();
      });

      this.eligibilityForm.updateValueAndValidity();
    }
  }

  removeDisplayName(label: string): void {
    this.selectedDisplayNames.delete(label);
    const index = this.checkedDisplayNamesInOrder.indexOf(label);
    if (index > -1) {
      this.checkedDisplayNamesInOrder.splice(index, 1);
    }
    this.operatorSelectionMap.delete(label);
    for (const category of this.eligibilityWithUniqueDisplayNames) {
      const item = category.uniqueDisplayNames.find(d => d.label === label);
      if (item) {
        item.isChecked = false;
        break;
      }
    }
    const group = this.groupedEligibilityDetails.find(g => g.displayName === label);
    group?.controls.forEach((controlItem: any) => {
      const control = this.eligibilityForm.get(controlItem.controlName);
      control?.reset();
      control?.clearValidators();
      control?.setErrors(null);
      control?.markAsDirty();
      control?.markAsTouched();
      control?.updateValueAndValidity();
    });

    this.eligibilityForm.updateValueAndValidity();
  }

  onSearch(data: any): void {
    if (!data?.data || !data.data.trim()) {
      this.filteredCategories = this.eligibilityWithUniqueDisplayNames;
    } else {
      this.filteredCategories = this.eligibilityWithUniqueDisplayNames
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
    return 'col-md-3';
  }

  isGroupInvalid(group: any): boolean {
    return group.controls.some((controlItem: any) => {
      const control = this.eligibilityForm.get(controlItem.controlName);
      return control?.hasError('required') && (control.touched || control.dirty);
    });
  }

  shouldShowControl(displayName: string, controlName: string, controlType: string): boolean {
    const operator = this.operatorSelectionMap.get(displayName);

    const group = this.groupedEligibilityDetails.find(g => g.displayName === displayName);
    if (!group) return false;

    const dependentControls = group.controls.filter((c: any) =>
      ['TextBox', 'DateTime', 'Dropdown'].includes(c.controlType)
    );
    const hasOperatorDropdown = group.controls.some((c: any) =>
      c.controlType === 'DropDown' && this.isOperator(this.dropdownOriginalLists[c.controlName] || [])
    );
    const isOperatorControlled = hasOperatorDropdown && dependentControls.some((c: any) => c.controlName === controlName);

    if (displayName === RewardRuleConstant.TRIPCOUNTDISPLAYNAME && controlType === 'DateTime') {
      return true;
    }
    if (!isOperatorControlled) {
      return true;
    }
    if (!operator) {
      return false;
    }
    const matchingControls = dependentControls;

    const sorted = matchingControls
      .map((c: any) => {
        const parts = c.controlName.split('_').pop()
        const sortOrder = parts ? +parts[parts.length - 1] : NaN;
        return {
          controlName: c.controlName,
          sortOrder
        };
      })
      .filter((c: any) => !isNaN(c.sortOrder))
      .sort((a: { sortOrder: number }, b: { sortOrder: number }) => a.sortOrder - b.sortOrder);

    const controlParts = controlName.split('_').pop();
    const currentSortOrder = controlParts ? +controlParts[controlParts.length - 1] : NaN;

    if (isNaN(currentSortOrder) || sorted.length === 0) return true;

    switch (operator.toLowerCase()) {
      case 'in between':
      case 'select date range':
        return true;
      case 'this week':
      case 'this month':
      case 'this day':
        return false;
      case '=':
      case '>':
      case '<':
        return currentSortOrder === sorted[0].sortOrder;
      default:
        return true;
    }
  }

  handleInputChange(controlName: string, event: any, dataType: string): void {
    if (dataType === 'Int') {
      this.enforcePositiveIntegerRule(controlName, event);
    }
  }

  enforcePositiveIntegerRule(controlName: any, event: any): void {
    let value = event.target.value;
    value = value.replace(/[^0-9]/g, '');
    const numericValue = parseInt(value, 10);
    if (!isNaN(numericValue) && numericValue > 0 && numericValue < 1000000000) {
      event.target.value = numericValue.toString();
    } else {
      event.target.value = '';
    }
    if (controlName && this.eligibilityForm.controls[controlName]) {
      this.eligibilityForm.controls[controlName].setValue(event.target.value, { emitEvent: false });
    }
  }

  hasDateInvalidError(group: any): boolean {
    return group.controls.some((controlItem: any) => {
      const control = this.eligibilityForm.get(controlItem.controlName);
      return control?.hasError('dateOutOfRange');
    });
  }

  hasMinValueError(group: any): boolean {
    return group.controls.some((controlItem: any) => {
      const control = this.eligibilityForm.get(controlItem.controlName);
      return control?.hasError('minValue');
    });
  }

  combinedFormValidator(): ValidatorFn {
    return (formGroup: AbstractControl): ValidationErrors | null => {
      if (this.selectedDisplayNames.size === 0) return null;

      const errors: any = {};

      this.selectedDisplayNames.forEach(displayName => {
        const group = this.groupedEligibilityDetails.find(g => g.displayName === displayName);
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

  buildEligibilityPayload(): string[] {
    const eligibilityList: string[] = [];

    this.groupedEligibilityDetails.forEach(group => {
      const displayName = group.displayName;

      if (!this.selectedDisplayNames.has(displayName)) return;

      const nameControl = group.controls.find((ctrl: any) => ctrl.displayName === displayName);
      const name = nameControl?.name || displayName;

      const operator = this.operatorSelectionMap.get(displayName) || null;
      const fieldName = `${name.trim().startsWith('@') ? '' : '@'}${name.replace(/\s+/g, '')}`;

      const dropDownValue: string[] = [];
      const textBoxValues: any[] = [];
      const dateValues: string[] = [];
      const dropdownControls = group.controls.filter((c: any) => c.controlType === 'DropDown');
      const operatorDropdownControlNames = new Set<string>();
      if (dropdownControls.length > 1 && operator) {
        dropdownControls.forEach((c: any) => {
          if (this.dropdownOriginalLists[c.controlName]?.some((item: any) => item.Value?.toLowerCase() === operator.toLowerCase())) {
            operatorDropdownControlNames.add(c.controlName);
          }
        });
      }
      if (dropdownControls.length == 1 && operator) {
        dropdownControls.forEach((c: any) => {
          if (this.dropdownOriginalLists[c.controlName]?.some((item: DataValue) => item.UniqueID?.toLowerCase() === operator.toLowerCase())) {
            operatorDropdownControlNames.add(c.controlName);
          }
        });
      }

      group.controls.forEach((controlItem: any) => {
        const control = this.eligibilityForm.get(controlItem.controlName);
        const isVisible = this.shouldShowControl(displayName, controlItem.controlName, controlItem.controlType);

        if (!control || !isVisible || control.value === null || control.value === '') return;

        if (controlItem.controlType === 'DropDown') {
          if (operatorDropdownControlNames.has(controlItem.controlName)) return;

          if (Array.isArray(control.value)) {
            const values = control.value
              .map((v: any) => (typeof v === 'string' ? v : v?.Value || v?.value))
              .filter((v: string) => v && v.trim().length > 0);
            if (values.length > 0) {
              dropDownValue.push(...values);
            }
          } else {
            dropDownValue.push(typeof control.value === 'string'
              ? control.value
              : control.value?.Value || control.value?.value);
          }
        } else if (controlItem.controlType === 'TextBox') {
          textBoxValues.push(control.value);
        } else if (controlItem.controlType === 'DateTime') {
          const dateStr = this.datePipe.transform(control.value, RewardRuleConstant.DATEFORMAT) ?? "";
          dateValues.push(dateStr);
        }
      });

      const conditions: string[] = [];
      const addedConditions = new Set<string>();

      if (operator?.toLowerCase() === 'in between' || operator?.toLowerCase() === 'select date range') {
        if (textBoxValues.length === 2) {
          const cond1 = `${fieldName} >= ${textBoxValues[0]}`;
          const cond2 = `${fieldName} <= ${textBoxValues[1]}`;
          const combinedCond = `${cond1} AND ${cond2}`;
          if (!addedConditions.has(combinedCond)) {
            conditions.push(combinedCond);
            addedConditions.add(combinedCond);
          }
        }
        if (dateValues.length === 2) {
          const cond1 = `${fieldName} >= ${this.datePipe.transform(dateValues[0], RewardRuleConstant.DATEFORMAT)}`;
          const cond2 = `${fieldName} <= ${this.datePipe.transform(dateValues[1], RewardRuleConstant.DATEFORMAT)}`;
          const combinedCond = `${cond1} AND ${cond2}`;
          if (!addedConditions.has(combinedCond)) {
            conditions.push(combinedCond);
            addedConditions.add(combinedCond);
          }
        }
      } else if (operator && operator?.toLowerCase() != 'in between' && operator?.toLowerCase() != 'select date range') {
        if (textBoxValues.length === 1) {
          const cond = `${fieldName} ${operator} ${textBoxValues[0]}`;
          if (!addedConditions.has(cond)) {
            conditions.push(cond);
            addedConditions.add(cond);
          }
        }
        if (dateValues.length === 1) {
          const cond = `${fieldName} ${operator} ${this.datePipe.transform(dateValues[0], RewardRuleConstant.DATEFORMAT)}`;
          if (!addedConditions.has(cond)) {
            conditions.push(cond);
            addedConditions.add(cond);
          }
        }
        if (dateValues.length === 0) {
          const cond = `${fieldName} = ${operator}`;
          if (!addedConditions.has(cond)) {
            conditions.push(cond);
            addedConditions.add(cond);
          }
        }
        if (dateValues.length === 2) {
          const cond1 = `${fieldName} >= ${this.datePipe.transform(dateValues[0], RewardRuleConstant.DATEFORMAT)}`;
          const cond2 = `${fieldName} <= ${this.datePipe.transform(dateValues[1], RewardRuleConstant.DATEFORMAT)}`;
          const combinedCond = `${cond1} AND ${cond2}`;
          if (!addedConditions.has(combinedCond)) {
            conditions.push(combinedCond);
            addedConditions.add(combinedCond);
          }
        }
      }
      if (!operator && textBoxValues.length === 2) {
        const cond1 = `${fieldName} >= ${textBoxValues[0]}`;
        const cond2 = `${fieldName} <= ${textBoxValues[1]}`;
        const combinedCond = `${cond1} AND ${cond2}`;
        if (!addedConditions.has(combinedCond)) {
          conditions.push(combinedCond);
          addedConditions.add(combinedCond);
        }
      }
      if (!operator && dateValues.length === 2) {
        const cond1 = `${fieldName} >= ${this.datePipe.transform(dateValues[0], RewardRuleConstant.DATEFORMAT)}`;
        const cond2 = `${fieldName} <= ${this.datePipe.transform(dateValues[1], RewardRuleConstant.DATEFORMAT)}`;
        const combinedCond = `${cond1} AND ${cond2}`;
        if (!addedConditions.has(combinedCond)) {
          conditions.push(combinedCond);
          addedConditions.add(combinedCond);
        }
      }
      if (!operator && dropDownValue.length > 0) {
        const conditionParts = dropDownValue.map(v => `${fieldName} = ${v}`);
        const eqCond = conditionParts.length > 1
          ? `${conditionParts.join(' OR ')}`
          : conditionParts[0];
        if (!addedConditions.has(eqCond)) {
          conditions.push(eqCond);
          addedConditions.add(eqCond);
        }
      }
      if (conditions.length > 0) {
        eligibilityList.push(conditions.join(' AND '));
      }
    });
    return eligibilityList;
  }

  SavePlayerEligibility(data: string[], isFromCancelButton: boolean = false, isFromBackButton: boolean = false) {
    var rewardRuleObj: RewardRule = {} as RewardRule;    
    var eligibilityObj: PlayerEligibility = {} as PlayerEligibility;
    eligibilityObj.meetsAllConditions = this.eligibilityForm.get("selectedRadioOption")?.value == 'AND' ? true : false;
    eligibilityObj.playerEligibilityCriterias = data;    

    if (!this.rewardRuleService.isEditOrCopyModeEnable() && (this.rewardRuleData.playerEligibility == undefined || this.rewardRuleData.playerEligibility == null)) {
      rewardRuleObj = this.rewardRuleData;
      eligibilityObj.playerEligibilityCriterias = data;
      if ((rewardRuleObj.reward == undefined || rewardRuleObj.reward == null)) {
        rewardRuleObj.reward = {} as Reward;
      }
      rewardRuleObj.playerEligibility = eligibilityObj;
      this.saveFinalData(rewardRuleObj, isFromCancelButton, isFromBackButton);
    }
    else {
      const runAsync = async () => {
        let ruleid: number;
        let ruleDetails: any;
        let rulestatus: string;

        if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
          ruleid = this.rewardRuleData.ruleId;
          rulestatus = RewardRuleConstant.DRAFT;
        }
        else {
          ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromSessionStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
          ruleid = ruleDetails.ruleId;
          rulestatus = ruleDetails.ruleStatus;
        }
        let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
        const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
        const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
          error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
            this.showUnauthorizedError(error) : null;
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
      runAsync().then(async () => {
        this.rewardRuleData.activationSchedule = this.editResponseData.activationSchedule
        this.rewardRuleData.properties = this.editResponseData.properties[0].split(',').map(str => str.trim())
        this.rewardRuleData.ruleName = this.editResponseData.ruleName
        this.rewardRuleData.ruleId = this.editResponseData.ruleId
        this.rewardRuleData.rewardRuleRestrictions = this.editResponseData.rewardRuleRestrictions
        this.rewardRuleData.rewardRuleStartDateTime = this.editResponseData.rewardRuleStartDateTime
        this.rewardRuleData.rewardRuleEndDateTime = this.editResponseData.rewardRuleEndDateTime
        rewardRuleObj = this.rewardRuleData;
        rewardRuleObj.playerEligibility = eligibilityObj;
        rewardRuleObj.criteria = this.editResponseData.criteria;
        if (this.editResponseData.reward != undefined && (this.editResponseData.reward.multiPlierReward == undefined || this.editResponseData.reward.multiPlierReward == null)) {
          rewardRuleObj.reward = this.editResponseData.reward;
        }
        else {
          rewardRuleObj.reward = this.editResponseData.reward;
          let d2 = this.editResponseData.reward;
          let d3: any = data.find(x => x.includes('@Tier'));
          if (d2 != undefined && d2.multiPlierReward.defineForEachTier) {

            let tierDataUrl: string = `${environment.web_propertyeapi_url}propertyinfo/clubranks`;
            const tierDataResponse = this.externalService.GetAllData(tierDataUrl);
            const tierDataResult = await lastValueFrom(tierDataResponse).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.showUnauthorizedError(error) : null; });
            let tierResponse = tierDataResult.result.single.filter((X: any) => X.clubActive === true)
            let allActiveTiers = [];
            if (tierResponse != undefined) {
              if (rewardRuleObj.playerEligibility.meetsAllConditions && d3 != undefined) {
                let f1 = d3.split('OR');
                let exstitier = d2.multiPlierReward
                let persitExistingTier = exstitier.tierMultiplierDefinitionsValue;
                exstitier.tierMultiplierDefinitionsValue=[];

                for (let index = 0; index < f1.length; index++) {
                  const element = f1[index];
                  let f2 = element.split('=')
                  let tierId = f2[1].trim();
                  let newtier = tierResponse.find((x: any) => x.clubId == tierId);
                  let t1 = persitExistingTier.find((x: any) => x.tierName == newtier.clubName);
                  let earning: any;
                  if (t1 != undefined) {
                    earning = t1.maxEarning;
                  }
                  exstitier.tierMultiplierDefinitionsValue.push({ tierName: newtier.clubName, maxEarning: earning == undefined ? exstitier.maxBaseEarning : earning });

                }
                persitExistingTier = [];

                rewardRuleObj.reward.multiPlierReward.tierMultiplierDefinitionsValue = exstitier.tierMultiplierDefinitionsValue;
              } else {
                for (let index = 0; index < tierResponse.length; index++) {
                  const element = tierResponse[index];

                  // Check if tierName already exists in the array
                  const alreadyExists = d2.multiPlierReward.tierMultiplierDefinitionsValue.some(
                    (x: any) => x.tierName === element.clubName
                  );

                  // If it already exists, skip this iteration
                  if (alreadyExists) {
                    continue;
                  }

                  // Find tier details
                  const t1 = d2.multiPlierReward.tierMultiplierDefinitionsValue.find(
                    (x: any) => x.tierName === element.clubName
                  );

                  let earning: any;
                  if (t1 !== undefined) {
                    earning = t1.maxEarning;
                  }

                  // Push only if not existing
                  d2.multiPlierReward.tierMultiplierDefinitionsValue.push({
                    tierName: element.clubName,
                    maxEarning:
                      earning === undefined
                        ? d2.multiPlierReward.maxBaseEarning
                        : earning,
                  });
                }

                rewardRuleObj.reward.multiPlierReward.tierMultiplierDefinitionsValue =
                  d2.multiPlierReward.tierMultiplierDefinitionsValue;

              }      
            }
          }
          else {
            rewardRuleObj.reward = this.editResponseData.reward;            
          }
          
        }
        rewardRuleObj.extensions = [
          { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
          { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
          { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: this.editResponseData.ruleStatus }
        ]
        this.saveFinalData(rewardRuleObj, isFromCancelButton, isFromBackButton);
      });
    }
  }

  private saveFinalData(rewardRuleObj: RewardRule, isFromCancelButton: boolean, isFromBackButton: boolean) {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
    this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
      catchError((error) => {
        return throwError(() => error);
      })
    ).subscribe({
      next: (res: RewardRuleResponse) => {
        this.eligibilityForm.markAsPristine();
        this.eligibilityForm.markAsUntouched();
        this.eligibilityForm.updateValueAndValidity();
        if (isFromCancelButton)
          this.rewardRuleService.redirectToListPage();
        else if (isFromBackButton) {
          let backRouteDetails: any = { backCall: isFromBackButton, rewardData: res?.result?.single[0]?.right, stepperClick: this.isStepperClick ? this.isStepperClick : undefined };
          this.backEligibility.emit(backRouteDetails);
        }
        else {
          let responseData: RewardRule = res?.result?.single[0]?.right;
          if (responseData.reward != null && responseData.reward != undefined && responseData.reward.bucketEarningReward != null
            && responseData.reward.bucketEarningReward != undefined) {
            responseData.reward.bucketEarningReward.accountName = rewardRuleObj.reward.bucketEarningReward.accountName;
          }
          this.saveEligibility.emit(responseData);
        }
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.showUnauthorizedError(err);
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

  submitEligibilityForm(isFromCancelButton: boolean = false, isFromBackButton: boolean = false) {
    if (this.eligibilityForm.valid) {
      var data: string[];
      data = this.buildEligibilityPayload();
      this.SavePlayerEligibility(data, isFromCancelButton, isFromBackButton);
    } else {
      this.selectedDisplayNames.forEach(displayName => {
        const group = this.groupedEligibilityDetails.find(g => g.displayName === displayName);
        if (!group) return;

        group.controls.forEach((controlItem: any) => {
          const control = this.eligibilityForm.get(controlItem.controlName);
          const isVisible = this.shouldShowControl(displayName, controlItem.controlName, controlItem.controlType);

          if (control && isVisible) {
            control.markAsTouched();
          }
        });
      });
    }
  }


  backFromEligibility() {
    this.isBackRoute = true;
    this.isStepperClick = undefined;
    const hasUnsavedChanges = this.hasVisibleDirtyOrInvalidControls();
    if (hasUnsavedChanges || this.eligibilityForm.touched) {
      (document.querySelector('#eligibility-back-button-modal button') as HTMLElement).click();
    } else {
      this.backEligibility.emit({ backCall: this.isBackRoute });
      this.isBackRoute = false;
    }
  }

  cancelFromEligibility() {
    (document.querySelector('#eligibility-cancel-button-modal button') as HTMLElement).click();
  }

  cancelEligibilityConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.rewardRuleService.redirectToListPage();
        break;
      case this.cancelButtonPopUpLabel == undefined ? 'Save as Draft' : this.cancelButtonPopUpLabel:
        this.submitEligibilityForm(true, false);
        break;
    }
  }

  backEligibilityConfirmation(value: any) {
    switch (value?.Action?.actionType) {
      case '':
        this.isBackRoute = false;
        this.isStepperClick=undefined;
        this.savedAfterPopup.emit({ saved: false });
        break;
      case "dontSave":
        this.editModeProcessInEligibilityForm().then(x => {
          this.backEligibility.emit({backCall:this.isBackRoute,stepperClick:this.isStepperClick});
          this.isBackRoute = false;
          this.isStepperClick=undefined;
        })
       
        break;
      case 'save':        
        if (this.eligibilityForm.invalid) {
          this.isStepperClick = undefined;
          this.eligibilityForm.markAllAsTouched();
          this.savedAfterPopup.emit({ saved: false, isvalid: 'invalid' });
        } else {
          this.submitEligibilityForm(false, true);
          this.savedAfterPopup.emit({ saved: true });
        }
        this.isBackRoute = false;
        break;
      case '':
        this.isBackRoute = false;
        this.isStepperClick=undefined;
        this.savedAfterPopup.emit({ saved: false });
        break;
    }
  }

  isPartOfInvalidRange(groupName: string, controlName: string): boolean {
    const errorKey = 'numericOrderInvalid_' + groupName;
    const rangeError = this.eligibilityForm?.errors?.[errorKey];
    if (!rangeError) return false;

    const group = this.groupedEligibilityDetails.find(g => g.displayName === groupName);
    if (!group) return false;

    return group.controls.some((c: any) => c.controlName === controlName);
  }

  public checkDirtyAndConfirmNavigation() {
    const hasUnsavedChanges = this.hasVisibleDirtyOrInvalidControls();
    if (hasUnsavedChanges || this.eligibilityForm.touched) {
      (document.querySelector('#eligibility-back-button-modal button') as HTMLElement).click();
      this.isStepperClick = true;
      this.confirmNavigation.emit(false);
      return false;
    } else {
      this.confirmNavigation.emit(true);
      return true;
    }
  }

  private hasVisibleDirtyOrInvalidControls(): boolean {
    for (let displayName of this.selectedDisplayNames) {
      const group = this.groupedEligibilityDetails.find(g => g.displayName === displayName);
      if (!group) {
        continue;
      }
      for (let controlItem of group.controls) {
        const control = this.eligibilityForm.get(controlItem.controlName);
        const isVisible = this.shouldShowControl(displayName, controlItem.controlName, controlItem.controlType);
        if (control && isVisible && (control.dirty || control.invalid)) {
          return true;
        }
      }
    }
    return false;
  }

  async editModeProcessInEligibilityForm() {
    try {
      let ruleid:number;
      let ruleDetails:any;
      let rulestatus:string;

      if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
        ruleid = this.rewardRuleData.ruleId;
        rulestatus = RewardRuleConstant.DRAFT;
      }
      else {
        ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromSessionStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
        ruleid = ruleDetails.ruleId;
        rulestatus = ruleDetails.ruleStatus;
      }

      let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
      const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
      const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
        error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
          this.showUnauthorizedError(error) : null;
      });
      if (getallResponse.result.single != undefined) {
        if (this.filteredCategories != undefined && this.filteredCategories.length > 0) {
          this.filteredCategories.forEach(element => {
            element.uniqueDisplayNames.forEach(unqDName => {
              unqDName.isChecked=false;
              this.toggleDisplayName(unqDName.label, false)
            });
          });
        }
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
        if (this.editResponseData.playerEligibility != undefined && this.editResponseData.playerEligibility != null) {
          let meetCondition: boolean = this.editResponseData.playerEligibility.meetsAllConditions;
          this.eligibilityForm.get("selectedRadioOption")?.setValue(meetCondition ? 'AND' : 'OR');
          let actualdatafromapi = this.editResponseData.playerEligibility.playerEligibilityCriterias;
          this.bindcontrolwithdata(actualdatafromapi);
          if (this.eligibilityCancelPopupModelConfig.buttons != undefined) {
            this.eligibilityCancelPopupModelConfig.buttons[0].label = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
            this.cancelButtonPopUpLabel = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
          }
          setTimeout(() => {
            this.eligibilityForm.markAsPristine();
            this.eligibilityForm.markAsUntouched();
            this.eligibilityForm.updateValueAndValidity({ emitEvent: false });
          }, 0);
        }
      }
    } catch (error) {
      if (this.authService.isAuthenticated()) {
        this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
        (document.querySelector('#error-eligibility-snackbar-wrapper button') as HTMLElement).click();
      }
    }
  }
  bindcontrolwithdata(actualdatafromapi: string[]) {
    let unq = this.filteredCategories[0].uniqueDisplayNames;   
    actualdatafromapi.forEach((element: string) => {
      let matches: any = element.match(/@\w+/g);
      let varaibleName = matches[0];
      let n1 = this.groupedEligibilityDetails.filter(item => item.controls.some((display: any) => display.name === varaibleName)).map(item => item);
      if (n1 != undefined && n1.length > 0) {
        let dname = n1[0].displayName
        let outputres: any = this.filteredCategories[0].uniqueDisplayNames.filter(x => x.label === dname)
        this.filteredCategories[0].uniqueDisplayNames.forEach(element1 => {
          if (element1.label == dname) {
            element1.isChecked = true;
          }
        });
        for (let index = 0; index < n1[0].controls.length; index++) {
          const element123 = n1[0].controls[index];
          if (element.includes('@fn_NumberOfTrips')) {
            let d1 = element.split('AND')
            if (d1.length > 3) {
              if (element.includes('AND') && element123.controlType == 'DropDown') {
                this.eligibilityForm.get(element123.controlName)?.setValue(element123.name == '@Birthday' ? 'Select date range' : 'in between')
                let d2: any = { data: { value: 'in between' }, type: 'SELECT' }
                this.onOperatorChange(dname, d2)
              }
              if (element.includes('AND') && (element123.controlType == 'DateTime' || element123.controlType == 'TextBox')) {
                let d3 = element.split('AND');
                let r1 = n1[0].controls.length > 2 ? index - 1 : index;
                const elementnew = d3[r1];
                if (elementnew != undefined) {
                  if (elementnew.includes('>=')) {
                    let d5: any = elementnew.split('>=')[1].trim();
                    this.eligibilityForm.get(element123.controlName)?.setValue(d5);
                  }
                  if (elementnew.includes('<=')) {
                    let d5: any = elementnew.split('<=')[1].trim();
                    this.eligibilityForm.get(element123.controlName)?.setValue(d5)
                  }
                }
              }

              this.toggleDisplayName(dname, true)
              this.shouldShowControl(dname, element123.controlName, element123.controlType)
            }
            else {
              if (element.includes('AND') && element123.controlType == 'DropDown') {
                let d3 = element.split('AND');
                let op1 = d3[0].includes('>') ? '>' : d3[0].includes('<') ? '<' : '=';
                this.eligibilityForm.get(element123.controlName)?.setValue(op1)
                let d2: any = { data: { value: op1 }, type: 'SELECT' }
                this.onOperatorChange(dname, d2)
                this.toggleDisplayName(dname, true)
                this.shouldShowControl(dname, element123.controlName, element123.controlType)
              }
              else if (element.includes('AND') && (element123.controlType == 'DateTime' || element123.controlType == 'TextBox')) {
                if (element123.controlName != '@fn_NumberOfTrips_4') {
                  let d3 = element.split('AND');
                  let r1 = n1[0].controls.length > 2 ? Number(element123.controlName.split('_')[2]) > 4 ? (index - 2) : (index - 1) : index;
                  const elementnew = d3[r1];
                  if (elementnew != undefined) {
                    if (elementnew.includes('>=')) {
                      let d5: any = elementnew.split('>=')[1].trim();
                      this.eligibilityForm.get(element123.controlName)?.setValue(d5);
                    }
                    else if (elementnew.includes('<=')) {
                      let d5: any = elementnew.split('<=')[1].trim();
                      this.eligibilityForm.get(element123.controlName)?.setValue(d5)
                    }
                    else {
                      let op1 = elementnew.includes('>') ? '>' : elementnew.includes('<') ? '<' : '=';
                      if (elementnew.includes(op1)) {
                        let d5: any = elementnew.split(op1)[1].trim();
                        this.eligibilityForm.get(element123.controlName)?.setValue(d5);
                      }
                    }               
                  }
                  
                }
                else {
                  this.eligibilityForm.get(element123.controlName)?.reset()
                  this.eligibilityForm.get(element123.controlName)?.clearValidators()
                  this.eligibilityForm.get(element123.controlName)?.setErrors(null);
                }               
              }
            }            
          }
          else {
            if (element.includes('OR')) {
              let d3 = element.split('OR');
              let d4: any[] = [];
              d3.forEach(elementnew => {
                let d5: any = elementnew.split('=')[1].trim();
                d4.push(d5)
              });
              this.eligibilityForm.get(element123.controlName)?.setValue(d4)
                this.toggleDisplayName(dname, true)
                this.shouldShowControl(dname, element123.controlName, element123.controlType)
            }
            else if (element.includes('AND') && element123.controlType == 'DropDown') {
              this.eligibilityForm.get(element123.controlName)?.setValue(element123.name == '@Birthday' ? 'Select date range' : 'in between')
              let d2: any = { data: { value: 'in between' }, type: 'SELECT' }
              this.onOperatorChange(dname, d2)
                this.toggleDisplayName(dname, true)
                this.shouldShowControl(dname, element123.controlName, element123.controlType)
            }
            else if (element.includes('AND') && (element123.controlType == 'DateTime' || element123.controlType == 'TextBox')) {
              let d3 = element.split('AND');
              let r1 = n1[0].controls.length > 2 ? index - 1 : index;
              const elementnew = d3[r1];
              if (elementnew != undefined) {
                if (elementnew.includes('>=')) {
                  let d5: any = elementnew.split('>=')[1].trim();
                  this.eligibilityForm.get(element123.controlName)?.setValue(d5);
                }
                if (elementnew.includes('<=')) {
                  let d5: any = elementnew.split('<=')[1].trim();
                  this.eligibilityForm.get(element123.controlName)?.setValue(d5)
                }
              }
              this.toggleDisplayName(dname, true)
              this.shouldShowControl(dname, element123.controlName, element123.controlType)
            }
            else if ((element.includes('=') || element.includes('<') || element.includes('>')) && !element.includes('OR') && !element.includes('AND')) {
              if (element123.name == '@Birthday' && element123.controlType == 'DropDown') {
                let a1 = element.split('=');
                let trimValue=a1[1].trim();                
                this.eligibilityForm.get(element123.controlName)?.setValue(trimValue);
                this.toggleDisplayName(dname, true)
                this.shouldShowControl(dname, element123.controlName, element123.controlType)

              }
              else {
                let op23 = element.includes('>') ? '>' : element.includes('<') ? '<' : '=';
                if (this.dropdownOriginalLists[element123.controlName] != undefined && element123.controlType == 'DropDown') {
                  let t = this.operatorValues.filter(x => x.UniqueID === op23);
                  let d45 = this.dropdownOriginalLists[element123.controlName]?.some((display: any) => display.Value === 'in between');
                  if (d45 == true) {
                    this.eligibilityForm.get(element123.controlName)?.setValue(t[0].UniqueID)
                    let d2: any = { data: { value: op23 }, type: 'SELECT' }
                    this.onOperatorChange(dname, d2)
                  }
                  else {
                    this.eligibilityForm.get(element123.controlName)?.setValue([element.split(op23)[1].trim()])
                  }
                   this.toggleDisplayName(dname, true)
                  this.shouldShowControl(dname, element123.controlName, element123.controlType)
                 
                }
                else if (element123.controlType == 'Textbox' || element123.controlType == 'DateTime') {
                  let a1 = element.split(op23);
                  if (!a1[1].includes('This week') && !a1[1].includes('This month') && !a1[1].includes('This day')) {
                    this.eligibilityForm.get(element123.controlName)?.setValue(a1[1].trim())
                    this.toggleDisplayName(dname, true)
                    this.shouldShowControl(dname, element123.controlName, element123.controlType)
                  }
                  else {
                    this.eligibilityForm.get(element123.controlName)?.reset()
                    this.eligibilityForm.get(element123.controlName)?.clearValidators()
                    this.eligibilityForm.get(element123.controlName)?.setErrors(null);
                  }                  
                }
              }
            }        

          }
        }
      }
    });
  }

  changesRadioOption(value: any) {
    const control = this.eligibilityForm.get('selectedRadioOption');
    control?.setValue(value);
    control?.markAsTouched();
    control?.markAsDirty();
  }

  get selectedRadioControl(): FormControl {
    return this.eligibilityForm.get('selectedRadioOption') as FormControl;
  }

  getTripCountValidationMsg(group: any):string {
    return group.controls.find((x: any) => x.controlType == "DropDown")?.formControl.value;
  }
  handleEligibilityFooterClick(event: IFooterEvent) {
    switch (event?.button?.actionType) {
      case 'eligibility-submit':
        this.submitEligibilityForm();
        break;
      case 'eligibility-cancel':
        this.cancelFromEligibility();
        break;
      case 'eligibility-back':
        this.backFromEligibility();
        break;
    }
  }

  getFormControl(controlName: string): FormControl {
    return this.eligibilityForm.get(controlName) as FormControl;
  }

  private showUnauthorizedError(error: any): void {
    this.errorSnackbarConfig.message = getUnauthorizedErrorMessage(error);
    (document.querySelector('#error-eligibility-snackbar-wrapper button') as HTMLElement)?.click();
  }
}

