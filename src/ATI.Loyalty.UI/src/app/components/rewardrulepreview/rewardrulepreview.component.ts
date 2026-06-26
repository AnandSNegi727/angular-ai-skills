import { Component, EventEmitter, HostListener, Input, OnInit, Output, SimpleChanges, ViewEncapsulation } from '@angular/core';
import { BucketEarningReward, PeriodicAward, PreviewRewardRuleResponse, PreviewRewardRuleSingle, RewardRule, RewardRuleStatus } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { catchError, lastValueFrom, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { AuthService } from '@aristocrat/components/auth';
import { ExternalService } from 'src/app/services/external.service';
import { RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { HttpErrorResponse } from '@angular/common/http';
import { IFooter, IFooterEvent } from '@aristocrat/components/organisms/shell/footer';
import { getUnauthorizedErrorMessage } from 'src/app/utils/unauthorized-error.util';

@Component({
  selector: 'app-rewardrulepreview',
  templateUrl: './rewardrulepreview.component.html',
  styleUrls: ['./rewardrulepreview.component.css'],
  providers: [RewardRuleHelper],
  encapsulation: ViewEncapsulation.None
})
export class RewardrulepreviewComponent implements OnInit {
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() savePreviewRewardrule = new EventEmitter<RewardRule>();
  @Output() backPreviewRewardrule = new EventEmitter<any>();
  shouldShowScheduleBlock: boolean = false;
  criteriaData: any[] = [];
  restrictionResult: any[] = [];
  modifiedRestrictionResult: any[] = [];
  snackbarConfig:any;
  errorSnackbarConfig:any; 
  previewerewardruledata: PreviewRewardRuleSingle = {} as PreviewRewardRuleSingle;
  previewMultiplierData:any;
  previewMultiplierTierData:any[];
  disabledsubmitaction: boolean = false;
  showLoader: boolean = false;
  saveMessageToast: string = '#save-previewrewardrule-snackbar-wrapper button';
  errorMessageToast: string = '#error-previewrewardrule-snackbar-wrapper button';
  actualProperty:string;
  modifiedProperty:string;
  windowWidth: number;
  propertylength: number;
  restrictionLength:number = 2;
  criteriaValueKeyValuePair: { [key: string]: [string,string] } = {};
  desktopWidth:number=1900;
  defaultDesktopMaxLength:number=110;
  defaultOtherScreenMaxLength:number=60;
  cancelPopupModelConfig: IPopUpDialogData;
  splitter: any[]= [];
  meetEligibilityonditionText: string = '';
  meetCriteriaConditionText: string = '';
  meetallconditionsText: string = 'Meets all conditions';
  meetanyconditionsText: string = 'Meets any of the following conditions';
  plainTextbucketearning:string|undefined=undefined;
  defaultDraftButtonText: string='Save as Draft'
  defaultApprovalText: string = 'Send for Approval';
  periodicAwardData: PeriodicAward = {} as PeriodicAward;
  periodicAwardText: string = "";
  bucketViewList: any[] = [];
  /**
   * Constructor for the RewardrulepreviewComponent.
   * @param router - The Angular Router for navigation.
   * @param rewardRuleService - Service to handle reward rule operations.
   * @param authService - Service to handle authentication operations.
   * @param externalService - Service to handle external API calls.
   * @param rewardruleHelper - Helper service for reward rule related operations.
   */
  constructor(private router: Router, private rewardRuleService: RewardruleService,
    public authService: AuthService, private externalService: ExternalService,private rewardruleHelper: RewardRuleHelper) {
  }
  /**
   * Initializes the component and sets up any necessary data or state.
   */
  editResponseData: RewardRule;
  footerConfig: IFooter = {
    buttons: [
      {
        label: "Back",
        ariaLabel: "Back Form",
        disabled: false,
        color: "secondary",
        show: true,
        actionType: "preview-back",
        form: "form",
        id: "preview-back",
        type: "secondary",
        size: "medium"
      },
      {
        label: "Cancel",
        ariaLabel: "Cancel Form",
        disabled: false,
        color: "secondary",
        show: true,
        actionType: "preview-cancel",
        form: "form",
        id: "preview-cancel",
        type: "secondary",
        size: "medium"
      },
      {
        label: this.defaultDraftButtonText,
        ariaLabel: this.defaultDraftButtonText,
        color: "secondary",
        show: true,
        actionType: this.defaultDraftButtonText,
        form: "form",
        id: this.defaultDraftButtonText,
        type: "secondary",
        size: "medium",
        disabled: this.disabledsubmitaction
      },
      {
        label: this.defaultApprovalText,
        ariaLabel: this.defaultApprovalText,
        disabled: false,
        color: "primary",
        show: true,
        actionType: this.defaultApprovalText,
        form: "form",
        id: this.defaultApprovalText,
        type: "primary",
        size: "medium"
      }
    ]
  };
  ngOnInit() {
    this.cancelPopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();   
    this.snackbarConfig=this.rewardruleHelper.getDefaultSuccessSnabarConfig(RewardRuleConstant.REWARDRULECREATEDMESSAGE,4000);
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE,0);
    if (this.rewardRuleService.isEditOrCopyModeEnable()) {
      try {
        let ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromSessionStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
        let marketingMetaDataUrl: string =  `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleDetails.ruleId}`;
        this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl).subscribe({
          next: (response: any) => {
            let getallResponse = response;
            if (getallResponse.result.single != undefined) {
              this.editResponseData = getallResponse.result.single;
              this.editResponseData.ruleStatus = ruleDetails.ruleStatus;
              if (this.cancelPopupModelConfig.buttons != undefined)
                this.cancelPopupModelConfig.buttons[0].label = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus);
                this.loadPreviewData(this.editResponseData.ruleId);
            }
          },
          error: (err: any) => {
            if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
              this.showUnauthorizedError(err);
            }
          }
        });
      } catch (error) {
        if (this.authService.isAuthenticated()) {
          this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
          (document.querySelector(this.errorMessageToast) as HTMLElement).click();
        }
      }

    }
  }

  private loadPreviewData(ruleid: number) {
    this.showLoader = true;
    let urlname: string = `${environment.web_marketingapi_url}rewardrule/${ruleid ?? this.rewardRuleData.ruleId}/preview`;
    this.externalService.GetAllData(urlname).subscribe({
      next: (response: PreviewRewardRuleResponse) => {
        let responseData = response.result.single;
        responseData.rewards.bucketEarning = {
          ...responseData?.rewards?.bucketEarning,
          currencySymbol: responseData?.rewards?.bucketEarning?.currencySymbol ?? ''
        }
        this.previewerewardruledata = responseData;
        if (this.previewerewardruledata.rewards.rewardType == RewardRuleConstant.BUCKETEARNING 
          && !this.previewerewardruledata.rewards.bucketEarning.isCustomFormula
        ) {
          let bucketEarning: BucketEarningReward = {} as BucketEarningReward;
          bucketEarning = this.previewerewardruledata.rewards.bucketEarning;
          if (bucketEarning.accountName != null && bucketEarning.accountName != undefined) {
            if (bucketEarning.variableName != null && bucketEarning.variableName != undefined) {
              const input = bucketEarning.variableName;
              const output = this.formatTags(input);
              bucketEarning.varibaleDisplayName = output;
            }

            if (bucketEarning.excluding != null)
              bucketEarning.excludeDisplayNameList = this.formatTags(bucketEarning.excluding).split(',');

            let bucketwithCurrencyKeyValues: { [key: string]: [string, string, string]; } = {};
            let marketingMetaDataUrl: string = `${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=BucketView`;
            this.externalService.GetAllData(marketingMetaDataUrl).subscribe({
              next: (response: any) => {
                let getallResponse = response;
                if (getallResponse.result.single != undefined) {
                  getallResponse.result.single.baseBucketViewList.forEach((element: any) => {
                    bucketwithCurrencyKeyValues[element.bucketViewDisplayName] = [element.accountType, element.currencySymbol, element.accountName];
                  });
                }
                if (bucketwithCurrencyKeyValues[this.previewerewardruledata.rewards.bucketEarning.accountName][0] === RewardRuleConstant.MONEY) {
                  bucketEarning.currencySymbol = bucketwithCurrencyKeyValues[bucketEarning.accountName][1];
                }
                else {
                  bucketEarning.currencySymbol = RewardRuleConstant.POINT;
                }
                this.getRewardRuleStatus(this.previewerewardruledata?.overviewSchedule?.ruleName, ruleid);
                this.getPreviewRewardRuleData();

              },
              error: (err: any) => {
                this.showLoader = false;
                if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
                  this.showUnauthorizedError(err);
                }
              }
            });
          }
        } else {
          this.getRewardRuleStatus(this.previewerewardruledata?.overviewSchedule?.ruleName, ruleid);
          this.getPreviewRewardRuleData();
        }
        this.showLoader = false;
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.showUnauthorizedError(err);
        }
        else {
          this.showLoader = false;
          this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
          (document.querySelector(this.errorMessageToast) as HTMLElement).click();
        }
      }
    });
  }

  formatTags(input: string): string {
  return input
    .split(',') // Split by comma to get individual tags
    .map(tag => tag.replace(/^@/, '') // Remove '@' from start
                   .replace(/([a-z])([A-Z])/g, '$1 $2')) // Add space in camel case
    .join(', '); // Join back with comma and space
}
  
  @HostListener('window:resize', ['$event'])
  onResize(event: any) {
    this.windowWidth = event.target.innerWidth;
    if (this.windowWidth > this.desktopWidth) {
      this.propertylength = this.defaultDesktopMaxLength;
    } else {
      this.propertylength = this.defaultOtherScreenMaxLength;
    }
    if (this.actualProperty != undefined && this.actualProperty != '' && this.actualProperty.length > this.propertylength) {
      this.modifiedProperty = this.actualProperty.substring(0, this.propertylength) + "...";
    }
    Object.keys(this.criteriaValueKeyValuePair).forEach(key => {
      let modifiedValue = this.criteriaValueKeyValuePair[key][0];
      if (modifiedValue.length > this.propertylength) {
        modifiedValue = modifiedValue.substring(0, this.propertylength) + "...";
      }
      this.criteriaValueKeyValuePair[key][1] = modifiedValue.toString().replace(/,/g, ', ');
    });
  }
  /**
   * Handles changes to the input properties of the component.
   * @param changes - The changes to the input properties.
   */
  ngOnChanges(changes: SimpleChanges) {
    if (changes[RewardRuleConstant.REWARDRULECHNAGEDATATEXT]) {
      if (this.rewardRuleData?.ruleId > 0)
        this.loadPreviewData(this.rewardRuleData.ruleId);
    }
  }
  isBlank(value?: string | null): boolean {
  return !value || value.trim() === "";
}
  
  /**
   * Fetches the reward rule status based on the current reward rule data.   
   */
  getRewardRuleStatus(ruleName:string|null=null,ruleid:number|null=null) {//TODO: Need to refactor this function in Edit reward rule process
    let modifiedRuleName: string = '';
    if (ruleName != null) {
      modifiedRuleName = ruleName;
    }
    else {
      modifiedRuleName = this.rewardRuleData.ruleName;
    }     

    if (!this.isBlank(modifiedRuleName)) {
      let urlname: string = `${environment.web_marketingapi_url}rewardrule?$search=rulename=${encodeURIComponent(modifiedRuleName)},RewardRuleStatusNames=draft,active,inactive,awaiting approval,IsTopPaginationConfigRequired=false&$top=100&$skip=0`;
      this.externalService.GetAllData(urlname).subscribe({
        next: (response: any) => {
          let resultDataForStatus = response?.result?.single[0]?.right;
        let filteredById: any = resultDataForStatus.filter((item: any) => item.ruleId === (ruleid?? this.rewardRuleData.ruleId));

          if (this.isEditMode()) {
            this.defaultDraftButtonText = this.rewardruleHelper.draftButtonTextModify(filteredById[0].ruleStatus)
            this.defaultApprovalText = this.approvedbuttontextmodify(filteredById[0].ruleStatus)

            if (this.footerConfig.buttons != undefined) {
              this.footerConfig.buttons[2].label =this.footerConfig.buttons[2].actionType=this.footerConfig.buttons[2].id= this.defaultDraftButtonText;
              this.footerConfig.buttons[3].label =this.footerConfig.buttons[3].actionType=this.footerConfig.buttons[3].id =this.defaultApprovalText;
            }
          }

        if (filteredById!=undefined && filteredById!=null && filteredById[0].ruleStatus === RewardRuleConstant.DRAFT 
            || filteredById[0].ruleStatus == RewardRuleConstant.AWAITINGAPPROVAL) {
            this.disabledsubmitaction = false;
          }
          else {
            this.disabledsubmitaction = false;
          }
        },
        error: (err: any) => {
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
            this.showUnauthorizedError(err);
          }
        }
      });
    }
  }   
  /**
   * Fetches the preview data for the reward rule based on the rule ID.
   */

  getPreviewRewardRuleData() {  
    this.criteriaValueKeyValuePair = {};
    this.criteriaData = [];
    this.restrictionResult = [];
    this.meetEligibilityonditionText = '';
    this.meetCriteriaConditionText = '';
    this.plainTextbucketearning = undefined;
    this.previewMultiplierTierData=[];

   /* if (this.rewardRuleService.isEditOrCopyModeEnable() && this.rewardRuleData.playerEligibility == undefined) {
      this.rewardData = this.editResponseData.reward;
    }*/
    if (this.previewerewardruledata.meetAnyPreAction) {
      this.meetEligibilityonditionText = this.meetallconditionsText;
    }
    else {
      this.meetEligibilityonditionText = this.meetanyconditionsText;
    }
    if (this.previewerewardruledata.meetAnyRuleFormula) {
      this.meetCriteriaConditionText = this.meetallconditionsText;
    }
    else {
      this.meetCriteriaConditionText = this.meetanyconditionsText;
    }

    this.modifiedProperty =this.actualProperty='';
    this.actualProperty =this.previewerewardruledata.overviewSchedule.properties;
    this.modifiedProperty = this.actualProperty;
    this.windowWidth = window.innerWidth;
    if (this.windowWidth > this.desktopWidth) {
      this.propertylength = this.defaultDesktopMaxLength;
    } else {
      this.propertylength = this.defaultOtherScreenMaxLength;
    }
    if (this.actualProperty.length > this.propertylength) {
      this.modifiedProperty = this.actualProperty.substring(0, this.propertylength) + "...";
    }
    if (this.previewerewardruledata.overviewSchedule.restrictionPeriods != undefined || this.previewerewardruledata.overviewSchedule.restrictionPeriods != null) {
      this.previewerewardruledata.overviewSchedule.restrictionPeriods.forEach((element: any) => {
        this.restrictionResult.push({ startDateTime: element.startDateTime, endDateTime: element.endDateTime });
      });
      this.modifiedRestrictionResult = this.restrictionResult;
      if (this.restrictionResult.length > this.restrictionLength) {
        this.modifiedRestrictionResult = this.restrictionResult.slice(0, this.restrictionLength);
      }
    }

    //------------------set daily scheduling---------------------------
    // const activationSchedule = this.activationSchedule;
    const hasAnyTime = this.previewerewardruledata.overviewSchedule.dayWiseSchedules.some((day: any) =>
      day.startTime !== null || day.endTime !== null
    );

    if (hasAnyTime) {
      const defaultStart = '12:00 AM';
      const defaultEnd = '11:59 PM';

      this.previewerewardruledata.overviewSchedule.dayWiseSchedules.forEach((day: any) => {
        if (day.startTime === null) {
          day.startTime = defaultStart;
        }
        if (day.endTime === null) {
          day.endTime = defaultEnd;
        }
      });
    }
    this.shouldShowScheduleBlock = hasAnyTime;
    if (this.previewerewardruledata.criterias != undefined && this.previewerewardruledata.criterias != null && this.previewerewardruledata.criterias.length > 0) {
      this.previewerewardruledata.criterias.forEach((element: any) => {
        if (element.criteriaComponentName === RewardRuleConstant.REWARDRULERatingType) {
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 1 });

            let modifiedValue = element1.criteriaValue;
            if (modifiedValue.length > this.propertylength) {
              modifiedValue = modifiedValue.substring(0, this.propertylength) + "...";
            }
            this.criteriaValueKeyValuePair[element1.criteriaName] = [element1.criteriaValue, modifiedValue.toString().replace(/,/g, ', ')];
          });
        }
        if (element.criteriaComponentName === RewardRuleConstant.REWARDRULEGamingActivity) {
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 2 });
            let modifiedValue:string = element1.criteriaValue;
            if (modifiedValue.length > this.propertylength) {
              modifiedValue = modifiedValue.substring(0, this.propertylength) + "...";
            }
            this.criteriaValueKeyValuePair[element1.criteriaName] = [element1.criteriaValue, modifiedValue.toString().replace(/,/g, ', ')];

          });
        }
        if (element.criteriaComponentName == RewardRuleConstant.REWARDRULEFinancialSpendBehavior) {
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 3 });


            let modifiedValue = element1.criteriaValue;
            if (modifiedValue.length > this.propertylength) {
              modifiedValue = modifiedValue.substring(0, this.propertylength) + "...";
            }
            this.criteriaValueKeyValuePair[element1.criteriaName] = [element1.criteriaValue, modifiedValue.toString().replace(/,/g, ', ')];
          });
        }
        if (element.criteriaComponentName == RewardRuleConstant.REWARDRULERetailAndTransportationActivity) {
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 4 });

            let modifiedValue = element1.criteriaValue;
            if (modifiedValue.length > this.propertylength) {
              modifiedValue = modifiedValue.substring(0, this.propertylength) + "...";
            }
            this.criteriaValueKeyValuePair[element1.criteriaName] = [element1.criteriaValue, modifiedValue.toString().replace(/,/g, ', ')];
          });
        }
        if (element.criteriaComponentName == RewardRuleConstant.REWARDRULELocationBasedTargeting) {
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 5 });


            let modifiedValue = element1.criteriaValue;
            if (modifiedValue.length > this.propertylength) {
              modifiedValue = modifiedValue.substring(0, this.propertylength) + "...";
            }
            this.criteriaValueKeyValuePair[element1.criteriaName] = [element1.criteriaValue, modifiedValue.toString().replace(/,/g, ', ')];
          });
        }
      });
      this.criteriaData.sort((a, b) => a.sortorder - b.sortorder)
    }
    if (this.previewerewardruledata.playerEligibilities != undefined && this.previewerewardruledata.playerEligibilities
      && this.previewerewardruledata.playerEligibilities.length > 0) {

      this.previewerewardruledata.playerEligibilities.forEach((element: any) => {
        let modifiedValue = element.eligibilityValue;
        if (modifiedValue.length > this.propertylength) {
          modifiedValue = modifiedValue.substring(0, this.propertylength) + "...";
        }
        this.criteriaValueKeyValuePair[element.eligibilityName] = [element.eligibilityValue, modifiedValue.toString().replace(/,/g, ', ')];
      });
    }

    if (this.previewerewardruledata != undefined && this.previewerewardruledata != null && this.previewerewardruledata.rewards != undefined
      && this.previewerewardruledata.rewards != null && this.previewerewardruledata.rewards.rewardType===RewardRuleConstant.MULTIPLIER) {
      this.previewMultiplierData = this.previewerewardruledata.rewards.multiplier.multiplierPlainText

      if (this.isMultiplierTierEarningValid(this.previewerewardruledata.rewards.multiplier.multiplierTierEarning)) {
        this.previewMultiplierTierData = this.previewerewardruledata.rewards.multiplier.multiplierTierEarning;
      }
    }
    else if (this.previewerewardruledata?.rewards != null && this.previewerewardruledata?.rewards != undefined && this.previewerewardruledata.rewards.rewardType===RewardRuleConstant.BUCKETEARNING
       && !this.previewerewardruledata?.rewards.bucketEarning.isCustomFormula) {
      let rewardRuleHelperInstance: RewardRuleHelper = new RewardRuleHelper();

      if (this.previewerewardruledata.rewards.rewardType == RewardRuleConstant.BUCKETEARNING && this.previewerewardruledata.rewards.bucketEarning.excluding != null && this.previewerewardruledata.rewards.bucketEarning.excluding.length > 0) {
        const runAsync = async () => {
          let ratingTypeNameFromCriteria = this.criteriaValueKeyValuePair[RewardRuleConstant.REWARDRULERatingType][0]
          let ratingAttributeUrl: string = `${environment.web_marketingapi_url}rewardrule/ratingattributes/${ratingTypeNameFromCriteria}`
          const ratingAttributeData = this.externalService.GetAllData(ratingAttributeUrl);
          const getallResponse: any = await lastValueFrom(ratingAttributeData).catch((error: HttpErrorResponse) => {
            error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
              this.showUnauthorizedError(error) : null;
          });
          if (getallResponse.result.single != undefined) {
            let ratingAttributes = getallResponse.result.single.ratingAttributes;
            let filterByVaraibleName: any = ratingAttributes.filter((item: any) => item.name === this.previewerewardruledata.rewards.bucketEarning.variableName);
            if (filterByVaraibleName != undefined && filterByVaraibleName != null && filterByVaraibleName.length > 0) {
              if (this.previewerewardruledata.rewards.bucketEarning.excluding != null) {
                const excludingList = this.previewerewardruledata.rewards.bucketEarning.excluding.split(',');
                const exclusdedis = filterByVaraibleName[0].excludedAttributes
                  .filter((attr: any) => excludingList.includes(attr.name))
                  .map((attr: any) => attr.displayName);
                this.previewerewardruledata.rewards.bucketEarning.excludeDisplayNameList = exclusdedis;
              }
            }
          }
        }
        runAsync().then(() => {
          let earningPlainText = rewardRuleHelperInstance.getBucketEarningRewardPlainText(this.previewerewardruledata);
          this.plainTextbucketearning = earningPlainText.replace(/\s+/g, ' ').trim();
          this.rewardRuleService.setTempData(null);
        });
      }
      else {
        let earningPlainText = rewardRuleHelperInstance.getBucketEarningRewardPlainText(this.previewerewardruledata);
        this.plainTextbucketearning = earningPlainText.replace(/\s+/g, ' ').trim();
        this.rewardRuleService.setTempData(null);
      }

    }
    else if (this.previewerewardruledata?.rewards != null && this.previewerewardruledata?.rewards != undefined && this.previewerewardruledata.rewards.rewardType===RewardRuleConstant.BUCKETEARNING
       && this.previewerewardruledata?.rewards?.bucketEarning.isCustomFormula) {
      this.plainTextbucketearning = this.previewerewardruledata?.rewards?.bucketEarning.customFormula.trim();
    }

    if (this.previewerewardruledata?.rewards?.periodicAward != null && this.previewerewardruledata.rewards.rewardType===RewardRuleConstant.PERIODICAWARD) {
      this.periodicAwardData = this.previewerewardruledata?.rewards?.periodicAward;
      this.getBucketViewList();
    }
    this.showLoader = false;    
  }
  /**
   * Updates the player status in preview based on the provided data.
   * @param data - The status to update the player eligibility (e.g., 'draft', 'approval').
   */
  updatePlayerStatusInPreview(data: string) {
    var rewardRuleObj: RewardRule = {} as RewardRule;
    if (this.rewardRuleData.ruleId === undefined) {
      this.rewardRuleData.activationSchedule = this.editResponseData.activationSchedule
      this.rewardRuleData.properties = this.editResponseData.properties[0].split(',')
      this.rewardRuleData.ruleName = this.editResponseData.ruleName
      this.rewardRuleData.ruleId = this.editResponseData.ruleId
      this.rewardRuleData.rewardRuleRestrictions = this.editResponseData.rewardRuleRestrictions
      this.rewardRuleData.rewardRuleStartDateTime = this.editResponseData.rewardRuleStartDateTime
      this.rewardRuleData.rewardRuleEndDateTime = this.editResponseData.rewardRuleEndDateTime
      this.rewardRuleData.playerEligibility = this.editResponseData.playerEligibility
      this.rewardRuleData.criteria = this.editResponseData.criteria
      this.rewardRuleData.reward = this.editResponseData.reward
    }
    rewardRuleObj = this.rewardRuleData;
    let RStatus: string = this.getStatusData(data)
    this.UpdateRewardRuleStatus(rewardRuleObj, RStatus);
  }
  /**
   * Views all properties in the reward rule preview.
   */
  viewAllProperties() {
    this.modifiedProperty = this.actualProperty;
  }
  /**
   * Views all restrictions in the reward rule preview.
   */
  viewAllRestriction() {
    this.modifiedRestrictionResult = this.restrictionResult;
    this.restrictionResult=[];
  }
   /**
   * Navigates back to the eligibility page.
   */
  backFromPreviewRewardRule() {
    this.backPreviewRewardrule.emit({backCall:true});
  }

  /**
   * Navigates back to the reward rule list.
   */
  cancelFromPreviewRewardRule() {
    (document.querySelector('#preview-cancel-button-modal button') as HTMLElement).click();
  }
  /**
   * Shows the full value of a criteria key when clicked.
   * @param key - The key of the criteria to show the full value for.
   */
  showViewAllLink(key: any) {
    let value = this.criteriaValueKeyValuePair[key];
    this.criteriaValueKeyValuePair[key][1] = value[0].replace(/,/g, ', ');
  }
  getLength(dataResult: any): number {
    this.windowWidth = window.innerWidth;
   if (this.windowWidth > this.desktopWidth) {
      this.propertylength = this.defaultDesktopMaxLength;
    } else {
      this.propertylength = this.defaultOtherScreenMaxLength;
    }
    return this.propertylength;
  }
  isMultiplierTierEarningValid(paramValue: any): boolean {
    return paramValue != null && paramValue != undefined && paramValue.length > 0;
  }
  private UpdateRewardRuleStatus(rewardRuleObj: RewardRule, ruleStatus:string) {
    let urlname=`${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
    let RuleStatus: any[] = [{
      ruleid: this.rewardRuleService.isEditOrCopyModeEnable()?this.editResponseData.ruleId: rewardRuleObj.ruleId,
      RewardRuleStatus: ruleStatus
    }];
    this.showLoader = true;

    var ruleStatusObj: RewardRuleStatus = {} as RewardRuleStatus;
    ruleStatusObj.ruleStatus = RuleStatus;
    ruleStatusObj.extensions = [
      { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
      { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
      { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: ruleStatus }
    ]
    this.rewardRuleService.UpdateRewardRuleStatus(urlname, ruleStatusObj)
      .pipe(
        catchError((error) => {
          this.showLoader = false;
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: any) => {
          if (this.isEditMode()) {
            this.snackbarConfig.message = RewardRuleConstant.REWARDRULEUPDATEDMESSAGE;
          }
          this.snackbarConfig.message=`${rewardRuleObj.ruleName==undefined ? this.editResponseData.ruleName: rewardRuleObj.ruleName} ${this.snackbarConfig.message}`;
          (document.querySelector(this.saveMessageToast) as HTMLElement).click();
          this.showLoader = false;
          let rewardRuleResultFornavigation:any={ruleName: rewardRuleObj.ruleName==undefined ? this.editResponseData.ruleName: rewardRuleObj.ruleName,status: ruleStatus.toLowerCase(),
                                  ruleId: rewardRuleObj.ruleId};         

          this.rewardRuleService.setTempData(rewardRuleResultFornavigation);
          this.rewardRuleService.redirectToListPage();
        },
        error: (err: any) => {
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
            this.showUnauthorizedError(err);
          }
          else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
            if (err.error.errors?.length > 0) {
              this.errorSnackbarConfig.message = err.error.errors[0].detail;
              (document.querySelector(this.errorMessageToast) as HTMLElement).click();
            }
          }
          this.showLoader = false;
        }
      });
  }

  /**
   * Handles the confirmation action for canceling the preview.
   * @param value - The action value from the confirmation dialog.
   */
  cancelConfirmation(value: any) {
    switch (value?.Action) {
      case "Yes":
        this.rewardRuleService.redirectToListPage();
        break;
      case this.isEditMode() ? this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus) : 'Save as Draft':
        this.updatePlayerStatusInPreview(this.isEditMode() ? this.editResponseData.ruleStatus : 'Save as Draft');
        break;
    }
  }

  isEditMode():boolean
  {
    return this.rewardRuleService.isEditOrCopyModeEnable();
  }

  approvedbuttontextmodify(ruleStatus: string): string {
    let d1: string = '';
    switch (ruleStatus) {
      case 'Awaiting approval':
        d1 = 'Save as Inactive'
        break;
      case 'Draft':
      case 'Inactive':
        d1 = 'Send for Approval'
        break;
      default:
        break;
    }
    return d1;
  }
  getStatusData(data: string): string {
    let d1: string = '';
    switch (data) {
      case 'Save as Draft':
      case 'Draft':
        d1 = 'Draft'
        break;
      case 'Send for Approval':
      case 'Awaiting approval':
        d1 = 'Awaiting approval'
        break;
      case 'Save as Inactive':
      case 'Inactive':
        d1 = 'Inactive'
        break;
      case 'Save as Active':
      case 'Active':
        d1 = 'Active'
        break;
      default:
        break;
    }
    return d1;
  }

  getBucketViewList() {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=BucketView`;
    this.rewardRuleService.GetEnrollmentOtherConfiguration(urlname).subscribe({
      next: (response: any) => {
        if (response?.result?.single?.baseBucketViewList?.length > 0) {
          this.bucketViewList = response.result.single.baseBucketViewList;
          var accountType = this.bucketViewList.find(x => x.bucketViewDisplayName == this.periodicAwardData.accountName)?.accountType;
          var currencySymbol = this.bucketViewList?.find(x => x.bucketViewDisplayName == this.periodicAwardData.accountName)?.currencySymbol;
          this.periodicAwardText = this.rewardruleHelper.getPreviewTextForPeriodicAward(this.periodicAwardData, accountType,currencySymbol);
        }
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.showUnauthorizedError(err);
        }
      }
    });
  }

  getCriteriaByEligibilityName(name:string) : any {
    if (this.criteriaValueKeyValuePair[name]?.length > 0) {
      return this.criteriaValueKeyValuePair[name][1];
    }
  }
  handlePreviewFooterClick(event: IFooterEvent) {
    switch (event?.button?.actionType) {
      case 'preview-back':
        this.backFromPreviewRewardRule();
        break;
      case 'preview-cancel':
        this.cancelFromPreviewRewardRule();
        break;
      case this.defaultDraftButtonText:
        this.updatePlayerStatusInPreview(this.defaultDraftButtonText);
        break;
      case this.defaultApprovalText:
        this.updatePlayerStatusInPreview(this.defaultApprovalText);
        break;
    }
  }

  private showUnauthorizedError(error: any): void {
    this.errorSnackbarConfig.message = getUnauthorizedErrorMessage(error);
    (document.querySelector(this.errorMessageToast) as HTMLElement)?.click();
  }
}

