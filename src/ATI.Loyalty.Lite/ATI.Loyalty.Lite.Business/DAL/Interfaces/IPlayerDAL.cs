using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Business.DAL.Interfaces
{
    public interface IPlayerDAL
    {
        long AdjustPlayerTier(long playerID, long tierID, long? reasonID, long? locktypeID, DateTime? txtdate, string strUserName, long? sourcePropertyID, string userId, string authorizerID, string propCode = null);
        List<PlayerGroupParticipationFlags> GetPlayerGroupParticipationFlags(long playerId, DateTime todayDate, bool active);
        PlayerValid usp_playerValid_sel(long? PlayerId, string UniversalPlayerId);        
    }
}
