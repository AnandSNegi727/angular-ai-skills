using ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.WebApp.Entity
{
    public class BucketEarningMultiplierExt: BucketEarningMultiplier
    {
        public string MultiplierText { get; set; }
        public long RuleID { get; set; }
        public string RewardRuleStatusName { get; set; }
    }
}
