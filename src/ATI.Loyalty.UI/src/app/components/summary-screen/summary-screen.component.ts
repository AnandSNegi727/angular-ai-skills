import { Component, HostListener, Input, ViewEncapsulation } from '@angular/core';
import { PeriodicAward, Reward, RewardRule } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { AuthService } from '@aristocrat/components/auth';
import { ExternalService } from 'src/app/services/external.service';
import { RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';

@Component({
  selector: 'app-summary-screen',
  templateUrl: './summary-screen.component.html',
  styleUrl: './summary-screen.component.css',
  providers: [RewardRuleHelper],
  encapsulation: ViewEncapsulation.None
})
export class SummaryScreenComponent {
  @Input() rewardRuleData: RewardRule = {} as RewardRule;

  criteriaData: any[] = [];
  restrictionResult: any[] = [];
  modifiedRestrictionResult: any[] = [];
  snackbarConfig: any;
  errorSnackbarConfig: any;
  previewerewardruledata: any;
  previewMultiplierData: any;
  previewMultiplierTierData: any[];
  disabledsubmitaction: boolean = false;
  showLoader: boolean = false;
  saveMessageToast: string = '#save-previewrewardrule-snackbar-wrapper button';
  errorMessageToast: string = '#error-previewrewardrule-snackbar-wrapper button';
  actualProperty: string;
  modifiedProperty: string;
  windowWidth: number;
  propertylength: number;
  restrictionLength: number = 2;
  criteriaValueKeyValuePair: { [key: string]: [string, string] } = {};
  desktopWidth: number = 1900;
  defaultDesktopMaxLength: number = 110;
  defaultOtherScreenMaxLength: number = 60;
  cancelPopupModelConfig: IPopUpDialogData;
  splitter: any[] = [];
  meetEligibilityonditionText: string = '';
  meetCriteriaConditionText: string = '';
  meetallconditionsText: string = 'Meet all conditions';
  meetanyconditionsText: string = 'Meet any of the following conditions';
  bucketEarnigRewardData: Reward;
  plainTextbucketearning: string | undefined = undefined;
  RewardsData: Reward = {} as Reward;
  periodicAwardData: PeriodicAward = {} as PeriodicAward;
  periodicAwardText: string = "";
  /**
   * Constructor for the RewardrulepreviewComponent.
   * @param router - The Angular Router for navigation.
   * @param rewardRuleService - Service to handle reward rule operations.
   * @param authService - Service to handle authentication operations.
   * @param externalService - Service to handle external API calls.
   * @param rewardruleHelper - Helper service for reward rule related operations.
   */
  constructor(private rewardRuleService: RewardruleService,
    public authService: AuthService, private externalService: ExternalService,private rewardruleHelper: RewardRuleHelper) {
  }
  /**
   * Initializes the component and sets up any necessary data or state.
   */
  ngOnInit() {
    this.plainTextbucketearning = undefined;
    this.previewMultiplierData = undefined;
    this.previewMultiplierTierData = [];
    this.bucketEarnigRewardData = {} as Reward;
    this.getPreviewRewardRuleData();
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

  getPreviewRewardRuleData() {
   this.showLoader = true;
   this.bucketEarnigRewardData.bucketEarningReward=this.rewardRuleData.reward.bucketEarningReward
    let urlname: string = `${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}/preview`;
    this.externalService.GetAllData(urlname).subscribe({
      next: (response: any) => {
        let responseData = response.result.single;
        this.criteriaValueKeyValuePair = {};
        this.criteriaData = [];
        this.restrictionResult = [];
        this.meetEligibilityonditionText = '';
        this.meetCriteriaConditionText = '';
        this.plainTextbucketearning = undefined;
        if (this.rewardRuleData.playerEligibility?.meetsAllConditions) {
          this.meetEligibilityonditionText = this.meetallconditionsText;
        }
        else {
          this.meetEligibilityonditionText = this.meetanyconditionsText;
        }
        if (this.rewardRuleData.criteria?.meetsAllConditions) {
          this.meetCriteriaConditionText = this.meetallconditionsText;
        }
        else {
          this.meetCriteriaConditionText = this.meetanyconditionsText;
        }
        this.previewerewardruledata = responseData;

        this.modifiedProperty = this.actualProperty = '';
        this.actualProperty = this.previewerewardruledata.overviewSchedule.properties;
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
                let modifiedValue: string = element1.criteriaValue;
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

          this.previewerewardruledata.playerEligibilities.forEach((element: any) => {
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
        else if (this.bucketEarnigRewardData != null && this.bucketEarnigRewardData != undefined && this.bucketEarnigRewardData.bucketEarningReward != undefined
          && this.bucketEarnigRewardData.bucketEarningReward != null && !this.bucketEarnigRewardData.bucketEarningReward.isCustomFormula) {          
          let rewardRuleHelperInstance: RewardRuleHelper = new RewardRuleHelper();
          let marketingMetaDataUrl: string = `${environment.web_marketingapi_url}metadata?user=${environment.loggedinusername}&domain=${environment.domainname}&$search=BucketView`;
          this.externalService.GetAllData(marketingMetaDataUrl).subscribe({
            next: (response: any) => {
              let getallResponse = response;
              if (getallResponse.result.single != undefined) {

                let bucketView = getallResponse.result.single.baseBucketViewList.filter((x: any) => x.bucketViewDisplayName === this.rewardRuleData.reward.bucketEarningReward.accountName)

                if (bucketView.length > 0) {
                  if (bucketView[0].currencySymbol == null) {
                    this.rewardRuleData.reward.bucketEarningReward.currencySymbol = RewardRuleConstant.POINT;
                  }
                  else {
                    this.rewardRuleData.reward.bucketEarningReward.currencySymbol = bucketView[0].currencySymbol;
                  }
                }
                this.rewardRuleData.reward.bucketEarningReward.varibaleDisplayName = this.rewardruleHelper.formatTags(this.rewardRuleData.reward.bucketEarningReward.variableName)
                if (this.rewardRuleData.reward.bucketEarningReward.excluding != null)
                  this.rewardRuleData.reward.bucketEarningReward.excludeDisplayNameList = this.rewardruleHelper.formatTags(this.rewardRuleData.reward.bucketEarningReward.excluding).split(',');
                let earningPlainText = rewardRuleHelperInstance.getBucketEarningRewardPlainText(this.rewardRuleData);
                this.plainTextbucketearning = earningPlainText.replace(/\s+/g, ' ').trim();
              }
            },
            error: (err: any) => {
              this.showLoader = false;
              if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
                this.authService.signout();
              }
            }
          });         
          
        }
        else if (this.bucketEarnigRewardData != null && this.bucketEarnigRewardData != undefined && this.bucketEarnigRewardData.bucketEarningReward != undefined
          && this.bucketEarnigRewardData.bucketEarningReward != null && this.bucketEarnigRewardData.bucketEarningReward.isCustomFormula) {
          this.plainTextbucketearning = this.bucketEarnigRewardData.bucketEarningReward.customFormula.trim();
          this.rewardRuleService.setTempData(null);
        }

        this.RewardsData = responseData?.rewards;

        this.periodicAwardText = "";
        var result = "";
        if (this.RewardsData?.periodicAward != null && this.RewardsData?.periodicAward != undefined) {
          this.periodicAwardData = this.RewardsData?.periodicAward;
          if (this.periodicAwardData.isBucketEarningFixed) {
            result = `Player gets <span class='bold-text'>${this.periodicAwardData.amount}</span> dollars of periodic award in
            <span class='bold-text'>${this.periodicAwardData.accountName}</span> bucket with threshold <span class='bold-text'>${this.periodicAwardData.threshold}</span>`
          } else {
            result = `Player gets <span class='bold-text'>${this.periodicAwardData.amount}</span> times periodic award multiplier in
            <span class='bold-text'>${this.periodicAwardData.accountName}</span> bucket with threshold <span class='bold-text'>${this.periodicAwardData.threshold}</span>`
          }
          if (this.periodicAwardData.maxCountPerPeriod > 0) {
            result += ` and max award count per day is <span class='bold-text'>${this.periodicAwardData.maxCountPerRuleForEachPlayer}</span>`
          }
          if (this.periodicAwardData.maxCountPerRuleForEachPlayer > 0) {
            result += ` and max award count per promotion is <span class='bold-text'>${this.periodicAwardData.maxCountPerPeriod}</span>`
          }
          this.periodicAwardText = result + '.';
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

  viewAllProperties() {
    this.modifiedProperty = this.actualProperty;
  }

  viewAllRestriction() {
    this.modifiedRestrictionResult = this.restrictionResult;
    this.restrictionResult = [];
  }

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

}
