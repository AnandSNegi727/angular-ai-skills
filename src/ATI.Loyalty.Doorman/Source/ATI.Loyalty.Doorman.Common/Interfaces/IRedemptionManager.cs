using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.Lounge.Common.Entity;

namespace HA.HALo.Lounge.Common.Interfaces
{
    public interface IRedemptionManager
    {
        RedeemResponse RedeemLoungeEntry(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest);
        Int64? VoidLoungeEntry(AdjustmentRequests adjustmentRequest);
    }
}
