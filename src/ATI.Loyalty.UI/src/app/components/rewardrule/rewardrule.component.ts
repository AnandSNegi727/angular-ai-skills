import { Component, ElementRef, ViewChild } from '@angular/core';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';
import { Reward, RewardRule } from '../../models/rewardrule';
import { MultiplierscreenComponent } from '../multiplierscreen/multiplierscreen.component';
import { RewardruleformComponent } from '../rewardruleform/rewardruleform.component';
import { RewardRuleEligibilityComponent } from '../reward-rule-eligibility/reward-rule-eligibility.component';
import { RewardrulepreviewComponent } from '../rewardrulepreview/rewardrulepreview.component';
import { RewardRuleCriteriaComponent } from '../reward-rule-criteria/reward-rule-criteria.component';
@Component({
  selector: 'app-rewardrule',
  templateUrl: './rewardrule.component.html',
  styleUrls: ['./rewardrule.component.css'],
  providers: [RewardRuleHelper],
})
export class RewardruleComponent {

  buildRulePermission: boolean;
    steps = [
    { title: 'OVERVIEW & SCHEDULE' ,componentKey : 'rewardruleoverview'},
    { title: 'PLAYER ELIGIBILITY', componentKey:'eligibility' },
    { title: 'CRITERIA' , componentKey:'criteria'},
    { title: 'REWARDS',componentKey:'multiplier' },
    { title: 'PREVIEW', componentKey:'previewrewardrule'}
  ];
  currentStep = 0;
  clickableSteps = true;
  showSelectedStepContent = true;
  componentToShow: string = "rewardruleoverview";
  clickedSteps : number[] = [0];
  lastDirtyStep : number = 0;
  completedSteps : number[]=[];
  
@ViewChild('overviewComp') overviewComponent: RewardruleformComponent;
@ViewChild('eligibilityComp') eligibilityComponent: RewardRuleEligibilityComponent;
@ViewChild('criteriaComp') criteriaComponent: RewardRuleCriteriaComponent;
@ViewChild('multiplierComp') multiplierComponent: MultiplierscreenComponent;
@ViewChild('previewComp') previewComponent: RewardrulepreviewComponent;
@ViewChild('stepperWrapper', { static: true }) stepperWrapper!: ElementRef;

ngAfterViewInit() {
  //this.attachClickListenersToSteps();
}

  pendingStepIndex: number = -1;

  rewardRuleData: RewardRule = {} as RewardRule;
  constructor(public rewardruleHelper: RewardRuleHelper) {
  }

  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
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
getStepIndexFromComponent(component: any): number {
  if (component === this.overviewComponent) return 0;
  if (component === this.eligibilityComponent) return 1;
  if (component === this.criteriaComponent) return 2;
  if (component === this.multiplierComponent) return 3;
  if (component === this.previewComponent) return 4;
  return -1;
}

onStepClicked(index: number) {
  console.log("jhfiuerhgieurhg;n")
  if (index > this.lastDirtyStep) return;

  const currentComponentRef = this.getComponentForStep(this.currentStep);

  if (index < this.currentStep && currentComponentRef?.checkDirtyAndConfirmNavigation) {
    this.pendingStepIndex = index;
    const canNavigateImmediately = currentComponentRef.checkDirtyAndConfirmNavigation();

        if (canNavigateImmediately) {
          this.navigateToStep(index);
        }
    }
    else 
    {
      this.navigateToStep(index);
    }
}

onChildSavedAfterPopup(componentName: string, event: { saved: boolean, isvalid?: string }) {
  console.log(`${componentName} saved after popup confirmation`);
  const stepOrder = ['rewardruleoverview', 'eligibility', 'criteria', 'multiplier', 'previewrewardrule'];
if (!event.saved && event.isvalid === 'invalid') {
      this.currentStep = stepOrder.indexOf(componentName);
      this.navigateToStep(this.currentStep)
    return;
  }
  if(!event.saved)
  {
    this.componentToShow =this.steps[this.pendingStepIndex].componentKey;
    this.currentStep = this.pendingStepIndex;
    return

  }
  if (this.pendingStepIndex !== -1) {
    if (!this.completedSteps.includes(this.currentStep)) {
        this.completedSteps.push(this.currentStep);
      }
        this.navigateToStep(this.pendingStepIndex);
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
  if (index > this.lastDirtyStep) {
    this.lastDirtyStep = index;
  }
}


 onSaveChildComponent(componantName: string, value: RewardRule) {
  if (!this.completedSteps.includes(this.currentStep)) {
    this.completedSteps.push(this.currentStep);
  }

  this.rewardRuleData = value;

  if (componantName === "rewardruleoverview") {
    this.navigateToStep(1);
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
  this.lastDirtyStep = nextStep;
}

backFromCurrent(componentName: string, value: any) {
  const stepOrder = ['rewardruleoverview', 'eligibility', 'criteria', 'multiplier', 'previewrewardrule'];

const targetIndex = this.pendingStepIndex !== -1 
  ? this.pendingStepIndex
  : this.currentStep - 1;

  this.currentStep = targetIndex;
  this.componentToShow = stepOrder[targetIndex];

  if (value === false) {
    const currentIndex = stepOrder.indexOf(componentName);

    const indexInCompleted = this.completedSteps.indexOf(currentIndex);
    if (indexInCompleted !== -1) {
      this.completedSteps.splice(indexInCompleted, 1);
    }
  }
}


}
