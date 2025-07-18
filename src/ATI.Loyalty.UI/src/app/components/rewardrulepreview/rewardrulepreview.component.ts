import { Component, EventEmitter, HostListener, Input, OnInit, Output, SimpleChanges, ViewEncapsulation } from '@angular/core';
import { RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { AuthService } from '@aristocrat/components/auth';
import { ExternalService } from 'src/app/services/external.service';
import { RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';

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
  @Output() backPreviewRewardrule = new EventEmitter<void>();
  criteriaData: any[] = [];
  restrictionResult: any[] = [];
  modifiedRestrictionResult: any[] = [];
  snackbarConfig:any;
  errorSnackbarConfig:any; 
  previewerewardruledata: any;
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
  ngOnInit() {       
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
      if (this.rewardRuleData != undefined && this.rewardRuleData.reward != undefined &&
        this.rewardRuleData.reward != null &&
        this.rewardRuleData.reward.multiPlierReward != undefined &&
        this.rewardRuleData.reward.multiPlierReward != null &&
        this.rewardRuleData.ruleId != undefined) {
        this.snackbarConfig=this.rewardruleHelper.getDefaultSuccessSnabarConfig(RewardRuleConstant.REWARDRULECREATEDMESSAGE,4000);
        this.errorSnackbarConfig = this.rewardruleHelper.getDefaultErrorSnabarConfig(RewardRuleConstant.GENERICERRORMESSAGE,0);
        this.getRewardRuleStatus();
        this.getPreviewRewardRuleData();
      }
    }
  }
  /**
   * Fetches the reward rule status based on the current reward rule data.   
   */
  getRewardRuleStatus() {
    let urlname: string = `${environment.web_api_url}${environment.web_backendeapi_url}rewardrule?$search=rulename=${this.rewardRuleData.ruleName},RewardRuleStatusNames=draft,active,inactive,awaiting approval,IsTopPaginationConfigRequired=false&$top=100&$skip=0`;
    this.externalService.GetAllData(urlname).subscribe({
      next: (response: any) => {
        let d1 = response?.result?.single[0]?.right;
        const filteredById: any = d1.filter((item: any) => item.ruleId === this.rewardRuleData.ruleId);
        if (filteredById.ruleStatus === RewardRuleConstant.DRAFT || filteredById.ruleStatus == RewardRuleConstant.INACTIVE) {
          this.disabledsubmitaction = true;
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
  getPreviewRewardRuleData() {
    this.showLoader = true;
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}/preview`;  
    this.externalService.GetAllData(urlname).subscribe({
      next: (response: any) => {
        let responseData = response.result.single;
        this.criteriaValueKeyValuePair={};
        this.criteriaData = [];
        this.restrictionResult=[];       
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
        this.showLoader = false;
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
      }
    });
  }

  /**
   * Updates the player status in preview based on the provided data.
   * @param data - The status to update the player eligibility (e.g., 'draft', 'approval').
   */

  updatePlayerStatusInPreview(data: string) {
    var rewardRuleObj: RewardRule = {} as RewardRule;
    rewardRuleObj = this.rewardRuleData;
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
    if (data === RewardRuleConstant.DRAFT.toLowerCase()) {
      //Call update rule API
      this.updateRewardRule(urlname, rewardRuleObj);
    }
    else if (data === RewardRuleConstant.APPROVEDSTATE.toLowerCase()) {
      //Call update status API
      this.UpdateRewardRuleStatus(rewardRuleObj, urlname);
    }
  }
  viewAllProperties() {
    this.modifiedProperty = this.actualProperty;
  }
  viewAllRestriction() {
    this.modifiedRestrictionResult = this.restrictionResult;
  }
   /**
   * Navigates back to the eligibility page.
   */
  backFromPreviewRewardRule() {
    this.backPreviewRewardrule.emit();
  }
  /**
   * Navigates back to the reward rule list.
   */
  cancelFromPreviewRewardRule() {
    this.router.navigate(['/rewardrulelist']);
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
  private UpdateRewardRuleStatus(rewardRuleObj: RewardRule, urlname: string) {
    let RuleStatus: any[] = [{
      ruleid: rewardRuleObj.ruleId,
      RewardRuleStatus: RewardRuleConstant.AWAITINGAPPROVAL
    }];
    this.showLoader = true;    
    urlname=`${environment.web_api_url}${environment.web_marketingapi_url}rewardrule`;
    this.rewardRuleService.UpdateRewardRuleStatus(urlname, RuleStatus)
      .pipe(
        catchError((error) => {
          this.showLoader = false;
          return throwError(() => error);
        })
      ).subscribe({
        next: (res: any) => {
          (document.querySelector(this.saveMessageToast) as HTMLElement).click();
          this.showLoader = false;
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
   * Updates the reward rule with the provided URL and reward rule object.
   * @param urlname - The URL to update the reward rule.
   * @param rewardRuleObj - The reward rule object to update.
   */
  private updateRewardRule(urlname: string, rewardRuleObj: any): void {
    this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
      catchError(error => throwError(() => error))
    ).subscribe({
      next: this.handleSuccess,
      error: this.handleError
    });
  }
  // Helper functions for error handling and UI actions
  private handleSuccess = (res: RewardRuleResponse) => {
    this.savePreviewRewardrule.emit(res?.result?.single[0]?.right);
    (document.querySelector(this.saveMessageToast) as HTMLElement).click();
  };
  private handleError = (err: any) => {
    if (err.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
      this.authService.signout();
    } else if (err.status === ErrorStatusCode.BADREQUESTSTATUSCODE) {
      if (err.error.errors?.length > 0) {
        this.errorSnackbarConfig.message = err.error.errors[0].detail;
      }
    }
    (document.querySelector(this.errorMessageToast) as HTMLElement).click();
  };  
}
