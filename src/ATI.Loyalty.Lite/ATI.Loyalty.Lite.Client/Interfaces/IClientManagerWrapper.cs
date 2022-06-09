using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using ATI.Loyalty.Lite.Entity;
namespace ATI.Loyalty.Lite.Client.Interfaces
{
    public interface IClientManagerWrapper
    {
        /// <summary>
        /// Logs the event.
        /// </summary>
        /// <param name="logLevel">The log level.</param>
        /// <param name="description">The description.</param>
        void LogEvent(LogLevel logLevel, string description);

        /// <summary>
        /// Gets the player hosts by player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        List<PlayerHost> GetPlayerHostsByPlayerId(long playerId);

        /// <summary>
        /// Saving Player's primary host per host type
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="userId"></param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="playerHosts"></param>
        /// <returns></returns>
        long PlayerHostDetailPrimaryUpdate(long playerId, string userId, long? sourcePropertyID, List<PlayerHost> playerHosts);

        /// <summary>
        /// Gets the hotel stay.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        List<HotelStay> GetHotelStay(long playerID);

        /// <summary>
        /// Loads the process.
        /// </summary>
        void LoadProcess();

        /// <summary>
        /// Searches the player.
        /// </summary>
        /// <param name="Player">The player.</param>
        /// <returns></returns>
        List<PlayerSearch> SearchPlayer(PlayerInfo Player);

        /// <summary>
        /// Gets the account detail information.
        /// </summary>
        /// <value>
        /// The account detail information.
        /// </value>
        AccountDetailsInfo AccountDetailInfo { get; }

        /// <summary>
        /// Gets the point transaction details.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        List<PointDetailInfo> GetPointTransactionDetails(long playerID);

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
        bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag, string Comments);
        /// <summary>
        /// Gets the secondary user authorization configuration.
        /// </summary>
        /// <returns></returns>
        bool getSecondaryUserAuthorizationConfig();
        /// <summary>
        /// Gets the secondary user authorization reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        List<ReasonCodeInfo> getSecondaryUserAuthorizationReasonCodes(long OverrideTypeId);
    }
}
