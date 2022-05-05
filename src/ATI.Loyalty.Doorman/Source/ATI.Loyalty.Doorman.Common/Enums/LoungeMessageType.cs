using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HA.HALo.Lounge.Common.Enums
{
    public enum LoungeMessageType
    {
        AccountFrozen = 1,
        DontAllowPatron = 2,
        PlayerNotInvited = 3,
        DailyLimitReached = 4,
        SingleTransactionLimitReached = 5,
        FailedToRedeem = 6,
        PlayerNotFound = 7,
        PlayerNotQualified = 8,
        PlayerBlackListed = 9
    }
}
