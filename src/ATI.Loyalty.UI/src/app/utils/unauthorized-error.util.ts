import { RewardRuleConstant } from '../shared/constants/rewardRuleConstant';

const closeTabInstruction = ' Please close this tab and try again.';

export function getUnauthorizedErrorMessage(error: any): string {
  const detail = error?.error?.errors?.length > 0
    ? error.error.errors[0].detail
    : RewardRuleConstant.GENERICERRORMESSAGE;

  return `${detail}${closeTabInstruction}`;
}
