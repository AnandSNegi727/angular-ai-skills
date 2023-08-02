using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Business.DAL;
using ATI.Loyalty.Lite.Business.DAL.Interfaces;
using ATI.Loyalty.Lite.Business.Interface;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;

namespace ATI.Loyalty.Lite.Business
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

        public List<PlayerGroupParticipationFlags> GetPlayerGroupParticipationFlags(long playerId, DateTime todayDate, bool active)
        {
            return _playerDal.GetPlayerGroupParticipationFlags(playerId, todayDate, active);
        }

        public PlayerValid IsPlayerValid(long? PlayerId, string UniversalPlayerId)
        {
            return _playerDal.usp_playerValid_sel(PlayerId, UniversalPlayerId);
        }
    }
}
