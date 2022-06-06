using Entity;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Ati.Buckets.Models.BO;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// Interface IPlayerDAL
    /// </summary>
    public interface IPlayerDAL
    {
        /// <summary>
        /// Determines whether [is temporary player] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is temporary player] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool IsTempPlayer(long playerID);

        /// <summary>
        /// Players the donot contact.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        bool PlayerDonotContact(long playerID);

        /// <summary>
        /// Players the deceased.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        bool PlayerDeceased(long playerID);

        /// <summary>
        /// Players the archived.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        bool PlayerArchived(long playerID);

        /// <summary>
        /// Determines whether [has scheduled tours] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [has scheduled tours] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool HasScheduledTours(long playerID);

        /// <summary>
        /// Determines whether [is player pin locked] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player pin locked] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool IsPlayerPinLocked(long playerID);

        /// <summary>
        /// Gets the player hotel is advance booking available.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        bool GetPlayerHotel_IsAdvanceBookingAvailable(long playerID, long propertyID);

        /// <summary>
        /// Players the bad profile details.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        DataSet PlayerBadProfileDetails(long playerID);

        /// <summary>
        /// Gets the player hotel is player in house.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        bool GetPlayerHotel_IsPlayerInHouse(long playerID, long propertyID);

        /// <summary>
        /// Gets the player flag ld details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        DataSet GetPlayerFlagLDDetails(long playerId, long PropertyID);

        /// <summary>
        /// Gets the player flag participant type details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        CorporateRewardInfo GetPlayerFlagParticipantTypeDetails(long playerId, long propertyID);

        /// <summary>
        /// Gets the player hotel is logged in.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        bool GetPlayerHotel_IsLoggedIN(long playerID, long propertyID);

        /// <summary>
        /// Gets the universal player identifier by card number.
        /// </summary>
        /// <param name="cardNumber">The card number.</param>
        /// <returns></returns>
        string GetUniversalPlayerIDByCardNumber(string cardNumber);

        /// <summary>
        /// Gets the non adjust player tier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        DataSet GetNonAdjustPlayerTier(long playerID);

        /// <summary>
        /// Gets the synchronize property played.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        DataSet GetSyncPropertyPlayed(long playerID);

        /// <summary>
        /// Gets the synchronize property by property identifier list.
        /// </summary>
        /// <param name="PropertyIdList">The property identifier list.</param>
        /// <returns></returns>
        DataSet GetSyncPropertyByPropertyIdList(string PropertyIdList);

        List<Ati.Buckets.Models.BO.TripConfiguration.Property> GetAvailablePropertiesForPropertyGroups(short interfaceId);
        List<LoyaltyInterface> GetLoyaltyInterfaces();
        /// <summary>
        /// Adjusts the tier.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="tierPoint">The tier point.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <param name="propCode">The property code.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        long AdjustTier(String UvplayerID, decimal tierPoint, string strUserName, string propCode, string userId, string authorizerID = null);

        /// <summary>
        /// Adjusts the player tier.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="tierID">The tier identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="locktypeID">The locktype identifier.</param>
        /// <param name="txtdate">The txtdate.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <param name="propCode">The property code.</param>
        /// <returns></returns>
        DataSet AdjustPlayerTier(long playerID, long tierID, long reasonID, long locktypeID, DateTime? txtdate, string strUserName, long? sourcePropertyID, string userId, string authorizerID, string propCode = null);

        /// <summary>
        /// Synchronizes the player.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="propertyList">The property list.</param>
        /// <returns></returns>
        DataSet SyncPlayer(string UvplayerID, string propertyList, long? sessionUserId);

        /// <summary>
        /// Enrolls the player property.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        int EnrollPlayerProperty(string UvplayerID, int PropertyID, string user);

        /// <summary>
        /// Gets the type of the address.
        /// </summary>
        /// <param name="ln_PlayerId">The ln player identifier.</param>
        /// <returns></returns>
        DataSet GetAddressType(long ln_PlayerId);
        /// <param name="inputPlayerData">The input player data.</param>
        /// <param name="failedPlayers">The failed players.</param>
        /// <returns>List&lt;PlayerInfo&gt;.</returns>
        List<PlayerInfo> GetAssociatedPlayers(List<PlayerInfo> inputPlayerData, List<PlayerInfo> failedPlayers, long playerId, bool dapOverride);

        /// <summary>
        /// Converts to eleven digit playerid.
        /// </summary>
        /// <param name="defaultPropId">The default property identifier.</param>
        /// <param name="uvPlayerId">The uv player identifier.</param>
        /// <returns></returns>
        string ConvertToElevenDigitPlayerId(long defaultPropId, string uvPlayerId);

        /// <summary>
        /// Atis the outbound add deceased message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        DataSet ATIOutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate);

        /// <summary>
        /// Ballies the outbound add deceased message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        DataSet BALLYOutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate);

        /// <summary>
        /// Atis the outbound remove deceased message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        DataSet ATIOutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate);

        /// <summary>
        /// Ballies the outbound remove deceased message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        DataSet BALLYOutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate);

        /// <summary>
        /// Gets the other player properties.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="SysSupportedName">Name of the system supported.</param>
        /// <returns></returns>
        List<long> GetOtherPlayerProperties(long? PropertyID = null, long? PlayerID = null, string SysSupportedName = null);

        KioskUrl GetKioskUrl(string userName, string domainName);

        /// <summary>
        /// Gets the Player ID Recovery Verified Flag.
        /// </summary>
        /// <param name="Playerid">The id of player</param>
        /// <returns>An integer value indicating whether the player is newly recovered one or not <c>0<c>player is recovered; <c>1<c>otherwise</c></returns>
        bool GetPlayerRecoveryIDVerifiedFlag(long playerID);

        /// <summary>
        /// Updates the Player ID Recovery Verified Flag.
        /// </summary>
        /// <param name="Playerid">The id of player</param>
        /// <param name="userID">The id of user performing the action</param>
        bool UpdatePlayerArchivingRecoverIDVerifiedFlag(long Playerid, string userID);
    }
}
