using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Common.Interfaces
{
    public interface IPlayerInfoManager
    {
        PlayerInfoResponse GetPlayerInfo(string universalPlayerID, long doormanID, string corpProp, string LoggedInUser = null);

        PlayerInfoResponse GetGuestInfo(string primaryUPlayerID, string guestUPlayerID, long doormanID, string corpProp);

        long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
        string StrOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed, long? overrideTypeId);

         bool VoidTrip(long tripNumber, long? TransactionID);

        bool DenyDoormanTrip(DeniedDoormanTrip trip);

        bool DenyDoormanTrip(long? doormanId, long? playerId, string reason, string createdBy);
    }
}
