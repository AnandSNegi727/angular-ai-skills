import { Component, HostListener, Input, ViewEncapsulation } from '@angular/core';
import { BucketEarningReward, PeriodicAward, PreviewRewardRuleResponse, PreviewRewardRuleSingle, Reward, RewardRule } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { AuthService } from '@aristocrat/components/auth';
import { ExternalService } from 'src/app/services/external.service';
import { RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { IPopUpDialogData } from '@aristocrat/components/organisms/modal-dialog';
import { lastValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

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
  previewerewardruledata: PreviewRewardRuleSingle = {} as PreviewRewardRuleSingle;
  shouldShowScheduleBlock: boolean = false;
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
  meetallconditionsText: string = 'Meets all conditions';
  meetanyconditionsText: string = 'Meets any of the following conditions';
  bucketEarnigRewardData: Reward;
  plainTextbucketearning: string | undefined = undefined;
  //RewardsData: Reward = {} as Reward;
  periodicAwardData: PeriodicAward = {} as PeriodicAward;
  periodicAwardText: string = "";
  bucketViewList: any[] = [];
  groupAndRewardEarningName: string | undefined = undefined;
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
    //this.getPreviewRewardRuleData();
    this.loadPreviewData(this.rewardRuleData.ruleId);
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

  formatTags(input: string): string {
    return input
      .split(',') // Split by comma to get individual tags
      .map(tag => tag.replace(/^@/, '') // Remove '@' from start
        .replace(/([a-z])([A-Z])/g, '$1 $2')) // Add space in camel case
      .join(', '); // Join back with comma and space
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
          && !this.previewerewardruledata.isGroupAndRewardEarningRule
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
               // this.getRewardRuleStatus(this.previewerewardruledata?.overviewSchedule?.ruleName, ruleid);
                this.getPreviewRewardRuleData();

              },
              error: (err: any) => {
                this.showLoader = false;
                if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
                  this.authService.signout();
                }
              }
            });
          }
        } else {
         // this.getRewardRuleStatus(this.previewerewardruledata?.overviewSchedule?.ruleName, ruleid);
          this.getPreviewRewardRuleData();
        }
        this.showLoader = false;
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
        else {
          this.showLoader = false;
          this.errorSnackbarConfig.message = RewardRuleConstant.GENERICERRORMESSAGE;
          (document.querySelector(this.errorMessageToast) as HTMLElement).click();
        }
      }
    });
  }

  getPreviewRewardRuleData() {
    this.criteriaValueKeyValuePair = {};
    this.criteriaData = [];
    this.restrictionResult = [];
    this.meetEligibilityonditionText = '';
    this.meetCriteriaConditionText = '';
    this.plainTextbucketearning = undefined;
    if (this.previewerewardruledata.meetAnyPreAction != null) {
      if (this.previewerewardruledata.meetAnyPreAction) {
        this.meetEligibilityonditionText = this.meetallconditionsText;
      } else {
        this.meetEligibilityonditionText = this.meetanyconditionsText;
      }
    }
    if (this.previewerewardruledata.meetAnyRuleFormula != null) {
      if (this.previewerewardruledata.meetAnyRuleFormula) {
        this.meetCriteriaConditionText = this.meetallconditionsText;
      } else {
        this.meetCriteriaConditionText = this.meetanyconditionsText;
      }
    }

    this.modifiedProperty = this.actualProperty = '';
    this.actualProperty = this.previewerewardruledata.overviewSchedule.properties;
    this.modifiedProperty = this.previewerewardruledata.isGroupAndRewardEarningRule? RewardRuleConstant.ALLPROPERTIES:this.actualProperty;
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

    this.groupAndRewardEarningName = '';
    if (this.previewerewardruledata != undefined && this.previewerewardruledata != null && this.previewerewardruledata.isGroupAndRewardEarningRule) {
      this.groupAndRewardEarningName = 'Group And Reward Earning'
      this.plainTextbucketearning = 'This rule grabs active group matrix';
    }
else if (this.previewerewardruledata != undefined && this.previewerewardruledata != null && this.previewerewardruledata.rewards != undefined
      && this.previewerewardruledata.rewards != null && this.previewerewardruledata.rewards.rewardType===RewardRuleConstant.MULTIPLIER) {
      this.previewMultiplierData = this.previewerewardruledata.rewards.multiplier.multiplierPlainText

      if (this.isMultiplierTierEarningValid(this.previewerewardruledata.rewards.multiplier.multiplierTierEarning)) {
        this.previewMultiplierTierData = this.previewerewardruledata.rewards.multiplier.multiplierTierEarning;
      }
    }
    else if (this.previewerewardruledata?.rewards != null && this.previewerewardruledata?.rewards != undefined && this.previewerewardruledata.rewards.rewardType===RewardRuleConstant.BUCKETEARNING
       && !this.previewerewardruledata?.rewards.bucketEarning.isCustomFormula) {
      let rewardRuleHelperInstance: RewardRuleHelper = new RewardRuleHelper();
        this.groupAndRewardEarningName=RewardRuleConstant.BUCKETEARNING;
      if (this.previewerewardruledata.rewards.rewardType == RewardRuleConstant.BUCKETEARNING && this.previewerewardruledata.rewards.bucketEarning.excluding != null && this.previewerewardruledata.rewards.bucketEarning.excluding.length > 0) {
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
        this.groupAndRewardEarningName=RewardRuleConstant.BUCKETEARNING;
      this.plainTextbucketearning = this.previewerewardruledata?.rewards?.bucketEarning.customFormula.trim();
    }
    if (this.previewerewardruledata?.rewards?.periodicAward != null && this.previewerewardruledata.rewards.rewardType===RewardRuleConstant.PERIODICAWARD) {
      this.periodicAwardData = this.previewerewardruledata?.rewards?.periodicAward;
      this.getBucketViewList();
    }
    this.showLoader = false;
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
          this.authService.signout();
        }
      }
    });
  }

  getCriteriaByEligibilityName(name: string): any {
    if (this.criteriaValueKeyValuePair[name]?.length > 0) {
      return this.criteriaValueKeyValuePair[name][1];
    }
  }
}
