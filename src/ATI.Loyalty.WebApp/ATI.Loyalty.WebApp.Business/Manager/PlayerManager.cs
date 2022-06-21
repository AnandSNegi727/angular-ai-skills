using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.BusinessObjects.DataStore;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Entity;
using Shared = ATI.Loyalty.Common.Shared;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using BusinessObjects =  Ati.Buckets.Models.BO;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// Class PlayerManager.
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IPlayerManager" />
    public class PlayerManager : IPlayerManager
    {
        #region private variables

        /// <summary>
        /// The trans station
        /// </summary>
        private const string TRANS_STATION = "Oasis Loyalty";
        /// <summary>
        /// The first element
        /// </summary>
        private const Int32 FirstElement = 0;
        /// <summary>
        /// The deceased
        /// </summary>
        private const string DECEASED = "Deceased";
        /// <summary>
        /// The bally
        /// </summary>
        private const string BALLY = "BALLY";
        /// <summary>
        /// The ati
        /// </summary>
        private const string ATI = "ATI";
        /// <summary>
        /// The player dal
        /// </summary>
        private readonly IPlayerDAL _playerDal = null;
        /// <summary>
        /// The balance dal
        /// </summary>
        private readonly IBalanceDAL _balanceDAL = null;
        /// <summary>
        /// The universal dal
        /// </summary>
        private readonly PennUnivDBDB _universalDAL = null;

        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ExpirationRulesBucketManager"/> class.
        /// </summary>
        public PlayerManager()
        {
            _playerDal = new PlayerDAL();
            _balanceDAL = new BalanceDAL(Shared.GlobalConstants.LOYALTYCONNSTRING);
            _universalDAL = new PennUnivDBDB();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpirationRulesBucketManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public PlayerManager(IPlayerDAL dbop, IBalanceDAL balanceDal)
        {
            _playerDal = dbop;
            _balanceDAL = balanceDal;
        }
        #endregion

        #region Constructors        
        /// <summary>
        /// Initializes a new instance of the <see cref="PlayerManager"/> class.
        /// </summary>


        /// <summary>
        /// Initializes a new instance of the <see cref="PlayerManager"/> class.
        /// </summary>
        /// <param name="playerDal">The player dal.</param>
        public PlayerManager(IPlayerDAL playerDal)
        {
            _playerDal = playerDal;
        }
        #endregion

        /// <summary>
        /// Gets the player deatils.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <param name="addressID">The address identifier.</param>
        /// <returns></returns>
        public List<PlayerDetailsInfo> GetPlayerDeatils(string str_UniversalPlayerID, int addressID)
        {
            PlayerDetailsInfo objPlayerDetailsInfo = new PlayerDetailsInfo();
            List<PlayerDetailsInfo> lstPlayerDetailsInfo = new List<PlayerDetailsInfo>();

            PlayerDAL ObjPlayerInfo = new PlayerDAL();
            List<PlayerInfo> lstPlayerInfo = new List<PlayerInfo>();
            List<PlayerInfo> lstPlayerAddrInfo = new List<PlayerInfo>();
            List<PlayerInfo> lstPlayerPhoneInfo = new List<PlayerInfo>();
            List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
            List<PlayerInfo> lstPlayerEmailInfo = new List<PlayerInfo>();

            lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID);
            lstPlayerAddrInfo = PlayerDAL.getPlayerAddressByAdressID(str_UniversalPlayerID, addressID);
            lstPlayerPhoneInfo = PlayerDAL.getPlayerPhoneInfo(str_UniversalPlayerID);
            lstPlayerTierInfo = PlayerDAL.getPlayerTierInfo(str_UniversalPlayerID);
            //lstPlayerEmailInfo = PlayerDAL.GetAllEmailInfo(str_UniversalPlayerID);

            objPlayerDetailsInfo.PlayerInfo = lstPlayerInfo;
            objPlayerDetailsInfo.PlayerAddrInfo = lstPlayerAddrInfo;
            objPlayerDetailsInfo.PlayerPhoneInfo = lstPlayerPhoneInfo;
            objPlayerDetailsInfo.PlayerTierInfo = lstPlayerTierInfo;
            objPlayerDetailsInfo.PlayerEmailInfo = lstPlayerEmailInfo;
            lstPlayerDetailsInfo.Add(objPlayerDetailsInfo);

            return lstPlayerDetailsInfo;

        }

        /// <summary>
        /// Players the exists.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <param name="ViewDiscreet">if set to <c>true</c> [view discreet].</param>
        /// <returns></returns>
        public long PlayerExists(string str_UniversalPlayerID, bool ViewDiscreet = true,bool isArchivedAccount=false)
        {
            PlayerDAL ObjPlayerInfo = new PlayerDAL();
            List<PlayerInfo> lstPlayerInfo = new List<PlayerInfo>();
            lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID, isArchivedAccount);
            if (lstPlayerInfo.Count > 0)
                if (ViewDiscreet || !lstPlayerInfo[0].IsDiscreet)
                    return lstPlayerInfo[0].PlayerProfileId;
                else
                    return 0;
            else
                return 0;
        }

        /// <summary>
        /// Gets the universal player identifier by card number.
        /// </summary>
        /// <param name="cardNumber">The card number.</param>
        /// <returns></returns>
        public string GetUniversalPlayerIDByCardNumber(string cardNumber)
        {
            return _playerDal.GetUniversalPlayerIDByCardNumber(cardNumber);
        }

        public string USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreCard(string ExternalID)
        {
            return PlayerDAL.USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreCard(ExternalID);
        }

        /// <summary>
        /// Gets the Player ID Recovery Verified Flag.
        /// </summary>
        /// <param name="Playerid">The id of player</param>
        /// <returns>An integer value indicating whether the player is newly recovered one or not <c>0<c>player is recovered; <c>1<c>otherwise</c></returns>
        public bool GetPlayerRecoveryIDVerifiedFlag(long playerID)
        {
            return _playerDal.GetPlayerRecoveryIDVerifiedFlag(playerID);
        }

        /// <summary>
        /// Gets the Player ID Recovery Verified Flag.
        /// </summary>
        /// <param name="Playerid">The id of player</param>
        /// <param name="userID">The id of user performing the action</param>
        /// <returns>An integer value indicating whether the player is newly recovered one or not <c>0<c>player is recovered; <c>1<c>otherwise</c></returns>
        public bool UpdatePlayerArchivingRecoverIDVerifiedFlag(long playerID, string userID)
        {
            return _playerDal.UpdatePlayerArchivingRecoverIDVerifiedFlag(playerID,userID);
        }

        /// <summary>
        /// Gets the type of the address.
        /// </summary>
        /// <param name="ln_PlayerId">The ln player identifier.</param>
        /// <returns></returns>
        public DataSet GetAddressType(long ln_PlayerId)
        {
            return _playerDal.GetAddressType(ln_PlayerId);
        }

        /// <summary>
        /// Enrolls the player property.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        public int EnrollPlayerProperty(string UvplayerID, int PropertyID, string user)
        {
            return _playerDal.EnrollPlayerProperty(UvplayerID, PropertyID, user);
        }

        /// <summary>
        /// Gets the non adjust player tier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetNonAdjustPlayerTier(long PlayerID)
        {
            return _playerDal.GetNonAdjustPlayerTier(PlayerID);
        }

        /// <summary>
        /// Gets the synchronize property played.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetSyncPropertyPlayed(long PlayerID)
        {
            return _playerDal.GetSyncPropertyPlayed(PlayerID);
        }

        /// <summary>
        /// Gets the synchronize property by property identifier list.
        /// </summary>
        /// <param name="PropertyIdList">The property identifier list.</param>
        /// <returns></returns>
        public DataSet GetSyncPropertyByPropertyIdList(string PropertyIdList)
        {
            return _playerDal.GetSyncPropertyByPropertyIdList(PropertyIdList);
        }

        public List<Ati.Buckets.Models.BO.TripConfiguration.Property> GetAvailablePropertiesForPropertyGroups(short interfaceId)
        {
            return _playerDal.GetAvailablePropertiesForPropertyGroups(interfaceId);
        }

        public List<BusinessObjects.LoyaltyInterface> GetLoyaltyInterfaces()
        {
            return _playerDal.GetLoyaltyInterfaces();
        }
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
        public long AdjustTier(string UvplayerID, decimal tierPoint, string strUserName, string propCode, string userId, string authorizerID = null)
        {
            return _playerDal.AdjustTier(UvplayerID, tierPoint, strUserName, propCode, userId, authorizerID);
        }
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
        public DataSet AdjustPlayerTier(long playerID, long tierID, long reasonID, long locktypeID, DateTime? txtdate, string strUserName, long? sourcePropertyID, string userId, string authorizerID, string propCode = null)
        {
            return _playerDal.AdjustPlayerTier(playerID, tierID, reasonID, locktypeID, txtdate, strUserName, sourcePropertyID, userId, authorizerID, propCode);
        }

        /// <summary>
        /// Synchronizes the player.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="propertyList">The property list.</param>
        /// <returns></returns>
        public DataSet SyncPlayer(string UvplayerID, string propertyList, long? sessionUserId)
        {
            return _playerDal.SyncPlayer(UvplayerID, propertyList, sessionUserId);
        }

        /// <summary>
        /// Users the action audit insert.
        /// </summary>
        /// <param name="comment">The comment.</param>
        /// <param name="user">The user.</param>
        /// <param name="EntityName">Name of the entity.</param>
        public void UserActionAuditInsert(string comment, string user, string EntityName)
        {
            PlayerDAL.UserActionAuditInsert(comment, user, EntityName);
        }
            
        /// <summary>
        /// Updates the prize redemption detail.
        /// </summary>
        /// <param name="prizeRedemptionDetailID">The prize redemption detail identifier.</param>
        /// <param name="prizeRedemptionID">The prize redemption identifier.</param>
        /// <param name="prizeId">The prize identifier.</param>
        /// <param name="prizeSplit">The prize split.</param>
        /// <param name="redemptionAmount">The redemption amount.</param>
        /// <param name="bucketTypeID">The bucket type identifier.</param>
        /// <param name="address1">The address1.</param>
        /// <param name="address2">The address2.</param>
        /// <param name="address3">The address3.</param>
        /// <param name="city">The city.</param>
        /// <param name="state">The state.</param>
        /// <param name="postalCode">The postal code.</param>
        /// <param name="country">The country.</param>
        /// <param name="phoneNumber">The phone number.</param>
        /// <param name="email">The email.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="createdDate">The created date.</param>
        /// <param name="updatedby">The updatedby.</param>
        /// <param name="updatedDate">The updated date.</param>
        /// <param name="adjustmentID">The adjustment identifier.</param>
        /// <param name="isRedeemAdjustmentIDUpdate">if set to <c>true</c> [is redeem adjustment identifier update].</param>
        public void UpdatePrizeRedemptionDetail(long? prizeRedemptionDetailID = null, long? prizeRedemptionID = null, long? prizeId = null, bool? prizeSplit = null, decimal? redemptionAmount = null, long? bucketTypeID = null, string address1 = null, string address2 = null, string address3 = null, string city = null, string state = null, string postalCode = null, string country = null, string phoneNumber = null, string email = null, string createdBy = null, DateTime? createdDate = null, string updatedby = null, DateTime? updatedDate = null, long? adjustmentID = null, bool isRedeemAdjustmentIDUpdate = false)
        {
            _balanceDAL.UpdatePrizeRedemptionDetail(prizeRedemptionDetailID, prizeRedemptionID, prizeId, prizeSplit, redemptionAmount, bucketTypeID, address1, address2, address3, city, state, postalCode, country, phoneNumber, email, createdBy, createdDate, updatedby, updatedDate, adjustmentID, isRedeemAdjustmentIDUpdate);
        }

        #region Adjust Player Tier

        /// <summary>
        /// Gets the adjust player tier lookup.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetAdjustPlayerTierLookup(long playerID)
        {
            return PlayerDAL.GetAdjustPlayerTierLookup(playerID);
        }

        /// <summary>
        /// Gets the tier reason lookup.
        /// </summary>
        /// <returns></returns>
        public DataSet GetTierReasonLookup()
        {
            return PlayerDAL.GetTierReasonLookup();
        }

        /// <summary>
        /// Gets the override reasons.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public DataSet GetOverrideReasons(long? OverrideTypeId)
        {
            return PlayerDAL.GetOverrideReasons(OverrideTypeId);
        }

        /// <summary>
        /// Gets the tier lock type lookup.
        /// </summary>
        /// <returns></returns>
        public DataSet GetTierLockTypeLookup()
        {
            return PlayerDAL.GetTierLockTypeLookup();
        }

        /// <summary>
        /// Gets the first tier gift.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetFirstTierGift(long playerID)
        {
            return PlayerDAL.GetFirstTierGift(playerID);
        }

        #endregion

        #region Link, Unlink Player

        /// <summary>
        /// Gets the link reason lookup.
        /// </summary>
        /// <returns></returns>
        public DataSet GetLinkReasonLookup()
        {
            return PlayerDAL.GetLinkReasonLookup();
        }

        /// <summary>
        /// Gets the linked player.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetLinkedPlayer(long playerID)
        {
            return PlayerDAL.GetLinkedPlayer(playerID);
        }

        /// <summary>
        /// Lookups the linked player.
        /// </summary>
        /// <param name="universalplayerID">The universalplayer identifier.</param>
        /// <returns></returns>
        public DataSet LookupLinkedPlayer(string universalplayerID)
        {
            return PlayerDAL.LookupLinkedPlayer(universalplayerID);
        }

        /// <summary>
        /// Updates the linked player.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="linkedplayerID">The linkedplayer identifier.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PlayerLinkTypeId">The player link type identifier.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <param name="str_sourcePropertyID">The string source property identifier.</param>
        /// <param name="str_userId">The string user identifier.</param>
        /// <param name="str_authorizerID">The string authorizer identifier.</param>
        /// <returns></returns>
        public DataSet UpdateLinkedPlayer(long playerID, long linkedplayerID, bool active, long PlayerLinkTypeId, string strUserName, long str_sourcePropertyID, string str_userId, string str_authorizerID)
        {
            return PlayerDAL.UpdateLinkedPlayer(playerID, linkedplayerID, active, PlayerLinkTypeId, strUserName, str_sourcePropertyID, str_userId, str_authorizerID);
        }
        /// <summary>
        /// Process tier of player
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="propertyId"></param>
        /// <param name="bucketId"></param>
        /// <param name="isDemoteOnRecalc"></param>
        public void ProcessTierEvaluation(long playerId, long propertyId, int bucketId, bool isDemoteOnRecalc)
        {
            PlayerDAL.ProcessTierEvaluation(playerId, propertyId, bucketId, isDemoteOnRecalc);
        }

        /// <summary>
        /// Verifies the player linking.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="linkedplayerID">The linkedplayer identifier.</param>
        /// <param name="PlayerLinkType">Type of the player link.</param>
        /// <returns></returns>
        public DataSet VerifyPlayerLinking(long playerID, long linkedplayerID, long PlayerLinkType)
        {
            return PlayerDAL.VerifyPlayerLinking(playerID, linkedplayerID, PlayerLinkType);
        }

        #endregion

        /// <summary>
        /// Gets the player choice credit spend history.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public List<ChoiceCreditSpendHistory> GetPlayerChoiceCreditSpendHistory(long PlayerID)
        {
            return PlayerDAL.GetPlayerChoiceCreditSpendHistory(PlayerID);
        }

        /// <summary>
        /// Determines whether [is player checked in hotel] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player checked in hotel] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerCheckedInHotel(long PlayerID, string groupList)
        {
            return PlayerDAL.GetPlayerHotel_IsCheckedIN(PlayerID, groupList);
        }

        /// <summary>
        /// Determines whether [Get Player Wallet Account Info] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [Get Player Wallet Account Info] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool GetPlayer_WalletAccountInfo(long PlayerID)
        {
            return PlayerDAL.IsPlayerAccountWallet(PlayerID);
        }

        /// <summary>
        /// Determines whether [Get Player PBTCash Info] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [Get Player PBTCash Info] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool GetPlayer_PBTCashAccountInfo(long PlayerID)
        {
            return PlayerDAL.IsPlayerHavingPBTCash(PlayerID);
        }

        /// <summary>
        /// Determines whether [is player logged in hotel] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player logged in hotel] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerLoggedInHotel(long PlayerID, long PropertyID)
        {
            return _playerDal.GetPlayerHotel_IsLoggedIN(PlayerID, PropertyID);
        }

        /// <summary>
        /// Gets the player flag participant type details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public CorporateRewardInfo GetPlayerFlagParticipantTypeDetails(long playerId, long propertyID)
        {
            return _playerDal.GetPlayerFlagParticipantTypeDetails(playerId, propertyID);
        }

        /// <summary>
        /// Gets the player flag ld details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerFlagLDDetails(long playerId, long PropertyID)
        {
            return _playerDal.GetPlayerFlagLDDetails(playerId, PropertyID);
        }

        /// <summary>
        /// Determines whether [is player in house] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player in house] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerInHouse(long PlayerID, long PropertyID)
        {
            return _playerDal.GetPlayerHotel_IsPlayerInHouse(PlayerID, PropertyID);
        }

        /// <summary>
        /// Determines whether [is advance booking available] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is advance booking available] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAdvanceBookingAvailable(long PlayerID, long PropertyID)
        {
            return _playerDal.GetPlayerHotel_IsAdvanceBookingAvailable(PlayerID, PropertyID);
        }

        /// <summary>
        /// Players the bad profile details.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet PlayerBadProfileDetails(long PlayerID)
        {
            return _playerDal.PlayerBadProfileDetails(PlayerID);
        }

        /// <summary>
        /// Determines whether [has scheduled tours] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [has scheduled tours] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool HasScheduledTours(long PlayerID)
        {
            return _playerDal.HasScheduledTours(PlayerID);
        }

        /// <summary>
        /// Determines whether [is player pin locked] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player pin locked] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerPinLocked(long playerID)
        {
            return _playerDal.IsPlayerPinLocked(playerID);
        }

        /// <summary>
        /// Players the deceased.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerDeceased(long PlayerID)
        {
            return _playerDal.PlayerDeceased(PlayerID);
        }
        /// <summary>
        /// Players the archived.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerArchived(long playerID)
        {
            return _playerDal.PlayerArchived(playerID);
        }        
        /// <summary>
        /// Check if player promo account is frozen.
        /// </summary>
        /// <param name="playerID"></param>
        /// <returns></returns>
        public bool IsPlayerPromotionBalanceFreeze(long playerID)
        {
            bool resp = false;
            resp = _balanceDAL.IsPlayerPromotionBalanceFreeze(playerID);

            return resp;
        }

        /// <summary>
        /// Get list of frozen bucket balance
        /// </summary>
        /// <param name="playerID"></param>
        /// <returns></returns>
        public List<BucketBalanceDataStore> GetFrozenBucketBalanceList(long playerID, BucketType bucketType)
        {
            List<BucketBalanceDataStore> resp = new List<BucketBalanceDataStore>();
            resp = _balanceDAL.GetFrozenBucketBalance(playerID, bucketType);

            return resp;
        }

        public void UnFreezeBucketBalance(List<BucketBalanceDataStore> frozenBucketBalanceList, string updatedBy, long propertyId)
        {
            _balanceDAL.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);
        }

        /// <summary>
        /// Players the donot contact.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerDonotContact(long PlayerID)
        {
            return _playerDal.PlayerDonotContact(PlayerID);
        }

        /// <summary>
        /// Determines whether [is temporary player] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is temporary player] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsTempPlayer(long PlayerID)
        {
            return _playerDal.IsTempPlayer(PlayerID);
        }

        /// <summary>
        /// Converts to eleven digit playerid.
        /// </summary>
        /// <param name="DefaultPropId">The default property identifier.</param>
        /// <param name="UvPlayerId">The uv player identifier.</param>
        /// <returns></returns>
        public string ConvertToElevenDigitPlayerId(long defaultPropId, string uvPlayerId)
        {
            return _playerDal.ConvertToElevenDigitPlayerId(defaultPropId, uvPlayerId);
        }

        /// <summary>
        /// Gets the player corporate reward information.
        /// </summary>
        /// <param name="fileData">The file data.</param>
        /// <param name="failedToUploadIDs">The failed to upload i ds.</param>
        /// <returns>CorporateRewardInfo.</returns>
        public CorporateRewardInfo GetPlayerCorporateRewardInfo(List<string> fileData, List<PlayerInfo> failedToUploadIDs, long propertyId, bool dapOverride)
        {
            CorporateRewardInfo playerCorporateRewardInfo = new CorporateRewardInfo();
            playerCorporateRewardInfo.AssociatedPlayers = new List<PlayerInfo>();
            playerCorporateRewardInfo.AssociatedProperties = new List<Property>();

            if (!fileData.IsNullOrEmpty<string>() && failedToUploadIDs != null)
            {
                try
                {
                    List<PlayerInfo> allPlayers = new List<PlayerInfo>();
                    for (int i = 1; i < fileData.Count; i++)
                    {
                        string line = fileData[i];
                        string[] columns = line.Split(',');
                        if (!columns.IsNullOrEmpty<string>() && columns.Length == 3)
                        {
                            PlayerInfo infoP = new PlayerInfo();
                            infoP.UniversalPlayerId = columns[0];
                            infoP.IsEarner = ExtensionInvoke.ToBoolExtended(columns[1]);
                            infoP.IsRedeemer = ExtensionInvoke.ToBoolExtended(columns[2]);
                            allPlayers.Add(infoP);
                        }
                    }

                    // Add players to failed list, which are neither redeemer nor earner.
                    List<PlayerInfo> neitherRedeemerNotEarner = allPlayers.Where<PlayerInfo>(x => !x.IsEarner && !x.IsRedeemer).ToList<PlayerInfo>();
                    if (!neitherRedeemerNotEarner.IsNullOrEmpty<PlayerInfo>())
                    {
                        failedToUploadIDs.AddRange(neitherRedeemerNotEarner);
                        neitherRedeemerNotEarner.ForEach(x=> allPlayers.Remove(x));
                    }

                    // Consider last one from the duplicate player id records
                    var duplicatePlayers =    from p in allPlayers
                                           group p by p.UniversalPlayerId into g
                                           where g.Count() > 1
                                           select g.Key;

                    foreach (string di in duplicatePlayers)
                    {
                        List<PlayerInfo> duplicated = allPlayers.FindAll(x=>x.UniversalPlayerId.Equals(di));
                        duplicated.Remove(duplicated.Last());
                        duplicated.ForEach(x=> allPlayers.Remove(x));
                    }

                    playerCorporateRewardInfo.AssociatedPlayers.AddRange(this._playerDal.GetAssociatedPlayers(allPlayers, failedToUploadIDs, propertyId, dapOverride));
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("GetPlayerCorporateRewardInfo", "PlayerManager", ex.Message);
                    playerCorporateRewardInfo = null;
                }
            }
            else
            {
                playerCorporateRewardInfo = null;
            }



            return playerCorporateRewardInfo;
        }
        #region EncoreId
        
        public long InsertCardTrackData(string TrackData,long playerID, string userId)
        {
            long result = PlayerDAL.InsertCardTrackData(TrackData, playerID, userId);
            return result;
        }

        public DataSet CheckDuplicateEncoreId(long playerId, string encoreId, string CardString)
        {
           return PlayerDAL.CheckDuplicateEncoreId(playerId, encoreId, CardString);           
        }

        /// <summary>
        /// Adds the remove deaceased flag.
        /// </summary>
        /// <param name="isPlayerDeceased">if set to <c>true</c> [is player deceased].</param>
        /// <exception cref="System.NotImplementedException"></exception>
        public DataSet AddRemoveDeaceasedFlag(long playerID,bool isPlayerDeceased, string userId)
        {

            DataSet ds = null;
            List<long> otherBallyProperties = _playerDal.GetOtherPlayerProperties(new long?(0L), new long?(playerID), BALLY);
            List<long> otherATIProperties = _playerDal.GetOtherPlayerProperties(new long?(0L), new long?(playerID), ATI);

            foreach (long PropertyID in otherBallyProperties)
            {
                if (isPlayerDeceased)
                {
                   ds = _playerDal.BALLYOutboundAddDeceasedMessage(playerID, PropertyID, DECEASED, DateTime.MaxValue, true, userId, DateTime.Now);
                }
                else
                {
                  ds=  _playerDal.BALLYOutboundRemoveDeceasedMessage(playerID, PropertyID, DECEASED, userId, DateTime.Now);
                }
            }

            foreach (long PropertyID in otherATIProperties)
            {
                if (isPlayerDeceased)
                {
                    ds = _playerDal.ATIOutboundAddDeceasedMessage(playerID, PropertyID, DECEASED, DateTime.MaxValue, true, userId, DateTime.Now);
                }
                else
                {
                   ds = _playerDal.ATIOutboundRemoveDeceasedMessage(playerID, PropertyID, DECEASED, userId, DateTime.Now);
                }
            }
            return ds;
        }

        public string ConvertFromNineDigitPlayerID(string UvPlayerId)
        {
            return PlayerDAL.ConvertFromNineDigitPlayerID(UvPlayerId);
        }

        public KioskUrl GetKioskUrl(string userName, string domainName)
        {
            return _playerDal.GetKioskUrl(userName, domainName);
        }
        #endregion
    }
}
