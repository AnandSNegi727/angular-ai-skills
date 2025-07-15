import { Component } from '@angular/core';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';
import { Reward, RewardRule } from '../../models/rewardrule';

@Component({
  selector: 'app-rewardrule',
  templateUrl: './rewardrule.component.html',
  styleUrls: ['./rewardrule.component.css'],
  providers: [RewardRuleHelper],
})
export class RewardruleComponent {

  buildRulePermission: boolean;
  componentToShow: string = "rewardruleoverview";
  rewardRuleData: RewardRule = {} as RewardRule;
  constructor(public rewardruleHelper: RewardRuleHelper) {
  }

  ngOnInit() {
    console.log("componentToShow:", this.componentToShow);
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
  }

  onSaveChildComponent(componantName: string, value: RewardRule) {
    if (componantName === "rewardruleoverview") {
      this.componentToShow = "eligibility";
      this.rewardRuleData = value;
    } else if (componantName == "eligibility") {
      this.componentToShow = "criteria";
      this.rewardRuleData = value;
    } else if (componantName == "criteria") {
      this.componentToShow = "multiplier";
      this.rewardRuleData = value;
    } else if (componantName == "multiplier") {
    }
  }

  backFromCurrent(componantName: string, value: any) {
    if (componantName == "eligibility") {
      this.componentToShow = "rewardruleoverview";
    } else if (componantName == "criteria") {
      this.componentToShow = "eligibility";
    } else if (componantName == "multiplier") {
      this.componentToShow = "criteria";
    }
  }
}
