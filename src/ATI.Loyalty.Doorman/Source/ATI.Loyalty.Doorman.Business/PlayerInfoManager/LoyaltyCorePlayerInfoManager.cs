using System;
using System.Linq;
using ATI.Loyalty.Doorman.Common;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;

namespace ATI.Loyalty.Doorman.Business.PlayerInfoManager
{
    public class LoyaltyCorePlayerInfoManager : PlayerInfoManager, IPlayerInfoManager
    {

        /// <summary>
        /// COMP_BASED_ENTRY
        /// </summary>
        private const string COMP_BASED_ENTRY = "Comp Based Entry"; 

        public LoyaltyCorePlayerInfoManager()
            : base()
        {

        }

        public override PlayerInfoResponse GetPlayerInfo(string universalPlayerID, long doormanId, string LoggedInUser = null)
        {
            String convertedUniversalPlayerID = universalPlayerID;
            _logger.LogMessage(LogLevel.Info, String.Format("Get PlayerInfo Called: [{0}]  DoormanId: {1}", universalPlayerID, doormanId));

            // if single property is enabled, allow universal playerIds of less than 11 digits
            convertedUniversalPlayerID = UniversalPlayerIDConverter.ConvertToUniversalId(universalPlayerID);

            if (convertedUniversalPlayerID != universalPlayerID)
            {
                _logger.LogMessage(LogLevel.Info, String.Format("Single Property enabled: universal player id being converted from {0} to {1}", universalPlayerID, convertedUniversalPlayerID));
                universalPlayerID = convertedUniversalPlayerID;
            }
                

            PlayerInfoResponse playerInfo = new PlayerInfoResponse();

            try
            {
                //Get the property
                Config objConfig = new Config();
                UC_X_Property objProperty = objConfig.GetPropertyByCorpProp(System.Configuration.ConfigurationManager.AppSettings["CorpProp"]);

                // lookup player using the converted number                
                playerInfo = db.usp_UC_PL_LookupDoormanPlayer(convertedUniversalPlayerID, objProperty.PropertyID, doormanId);
                playerInfo.IsAllowOverride = false;

                playerInfo = UpdateExclusionInfo(playerInfo, universalPlayerID);

                //Get count of entries redeemed already
                playerInfo.EntriesRedeemed = db.usp_UC_PL_EntriesRedeemed_Get(doormanId, playerInfo.PlayerID);

                //Get player trips
                playerInfo.Trips = db.usp_UC_PL_Trips_Get(convertedUniversalPlayerID, doormanId);

                //Get player non play trips
                playerInfo.NonPlayTrips = db.usp_UC_PL_NonPlayTrips_Get(convertedUniversalPlayerID, doormanId);

                //Is Player Qualifies
                var qualifies = db.usp_UC_PL_ValidateDoormanPlayer(doormanId, universalPlayerID);
                playerInfo.EarnMessage = qualifies.EarnMessage;
                playerInfo.LossMessage = qualifies.LossMessage;
                playerInfo.WarningMessage = qualifies.NonPlayWarning;
                // if the player is not currently excluded, verify if this Doorman is a list-based Doorman and if so, if they are invited
                if (!playerInfo.IsExcluded)
                {

                    // gather list based information for this Doorman
                    var access = db.GetDoormanListAccess(doormanId, convertedUniversalPlayerID);
                    
                    if (access != null)
                        playerInfo.GroupMasterID = access.GroupMasterID;

                    if (access.ListBasedAccess)
                    {
                        if (access.BlackListed)
                        {
                            db.usp_UC_PL_DeniedDoormanTrip_Ins(doormanId, playerInfo.PlayerID, "Exclude List", LoggedInUser);
                            playerInfo.IsExcluded = true;
                            var exclusionDescription = db.GetSoftMessage(DoormanMessageType.DontAllowPatron);
                            playerInfo.ExclusionDescription = string.IsNullOrWhiteSpace(exclusionDescription) ? string.Empty : $"{exclusionDescription.First().ToString().ToUpper()}{exclusionDescription.Substring(1)}";
                        }
                        else if (!access.Invited)
                        {
                            _logger.LogMessage(LogLevel.Error, String.Format("setting player to excluded; player {0} is not invited to Doorman {1}", universalPlayerID, doormanId));

                            if (!qualifies.IsAllowed)
                            {
                                playerInfo.IsExcluded = true;
                                playerInfo.IsAllowOverride = true;
                                playerInfo.ExclusionDescription = db.GetSoftMessage(DoormanMessageType.PlayerNotQualified);
                                playerInfo.DenialReason = qualifies.Reason;
                                playerInfo.DenialReasonCode = DenialReasonCode.DNQ;
                            }
                            else
                            {
                                playerInfo.FreeEntry = true;
                            }
                        }
                        else
                        {
                            if (access.FreeEntryWithListAccess)
                            {
                                _logger.LogMessage(LogLevel.Error, String.Format("setting player free entry flag to true; Doorman {0} is list-based and allows free entry ", doormanId));
                                playerInfo.FreeEntry = true;
                            }
                            playerInfo.LossMessage = "Player is invited";
                            playerInfo.EarnMessage = "";
                        }
                    }
                    else
                    {
                        if (!qualifies.IsAllowed)
                        {
                            playerInfo.IsExcluded = true;
                            playerInfo.IsAllowOverride = true;
                            playerInfo.ExclusionDescription = db.GetSoftMessage(DoormanMessageType.PlayerNotQualified);
                            playerInfo.DenialReason = qualifies.Reason;
                            playerInfo.DenialReasonCode = DenialReasonCode.DNQ;
                        }
                        else
                        {
                            playerInfo.FreeEntry = true;
                        }
                    }
                }
                else
                {
                    if (playerInfo != null && playerInfo.IsPlayerArchive)
                    {
                        db.usp_UC_PL_DeniedDoormanTrip_Ins(doormanId, playerInfo.PlayerID, "ARC", LoggedInUser);
                    }
                    else
                    {
                        db.usp_UC_PL_DeniedDoormanTrip_Ins(doormanId, playerInfo.PlayerID, playerInfo.ExclusionDescription, LoggedInUser);
                    }
                }

                // return original playerId to Doorman
                playerInfo.UniversalPlayerID = universalPlayerID;

                // get Doorman entry price if there is no free Entry for player 
                if (qualifies.Reason.Contains(COMP_BASED_ENTRY))
                {
                    playerInfo.EntryPrice = db.usp_UC_X_GetDoormanEntryPrice(doormanId);
                }        

                if (playerInfo.PlayerID > 0)
                {
                    playerInfo.Success = true;
                    _logger.LogMessage(LogLevel.Info, "Get PlayerInfo Successfully", playerInfo.PlayerID, doormanId);
                }
                else
                {
                    playerInfo.Success = false;
                    _logger.LogMessage(LogLevel.Info, "Get PlayerInfo Failed", playerInfo.PlayerID, doormanId);
                }
            }
            catch (Exception ex)
            {
                playerInfo.Success = false;
                _logger.LogMessage(LogLevel.Error, ex.ToString(), playerInfo.PlayerID, doormanId);
            }

            return playerInfo;
        }
    }
}
