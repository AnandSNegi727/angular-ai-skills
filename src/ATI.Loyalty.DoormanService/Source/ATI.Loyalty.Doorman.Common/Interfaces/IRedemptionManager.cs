using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Common.Interfaces
{
    public interface IRedemptionManager
    {
        RedeemResponse RedeemDoormanEntry(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest, string corpProp);
        Int64? VoidDoormanEntry(AdjustmentRequests adjustmentRequest, string corpProp);
    }
}
