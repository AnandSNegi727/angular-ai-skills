import { Component, ElementRef, HostListener, OnInit, ViewChild, ViewEncapsulation } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { IDropdownConfig, IDropdownEvent } from '@aristocrat/components/atoms/dropdown';
import { ISearchBarConfig, ISearchBarEvent } from '@aristocrat/components/atoms/search-bar';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from 'src/app/helpers/RewardRuleHelper';
import { Configuiconstant } from 'src/app/shared/constants/Configuiconstant';
import { RewardRule, RewardRuleListRight, RewardRuleListSearchFilter, RewardRuleStatus, RewardType } from '../../models/rewardrule';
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
import { RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { FormControl } from '@angular/forms';
import { Group, GroupResponse } from '../../models/group';
import { InitializerService } from '../../services/initializer.service';
import { getUnauthorizedErrorMessage } from 'src/app/utils/unauthorized-error.util';

@Component({
  selector: 'app-rewardRuleList',
  templateUrl: './rewardRuleList.component.html',
  styleUrls: ['./rewardRuleList.component.css'],
  providers: [RewardRuleHelper, DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardRuleListComponent implements OnInit {
  groupData: Group;
  groupId: number = 0;
  selectedItem: any = null;
  isGroupAndReward: boolean = false;
  rewardRuleDetail: RewardRule;
  ruleStatusForSummaryGroupAndReward: string = "";
  errorMessageToast: string = '#error-snackbar-wrapper button';
  warningMessageToast: string = '#warning-snackbar-wrapper button';
  isPanelOpen = false;
  finalDataToSave: any[];
  allSelectedheaderChkBox: boolean;
  blankmessage: string = RewardRuleConstant.LOADINGMESSAGE
  sortStateData: any;
  headerCheckboxChecked: boolean = false;
  paginationeventdetail: IPaginationEvent;
  highlight: boolean = true;
  selectdata: any[] = [];
  inactiveStatusDetail: any = {
    actionName: RewardRuleConstant.MAKEINACTIVE,
    actionDisabled: false
  }
  draftStatusDetail: any = {
    actionName: 'Draft',
    actionDisabled: false
  }
  activeStatusDetail: any = {
    actionName: 'Make Active',
    actionDisabled: false
  }
  awaitingapprovalStatusDetail: any = {
    actionName: RewardRuleConstant.SENDFORAPPROVAL,
    actionDisabled: false
  }
  editAction: any = {
   actionName: RewardRuleConstant.EDITMODE,
   actionDisabled: false
 }
 copyAction: any = {
   actionName: RewardRuleConstant.COPY,
   actionDisabled: false
 }  
  ruleStatusRecordWithPermission: Record<string, any[]> = {
    'Active': [this.inactiveStatusDetail, this.getAction(RewardRuleConstant.EDITMODE, true), this.copyAction],
    'Awaiting approval': [this.activeStatusDetail, this.inactiveStatusDetail,this.editAction,this.copyAction],
    'Draft': [this.awaitingapprovalStatusDetail, this.inactiveStatusDetail,this.editAction,this.copyAction],
    'Inactive': [this.draftStatusDetail, this.awaitingapprovalStatusDetail,this.editAction,this.copyAction],
  };
  showLoader: boolean = false;
  selectedStatus: string;
  ruleStatusColField: string = RewardRuleConstant.RULESTATUSCOLFIELD;
  ruleStartDateTimeColField: string = RewardRuleConstant.RULESTARTDATETIMECOLFIELD;
  columnDefinition: ColumnDefinition[] = [
    { field: "ruleName", header: "Name", type: "link", width: "30%" },
    { field: "ruleStatus", header: "Status", type: "label", width: "10%" },
    { field: "startDateTime", header: "Start Date/Time", type: "text", width: "15%" },
    { field: "endDateTime", header: "End Date/Time", type: "text", width: "15%" },
    { field: "propertyNames", header: "Property", type: "text", width: "15%" },
    { field: "action", header: "Action", type: "action", width: "10%" }
  ];
  tableData: RewardRuleListRight[] = [];
  tableDataorignal: RewardRuleListRight[] = [];
  searchBarConfig: ISearchBarConfig;
  configdropdown: IDropdownConfig;
  isViewRewardRulePermission: boolean = false;
  isApproveRulePermission: boolean = false;
  isInactiveRulePermission: boolean = false;
  isBuildRulePermission: boolean;
  paginationConfig: IPaginationConfig;
  snackbarConfig: any;
  errorSnackbarConfig: any;
  warningSnackbarConfig: any;
  isloadingData: boolean = false;
  actionWithPerm: any[];
  isBulkActionDisable: boolean = false;
  isExportActionDisable: boolean = false;
  bulkActionTooltip: string = '';
  rewardRuleData: any = '';
  isBlueHighlightRequired: boolean=false;
  disableEditButtonByStatus: boolean=false;
  disableCopyEditButtonByGroup: boolean=false;
  copyPopupModelConfig: IPopUpDialogData;
  editPopupModelConfig: IPopUpDialogData;
  statusList: any[] = [];
  statusSelected: FormControl = new FormControl();
  groupAndRewardToolTipMessage: string = RewardRuleConstant.GROUPREWARDEARNINGGENERICERRORMESSAGE;
  showLandingPage: boolean = false;
  @ViewChild('popup') popupRef!: ElementRef;
  properties: any[] = [];

  constructor(private route: ActivatedRoute, private datePipe: DatePipe, private rewardRuleService: RewardruleService, private router: Router,
    public rewardruleHelper: RewardRuleHelper, public authService: AuthService, public excelService: ExcelService, private initializerService: InitializerService) {
    this.rewardRuleData = '';
    this.rewardRuleData = this.rewardRuleService.getTempData();
    this.copyPopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();
    this.copyPopupModelConfig.title='Are you sure you want to copy?'
    this.copyPopupModelConfig.body=''
    if (this.copyPopupModelConfig.buttons != undefined) {
      this.copyPopupModelConfig.buttons[0].label = 'No'
      this.copyPopupModelConfig.buttons[1].label = 'Yes'
    }
    this.editPopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();
    this.editPopupModelConfig.title = 'Do you want to continue editing?'
    this.editPopupModelConfig.body = 'This rule may be attached to some other promotion & editing this rule may cause unintended outcomes.'
    if (this.editPopupModelConfig.buttons != undefined) {
      this.editPopupModelConfig.buttons[0].label = 'No'
      this.editPopupModelConfig.buttons[1].label = 'Yes'
    }
  }
  ngOnInit() { 
    if (this.authService.user?.expired) {
      this.unAuthorizedPopUpClose();
    }
    else {
      this.properties = this.initializerService.masterPropertyData;
      this.rewardRuleService.removeKeyFromSessionStorage(RewardRuleConstant.EDITMODE);
      this.rewardRuleService.removeKeyFromSessionStorage(RewardRuleConstant.COPY);
      this.isViewRewardRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.VIEWREWARDRULES);
      if (this.isViewRewardRulePermission) {
        this.isBuildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
        this.isApproveRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.APPROVERULE);
        this.isInactiveRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.INACTIVATERULES);
        this.activeStatusDetail.actionDisabled = !this.isApproveRulePermission;
        this.inactiveStatusDetail.actionDisabled = !this.isInactiveRulePermission;
        this.searchBarConfig = this.rewardruleHelper.getDefaultSearbarConfig();
        this.configdropdown = this.rewardruleHelper.getDefaultDropDownConfig();
        this.paginationConfig = this.rewardruleHelper.getDefaultPaginationConfig();
        this.snackbarConfig = this.rewardruleHelper.getDefaultSuccessSnabarConfig(RewardRuleConstant.REWARDRULESTATUSUPDATED, 4000);
        this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE, 0);
        this.warningSnackbarConfig = this.rewardruleHelper.getDefaultWarningSnabarConfig(RewardRuleConstant.GROUPREWARDEARNINGSTATUSERRORMESSAGE, 4000);
        this.editAction.actionDisabled=!this.isBuildRulePermission;
        this.copyAction.actionDisabled = !this.isBuildRulePermission;

        const params = this.route.snapshot.queryParams;
        const isGroupAndRewardFlow =
          params[RewardRuleConstant.GROUPANDREWARDS] === RewardRuleConstant.MULTIPLIERRULES;

        if (isGroupAndRewardFlow) {
          const incomingContext = {
            groupId: params[RewardRuleConstant.GROUPID] ?? null,
            ruleId: params[RewardRuleConstant.RULEID] ?? null,
            ruleStatus: params[RewardRuleConstant.RULESTATUS] ?? null,
            openSummaary: params[RewardRuleConstant.OPENSUMMARY] ?? null
          };

          const hasRealData =
            !!incomingContext.groupId ||
            !!incomingContext.ruleId ||
            !!incomingContext.ruleStatus ||
            !!incomingContext.openSummaary;

          if (hasRealData) {
            sessionStorage.setItem(RewardRuleConstant.REDIRECTCONTEXT, btoa(JSON.stringify(incomingContext)));


            // URL CLEAN
            this.router.navigate([], {
              queryParams: {
                [RewardRuleConstant.GROUPANDREWARDS]:
                  RewardRuleConstant.MULTIPLIERRULES
              },
              replaceUrl: true
            });
          }

          const contextRaw = sessionStorage.getItem(RewardRuleConstant.REDIRECTCONTEXT);

          const context = contextRaw ? JSON.parse(atob(contextRaw)) : null;

          if (context?.groupId && !context?.ruleId) {
            this.groupId = Number(context.groupId);
            this.showLandingPage = true;
          }

          if (context?.groupId && context?.ruleId && context?.openSummaary && context?.ruleStatus) {
            this.groupId = Number(context.groupId);
            this.showLandingPage = true;
            this.ruleStatusForSummaryGroupAndReward = context?.ruleStatus;
            this.getRewardRuleData(Number(context.ruleId));
          }

          this.statusList = this.rewardruleHelper.getDefaultStatusList().filter(item => item.value !== RewardRuleConstant.ACTIVESTATUS.toLowerCase() && item.value !== RewardRuleConstant.AWAITINGAPPROVAL.toLowerCase());
          this.statusSelected.setValue('all');

          if (this.isBuildRulePermission && context?.groupId && context?.ruleId && context?.ruleStatus && !context?.openSummaary) {
            this.showLandingPage = true;
            this.redirectToRewardRuleForm(context.ruleId, context.ruleStatus, RewardRuleConstant.EDITMODE);
          }
          this.getGroupDataById();
        }
        else {
          this.showLandingPage = false;
          this.statusList = this.rewardruleHelper.getDefaultStatusList();
          this.statusSelected.setValue('active');
          this.getRewardRules();
        }

        this.searchBarConfig.control?.valueChanges.subscribe(value => {
          if (value && value.length > 150) {
            this.searchBarConfig.control?.setValue(value.substring(0, 150), {
              emitEvent: false
            });
          }
        });
      }
    }
  }

  windowWidth: number;
  @HostListener('window:resize', ['$event'])
  onResize(event: any) {
    this.windowWidth = event.target.innerWidth;
    if (this.configdropdown != undefined)
      this.getRewardRules(this.statusSelected?.value);
  }


  onInputEvent(searcheventData: any) {
    if (searcheventData != '' && searcheventData != undefined && searcheventData != null) {
      this.getRewardRules(this.selectedStatus);
    }
  }
  handleEventofselectlist(dropdowneventdata: IDropdownEvent) {
    if (dropdowneventdata.type === 'SELECT') {
      this.selectedStatus = dropdowneventdata?.data?.value;
      this.getRewardRules(this.selectedStatus);
    }
  }
  createRule() {
    if (this.authService.user?.expired) {
      this.unAuthorizedPopUpClose();
    }
    else {
      this.router.navigate([`/${RewardRuleConstant.REWARDRULE.toLowerCase()}`]);
    }
  }
  getRewardRules(selectedStatus: string = "") {
    this.isBlueHighlightRequired=false;
    if (this.authService.user?.expired) {
      this.unAuthorizedPopUpClose();      
    }
    else {
      this.isBulkActionDisable = false;
      this.bulkActionTooltip = ''
      if (this.isApproveRulePermission || this.isInactiveRulePermission) {
        this.isBulkActionDisable = false;
      }
      else {
        this.isBulkActionDisable = true;
        this.bulkActionTooltip = RewardRuleConstant.BULKACTIONTOOLTIPPERMISSION;
      }

      //Checking show only filter if All or not
      if ((this.statusSelected?.value === RewardRuleConstant.AllSTATUS.toLowerCase()) && (this.searchBarConfig.control?.value == null || this.searchBarConfig.control?.value == '')) {
        this.isBulkActionDisable = true;
        this.bulkActionTooltip = RewardRuleConstant.BULKACTIONTOOLTIPSHOWALLFILTER;
      }
      this.actionWithPerm = this.rewardruleHelper.
        getBulkActionActionsByRuleStatus(selectedStatus === '' ? RewardRuleConstant.ACTIVESTATUS.toLowerCase() : selectedStatus,
          !this.isApproveRulePermission, !this.isInactiveRulePermission);
      this.selectdata = [];
      this.tableData = [];
      this.tableDataorignal = [];
      this.blankmessage = RewardRuleConstant.LOADINGMESSAGE      

      if (!this.isViewRewardRulePermission) {
        this.blankmessage = RewardRuleConstant.NODATAFOUNDMESSAGE
        this.isloadingData = false;
      }
      else {        
        var filters: RewardRuleListSearchFilter = {
          ruleName: this.rewardRuleData != undefined && this.rewardRuleData != null && this.rewardRuleData != '' ?
            this.rewardRuleData.ruleName : this.searchBarConfig.control?.value,
          RewardRuleStatusNames: this.showLandingPage ? this.rewardruleHelper.getFilterForGroupAndRewards(selectedStatus) : ((this.rewardRuleData != undefined && this.rewardRuleData != null && this.rewardRuleData != '') ?
            [this.rewardRuleData.status] : this.rewardruleHelper.getFilterBySelectedStatus(selectedStatus)),
          startDate: '',
          endDate: '',
          isTopPaginationConfigRequired: false,
          rewardType: this.showLandingPage ? RewardType.Multiplier : null,
        };
        let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}${RewardRuleConstant.REWARDRULE}`;
        this.showLoader = true;
        this.selectDesectAllChkBox(false);
        this.rewardRuleService.GetRewardRules(urlname, filters, RewardRuleConstant.DEFAULTTOPVALUE, 0).subscribe({
          next: (response: any) => {
            this.tableData = response?.result?.single[0]?.right;
            if (this.tableData.length == 0) {
              this.blankmessage = RewardRuleConstant.NODATAFOUNDMESSAGE
              this.showLoader = false;
              this.isExportActionDisable = true;
              this.isBulkActionDisable = true;
            }
            else {
              this.checkRewardRuleStatusSame(this.tableData);
              this.paginationConfig.totalResults = this.tableData.length;
              this.paginationConfig.pageNumber = 1;
              if (this.showLandingPage) {
                const groupPropertiesMapping = new Map<number, string>();
                const rulePropertiesMapping = new Map<string, string>();

                this.properties.forEach(x => {
                  groupPropertiesMapping.set(Number(x.id), x.corpProp);
                  rulePropertiesMapping.set(x.name?.trim(), x.corpProp);
                });

                const groupCorprop = (this.groupData.GroupProperties || [])
                  .map(id => groupPropertiesMapping.get(Number(id)))
                  .filter(Boolean);

                this.tableData = this.tableData.filter(rule => {

                  if (rule.ruleStatus !== RewardRuleConstant.DRAFT) {
                    return true;
                  }

                  const ruleCorpProps = (rule.properties || [])
                    .map(name => rulePropertiesMapping.get(name?.trim()))
                    .filter(Boolean);

                  // ✅ 1. Property match
                  const isPropertyMatch = ruleCorpProps.every(cp =>
                    groupCorprop.includes(cp)
                  );
                  // ✅ 2. Date match (inside parent range)
                  const isDateMatch =
                    rule.startDateTime.split('T')[0] >= this.groupData.StartDate?.split('T')[0] &&
                    rule.endDateTime.split('T')[0] <= this.groupData.EndDate?.split('T')[0];

                  return isPropertyMatch && isDateMatch;
                });
                if (this.tableData.length == 0) {
                  this.blankmessage = RewardRuleConstant.NODATAFOUNDMESSAGE
                  this.showLoader = false;
                  this.isExportActionDisable = true;
                  this.isBulkActionDisable = true;
                }
              }
              this.tableData.forEach(item => {
                item.startDateTime = this.datePipe.transform(item.startDateTime, RewardRuleConstant.DATETIMEFORMAT) ?? "";
                item.endDateTime = this.datePipe.transform(item.endDateTime, RewardRuleConstant.DATETIMEFORMAT) ?? "";
                item.propertyNames = this.setProperties(item.properties.join(", "));
                item.label = item.ruleStatus;
                item.state = this.rewardruleHelper.getRuleStateByStatus(item.ruleStatus);
              })
              this.tableDataorignal = this.tableData;
              if (this.sortStateData != undefined)
                this.tableDataorignal = this.sortData(this.sortStateData.fieldName, this.sortStateData.sortStateValue, this.tableDataorignal)

              let finalData: any;
              if (this.paginationeventdetail != undefined) {
                finalData = this.rewardruleHelper.take(this.tableDataorignal, this.paginationeventdetail.data.pageSize);
              }
              else {
                finalData = this.rewardruleHelper.take(this.tableDataorignal, RewardRuleConstant.DEFAULTPAGESIZEVALUE);
              }
              this.tableData = finalData;
              this.isloadingData = false
              this.showLoader = false;
              this.isExportActionDisable = false;             
              if (this.rewardRuleData != undefined && this.rewardRuleData != null && this.rewardRuleData != '') {
                this.statusSelected?.setValue(this.rewardRuleData.status)
                this.configdropdown.defaultValue = this.rewardRuleData.status;
                const resultData = this.tableData.find(user => user.ruleId === this.rewardRuleData.ruleId);
                if (resultData !== undefined && resultData != null) {
                  this.selectdata.push(resultData);
                  this.isBlueHighlightRequired=true;
                  this.rewardRuleData='';
                }                
              }
            }
          },
          error: (err: any) => {
            if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
              this.showUnauthorizedError(err);
            }
            this.blankmessage = RewardRuleConstant.NODATAFOUNDMESSAGE
            this.showLoader = false;
          }
        });
      }
    }
  }
  setProperties(value: string) {
    if (value !== null && value != undefined && value != '') {

      let input = value;
      const screenWidth = window.innerWidth;
      const screenHeight = window.innerHeight;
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

      let values = input.split(',');

      if (value.length >= l1) {
        value = value.substring(0, s1);
      }
      if (value.endsWith(',')) {
        value = value.slice(0, -1);
      }
      else if (value.endsWith(', ')) {
        value = value.slice(0, -2);
      }

      let hiddenCount: number = 0;
      let n1: number = 1;

      if (value.includes(',')) {
        n1 = 2
      }

      if (values.length > 1) {
        hiddenCount = values.length - n1;
      }

      if (hiddenCount == 0 && value.length < l1 && input.length == l1) {
        value = input;
      }
      else if (hiddenCount == 0 && value.length < l1 && input.length >= l1) {
        value = value + '..';
      }
      else if (hiddenCount == 0 && value.length < l1) {
        value = value;
      }
      else if (hiddenCount == 0) {
        value = value + '..';
      }
      else {
        value = value + '..' + `(+${hiddenCount})`;
      }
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
      let renderData = this.rewardruleHelper.take(this.tableDataorignal, paginationeventdetails.data.pageSize);
      this.tableData = renderData;
    }
    else if (paginationeventdetails.data.pageNumber == 1) {
      let finalData = this.rewardruleHelper.take(this.tableDataorignal, paginationeventdetails.data.pageSize);
      this.tableData = finalData;
    }
    else {
      let calculatedPageNumber = (paginationeventdetails.data.pageNumber - 1);
      if (paginationeventdetails.data.pageSize != undefined) {
        let finalresult = this.rewardruleHelper.skip(this.tableDataorignal, calculatedPageNumber * paginationeventdetails.data.pageSize);
        this.tableData = this.rewardruleHelper.take(finalresult, paginationeventdetails.data.pageSize);
      }
    }

  }
  updateRuleStatus(ruleDetail: any) {
    if (ruleDetail.selectedvalue != null) {
      try {
        if (this.authService.user?.expired) {
          this.unAuthorizedPopUpClose();
        }
        else {
          let actioName: string = ruleDetail.selectedvalue.innerText.replaceAll('\n', '');
          const allowedActions = [RewardRuleConstant.SENDFORAPPROVAL, RewardRuleConstant.MAKEACTIVE, RewardRuleConstant.MAKEINACTIVE];
          if (ruleDetail.currentrowvalue.isGroupAndRewardEarningRule && (actioName===RewardRuleConstant.EDITMODE || actioName === RewardRuleConstant.COPY)) {
            this.warningSnackbarConfig.message = RewardRuleConstant.GROUPREWARDEARNINGGENERICERRORMESSAGE;
            (document.querySelector(this.warningMessageToast) as HTMLElement).click();
          }
          else if (ruleDetail.currentrowvalue.isGroupAndRewardEarningRule && !allowedActions.includes(actioName)) {
            this.warningSnackbarConfig.message = RewardRuleConstant.GROUPREWARDEARNINGSTATUSERRORMESSAGE;
            (document.querySelector(this.warningMessageToast) as HTMLElement).click();
          }
          else {
            if (actioName === RewardRuleConstant.EDITMODE || actioName === RewardRuleConstant.COPY) {
              let value: any = ''
              if (actioName === RewardRuleConstant.COPY) {

                this.selectedItem = ruleDetail?.currentrowvalue;
                this.confirmForCopy();
              }
              else {
                this.selectedItem = ruleDetail?.currentrowvalue;
                if (this.showLandingPage)
                  this.confirmForEdit();
                else
                  this.redirectToRewardRuleForm(ruleDetail.currentrowvalue.ruleId, ruleDetail.currentrowvalue.ruleStatus, actioName);
              }
            }
            else {
              let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}${RewardRuleConstant.REWARDRULE}`;
              this.showLoader = true;
              let newStatus = this.getSelectedStatus(ruleDetail.selectedvalue.innerText.replaceAll('\n', ''));
              let RuleStatus: any[] = [{
                ruleid: ruleDetail.currentrowvalue.ruleId,
                RewardRuleStatus: newStatus
              }]
              var ruleStatusObj: RewardRuleStatus = {} as RewardRuleStatus;
              ruleStatusObj.ruleStatus = RuleStatus;
              ruleStatusObj.extensions = [
                { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
                { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
                { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: newStatus }
              ]
              this.rewardRuleService.UpdateRewardRuleStatus(urlname, ruleStatusObj)
                .pipe(
                  catchError((error) => {
                    this.showLoader = false;
                    return throwError(() => error);
                  })
                ).subscribe({
                  next: (res: any) => {
                    this.getRewardRules(this.statusSelected?.value);
                    (document.querySelector('#save-snackbar-wrapper button') as HTMLElement).click();
                    this.showLoader = false
                  },
                  error: (err: any) => {
                    if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
                      this.showUnauthorizedError(err);
                    }
                    else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
                      if (err.error.errors?.length > 0) {
                        this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
                        (document.querySelector('#error-snackbar-wrapper button') as HTMLElement).click();
                      }
                    }
                    this.showLoader = false;
                  }
                });
            }
          }
        }
      }
      catch (error: any) {
        if (this.authService.isAuthenticated()) {
          this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
          (document.querySelector('#error-snackbar-wrapper button') as HTMLElement).click();
        }
      }
    } else {
      this.openSummary(ruleDetail);
    }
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
    this.selectDesectAllChkBox(checked);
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
        let d1 = this.rewardruleHelper.take(resultData, this.paginationeventdetail.data.pageSize);
        this.tableData = d1;
      }
      else {
        if (this.paginationeventdetail.data.pageNumber == 1) {
          let finalData = this.rewardruleHelper.take(resultData, this.paginationeventdetail.data.pageSize);
          this.tableData = finalData;
        }
        else {
          let calculatedPageNumber = (this.paginationeventdetail.data.pageNumber - 1);
          if (this.paginationeventdetail.data.pageSize != undefined) {
            let finalresult = this.rewardruleHelper.skip(resultData, calculatedPageNumber * this.paginationeventdetail.data.pageSize);
            this.tableData = this.rewardruleHelper.take(finalresult, this.paginationeventdetail.data.pageSize);
          }
        }
      }
    }
    else {
      let result = this.rewardruleHelper.take(resultData, RewardRuleConstant.DEFAULTPAGESIZEVALUE);
      this.tableData = result;
    }
  }
  sortData(field: string, state: string, resultData: RewardRuleListRight[]): RewardRuleListRight[] {
    if (state === RewardRuleConstant.REWARDRULESORTSTATDEFAULT) {
      return resultData;
    }
    const ascending = state === RewardRuleConstant.REWARDRULESORTSTATASC

    if (field === RewardRuleConstant.RULESTARTDATETIMECOLFIELD) {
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
    this.headerCheckboxChecked = checked;
  }

  handleSearchEventEmit($event: ISearchBarEvent) {
    if ($event.type == 'enter') {
      if ($event.data === '') {
        this.getRewardRules(this.selectedStatus);
      } else {
        this.onInputEvent($event.data);
      }
    } else {
      if ($event.data === '') {
        this.getRewardRules(this.selectedStatus);
      }
    }
  }

  toggleTdSelection($event: any) {
    this.allSelectedheaderChkBox = $event;
  }
  ExportToExcel() {
    if (this.authService.user?.expired) {
      this.unAuthorizedPopUpClose();
    }
    else {
      let sheetclass: Sheetfactory = new Sheetfactory();
      let sheetinstance: Sheet;
      sheetinstance = sheetclass.CresteSheetInstance(Configuiconstant.RewardRuleCollection);
      let exportData: any[] = [];
      if (this.selectdata.length > 0) {
        exportData = this.selectdata;
      }
      else {
        exportData = this.tableDataorignal;
      }
      const finalExportData: any = sheetinstance.MapAPIResponse(exportData);
      const date = new Date();
      const formattedDateTime = date.toLocaleString('en-US', { year: 'numeric', month: 'long', day: 'numeric', hour: 'numeric', minute: 'numeric', second: 'numeric', hour12: true });
      let sheetName: string = 'RewardRule_' + formattedDateTime + '.xlsx';
      this.excelService.ExportExcelUsingLib([{ Data: finalExportData, SheetName: RewardRuleConstant.REWARDRULELISTSHEETNAME }], false, sheetName);
    }
  }
  UpdateRulestatusInBulk(selectedAction: any) {
    if (this.authService.user?.expired) {
      this.unAuthorizedPopUpClose();
    }
    else {
      let newStatus = this.getSelectedStatus(selectedAction.innerText.replaceAll('\n', ''));
      if (this.selectdata.length > 0) {
        this.finalDataToSave = this.selectdata;
      }
      else {
        this.finalDataToSave = this.tableDataorignal;
      }
      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}${RewardRuleConstant.REWARDRULE}`;
      this.showLoader = true;
      let RuleStatus: any[] = [];

      if (this.finalDataToSave != undefined && this.finalDataToSave.length > 0) {     

        const allowedActions = [RewardRuleConstant.SENDFORAPPROVAL, RewardRuleConstant.MAKEACTIVE, RewardRuleConstant.MAKEINACTIVE];
        const exists = this.finalDataToSave.some(rule => rule.isGroupAndRewardEarningRule === true);
        
        let actionName: string = selectedAction.innerText.replaceAll('\n', '');

        if (exists && this.finalDataToSave.length === 1 && !allowedActions.includes(actionName)) {
          this.warningSnackbarConfig.message = RewardRuleConstant.GROUPREWARDEARNINGSTATUSERRORMESSAGE;
          (document.querySelector(this.warningMessageToast) as HTMLElement).click();
          this.showLoader = false;
        }
        else{       
          for (let index = 0; index < this.finalDataToSave.length; index++) {
            const element = this.finalDataToSave[index];
            RuleStatus.push({
              ruleid: element.ruleId,
              RewardRuleStatus: newStatus
            });

          }
          var ruleStatusObj: RewardRuleStatus = {} as RewardRuleStatus;
          ruleStatusObj.ruleStatus = RuleStatus;
          ruleStatusObj.extensions = [
            { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
            { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
            { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: newStatus }
          ]
          this.rewardRuleService.UpdateRewardRuleStatus(urlname, ruleStatusObj)
            .pipe(
              catchError((error) => {
                this.showLoader = false;
                return throwError(() => error);
              })
            ).subscribe({
              next: (res: any) => {
                this.getRewardRules(this.statusSelected?.value);
                if (!res.success) {
                  this.warningSnackbarConfig.message = res.errors[0].message;
                  (document.querySelector(this.warningMessageToast) as HTMLElement).click();
                }
                else
                  (document.querySelector('#save-snackbar-wrapper button') as HTMLElement).click();
                this.showLoader = false
              },
              error: (err: any) => {
                if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
                  this.showUnauthorizedError(err);
                }
                else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
                  if (err.error.errors?.length > 0) {
                    if (RuleStatus.length == 1) {
                      this.errorSnackbarConfig.message = err.error.errors[0].message;
                    }
                    else {
                      this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
                    }
                    (document.querySelector('#error-snackbar-wrapper button') as HTMLElement).click();
                  }
                }
                this.showLoader = false;
              }
            });
        }
      }

    }
  }
  getSelectedStatus(innerText: any): string {
    let statusRule: string = innerText;
    switch (innerText) {
      case RewardRuleConstant.MAKEACTIVE:
        statusRule = RewardRuleConstant.ACTIVESTATUS;
        break;
      case RewardRuleConstant.MAKEINACTIVE:
        statusRule = RewardRuleConstant.INACTIVE;
        break;
      case RewardRuleConstant.SENDFORAPPROVAL:
        statusRule = RewardRuleConstant.AWAITINGAPPROVAL;
        break;
      default:
        break;
    }
    return statusRule;
  }

  checkRewardRuleStatusSame(tableData: RewardRuleListRight[]) {
    if (!tableData || tableData.length === 0) {
      this.isBulkActionDisable = true;
    } 
    const firstStatus = tableData[0].ruleStatus;
    if (tableData.every(item => item.ruleStatus === firstStatus)) {
      this.isBulkActionDisable = false;
      this.actionWithPerm = this.rewardruleHelper.
        getBulkActionActionsByRuleStatus(firstStatus.toLowerCase() === '' ? RewardRuleConstant.ACTIVESTATUS.toLowerCase() : firstStatus.toLowerCase(),
          !this.isApproveRulePermission, !this.isInactiveRulePermission);
    }
    else {
      this.isBulkActionDisable = true;
    }
  }

  openSummary(ruleDetail: any) {
    if (ruleDetail?.currentrowvalue?.ruleId > 0) {
      this.disableEditButtonByStatus = false;       
      this.selectedItem = ruleDetail?.currentrowvalue;
      this.getRewardRuleData(ruleDetail?.currentrowvalue?.ruleId);
      if (ruleDetail.currentrowvalue.ruleStatus === 'Active' || ruleDetail.currentrowvalue.isGroupAndRewardEarningRule) {
        this.disableEditButtonByStatus = true;            
      }
      this.disableCopyEditButtonByGroup = ruleDetail.currentrowvalue.isGroupAndRewardEarningRule ? true : false;
    }
  }

  closePanel() {
    this.isPanelOpen = false;
    this.selectedItem = null;
  }

  getRewardRuleData(ruleId: number) {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleId}`;
    this.rewardRuleService.getRewardRuleById(urlname).subscribe({
      next: (response: any) => {
        let responseData = response.result.single;
        this.rewardRuleDetail = responseData;
        this.isPanelOpen = true;
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.showUnauthorizedError(err);
        }
        else {
          this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
          (document.querySelector(this.errorMessageToast) as HTMLElement).click();
        }
      }
    });
  }

  unAuthorizedPopUpClose() {
    this.showUnauthorizedError(null);
  }
  getAction(name: string, disable: boolean = false): any {
    return {
      actionName: name,
      actionDisabled: disable
    }
  }
  copyRule() {
    var isGroupAndRewardEarningRule: any;
    var ruleId: any;
    if (this.ruleStatusForSummaryGroupAndReward != "") {
      isGroupAndRewardEarningRule = this.rewardRuleDetail?.isGroupAndRewardEarningRule;
      ruleId = this.rewardRuleDetail?.ruleId;
    } else {
      isGroupAndRewardEarningRule = this.selectedItem.isGroupAndRewardEarningRule;
      ruleId = this.selectedItem.ruleId;
    }
    if (isGroupAndRewardEarningRule) {
      this.warningSnackbarConfig.message = RewardRuleConstant.GROUPREWARDEARNINGGENERICERRORMESSAGE;
      (document.querySelector(this.warningMessageToast) as HTMLElement).click();
    }
    else {
      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleId}/copy`;
      this.rewardRuleService.postCopyRewardRule(urlname, ruleId).pipe(
        catchError((error) => {
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: any) => {
          let newruleid = res?.result?.single[0]?.right;
          this.redirectToRewardRuleForm(newruleid, RewardRuleConstant.DRAFT, RewardRuleConstant.COPY);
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
        }
      });
    }
  }

  confirmForEdit() {
    if (this.showLandingPage) {
      (document.querySelector('#list-edit-button-modal button') as HTMLElement).click();
    }
    else {
      this.editRule();
    }
  }

  editRule() {
    if (this.ruleStatusForSummaryGroupAndReward != "") {
      if (this.rewardRuleDetail?.isGroupAndRewardEarningRule) {
        this.warningSnackbarConfig.message = RewardRuleConstant.GROUPREWARDEARNINGGENERICERRORMESSAGE;
        (document.querySelector(this.warningMessageToast) as HTMLElement).click();
      }
      else {
        this.redirectToRewardRuleForm(this.rewardRuleDetail?.ruleId, this.ruleStatusForSummaryGroupAndReward, RewardRuleConstant.EDITMODE);
      }
    } else {
      if (this.selectedItem.isGroupAndRewardEarningRule) {
        this.warningSnackbarConfig.message = RewardRuleConstant.GROUPREWARDEARNINGGENERICERRORMESSAGE;
        (document.querySelector(this.warningMessageToast) as HTMLElement).click();
      }
      else {
        this.redirectToRewardRuleForm(this.selectedItem.ruleId, this.selectedItem.ruleStatus, RewardRuleConstant.EDITMODE);
      }
    }
  }

  redirectToRewardRuleForm(ruleId: number, ruleStatus: string, actionName: string) {
    let value = JSON.stringify({ ruleId: ruleId, ruleStatus: ruleStatus })
    this.rewardRuleService.setRewardRuleEditDataInSessionStorage(actionName, value);
    if (this.showLandingPage) {
      this.router.navigate([`/${RewardRuleConstant.REWARDRULE.toLowerCase()}`], {
        queryParams: {
          GroupAndReward: RewardRuleConstant.MULTIPLIERRULES
        },
        replaceUrl: true
      });
    } else {
      this.router.navigate([`/${RewardRuleConstant.REWARDRULE.toLowerCase()}`]);
    }
  }

  confirmForCopy() {
    var isGroupAndRewardEarningRule: any;
    if (this.ruleStatusForSummaryGroupAndReward != "") {
      isGroupAndRewardEarningRule = this.rewardRuleDetail?.isGroupAndRewardEarningRule;
    } else {
      isGroupAndRewardEarningRule = this.selectedItem.isGroupAndRewardEarningRule;
    }
    if (isGroupAndRewardEarningRule) {
      this.warningSnackbarConfig.message = RewardRuleConstant.GROUPREWARDEARNINGGENERICERRORMESSAGE;
      (document.querySelector(this.warningMessageToast) as HTMLElement).click();
    }
    else {
      (document.querySelector('#list-cancel-button-modal button') as HTMLElement).click();
    }
  }

  copyConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.copyRule();
        break;
      case 'No':
        break;
    }
  }

  editConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.editRule();
        break;
      case 'No':
        break;
    }
  }

  getGroupDataById() {
    let urlname: string = `${environment.web_api_url}${environment.web_backendeapi_url}Group/${this.groupId}`;
    this.rewardRuleService.GetGroupDataById(urlname).subscribe({
      next: (response: GroupResponse) => {
        this.groupData = response?.Result;
        this.getRewardRules();
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.showUnauthorizedError(err);
        }
      }
    });
  }

  private showUnauthorizedError(error: any): void {
    this.errorSnackbarConfig.message = getUnauthorizedErrorMessage(error);
    (document.querySelector(this.errorMessageToast) as HTMLElement)?.click();
  }
}

