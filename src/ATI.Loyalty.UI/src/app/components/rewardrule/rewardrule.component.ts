import { Component } from '@angular/core';
import { AuthService } from '@aristocrat/components/auth';
import { RewardRuleHelper } from '../../helpers/RewardRuleHelper';
import { Configuiconstant } from '../../shared/constants/Configuiconstant';

@Component({
  selector: 'app-rewardrule',
  templateUrl: './rewardrule.component.html',
  styleUrls: ['./rewardrule.component.css'],
  providers: [RewardRuleHelper],
})
export class RewardruleComponent {
  buildRulePermission: boolean;
  componentToShow: string = "rewardruleoverview";
  constructor(public rewardruleHelper: RewardRuleHelper, public authService: AuthService) {
  }

  ngOnInit() {
    this.buildRulePermission = this.rewardruleHelper.isPermissionExist(Configuiconstant.BUILDRULES);
  }

  onSaveFromRewardRuleOverview() {
    console.log("i ma here");
    this.componentToShow = "eligibility";
  }
  onBackFromEligibility() {
    this.componentToShow = "rewardruleoverview";
  }
}
