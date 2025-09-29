using System;
using System.Linq;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Common;
using ATI.Loyalty.Doorman.Common.Enums;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;
using ATI.Loyalty.Doorman.Data.DAL;

namespace ATI.Loyalty.Doorman.Business.PlayerInfoManager
{
    public abstract class PlayerInfoManager
    {
        protected IDoormanDAL db = null;
        protected ILogger _logger = null;

        public PlayerInfoManager()
        {
            _logger = ContainerUnity.Resolve<ILogger>();
            db = ContainerUnity.Resolve<IDoormanDAL>();
        }

        public virtual PlayerInfoResponse UpdateExclusionInfo(PlayerInfoResponse playerInfo, String universalPlayerID, string corpProp)
        {
            //Lookup Exclusion Message
            if (playerInfo.IsExcluded)
            {
                if(!playerInfo.ExclusionDescription.Equals("DECEASED"))
				{
                    DoormanMessageType messageType = DoormanMessageType.DontAllowPatron;

                    //// this value is presumed to be set by the call to usp_UC_PL_LookupDoormanPlayer 
                    //switch (playerInfo.ExclusionType)
                    //{
                    //    case 0:
                    //        messageType = DoormanMessageType.AccountFrozen;
                    //        break;
                    //    case 1:
                    //        messageType = DoormanMessageType.DontAllowPatron;
                    //        break;
                    //}

                    playerInfo.ExclusionDescription = db.GetSoftMessage(messageType);
                    playerInfo.DenialReasonCode = DenialReasonCode.EXCLUDED;
                }                 
            }
            return playerInfo;
        }

        public virtual PlayerInfoResponse GetPlayerInfo(string universalPlayerID, long doormanId, string corpProp, string LoggedInUser = null)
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
                UC_X_Property objProperty = objConfig.GetPropertyByCorpProp(corpProp);

                // lookup player using the converted number                
                playerInfo = db.usp_UC_PL_LookupDoormanPlayer(convertedUniversalPlayerID, objProperty.PropertyID);
                playerInfo.IsAllowOverride = false;

                playerInfo = UpdateExclusionInfo(playerInfo, universalPlayerID, corpProp);

                // gather list based information for this Doorman
                var access = db.GetDoormanListAccess(doormanId, convertedUniversalPlayerID);
                
                if (access != null)
                    playerInfo.GroupMasterID = access.GroupMasterID;
                
                // if the player is not currently excluded, verify if this Doorman is a list-based Doorman and if so, if they are invited
                if (!playerInfo.IsExcluded)
                {
                    if (access != null && access.ListBasedAccess)
                    {
                        if (!access.Invited)
                        {
                            _logger.LogMessage(LogLevel.Error, String.Format("setting player to excluded; player {0} is not invited to Doorman {1}", universalPlayerID, doormanId));

                            playerInfo.IsExcluded = true;
                            if (playerInfo.PlayerID > 0)
                            {
                                playerInfo.IsAllowOverride = true;
                                playerInfo.ExclusionDescription = db.GetSoftMessage(DoormanMessageType.PlayerNotInvited);
                            }
                            else
                            {
                                playerInfo.IsAllowOverride = false;
                                playerInfo.ExclusionDescription = db.GetSoftMessage(DoormanMessageType.PlayerNotFound);
                            }
                        }
                        else if (access.FreeEntryWithListAccess)
                        {
                            _logger.LogMessage(LogLevel.Error, String.Format("setting player free entry flag to true; Doorman {0} is list-based and allows free entry ", doormanId));
                            playerInfo.FreeEntry = true;
                        }
                    }
                }

                // return original playerId to Doorman
                playerInfo.UniversalPlayerID = universalPlayerID;

                // get Doorman entry price
                playerInfo.EntryPrice = db.usp_UC_X_GetDoormanEntryPrice(doormanId);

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
                _logger.LogMessage(LogLevel.Error, ex.Message, playerInfo.PlayerID, doormanId);
            }

            return playerInfo;
        }

        public PlayerInfoResponse GetGuestInfo(string primaryUPlayerID, string guestUPlayerID, long doormanId, string corpProp)
        {
            _logger.LogMessage(LogLevel.Info, String.Format("Get GuestInfo Called Primary Player: [{0}], Guest Player [{1}]  DoormanId: {2}", primaryUPlayerID, guestUPlayerID, doormanId));

            // if single property is enabled, allow universal playerIds of less than 11 digits
            string convertedPrimaryUPlayerID = UniversalPlayerIDConverter.ConvertToUniversalId(primaryUPlayerID);

            // if single property is enabled, allow universal playerIds of less than 11 digits
            string convertedGuestUPlayerID = UniversalPlayerIDConverter.ConvertToUniversalId(guestUPlayerID);

            PlayerInfoResponse playerInfo = new PlayerInfoResponse();

            try
            {
                // lookup player using the converted number                
                playerInfo = db.usp_UC_PL_LookupDoormanGuestPlayer(convertedPrimaryUPlayerID, convertedGuestUPlayerID, doormanId);

                if (playerInfo != null)
                {
                    playerInfo = UpdateExclusionInfo(playerInfo, guestUPlayerID, corpProp);

                    if (!playerInfo.IsExcluded || !playerInfo.IsPlayerArchive)
                    {

                        // gather list based information for this Doorman
                        var access = db.GetDoormanListAccess(doormanId, convertedGuestUPlayerID);

                        if (access.ListBasedAccess)
                        {
                            if (access.BlackListed)
                            {
                                playerInfo.IsExcluded = true;                                
                                var exclusionDescription = db.GetSoftMessage(DoormanMessageType.DontAllowPatron);
                                playerInfo.ExclusionDescription = string.IsNullOrWhiteSpace(exclusionDescription) ? string.Empty : $"{exclusionDescription.First().ToString().ToUpper()}{exclusionDescription.Substring(1)}";
                            }
                            //else if (!access.Invited)
                            //{
                            //    _logger.LogMessage(LogLevel.Error, String.Format("setting player to excluded; player {0} is not invited to Doorman {1}", convertedGuestUPlayerID, DoormanID));

                            //    playerInfo.IsExcluded = true;
                            //    if (playerInfo.PlayerID > 0)
                            //    {
                            //        playerInfo.IsAllowOverride = true;
                            //        playerInfo.ExclusionDescription = db.GetSoftMessage(DoormanMessageType.PlayerNotInvited);
                            //    }
                            //    else
                            //    {
                            //        playerInfo.IsAllowOverride = false;
                            //        playerInfo.ExclusionDescription = db.GetSoftMessage(DoormanMessageType.PlayerNotFound);
                            //    }
                            //}
                            //else if (access.FreeEntryWithListAccess)
                            //{
                            //    _logger.LogMessage(LogLevel.Error, String.Format("setting player free entry flag to true; Doorman {0} is list-based and allows free entry ", DoormanID));
                            //    playerInfo.FreeEntry = true;
                            //}
                        }
                        if (access.Invited) playerInfo.FreeEntry = true;
                    }
                }

                playerInfo = playerInfo ?? new PlayerInfoResponse();

                // return original playerId to Doorman
                playerInfo.UniversalPlayerID = convertedGuestUPlayerID;

                if (playerInfo.PlayerID > 0)
                {
                    playerInfo.Success = true;
                    _logger.LogMessage(LogLevel.Info, "Get GuestInfo Successfully", playerInfo.PlayerID, doormanId);
                }
                else
                {
                    playerInfo.Success = false;
                    _logger.LogMessage(LogLevel.Info, "Get GuestInfo Failed", playerInfo.PlayerID, doormanId);
                }
            }
            catch (Exception ex)
            {
                if (playerInfo != null)
                {
                    playerInfo.Success = false;
                    _logger.LogMessage(LogLevel.Error, ex.Message, playerInfo.PlayerID, doormanId);
                }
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

        public bool DenyDoormanTrip(DeniedDoormanTrip trip)
        {
            return db.usp_UC_PL_DeniedDoormanTrip_Ins(trip.DoormanId, trip.PlayerId, trip.Reason, trip.CreatedBy);
        }

        public bool DenyDoormanTrip(long? doormanId, long? playerId, string reason, string createdBy)
        {
            return db.usp_UC_PL_DeniedDoormanTrip_Ins(doormanId, playerId, reason, createdBy);
        }

    }
}
