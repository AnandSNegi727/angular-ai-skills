import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { RewardRuleConstant } from '../shared/constants/rewardRuleConstant';

export const queryParamGuard: CanActivateFn = (route) => {
  const router = inject(Router);

  const queryParams = route.queryParams;

  const groupAndReward = queryParams[RewardRuleConstant.GROUPANDREWARDS];
  const ruleId = queryParams[RewardRuleConstant.RULEID];
  const ruleStatus = queryParams[RewardRuleConstant.RULESTATUS];

  const validStatuses = [
    RewardRuleConstant.DRAFT,
    RewardRuleConstant.INACTIVE,
    RewardRuleConstant.AWAITINGAPPROVAL
  ];

  // ✅ BASE CASE (VERY IMPORTANT)
  if (!groupAndReward && !ruleId && !ruleStatus) {
    return true;
  }

  const isListPage =
    groupAndReward === RewardRuleConstant.MULTIPLIERRULES &&
    !ruleId &&
    !ruleStatus;

  const isRulePage =
    groupAndReward === RewardRuleConstant.MULTIPLIERRULE &&
    !!ruleId &&
    !ruleStatus;

  const isRulePageWithStatus =
    groupAndReward === RewardRuleConstant.MULTIPLIERRULE &&
    !!ruleId &&
    validStatuses.includes(ruleStatus);

  if (isListPage || isRulePage || isRulePageWithStatus) {
    return true;
  }

  return router.parseUrl('/PageNotFound');
};
