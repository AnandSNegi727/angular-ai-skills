using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HALo.SideCar.Business.Interface
{
    public interface IPlayerManager
    {
        long AdjustPlayerTier(long playerID, long tierID, long? reasonID, long? locktypeID, DateTime? txtdate, string strUserName, long? sourcePropertyID, string userId, string authorizerID, string propCode = null);
    }
}
