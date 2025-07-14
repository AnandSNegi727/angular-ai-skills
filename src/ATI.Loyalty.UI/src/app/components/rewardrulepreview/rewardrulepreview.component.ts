import { Component, EventEmitter, Input, OnInit, Output, ViewEncapsulation } from '@angular/core';
import { PlayerEligibility, Reward, RewardRule, RewardRuleResponse } from '../../models/rewardrule';
import { environment } from '../../../environments/environment';
import { RewardruleService } from '../../services/rewardrule.service';
import { DatePipe } from '@angular/common';
import { catchError, lastValueFrom, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { AuthService } from '@aristocrat/components/auth';
import { HttpErrorResponse } from '@angular/common/http';
import { ExternalService } from 'src/app/services/external.service';
import { RewardRuleConstant } from 'src/app/shared/constants/rewardRuleConstant';

@Component({
  selector: 'app-rewardrulepreview',
  templateUrl: './rewardrulepreview.component.html',
  styleUrls: ['./rewardrulepreview.component.css'],
  providers: [DatePipe],
  encapsulation: ViewEncapsulation.None
})
export class RewardrulepreviewComponent implements OnInit {
  maxlength: number = 3;
  @Input() rewardRuleData: RewardRule = {} as RewardRule;
  @Output() saveOverview = new EventEmitter<RewardRule>();
  @Output() backEligibility = new EventEmitter<void>();
  criteriaData: any[] = [];
  snackbarConfig = {
    type: "success",
    message: "Reward rule updated successfully !!!",
    buttonText: "",
    hideAfter: 4000,
    horizontalPosition: "center",
    verticalPosition: "top"
  };
  errorSnackbarConfig = {
    type: "error",
    message: "Something went wrong.",
    buttonText: "",
    hideAfter: 0,
    horizontalPosition: "center",
    verticalPosition: "top"
  };
  previewerewardruledata: any;
  constructor(private router: Router, private rewardRuleService: RewardruleService,
     public authService: AuthService, private externalService: ExternalService) {
  }
  ngOnInit() {
    this.getPreviewRewardRuleData();
  }
  submitForm() {
    // TODO: Implement form submission logic
    this.updatePlayerStatusInPreview(this.rewardRuleData.playerEligibility?.playerEligibilityCriterias, false, false);
  }
  async getPreviewRewardRuleData() {    
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}/preview`;    
    const responsedata = this.externalService.GetAllData(urlname);
    const getallResponse = await lastValueFrom(responsedata).catch((error: HttpErrorResponse) => { error.status === ErrorStatusCode.UNAUTHORIZEDSTATUSCODE ? this.authService.signout() : null; });
    if (getallResponse.result.single != undefined) {
      const metadata = getallResponse.result.single;
      this.previewerewardruledata = metadata; this.previewerewardruledata.criterias.forEach((element: any) => {
        if (element.criteriaComponentName === RewardRuleConstant.REWARDRULERatingType) {          
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 1 });
          });
        }
        if (element.criteriaComponentName === RewardRuleConstant.REWARDRULEGamingActivity) {          
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 2 });
          });
        }
        if (element.criteriaComponentName == RewardRuleConstant.REWARDRULEFinancialSpendBehavior) {
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 3 });
          });
        }

        if (element.criteriaComponentName == RewardRuleConstant.REWARDRULERetailAndTransportationActivity) {
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 4 });
          });
        }

        if (element.criteriaComponentName == RewardRuleConstant.REWARDRULEPropertyAndLocationBasedTargeting) {
          element.criteria.forEach((element1: any) => {
            this.criteriaData.push({ criterianame: element1.criteriaName, criteriavalue: element1.criteriaValue, sortorder: 5 });
          });
        }

      });
    }
    this.criteriaData.sort((a, b) => a.sortorder - b.sortorder)
  } 
  backFromPreviewRewardRule() {
    this.backEligibility.emit();
  }
  cancelFromPreviewRewardRule() {
    this.router.navigate(['/rewardrulelist']);
  }
  updatePlayerStatusInPreview(data: string[], isFromCancelButton: boolean = false, isFromBackButton: boolean = false) {
    var rewardRuleObj: RewardRule = {} as RewardRule;
    rewardRuleObj = this.rewardRuleData;
    var playerEligibilityObj: PlayerEligibility = {} as PlayerEligibility;
    playerEligibilityObj.playerEligibilityCriterias = data;
    rewardRuleObj.playerEligibility = playerEligibilityObj;
    rewardRuleObj.reward = {} as Reward;
    let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${this.rewardRuleData.ruleId}`;
    this.rewardRuleService.putRewardRule(urlname, rewardRuleObj).pipe(
      catchError((error) => {
        return throwError(() => error);
      })
    ).subscribe({
      next: (res: RewardRuleResponse) => {
        this.saveOverview.emit(res?.result?.single[0]?.right);
        (document.querySelector('#save-previewrewardrule-snackbar-wrapper button') as HTMLElement).click();
      },
      error: (err: any) => {
        if (err.status == ErrorStatusCode.UNAUTHORIZEDSTATUSCODE) {
          this.authService.signout();
        }
        else if (err.status == ErrorStatusCode.BADREQUESTSTATUSCODE) {
          if (err.error.errors?.length > 0) {
            this.errorSnackbarConfig.message = err.error.errors[0].detail;
          }
        }
        (document.querySelector('#error-previewrewardrule-snackbar-wrapper button') as HTMLElement).click();
      }
    });
  }
}
