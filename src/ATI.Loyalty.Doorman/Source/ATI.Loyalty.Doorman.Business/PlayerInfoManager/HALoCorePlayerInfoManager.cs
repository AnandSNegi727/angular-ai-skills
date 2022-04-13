using System;
using System.Linq;
using HA.HALo.Lounge.Common;
using HA.HALo.Lounge.Common.Entity;
using HA.HALo.Lounge.Common.Enums;
using HA.HALo.Lounge.Common.Interfaces;
using HA.HALo.Lounge.Data;

namespace HA.HALo.Lounge.Business.PlayerInfoManager
{
    public class HALoCorePlayerInfoManager : PlayerInfoManager, IPlayerInfoManager
    {

        /// <summary>
        /// COMP_BASED_ENTRY
        /// </summary>
        private const string COMP_BASED_ENTRY = "Comp Based Entry"; 

        public HALoCorePlayerInfoManager()
            : base()
        {

        }

        public override PlayerInfoResponse GetPlayerInfo(string universalPlayerID, long loungeID, string LoggedInUser = null)
        {
            String convertedUniversalPlayerID = universalPlayerID;
            _logger.LogMessage(LogLevel.Info, String.Format("Get PlayerInfo Called: [{0}]  LoungeId: {1}", universalPlayerID, loungeID));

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
                playerInfo = db.usp_UC_PL_LookupLoungePlayer(convertedUniversalPlayerID, objProperty.PropertyID, loungeID);
                playerInfo.IsAllowOverride = false;

                playerInfo = UpdateExclusionInfo(playerInfo, universalPlayerID);

                //Get count of entries redeemed already
                playerInfo.EntriesRedeemed = db.usp_UC_PL_EntriesRedeemed_Get(loungeID, playerInfo.PlayerID);

                //Get player trips
                playerInfo.Trips = db.usp_UC_PL_Trips_Get(convertedUniversalPlayerID, loungeID);

                //Get player non play trips
                playerInfo.NonPlayTrips = db.usp_UC_PL_NonPlayTrips_Get(convertedUniversalPlayerID, loungeID);

                //Is Player Qualifies
                var qualifies = db.usp_UC_PL_ValidateLoungePlayer(loungeID, universalPlayerID);
                playerInfo.EarnMessage = qualifies.EarnMessage;
                playerInfo.LossMessage = qualifies.LossMessage;
                playerInfo.WarningMessage = qualifies.NonPlayWarning;
                // if the player is not currently excluded, verify if this lounge is a list-based lounge and if so, if they are invited
                if (!playerInfo.IsExcluded)
                {

                    // gather list based information for this lounge
                    var access = db.GetLoungeListAccess(loungeID, convertedUniversalPlayerID);

                    if (access.ListBasedAccess)
                    {
                        if (access.BlackListed)
                        {
                            db.usp_UC_PL_DeniedLoungeTrip_Ins(loungeID, playerInfo.PlayerID, "Exclude List", LoggedInUser);
                            playerInfo.IsExcluded = true;
                            var exclusionDescription = db.GetSoftMessage(LoungeMessageType.DontAllowPatron);
                            playerInfo.ExclusionDescription = string.IsNullOrWhiteSpace(exclusionDescription) ? string.Empty : $"{exclusionDescription.First().ToString().ToUpper()}{exclusionDescription.Substring(1)}";
                        }
                        else if (!access.Invited)
                        {
                            _logger.LogMessage(LogLevel.Error, String.Format("setting player to excluded; player {0} is not invited to lounge {1}", universalPlayerID, loungeID));

                            if (!qualifies.IsAllowed)
                            {
                                playerInfo.IsExcluded = true;
                                playerInfo.IsAllowOverride = true;
                                playerInfo.ExclusionDescription = db.GetSoftMessage(LoungeMessageType.PlayerNotQualified);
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
                                _logger.LogMessage(LogLevel.Error, String.Format("setting player free entry flag to true; lounge {0} is list-based and allows free entry ", loungeID));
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
                            playerInfo.ExclusionDescription = db.GetSoftMessage(LoungeMessageType.PlayerNotQualified);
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
                        db.usp_UC_PL_DeniedLoungeTrip_Ins(loungeID, playerInfo.PlayerID, "ARC", LoggedInUser);
                    }
                    else
                    {
                        db.usp_UC_PL_DeniedLoungeTrip_Ins(loungeID, playerInfo.PlayerID, playerInfo.ExclusionDescription, LoggedInUser);
                    }
                }

                // return original playerId to lounge
                playerInfo.UniversalPlayerID = universalPlayerID;

                // get lounge entry price if there is no free Entry for player 
                if (qualifies.Reason.Contains(COMP_BASED_ENTRY))
                {
                    playerInfo.EntryPrice = db.usp_UC_X_GetLoungeEntryPrice(loungeID);
                }        

                if (playerInfo.PlayerID > 0)
                {
                    playerInfo.Success = true;
                    _logger.LogMessage(LogLevel.Info, "Get PlayerInfo Successfully", playerInfo.PlayerID, loungeID);
                }
                else
                {
                    playerInfo.Success = false;
                    _logger.LogMessage(LogLevel.Info, "Get PlayerInfo Failed", playerInfo.PlayerID, loungeID);
                }
            }
            catch (Exception ex)
            {
                playerInfo.Success = false;
                _logger.LogMessage(LogLevel.Error, ex.ToString(), playerInfo.PlayerID, loungeID);
            }

            return playerInfo;
        }
    }
}
