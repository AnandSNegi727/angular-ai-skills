using System;
using System.Collections.Generic;
using System.Linq;
using ATI.Loyalty.Common.Business.System.Configuration.Patron.Logix;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages;

namespace QuickMerge.Business
{
    public class PlayerBLL
    {
        PennUnivDBDB db = new PennUnivDBDB();

        /// <summary>
        /// Gets the title with player title identifier.
        /// </summary>
        /// <param name="titleID">The title identifier.</param>
        /// <returns></returns>
        public UC_X_Title GetTitleWithPlayerTitleID(long titleID)
        {
            return db.usp_UC_X_Title_GetByKey(titleID);
        }

        /// <summary>
        /// Gets the player with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public UC_PL_Player GetPlayerWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_Player_GetByKey(playerID);
        }

        /// <summary>
        /// Gets the player with universal player.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        public UC_PL_Player GetPlayerWithUniversalPlayer(string universalPlayerID)
        {
            return db.usp_UC_PL_Player_GetFirst(null, universalPlayerID);
        }

        /// <summary>
        /// Gets the player address with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_Address> GetPlayerAddressWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_Address_GetAll(null, playerID);
        }

        /// <summary>
        /// Gets the player identifier.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        public long GetPlayerID(string universalPlayerID)
        {
            var obj = db.usp_UC_PL_Player_GetFirst(null, universalPlayerID);
            return obj != null ? obj.PlayerID : 0;
        }

        /// <summary>
        /// Gets the player county with country identifier.
        /// </summary>
        /// <param name="CountryID">The country identifier.</param>
        /// <returns></returns>
        public UC_X_CountryCode GetPlayerCountyWithCountryID(long CountryID)
        {
            var result = db.usp_UC_X_CountryCode_GetFirst(CountryID);
            //if (result == null)
            //{
            //    result = db.usp_UC_X_CountryCode_GetFirst();
            //}
            return result;
        }

        /// <summary>
        /// Gets the player destination country code.
        /// </summary>
        /// <param name="originalCountryCode">The original country code.</param>
        /// <param name="destinationProperty">The destination property.</param>
        /// <returns></returns>
        public UC_X_CountryCode GetPlayerDestinationCountryCode(long originalCountryCode, long destinationProperty)
        {
            var result = db.usp_UC_X_CountryCode_GetFirst(originalCountryCode);
            if (result != null)
            {
                // get the destination country code using the original country Master ID and the destination propertyID
                var destinationCountryCode = db.usp_UC_X_CountryCode_GetFirst(CountryCodeMasterID: result.CountryCodeMasterID, PropertyID: destinationProperty);
                if (destinationCountryCode != null)
                    result = destinationCountryCode;
            }
            return result;
        }

        /// <summary>
        /// Gets the type of the sending address.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="addressTypeID">The address type identifier.</param>
        /// <returns></returns>
        public UC_X_AddressType GetSendingAddressType(long propertyID, long addressTypeID)
        {
            return db.usp_UC_PL_GetSendingAddressType(propertyID, addressTypeID);
        }

        /// <summary>
        /// Gets the type of the sending country.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="countryTypeID">The country type identifier.</param>
        /// <returns></returns>
        public UC_X_CountryCode GetSendingCountryType(long propertyID, long countryTypeID)
        {
            return db.usp_UC_PL_GetSendingCountryType(propertyID, countryTypeID);
        }

        /// <summary>
        /// Gets the player phone with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_Phone> GetPlayerPhoneWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_Phone_GetAll(null, playerID);
        }

        /// <summary>
        /// Gets the player pin with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public UC_PL_PlayerPIN GetPlayerPINWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_PlayerPIN_GetFirst(null, playerID);
        }

        /// <summary>
        /// Gets the player ident with ident type identifier.
        /// </summary>
        /// <param name="IdentTypeID">The ident type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public UC_X_IdentificationType GetPlayerIdentWithIdentTypeID(long IdentTypeID, long PropertyID)
        {
            UC_X_IdentificationType result = null;
            var currentTypeRecord = db.usp_UC_X_IdentificationType_GetFirst(IdentTypeID);
            if (currentTypeRecord != null)
                result = db.usp_UC_X_IdentificationType_GetFirst(null, null, null,
                        null, null, null,
                        null, null, PropertyID,
                        currentTypeRecord.IdentificationTypeMasterID);
            //if (result == null)
            //{
            //    result = db.usp_UC_X_IdentificationType_GetFirst(null, null, null,
            //            null, null, null,
            //            null, null, PropertyID);
            //}
            return result;
        }

        /// <summary>
        /// Gets the player address type with type identifier.
        /// </summary>
        /// <param name="AddressTypeID">The address type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public UC_X_AddressType GetPlayerAddressTypeWithTypeID(long AddressTypeID, long PropertyID)
        {
            UC_X_AddressType result = null;
            var currentTypeRecord = db.usp_UC_X_AddressType_GetFirst(AddressTypeID);
            if (currentTypeRecord != null)
                result = db.usp_UC_X_AddressType_GetFirst(null, PropertyID, null,
                        null, null, null,
                        null, null, null,
                        currentTypeRecord.AddressTypeMasterID);
            //if (result == null)
            //{
            //    result = db.usp_UC_X_AddressType_GetFirst(null, PropertyID);
            //}
            return result;

        }

        /// <summary>
        /// Gets the player phone type with type identifier.
        /// </summary>
        /// <param name="PhoneTypeID">The phone type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public UC_X_PhoneType GetPlayerPhoneTypeWithTypeID(long PhoneTypeID, long PropertyID)
        {
            UC_X_PhoneType result = null;
            var currentTypeRecord = db.usp_UC_X_PhoneType_GetFirst(PhoneTypeID);
            if (currentTypeRecord != null)
            {
                result = db.usp_UC_X_PhoneType_GetFirst(null, null, null, PropertyID,
                                                      null, null, null,
                                                      null, currentTypeRecord.PhoneTypeMasterID);
            }
            //if (result == null)
            //{
            //    result = db.usp_UC_X_PhoneType_GetFirst(null, null, null, PropertyID);
            //}
            return result;
        }

        /// <summary>
        /// Gets the player email type with type identifier.
        /// </summary>
        /// <param name="EmailTypeID">The email type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public UC_X_EmailType GetPlayerEmailTypeWithTypeID(long EmailTypeID, long PropertyID)
        {
            UC_X_EmailType result = null;
            var currentTypeRecord = db.usp_UC_X_EmailType_GetFirst(EmailTypeID);
            if (currentTypeRecord != null)
                result = db.usp_UC_X_EmailType_GetFirst(null, null, null, null, null, null, null, null, PropertyID, currentTypeRecord.EmailTypeMasterID);

            //if (result == null)
            //{
            //    result = db.usp_UC_X_EmailType_GetFirst(null, null, null, null, null, null, null, null, PropertyID);
            //}
            return result;
        }

        /// <summary>
        /// Gets the player identification type with type identifier.
        /// </summary>
        /// <param name="IdentificationTypeID">The identification type identifier.</param>
        /// <returns></returns>
        public UC_X_IdentificationType GetPlayerIdentificationTypeWithTypeID(long IdentificationTypeID)
        {
            var result = db.usp_UC_X_IdentificationType_GetFirst(IdentificationTypeID);
            if (result == null)
                result = db.usp_UC_X_IdentificationType_GetFirst();
            return result;
        }

        /// <summary>
        /// Gets the player identification with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_Identification> GetPlayerIdentificationWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_Identification_GetAll(null, playerID);
        }
        /// <summary>
        /// Gets the player status code with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_StatusCode> GetPlayerStatusCodeWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_StatusCode_GetAll(null, playerID);
        }

        /// <summary>
        /// Gets the player card with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_Card> GetPlayerCardWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_Card_GetAll(null, playerID);
        }

        /// <summary>
        /// Gets the player email with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_Email> GetPlayerEmailWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_Email_GetAll(null, playerID);
        }

        /// <summary>
        /// Gets the player state with country identifier.
        /// </summary>
        /// <param name="StateID">The state identifier.</param>
        /// <returns></returns>
        public UC_X_StateCode GetPlayerStateWithCountryID(long StateID)
        {
            var result = db.usp_UC_X_StateCode_GetFirst(StateID);
            //if (result == null)
            //    result = db.usp_UC_X_StateCode_GetFirst();
            return result;
        }

        /// <summary>
        /// Gets the player status code with status code identifier.
        /// </summary>
        /// <param name="StatusCodeID">The status code identifier.</param>
        /// <returns></returns>
        public UC_X_StatusCode GetPlayerStatusCodeWithStatusCodeID(long StatusCodeID)
        {
            return db.usp_UC_X_StatusCode_GetFirst(StatusCodeID);
        }

        /// <summary>
        /// Gets the tier.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <returns></returns>
        public UC_X_Tier GetTier(long tierID)
        {
            return db.usp_UC_X_Tier_GetByKey(tierID);
        }

        /// <summary>
        /// Gets the player tier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public UC_PL_Tier GetPlayerTier(long playerID)
        {
            return db.usp_UC_PL_Tier_GetFirst(null, playerID);
        }

        /// <summary>
        /// Gets the configuration detail first or default.
        /// </summary>
        /// <param name="ConfigCode">The configuration code.</param>
        /// <returns></returns>
        public UC_X_ConfigDetail GetConfigDetailFirstOrDefault(string ConfigCode)
        {
            return GlobalConfig.ConfigDetailList.FirstOrDefault(i => i.ConfigValue1 == ConfigCode);
        }

        /// <summary>
        /// Gets the player domp property.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public UC_PL_DomProp GetPlayerDompProp(long playerID)
        {
            return db.usp_UC_PL_DomProp_GetFirst(null, playerID);
        }

        /// <summary>
        /// Gets the player card.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="status">The status.</param>
        /// <returns></returns>
        public UC_PL_Card GetPlayerCard(long playerID, bool? status = null)
        {
            return db.usp_UC_PL_Card_GetFirst(null, playerID, null, null, status);
        }

        /// <summary>
        /// Gets the sending property status code.
        /// </summary>
        /// <param name="statusCodeID">The status code identifier.</param>
        /// <param name="sendingProperty">The sending property.</param>
        /// <returns></returns>
        public UC_X_StatusCode GetSendingPropertyStatusCode(long statusCodeID, long sendingProperty)
        {

            List<UC_X_StatusCodeSiteXRef> statusCOdeRefLst1 = db.usp_UC_X_StatusCodeSiteXRef_GetAll(null, null, statusCodeID);
            long? masterCodeId = 0;
            if (statusCOdeRefLst1 != null && statusCOdeRefLst1.Count > 0)
                masterCodeId = statusCOdeRefLst1[0].MasterStatusCodeID;

            List<UC_X_StatusCodeSiteXRef> statusCOdeRefOfOtherProperties = db.usp_UC_X_StatusCodeSiteXRef_GetAll(null, masterCodeId);

            UC_X_StatusCode propStatusCodeItem = GetPropertyStatusCode(statusCOdeRefOfOtherProperties, PropertyUtils.PropertyById(sendingProperty));

            return propStatusCodeItem;

        }

        /// <summary>
        /// Gets the property status code.
        /// </summary>
        /// <param name="statusCOdeRefOfOtherProperties">The status c ode reference of other properties.</param>
        /// <param name="propItem">The property item.</param>
        /// <returns></returns>
        public UC_X_StatusCode GetPropertyStatusCode(List<UC_X_StatusCodeSiteXRef> statusCOdeRefOfOtherProperties, UC_X_Property propItem)
        {
            foreach (var statusCodeRef in statusCOdeRefOfOtherProperties)
            {
                UC_X_StatusCode statusCode = db.usp_UC_X_StatusCode_GetByKey(statusCodeRef.StatusCodeId);
                if (statusCode != null && statusCode.PropertyID == propItem.PropertyID)
                {
                    return statusCode;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the title with property and master title.
        /// </summary>
        /// <param name="porpertyId">The porperty identifier.</param>
        /// <param name="masterTitleID">The master title identifier.</param>
        /// <returns></returns>
        public UC_X_Title GetTitleWithPropertyAndMasterTitle(long porpertyId, long masterTitleID)
        {
            return db.usp_UC_X_Title_GetFirst(null, null, null, porpertyId, null, masterTitleID);

        }

        /// <summary>
        /// Validates the addresses.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerAddresses">The player addresses.</param>
        /// <param name="propertyId">The property identifier.</param>
        private void ValidateAddresses(long playerId, List<UC_PL_Address> playerAddresses, long propertyId)
        {
            if (playerAddresses != null && playerAddresses.Count > 0)
            {
                long sourcePropertyId = GetPropertyIDFromAddressTypeID(playerAddresses[0].AddressTypeID.Value);

                // if source is bally, exit.  sources match so no scrubbing is needed.
                if (PropertyUtils.IsBallyProperty(sourcePropertyId))
                    return;

                // if there are two addresses, check if they match
                if (playerAddresses.Count == 2)
                {
                    var address1 = playerAddresses[0];
                    var address2 = playerAddresses[1];

                    if (SafeDataUtil.SafeString(address1.Address1) == SafeDataUtil.SafeString(address2.Address1)
                            && SafeDataUtil.SafeString(address1.Address2) == SafeDataUtil.SafeString(address2.Address2)
                            && SafeDataUtil.SafeString(address1.Address3) == SafeDataUtil.SafeString(address2.Address3)
                            && SafeDataUtil.SafeString(address1.City) == SafeDataUtil.SafeString(address2.City)
                            && SafeDataUtil.SafeString(address1.StateCodeID) == SafeDataUtil.SafeString(address2.StateCodeID)
                            && SafeDataUtil.SafeString(address1.ZipCode) == SafeDataUtil.SafeString(address2.ZipCode))
                    {
                        // if the addresses match, combine them into the 'S2S_home' address
                        // get the 'Home' addressTypeId using '1' for MasterID, since this is home
                        var addressType = db.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 1, PropertyID: propertyId);
                        playerAddresses.RemoveAt(1);
                        address1.AddressTypeID = addressType.AddressTypeID;
                    }
                }
                else if (playerAddresses.Count == 1)
                {
                    // if 1 address and resi (i.e. addressTypeMaster = 1), set to S2S_home
                    // if 1 address and mail (i.e. addressTypeMaster = 3), set to S2S_business

                    // get address type to send 
                    var homeAddrType = db.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 1, PropertyID: propertyId);
                    var businessAddrType = db.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 3, PropertyID: propertyId);

                    if (homeAddrType == null)
                        db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "No address type found with master=1 for this propertyId");
                    else if (businessAddrType == null)
                        db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "No address type found with master=3 for this propertyId");
                    else
                    {
                        var currentAddressType = db.usp_UC_X_AddressType_GetFirst(AddressTypeID: playerAddresses[0].AddressTypeID);
                        if (currentAddressType == null)
                            db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "No address type found in player's address record");
                        else
                        {
                            if (currentAddressType.AddressTypeMasterID == 1)
                                playerAddresses[0].AddressTypeID = homeAddrType.AddressTypeID;
                            else if (currentAddressType.AddressTypeMasterID == 3)
                                playerAddresses[0].AddressTypeID = businessAddrType.AddressTypeID;
                            else
                                db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "player's address record type has invalid master type id");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the property identifier from address type identifier.
        /// </summary>
        /// <param name="addressTypeID">The address type identifier.</param>
        /// <returns></returns>
        private long GetPropertyIDFromAddressTypeID(long addressTypeID)
        {
            var addressType = db.usp_UC_X_AddressType_GetFirst(AddressTypeID: addressTypeID);

            return addressType.PropertyID.Value;
        }

        /// <summary>
        /// Databases the type of the gender type to bally gender.
        /// </summary>
        /// <param name="gender">The gender.</param>
        /// <returns></returns>
        public string DBGenderTypeToBallyGenderType(string gender)
        {
            if (gender == null)
                return "S2S_Unknown";
            if (gender.ToUpper() == "M" || gender.ToUpper() == "MALE" || gender.ToUpper() == "S2S_MALE")
                return "S2S_Male";
            else if (gender.ToUpper() == "F" || gender.ToUpper() == "FEMALE" || gender.ToUpper() == "S2S_FEMALE")
                return "S2S_Female";
            else
                return "S2S_Unknown";
        }

        /// <summary>
        /// Databases the gender type to ati gender type2.
        /// </summary>
        /// <param name="gender">The gender.</param>
        /// <returns></returns>
        public string DBGenderTypeToATIGenderType2(string gender)
        {
            if (gender == null)
                return "Unknown";
            if (gender.ToUpper() == "M" || gender.ToUpper() == "MALE" || gender.ToUpper() == "S2S_MALE")
                return "Male";
            else if (gender.ToUpper() == "F" || gender.ToUpper() == "FEMALE" || gender.ToUpper() == "S2S_FEMALE")
                return "Female";
            else
                return "Unknown";
        }

        /// <summary>
        /// Databases the type of the gender type to ati gender.
        /// </summary>
        /// <param name="gender">The gender.</param>
        /// <returns></returns>
        public ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronProfileGenderType DBGenderTypeToATIGenderType(string gender)
        {
            if (gender == null)
                return ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronProfileGenderType.Unknown;
            if (gender.ToUpper() == "M" || gender.ToUpper() == "MALE" || gender.ToUpper() == "S2S_MALE")
                return ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronProfileGenderType.Male;
            else if (gender.ToUpper() == "F" || gender.ToUpper() == "FEMALE" || gender.ToUpper() == "S2S_FEMALE")
                return ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronProfileGenderType.Female;
            else
                return ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronProfileGenderType.Unknown;
        }

        /// <summary>
        /// Genders the type to database.
        /// </summary>
        /// <param name="gender">The gender.</param>
        /// <returns></returns>
        public string GenderTypeToDB(string gender)
        {
            if (gender == null)
                return null;
            if (gender.ToUpper() == "M" || gender.ToUpper() == "MALE" || gender.ToUpper() == "S2S_MALE")
                return "M";
            else if (gender.ToUpper() == "F" || gender.ToUpper() == "FEMALE" || gender.ToUpper() == "S2S_FEMALE")
                return "F";
            else
                return "U";
        }

        /// <summary>
        /// Gets the player physical desc.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public UC_PL_PhysicalDesc GetPlayerPhysicalDesc(long playerId)
        {
            return db.usp_UC_PL_PhysicalDesc_GetFirst(null, playerId);
        }

        /// <summary>
        /// Gets the player property plays with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_PropPlay> GetPlayerPropPlaysWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_PropPlay_GetAll(null, null, playerID);
        }

        /// <summary>
        /// Gets the player tier hists with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_TierHist> GetPlayerTierHistsWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_TierHist_GetAll(null, playerID);
        }

        /// <summary>
        /// Gets the player tier gifts with player identifier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public List<UC_PL_TierGift> GetPlayerTierGiftsWithPlayerID(long playerID)
        {
            return db.usp_UC_PL_TierGift_GetAll(null, playerID);
        }

        /// <summary>
        /// Gets the player balance by property.
        /// </summary>
        /// <param name="UnivPlayerID">The univ player identifier.</param>
        /// <returns></returns>
        public List<BalanceByPropObjects> GetPlayerBalanceByProperty(string UnivPlayerID)
        {
            LoggingManager.WriteError(UnivPlayerID);
            return db.usp_UC_PL_PlayerBalancesByProp(UnivPlayerID);
        }
    }
}
