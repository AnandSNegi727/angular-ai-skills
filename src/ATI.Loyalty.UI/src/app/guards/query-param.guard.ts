import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { RewardRuleConstant } from "../shared/constants/rewardRuleConstant";

export const queryParamGuard: CanActivateFn = (route) => {

  const router = inject(Router);

  const queryParams = route.queryParams;
  const keys = Object.keys(queryParams);

  // Normal URL (no query params)
  if (keys.length === 0) {
    return true;
  }

  const groupAndReward =
    queryParams[RewardRuleConstant.GROUPANDREWARDS];

  // Valid flow
  if (
    keys.includes(RewardRuleConstant.GROUPANDREWARDS) &&
    groupAndReward === RewardRuleConstant.MULTIPLIERRULES
  ) {
    return true;
  }

  // Anything else = invalid
  return router.parseUrl('/PageNotFound');
};
