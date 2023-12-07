using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class BucketType : BaseResponse
    {
        public string BucketTypeName { get; set; }
        public string BucketDisplayName { get; set; }
    }

    public enum BucketTypes
    {
        TierPoints = 1,
        CashbackPoints = 2,
        Comps = 3,
        DeferredCashback = 4,
        ChoiceCredits = 5,
        GrazieGiftPoints = 6
    }
}
