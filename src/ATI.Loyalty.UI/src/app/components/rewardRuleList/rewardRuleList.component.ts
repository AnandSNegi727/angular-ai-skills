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
  { label: 'Active', value: 'active' },
  { label: 'Approved', value: 'approved' },
  { label: 'Awaiting approval', value: 'awaiting approval' },
  { label: 'In Draft', value: 'draft' },
  { label: 'Inactive ', value: 'inactive' },
];

@Component({
  selector: 'app-rewardRuleList',
  templateUrl: './rewardRuleList.component.html',
  styleUrls: ['./rewardRuleList.component.css'],
  providers: [RewardRuleHelper, DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardRuleListComponent implements OnInit {
  showLoader: boolean = false;
  selectedStatus: string;
  rulename: string = "";
  draftLabel: string = '<at-label state="draft" [solid]="false" label="Draft"></at-label>';
  activeLabel: string = '<at-label state="approved" [solid]="false" label="Active"></at-label>';
  approvedLabel: string = '<at-label state="approved" [solid]="false" label="Approved"></at-label>';
  awaitingApprovalLabel: string = '<at-label state="pending" [solid]="false" label="Awaiting Approval"></at-label>';
  inActiveLabel: string = '<at-label state="rejected" [solid]="false" label="In Active"></at-label>';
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
  tableDataorignal:RewardRuleListRight[] = [];
  searchBarConfig: ISearchBarConfig = {
    "id": "search-bar",
    "placeholder": "Search",
    "type": "text",
    "size": "medium",
    "color": "grey",
    "disabled": false,
    control:new FormControl()
  }
  configdropdown: IDropdownConfig = {
    suffixIcon: 'at-down',
    placeholder: 'Select',
    pagination:true,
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
  buildRulePermission: boolean;
  defaultpagepagesize:number=25

  config: IPaginationConfig= {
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
  snackbarConfig:any= {
    type: 'success',
    message: 'Success Message',
    buttonText: '',  
    hideafter:2000
  }
  errorSnackbarConfig:any= {
    type: 'error',
    message: 'Error Message',
    buttonText: '',
    hideafter:2000    
  }

  constructor(private datePipe: DatePipe, private rewardRuleService: RewardruleService, private router: Router, public rewardruleHelper: RewardRuleHelper, public authService: AuthService) {
  }
  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    this.isVisible = this.rewardruleHelper.isPermissionExist(Configuiconstant.VIEWREWARDRULES);
    this.getRewardRules();
  }

  onInputEvent(searcheventData: any) {
    if (searcheventData != "") {
      this.rulename = searcheventData;
      this.getRewardRules(this.selectedStatus);
    }
  }

  handleEventofselectlist(dropdowneventdata: IDropdownEvent) {
    this.selectedStatus = dropdowneventdata?.data?.value;
    this.getRewardRules(this.selectedStatus);
  }

  unauthorizedpopclose() {
    this.authService.signout()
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
      this.tableDataorignal=this.tableData;
      let d1=this.take(this.tableDataorignal,this.defaultpagepagesize);     
      this.tableData=d1;
      console.log(this.tableData)
    });
    this.showLoader = false;
  }

  setRuleStatus(ruleStatus:string) {
    switch (ruleStatus) {
      case 'Draft':
        return this.draftLabel;
      case 'Awaiting approval':
        return this.awaitingApprovalLabel;
      case 'Inactive':
        return this.inActiveLabel;
      case 'Approved':
        return this.approvedLabel;
      case 'Active':
        return this.activeLabel;
    }
    return "";
  }

  setProperties(value:string) {
    let input = value;
    let limit = 2;

    let values = input.split(',');
    let visible = values.slice(0, limit);
    let hiddenCount = values.length - visible.length;

    let displayText = visible.join(', ');
    if (hiddenCount > 0) {
      displayText += ` +(${hiddenCount})`;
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
  }
  take<T>(array: T[], count: number|undefined): T[] {
    return array.slice(0, count);
  }
  
  skip<T>(array: T[], count: number): T[] {
    return array.slice(count);
  }

  updateRuleStatus(d1: any) {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
    this.showLoader = true;
    let RuleStatus: any[] = [{
      ruleid: d1.currentrowvalue.ruleId,
      RewardRuleStatus: d1.selectedvalue.innerText
    }]
    let RuleStatus1: any[] = [{
      ruleid: 1,
      RewardRuleStatus: d1.selectedvalue.innerText
    }]
    this.rewardRuleService.UpdateRewardRuleStatus(urlname, RuleStatus1)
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
              console.log(err.error.errors[0].detail)
              this.errorSnackbarConfig.message = err.error.errors[0].detail;
            }
          }
          (document.querySelector('#error-snackbar-wrapper button') as HTMLElement).click();
          this.showLoader = false;
        }
      });
  }
}
