using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.Lounge.Common.Entity;

namespace HA.HALo.Lounge.Common.Interfaces
{
    public interface IPlayerInfoManager
    {
        PlayerInfoResponse GetPlayerInfo(string universalPlayerID, long loungeID, string LoggedInUser = null);

        PlayerInfoResponse GetGuestInfo(string primaryUPlayerID, string guestUPlayerID, long loungeID);

        long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
        string StrOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed, long? overrideTypeId);

         bool VoidTrip(long tripNumber, long? TransactionID);

        bool DenyLoungeTrip(DeniedLoungeTrip trip);

        bool DenyLoungeTrip(long? loungeId, long? playerId, string reason, string createdBy);
    }
}
