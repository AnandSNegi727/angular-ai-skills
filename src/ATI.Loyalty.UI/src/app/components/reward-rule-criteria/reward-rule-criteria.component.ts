import { Component, EventEmitter, Input, Output, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { AuthService } from '@aristocrat/components/auth';
import { IAccordionConfig, IAccordionPanelConfig, IAccordionPanelData } from '@aristocrat/components/molecules/accordion';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { Criteria, DataValue, ControlsSingle, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { IDatePickerConfig } from '@aristocrat/components/atoms/date-picker';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { catchError, lastValueFrom, throwError } from 'rxjs';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { DatePipe } from '@angular/common';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { EnumRewardType, RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { ExternalService } from 'src/app/services/external.service';
import { HttpErrorResponse } from '@angular/common/http';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';

@Component({
  selector: 'app-reward-rule-criteria',
  templateUrl: './reward-rule-criteria.component.html',
  styleUrl: './reward-rule-criteria.component.css',
  providers: [DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardRuleCriteriaComponent {

  @Output() saveCriteria = new EventEmitter<RewardRule>();
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() backCriteria = new EventEmitter<any>();
  ControlsResult: ControlsSingle[];
  editResponseData:RewardRule;
  operatorValues: DataValue[] = [
    { UniqueID: "=", Value: "equals to" },
    { UniqueID: ">", Value: "greater than" },
    { UniqueID: "<", Value: "less than" },
    { UniqueID: "in between", Value: "in between" }]
  errorSnackbarConfig: any = {};
  criteriaSearchBarConfig: ISearchBarConfig = {
    id: "search-bar",
    placeholder: "Search",
    type: "text",
    size: "small",
    disabled: false,
    color: "gray",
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
  categoriesWithUniqueDisplayNames: { category: IAccordionPanelData;config:any; uniqueDisplayNames: { label: string, isChecked: boolean }[] }[] = [];
  filteredCategories: typeof this.categoriesWithUniqueDisplayNames = [];
  singleDisplayCategories: string[] = [];
  categoryForm: FormGroup = new FormGroup({});
  customOptions = [{ label: "Meets All Conditions", value: "AND" }, { label: "Meets Any of the Following Conditions", value: "OR" }];
  groupedCategoryDetails: any[] = [];
  checkedDisplayNamesInOrder: string[] = [];
  selectedDisplayNames: Set<string> = new Set();
  @Output() confirmNavigation = new EventEmitter<boolean>();
  @Output() savedAfterPopup = new EventEmitter<{ saved: boolean, isvalid?: string }>();
  operatorSelectionMap: Map<string, string> = new Map();
  criteriaCancelPopupModelConfig: IPopUpDialogData = {
    crossIcon: true,
    popupTitleIcon: "at-popup-danger",
    title: "Are you sure you want to cancel?",
    body: "All your progress will be lost.",
    buttons: [
      {
        label: "Save as Draft",
        disabled: false,
        color: "secondary",
        show: true,
        actionType: "saveasdraft",
        id: "saveasdraft",
        type: "secondary",
        size: "medium"
      },
      {
        label: "Yes",
        disabled: false,
        color: "primary",
        show: true,
        actionType: "cancel",
        id: "cancel",
        type: "primary",
        size: "medium"
      }
    ],
    mobileButtonAlignment: "horizontal",
    projectedContent: false,
    popUpType: "Message"
  }
  criteriaBackPopupModelConfig: IPopUpDialogData = {
    crossIcon: true,
    popupTitleIcon: "at-popup-danger",
    title: "Save your changes?",
    body: "Your changes will be lost if you don’t save them.",
    buttons: [
      {
        label: "Don't Save",
        disabled: false,
        color: "secondary",
        show: true,
        actionType: "discard",
        id: "discard",
        type: "secondary",
        size: "medium"
      },
      {
        label: "Save",
        disabled: false,
        color: "primary",
        show: true,
        actionType: "save",
        id: "save",
        type: "primary",
        size: "medium"
      }
    ],
    mobileButtonAlignment: "horizontal",
    projectedContent: false,
    popUpType: "Message"
  }
  dropdownOriginalLists: { [controlName: string]: any[] } = {};
  isBackRoute:boolean=false;
  isStepperClick:boolean|undefined=undefined;
   criteriaRatingTypeChnageModelConfig: IPopUpDialogData = {
   crossIcon: true,
   popupTitleIcon: "at-popup-danger",
   title: "Are you sure to change the rating type?",
   body: "Changing the rating type will clear your existing reward mapping. This action cannot be undone. Continue?",
   buttons: [
     {
       label: "No",
       disabled: false,
       color: "primary",
       show: true,
       actionType: "save",
       id: "save",
       type: "primary",
       size: "medium"
     }, {
       label: "Yes",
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


  footerConfig: IFooter = {
    buttons: [
      {
        label: "Back",
        ariaLabel: "Back Form",
        disabled: false,
        color: "secondary",
        show: true,
        actionType: "criteria-back",
        form: "categoryForm",
        id: "criteria-back",
        type: "secondary",
        size: "medium"
      },
      {
        label: "Cancel",
        ariaLabel: "Cancel Form",
        disabled: false,
        color: "secondary",
        show: true,
        actionType: "criteria-cancel",
        form: "categoryForm",
        id: "criteria-cancel",
        type: "secondary",
        size: "medium"
      },
      {
        label: "Save & Next",
        ariaLabel: "Submit Form",
        disabled: false,
        color: "primary",
        show: true,
        actionType: "criteria-submit",
        form: "categoryForm",
        id: "criteria-submit",
        type: "primary",
        size: "medium"
      }
    ]
  };
  accordionVisible = true;
  constructor(public rewardruleHelper: RewardRuleHelper, private datePipe: DatePipe, private router: Router, private rewardRuleService: RewardruleService, 
    public authService: AuthService,private externalService: ExternalService) {
  }

  ngOnInit() {
    this.initializeComponent();
  }

  private initializeComponent() {   
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE, 0);
    this.categoriesWithUniqueDisplayNames = [];
    this.singleDisplayCategories = [];
    this.getCriteriaControls();
    this.categoryForm.valueChanges.subscribe(() => {
      this.categoryForm.updateValueAndValidity({ emitEvent: false });
    });
  }

  isOperator(dropdown: DataValue[]): boolean {
    return dropdown?.every(opt => ['=', '>', '<', 'in between'].includes(opt.UniqueID));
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
            suppressRequiredError: true
          } as IInputFieldConfig;
          break;

        case 'DropDown':
          const isOperator = this.isOperator(detail.dataValue ?? []);
          let originalList: any[] = [];
          if (Array.isArray(detail.dataValue) && detail.dataValue.length > 0) {
            // First, clean up UniqueID (remove trailing/leading spaces)
            const cleanedData = detail.dataValue.map(item => ({
              ...item,
              UniqueID: item?.UniqueID?.toString().trim(), // Ensure UniqueID is trimmed
            }));

            const sampleValue = cleanedData.find(item => item?.Value != null)?.Value;
            const isNumeric = !isNaN(Number(sampleValue));

            originalList = cleanedData.sort((a, b) => {
              const aVal = a.Value ?? '';
              const bVal = b.Value ?? '';

              return isNumeric
                ? Number(aVal) - Number(bVal)
                : aVal.toString().localeCompare(bVal.toString());
            });
          }
          this.dropdownOriginalLists[controlName] = originalList;
          config = {
            id: "",
            multiple: (detail.displayName != RewardRuleConstant.RATINGTYPE) && !isOperator,
            showSearch: !isOperator,
            showSelectAll: !isOperator,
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

    this.groupedCategoryDetails = Array.from(groupedMap.entries()).map(([displayName, controls]) => ({
      displayName,
      controls: controls.sort((a, b) => {
        return Number(a.controlName.split('_').pop()) - Number(b.controlName.split('_').pop());
      })
    }));
    this.groupedCategoryDetails = Array.from(groupedMap.entries()).map(([displayName, controls]) => {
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
    this.categoryForm = new FormGroup(formControls);
    this.categoryForm.setValidators(this.combinedFormValidator());
    this.categoryForm.updateValueAndValidity();
  }

  searchDropdownItems(event: any, controlName: string): void {
    const searchText = event?.data?.trim().toLowerCase() || '';
    const originalList = this.dropdownOriginalLists[controlName];

    const group = this.groupedCategoryDetails.find(g =>
      g.controls.some((c: any) => c.controlName === controlName)
    );

    const controlItem = group?.controls.find((c: any) => c.controlName === controlName);
    if (!controlItem) return;

    if (searchText === '') {
      controlItem.config.list = [...originalList];
    } else {
      controlItem.config.list= originalList.filter(item =>
        item.Value.toLowerCase().includes(searchText)
      );
      if (controlItem.config.list.length === 0) {
        var blankObject: DataValue = { UniqueID: '', Value: 'No results found' };
        controlItem.config.list?.push(blankObject);
      }
    }
    if (controlItem.controlType === "DropDown") {
      if (!this.validateLabelsAgainstList(controlItem?.config?.dropdownControl?.value, controlItem.config.list)) {
        controlItem?.config?.dropdownControl?.setValue('');
      }
    }
  }

  onOperatorChange(displayName: string, selectedValue: any): void {
    if (displayName === RewardRuleConstant.REWARDRULERatingType) {
      let ruleid: number | undefined;
      let ruleDetails: any;
      let rulestatus: string;
      const runAsync = async () => {
        if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
          ruleid = this.rewardRuleData.ruleId;
          rulestatus = RewardRuleConstant.DRAFT;
        }
        else {
          ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
          ruleid = ruleDetails.ruleId;
          rulestatus = ruleDetails.ruleStatus;
        }

        if (ruleid != undefined && ruleid != null && ruleid > 0) {
          let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
          const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
          const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
            error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
              this.authService.signout() : null;
          });
          if (getallResponse.result.single != undefined) {
            this.editResponseData = {} as RewardRule
            this.editResponseData = getallResponse.result.single;
            this.editResponseData.ruleStatus = rulestatus;
            if (this.editResponseData.reward != null && this.editResponseData.reward.rewardType === RewardRuleConstant.BUCKETEARNING) {
              this.editResponseData.reward.rewardType = EnumRewardType.BucketEarning;
            }
          }
        }
      };
      runAsync().then(() => {
        if (this.rewardRuleService.isEditOrCopyModeEnable() && selectedValue.data != ''
          && this.editResponseData.criteria != undefined && this.editResponseData.criteria != null) {
          if (this.rewardruleHelper.completedSteps.length > 3 && this.editResponseData.reward != null && this.editResponseData.reward?.rewardType == EnumRewardType.BucketEarning) {
            const editRatingTypeId: any = this.editResponseData.criteria.ruleCriterias
              .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
              ?.split('=')[1]
              ?.trim();
            if (editRatingTypeId != Number(selectedValue.data.value) && this.rewardruleHelper.completedSteps.length >= 4) {
              (document.querySelector('#criteria-back-RatingType-modal button') as HTMLElement).click();
            }
          }
        }
        else {
          if (this.rewardruleHelper.completedSteps.length > 3 && this.rewardRuleData.reward != null && this.rewardRuleData.reward?.rewardType == EnumRewardType.BucketEarning) {
            const editRatingTypeId: any = this.rewardRuleData.criteria.ruleCriterias
              .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
              ?.split('=')[1]
              ?.trim();
            if (editRatingTypeId != Number(selectedValue.data.value) && this.rewardruleHelper.completedSteps.length >= 4) {
              (document.querySelector('#criteria-back-RatingType-modal button') as HTMLElement).click();
            }
          }
        }
      });
    }

    if (this.operatorValues.find(x => x.UniqueID == selectedValue?.data?.value)?.UniqueID) {
      const selectedOperator = selectedValue?.data?.value;
      this.operatorSelectionMap.set(displayName, selectedOperator);

      const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
      if (!group) return;

      let visibleDateControls = 0;
      const dependentControlTypes = ['DateTime', 'TextBox'];

      const visibleControlsByType: { [type: string]: any[] } = {};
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
              } else if (controlItem.controlType === 'TextBox' && controlItem.dataType == 'Decimal') {
                var validators: ValidatorFn[] = [];
                if (selectedOperator == "=" || selectedOperator == "<" || selectedOperator == "in between") {
                  validators = [Validators.required, Validators.min(0.0001)];
                } else if (selectedOperator == ">") {
                  validators = [Validators.required];
                }
                control.setValidators(validators);
              } else if (controlItem.controlType === 'TextBox' && controlItem.dataType == 'Int') {
                var validators: ValidatorFn[] = [];
                if (selectedOperator == "=" || selectedOperator == "<" || selectedOperator == "in between") {
                  validators = [Validators.required, Validators.min(1)];
                } else if (selectedOperator == ">") {
                  validators = [Validators.required];
                }
                control.setValidators(validators);
              } else if (controlItem.controlType === 'TextBox' && controlItem.dataType == 'String') {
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
      if (selectedOperator === 'in between') {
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
      this.categoryForm.updateValueAndValidity();
    }
  }


  getCriteriaControls() {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/criteria`;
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

            this.singleDisplayCategories.forEach(displayName => {
              const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
              group?.controls.forEach((controlItem: any) => {
                const control = this.categoryForm.get(controlItem.controlName);
                if (control) {
                  control.setValidators(Validators.required);
                  control.updateValueAndValidity();
                }
              });
            });
          } else {
            var uniqueDisplayNames: { label: string, isChecked: boolean }[] = [];
            const displayNames = Array.from(new Set(details.map(d => d.displayName)));
            displayNames.sort((a, b) => a.localeCompare(b));
            displayNames?.forEach(item => {
              uniqueDisplayNames.push({ label: item, isChecked: false });
            })
            this.categoriesWithUniqueDisplayNames.push({
              category: { id: 1, title: category.category },
               config:this.setConfigDynamic(),
              uniqueDisplayNames
            });
          }
        });
        this.filteredCategories = this.categoriesWithUniqueDisplayNames;    
        if (this.rewardRuleService.isEditOrCopyModeEnable())
          this.editModeProcessInCriteriaForm();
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
          control?.setValidators([Validators.required, this.dateRangeValidator(RewardRuleConstant.MINDATE, RewardRuleConstant.MAXDATE)]);
          dateTimeCount++;
        }
        else if (controlItem.controlType === 'TextBox') {
          const validators = [Validators.required];
          control?.setValidators(validators);
          textBoxCount++;
        }
        else {
          control?.setValidators(Validators.required);
        }

        control?.updateValueAndValidity();
      });
      this.categoryForm.markAsPristine();
      this.categoryForm.markAsUntouched();

      this.categoryForm.updateValueAndValidity();
    } else {
      this.selectedDisplayNames.delete(displayName);
      const index = this.checkedDisplayNamesInOrder.indexOf(displayName);
      if (index > -1) {
        this.checkedDisplayNamesInOrder.splice(index, 1);
      }
      this.operatorSelectionMap.delete(displayName);
      const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
      group?.controls.forEach((controlItem: any) => {
        const control = this.categoryForm.get(controlItem.controlName);
        control?.reset();
        control?.clearValidators();
        control?.setErrors(null);
        control?.markAsDirty();
        control?.markAsTouched();
        control?.updateValueAndValidity();
      });

      this.categoryForm.updateValueAndValidity();
    }
  }


  removeDisplayName(label: string): void {
    this.selectedDisplayNames.delete(label);
    const index = this.checkedDisplayNamesInOrder.indexOf(label);
    if (index > -1) {
      this.checkedDisplayNamesInOrder.splice(index, 1);
    }
    this.operatorSelectionMap.delete(label);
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
      control?.markAsDirty();
      control?.markAsTouched();
      control?.updateValueAndValidity();
    });

    this.categoryForm.updateValueAndValidity();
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
          config:this.setConfigDynamic(),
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
      const control = this.categoryForm.get(controlItem.controlName);
      return control?.hasError('required') && (control.touched || control.dirty);
    });
  }

  shouldShowControl(displayName: string, controlName: string, controlType: string): boolean {
    const operator = this.operatorSelectionMap.get(displayName);

    const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
    if (!group) return false;

    const dependentControls = group.controls.filter((c: any) =>
      ['TextBox', 'DateTime', 'Dropdown'].includes(c.controlType)
    );
    const hasOperatorDropdown = group.controls.some((c: any) =>
      c.controlType === 'DropDown' && this.isOperator(c.config?.list || [])
    );
    const isOperatorControlled = hasOperatorDropdown && dependentControls.some((c: any) => c.controlName === controlName);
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
        return true;
      case '=':
      case '>':
      case '<':
        return currentSortOrder === sorted[0].sortOrder;
      default:
        return true;
    }
  }

  handleInputChange(controlName: string, event: any, dataType: string): void {
    if (dataType === 'Decimal') {
      this.enforceDecimalRule(controlName, event);
    } else if (dataType === 'Int') {
      this.enforcePositiveIntegerRule(controlName, event);
    } else {
      this.enforceTextLimitRule(controlName, event)
    }
  }

  enforcePositiveIntegerRule(controlName: any, event: any): void {
    let value = event.target.value;
    value = value.replace(/[^0-9]/g, '');
    if (value.length > 1) {
      value = value.replace(/^0+/, '');
    }
    value = value.substring(0, 9);
    event.target.value = value;
    if (controlName && this.categoryForm.controls[controlName]) {
      const numericValue = value === '' ? null : Number(value);
      this.categoryForm.controls[controlName].setValue(numericValue, { emitEvent: false });
    }
  }


  enforceDecimalRule(controlName: any, event: any): void {
    let value = event.target.value;
    value = value.replace(/[^0-9.]/g, '');
    const dotCount = (value.match(/\./g) || []).length;
    if (dotCount > 1) {
      const firstDot = value.indexOf('.');
      value =
        value.substring(0, firstDot + 1) +
        value.substring(firstDot + 1).replace(/\./g, '');
    }
    let parts = value.split('.');
    let intPart = parts[0] || '';
    let decPart = parts[1] || '';
    intPart = intPart.substring(0, 9);
    if (parts.length > 1) {
      decPart = decPart.substring(0, 4);
      value = intPart + '.' + decPart;
    } else {
      value = intPart;
    }
    event.target.value = value;

    if (controlName && this.categoryForm.controls[controlName]) {
      this.categoryForm.controls[controlName].setValue(value, {
        emitEvent: false,
      });
    }
  }

  enforceTextLimitRule(controlName: any, event: any): void {
    let value = event.target.value;
    value = value.trimStart();
    if (value.length > 150) {
      value = value.substring(0, 150);
    }
    value = value.trimEnd();
    event.target.value = value;
    if (controlName && this.categoryForm.controls[controlName]) {
      this.categoryForm.controls[controlName].setValue(value, { emitEvent: false });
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

  buildEligibilityPayload(): string[] {
    const criteriaList: string[] = [];

    this.groupedCategoryDetails.forEach(group => {
      const displayName = group.displayName;

      if (!this.selectedDisplayNames.has(displayName) && !this.singleDisplayCategories.includes(displayName)) return;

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
          if (c.config?.list?.some((item: any) => item.Value?.toLowerCase() === operator.toLowerCase())) {
            operatorDropdownControlNames.add(c.controlName);
          }
        });
      }
      if (dropdownControls.length == 1 && operator) {
        dropdownControls.forEach((c: any) => {
          if (c.config?.list?.some((item: DataValue) => item.UniqueID?.toLowerCase() === operator.toLowerCase())) {
            operatorDropdownControlNames.add(c.controlName);
          }
        });
      }

      group.controls.forEach((controlItem: any) => {
        const control = this.categoryForm.get(controlItem.controlName);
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

      if (operator?.toLowerCase() === 'in between') {
        if (textBoxValues.length === 2) {
          const cond1 = `${fieldName} >= ${textBoxValues[0]}`;
          const cond2 = `${fieldName} <= ${textBoxValues[1]}`;
          const combinedCond = `${cond1} AND ${cond2}`;
          if (!addedConditions.has(combinedCond)) {
            conditions.push(combinedCond);
            addedConditions.add(combinedCond);
          }
        } else if (dateValues.length === 2) {
          const cond1 = `${fieldName} >= ${this.datePipe.transform(dateValues[0], RewardRuleConstant.DATEFORMAT)}`;
          const cond2 = `${fieldName} <= ${this.datePipe.transform(dateValues[1], RewardRuleConstant.DATEFORMAT)}`;
          const combinedCond = `${cond1} AND ${cond2}`;
          if (!addedConditions.has(combinedCond)) {
            conditions.push(combinedCond);
            addedConditions.add(combinedCond);
          }
        }

        if (dropDownValue.length > 0) {
          const conditionParts = dropDownValue.map(v => `${fieldName} = ${v}`);
          const eqCond = conditionParts.length > 1
            ? `${conditionParts.join(' OR ')}`
            : conditionParts[0];
          if (!addedConditions.has(eqCond)) {
            conditions.push(eqCond);
            addedConditions.add(eqCond);
          }
        }
      } else if (operator && operator?.toLowerCase() != 'in between') {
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
        if (dropDownValue.length > 0) {
          const conditionParts = dropDownValue.map(v => `${fieldName} = ${v}`);
          const eqCond = conditionParts.length > 1
            ? `${conditionParts.join(' OR ')}`
            : conditionParts[0];
          if (!addedConditions.has(eqCond)) {
            conditions.push(eqCond);
            addedConditions.add(eqCond);
          }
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

      if (!operator && dropDownValue.length == 0) {
        if (textBoxValues.length === 1) {
          const cond = `${fieldName} = ${textBoxValues[0]}`;
          if (!addedConditions.has(cond)) {
            conditions.push(cond);
            addedConditions.add(cond);
          }
        }
        if (dateValues.length === 1) {
          const cond = `${fieldName} = ${this.datePipe.transform(dateValues[0], RewardRuleConstant.DATEFORMAT)}`;
          if (!addedConditions.has(cond)) {
            conditions.push(cond);
            addedConditions.add(cond);
          }
        }
      }
      if (conditions.length > 0) {
        criteriaList.push(conditions.join(' AND '));
      }
    });
    return criteriaList;
  }

  SavePlayerCriteria(data: string[], isFromCancelButton: boolean = false, isFromBackButton: boolean = false) {
    var rewardRuleObj: RewardRule = {} as RewardRule;   
    var crietriaObj: Criteria = {} as Criteria;
    crietriaObj.meetsAllConditions = this.categoryForm.get("selectedRadioOption")?.value == 'AND' ? true : false;
    crietriaObj.ruleCriterias = data;

    if(!this.rewardRuleService.isEditOrCopyModeEnable() && (this.rewardRuleData.criteria == undefined || this.rewardRuleData.criteria == null)) {
      rewardRuleObj = this.rewardRuleData;
      if ((rewardRuleObj.reward == undefined || rewardRuleObj.reward == null)) {
        rewardRuleObj.reward = {} as Reward;
      }
      rewardRuleObj.criteria = crietriaObj;

      rewardRuleObj.extensions = [
        { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
        { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
        { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: RewardRuleConstant.DRAFT }
      ]
      this.saveCriteriaFinal(rewardRuleObj, isFromCancelButton, isFromBackButton);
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
          ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
          ruleid = ruleDetails.ruleId;
          rulestatus = ruleDetails.ruleStatus;
        }
        
        let marketingMetaDataUrl: string =`${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
        const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
        const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
          error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
            this.authService.signout() : null;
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
      runAsync().then(() => {
        this.rewardRuleData.activationSchedule = this.editResponseData.activationSchedule
        this.rewardRuleData.properties = this.editResponseData.properties[0].split(',').map(str => str.trim())
        this.rewardRuleData.ruleName = this.editResponseData.ruleName
        this.rewardRuleData.ruleId = this.editResponseData.ruleId
        this.rewardRuleData.rewardRuleRestrictions = this.editResponseData.rewardRuleRestrictions
        this.rewardRuleData.rewardRuleStartDateTime = this.editResponseData.rewardRuleStartDateTime
        this.rewardRuleData.rewardRuleEndDateTime = this.editResponseData.rewardRuleEndDateTime
        this.rewardRuleData.playerEligibility = this.editResponseData.playerEligibility
        rewardRuleObj = this.rewardRuleData;
        rewardRuleObj.criteria = crietriaObj;

        rewardRuleObj.reward = this.editResponseData.reward;
        if (this.rewardruleHelper.completedSteps.length < 4) {
          rewardRuleObj.reward = {} as Reward;
        }

        rewardRuleObj.extensions = [
          { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
          { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
          { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: this.editResponseData.ruleStatus }
        ]

        this.saveCriteriaFinal(rewardRuleObj, isFromCancelButton, isFromBackButton);
      });
    }
  }

  private saveCriteriaFinal(rewardRuleObj: RewardRule, isFromCancelButton: boolean, isFromBackButton: boolean) {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
    this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
      catchError((error) => {
        return throwError(() => error);
      })
    ).subscribe({
      next: (res: RewardRuleResponse) => {
        this.categoryForm.markAsPristine();
        this.categoryForm.markAsUntouched();
        this.categoryForm.updateValueAndValidity();
        if (isFromCancelButton)
          this.router.navigate(['/rewardrulelist']);
        else if (isFromBackButton) {
          let backRouteDetails: any = { backCall: isFromBackButton, rewardData: res?.result?.single[0]?.right, stepperClick: this.isStepperClick ? this.isStepperClick : undefined };
          this.backCriteria.emit(backRouteDetails);
        }
        else {
          let responseData: RewardRule = res?.result?.single[0]?.right;
          if (responseData.reward != null && responseData.reward != undefined && responseData.reward.bucketEarningReward != null
            && responseData.reward.bucketEarningReward != undefined) {
            responseData.reward.bucketEarningReward.accountName = rewardRuleObj.reward.bucketEarningReward.accountName;
          }
          this.saveCriteria.emit(responseData);
        }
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
        (document.querySelector('#error-criteria-snackbar-wrapper button') as HTMLElement).click();
      }
    });
  }

  submitCriteriaForm(isFromCancelButton: boolean = false, isFromBackButton: boolean = false) {
    if (this.categoryForm.valid) {
      var data: string[];
      data = this.buildEligibilityPayload();
      this.SavePlayerCriteria(data, isFromCancelButton, isFromBackButton);
    } else {
      this.selectedDisplayNames.forEach(displayName => {
        const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
        if (!group) return;

        group.controls.forEach((controlItem: any) => {
          const control = this.categoryForm.get(controlItem.controlName);
          const isVisible = this.shouldShowControl(displayName, controlItem.controlName, controlItem.controlType);

          if (control && isVisible) {
            control.markAsTouched();
            control.updateValueAndValidity();
          }
        });
      });

      this.singleDisplayCategories.forEach(displayName => {
        const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
        group?.controls.forEach((controlItem: any) => {
          const control = this.categoryForm.get(controlItem.controlName);
          if (control) {
            control.markAsTouched();
            control.updateValueAndValidity();
          }
        });
      });

      this.categoryForm.updateValueAndValidity();
    }
  }


  backFromCriteria() {
    this.isBackRoute=true;
    this.isStepperClick=undefined;
     const hasUnsavedChanges = this.hasVisibleDirtyOrInvalidControls();
    if (hasUnsavedChanges || this.categoryForm.touched) {      
      (document.querySelector('#criteria-back-button-modal button') as HTMLElement).click();
    } else {
      this.backCriteria.emit({backCall:this.isBackRoute});
      this.isBackRoute=false;
    }
  }
  public checkDirtyAndConfirmNavigation() {
    const hasUnsavedChanges = this.hasVisibleDirtyOrInvalidControls();
    if (hasUnsavedChanges || this.categoryForm.touched) {
      (document.querySelector('#criteria-back-button-modal button') as HTMLElement).click();
      this.isStepperClick=true;
      this.confirmNavigation.emit(false);
      return false;
    } else {
      this.confirmNavigation.emit(true);
      return true;
    }
  }

  private hasVisibleDirtyOrInvalidControls(): boolean {
    for (let displayName of this.selectedDisplayNames) {
      const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
      if (!group) {
        continue;
      }
      for (let controlItem of group.controls) {
        const control = this.categoryForm.get(controlItem.controlName);
        const isVisible = this.shouldShowControl(displayName, controlItem.controlName, controlItem.controlType);
        if (control && isVisible && (control.dirty || control.invalid)) {
          return true;
        }
      }
    }
    return false;
  }

  cancelFromCriteria() {
    (document.querySelector('#criteria-cancel-button-modal button') as HTMLElement).click();
  }

  cancelCriteriaConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.router.navigate(['/rewardrulelist']);
        break;
      case this.cancelButtonPopUpLabel == undefined ? 'Save as Draft' : this.cancelButtonPopUpLabel:
        this.submitCriteriaForm(true, false);
        break;
    }
  }

  backCriteriaConfirmation(value: any) {
    switch (value?.Action) {
      case 'Cancel':
        this.isBackRoute=false;
        this.isStepperClick=undefined;        
        this.savedAfterPopup.emit({ saved: false });
        break;
      case "Don't Save":
        if (this.rewardruleHelper.completedSteps.length < 4)
          this.resetRatingType();
        this.editModeProcessInCriteriaForm().then(x => {
          this.backCriteria.emit({backCall:this.isBackRoute,stepperClick:this.isStepperClick});
          this.isBackRoute = false;
          this.isStepperClick=undefined;
        })       
        break;
      case 'Save':
        if (this.categoryForm.invalid) {
          this.isStepperClick=undefined;
          this.categoryForm.markAllAsTouched();
          this.savedAfterPopup.emit({ saved: false, isvalid: 'invalid' });
        } else {
          this.submitCriteriaForm(false, true);
          this.savedAfterPopup.emit({ saved: true });
        }
        this.isBackRoute=false;
        break;
      case '':
        this.isBackRoute = false;
        this.isStepperClick = undefined;       
        this.savedAfterPopup.emit({ saved: false });
        break;
    }
  }

  onSingleDisplayClick(displayName: string): void {
    if (this.selectedDisplayNames.has(displayName)) {
      this.selectedDisplayNames.delete(displayName);
      const index = this.checkedDisplayNamesInOrder.indexOf(displayName);
      if (index > -1) {
        this.checkedDisplayNamesInOrder.splice(index, 1);
      }
      this.operatorSelectionMap.delete(displayName);
      const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
      group?.controls.forEach((controlItem: any) => {
        const control = this.categoryForm.get(controlItem.controlName);
        control?.reset();
        control?.clearValidators();
        control?.setErrors(null);
        control?.updateValueAndValidity();
      });

    } else {
      this.selectedDisplayNames.add(displayName);
      if (!this.checkedDisplayNamesInOrder.includes(displayName)) {
        this.checkedDisplayNamesInOrder.push(displayName);
      }

      const group = this.groupedCategoryDetails.find(g => g.displayName === displayName);
      group?.controls.forEach((controlItem: any) => {
        const control = this.categoryForm.get(controlItem.controlName);
        control?.setValidators(Validators.required);
        control?.updateValueAndValidity();
      });
    }
    this.categoryForm.updateValueAndValidity();
  }
  setConfigDynamic(): any {
    let panelConfig: IAccordionPanelConfig = {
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
    return panelConfig;
  }
  getCategoryTitlesByLabel(dataArray: typeof this.categoriesWithUniqueDisplayNames, labelToFind: string) {
    return dataArray
      .filter(item =>
        item.uniqueDisplayNames.some(display => display.label === labelToFind)
      )
      .map(item => item);
  }  
  cancelButtonPopUpLabel:string|undefined=undefined;
  async editModeProcessInCriteriaForm() {
    try {
      let ruleid:number;
      let ruleDetails:any;
      let rulestatus:string;

      if (this.rewardRuleData != undefined && this.rewardRuleData != null && !this.rewardRuleService.isEditOrCopyModeEnable()) {
        ruleid = this.rewardRuleData.ruleId;
        rulestatus = RewardRuleConstant.DRAFT;
      }
      else {
        ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
        ruleid = ruleDetails.ruleId;
        rulestatus = ruleDetails.ruleStatus;
      }

      let marketingMetaDataUrl: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
      const resultData = this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl);
      const getallResponse: any = await lastValueFrom(resultData).catch((error: HttpErrorResponse) => {
        error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
          this.authService.signout() : null;
      });
      if (getallResponse.result.single != undefined) {
        this.categoryForm.get('@RatingTypeID_2')?.reset();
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

        if (this.editResponseData.reward != null && this.editResponseData.reward.rewardType == null) {
          this.rewardruleHelper.completedSteps.splice(3, 2);
        }

        if (this.editResponseData.criteria != undefined && this.editResponseData.criteria != null) {
          let meetCondition: boolean = this.editResponseData.criteria.meetsAllConditions;
          this.categoryForm.get("selectedRadioOption")?.setValue(meetCondition ? 'AND' : 'OR');
          let outputCriteria = this.editResponseData.criteria;

          if (this.criteriaCancelPopupModelConfig.buttons != undefined) {
            this.criteriaCancelPopupModelConfig.buttons[1].label = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
            this.cancelButtonPopUpLabel = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus)
          }

          const allCategoryDetails = this.ControlsResult.flatMap(item => item.categoryDetails);
          const categoryControls: any[] = this.groupedCategoryDetails.map(x => x.controls)

          if (outputCriteria != null && outputCriteria != undefined && outputCriteria.ruleCriterias != undefined && outputCriteria.ruleCriterias != null) {
            outputCriteria.ruleCriterias.forEach(element => {
              let matches: any = element.match(/@\w+/g);
              let varaibleName = matches[0];
              const filtered = categoryControls.flat().filter(item => item.name === varaibleName);
              const filteredVariable = allCategoryDetails.flat().filter(item => item.name === varaibleName)
              filteredVariable.sort((a, b) => Number(a.controlSortOrder) - Number(b.controlSortOrder));
              if (filteredVariable != undefined) {
                for (let index = 0; index < filteredVariable.length; index++) {                 
                  const controlDetail = filteredVariable[index];
                  let ctrlName: string = `${controlDetail.name + '_' + controlDetail.controlSortOrder}`
                  const result = this.getCategoryTitlesByLabel(this.filteredCategories, controlDetail.displayName);
                  let configitem = result[0];
                  if (configitem != undefined) {
                    configitem.config.defaultExpand = true;
                    let ischk = configitem.uniqueDisplayNames.filter(x => x.label === controlDetail.displayName);
                    ischk[0].isChecked = true;
                  }
                  if (element.includes('@RatingTypeID')) {
                    this.categoryForm.get(ctrlName)?.setValue(element.split('=')[1].trim())
                  }
                  else if ((element.includes('>') || element.includes('<') || element.includes('=')) && !element.includes('OR') && !element.includes('AND') && parseInt(controlDetail.controlSortOrder) < RewardRuleConstant.MAXSORTORDER) {
                    let operatorValue: string = '';
                    operatorValue = element.includes('>') ? '>' : element.includes('<') ? '<' : element.includes('=') ? '=' : '';
                    this.toggleDisplayName(controlDetail.displayName, true);
                    let selectedValueDetail: any = { data: { value: operatorValue }, type: 'SELECT' }
                    this.onOperatorChange(controlDetail.displayName, selectedValueDetail);      
                    
                    if (controlDetail.controlType === 'DropDown' && controlDetail.datatype == null) {
                      let conditionExist: boolean | undefined = controlDetail.dataValue?.some(x => x.UniqueID === operatorValue);
                      if (conditionExist != undefined && conditionExist == true) {
                        this.categoryForm.get(ctrlName)?.setValue(operatorValue.trim())
                      }
                      else {
                        conditionExist = controlDetail.dataValue?.some(x => x.UniqueID === element.split('=')[1].trim());
                        if (conditionExist)
                          this.categoryForm.get(ctrlName)?.setValue([element.split('=')[1].trim()])
                      }
                    }
                    else if (controlDetail.controlType === 'TextBox') {
                      this.categoryForm.get(ctrlName)?.setValue(element.split(operatorValue)[1].trim())
                      break;
                    }
                    else if (controlDetail.controlType === 'DateTime') {
                      this.categoryForm.get(ctrlName)?.setValue(element.split(operatorValue)[1].trim())
                      // continue;
                    }
                  }
                  else if (element.includes('AND')) {
                    this.toggleDisplayName(controlDetail.displayName, true);
                    if (controlDetail.controlType === 'DropDown') {
                      let selectedValueDetail: any = { data: { value: 'in between' }, type: 'SELECT' }
                      this.onOperatorChange(controlDetail.displayName, selectedValueDetail);
                      this.categoryForm.get(ctrlName)?.setValue('in between')
                    }
                    else if (controlDetail.controlType === 'TextBox' || controlDetail.controlType === 'DateTime') {
                      let criteriaWithAnd: any[] = element.split('AND')

                      if (controlDetail.controlSortOrder == "3" && (this.categoryForm.get(ctrlName)?.value == undefined || this.categoryForm.get(ctrlName)?.value == null)) {
                        this.categoryForm.get(ctrlName)?.setValue(criteriaWithAnd[0].trim().split('>=')[1].trim())
                      }
                      if (controlDetail.controlSortOrder == "4" && (this.categoryForm.get(ctrlName)?.value == undefined || this.categoryForm.get(ctrlName)?.value == null)) {
                        this.categoryForm.get(ctrlName)?.setValue(criteriaWithAnd[1].trim().split('<=')[1].trim())
                      }

                    }
                  }
                  else if (element.includes('OR')) {
                    this.toggleDisplayName(controlDetail.displayName, true);
                    let criteriaWithOR: any[] = element.split('OR');
                    let dataDetails: any[] = [];
                    criteriaWithOR.forEach(x => {
                      let input = x.split('=')[1].replace(/["\\]/g, '').trim();
                      dataDetails.push(input)
                    })
                    this.categoryForm.get(ctrlName)?.setValue(dataDetails);
                  }
                }
              }
            });
          }
          setTimeout(() => {
            this.categoryForm.markAsPristine();
            this.categoryForm.markAsUntouched();
            this.categoryForm.updateValueAndValidity({ emitEvent: false });
          }, 0);
        }
      }
    } catch (error) {
      this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
      (document.querySelector('#error-criteria-snackbar-wrapper button') as HTMLElement).click();
    }
  }
  validateLabelsAgainstList(labels: string, fullList: { UniqueID: string, Value: any }[]): boolean {
    const labelSet = new Set(fullList.map(item => item.UniqueID));
    const hasAnyMatch = labelSet.has(labels);
    return hasAnyMatch;
  }
  criteriaRatingTypeChangeConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.rewardruleHelper.completedSteps.splice(3, 2);
        break;
      case 'No':
      case '':
        this.resetRatingType();
        break;
      default:

        break;
    }
  }

  private resetRatingType() {
    const editRatingTypeId: any = (this.rewardRuleService.isEditOrCopyModeEnable() ? this.editResponseData.criteria.ruleCriterias : this.rewardRuleData.criteria?.ruleCriterias)
      .find((cond: any) => cond.includes(RewardRuleConstant.RATINGTYPEIDCRITERIATEXT))
      ?.split('=')[1]
      ?.trim();

    if (editRatingTypeId != undefined && editRatingTypeId != null) {
      if (this.rewardruleHelper.completedSteps.length < 4) {
        if (this.isBackRoute || this.isStepperClick) {
          this.rewardruleHelper.completedSteps.push(3);
          this.rewardruleHelper.completedSteps.push(4);
        }
      }
      else {
        const allCategoryDetails = this.ControlsResult.flatMap(item => item.categoryDetails);
        let ctrlId = allCategoryDetails.filter(x => x.name == '@RatingTypeID')[0];
        if (ctrlId != undefined && ctrlId.datatype == null && ctrlId.controlType == 'DropDown') {
          let ctrlName: string = `${ctrlId.name + '_' + ctrlId.controlSortOrder}`;
          this.categoryForm.get(ctrlName)?.setValue(editRatingTypeId);
          if (this.rewardruleHelper.completedSteps.length < 4) {
            this.rewardruleHelper.completedSteps.push(3);
            this.rewardruleHelper.completedSteps.push(4);
          }
        }
      }
    }
  }

  changesRadioOption(value: any) {
    const control = this.categoryForm.get('selectedRadioOption');
    control?.setValue(value);
    control?.markAsTouched();
    control?.markAsDirty();
  }

  get selectedRadioControl(): FormControl {
    return this.categoryForm.get('selectedRadioOption') as FormControl;
  }

  refreshAccordion() {
    this.accordionVisible = false;

    setTimeout(() => {
      this.accordionVisible = true;
    });
  }

  handleCriteriaFooterClick(event: IFooterEvent) {
    switch (event?.button?.actionType) {
      case 'criteria-submit':
        this.submitCriteriaForm();
        break;
      case 'criteria-cancel':
        this.cancelFromCriteria();
        break;
      case 'criteria-back':
        this.backFromCriteria();
        break;
    }
  }
}
