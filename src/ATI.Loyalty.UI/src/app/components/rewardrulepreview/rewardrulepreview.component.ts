import { Component, EventEmitter, HostListener, Input, OnInit, Output, SimpleChanges, ViewEncapsulation } from '@angular/core';
import { BucketEarningReward, PeriodicAward, Reward, RewardRule, RewardRuleResponse, RewardRuleStatus } from '../../models/rewardrule';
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
  previewerewardruledata: any;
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
  rewardData:Reward;
  plainTextbucketearning:string|undefined=undefined;
  defaultDraftButtonText: string='Save as Draft'
  defaultApprovalText: string = 'Send for Approval';
  RewardsData: Reward = {} as Reward;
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
  ngOnInit() {       
    this.cancelPopupModelConfig = this.rewardruleHelper.getDefaultCancelPopUpConfig();   
    this.snackbarConfig=this.rewardruleHelper.getDefaultSuccessSnabarConfig(RewardRuleConstant.REWARDRULECREATEDMESSAGE,4000);
    this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE,0);
    if (this.rewardRuleService.isEditOrCopyModeEnable()) {
      try {
        let ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]))
        let marketingMetaDataUrl: string =  `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleDetails.ruleId}`;
        this.rewardRuleService.getRewardRuleById(marketingMetaDataUrl).subscribe({
          next: (response: any) => {
            let getallResponse = response;
            if (getallResponse.result.single != undefined) {
              this.editResponseData = getallResponse.result.single;
              this.editResponseData.ruleStatus = ruleDetails.ruleStatus

              if (this.cancelPopupModelConfig.buttons != undefined)
                this.cancelPopupModelConfig.buttons[1].label = this.rewardruleHelper.cancelButtonTextModifyByRuleStatus(this.editResponseData.ruleStatus);

              if (this.editResponseData.reward.rewardType == RewardRuleConstant.BUCKETEARNING) {
                this.loadPreviewForBucketEarning();
              }
              else {
                this.getRewardRuleStatus(this.editResponseData.ruleName, this.editResponseData.ruleId);
                this.getPreviewRewardRuleData(this.editResponseData.ruleId);
              }

            }
          },
          error: (err: any) => {
            if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
              this.authService.signout();
            }
          }
        });
      } catch (error) {
        this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
        (document.querySelector(this.errorMessageToast) as HTMLElement).click();
      }

    }
  }  
  
  private loadPreviewForBucketEarning() {
    if (this.editResponseData.reward.bucketEarningReward.accountName != null && this.editResponseData.reward.bucketEarningReward.accountName != undefined) {
      if (this.editResponseData.reward.bucketEarningReward.variableName != null && this.editResponseData.reward.bucketEarningReward.variableName != undefined) {
        const input = this.editResponseData.reward.bucketEarningReward.variableName;
        const output = this.formatTags(input);
        this.editResponseData.reward.bucketEarningReward.varibaleDisplayName = output;
      }      

      if (this.editResponseData.reward.bucketEarningReward.excluding != null)
        this.editResponseData.reward.bucketEarningReward.excludeDisplayNameList = this.formatTags(this.editResponseData.reward.bucketEarningReward.excluding).split(',');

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
          if (bucketwithCurrencyKeyValues[this.editResponseData.reward.bucketEarningReward.accountName][0] === RewardRuleConstant.MONEY) {
            this.editResponseData.reward.bucketEarningReward.currencySymbol = bucketwithCurrencyKeyValues[this.editResponseData.reward.bucketEarningReward.accountName][1];
          }
          else {
            this.editResponseData.reward.bucketEarningReward.currencySymbol = RewardRuleConstant.POINT;
          }
          this.getRewardRuleStatus(this.editResponseData.ruleName, this.editResponseData.ruleId);
          this.getPreviewRewardRuleData(this.editResponseData.ruleId);

        },
        error: (err: any) => {
          this.showLoader = false;
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
            this.authService.signout();
          }
        }
      });
    }
  }

  formatTag(tag: string): string {
    // Remove '@' if it exists
    const cleaned = tag.replace(/^@/, '');

    // Insert space before capital letters (except the first one)
    const spaced = cleaned.replace(/([a-z])([A-Z])/g, '$1 $2');

    return spaced;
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
      this.plainTextbucketearning=undefined;
      this.previewMultiplierData=undefined;
      this.previewMultiplierTierData=[];
      this.rewardData= {} as Reward;
      if (this.rewardRuleData != undefined && this.rewardRuleData.reward != undefined &&
        this.rewardRuleData.reward != null &&
        this.rewardRuleData.reward.multiPlierReward != undefined &&
        this.rewardRuleData.reward.multiPlierReward != null &&
        this.rewardRuleData.ruleId != undefined) {

        if (this.rewardRuleService.isEditOrCopyModeEnable()) {
          this.refreshEditResponse().then(() => {
            this.getRewardRuleStatus();
            this.getPreviewRewardRuleData();
            this.rewardData = this.rewardRuleData.reward;
          })
        }
        else {
          this.getRewardRuleStatus();
          this.getPreviewRewardRuleData();
          this.rewardData = this.rewardRuleData.reward;
        }
      }
      else if(this.rewardRuleData != undefined && this.rewardRuleData.reward != undefined &&
        this.rewardRuleData.reward != null &&
        this.rewardRuleData.reward.bucketEarningReward != undefined &&
        this.rewardRuleData.reward.bucketEarningReward != null &&
        this.rewardRuleData.ruleId != undefined)
      {
        if (this.rewardRuleService.isEditOrCopyModeEnable()) {
          this.refreshEditResponse().then(() => {
            this.rewardData = this.rewardRuleData.reward;
            this.getRewardRuleStatus();
            this.getPreviewRewardRuleData();
          })
        }
        else {
          this.rewardData = this.rewardRuleData.reward;
          this.getRewardRuleStatus();
          this.getPreviewRewardRuleData();
        }     
      }
      else if (this.rewardRuleData != undefined && this.rewardRuleData != null &&
        ((this.rewardRuleData.playerEligibility != null && this.rewardRuleData.playerEligibility != undefined)
          || (this.rewardRuleData.criteria != null && this.rewardRuleData.criteria != undefined))) {

        if (this.rewardRuleService.isEditOrCopyModeEnable()) {
          this.refreshEditResponse().then(() => {
            this.rewardData = this.rewardRuleData.reward;
            this.getRewardRuleStatus();
            this.getPreviewRewardRuleData();
          })
        }
        else {
          this.rewardData = this.rewardRuleData.reward;
          this.getRewardRuleStatus();
          this.getPreviewRewardRuleData();
        }
      }
    }
  }  
  /**
   * Fetches the reward rule status based on the current reward rule data.   
   */
  getRewardRuleStatus(ruleName:string|null=null,ruleid:number|null=null) {//TODO: Need to refactor this function in Edit reward rule process
    let urlname: string = `${environment.web_marketingapi_url}rewardrule?$search=rulename=${ruleName ?? this.rewardRuleData.ruleName},RewardRuleStatusNames=draft,active,inactive,awaiting approval,IsTopPaginationConfigRequired=false&$top=100&$skip=0`;
    this.externalService.GetAllData(urlname).subscribe({
      next: (response: any) => {
        let resultDataForStatus = response?.result?.single[0]?.right;
        let filteredById: any = resultDataForStatus.filter((item: any) => item.ruleId === (ruleid?? this.rewardRuleData.ruleId));

        if (this.isEditMode()) {
          this.defaultDraftButtonText = this.rewardruleHelper.draftButtonTextModify(filteredById[0].ruleStatus)
          this.defaultApprovalText = this.approvedbuttontextmodify(filteredById[0].ruleStatus)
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
          this.authService.signout();
        }
      }
    });
  }   
  /**
   * Fetches the preview data for the reward rule based on the rule ID.
   */
  getPreviewRewardRuleData(ruleid:number|null=null) {    
    this.showLoader = true;
    let urlname: string = `${environment.web_marketingapi_url}rewardrule/${ruleid ?? this.rewardRuleData.ruleId}/preview`;  
    this.externalService.GetAllData(urlname).subscribe({
      next: (response: any) => {
        let responseData = response.result.single;
        this.criteriaValueKeyValuePair={};
        this.criteriaData = [];
        this.restrictionResult=[];      
        this.meetEligibilityonditionText = '';
        this.meetCriteriaConditionText = ''; 
        this.plainTextbucketearning = undefined;
        
        if (this.rewardRuleService.isEditOrCopyModeEnable() && this.rewardRuleData.playerEligibility==undefined) {
          this.rewardData=this.editResponseData.reward;
          if (this.editResponseData.playerEligibility.meetsAllConditions) {
            this.meetEligibilityonditionText = this.meetallconditionsText;
          }
          else {
            this.meetEligibilityonditionText = this.meetanyconditionsText;
          }
          if (this.editResponseData.criteria!=null && this.editResponseData.criteria.meetsAllConditions) {
            this.meetCriteriaConditionText = this.meetallconditionsText;
          }
          else {
            this.meetCriteriaConditionText = this.meetanyconditionsText;
          }
        }
        else {
          if (this.rewardRuleData.playerEligibility.meetsAllConditions) {
            this.meetEligibilityonditionText = this.meetallconditionsText;
          }
          else {
            this.meetEligibilityonditionText = this.meetanyconditionsText;
          }
          if (this.rewardRuleData.criteria!=undefined && this.rewardRuleData.criteria!=null && this.rewardRuleData.criteria.meetsAllConditions) {
            this.meetCriteriaConditionText = this.meetallconditionsText;
          }
          else {
            this.meetCriteriaConditionText = this.meetanyconditionsText;
          }
        }        

        this.previewerewardruledata = responseData;
        this.modifiedProperty =  this.actualProperty='';        
        this.actualProperty =   this.previewerewardruledata.overviewSchedule.properties;        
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
            if (element.criteriaComponentName == RewardRuleConstant.REWARDRULEPropertyAndLocationBasedTargeting) {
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

          this.previewerewardruledata.playerEligibilities.forEach((element:any) => {
             let modifiedValue = element.eligibilityValue;
                if (modifiedValue.length > this.propertylength) {
                  modifiedValue = modifiedValue.substring(0, this.propertylength) + "...";
                }
                this.criteriaValueKeyValuePair[element.eligibilityName] = [element.eligibilityValue, modifiedValue.toString().replace(/,/g, ', ')];            
          });
        }
        
        if (this.previewerewardruledata != undefined && this.previewerewardruledata != null && this.previewerewardruledata.rewards != undefined
          && this.previewerewardruledata.rewards != null && this.previewerewardruledata.rewards.multiplier != undefined && this.previewerewardruledata.rewards.multiplier != null) {
          this.previewMultiplierData = this.previewerewardruledata.rewards.multiplier.multiplierPlainText

          if (this.isMultiplierTierEarningValid(this.previewerewardruledata.rewards.multiplier.multiplierTierEarning)) {
            this.previewMultiplierTierData = this.previewerewardruledata.rewards.multiplier.multiplierTierEarning;
          }
        }
        else if (this.rewardData!=null && this.rewardData!=undefined && this.rewardData.bucketEarningReward!=undefined 
          && this.rewardData.bucketEarningReward!=null  && !this.rewardData.bucketEarningReward.isCustomFormula) {
           let data=this.rewardRuleService.getTempData();           
          let rewardRuleHelperInstance: RewardRuleHelper = new RewardRuleHelper();
          let earningData: RewardRule = data != undefined ? data : this.rewardRuleService.isEditOrCopyModeEnable() ? this.editResponseData : data;
          
          if (earningData.reward.rewardType == RewardRuleConstant.BUCKETEARNING && earningData.reward.bucketEarningReward.excluding != null && earningData.reward.bucketEarningReward.excluding.length>0) {
            const runAsync = async () => {
              let ratingTypeNameFromCriteria = this.criteriaValueKeyValuePair[RewardRuleConstant.REWARDRULERatingType][0]
              let ratingAttributeUrl: string = `${environment.web_marketingapi_url}rewardrule/ratingattributes/${ratingTypeNameFromCriteria}`
              const ratingAttributeData = this.externalService.GetAllData(ratingAttributeUrl);
              const getallResponse: any = await lastValueFrom(ratingAttributeData).catch((error: HttpErrorResponse) => {
                error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ?
                  this.authService.signout() : null;
              });
              if (getallResponse.result.single != undefined) {
                let ratingAttributes = getallResponse.result.single.ratingAttributes;                                  
                let filterByVaraibleName:any = ratingAttributes.filter((item: any) => item.name === earningData.reward.bucketEarningReward.variableName);
                if (filterByVaraibleName != undefined && filterByVaraibleName != null && filterByVaraibleName.length > 0) {
                  if (earningData.reward.bucketEarningReward.excluding != null) {
                    const excludingList = earningData.reward.bucketEarningReward.excluding.split(',');
                    const exclusdedis = filterByVaraibleName[0].excludedAttributes
                      .filter((attr:any) => excludingList.includes(attr.name))
                      .map((attr:any) => attr.displayName);
                    earningData.reward.bucketEarningReward.excludeDisplayNameList = exclusdedis;
                  }
                }                
              }
            }
            runAsync().then(() => {              
              let earningPlainText = rewardRuleHelperInstance.getBucketEarningRewardPlainText(earningData);
              this.plainTextbucketearning = earningPlainText.replace(/\s+/g, ' ').trim();
              this.rewardRuleService.setTempData(null);
            });
          }
          else {
            let earningPlainText = rewardRuleHelperInstance.getBucketEarningRewardPlainText(earningData);
            this.plainTextbucketearning = earningPlainText.replace(/\s+/g, ' ').trim();
            this.rewardRuleService.setTempData(null);
          }
         
        }
        else if (this.rewardData != null && this.rewardData != undefined && this.rewardData.bucketEarningReward != undefined
          && this.rewardData.bucketEarningReward != null && this.rewardData.bucketEarningReward.isCustomFormula) {
          this.plainTextbucketearning = this.rewardData.bucketEarningReward.customFormula.trim();
          this.rewardRuleService.setTempData(null);
        }

        this.RewardsData = responseData?.rewards;
        if (this.RewardsData?.periodicAward != null && this.RewardsData?.periodicAward != undefined) {
          this.periodicAwardData = this.RewardsData?.periodicAward;
          this.getBucketViewList();
        }
        this.showLoader = false;        
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
        this.showLoader = false;
        this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
        (document.querySelector(this.errorMessageToast) as HTMLElement).click();
      }
    });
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
      RewardRuleStatus: ruleStatus,
      extensions: [
        { name: RewardRuleConstant.USERNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.loggedinusername },
        { name: RewardRuleConstant.DOMAINNAME, type: RewardRuleConstant.STRINGTYPE, value: environment.domainname },
        { name: RewardRuleConstant.RuleUpdateStatus, type: RewardRuleConstant.STRINGTYPE, value: ruleStatus }
      ]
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
          this.router.navigate(['/rewardrulelist']);
        },
        error: (err: any) => {
          if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
            this.authService.signout();
          }
          else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
            if (err.error.errors?.length > 0) {
              this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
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
        this.router.navigate(['/rewardrulelist']);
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

  async refreshEditResponse() {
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

        if (this.editResponseData.reward.rewardType == RewardRuleConstant.BUCKETEARNING) {
          this.loadPreviewForBucketEarning();
        }
        
      }
    };

    return runAsync();
  }

  getBucketViewList() {
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=BucketView`;
    this.rewardRuleService.GetEnrollmentOtherConfiguration(urlname).subscribe({
      next: (response: any) => {
        if (response?.result?.single?.baseBucketViewList?.length > 0) {
          this.bucketViewList = response.result.single.baseBucketViewList;
          var accountType = this.bucketViewList.find(x => x.bucketViewDisplayName == this.periodicAwardData.accountName)?.accountType;
          this.periodicAwardText = this.rewardruleHelper.getPreviewTextForPeriodicAward(this.periodicAwardData, accountType);
        }
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
      }
    });
  }
}
