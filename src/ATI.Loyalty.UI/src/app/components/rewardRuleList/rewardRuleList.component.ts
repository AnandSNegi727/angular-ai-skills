import { Component, OnInit, ViewEncapsulation } from '@angular/core';
import { FormControl } from '@angular/forms';
import { Router } from '@angular/router';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { ISearchBarConfig } from '@aristocrat/components/atoms/search-bar';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from 'src/app/helpers/RewardRuleHelper';
import { Configuiconstant } from 'src/app/shared/constants/Configuiconstant';
import { RewardRuleListRight, RewardRuleListSearchFilter } from '../../models/rewardrule';
import { RewardruleService } from '../../services/rewardrule.service';
import { environment } from '../../../environments/environment';
import { DatePipe } from '@angular/common';
import { ColumnDefinition } from '@aristocrat/components/molecules/table/src/table.entity';
import { IPaginationConfig, IPaginationEvent, PAGINATION_EVENTS } from '@aristocrat/components/molecules/pagination';
import { catchError, throwError } from 'rxjs';
const statusList = [
  { label: 'All', value: 'all' },
];

@Component({
  selector: 'app-rewardRuleList',
  templateUrl: './rewardRuleList.component.html',
  styleUrls: ['./rewardRuleList.component.css'],
  providers: [RewardRuleHelper, DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardRuleListComponent implements OnInit {
  
  sortStateData: any;  
  headerCheckboxChecked: boolean = false;
  highlight: boolean = true;
  defaultTopValue: number = 100;
  selectdata: any[] = [];  
  approvedStatusDetail: any = {
    actionName: 'Approved',
    actionDisabled: false
  }
  inactiveStatusDetail: any = {
    actionName: 'Inactive',
    actionDisabled: false
  }
  draftStatusDetail: any = {
    actionName: 'Draft',
    actionDisabled: false
  }
  activeStatusDetail: any = {
    actionName: 'Active',
    actionDisabled: false
  }
  awaitingapprovalStatusDetail: any = {
    actionName: 'Awaiting approval',
    actionDisabled: false
  }
  ruleStatusRecordWithPermission: Record<string, any[]> = {
    'Approved': [this.activeStatusDetail, this.inactiveStatusDetail],
    'Draft': [this.awaitingapprovalStatusDetail, this.inactiveStatusDetail],
    'Awaiting approval': [this.draftStatusDetail, this.approvedStatusDetail, this.inactiveStatusDetail],
    'Active': [this.inactiveStatusDetail],
    'Inactive': [this.draftStatusDetail],
  };
  showLoader: boolean = false;
  selectedStatus: string;
  rulename: string = "";
  ruleStatusColField: string = 'ruleStatus'
  ruleStartDateTimeColField: string = 'startDateTime'
  columnDefinition: ColumnDefinition[] = [
    {
      "field": "ruleName",
      "header": "Name",
      "type": "text",
      "width": "20%"
    },
    {
      "field": "ruleStatus",
      "header": "Status",
      type: "label",
      "width": "15%"
    },
    {
      "field": "startDateTime",
      "header": "Start Date/Time",
      "type": "text",
      "width": "15%"
    },
    {
      "field": "endDateTime",
      "header": "End Date/Time",
      "type": "text",
      "width": "15%"
    },
    {
      "field": "propertyNames",
      "header": "Property",
      "type": "text",
      "width": "15%"
    },
    {
      "field": "action",
      "header": "Action",
      "type": "action",
      "width": "10%"
    }
  ];
  tableData: RewardRuleListRight[] = [];
  tableDataorignal: RewardRuleListRight[] = [];
  searchBarConfig: ISearchBarConfig = {
    "id": "search-bar",
    "placeholder": "Search",
    "type": "text",
    "size": "medium",
    "color": "grey",
    "disabled": false,
    control: new FormControl()
  }
  configdropdown: IDropdownConfig = {
    suffixIcon: 'at-down',
    placeholder: 'Select',
    pagination: true,
    defaultValue: 'active',
    dropdownControl: new FormControl(''),
    showSearch: false,
    multiple: false,
    valueSelector: {
      viewValue: 'label',
      value: 'value',
    },
    list: [...statusList]
  };
  isVisible: boolean = false;
  isApprovePermission: boolean = false;
  buildRulePermission: boolean;
  defaultpagepagesize: number = 25
  config: IPaginationConfig = {
    previousButtonDisabled: false,
    nextButtonDisabled: false,
    totalResults: 100,
    pageSize: this.defaultpagepagesize,
    pageOffsets: [25, 50, 75, 100],
    pageNumber: 1,
    changePageImmediately: true,
    includeWrapper: true,
    errorTimeout: 3000,
    handleError: true,
    dropdownLabel: 'Items per page',
    previousButtonAriaLabel: 'Previous page',
    nextButtonAriaLabel: 'Next page',
    paginationAriaLabel: 'Pagination navigation',
    ofLabel: 'of',
    inputAriaLabel: 'Page number',
    pageLabel: '',
    idPrefix: 'storybook-',
  };
  snackbarConfig: any = {
    type: 'success',
    message: 'Success Message',
    buttonText: '',
    hideAfter: 1000
  }
  errorSnackbarConfig: any = {
    type: 'error',
    message: 'Error Message',
    buttonText: '',
    hideAfter: 1000
  }
  constructor(private datePipe: DatePipe, private rewardRuleService: RewardruleService, private router: Router,
    public rewardruleHelper: RewardRuleHelper, public authService: AuthService) {

  }
  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    this.isVisible = this.rewardruleHelper.isPermissionExist(Configuiconstant.VIEWREWARDRULES);
    this.isApprovePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.APPROVERULE);
    this.getRewardRules();
    this.getAllRuleStatus('all');//TODO
    this.approvedStatusDetail.actionDisabled = !this.isApprovePermission;
    this.inactiveStatusDetail.actionDisabled = !this.rewardruleHelper.isPermissionExist(Configuiconstant.INACTIVATERULES);
  }
  getAllRuleStatus(allStatus: string) {
    var filters: RewardRuleListSearchFilter = {
      ruleName: this.rulename,
      RewardRuleStatusNames: this.getStatusFilters(allStatus),
      startDate: '',
      endDate: ''
    };
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
    this.showLoader = true;
    this.rewardRuleService.GetRewardRules(urlname, filters, this.defaultTopValue, 0).subscribe(response => {
      this.showLoader = false;
      let resultData = response?.result?.single[0]?.right;
      let allDistinctStatus = resultData?.map(obj => obj.ruleStatus).filter((value, index, self) => self.indexOf(value) === index);
      if (allDistinctStatus != undefined && allDistinctStatus != null && allDistinctStatus.length > 0) {
        for (let index = 0; index < allDistinctStatus.length; index++) {
          this.configdropdown.list?.push({ label: allDistinctStatus[index], value: allDistinctStatus[index].toLowerCase() })
        }
      }
    });
  }
  onInputEvent(searcheventData: any) {
    if (searcheventData != "") {
      this.rulename = searcheventData;
      this.getRewardRules('all');
    }
  }
  handleEventofselectlist(dropdowneventdata: IDropdownEvent) {
    this.selectedStatus = dropdowneventdata?.data?.value;
    this.getRewardRules(this.selectedStatus);
  } 
  createRule() {
    this.router.navigate(['/rewardruleform']);
  }
  getStatusFilters(selectedStatus: string = "") {
    switch (selectedStatus) {
      case "all":
        return ['draft', 'active', 'inactive', 'approved', 'awaiting approval'];
      case "active":
        return ['active'];
      case "approved":
        return ['approved'];
      case "awaiting approval":
        return ['awaiting approval'];
      case "draft":
        return ['draft'];
      case "inactive":
        return ['inactive'];
      default:
        return ['active'];
    }
  }
  getRewardRules(selectedStatus: string = "") {
    var filters: RewardRuleListSearchFilter = {
      ruleName: this.rulename,
      RewardRuleStatusNames: this.getStatusFilters(selectedStatus),
      startDate: '',
      endDate: ''
    };
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
    this.showLoader = true;
    this.rewardRuleService.GetRewardRules(urlname, filters, 100, 0).subscribe(response => {
      this.showLoader = false;
      this.tableData = response?.result?.single[0]?.right;
      this.tableData.forEach(item => {
        item.startDateTime = this.datePipe.transform(item.startDateTime, 'MM/dd/YYYY hh:mm a') ?? "";
        item.endDateTime = this.datePipe.transform(item.endDateTime, 'MM/dd/YYYY hh:mm a') ?? "";
        item.propertyNames = this.setProperties(item.properties.join(", "));
        item.label = item.ruleStatus;
        if (item.ruleStatus === 'Inactive') {
          item.state = 'rejected'
        }
        else if (item.ruleStatus === 'Draft') {
          item.state = 'draft'
        }
        else if (item.ruleStatus === 'Active') {
          item.state = 'approved'
        }
        else if (item.ruleStatus === 'Awaiting approval') {
          item.state = 'pending'
        }
      })
      this.tableDataorignal = this.tableData;
      let d1 = this.take(this.tableDataorignal, this.defaultpagepagesize);
      this.tableData = d1;
    });
    this.showLoader = false;
  }
  setProperties(value: string) {
    let input = value;
    let limit = 1;

    let values = input.split(',');
    let visible = values.slice(0, limit);
    let hiddenCount = values.length - visible.length;

    let displayText = visible.join(', ');
    if (hiddenCount > 0) {
      displayText += ` (+${hiddenCount})`;
    }
    return displayText;
  }
  handlePaginationEvent(paginationeventdetails: IPaginationEvent) {
    if (paginationeventdetails.type === PAGINATION_EVENTS.DROPDOWN_CHANGE) {
      let d1 = this.take(this.tableDataorignal, paginationeventdetails.data.pageSize);
      this.tableData = d1;
    }
    else {
      if (paginationeventdetails.data.pageNumber == 1) {
        let d1 = this.take(this.tableDataorignal, 25);
        this.tableData = d1;
      }
      else if (paginationeventdetails.data.pageNumber == 2) {
        let d1 = this.skip(this.tableDataorignal, 25);
        this.tableData = this.take(d1, 25);
      }
      else if (paginationeventdetails.data.pageNumber == 3) {
        let d1 = this.skip(this.tableDataorignal, 50);
        this.tableData = this.take(d1, 50);
      }
      else if (paginationeventdetails.data.pageNumber == 4) {
        let d1 = this.skip(this.tableDataorignal, 75);
        this.tableData = this.take(d1, 75);
      }
    }


    if (paginationeventdetails.type === 'PREVIOUS' || paginationeventdetails.type === 'NEXT') {
      if (this.headerCheckboxChecked) {
        this.handleHeaderCheckboxEvent(this.headerCheckboxChecked);
      }
      else {
        this.tableData?.forEach((row: any) => {
          if (this.selectdata.length > 0) {
            const index = this.selectdata.indexOf(row)
            if (index > -1) {
              row.selected = true;
            }
          }
        });
      }
    }


    this.sortData(this.sortStateData.fieldName, this.sortStateData.sortStateValue)
  }
  sortData(field: string, state: string) {
    if (state === 'default') {
      return;
    }
    const ascending = state === 'ascending';

    if (field === 'startDateTime') {
      if (ascending) {
        this.tableData = [...this.tableData].sort((a: any, b: any) => new Date(a[field]).getTime() - new Date(b[field]).getTime());
      }
      else {
        this.tableData = [...this.tableData].sort((a: any, b: any) => new Date(b[field]).getTime() - new Date(a[field]).getTime());
      }
    }
    else {
      this.tableData = [...this.tableData].sort((a: any, b: any) => {
        if (a[field] == null) return 1;
        if (b[field] == null) return -1;
        if (typeof a[field] === 'string' && typeof b[field] === 'string') {
          return ascending ? a[field]?.localeCompare(b[field]) : b[field]?.localeCompare(a[field]);
        }
        return ascending ? (a[field] > b[field] ? 1 : -1) : a[field] < b[field] ? 1 : -1;
      });
    }

  }
  take<T>(array: T[], count: number | undefined): T[] {
    return array.slice(0, count);
  }
  skip<T>(array: T[], count: number): T[] {
    return array.slice(count);
  }
  updateRuleStatus(ruleDetail: any) {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
    this.showLoader = true;
    let RuleStatus: any[] = [{
      ruleid: ruleDetail.currentrowvalue.ruleId,
      RewardRuleStatus: ruleDetail.selectedvalue.innerText
    }]
    this.rewardRuleService.UpdateRewardRuleStatus(urlname, RuleStatus)
      .pipe(
        catchError((error) => {
          this.showLoader = false;
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: any) => {
          this.getRewardRules(this.configdropdown.dropdownControl?.value);
          (document.querySelector('#save-snackbar-wrapper button') as HTMLElement).click();
          this.showLoader = false
        },
        error: (err: any) => {
          if (err.status == 400) {
            if (err.error.errors?.length > 0) {
              this.errorSnackbarConfig.message = err.error.errors[0].detail;
            }
          }
          (document.querySelector('#error-snackbar-wrapper button') as HTMLElement).click();
          this.showLoader = false;
        }
      });
  }
  getSortStateWithField(details: any) {
    this.sortStateData = details;
  }
  handleHeaderCheckboxEvent(checked: any) {
    this.headerCheckboxChecked = checked;
    this.tableData?.forEach((row: any) => {
      (row.selected = checked)
      if (this.highlight) {
        if (row.selected) {
          const index = this.selectdata.indexOf(row)
          if (index == -1) {
            this.selectdata.push(row);
          }
        }
        else {
          const index = this.selectdata.indexOf(row)
          if (index > -1) { // only splice array when item is found
            this.selectdata.splice(index, 1); // 2nd parameter means remove one item only
          }
        }
      }
    });
  }
   unAuthorizedPopUpClose() {
    this.authService.signout()
  }
}
