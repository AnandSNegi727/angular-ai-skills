import { Component, HostListener, OnInit, ViewEncapsulation } from '@angular/core';
import { FormControl } from '@angular/forms';
import { Router } from '@angular/router';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { ISearchBarConfig, ISearchBarEvent } from '@aristocrat/components/atoms/search-bar';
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
import { ErrorStatusCode } from 'src/app/shared/constants/errorStatusCode';
import { ExcelService } from 'src/app/services/excel.service';
import { Sheet } from 'src/app/abstraction/sheet';
import { Sheetfactory } from 'src/app/models/sheetfactory';
import { RewardRuleContant } from 'src/app/shared/constants/rewardRuleContant';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';

const statusList = [
  { label: 'All', value: 'all' },
  { label: 'Active', value: 'active' },  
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
finalDataToSave:any[];  
  allSelectedheaderChkBox: boolean;
  blankmessage: string = 'Loading..'  
  sortStateData: any;
  headerCheckboxChecked: boolean = false;
  paginationeventdetail: IPaginationEvent;
  highlight: boolean = true;
  defaultTopValue: number = 2000;
  selectdata: any[] = [];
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
    'Active': [this.inactiveStatusDetail],
    'Awaiting approval': [this.activeStatusDetail, this.inactiveStatusDetail],
    'Draft': [this.awaitingapprovalStatusDetail, this.inactiveStatusDetail],    
    'Inactive': [this.draftStatusDetail,this.awaitingapprovalStatusDetail],
  };
  showLoader: boolean = false;
  selectedStatus: string;
  ruleStatusColField: string = 'ruleStatus'
  ruleStartDateTimeColField: string = 'startDateTime'
  columnDefinition: ColumnDefinition[] = [
    { field: "ruleName", header: "Name", type: "text", width: "30%" },
    { field: "ruleStatus", header: "Status", type: "label", width: "10%" },
    { field: "startDateTime", header: "Start Date/Time", type: "text", width: "15%" },
    { field: "endDateTime", header: "End Date/Time", type: "text", width: "15%" },
    { field: "propertyNames", header: "Property", type: "text", width: "15%" },
    { field: "action", header: "Action", type: "action", width: "10%" }
  ];
  tableData: RewardRuleListRight[] = [];
  tableDataorignal: RewardRuleListRight[] = [];
  searchBarConfig: ISearchBarConfig = {
    id: "search-bar",
    placeholder: "Search",
    type: "text",
    size: "medium",
    color: "grey",
    disabled: false,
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
  isViewRewardRulePermission: boolean = false;
  isApproveRulePermission: boolean = false;
  isBuildRulePermission: boolean;
  defaultPageSize: number = 25
  paginationConfig: IPaginationConfig = {
    previousButtonDisabled: false,
    nextButtonDisabled: false,
    totalResults: this.defaultTopValue,
    pageSize: this.defaultPageSize,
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
  isloadingData: boolean = false;
  actionWithPerm: any[] = [    
    { action: 'Active', disabledAction: false },
    { action: 'Inactive', disabledAction: false },
    { action: 'Awaiting approval', disabledAction: false },
    { action: 'Draft', disabledAction: false }    
  ]
totalRuleCount: any;
eligibleRuleCount: any;
notEligibleRuleCount: any;
isBulkActionDisable: boolean=true;


  constructor(private datePipe: DatePipe, private rewardRuleService: RewardruleService, private router: Router,
    public rewardruleHelper: RewardRuleHelper, public authService: AuthService,public excelService: ExcelService) {
  }
  ngOnInit() {
    this.isBuildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    this.isViewRewardRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.VIEWREWARDRULES);
    this.isApproveRulePermission =this.rewardruleHelper.isPermissionExist(Configuiconstant.APPROVERULE);
    this.activeStatusDetail.actionDisabled = !this.isApproveRulePermission;
    this.inactiveStatusDetail.actionDisabled = !this.rewardruleHelper.isPermissionExist(Configuiconstant.INACTIVATERULES);
    this.getRewardRules();
  }
  windowWidth: number;
  @HostListener('window:resize', ['$event'])
  onResize(event: any) {
    this.windowWidth = event.target.innerWidth;
    this.getRewardRules(this.configdropdown.dropdownControl?.value);
  }
  onInputEvent(searcheventData: any) {
    if (searcheventData != '' && searcheventData != undefined && searcheventData != null) {
      this.configdropdown.dropdownControl?.setValue('all');
      this.getRewardRules('all');
    }
  }
  handleEventofselectlist(dropdowneventdata: IDropdownEvent) {
    this.selectedStatus = dropdowneventdata?.data?.value;
    this.getRewardRules(this.selectedStatus);
  }
  createRule() {
    this.router.navigate(['/rewardrule']);
  }
  getStatusFilters(selectedStatus: string = "") {
    switch (selectedStatus) {
      case "all":
        return ['draft', 'active', 'inactive', 'awaiting approval'];
      case "active":
        return ['active'];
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
    this.isBulkActionDisable = false;
    if (selectedStatus === 'all') {
      this.isBulkActionDisable = true;
    }
    this.selectdata=[];
    this.tableData = [];
    this.tableDataorignal = [];
    this.blankmessage = 'Loading..'
    var filters: RewardRuleListSearchFilter = {
      ruleName: this.searchBarConfig.control?.value,
      RewardRuleStatusNames: this.getStatusFilters(selectedStatus),
      startDate: '',
      endDate: '',
      isTopPaginationConfigRequired: false
    };
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
    this.showLoader = true;
    if (!this.isViewRewardRulePermission) {
      this.blankmessage = 'No Record Found'      
      this.isloadingData = false
    }
    else {
      this.selectDesectAllChkBox(false);
      this.rewardRuleService.GetRewardRules(urlname, filters, this.defaultTopValue, 0).subscribe({
        next: (response: any) => {
          this.tableData = response?.result?.single[0]?.right;

          if (this.tableData.length == 0) {
            this.blankmessage = 'No Record Found'
          }
          this.paginationConfig.totalResults = this.tableData.length;
          this.paginationConfig.pageNumber = 1;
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

          if (this.sortStateData != undefined)
            this.tableDataorignal = this.sortData(this.sortStateData.fieldName, this.sortStateData.sortStateValue, this.tableDataorignal)

          let finalData: any;
          if (this.paginationeventdetail != undefined) {
            finalData = this.take(this.tableDataorignal, this.paginationeventdetail.data.pageSize);
          }
          else {
            finalData = this.take(this.tableDataorignal, this.defaultPageSize);
          }
          this.tableData = finalData;
          this.isloadingData = false
          this.showLoader = false;
        },
        error: (err: any) => {
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
            this.authService.signout();
          }
          this.blankmessage = 'No Record Found'
          this.showLoader = false;
        }
      });
    }
  }
  setProperties(value: string) {    
    const screenWidth = window.innerWidth;
    const screenWidth1 = window.innerHeight;
    let l1: number;
    let s1: number;

    if (screenWidth >= 1900) {
      l1 = 30;
      s1 = 28;
    }
    else {
      l1 = 21;
      s1 = 15;
    }

    let input = value;

    let values = input.split(',');

    if (value.length >= l1) {
      value = value.substring(0, s1);
    }
    if (value.endsWith(',')) {
      value = value.slice(0, -1);
    }
    let hiddenCount: number = 0;
    let n1: number = 1;

    if (value.includes(',')) {
      n1 = 2
    }

    if (values.length > 1) {
      hiddenCount = values.length - n1;
    }

    if (hiddenCount == 0 && value.length < l1) {
      value = value;
    }
    else if (hiddenCount == 0) {
      value = value + '..';
    }
    else {
      value = value + '..' + `(+${hiddenCount})`;
    }

    return value;
  }
  handlePaginationEvent(paginationeventdetails: IPaginationEvent) {
    if (this.sortStateData != undefined)
      this.tableDataorignal = this.sortData(this.sortStateData.fieldName, this.sortStateData.sortStateValue, this.tableDataorignal)


    this.paginationeventdetail = paginationeventdetails;
    if (paginationeventdetails.type === PAGINATION_EVENTS.PREVIOUS || paginationeventdetails.type === PAGINATION_EVENTS.NEXT) {
      if (this.headerCheckboxChecked) {
        this.handleHeaderCheckboxEvent(this.headerCheckboxChecked);
      }
      else {
        this.tableDataorignal?.forEach((row: any) => {
          if (this.selectdata.length > 0) {
            const index = this.selectdata.indexOf(row)
            if (index > -1) {
              row.selected = true;
            }
          }
        });
      }
    }
    if (paginationeventdetails.type === PAGINATION_EVENTS.DROPDOWN_CHANGE) {
      let renderData = this.take(this.tableDataorignal, paginationeventdetails.data.pageSize);
      this.tableData = renderData;
    }
    else if (paginationeventdetails.data.pageNumber == 1) {
      let finalData = this.take(this.tableDataorignal, paginationeventdetails.data.pageSize);
      this.tableData = finalData;
    }
    else {
      let calculatedPageNumber = (paginationeventdetails.data.pageNumber - 1);
      if (paginationeventdetails.data.pageSize != undefined) {
        let finalresult = this.skip(this.tableDataorignal, calculatedPageNumber * paginationeventdetails.data.pageSize);
        this.tableData = this.take(finalresult, paginationeventdetails.data.pageSize);
      }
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
          if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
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
    this.sortStateData = '';
    this.sortStateData = details;

    if (this.sortStateData != undefined)
      this.tableDataorignal = this.sortData(this.sortStateData.fieldName, this.sortStateData.sortStateValue, this.tableDataorignal);

    this.handlePaginationAfterSorting(this.tableDataorignal);

  }
  handleHeaderCheckboxEvent(checked: any) {
    this.headerCheckboxChecked = checked;
    this.tableDataorignal?.forEach((row: any) => {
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
  handlePaginationAfterSorting(resultData: RewardRuleListRight[]) {
    if (this.paginationeventdetail != undefined) {
      if (this.paginationeventdetail.type === PAGINATION_EVENTS.PREVIOUS || this.paginationeventdetail.type === PAGINATION_EVENTS.NEXT) {
        if (this.headerCheckboxChecked) {
          this.handleHeaderCheckboxEvent(this.headerCheckboxChecked);
        }
        else {
          this.tableDataorignal?.forEach((row: any) => {
            if (this.selectdata.length > 0) {
              const index = this.selectdata.indexOf(row)
              if (index > -1) {
                row.selected = true;
              }
            }
          });
        }
      }
      if (this.paginationeventdetail.type === PAGINATION_EVENTS.DROPDOWN_CHANGE) {
        let d1 = this.take(resultData, this.paginationeventdetail.data.pageSize);
        this.tableData = d1;
      }
      else {
        if (this.paginationeventdetail.data.pageNumber == 1) {
          let finalData = this.take(resultData, this.paginationeventdetail.data.pageSize);
          this.tableData = finalData;
        }
        else {
          let calculatedPageNumber = (this.paginationeventdetail.data.pageNumber - 1);
          if (this.paginationeventdetail.data.pageSize != undefined) {
            let finalresult = this.skip(resultData, calculatedPageNumber * this.paginationeventdetail.data.pageSize);
            this.tableData = this.take(finalresult, this.paginationeventdetail.data.pageSize);
          }
        }
      }
    }
    else {
      let d1 = this.take(resultData, this.defaultPageSize);
      this.tableData = d1;
    }
  }
  sortData(field: string, state: string, resultData: RewardRuleListRight[]): RewardRuleListRight[] {
    if (state === 'default') {
      return resultData;
    }
    const ascending = state === 'ascending';

    if (field === 'startDateTime') {
      if (ascending) {
        resultData = [...resultData].sort((a: any, b: any) => new Date(a[field]).getTime() - new Date(b[field]).getTime());
      }
      else {
        resultData = [...resultData].sort((a: any, b: any) => new Date(b[field]).getTime() - new Date(a[field]).getTime());
      }
    }
    else {
      resultData = [...resultData].sort((a: any, b: any) => {
        if (a[field] == null) return 1;
        if (b[field] == null) return -1;
        if (typeof a[field] === 'string' && typeof b[field] === 'string') {
          return ascending ? a[field]?.localeCompare(b[field]) : b[field]?.localeCompare(a[field]);
        }
        return ascending ? (a[field] > b[field] ? 1 : -1) : a[field] < b[field] ? 1 : -1;
      });
    }
    return resultData;
  }
  selectDesectAllChkBox(checked: any) {
    this.allSelectedheaderChkBox = checked;
  }
  handleSearchEventEmit($event: ISearchBarEvent) {
    if ($event.data === '') {
      this.getRewardRules('all');
    }
  }
  handlebulkaction() {  
    //TODO      
  }
  toggleTdSelection($event: any) {    
    this.allSelectedheaderChkBox = $event;
  } 

  
  handleActionClickWork($event: any) {
    //TODO
  }
  ExportToExcel() {
    let sheetclass: Sheetfactory = new Sheetfactory();
    let sheetinstance: Sheet;
    sheetinstance = sheetclass.CresteSheetInstance(Configuiconstant.RewardRuleCollection);
    const propertyResult: any = sheetinstance.MapAPIResponse(this.tableData);
    const date = new Date();
    const formattedDateTime = date.toLocaleString('en-US', { year: 'numeric', month: 'long', day: 'numeric', hour: 'numeric', minute: 'numeric', second: 'numeric', hour12: true });
    let sheetName: string = 'RewardRule_' + formattedDateTime + '.xlsx';
    this.excelService.ExportExcelUsingLib([{ Data: propertyResult, SheetName: 'Reward Rule Collection' }], false, sheetName);
  }
  

  UpdateRulestatusInBulk($event: any) {    
    if ($event.Action === 'Yes') {
      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
      this.showLoader = true;
      let RuleStatus: any[] = [];

      if (this.finalDataToSave != undefined && this.finalDataToSave.length > 0) {
        for (let index = 0; index < this.finalDataToSave.length; index++) {
          const element = this.finalDataToSave[index];
          RuleStatus.push({
            ruleid: element.ruleId,
            RewardRuleStatus: element.ruleStatus
          });

        }
      }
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
            if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
              if (err.error.errors?.length > 0) {
                this.errorSnackbarConfig.message = err.error.errors[0].detail;
              }
            }
            (document.querySelector('#error-snackbar-wrapper button') as HTMLElement).click();
            this.showLoader = false;
          }
        });
    }
  }

}
