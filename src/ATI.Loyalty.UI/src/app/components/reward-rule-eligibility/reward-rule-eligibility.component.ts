import { Component, EventEmitter, Output, ViewEncapsulation } from '@angular/core';
import { FormControl } from '@angular/forms';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { CategoryDetail } from '../../models/rewardrule';
import { IDropdownConfig } from '@aristocrat/components/atoms/dropdown';
import { IInputFieldConfig } from '@aristocrat/components/atoms/input-field';
import { IDatePickerConfig } from '@aristocrat/components/atoms/date-picker';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';

@Component({
  selector: 'app-reward-rule-eligibility',
  templateUrl: './reward-rule-eligibility.component.html',
  styleUrls: ['./reward-rule-eligibility.component.css'],
  encapsulation: ViewEncapsulation.None
})
export class RewardRuleEligibilityComponent {
  @Output() backEligibility = new EventEmitter<void>();
  eligibilitySearchBarConfig: ISearchBarConfig = {
    "id": "search-bar",
    "placeholder": "Search",
    "type": "text",
    "size": "medium",
    control: new FormControl()
  }
  dropdownConfig: IDropdownConfig = {
    suffixIcon: "at-down",
    placeholder: "Select",
    dropdownControl: new FormControl(),
    multiple: true,
    showSearch: true,
    valueSelector: {
      viewValue: "label",
      value: "value"
    },
    list: []
  }
  inputConfig: IInputFieldConfig = {
    id: "inputField",
    size: "large",
    disabled: false,
    showError: false,
    control: new FormControl(),
  }
  dtConfig: IDatePickerConfig = {
    isDefaultValueBlank: true,
    id: "datepicker",
    placeholder: "Select",
    dateFormat: "MM/DD/YYYY",
    control: new FormControl()
  }

  configureselection: any[] = [];
  categoryName: string = "";
  customOptions = [{ label: "Meets All Conditions", value: "AND" }, { label: "Meets Any of the Following Conditions", value: "OR" }];
  checkboxItems: { label: string, isChecked: boolean }[] = [];
  CategoryDetail: CategoryDetail[];
  groupedFields: { [displayName: string]: CategoryDetail[] } = {};

  constructor(private rewardRuleService: RewardruleService) {
  }
  ngOnInit() {
    this.getPlayerProfileControl();
  }


  getPlayerProfileControl() {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/eligibility`;
    this.rewardRuleService.GetRewardRuleEligibility(urlname).subscribe(response => {
      this.CategoryDetail = response?.result?.single[0]?.categoryDetails;
      this.categoryName = response?.result?.single[0]?.category;
      this.CategoryDetail?.forEach(item => {
        item.isChecked = false;
        item.dropdownConfig = {
          suffixIcon: "at-down",
          placeholder: "Select",
          dropdownControl: new FormControl(),
          multiple: true,
          showSearch: true,
          valueSelector: {
            viewValue: "label",
            value: "value"
          },
          list: []
        };
        item.inputConfig = {
          id: "inputField",
          size: "large",
          disabled: false,
          showError: false,
          control: new FormControl(),
        }
        item.dtConfig = {
          isDefaultValueBlank: true,
          id: "datepicker",
          placeholder: "Select",
          dateFormat: "MM/DD/YYYY",
          control: new FormControl()
        }
      });

      this.CategoryDetail?.forEach(item => {
        if (this.checkboxItems.filter(x => x.label === item.displayName)?.length == 0)
          this.checkboxItems.push({ label: item.displayName, isChecked: false });
      })
      this.groupAndSortCategoryDetails(this.CategoryDetail);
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


  getSelectedItems(value: any) {
    this.configureselection = [];
    this.configureselection.push(value);
    console.log("configureselection", this.configureselection);
    const flatChecked = this.configureselection.flat();

    this.CategoryDetail.forEach(field => {
      const match = flatChecked.find(cf => cf.label === field.displayName);
      field.isChecked = match ? match.isChecked : false;
    });
  }

  getColumnClass(displayName: string,controlType:string): string {
    if (['Birthday', 'Last Play Date'].includes(displayName)) {
      return 'col-md-3 mt-1';
    }
    if (['Trip Count'].includes(displayName)) {
      if (controlType === 'TextBox') {
        return 'col-md-2 mt-1';
      }
      if (controlType === 'DropDown' || controlType === 'DateTime') {
        return 'col-md-3 mt-1';
      }
    }
    if (displayName === 'Age' || displayName === 'Club Enrollment Date') {
      return 'col-md-3 mt-1';
    }
    return 'col-md-6 mt-1';
  }

  backFromEligibility() {
    this.backEligibility.emit();
  }

  removeEligibilityControl(key: string) {
    this.CategoryDetail?.forEach(field => {
      if (field.displayName === key) {
        field.isChecked = false;
      }
    });
    const index = this.checkboxItems?.findIndex(item =>
      item.label === key && item.isChecked === true
    );
    this.checkboxItems[index].isChecked = false;
  }
}
