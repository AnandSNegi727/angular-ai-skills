using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.Lounge.Common.Entity;
using HA.HALo.Lounge.Data;
using HA.HALo.Lounge.Common.Interfaces;
using ATI.Loyalty.Common.Container;
using HA.HALo.Lounge.Common;
using HA.HALo.Lounge.Common.Enums;

namespace HA.HALo.Lounge.Business.PlayerInfoManager
{
    public abstract class PlayerInfoManager
    {
        protected HALoLoungeDBDB db = new HALoLoungeDBDB();
        protected ILogger _logger = null;

        public PlayerInfoManager()
        {
            _logger = Unity.Resolve<ILogger>();
        }

        public virtual PlayerInfoResponse UpdateExclusionInfo(PlayerInfoResponse playerInfo, String universalPlayerID)
        {
            //Lookup Exclusion Message
            if (playerInfo.IsExcluded)
            {
                if(!playerInfo.ExclusionDescription.Equals("DECEASED"))
				{
                    LoungeMessageType messageType = LoungeMessageType.DontAllowPatron;

                    //// this value is presumed to be set by the call to usp_UC_PL_LookupLoungePlayer 
                    //switch (playerInfo.ExclusionType)
                    //{
                    //    case 0:
                    //        messageType = LoungeMessageType.AccountFrozen;
                    //        break;
                    //    case 1:
                    //        messageType = LoungeMessageType.DontAllowPatron;
                    //        break;
                    //}

                    playerInfo.ExclusionDescription = db.GetSoftMessage(messageType);
                    playerInfo.DenialReasonCode = DenialReasonCode.EXCLUDED;
                }                 
            }
            return playerInfo;
        }

        public virtual PlayerInfoResponse GetPlayerInfo(string universalPlayerID, long loungeID, string LoggedInUser = null)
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
                playerInfo = db.usp_UC_PL_LookupLoungePlayer(convertedUniversalPlayerID, objProperty.PropertyID);
                playerInfo.IsAllowOverride = false;

                playerInfo = UpdateExclusionInfo(playerInfo, universalPlayerID);

                // gather list based information for this lounge
                var access = db.GetLoungeListAccess(loungeID, convertedUniversalPlayerID);

                // if the player is not currently excluded, verify if this lounge is a list-based lounge and if so, if they are invited
                if (!playerInfo.IsExcluded)
                {
                    if (access.ListBasedAccess)
                    {
                        if (!access.Invited)
                        {
                            _logger.LogMessage(LogLevel.Error, String.Format("setting player to excluded; player {0} is not invited to lounge {1}", universalPlayerID, loungeID));

                            playerInfo.IsExcluded = true;
                            if (playerInfo.PlayerID > 0)
                            {
                                playerInfo.IsAllowOverride = true;
                                playerInfo.ExclusionDescription = db.GetSoftMessage(LoungeMessageType.PlayerNotInvited);
                            }
                            else
                            {
                                playerInfo.IsAllowOverride = false;
                                playerInfo.ExclusionDescription = db.GetSoftMessage(LoungeMessageType.PlayerNotFound);
                            }
                        }
                        else if (access.FreeEntryWithListAccess)
                        {
                            _logger.LogMessage(LogLevel.Error, String.Format("setting player free entry flag to true; lounge {0} is list-based and allows free entry ", loungeID));
                            playerInfo.FreeEntry = true;
                        }
                    }
                }

                // return original playerId to lounge
                playerInfo.UniversalPlayerID = universalPlayerID;

                // get lounge entry price
                playerInfo.EntryPrice = db.usp_UC_X_GetLoungeEntryPrice(loungeID);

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
                _logger.LogMessage(LogLevel.Error, ex.Message, playerInfo.PlayerID, loungeID);
            }

            return playerInfo;
        }

        public PlayerInfoResponse GetGuestInfo(string primaryUPlayerID, string guestUPlayerID, long loungeID)
        {
            _logger.LogMessage(LogLevel.Info, String.Format("Get GuestInfo Called Primary Player: [{0}], Guest Player [{1}]  LoungeId: {2}", primaryUPlayerID, guestUPlayerID, loungeID));

            // if single property is enabled, allow universal playerIds of less than 11 digits
            string convertedPrimaryUPlayerID = UniversalPlayerIDConverter.ConvertToUniversalId(primaryUPlayerID);

            // if single property is enabled, allow universal playerIds of less than 11 digits
            string convertedGuestUPlayerID = UniversalPlayerIDConverter.ConvertToUniversalId(guestUPlayerID);

            PlayerInfoResponse playerInfo = new PlayerInfoResponse();

            try
            {
                // lookup player using the converted number                
                playerInfo = db.usp_UC_PL_LookupLoungeGuestPlayer(convertedPrimaryUPlayerID, convertedGuestUPlayerID, loungeID);

                if (playerInfo != null)
                {
                    playerInfo = UpdateExclusionInfo(playerInfo, guestUPlayerID);

                    if (!playerInfo.IsExcluded || !playerInfo.IsPlayerArchive)
                    {

                        // gather list based information for this lounge
                        var access = db.GetLoungeListAccess(loungeID, convertedGuestUPlayerID);

                        if (access.ListBasedAccess)
                        {
                            if (access.BlackListed)
                            {
                                playerInfo.IsExcluded = true;                                
                                var exclusionDescription = db.GetSoftMessage(LoungeMessageType.DontAllowPatron);
                                playerInfo.ExclusionDescription = string.IsNullOrWhiteSpace(exclusionDescription) ? string.Empty : $"{exclusionDescription.First().ToString().ToUpper()}{exclusionDescription.Substring(1)}";
                            }
                            //else if (!access.Invited)
                            //{
                            //    _logger.LogMessage(LogLevel.Error, String.Format("setting player to excluded; player {0} is not invited to lounge {1}", convertedGuestUPlayerID, loungeID));

                            //    playerInfo.IsExcluded = true;
                            //    if (playerInfo.PlayerID > 0)
                            //    {
                            //        playerInfo.IsAllowOverride = true;
                            //        playerInfo.ExclusionDescription = db.GetSoftMessage(LoungeMessageType.PlayerNotInvited);
                            //    }
                            //    else
                            //    {
                            //        playerInfo.IsAllowOverride = false;
                            //        playerInfo.ExclusionDescription = db.GetSoftMessage(LoungeMessageType.PlayerNotFound);
                            //    }
                            //}
                            //else if (access.FreeEntryWithListAccess)
                            //{
                            //    _logger.LogMessage(LogLevel.Error, String.Format("setting player free entry flag to true; lounge {0} is list-based and allows free entry ", loungeID));
                            //    playerInfo.FreeEntry = true;
                            //}
                        }
                        if (access.Invited) playerInfo.FreeEntry = true;
                    }
                }

                playerInfo = playerInfo ?? new PlayerInfoResponse();

                // return original playerId to lounge
                playerInfo.UniversalPlayerID = convertedGuestUPlayerID;

                if (playerInfo.PlayerID > 0)
                {
                    playerInfo.Success = true;
                    _logger.LogMessage(LogLevel.Info, "Get GuestInfo Successfully", playerInfo.PlayerID, loungeID);
                }
                else
                {
                    playerInfo.Success = false;
                    _logger.LogMessage(LogLevel.Info, "Get GuestInfo Failed", playerInfo.PlayerID, loungeID);
                }
            }
            catch (Exception ex)
            {
                playerInfo.Success = false;
                _logger.LogMessage(LogLevel.Error, ex.Message, playerInfo.PlayerID, loungeID);
            }

            return playerInfo;
        }

        public long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
        string StrOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed, long? overrideTypeId)
        {
            return db.InsertOverridingLog(strIPAddress, strComments, strSupervisorLogin, strLoginUserName, strNewValue,
                    StrOriginalValue, lnPlayerID, lnPropertyID, StrCreatedBy, transactionID, reasonID, passwordUsed, overrideTypeId);
            
        }

        public bool VoidTrip(long tripNumber, long? TransactionID = null)
        {
            return db.usp_UC_PL_NonPlayTrip_Void(tripNumber, TransactionID);
        }

        public bool DenyLoungeTrip(DeniedLoungeTrip trip)
        {
            return db.usp_UC_PL_DeniedLoungeTrip_Ins(trip.LoungeId, trip.PlayerId, trip.Reason, trip.CreatedBy);
        }

        public bool DenyLoungeTrip(long? loungeId, long? playerId, string reason, string createdBy)
        {
            return db.usp_UC_PL_DeniedLoungeTrip_Ins(loungeId, playerId, reason, createdBy);
        }

    }
}
