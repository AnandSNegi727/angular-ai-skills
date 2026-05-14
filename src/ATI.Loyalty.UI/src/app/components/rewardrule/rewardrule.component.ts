import { ChangeDetectorRef, Component, ElementRef, ViewChild } from '@angular/core';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';
import { Reward, RewardRule } from '../../models/rewardrule';
import { MultiplierscreenComponent } from '../multiplierscreen/multiplierscreen.component';
import { RewardruleformComponent } from '../rewardruleform/rewardruleform.component';
import { RewardRuleEligibilityComponent } from '../reward-rule-eligibility/reward-rule-eligibility.component';
import { RewardrulepreviewComponent } from '../rewardrulepreview/rewardrulepreview.component';
import { RewardRuleCriteriaComponent } from '../reward-rule-criteria/reward-rule-criteria.component';
import { RewardruleService } from 'src/app/services/rewardrule.service';
import { RewardRuleConstant } from '../../shared/constants/rewardRuleConstant';
import { environment } from '../../../environments/environment';
import { ErrorStatusCode } from '../../shared/constants/errorStatusCode';
import { AuthService } from '@aristocrat/components/auth';
@Component({
  selector: 'app-rewardrule',
  templateUrl: './rewardrule.component.html',
  styleUrls: ['./rewardrule.component.css'],
  providers: [RewardRuleHelper],
})
export class RewardruleComponent {

  buildRulePermission: boolean;
  steps = [
    { title: 'OVERVIEW & SCHEDULE', componentKey: 'rewardruleoverview' },
    { title: 'PLAYER ELIGIBILITY', componentKey: 'eligibility' },
    { title: 'CRITERIA', componentKey: 'criteria' },
    { title: 'REWARDS', componentKey: 'multiplier' },
    { title: 'PREVIEW', componentKey: 'previewrewardrule' }
  ];
  currentStep = 0;
  clickableSteps = true;
  showSelectedStepContent = true;
  componentToShow: string = "rewardruleoverview";
  clickedSteps: number[] = [0];
  lastDirtyStep: number = 0;
  completedSteps: number[] = [];

  @ViewChild('overviewComp') overviewComponent: RewardruleformComponent;
  @ViewChild('eligibilityComp') eligibilityComponent: RewardRuleEligibilityComponent;
  @ViewChild('criteriaComp') criteriaComponent: RewardRuleCriteriaComponent;
  @ViewChild('multiplierComp') multiplierComponent: MultiplierscreenComponent;
  @ViewChild('previewComp') previewComponent: RewardrulepreviewComponent;
  ngAfterViewInit() {
  }

  pendingStepIndex: number = -1;

  rewardRuleData: RewardRule = {} as RewardRule;
  constructor(public rewardruleHelper: RewardRuleHelper, public authService: AuthService, private cdr: ChangeDetectorRef, private rewardRuleService: RewardruleService) {
  }

  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
    if (this.isEditModeEnable()) {
      let ruleid: number;
      let ruleDetails: any;
      let rulestatus: string;
      ruleDetails = JSON.parse(this.rewardRuleService.getRewardRuleEditDataFromLocalStorage([RewardRuleConstant.EDITMODE, RewardRuleConstant.COPY]));
      ruleid = ruleDetails.ruleId;
      rulestatus = ruleDetails.ruleStatus;
      console.log(ruleDetails);

      let urlname: string = `${environment.web_api_url}${environment.web_marketingapi_url}rewardrule/${ruleid}`;
      this.rewardRuleService.getRewardRuleById(urlname).subscribe({
        next: (response: any) => {
          let responseData = response.result.single;
          var ruleData: RewardRule = responseData;
          ruleData = responseData;
          this.rewardruleHelper.completedSteps = [0];
          if (ruleData?.playerEligibility != null) {
            this.rewardruleHelper.completedSteps = [0, 1];
          }
          if (ruleData?.criteria != null) {
            this.rewardruleHelper.completedSteps = [0, 1, 2];
          }
          if (ruleData?.reward?.rewardType != null) {
            this.rewardruleHelper.completedSteps = [0, 1, 2, 3, 4];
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

  isEditModeEnable(): boolean {
    return this.rewardRuleService.isEditOrCopyModeEnable();
  }



  getComponentForStep(stepIndex: number): any {
    switch (stepIndex) {
      case 0: return this.overviewComponent;
      case 1: return this.eligibilityComponent;
      case 2: return this.criteriaComponent;
      case 3: return this.multiplierComponent;
      case 4: return this.previewComponent;
      default: return null;
    }
  }

  onStepClicked(index: number) {
    const currentComponentRef = this.getComponentForStep(this.currentStep);

    if (currentComponentRef?.checkDirtyAndConfirmNavigation) {
      this.pendingStepIndex = index;
      const canNavigateImmediately = currentComponentRef.checkDirtyAndConfirmNavigation();

      if (canNavigateImmediately) {
        this.navigateToStep(index);
      }
      else {
        this.currentStep = index
      }
    }
    else {
      this.pendingStepIndex = index;
      this.navigateToStep(index);
    }
  }


  onChildSavedAfterPopup(componentName: string, event: { saved: boolean, isvalid?: string }) {
    const stepOrder = ['rewardruleoverview', 'eligibility', 'criteria', 'multiplier', 'previewrewardrule'];
    this.currentStep = stepOrder.indexOf(componentName);
    if (!event.saved && event.isvalid === 'invalid') {
      this.currentStep = stepOrder.indexOf(componentName);
      this.navigateToStep(this.currentStep)
      return;
    }
    if (!event.saved) {
      this.componentToShow = this.steps[this.currentStep].componentKey;
      this.currentStep = this.currentStep
      return

    }
    if (event.saved) {
      if (!this.rewardruleHelper.completedSteps.includes(this.currentStep)) {
        this.rewardruleHelper.completedSteps.push(this.currentStep);
        if (componentName == 'multiplier') {
          this.rewardruleHelper.completedSteps.push(this.currentStep + 1);
        }
      }
    }

  }


  onStepConfirmNavigation(canNavigate: boolean) {
    if (canNavigate && this.pendingStepIndex !== -1) {
      this.navigateToStep(this.pendingStepIndex);
      this.pendingStepIndex = -1;
    }
  }


  navigateToStep(index: number) {
    this.currentStep = index;
    this.componentToShow = this.steps[index].componentKey;
  }


  onSaveChildComponent(componantName: string, value: RewardRule) {
    if (!this.rewardruleHelper.completedSteps.includes(this.currentStep)) {
      this.rewardruleHelper.completedSteps.push(this.currentStep);
      if (componantName == 'multiplier') {
        this.rewardruleHelper.completedSteps.push(this.currentStep + 1);
      }
    }
    this.rewardRuleData = value;

    let navigstep: any = 1;

    if (this.currentStep == 0 && this.pendingStepIndex >0 && this.isEditModeEnable()) {
      navigstep = this.pendingStepIndex;
    }

    if (componantName === "rewardruleoverview") {
      this.navigateToStep(navigstep);
    } else if (componantName === "eligibility") {
      this.navigateToStep(2);
    } else if (componantName === "criteria") {
      this.navigateToStep(3);
    } else if (componantName === "multiplier") {
      this.navigateToStep(4);
    }

    this.onStepCompleted();
  }

  onStepCompleted() {
    const nextStep = this.currentStep;
    if (!this.clickedSteps.includes(nextStep)) {
      this.clickedSteps.push(nextStep);
    }
  }

  backFromCurrent(componentName: string, value: any) {
    const stepOrder = ['rewardruleoverview', 'eligibility', 'criteria', 'multiplier', 'previewrewardrule'];
    let targetIndex = this.pendingStepIndex !== -1
      ? this.pendingStepIndex
      : this.currentStep - 1;


    let extractvalue:any=value.backCall;

    let stepperProcess:boolean=value.stepperClick;

    if (value.rewardData != undefined) {
      this.rewardRuleData = value.rewardData;
    }

    if (stepperProcess == undefined && (extractvalue || componentName == 'previewrewardrule')) {
      const index = stepOrder.indexOf(componentName);
      targetIndex = index - 1;
    } 

    this.currentStep = targetIndex;
    this.componentToShow = stepOrder[targetIndex];
  }
}
