using ATI.Loyalty.Lite.Client.Interfaces;
using System;
using System.Collections.Generic;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.BusinessLogics
{
    /// <summary>
    /// Client Manager Wrapper
    /// </summary>
    /// <seealso cref="ATI.Loyalty.Lite.Client.Interfaces.IClientManagerWrapper" />
    public class ClientManagerWrapper : IClientManagerWrapper
    {
        #region Variable Declaration
        private readonly ClientManager _clientManager = null;
        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientManagerWrapper"/> class.
        /// </summary>
        public ClientManagerWrapper()
        {
            _clientManager = new ClientManager();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Gets the player hosts by player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<PlayerHost> GetPlayerHostsByPlayerId(long playerId)
        {
            return _clientManager.GetPlayerHostsByPlayerId(playerId);
        }

        /// <summary>
        /// Saving Player's primary host per host type
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="userId"></param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="playerHosts"></param>
        /// <returns></returns>
        public long PlayerHostDetailPrimaryUpdate(long playerId, string userId, long? sourcePropertyID, List<PlayerHost> playerHosts)
        {
            return _clientManager.PlayerHostDetail_Primary_Update(playerId, userId, sourcePropertyID, playerHosts);
        }

        /// <summary>
        /// Gets the hotel stay.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<HotelStay> GetHotelStay(long playerID)
        {
            return _clientManager.GetHotelStay(playerID);
        }

        /// <summary>
        /// Loads the process.
        /// </summary>
        public void LoadProcess()
        {
            _clientManager.LoadProcess();
        }

        /// <summary>
        /// Logs the event.
        /// </summary>
        /// <param name="logLevel">The log level.</param>
        /// <param name="description">The description.</param>
        public void LogEvent(LogLevel logLevel, string description)
        {
            ClientManager.logEvent(logLevel, description);
        }

        /// <summary>
        /// Searches the player.
        /// </summary>
        /// <param name="Player">The player.</param>
        /// <returns></returns>
        public List<PlayerSearch> SearchPlayer(PlayerInfo Player)
        {
            return _clientManager.searchPlayer(Player);
        }

        /// <summary>
        /// Gets the point transaction details.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<PointDetailInfo> GetPointTransactionDetails(long playerID)
        {
            return _clientManager.GetPointTransactionDetails(playerID);
        }

        /// <summary>
        /// The account detail information
        /// </summary>
        private AccountDetailsInfo _accountDetailInfo;

        /// <summary>
        /// Gets the account detail information.
        /// </summary>
        /// <value>
        /// The account detail information.
        /// </value>
        public AccountDetailsInfo AccountDetailInfo
        {
            get { return ClientManager.AccountDetails; }
            set { _accountDetailInfo = value; }
        }

        /// <summary>
        /// Inserts the player access log.
        /// </summary>
        /// <param name="LogDateTime">The log date time.</param>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="AccountStatus">The account status.</param>
        /// <param name="FailedAttemptFlag">if set to <c>true</c> [failed attempt flag].</param>
        /// <param name="Comments">The comments.</param>
        /// <returns></returns>
        public bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag, string Comments)
        {
            return _clientManager.insertPlayerAccessLog(LogDateTime, UniversalPlayerID, UserName, PropertyID, AccountStatus, FailedAttemptFlag, Comments);
        }

        /// <summary>
        /// Gets the secondary user authorization configuration.
        /// </summary>
        /// <returns></returns>
        public bool getSecondaryUserAuthorizationConfig()
        {
            return _clientManager.getSecondaryUserAuthorizationConfig();
        }

        /// <summary>
        /// Gets the secondary user authorization reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public List<ReasonCodeInfo> getSecondaryUserAuthorizationReasonCodes(long OverrideTypeId)
        {
            return _clientManager.getSecondaryUserAuthorizationReasonCodes(OverrideTypeId);
        }
        #endregion
    }
}
