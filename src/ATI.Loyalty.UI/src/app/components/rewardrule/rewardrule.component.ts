import { Component } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';
import { RewardRule } from '../../models/rewardrule';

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
  constructor(public rewardruleHelper: RewardRuleHelper, public authService: AuthService) {
  }

  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
  }

  onSaveFromRewardRuleOverview(value: RewardRule) {
    this.componentToShow = "eligibility";
    this.rewardRuleData = value;
  }
  onBackFromEligibility() {
    this.componentToShow = "rewardruleoverview";
  }
}
