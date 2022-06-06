using HALo.SideCar.Business.DAL;
using ATI.Loyalty.Lite.Business.DAL.Interfaces;
using HALo.SideCar.Business.Interface;
using System;

namespace HALo.SideCar.Business
{
    public class PlayerManager : IPlayerManager
    {
        IPlayerDAL _playerDal;

        public PlayerManager()
        {
            this._playerDal = new PlayerDAL();
        }

        public long AdjustPlayerTier(long playerID, long tierID, long? reasonID, long? locktypeID, DateTime? txtdate, string strUserName, long? sourcePropertyID, string userId, string authorizerID, string propCode = null)
        {
            return _playerDal.AdjustPlayerTier(playerID, tierID, reasonID, locktypeID, txtdate, strUserName, sourcePropertyID, userId, authorizerID, propCode);
        }
    }
}
