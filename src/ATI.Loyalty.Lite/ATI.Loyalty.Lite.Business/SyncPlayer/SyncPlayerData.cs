using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ATI.Loyalty.Common.Bus;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration.Gateway;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BackendAPIHelper;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Shared.Constants.Patron.Logix;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Lite.Business;
using HALo.SideCar.Business;
using ATI.Loyalty.Lite.Entity;
using static ATI.Loyalty.Lite.Entity.Constants;
using CommonSharedEntity = ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Business.System.Configuration;

namespace BUSINESS.SyncPlayer
{
    public class SyncPlayerData
    {
        /// <summary>
        /// The database
        /// </summary>
        private PennUnivDBDB db = new PennUnivDBDB();
        private IExclusionManager _exclusionManager = new ExclusionManager(GlobalConstants.PennDB);
        private const string PlayerInfo = "PlayerInfo";

        /// <summary>
        /// The property identifier
        /// </summary>
        private long _propertyId;
        /// <summary>
        /// The player identifier
        /// </summary>
        private long PlayerId;
        /// <summary>
        /// The universal player identifier
        /// </summary>
        private string UniversalPlayerId;
        /// <summary>
        /// The trans station
        /// </summary>
        private string TransStation;
        /// <summary>
        /// The trans employee
        /// </summary>
        private string TransEmployee;
        /// <summary>
        /// The profile changed
        /// </summary>
        private bool ProfileChanged;
        /// <summary>
        /// The address changed
        /// </summary>
        private bool AddressChanged;
        /// <summary>
        /// The email changed
        /// </summary>
        private bool EmailChanged;
        /// <summary>
        /// The ident changed
        /// </summary>
        private bool IdentChanged;
        /// <summary>
        /// The stop changed
        /// </summary>
        private bool StopChanged;
        /// <summary>
        /// The phone changed
        /// </summary>
        private bool PhoneChanged;
        /// <summary>
        /// The club changed
        /// </summary>
        private bool ClubChanged;

        /// <summary>
        /// The push engine total property mod
        /// </summary>
        private int PushEngineTotalPropertyMOD;
        /// <summary>
        /// The push engine total player mod
        /// </summary>
        private int PushEngineTotalPlayerMOD;

        /// <summary>
        /// Default country code in case country country code coming blank or null for SSN type
        /// </summary>
        private const string DEFAULTCOUNTRYCODE = "USA";

        /// <summary>
        /// Initializes a new instance of the <see cref="SyncPlayerData"/> class.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="transStation">The trans station.</param>
        /// <param name="transEmployee">The trans employee.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="profileChanged">if set to <c>true</c> [profile changed].</param>
        /// <param name="addressChanged">if set to <c>true</c> [address changed].</param>
        /// <param name="emailChanged">if set to <c>true</c> [email changed].</param>
        /// <param name="identChanged">if set to <c>true</c> [ident changed].</param>
        /// <param name="stopChanged">if set to <c>true</c> [stop changed].</param>
        /// <param name="phoneChanged">if set to <c>true</c> [phone changed].</param>
        /// <param name="clubChanged">if set to <c>true</c> [club changed].</param>
        public SyncPlayerData(long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged)
        {
            _propertyId = propertyId;

            PlayerId = playerId;
            UniversalPlayerId = universalPlayerId.Trim();
            TransStation = transStation;
            TransEmployee = transEmployee;
            ProfileChanged = profileChanged;
            AddressChanged = addressChanged;
            EmailChanged = emailChanged;
            IdentChanged = identChanged;
            StopChanged = stopChanged;
            PhoneChanged = phoneChanged;
            ClubChanged = clubChanged;
        }

        /// <summary>
        /// Synchronizes the player.
        /// </summary>
        /// <exception cref="System.Exception">
        /// Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId
        /// or
        /// Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId
        /// </exception>
        public void SyncPlayer(long userId, string universalPlayerId)
        {
            try
            {
                long messageID;
                long propertyID = _propertyId;

                UC_X_Config pushEnginePlayerModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
                if (pushEnginePlayerModConfig == null)
                    throw new Exception("Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId);
                PushEngineTotalPlayerMOD = SafeDataUtil.SafeInt(pushEnginePlayerModConfig.ConfigValue1);

                UC_X_Config pushEnginePropertyModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);
                if (pushEnginePropertyModConfig == null)
                    throw new Exception("Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId);
                PushEngineTotalPropertyMOD = SafeDataUtil.SafeInt(pushEnginePropertyModConfig.ConfigValue1);

                int playerModValue = SafeDataUtil.SafeInt(PlayerId % PushEngineTotalPlayerMOD);

                List<UC_X_Property> otherATIPropertyList = db.usp_UC_GetOther_Player_Properties(propertyID, PlayerId, "ATI");
                List<UC_X_Property> otherBallyPropertyList = db.usp_UC_GetOther_Player_Properties(propertyID, PlayerId, "BALLY");

                string outBoundMessage = string.Empty;
                foreach (UC_X_Property property in otherATIPropertyList)
                {
                    try
                    {
                        var s2smessage126 = ToPlayerUpdateS2SMessage126(property.PropertyID, out messageID, property.CorpProp);
                        outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126);
                        DataSet ds = db.usp_UC_PL_ProcessMessageToOutBoundStage(messageID, property.PropertyID, PlayerId, playerModValue, TransactionType.PlayerUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.OasisLoyaltyLiteApp, null, null, "N", PUSHPropertyMODValue(property.PropertyID));
                        PostPublisherMessage(ds, userId, universalPlayerId);
                    }
                    catch (Exception ex)
                    {
                        ErrorLogInfo objErr = new ErrorLogInfo();
                        objErr.Active = true;
                        objErr.LogDate = DateTime.Now;
                        objErr.LogMessage = ex.Message;
                        objErr.LogType = "SyncPlayerData.SyncPlayer";
                        objErr.SourceType = "HALo.SideCar";

                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }
                }
                foreach (UC_X_Property property in otherBallyPropertyList)
                {
                    try
                    {
                        var s2smessage151 = ToPlayerUpdateS2SMessage151(property.PropertyID, out messageID, property.CorpProp);
                        outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage>(s2smessage151, S2SVersion.S2S151);
                        DataSet ds = db.usp_UC_PL_ProcessMessageToOutBoundStage(messageID, property.PropertyID, PlayerId, playerModValue, TransactionType.PlayerUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.OasisLoyaltyLiteApp, null, null, "N", PUSHPropertyMODValue(property.PropertyID));
                        PostPublisherMessage(ds, userId, string.Empty);
                    }
                    catch (Exception ex)
                    {
                        ErrorLogInfo objErr = new ErrorLogInfo();
                        objErr.Active = true;
                        objErr.LogDate = DateTime.Now;
                        objErr.LogMessage = ex.Message;
                        objErr.LogType = "SyncPlayerData.SyncPlayer";
                        objErr.SourceType = "HALo.SideCar";

                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "SyncPlayerData.SyncPlayer";
                objErr.SourceType = "HALo.SideCar";

                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }

        /// <summary>
        /// Enrolls the foreign player.
        /// </summary>
        /// <param name="pushEnrollmentPropertyId">The push enrollment property identifier.</param>
        /// <exception cref="System.Exception">
        /// Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId
        /// or
        /// Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId
        /// </exception>
        public void EnrollForeignPlayer(long pushEnrollmentPropertyId, long userId, string universalPlayerId, long? sourceProperty = null)
        {
            try
            {
                long messageID;

                UC_X_Config pushEnginePlayerModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
                if (pushEnginePlayerModConfig == null)
                    throw new Exception("Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId);
                PushEngineTotalPlayerMOD = SafeDataUtil.SafeInt(pushEnginePlayerModConfig.ConfigValue1);

                UC_X_Config pushEnginePropertyModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);
                if (pushEnginePropertyModConfig == null)
                    throw new Exception("Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId);
                PushEngineTotalPropertyMOD = SafeDataUtil.SafeInt(pushEnginePropertyModConfig.ConfigValue1);

                int playerModValue = SafeDataUtil.SafeInt(PlayerId % PushEngineTotalPlayerMOD);

                List<UC_X_Property> otherATIPropertyList = new List<UC_X_Property>();
                List<UC_X_Property> otherBallyPropertyList = new List<UC_X_Property>();

                if (pushEnrollmentPropertyId > 0)
                {
                    otherATIPropertyList = db.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(pushEnrollmentPropertyId, AppConstant.ATI);
                    otherBallyPropertyList = db.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(pushEnrollmentPropertyId, AppConstant.BALLY);

                    if (otherATIPropertyList.Count > 0 || otherBallyPropertyList.Count > 0)
                    {
                        string propCode = otherATIPropertyList.Count > 0 ? otherATIPropertyList.First().CorpProp : otherBallyPropertyList.First().CorpProp;
                        string propType = otherATIPropertyList.Count > 0 ? AppConstant.ATI : AppConstant.BALLY;

                        EnrollForeignPlayerTransaction playerObj = new EnrollForeignPlayerTransaction();
                        playerObj.UnivPlayerID = UniversalPlayerId;
                        playerObj.PlayerID = PlayerId;
                        playerObj.PropertyID = pushEnrollmentPropertyId;
                        playerObj.PropertyIDCode = propCode;
                        playerObj.GamingDateTime = DateTime.Now;
                        playerObj.TransDateTime = DateTime.Now;
                        playerObj.TransStation = GlobalConstants.OasisLoyaltyLiteApp;
                        playerObj.EnrollSource = GlobalConstants.OasisLoyaltyLiteApp;
                        playerObj.EnrollSourceDate = DateTime.Now;
                        playerObj.TransactionType = TransactionType.ForceEnrollment;

                        var source = db.usp_UC_X_EnrollSource_GetFirst(null, playerObj.EnrollSource);
                        long sourceId = 0;
                        if (source == null)
                        {
                            sourceId = db.usp_UC_X_EnrollSource_Insert(playerObj.EnrollSource, playerObj.EnrollSource, true, DateTime.Now, TransEmployee, DateTime.Now, TransEmployee);
                        }
                        else
                            sourceId = source.EnrollSourceID;

                        if (PlayerId > 0)
                        {
                            db.usp_UC_PL_EnrollSource_Insert(PlayerId, playerObj.PropertyID, sourceId, playerObj.EnrollSourceDate, TransEmployee, DateTime.Now, TransEmployee, DateTime.Now);
                            db.usp_UC_PL_PropPlay_Create_Update(playerObj.PropertyID, PlayerId, playerObj.GamingDateTime, DateTime.Now, TransEmployee, DateTime.Now, TransEmployee);
                            db.USP_UC_PL_ExternalFlags_Add(PlayerId, sourceProperty.HasValue ? sourceProperty.GetValueOrDefault() : playerObj.PropertyID, "ACCOUNTTYPE", "", "M", this.TransEmployee, "");
                        }

                        var playerPin = db.usp_UC_PL_PlayerPIN_GetAll(null, PlayerId);
                        string outBoundMessage = string.Empty;
                        if (propType == AppConstant.ATI)
                        {
                            var s2smessage126Enroll = ToPlayerEnrollmentS2SMessage126(playerObj, out messageID, playerObj.PropertyIDCode);
                            string outBoundMessageEnroll = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126Enroll, S2SVersion.S2S126);
                            DataSet ds = db.usp_UC_PL_ProcessMessageToOutBoundStage(messageID, playerObj.PropertyID, PlayerId, playerModValue, TransactionType.ForceEnrollment.ToInteger(), DateTime.Now, outBoundMessageEnroll, string.Empty, null, DateTime.Now, GlobalConstants.OasisLoyaltyLiteApp, null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID));
                            PostPublisherMessage(ds, userId, string.Empty);

                            var s2smessage126 = ToPlayerUpdateS2SMessage126(playerObj.PropertyID, out messageID, playerObj.PropertyIDCode);
                            outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126);
                            DataSet dsNew = db.usp_UC_PL_ProcessMessageToOutBoundStage(messageID, playerObj.PropertyID, PlayerId, playerModValue, TransactionType.PlayerUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.OasisLoyaltyLiteApp, null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID));
                            PostPublisherMessage(dsNew, userId, universalPlayerId);
                        }
                        else
                        {
                            var s2smessage151Enroll = ToPlayerEnrollmentS2SMessage151(playerObj, playerObj.PropertyID, out messageID, playerObj.PropertyIDCode);
                            string outBoundMessageEnroll = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessage>(s2smessage151Enroll, S2SVersion.S2S151);
                            DataSet ds = db.usp_UC_PL_ProcessMessageToOutBoundStage(messageID, playerObj.PropertyID, PlayerId, playerModValue, TransactionType.ForceEnrollment.ToInteger(), DateTime.Now, outBoundMessageEnroll, string.Empty, null, DateTime.Now, GlobalConstants.OasisLoyaltyLiteApp, null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID));
                            PostPublisherMessage(ds, userId, string.Empty);

                            var s2smessage151 = ToPlayerUpdateS2SMessage151(playerObj.PropertyID, out messageID, playerObj.PropertyIDCode);
                            outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage>(s2smessage151, S2SVersion.S2S151);
                            DataSet dsNew = db.usp_UC_PL_ProcessMessageToOutBoundStage(messageID, playerObj.PropertyID, PlayerId, playerModValue, TransactionType.PlayerUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.OasisLoyaltyLiteApp, null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID));
                            PostPublisherMessage(dsNew, userId, string.Empty);
                        }

                        if (playerPin != null && playerPin.Count > 0)
                        {
                            SyncPlayerPin(playerPin.First().PlayerPIN, playerObj.PropertyID, userId, universalPlayerId, true, (playerPin.First().LastLockedDateTime.HasValue && playerPin.First().LastLockedDateTime.Value > DateTime.MinValue) ? false : true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "SyncPlayerData.EnrollForeignPlayer";
                objErr.SourceType = "HALo.SideCar";

                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }
        /// <summary>
        /// To the player update s2 s message126.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="messageID">The message identifier.</param>
        /// <param name="propId">The property identifier.</param>
        /// <returns></returns>
        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage ToPlayerUpdateS2SMessage126(long propertyID, out long messageID, string propId = "")
        {
            string propCode = propId;

            ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage();
            PlayerBLL playerBLL = new PlayerBLL();

            var player = playerBLL.GetPlayerWithPlayerID(PlayerId);

            result.Items = new Object[2];
            var header = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sHeader>(ref result.Items[0]);
            var body = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sBody>(ref result.Items[1]);

            body.Items = new Object[1];
            var patron = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patron>(ref body.Items[0]);
            patron.Item = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.updatePatron();
            var updatePatron = patron.Item as ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.updatePatron;
            updatePatron.patronTransData = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransData();
            updatePatron.patronInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronInfo[1];
            updatePatron.patronInfo[0] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronInfo();
            var patronInfo = updatePatron.patronInfo[0];
            patronInfo.patronProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronProfile();
            var patronProfile = patronInfo.patronProfile;

            patron.propertyId = propCode;

            header.fromSystem = PropertyUtils.UniversalPropertyOutboundHost(patron.propertyId);
            header.toSystem = PropertyUtils.PropertyInboundHost(patron.propertyId);

            header.messageId = db.usp_UC_X_GetNewSequenceNumber();
            messageID = header.messageId;
            header.dateTimeSent = Convert.ToDateTime(DateTime.Now.ToString(GlobalConstants.UtcDateTimeFormat));// TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(obj.PropertyIDCode);


            patron.gameDate = (DateTime.Now).ToString(GlobalConstants.UtcDateTimeFormat);
            patron.dateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.UtcNow;
            patron.commandId = header.messageId;  //(int)inBoundMessage.s2sBody.patron.commandId;
            patron.timeToLive = GatewayServiceConfig.BALLY_TimeToLive(TransactionType.PlayerUpdate); //fixme:
            patron.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request;
            //patron.sessionId = (byte)(SafeDataUtil.SafeInt(obj.sessionId));
            //patron.sessionRetry = (byte)(SafeDataUtil.SafeInt(inBoundMessage.s2sBody.patron.sessionRetry));

            patron.sessionRetry = 0;
            //patron.clientType = "";
            //patron.clientId = "";

            updatePatron.patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.update;
            updatePatron.patronTransData.transDateTime = Convert.ToDateTime((DateTime.Now).ToString(GlobalConstants.UtcDateTimeFormat));
            updatePatron.patronTransData.transStation = "UNIV";
            updatePatron.patronTransData.postedBy = "UNIV";
            updatePatron.patronTransData.approvedBy = "";

            patronInfo.patronId = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronId();
            patronInfo.patronId.Value = UniversalPlayerId;

            patronProfile.profileBirthday = DateUtils.GetSafeDate(player.BirthDate) ?? DateTime.Now;
            patronProfile.profileBirthdaySpecified = true;

            patronProfile.profileActive = true;

            #region

            #region Profile
            {
                if (ProfileChanged)
                {
                    patronProfile.profileFirstName = SafeDataUtil.SafeString(player.FirstName).ToUpper();
                    patronProfile.profileLastName = SafeDataUtil.SafeString(player.LastName).ToUpper();
                    patronProfile.profileFullName = SafeDataUtil.SafeString(player.FullName).ToUpper();
                    patronProfile.profileSuffix = SafeDataUtil.SafeString(player.Suffix).ToUpper();
                    //patronProfile.profileBirthday = DateUtils.GetSafeDate(player.BirthDate) ?? DateTime.Now;
                    //patronProfile.profileBirthdaySpecified = true;

                    UC_X_Title xTitle = playerBLL.GetTitleWithPlayerTitleID(player.TitleID ?? 0);
                    UC_X_Title xNewTitle = null;


                    if (xTitle != null)
                    {
                        xNewTitle = playerBLL.GetTitleWithPropertyAndMasterTitle(propertyID, (long)xTitle.TitleMasterID);

                        if (xNewTitle != null)
                            patronProfile.profileTitle = SafeDataUtil.SafeStringNull(xNewTitle.Title);
                    }
                    else
                        patronProfile.profileTitle = null;


                    patronProfile.profilePreferred = SafeDataUtil.SafeString(player.PreferredName).ToUpper();
                    patronProfile.profileMiddleName = SafeDataUtil.SafeString(player.MiddleName).ToUpper();

                    var physDesc = playerBLL.GetPlayerPhysicalDesc(player.PlayerID);
                    if ((physDesc != null) && (String.IsNullOrEmpty(physDesc.GenderType) == false))
                    {
                        patronProfile.genderType = playerBLL.DBGenderTypeToATIGenderType(physDesc.GenderType);
                        patronProfile.genderTypeSpecified = true;
                    }
                    else
                    {
                        patronProfile.genderTypeSpecified = false;
                    }
                    patronProfile.profileActive = true;
                }
            }
            #endregion

            #region Address
            {
                if (AddressChanged)
                {
                    List<UC_PL_Address> playerAddresses = GetConvertedAddress();//playerBLL.GetPlayerAddressWithPlayerID(PlayerId);
                    long? addressToRemove = null;
                    if (playerAddresses != null && playerAddresses.Count() > 0)
                    {
                        foreach (var playerAddress in playerAddresses)
                        {
                            var addresstype = playerBLL.GetPlayerAddressTypeWithTypeID(playerAddress.AddressTypeID.Value, propertyID);
                            if (addresstype.AddressTypeMasterID == 4)
                            {
                                addressToRemove = playerAddress.PlayerAddrID;
                            }
                        }

                        playerAddresses = playerAddresses.Where(x => x.PlayerAddrID != addressToRemove).ToList();
                        var scrubber = new ATIAddressScrubber(propertyID);

                        playerAddresses = scrubber.ValidateAddresses(playerAddresses);

                        var objPatronProfileList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddress>();
                        var preferredAddress = playerAddresses.Where(x => x.Preferred == true);
                        if (preferredAddress?.Any() == true)
                        {
                            var addresstype = playerBLL.GetPlayerAddressTypeWithTypeID(preferredAddress.FirstOrDefault().AddressTypeID.Value, propertyID);
                            if (addresstype != null && addresstype.AddressTypeMasterID == 1)
                            {
                                playerAddresses = playerAddresses.Where(x => x.PlayerAddrID == preferredAddress.FirstOrDefault().PlayerAddrID).ToList();
                                playerAddresses.Add(new UC_PL_Address
                                {
                                    AddressTypeID = playerAddresses.FirstOrDefault().AddressTypeID,
                                    Preferred = false,
                                    Active = playerAddresses.FirstOrDefault().Active,
                                    Address1 = playerAddresses.FirstOrDefault().Address1,
                                    Address2 = playerAddresses.FirstOrDefault().Address2,
                                    Address3 = playerAddresses.FirstOrDefault().Address3,
                                    City = playerAddresses.FirstOrDefault().City,
                                    CountryCodeID = playerAddresses.FirstOrDefault().CountryCodeID,
                                    OptIn = playerAddresses.FirstOrDefault().OptIn,
                                    PlayerAddrID = playerAddresses.FirstOrDefault().PlayerAddrID,
                                    Primary = playerAddresses.FirstOrDefault().Primary,
                                    Returned = playerAddresses.FirstOrDefault().Returned,
                                    StateCodeID = playerAddresses.FirstOrDefault().StateCodeID,
                                    ZipCode = playerAddresses.FirstOrDefault().ZipCode,
                                    ZipPlusFour = playerAddresses.FirstOrDefault().ZipPlusFour

                                });
                            }
                        }
                        foreach (UC_PL_Address address in playerAddresses)
                        {
                            var objPatronProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddress();

                            var addresstype = playerBLL.GetPlayerAddressTypeWithTypeID(address.AddressTypeID.Value, propertyID);
                            if (address.Preferred.HasValue && address.Preferred.Value == true)
                            {
                                objPatronProfile.patronAddressId = GlobalConstants.MAIL;
                            }
                            else if (addresstype.AddressTypeMasterID == scrubber.Resi.AddressTypeMasterID)
                            {
                                objPatronProfile.patronAddressId = GlobalConstants.RESI;
                            }

                            objPatronProfile.addressCity = address.City.Trim();

                            objPatronProfile.addressLine = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressLine[3];
                            objPatronProfile.addressLine[0] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressLine();
                            objPatronProfile.addressLine[0].Value = SafeDataUtil.SafeString(address.Address1);
                            objPatronProfile.addressLine[0].line = 0;

                            objPatronProfile.addressLine[1] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressLine();
                            objPatronProfile.addressLine[1].Value = SafeDataUtil.SafeString(address.Address2);
                            objPatronProfile.addressLine[1].line = 1;

                            objPatronProfile.addressLine[2] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressLine();
                            objPatronProfile.addressLine[2].Value = SafeDataUtil.SafeString(address.Address3);
                            objPatronProfile.addressLine[2].line = 2;

                            var country = playerBLL.GetSendingCountryType(propertyID, address.CountryCodeID ?? 0);
                            if (country != null)
                                objPatronProfile.countryId = country.CountryCode;

                            objPatronProfile.postCodeId = SafeDataUtil.SafeString(address.ZipCode);

                            var state = playerBLL.GetPlayerStateWithCountryID(address.StateCodeID ?? 0);
                            if (state != null)
                                objPatronProfile.stateProvId = SafeDataUtil.SafeStringNull(state.StateCode);

                            objPatronProfile.addressMailCode = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressMailCode.Complete;

                            //Added For Returned field added
                            objPatronProfile.addressRtnMail = address.Returned ?? false;
                            objPatronProfile.addressActive = address.Active ?? false;
                            objPatronProfile.addressPrimary = address.Primary ?? false;
                            objPatronProfile.addressMailTo = address.Active ?? false;
                            if (!string.IsNullOrEmpty(objPatronProfile.patronAddressId))
                                objPatronProfileList.Add(objPatronProfile);
                        }

                        if (objPatronProfileList != null && objPatronProfileList.Count > 0)
                        {
                            patronInfo.patronAddress = objPatronProfileList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddress>();
                        }
                    }
                }
            }
            #endregion

            #region Phone
            {
                if (PhoneChanged)
                {
                    List<UC_PL_Phone> playerPhonees = playerBLL.GetPlayerPhoneWithPlayerID(PlayerId).Where(x => x.ContactStatusTypeID != 4).ToList();

                    if (playerPhonees != null && playerPhonees.Count() > 0)
                    {
                        playerPhonees.RemoveAll(X => (X.Active ?? false) == false);

                        var objPatronPhoneList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronPhone>();
                        foreach (UC_PL_Phone Phone in playerPhonees)
                        {
                            var Phonetype = playerBLL.GetPlayerPhoneTypeWithTypeID(Phone.PhoneTypeID ?? 0, propertyID);
                            if (Phonetype != null)
                            {
                                var objPatronPhone = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronPhone();
                                objPatronPhone = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronPhone();

                                objPatronPhone.phoneAreaCode = Phone.PhoneAreaCode;
                                objPatronPhone.phoneCallTo = Phone.CallToPhone ?? false;
                                objPatronPhone.phoneCountryCode = Phone.PhoneCountry;
                                objPatronPhone.phoneExclude = Phone.ExcludePhone ?? false;
                                objPatronPhone.phoneNumber = SafeDataUtil.SafeString(Phone.PhoneNumber);
                                objPatronPhone.phonePrimary = Phone.Primary ?? false;

                                // set to true if NULL or true, false if false
                                objPatronPhone.phoneActive = Phone.Active.HasValue && Phone.Active.Value == false ? false : true;

                                objPatronPhone.patronPhoneId = Phonetype.PhoneType;

                                objPatronPhoneList.Add(objPatronPhone);
                            }
                        }
                        if (objPatronPhoneList != null && objPatronPhoneList.Count > 0)
                        {
                            patronInfo.patronPhone = objPatronPhoneList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronPhone>();
                        }

                    }

                }
            }
            #endregion

            #region Email
            {
                if (EmailChanged)
                {
                    List<UC_PL_Email> playerEmails = playerBLL.GetPlayerEmailWithPlayerID(PlayerId).Where(x => x.ContactStatusTypeID != 4).ToList();
                    playerEmails = playerEmails.Where(x => x.Preferred == true)?.ToList();
                    if (playerEmails != null && playerEmails.Count() > 0)
                    {
                        var objPatronEmailList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronEmail>();

                        for (var iCount = 0; iCount < playerEmails.Count; ++iCount)
                        {
                            var emailType = playerBLL.GetPlayerEmailTypeWithTypeID(playerEmails[iCount].EmailTypeID ?? 0, propertyID);

                            if (emailType != null)
                            {
                                var objPatronEmail = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronEmail();
                                objPatronEmail.emailAddress = playerEmails[iCount].EmailAddress;
                                objPatronEmail.emailActive = playerEmails[iCount].Active ?? false;
                                objPatronEmail.emailPrimary = playerEmails[iCount].Primary ?? false;
                                objPatronEmail.emailExclude = playerEmails[iCount].ExcludeEmail ?? false;
                                objPatronEmail.patronEmailId = emailType.EmailType;
                                objPatronEmailList.Add(objPatronEmail);
                            }
                        }

                        if (objPatronEmailList != null && objPatronEmailList.Count > 0)
                        {
                            patronInfo.patronEmail = objPatronEmailList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronEmail>();
                        }

                    }
                }
            }
            #endregion

            #region Ident
            {
                if (IdentChanged)
                {
                    List<UC_PL_Identification> playerIdentes = playerBLL.GetPlayerIdentificationWithPlayerID(PlayerId);
                    if (playerIdentes != null && playerIdentes.Count() > 0)
                    {
                        List<UC_X_IdentificationTypeMaster> lstIdentificationTypeMaster = playerBLL.GetIdentificationTypeMaster();
                        bool IsSSN;
                        var objPatronIdentList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronIdent>();
                        for (var iCount = 0; iCount < playerIdentes.Count; ++iCount)
                        {
                            var idnt = playerBLL.GetPlayerIdentWithIdentTypeID((long)(SafeDataUtil.SafeLong(playerIdentes[iCount].IdentificationTypeID)), propertyID);
                            if (idnt != null)
                            {
                                // ALLOW SSN UPDATES to go to ATI now, because in earlier versions this could cause ATI to remove SSNs 
                                // from players' accounts

                                //// do not send SSN updates to ATI
                                //if (idnt.IdentificationTypeMasterID == GlobalConstants.IdentificationTypeMasterSSN && idnt.Active.HasValue)
                                //    continue;

                                IsSSN = lstIdentificationTypeMaster?.FirstOrDefault(x => x.IdentificationTypeMasterID == idnt.IdentificationTypeMasterID)?.IsSSN ?? false;
                                var objPatronIdent = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronIdent();

                                var country = playerBLL.GetPlayerDestinationCountryCode((long)(SafeDataUtil.SafeLong(playerIdentes[iCount].CountryCodeID)), propertyID);
                                if (country != null)
                                    objPatronIdent.countryId = country.CountryCode;

                                if (IsSSN && country == null)
                                    objPatronIdent.countryId = DEFAULTCOUNTRYCODE;

                                //Not setting ExpirationDate and State in case of Identification type is SSN
                                if (!IsSSN)
                                {
                                    var expDate = DateUtils.GetSafeDate(playerIdentes[iCount].ExpireDate);
                                    if (expDate != null)
                                        objPatronIdent.identExp = (playerIdentes[iCount].ExpireDate.Value.Date == DateUtils.FirstSqlServerDate()) ? DateTime.MinValue : playerIdentes[iCount].ExpireDate.Value; ;
                                    objPatronIdent.identExpSpecified = expDate != null;

                                    var state = playerBLL.GetPlayerStateWithCountryID((long)(SafeDataUtil.SafeLong(playerIdentes[iCount].StateCodeID)));
                                    if (state != null)
                                        objPatronIdent.stateProvId = SafeDataUtil.SafeStringNull(state.StateCode);
                                }

                                // if it exists in the DB, this is set to true
                                // only when we are deleting is this set to false
                                objPatronIdent.identActive = true;

                                if (idnt != null)
                                {
                                    objPatronIdent.identId = SafeDataUtil.SafeString(idnt.IdentificationType);
                                    objPatronIdent.patronIdentId = SafeDataUtil.SafeString(idnt.IdentificationType);
                                }
                                objPatronIdent.identNum = SafeDataUtil.SafeString(playerIdentes[iCount].IDNumber);

                                if (String.IsNullOrEmpty(objPatronIdent.stateProvId))
                                    objPatronIdent.stateProvId = String.Empty;

                                objPatronIdentList.Add(objPatronIdent);
                            }
                        }
                        if (objPatronIdentList != null && objPatronIdentList.Count > 0)
                        {
                            patronInfo.patronIdent = objPatronIdentList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronIdent>();
                        }
                    }


                }
            }
            #endregion

            #region Stop
            {
                if (StopChanged)
                {
                    List<CommonSharedEntity.PlayerStopInfo> stopDetails = _exclusionManager.GetPlayerStopCodes(PlayerId, null, patron.propertyId, string.Empty);
                    int dapCount = stopDetails.IsNullOrEmpty() ? 0 : stopDetails.Count;
                    if (dapCount > 0)
                    {
                        patronInfo.patronStop = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronStop[dapCount];
                        int nextIndex = 0;
                        foreach (var stopCode in stopDetails)
                        {
                            patronInfo.patronStop[nextIndex] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronStop();
                            var objPatronStop = patronInfo.patronStop[nextIndex];
                            objPatronStop.endDateTime = stopCode.EndDateTime;
                            objPatronStop.endDateTimeSpecified = true;
                            objPatronStop.startDateTime = stopCode.EffectiveDateTime;
                            objPatronStop.startDateTimeSpecified = true;
                            objPatronStop.stopAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronStopStopAction.Warning;
                            objPatronStop.stopActive = true;
                            objPatronStop.stopId = stopCode.StopType;
                            nextIndex++;
                        }
                    }
                }
            }
            #endregion

            #region Clubs
            {

                if (ClubChanged)
                {
                    UC_PL_Tier playerTier = playerBLL.GetPlayerTier(PlayerId);
                    UC_X_Tier tier = null;
                    if (playerTier != null)
                    {
                        tier = playerBLL.GetTier(playerTier.TierID);
                    }

                    if (tier != null)
                    {
                        patronInfo.patronClub = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronClub[1];
                        patronInfo.patronClub[0] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronClub();

                        if (PropertyUtils.PropertyVersion(propertyID) == S2SVersion.S2S126)
                        {
                            patronInfo.patronClub[0].clubId = tier.ATITierID;
                        }
                        else
                        {
                            patronInfo.patronClub[0].clubId = tier.BallyTierID;
                        }
                        patronInfo.patronClub[0].clubExpDate = playerTier.ExpirationDate ?? DateTime.UtcNow;
                        patronInfo.patronClub[0].clubEffDate = playerTier.EarnedDate ?? DateTime.UtcNow;

                        patronInfo.patronClub[0].clubActive = true;


                    }
                    //Checking MAXCARD Enable Status and existance of Player's OCR
                    string playerOCR = string.Empty;
                    UC_X_Config configEnableMaxCard = LoadConfigurationByName(ConfigSectionNames.ENABLEMAXCARD);
                    if (configEnableMaxCard != null && configEnableMaxCard.ConfigValue1.Equals(GlobalConstants.Yes, StringComparison.InvariantCultureIgnoreCase))
                    {
                        var lstPlayerCardSeeds = db.PlayerCardSeedsGetAll(PlayerId);
                        if (!lstPlayerCardSeeds.IsNullOrEmpty())
                        {
                            playerOCR = lstPlayerCardSeeds.Where(x => x.Active).FirstOrDefault()?.OCRNumber;
                        }
                    }

                    ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom playerCardCustom = null;
                    UC_PL_Card playerCard = playerBLL.GetPlayerCard(PlayerId);
                    playerCardCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom();
                    playerCardCustom.patronCustomId = "cardSuffix";

                    if (playerCard != null)
                        playerCardCustom.patronCustomValue = SafeDataUtil.SafeString(playerCard.CardSuffix);

                    if (String.IsNullOrEmpty(playerCardCustom.patronCustomValue))
                        playerCardCustom.patronCustomValue = "0";

                    patronInfo.patronCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom[string.IsNullOrEmpty(playerOCR) ? 1 : 2];
                    patronInfo.patronCustom[0] = playerCardCustom;

                    if (!string.IsNullOrEmpty(playerOCR))
                    {
                        playerCardCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom();
                        playerCardCustom.patronCustomId = GlobalConstants.OCR;
                        playerCardCustom.patronCustomValue = playerOCR;
                        patronInfo.patronCustom[1] = playerCardCustom;
                    }
                }
            }
            #endregion

            #region Custom Card Suffix
            //ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom playerCardCustom = null;
            //UC_PL_Card playerCard = playerBLL.GetPlayerCard(playerID);
            //if (playerCard != null)
            //{
            //    playerCardCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom();
            //    playerCardCustom.patronCustomId = "cardSuffix";
            //    playerCardCustom.patronCustomValue = SafeDataUtil.SafeString(playerCard.CardSuffix);
            //}
            #endregion

            ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom playerPropertyCustom = null;
            #region Player Property
            //RAHUL KUMAR: COMMENTED FOR TICKET # 177
            //PlayerBLL pBLL = new PlayerBLL();
            //UC_PL_DomProp plDompProp = pBLL.GetPlayerDompProp(obj.PlayerID);
            //if (plDompProp != null)
            //{
            //    string corpProp = PropertyUtils.PropertyCodeFromId(plDompProp.DominantProperty ?? 0);
            //    if (corpProp != null && corpProp != string.Empty)
            //    {
            //        playerPropertyCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom();
            //        playerPropertyCustom.patronCustomId = "playerProperty";
            //        playerPropertyCustom.patronCustomValue = corpProp;
            //    }
            //}
            #endregion

            if (playerPropertyCustom != null)
            {
                patronInfo.patronCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom[1];
                patronInfo.patronCustom[0] = playerPropertyCustom;
            }

            #region Pin
            {
                //List<UC_PL_PlayerPIN> playerPin = tDal.GetPlayerPINWithPlayerID(playerID);
                //if (playerPin != null && playerPin.Count() > 0)
                //{
                //    patronInfo.patronPIN = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronPIN();
                //    patronInfo.patronPIN.pinNumber = playerPin[0].PlayerPIN;
                //}
            }
            #endregion
            #endregion

            return result;
        }

        /// <summary>
        /// To the player update s2 s message151.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="messageID">The message identifier.</param>
        /// <param name="propId">The property identifier.</param>
        /// <returns></returns>
        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage ToPlayerUpdateS2SMessage151(long propertyId, out long messageID, string propId = "")
        {

            string propCode = propId;
            ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage();
            result.s2sBody = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessageS2sBody();
            result.s2sHeader = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessageS2sHeader();
            result.s2sBody.playerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfo();
            result.s2sBody.playerInfo.modifyPlayerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfo();

            result.s2sHeader.fromSystem = PropertyUtils.UniversalPropertyOutboundHost(propertyId);
            result.s2sHeader.toSystem = PropertyUtils.PropertyInboundHost(propertyId);

            PlayerBLL playerBLL = new PlayerBLL();
            result.s2sHeader.messageId = db.usp_UC_X_GetNewSequenceNumber();
            messageID = result.s2sHeader.messageId;
            result.s2sHeader.dateTimeSent = (DateTime)ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now);

            result.s2sBody.playerInfo.transDateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;
            result.s2sBody.playerInfo.transStation = TransStation;
            result.s2sBody.playerInfo.transEmployee = TransEmployee;

            result.s2sBody.playerInfo.gameDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;
            result.s2sBody.playerInfo.dateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;

            List<UC_PL_Address> previousAddressList = null;

            string title = null;
            var player = playerBLL.GetPlayerWithPlayerID(PlayerId);
            UC_X_Title xTitle = playerBLL.GetTitleWithPlayerTitleID(player.TitleID ?? 0);

            if (xTitle != null)
                title = xTitle.Title;

            PopulateUpdatePlayerStructureFromDB(previousAddressList, PlayerId, UniversalPlayerId, propertyId, propCode, TransactionType.PlayerUpdate, result, null, ProfileChanged, AddressChanged, EmailChanged, IdentChanged, StopChanged, PhoneChanged, ClubChanged, false, (title != null && title.Trim() == "") ? true : false);
            return result;

        }

        /// <summary>
        /// Loads the name of the configuration by.
        /// </summary>
        /// <param name="configurationName">Name of the configuration.</param>
        /// <returns></returns>
        private UC_X_Config LoadConfigurationByName(string configurationName)
        {
            UC_X_Config config = db.usp_UC_X_Config_GetFirst(null, configurationName);
            return config;
        }

        /// <summary>
        /// Loads the name of the configuration details by configuration.
        /// </summary>
        /// <param name="configurationName">Name of the configuration.</param>
        /// <returns></returns>
        private List<UC_X_ConfigDetail> LoadConfigurationDetailsByConfigurationName(string configurationName)
        {
            UC_X_Config config = LoadConfigurationByName(configurationName);
            if (config == null)
                return null;
            List<UC_X_ConfigDetail> configList = db.usp_UC_X_ConfigDetail_GetAll(null, config.ConfigID);
            return configList;
        }

        /// <summary>
        /// Pushes the property mod value.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public int PUSHPropertyMODValue(long propertyID)
        {
            return (int)propertyID % PushEngineTotalPropertyMOD;
        }

        /// <summary>
        /// Synchronizes the player pin.
        /// </summary>
        /// <param name="pin">The pin.</param>
        /// <param name="sourcePropertyId">The source property identifier.</param>
        /// <exception cref="System.Exception">
        /// Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId
        /// or
        /// Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId
        /// </exception>
        public void SyncPlayerPin(string pin, long sourcePropertyId, long userId, string universalPlayerId, bool isForeignEnrollment = false, bool isPinActive = true)
        {
            long messageId = 0;

            UC_X_Config pushEnginePlayerModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
            if (pushEnginePlayerModConfig == null)
                throw new Exception("Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId);
            PushEngineTotalPlayerMOD = SafeDataUtil.SafeInt(pushEnginePlayerModConfig.ConfigValue1);

            UC_X_Config pushEnginePropertyModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);
            if (pushEnginePropertyModConfig == null)
                throw new Exception("Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId);
            PushEngineTotalPropertyMOD = SafeDataUtil.SafeInt(pushEnginePropertyModConfig.ConfigValue1);

            int playerModValue = SafeDataUtil.SafeInt(PlayerId % PushEngineTotalPlayerMOD);

            List<UC_X_Property> otherATIPropertyList = db.usp_UC_GetOther_Player_Properties(_propertyId, PlayerId, "ATI");
            List<UC_X_Property> otherBallyPropertyList = db.usp_UC_GetOther_Player_Properties(_propertyId, PlayerId, "BALLY");

            if (isForeignEnrollment)
            {
                otherATIPropertyList = db.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(sourcePropertyId, "ATI");
                otherBallyPropertyList = db.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(sourcePropertyId, "BALLY");
            }

            string propCode = string.Empty;
            PennUnivDBDB pudbdb = new PennUnivDBDB();
            UC_X_Property property = pudbdb.usp_UC_X_Property_GetByKey(sourcePropertyId);
            if (property != null)
            {
                propCode = property.CorpProp;
            }

            PinCreateAndUpdateTransaction cardCreateUpdateObj = new PinCreateAndUpdateTransaction();
            cardCreateUpdateObj.GamingDateTime = DateTime.Now;
            cardCreateUpdateObj.IsPinCreate = true;
            cardCreateUpdateObj.Pin = pin;
            cardCreateUpdateObj.PinActive = (isForeignEnrollment) ? isPinActive : true;
            cardCreateUpdateObj.PlayerID = PlayerId;
            cardCreateUpdateObj.PlayerMod = playerModValue;
            cardCreateUpdateObj.PropertyID = sourcePropertyId;
            cardCreateUpdateObj.PropertyIDCode = propCode;
            //cardCreateUpdateObj.S2SMessage = null;
            cardCreateUpdateObj.TransactionType = TransactionType.PinCreate;
            cardCreateUpdateObj.TransactionVersion = S2SVersion.S2S151;
            cardCreateUpdateObj.TransDateTime = DateTime.Now;
            cardCreateUpdateObj.TransStation = TransStation;
            cardCreateUpdateObj.TrTransEmployee = TransEmployee;
            cardCreateUpdateObj.UnivPlayerID = UniversalPlayerId;

            string outBoundMessage = string.Empty;
            foreach (UC_X_Property propertyforpin in otherATIPropertyList)
            {
                var s2smessage126 = ToPinCreateS2SMessage126(cardCreateUpdateObj, false, out messageId, propertyforpin);

                outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126);

                DataSet dsNew = db.usp_UC_PL_ProcessMessageToOutBoundStage(messageId, propertyforpin.PropertyID, PlayerId, playerModValue, TransactionType.PinUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.OasisLoyaltyLiteApp, null, null, "N", PUSHPropertyMODValue(propertyforpin.PropertyID));
                PostPublisherMessage(dsNew, userId, universalPlayerId);
            }

            foreach (UC_X_Property propertyforpin in otherBallyPropertyList)
            {
                var s2smessage151 = ToPinUpdateS2SMessage151(cardCreateUpdateObj, true, out messageId, propertyforpin);

                outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.s2sMessage>(s2smessage151, S2SVersion.S2S151);

                DataSet dsNew = db.usp_UC_PL_ProcessMessageToOutBoundStage(messageId, propertyforpin.PropertyID, PlayerId, playerModValue, TransactionType.PinUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.OasisLoyaltyLiteApp, null, null, "N", PUSHPropertyMODValue(propertyforpin.PropertyID));
                PostPublisherMessage(dsNew, userId, string.Empty);
            }
        }

        /// <summary>
        /// To the pin create s2 s message126.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="isBally">if set to <c>true</c> [is bally].</param>
        /// <param name="messageID">The message identifier.</param>
        /// <param name="property">The property.</param>
        /// <returns></returns>
        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage ToPinCreateS2SMessage126(PinCreateAndUpdateTransaction obj, bool isBally, out long messageID, UC_X_Property property = null)
        {
            messageID = 0;
            var result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage();

            result.Items = new Object[2];

            var header = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sHeader>(ref result.Items[0]);

            var body = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sBody>(ref result.Items[1]);

            body.Items = new Object[1];
            var patron = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patron>(ref body.Items[0]);


            patron.Item = new Object();
            patron.Item = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.updatePatron();
            var updatePatron = patron.Item as ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.updatePatron;

            var patroninfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronInfo[1];
            patroninfo[0] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronInfo();
            updatePatron.patronInfo = patroninfo;

            var patronTransData = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransData();
            updatePatron.patronTransData = patronTransData;

            var patronPin = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronPIN();
            patroninfo[0].patronPIN = patronPin;

            #region ATI

            var currenPropId = property == null ? obj.PropertyIDCode : property.CorpProp;
            header.fromSystem = PropertyUtils.UniversalPropertyOutboundHost(currenPropId);
            header.toSystem = PropertyUtils.PropertyInboundHost(currenPropId);


            header.messageId = db.usp_UC_X_GetNewSequenceNumber();
            messageID = header.messageId;
            header.referencemessageId = SafeDataUtil.SafeLong(messageID);
            header.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(currenPropId);


            if (property == null)
            {
                patron.propertyId = obj.PropertyIDCode;
                patron.commandId = header.messageId; // inBoundMessage.s2sBody.patron.commandId;
            }
            else
            {
                patron.propertyId = property.CorpProp;
                patron.commandId = header.messageId; //(uint)SafeDataUtil.SafeInt(SafeDataUtil.SafeInt(property.CorpPropMsg).ToString() + inBoundMessage.s2sBody.patron.commandId.ToString());
            }

            patron.dateTime = DateTime.Now;

            patron.timeToLive = GatewayServiceConfig.ATI_TimeToLive(TransactionType.PinCreate); ;
            patron.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request;
            //patron.sessionRetry = inBoundMessage.s2sBody.patron.sessionRetry;


            patroninfo[0].patronId = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronId { Value = obj.UnivPlayerID.Trim() };
            patronPin.pinNumber = SafeDataUtil.SafeString(obj.Pin);
            patronPin.pinActive = obj.PinActive;

            if (obj.TransactionType == TransactionType.PinCreate)
                patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.add;
            else if (obj.TransactionType == TransactionType.PinUpdate)
                patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.update;

            patronTransData.transDateTime = obj.TransDateTime;
            patronTransData.transStation = "UNIV";
            patronTransData.postedBy = "UNIV";
            patronTransData.approvedBy = "";

            #endregion

            return result;
        }

        /// <summary>
        /// To the pin update s2 s message151.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="isBally">if set to <c>true</c> [is bally].</param>
        /// <param name="messageID">The message identifier.</param>
        /// <param name="property">The property.</param>
        /// <returns></returns>
        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.s2sMessage ToPinUpdateS2SMessage151(PinCreateAndUpdateTransaction obj, bool isBally, out long messageID, UC_X_Property property = null)
        {
            messageID = 0;
            ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.s2sMessage();
            result.s2sBody = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.s2sMessageS2sBody();
            result.s2sHeader = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.s2sMessageS2sHeader();
            result.s2sBody.playerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.playerInfo();
            result.s2sBody.playerInfo.modifyPlayerPin = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.playerInfoModifyPlayerPin();
            result.s2sBody.playerInfo.modifyPlayerPin.playerPin = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.playerInfoModifyPlayerPinPlayerPin();

            #region Bally PIN Create

            var currenPropId = property == null ? obj.PropertyIDCode : property.CorpProp;
            result.s2sHeader.fromSystem = PropertyUtils.UniversalPropertyOutboundHost(currenPropId);
            result.s2sHeader.toSystem = PropertyUtils.PropertyInboundHost(currenPropId);

            result.s2sHeader.messageId = db.usp_UC_X_GetNewSequenceNumber();
            messageID = result.s2sHeader.messageId;
            result.s2sHeader.referenceMessageId = 0;//SafeDataUtil.SafeLong(inBoundMessage.s2sHeader.messageId)
            result.s2sHeader.referenceMessageIdSpecified = true;
            result.s2sHeader.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(currenPropId);

            if (property == null)
            {
                result.s2sBody.playerInfo.propertyId = obj.PropertyIDCode;
                result.s2sBody.playerInfo.commandId = result.s2sHeader.messageId;// SafeDataUtil.SafeLong(inBoundMessage.s2sBody.playerInfo.commandId);
            }
            else
            {
                result.s2sBody.playerInfo.propertyId = property.CorpProp;
                result.s2sBody.playerInfo.commandId = result.s2sHeader.messageId;// SafeDataUtil.SafeLong(property.CorpPropMsg + SafeDataUtil.SafeString(inBoundMessage.s2sBody.playerInfo.commandId));
            }
            result.s2sBody.playerInfo.dateTime = DateTime.Now;

            result.s2sBody.playerInfo.transEmployee = "UNIV";
            result.s2sBody.playerInfo.commandId = messageID;
            result.s2sBody.playerInfo.commandIdSpecified = true;
            result.s2sBody.playerInfo.timeToLive = GatewayServiceConfig.BALLY_TimeToLive(TransactionType.PinCreate);
            result.s2sBody.playerInfo.timeToLiveSpecified = true;
            result.s2sBody.playerInfo.retryCount = 0;
            result.s2sBody.playerInfo.retryCountSpecified = true;
            //result.s2sBody.playerInfo.sessionId = SafeDataUtil.SafeLong(inBoundMessage.s2sBody.playerInfo.sessionId);
            //result.s2sBody.playerInfo.sessionIdSpecified = true;
            //result.s2sBody.playerInfo.sessionRetry = SafeDataUtil.SafeInt(inBoundMessage.s2sBody.playerInfo.sessionRetry);
            //result.s2sBody.playerInfo.sessionRetrySpecified = true;

            result.s2sBody.playerInfo.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request.ToString();
            result.s2sBody.playerInfo.clientId = GatewayServiceConfig.BALLY_CLIENTID;
            result.s2sBody.playerInfo.clientType = GlobalConstants.S2S_SYSTEM;
            result.s2sBody.playerInfo.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.add.ToString();
            result.s2sBody.playerInfo.transDateTime = DateTime.Now;
            result.s2sBody.playerInfo.transApproved = "";
            result.s2sBody.playerInfo.modifyPlayerPin.playerId = obj.UnivPlayerID.Trim();
            result.s2sBody.playerInfo.modifyPlayerPin.playerPin.pinNumber = SafeDataUtil.SafeString(obj.Pin);
            result.s2sBody.playerInfo.modifyPlayerPin.playerPin.pinActive = obj.PinActive;
            #endregion

            return result;
        }

        /// <summary>
        /// Populates the update player structure from database.
        /// </summary>
        /// <param name="previousAddresses">The previous addresses.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="univPlayerId">The univ player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="propertyCode">The property code.</param>
        /// <param name="transactionType">Type of the transaction.</param>
        /// <param name="objResponse">The object response.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="includeProfileChanged">if set to <c>true</c> [include profile changed].</param>
        /// <param name="includeAddress">if set to <c>true</c> [include address].</param>
        /// <param name="includeEmail">if set to <c>true</c> [include email].</param>
        /// <param name="includeIdent">if set to <c>true</c> [include ident].</param>
        /// <param name="includeStop">if set to <c>true</c> [include stop].</param>
        /// <param name="includePhone">if set to <c>true</c> [include phone].</param>
        /// <param name="includeCard">if set to <c>true</c> [include card].</param>
        /// <param name="includePin">if set to <c>true</c> [include pin].</param>
        /// <param name="blankTitle">if set to <c>true</c> [blank title].</param>
        /// <param name="OriginatingPropertyID">The originating property identifier.</param>
        /// <returns></returns>
        public bool PopulateUpdatePlayerStructureFromDB(List<UC_PL_Address> previousAddresses, long playerId, string univPlayerId, long propertyId, string propertyCode, TransactionType transactionType, ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage objResponse, long? transactionID, bool includeProfileChanged = true, bool includeAddress = true, bool includeEmail = true, bool includeIdent = true, bool includeStop = true, bool includePhone = true, bool includeCard = true, bool includePin = true, bool blankTitle = false, long OriginatingPropertyID = 0)
        {
            var objPatronTagList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerTag>();
            PlayerBLL playerbll = new PlayerBLL();
            objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerId = univPlayerId.Trim();
            objResponse.s2sBody.playerInfo.propertyId = propertyCode;

            objResponse.s2sBody.playerInfo.commandId = GatewayServiceConfig.BALLY_CommandID();
            objResponse.s2sBody.playerInfo.commandIdSpecified = true;
            objResponse.s2sBody.playerInfo.sessionId = GatewayServiceConfig.BALLY_SessionID();
            objResponse.s2sBody.playerInfo.sessionIdSpecified = true;
            objResponse.s2sBody.playerInfo.sessionType = "response";
            objResponse.s2sBody.playerInfo.sessionRetry = 0;
            objResponse.s2sBody.playerInfo.sessionRetrySpecified = false;
            objResponse.s2sBody.playerInfo.retryCount = 0;
            objResponse.s2sBody.playerInfo.retryCountSpecified = false;
            objResponse.s2sBody.playerInfo.sessionType = "request";
            objResponse.s2sBody.playerInfo.timeToLive = GatewayServiceConfig.BALLY_TimeToLive(transactionType);
            objResponse.s2sBody.playerInfo.timeToLiveSpecified = false;
            objResponse.s2sBody.playerInfo.clientId = GatewayServiceConfig.BALLY_CLIENTID;
            objResponse.s2sBody.playerInfo.clientType = GlobalConstants.S2S_SYSTEM;
            objResponse.s2sBody.playerInfo.transAction = "update";
            objResponse.s2sHeader.referenceMessageId = 0;
            objResponse.s2sHeader.referenceMessageIdSpecified = false;

            var player = playerbll.GetPlayerWithPlayerID(playerId);

            var flags = db.USP_UC_PL_ExternalFlags_Get(playerId, propertyId);

            objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerProfile();

            if (includeProfileChanged)
            {
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.firstName = SafeDataUtil.SafeUpperStringNull(player.FirstName);
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.lastName1 = SafeDataUtil.SafeUpperStringNull(player.LastName);
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.fullName = SafeDataUtil.SafeUpperStringNull(player.FullName);
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.middleName = SafeDataUtil.SafeUpperStringNull(player.MiddleName);
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.birthDate = DateUtils.GetSafeDate(player.BirthDate) ?? DateTime.Now;
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.birthDateSpecified = true;
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.registeredDateTime = DateUtils.GetSafeDate(player.CreatedDate) ?? DateTime.Now; ;
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.registeredDateTimeSpecified = true;

                UC_X_Title xTitle = db.usp_UC_X_Title_GetByKey(player.TitleID);
                UC_X_Title xNewTitle = null;

                if (xTitle != null)
                    xNewTitle = db.usp_UC_X_Title_GetFirst(null, null, null, propertyId, null, xTitle.TitleMasterID);
                else
                    db.usp_UC_L_LawsProcess_AddLog(transactionID, "Error", "Title information not available with Player record.");

                if (xNewTitle != null)
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.title = SafeDataUtil.SafeStringNull(xNewTitle.Title);
                else
                {
                    if (blankTitle)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.title = "";
                    }
                    else
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.title = null;
                    }
                }

                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.preferredName = SafeDataUtil.SafeUpperStringNull(player.PreferredName);

                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.suffix = SafeDataUtil.SafeUpperStringNull(player.Suffix);
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerVIP = player.PlayerVIP ?? false;

                if (flags.Exists(f => f.ExternalFlagType == ExternalFlagTypes.ACCOUNTSTATUS))
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.accountStatus = flags.Find(f => f.ExternalFlagType == ExternalFlagTypes.ACCOUNTSTATUS).ExternalFlagValue;

                if (flags.Exists(f => f.ExternalFlagType == ExternalFlagTypes.ACCOUNTTYPE))
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.accountType = flags.Find(f => f.ExternalFlagType == ExternalFlagTypes.ACCOUNTTYPE).ExternalFlagValue;


                var physDesc = db.usp_UC_PL_PhysicalDesc_GetFirst(null, player.PlayerID);
                if (physDesc != null)
                {
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.eyeColor = physDesc.PlayerEyeColor;
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.genderType = playerbll.DBGenderTypeToBallyGenderType(physDesc.GenderType);
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.hairColor = physDesc.PlayerHairColor;
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerHeight = SafeDataUtil.SafeLong(physDesc.PlayerHeight);
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerHeightSpecified = (objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerHeight != 0);
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerWeight = SafeDataUtil.SafeLong(physDesc.PlayerWeight);
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerWeightSpecified = (objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerWeight != 0); ;
                }
            }

            UC_PL_DomProp plDompProp = playerbll.GetPlayerDompProp(playerId);
            if (plDompProp != null)
            {
                string corpProp = PropertyUtils.PropertyCodeFromId(plDompProp.DominantProperty ?? 0);
                if (corpProp != null && corpProp != string.Empty)
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerProperty = corpProp;
            }

            #region Clubs
            if (includeCard)
            {
                UC_PL_Tier playerTier = playerbll.GetPlayerTier(playerId);
                UC_X_Tier tier = null;
                if (playerTier != null)
                {
                    tier = playerbll.GetTier(playerTier.TierID);
                }

                if (tier != null)
                {
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerClub();

                    if (PropertyUtils.PropertyVersion(propertyId) == S2SVersion.S2S126)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.clubId = tier.ATITierID;
                    }
                    else
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.clubId = tier.BallyTierID;
                    }

                    if (playerTier.ExpirationDate != null)
                    {
                        //objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubExpDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(playerTier.ExpirationDate ?? DateTime.Now) ?? DateTime.Now;
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubExpDate = playerTier.ExpirationDate ?? DateTime.Now;
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubExpDateSpecified = true;
                    }
                    else
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubExpDateSpecified = false;
                    }

                    // playerClub active always
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubActive = true;
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubActiveSpecified = true;

                    //if (playerTier.EarnedDate != null)
                    //{
                    //    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubEffDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(playerTier.EarnedDate ?? DateTime.Now) ?? DateTime.Now;
                    //    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubEffDateSpecified = true;
                    //}
                    //else
                    //{
                    //    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubEffDateSpecified = false;

                    //}

                    // always set effective date to DateTime.Now and always send it
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubEffDate = DateTime.Now;
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubEffDateSpecified = true;

                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.clubName = tier.TierName;

                    UC_PL_Card playerCard = playerbll.GetPlayerCard(playerId);
                    if (playerCard != null)
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.cardSuffix = SafeDataUtil.SafeInt(playerCard.CardSuffix);
                    else
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.cardSuffix = 0;

                    // always send the suffix..
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.cardSuffixSpecified = true;
                }
            }
            #endregion

            #region Address

            if (includeAddress)
            {
                List<UC_PL_Address> playerAddresses = GetConvertedAddress();

                if (playerAddresses != null && playerAddresses.Count() > 0)
                {
                    var objPatronProfileList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerAddress>();
                    //objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerAddress;

                    new BallyAddressScrubber().ValidateAddresses(player.PlayerID, playerAddresses, propertyId);

                    foreach (UC_PL_Address address in playerAddresses)
                    {
                        var addresstype = playerbll.GetPlayerAddressTypeWithTypeID(address.AddressTypeID ?? 0, propertyId);
                        if (addresstype != null)
                        {
                            var objPatronProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerAddress();

                            UC_PL_Address oldAddress = null;

                            if (previousAddresses != null)
                            {
                                oldAddress = (from ADD in previousAddresses
                                              where ADD.PlayerAddrID == address.PlayerAddrID
                                              select ADD).FirstOrDefault();
                            }

                            objPatronProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerAddress();

                            if (SafeDataUtil.SafeString(address.City).Trim() != string.Empty)
                                objPatronProfile.addressCity = address.City.Trim();
                            else if (oldAddress != null && SafeDataUtil.SafeString(oldAddress.City).Trim() != string.Empty)
                            {
                                objPatronProfile.addressCity = string.Empty;
                            }

                            if (SafeDataUtil.SafeString(address.Address1).Trim() != string.Empty)
                                objPatronProfile.addressLine1 = address.Address1.Trim();
                            else if (oldAddress != null && SafeDataUtil.SafeString(oldAddress.Address1).Trim() != string.Empty)
                            {
                                objPatronProfile.addressLine1 = string.Empty;
                            }

                            //Added For Returned field added
                            objPatronProfile.returnedMail = address.Returned ?? false;
                            objPatronProfile.returnedMailSpecified = true;

                            if (SafeDataUtil.SafeString(address.Address2).Trim() != string.Empty)
                                objPatronProfile.addressLine2 = address.Address2.Trim();
                            else if (oldAddress != null && SafeDataUtil.SafeString(oldAddress.Address2).Trim() != string.Empty)
                            {
                                objPatronProfile.addressLine2 = string.Empty;
                            }
                            if (SafeDataUtil.SafeString(address.Address3).Trim() != string.Empty)
                                objPatronProfile.addressLine3 = address.Address3.Trim();
                            else if (oldAddress != null && SafeDataUtil.SafeString(oldAddress.Address3).Trim() != string.Empty)
                            {
                                objPatronProfile.addressLine3 = string.Empty;
                            }

                            if (SafeDataUtil.SafeString(address.ZipCode).Trim() != string.Empty)
                                objPatronProfile.postCode = address.ZipCode.Trim();
                            else if (oldAddress != null && SafeDataUtil.SafeString(oldAddress.ZipCode).Trim() != string.Empty)
                            {
                                objPatronProfile.postCode = string.Empty;
                            }

                            // zip + 4 processing
                            if (SafeDataUtil.SafeString(address.ZipPlusFour).Trim() != string.Empty)
                                objPatronProfile.postCodeExt = address.ZipPlusFour.Trim();
                            else if (oldAddress != null && SafeDataUtil.SafeString(oldAddress.ZipPlusFour).Trim() != string.Empty)
                            {
                                objPatronProfile.postCodeExt = string.Empty;
                            }

                            objPatronProfile.primaryAddress = address.Primary ?? false;
                            objPatronProfile.primaryAddressSpecified = true;
                            objPatronProfile.mailToAddress = address.Active ?? false;
                            objPatronProfile.mailToAddressSpecified = true;

                            if (addresstype != null)
                            {
                                objPatronProfile.addressType = addresstype.AddressType;
                                objPatronProfile.addressId = addresstype.AddressTypeDesc;
                            }

                            var country = playerbll.GetSendingCountryType(propertyId, address.CountryCodeID ?? 0);
                            if (country != null)
                                objPatronProfile.countryCode = country.CountryCode;

                            var state = playerbll.GetPlayerStateWithCountryID(address.StateCodeID ?? 0);
                            if (state != null)
                                objPatronProfile.stateProvCode = SafeDataUtil.SafeString(state.StateCode);

                            if (flags.Exists(f => f.ExternalFlagType == ExternalFlagTypes.ADDRESS && f.ExternalFlag == objPatronProfile.addressType))
                                objPatronProfile.addressStatus = flags.Find(f => f.ExternalFlagType == ExternalFlagTypes.ADDRESS && f.ExternalFlag == objPatronProfile.addressType).ExternalFlagValue;

                            objPatronProfileList.Add(objPatronProfile);

                            #region PlayerTag
                            var objPatronAddressOptInTag = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerTag();
                            var objPatronAddressPreferredTag = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerTag();
                            objPatronAddressOptInTag.tagId = "ADDRESSOPTIN";
                            objPatronAddressOptInTag.tagName = addresstype.AddressType.Trim().ToUpper();
                            objPatronAddressOptInTag.tagActive = address.OptIn ?? false;
                            objPatronAddressOptInTag.tagActiveSpecified = true;
                            objPatronAddressPreferredTag.tagId = "ADDRESSPREFERRED";
                            objPatronAddressPreferredTag.tagName = addresstype.AddressType.Trim().ToUpper();
                            objPatronAddressPreferredTag.tagActive = address.Preferred ?? false;
                            objPatronAddressPreferredTag.tagActiveSpecified = true;
                            objPatronTagList.Add(objPatronAddressOptInTag);
                            objPatronTagList.Add(objPatronAddressPreferredTag);
                            #endregion


                        }
                    }

                    if (objPatronProfileList != null && objPatronProfileList.Count > 0)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerAddress = objPatronProfileList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerAddress>();
                    }
                }
            }

            #endregion

            if (includeEmail)
            {
                List<UC_PL_Email> playerEmailes = playerbll.GetPlayerEmailWithPlayerID(playerId).Where(x => x.ContactStatusTypeID != 4).ToList();
                if (playerEmailes != null && playerEmailes.Count() > 0)
                {

                    var objPatronEmailList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerEmail>();

                    for (var iCount = 0; iCount < playerEmailes.Count; ++iCount)
                    {
                        var emailType = playerbll.GetPlayerEmailTypeWithTypeID(playerEmailes[iCount].EmailTypeID ?? 0, propertyId);
                        if (emailType != null)
                        {
                            var objPatronEmail = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerEmail();

                            objPatronEmail.emailAddress = playerEmailes[iCount].EmailAddress;
                            objPatronEmail.excludeEmail = playerEmailes[iCount].ExcludeEmail ?? false;
                            if (emailType != null)
                            {
                                objPatronEmail.emailId = emailType.EmailType;
                            }

                            if (flags.Exists(f => f.ExternalFlagType == ExternalFlagTypes.EMAIL && f.ExternalFlag == objPatronEmail.emailId))
                                objPatronEmail.emailStatus = flags.Find(f => f.ExternalFlagType == ExternalFlagTypes.EMAIL && f.ExternalFlag == objPatronEmail.emailId).ExternalFlagValue;

                            objPatronEmailList.Add(objPatronEmail);

                            #region PlayerTag
                            var objEmailOptin = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerTag();
                            var objEmailPreferred = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerTag();
                            objEmailOptin.tagId = "EMAILOPTIN";
                            objEmailOptin.tagName = emailType.EmailType.Trim().ToUpper();
                            objEmailOptin.tagActive = playerEmailes[iCount].Optin ?? false;
                            objEmailOptin.tagActiveSpecified = true;

                            objEmailPreferred.tagId = "EMAILPREFERRED";
                            objEmailPreferred.tagName = emailType.EmailType.Trim().ToUpper();
                            objEmailPreferred.tagActive = playerEmailes[iCount].Preferred ?? false;
                            objEmailPreferred.tagActiveSpecified = true;
                            objPatronTagList.Add(objEmailOptin);
                            objPatronTagList.Add(objEmailPreferred);
                            #endregion
                        }
                    }

                    if (objPatronEmailList != null && objPatronEmailList.Count > 0)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerEmail = objPatronEmailList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerEmail>();
                    }

                }
            }

            if (includeIdent)
            {
                List<UC_PL_Identification> playerIdentes = playerbll.GetPlayerIdentificationWithPlayerID(playerId);

                if (playerIdentes != null && playerIdentes.Count() > 0)
                {
                    List<UC_X_IdentificationTypeMaster> lstIdentificationTypeMaster = playerbll.GetIdentificationTypeMaster();
                    bool IsSSN;
                    var objPatronIdentList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerIdent>();

                    for (var iCount = 0; iCount < playerIdentes.Count; ++iCount)
                    {
                        var idnt = playerbll.GetPlayerIdentWithIdentTypeID((long)(playerIdentes[iCount].IdentificationTypeID ?? 0), propertyId);
                        if (idnt != null)
                        {
                            IsSSN = lstIdentificationTypeMaster?.FirstOrDefault(x => x.IdentificationTypeMasterID == idnt.IdentificationTypeMasterID)?.IsSSN ?? false;
                            var objPatronIdent = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerIdent();

                            var country = playerbll.GetPlayerDestinationCountryCode((long)(playerIdentes[iCount].CountryCodeID ?? 0), propertyId);
                            if (country != null)
                                objPatronIdent.countryCode = country.CountryCode;

                            //Not setting ExpirationDate and State in case of Identification type is SSN
                            if (!IsSSN)
                            {
                                if (playerIdentes[iCount].ExpireDate != null)
                                {
                                    objPatronIdent.identExpiry = (playerIdentes[iCount].ExpireDate.Value.Date == DateUtils.FirstSqlServerDate()) ? DateTime.MinValue : playerIdentes[iCount].ExpireDate.Value;
                                }
                                objPatronIdent.identExpirySpecified = true;

                                var state = playerbll.GetPlayerStateWithCountryID((long)(playerIdentes[iCount].StateCodeID ?? 0));
                                if (state != null)
                                    objPatronIdent.stateProvCode = state.StateCode;
                            }

                            if (idnt != null)
                            {
                                objPatronIdent.identId = idnt.IdentificationDesc;
                                objPatronIdent.identType = SafeDataUtil.SafeString(idnt.IdentificationType);
                            }

                            objPatronIdent.identNumber = SafeDataUtil.SafeString(playerIdentes[iCount].IDNumber);

                            if (DateUtils.IsDateValid(playerIdentes[iCount].IDVerifyDate))
                            {
                                objPatronIdent.verifiedDateTime = playerIdentes[iCount].IDVerifyDate.Value;
                                objPatronIdent.verifiedDateTimeSpecified = true;
                            }
                            else
                            {
                                objPatronIdent.verifiedDateTimeSpecified = false;
                            }

                            objPatronIdentList.Add(objPatronIdent);
                        }
                    }

                    if (objPatronIdentList != null && objPatronIdentList.Count > 0)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerIdent = objPatronIdentList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerIdent>();
                    }


                }
            }

            if (includePhone)
            {
                List<UC_PL_Phone> playerPhonees = playerbll.GetPlayerPhoneWithPlayerID(playerId).Where(x => x.ContactStatusTypeID != 4).ToList();

                if (playerPhonees != null && playerPhonees.Count() > 0)
                {
                    playerPhonees.RemoveAll(X => (X.Active ?? false) == false);

                    var objPatronPhoneList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerPhone>();

                    foreach (UC_PL_Phone Phone in playerPhonees)
                    {
                        var Phonetype = playerbll.GetPlayerPhoneTypeWithTypeID(Phone.PhoneTypeID ?? 0, propertyId);
                        if (Phonetype != null)
                        {
                            var objPatronPhone = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerPhone();
                            objPatronPhone = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerPhone();
                            objPatronPhone.callToPhone = Phone.CallToPhone ?? false;
                            objPatronPhone.callToPhoneSpecified = true;
                            objPatronPhone.phoneCountry = Phone.PhoneCountry;
                            objPatronPhone.excludePhone = Phone.ExcludePhone ?? false;
                            objPatronPhone.phoneNumber = string.Concat(SafeDataUtil.SafeString(Phone.PhoneAreaCode), SafeDataUtil.SafeString(Phone.PhoneNumber));
                            objPatronPhone.primaryPhone = Phone.Primary ?? false;
                            objPatronPhone.primaryPhoneSpecified = true;

                            if (Phonetype != null)
                            {
                                objPatronPhone.phoneId = Phonetype.PhoneTypeDesc;
                                objPatronPhone.phoneType = Phonetype.PhoneType;
                            }

                            if (flags.Exists(f => f.ExternalFlagType == ExternalFlagTypes.PHONE && f.ExternalFlag == objPatronPhone.phoneType))
                                objPatronPhone.phoneStatus = flags.Find(f => f.ExternalFlagType == ExternalFlagTypes.PHONE && f.ExternalFlag == objPatronPhone.phoneType).ExternalFlagValue;

                            objPatronPhoneList.Add(objPatronPhone);

                            #region PlayerTag
                            var objPhoneOptin = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerTag();
                            var objPhonePreferred = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerTag();
                            objPhoneOptin.tagId = "PHONEOPTIN";
                            objPhoneOptin.tagName = Phonetype.PhoneType.Trim().ToUpper();
                            objPhoneOptin.tagActive = Phone.Optin ?? false;
                            objPhoneOptin.tagActiveSpecified = true;

                            objPhonePreferred.tagId = "PHONEPREFERRED";
                            objPhonePreferred.tagName = Phonetype.PhoneType.Trim().ToUpper();
                            objPhonePreferred.tagActive = Phone.Preferred ?? false;
                            objPhonePreferred.tagActiveSpecified = true;
                            objPatronTagList.Add(objPhoneOptin);
                            objPatronTagList.Add(objPhonePreferred);
                            #endregion

                        }
                    }
                    if (objPatronPhoneList != null && objPatronPhoneList.Count > 0)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerPhone = objPatronPhoneList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerPhone>();
                    }

                }
            }

            if (includeStop)
            {
                List<CommonSharedEntity.PlayerStopInfo> stopDetails = _exclusionManager.GetPlayerStopCodes(playerId, null, objResponse.s2sBody.playerInfo.propertyId, string.Empty);
                int dapCount = stopDetails.IsNullOrEmpty() ? 0 : stopDetails.Count;
                if (dapCount > 0)
                {
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerStop = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerStop[dapCount];
                    int nextIndex = 0;
                    foreach (var stopCode in stopDetails)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerStop[nextIndex] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerStop();
                        var objPatronStop = objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerStop[nextIndex];
                        objPatronStop.stopEffectiveDate = stopCode.EffectiveDateTime;
                        objPatronStop.stopEffectiveDateSpecified = true;
                        objPatronStop.stopActive = true;
                        objPatronStop.stopActiveSpecified = true;
                        objPatronStop.stopType = stopCode.StopType;
                        nextIndex++;
                    }
                }
            }
            if (includePin)
            {
                UC_PL_PlayerPIN playerPin = playerbll.GetPlayerPINWithPlayerID(playerId);
                if (playerPin != null)
                {
                    if (playerPin.PlayerPIN != string.Empty)
                    {
                        if (objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile == null) objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerProfile();
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.pinNumber = SafeDataUtil.SafeString(playerPin.PlayerPIN);
                    }
                }
            }
            if (objPatronTagList != null && objPatronTagList.Count > 0)
            {
                objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerTag = objPatronTagList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerTag>();
            }

            return true;
        }

        /// <summary>
        /// Gets the converted address.
        /// </summary>
        /// <returns></returns>
        private List<UC_PL_Address> GetConvertedAddress()
        {
            List<UC_PL_Address> plAddresses = new List<UC_PL_Address>();
            try
            {
                PlayerBLL playerBLL = new PlayerBLL();
                var addresses = ATILoyaltyLiteDataAccess.getPlayerAddress(UniversalPlayerId);

                addresses = addresses.Where(X => !X.IsTempAddress || (X.IsTempAddress && X.TempAddressStartDateTime <= DateTime.Now && X.TempAddressEndDateTime >= DateTime.Now)).ToList();

                var tempAddresses = addresses.Where(X => X.IsTempAddress).Select(A => A.AddressType).ToList();

                addresses.RemoveAll(X => !X.IsTempAddress && tempAddresses.Contains(X.AddressType));

                foreach (PlayerAddress address in addresses)
                {
                    plAddresses.Add(new UC_PL_Address
                    {
                        PlayerAddrID = address.ID,
                        AddressTypeID = address.AddressTypeID,
                        City = address.City,
                        Address1 = address.Address1,
                        Address2 = address.Address2,
                        Address3 = address.Address3,
                        Returned = false,
                        ZipCode = address.ZipCode,
                        ZipPlusFour = address.ZipPlusFour,
                        Active = address.Active,
                        CountryCodeID = address.CountryCodeID,
                        StateCodeID = address.StateCodeID,
                        Primary = address.Preferred,
                        OptIn = address.OptIn,
                        Preferred = address.Preferred
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "SyncPlayerData.GetConvertedAddress";
                objErr.SourceType = "HALo.SideCar";

                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return plAddresses;
        }

        public ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessage ToPlayerEnrollmentS2SMessage151(EnrollForeignPlayerTransaction obj, long PropertyIDToSend, out long messageID, string propId = "")
        {

            ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessage();
            PlayerBLL playerBLL = new PlayerBLL();

            UC_PL_Player player = null;

            if (obj.UnivPlayerID == null || obj.UnivPlayerID.Trim() == string.Empty)
            {
                player = playerBLL.GetPlayerWithPlayerID(SafeDataUtil.SafeLong(obj.PlayerID));
                if (player != null)
                {
                    obj.UnivPlayerID = SafeDataUtil.SafeString(player.UniversalPlayerID);
                }


                if (obj.UnivPlayerID == null || obj.UnivPlayerID.Trim() == string.Empty)
                {
                    throw new ApplicationException("Player ID does not exist.");
                }
            }
            else
            {
                player = playerBLL.GetPlayerWithPlayerID(SafeDataUtil.SafeLong(obj.PlayerID));
                if (player != null)
                {
                    obj.UnivPlayerID = SafeDataUtil.SafeString(player.UniversalPlayerID);
                }
            }

            long playerID = SafeDataUtil.SafeLong(obj.PlayerID);


            result.s2sHeader = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessageS2sHeader();
            result.s2sBody = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessageS2sBody();
            var header = result.s2sHeader;
            var body = result.s2sBody;

            result.s2sBody.playerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.playerInfo();
            var playerInfo = result.s2sBody.playerInfo;

            result.s2sBody.playerInfo.addPlayerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.playerInfoAddPlayerInfo();
            var addPlayerInfo = result.s2sBody.playerInfo.addPlayerInfo;


            //if (String.IsNullOrEmpty(propId))
            //    playerInfo.propertyId = obj.PropertyIDCode;
            //else
            //    playerInfo.propertyId = propId;

            long propertyID = PropertyIDToSend; // SafeDataUtil.SafeLong(playerInfo.propertyId);

            playerInfo.propertyId = PropertyUtils.PropertyCodeFromId(propertyID);


            if (playerInfo.propertyId == null || playerInfo.propertyId.Trim() == string.Empty)
            {
                throw new ApplicationException("Property code does not exist.");
            }

            header.fromSystem = SafeDataUtil.SafeString(PropertyUtils.UniversalPropertyOutboundHost(playerInfo.propertyId));
            header.toSystem = SafeDataUtil.SafeString(PropertyUtils.PropertyInboundHost(playerInfo.propertyId));

            header.messageId = SafeDataUtil.SafeLong(db.usp_UC_X_GetNewSequenceNumber());
            messageID = header.messageId;
            header.referenceMessageId = 0;
            header.referenceMessageIdSpecified = true;

            header.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(playerInfo.propertyId);

            playerInfo.gameDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateUtils.GetSafeDate(obj.GamingDateTime) ?? DateTime.Now) ?? DateTime.Now;

            playerInfo.dateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;

            playerInfo.timeToLive = GatewayServiceConfig.BALLY_TimeToLive(TransactionType.PlayerEnrollment);

            playerInfo.sessionType = "request";

            playerInfo.sessionRetry = 0;
            playerInfo.sessionRetrySpecified = true;

            playerInfo.retryCount = 0;
            playerInfo.retryCountSpecified = true;

            playerInfo.sessionId = GatewayServiceConfig.BALLY_SessionID();
            playerInfo.sessionIdSpecified = true;

            playerInfo.commandId = GatewayServiceConfig.BALLY_CommandID();
            playerInfo.commandIdSpecified = true;

            playerInfo.transDateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateUtils.GetSafeDate(obj.TransDateTime) ?? DateTime.Now) ?? DateTime.Now;
            playerInfo.transStation = SafeDataUtil.SafeString(obj.TransStation).Trim().Length == 0 ? null : SafeDataUtil.SafeString(obj.TransStation).Trim();


            playerInfo.clientId = GatewayServiceConfig.BALLY_CLIENTID;
            playerInfo.clientType = GlobalConstants.S2S_SYSTEM;

            addPlayerInfo.playerId = SafeDataUtil.SafeString(obj.UnivPlayerID).Trim();

            addPlayerInfo.playerProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.playerInfoAddPlayerInfoPlayerProfile();
            addPlayerInfo.playerProfile.firstName = SafeDataUtil.SafeString(player.FirstName).Trim().Length == 0 ? null : SafeDataUtil.SafeString(player.FirstName).Trim().ToUpper();
            addPlayerInfo.playerProfile.lastName1 = SafeDataUtil.SafeString(player.LastName).Trim().Length == 0 ? null : SafeDataUtil.SafeString(player.LastName).Trim().ToUpper();
            addPlayerInfo.playerProfile.birthDate = DateUtils.GetSafeDate(player.BirthDate) ?? DateTime.Now;
            addPlayerInfo.playerProfile.middleName = SafeDataUtil.SafeString(player.MiddleName).Trim().Length == 0 ? null : SafeDataUtil.SafeString(player.MiddleName).Trim().ToUpper();
            addPlayerInfo.playerProfile.fullName = SafeDataUtil.SafeString(player.FullName).Trim().Length == 0 ? null : SafeDataUtil.SafeString(player.FullName).Trim().ToUpper();
            addPlayerInfo.playerProfile.playerActive = true;
            addPlayerInfo.playerProfile.playerActiveSpecified = true;
            addPlayerInfo.playerProfile.preferredName = SafeDataUtil.SafeString(player.PreferredName).Trim().Length == 0 ? null : SafeDataUtil.SafeString(player.PreferredName).Trim().ToUpper();


            UC_X_Title xTitle = db.usp_UC_X_Title_GetByKey(player.TitleID);
            UC_X_Title xNewTitle = null;

            if (xTitle != null)
                xNewTitle = db.usp_UC_X_Title_GetFirst(null, null, null, PropertyIDToSend, null, xTitle.TitleMasterID);
            else
                db.usp_UC_L_LawsProcess_AddLog(null, "Error", "Title information not available with Player record.");

            if (xNewTitle != null)
                addPlayerInfo.playerProfile.title = SafeDataUtil.SafeString(xNewTitle.Title);
            else
                addPlayerInfo.playerProfile.title = null;


            //addPlayerInfo.playerProfile.title = SafeDataUtil.SafeString(player.Title).Trim().Length == 0 ? null : SafeDataUtil.SafeString(player.Title).Trim().ToUpper();

            return result;

        }

        private void PostPublisherMessage(DataSet ds, long? sessionUserId, string universalPlayerId)
        {

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                List<string> cacheKeys = new List<string>();
                string routingKey = BusConstant.RoutingKey.OutboundMessage;
                UC_ST_OutboundTransaction transactionObject = new UC_ST_OutboundTransaction();
                transactionObject.MessageID = Convert.ToInt64(ds.Tables[0].Rows[i]["MessageID"]);
                transactionObject.PropertyID = Convert.ToInt64(ds.Tables[0].Rows[i]["PropertyID"]);
                transactionObject.PlayerID = Convert.ToInt64(ds.Tables[0].Rows[i]["PlayerID"]);
                transactionObject.PlayerMod = Convert.ToInt32(ds.Tables[0].Rows[i]["PlayerMod"]);
                transactionObject.OutboundQueue = ds.Tables[0].Rows[i]["OutboundQueue"].ToString();
                transactionObject.OutboundTransactionTypeID = Convert.ToInt64(ds.Tables[0].Rows[i]["OutboundTransactionTypeID"]);
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["TransactionDateTime"])))
                {
                    transactionObject.TransactionDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["TransactionDateTime"]);
                }
                transactionObject.TransactionXML = ds.Tables[0].Rows[i]["TransactionXML"].ToString();
                transactionObject.TransactionXML = transactionObject.TransactionXML.Replace("{OUTBOUNDTRANSACTIONID}", IdGenerator.Next().ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["CreatedDate"])))
                {
                    transactionObject.CreatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedDate"]);
                }
                transactionObject.CreatedBy = ds.Tables[0].Rows[i]["CreatedBy"].ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["UpdatedDate"])))
                {
                    transactionObject.UpdatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["UpdatedDate"]);
                }
                if ((transactionObject.OutboundTransactionTypeID == TransactionType.PlayerUpdate.ToInteger() || transactionObject.OutboundTransactionTypeID == TransactionType.ForceUpdate.ToInteger()) && !string.IsNullOrEmpty(universalPlayerId))
                {
                    cacheKeys.Add(universalPlayerId.Trim() + "-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo);
                    try
                    {
                        AtiBackendApiHelper.AccessApi(sessionUserId).InvalidateCache(cacheKeys, PlayerInfo);
                    }
                    catch(Exception ex)
                    {
                        ErrorLogInfo objErr = new ErrorLogInfo();
                        objErr.Active = true;
                        objErr.LogDate = DateTime.Now;
                        objErr.LogMessage = ex.Message;
                        objErr.LogType = "PostPublisherMessage";
                        objErr.SourceType = "Oasis.LoyaltyLiteClient";
                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }

                    //Modify TransactionXML
                    string masterPropertyCode = string.Empty;
                    ConfigurationBLL configBll = new ConfigurationBLL();
                    List<UC_X_ConfigPropDetail> propertyConfig = configBll.GetPropertyConfigByCode("ATIMULTIPROPERTY", transactionObject.PropertyID);
                    if (propertyConfig != null && propertyConfig.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(propertyConfig[0].ConfigValue2))
                        {
                            var propertyDetails = configBll.GetPropertyByPropID(Convert.ToInt64(propertyConfig[0].ConfigValue2));
                            if (propertyDetails != null)
                            {
                                masterPropertyCode = propertyDetails.CorpProp;
                                //Changing the outbound header propertyId to master Property Id
                                transactionObject.TransactionXML = transactionObject.TransactionXML.Replace("<propertyID>" + transactionObject.PropertyID + "</propertyID>", "<propertyID>" + propertyDetails.PropertyID + "</propertyID>");
                                transactionObject.PropertyID = propertyDetails.PropertyID;
                            }
                        }
                    }

                    string[] transactionXML = transactionObject.TransactionXML.Split('|');
                    if (transactionXML.Length == 2)
                    {
                        ATI.Loyalty.Common.Shared.Helpers.TransactionXMLTransform transactionXMLTransform = new ATI.Loyalty.Common.Shared.Helpers.TransactionXMLTransform();
                        transactionObject.TransactionXML = transactionXML[0] + "|" + transactionXMLTransform.GetTransformedTransactionXML(transactionXML[1], masterPropertyCode);

                    }

                }
                transactionObject.UpdatedBy = ds.Tables[0].Rows[i]["UpdatedBy"].ToString();
                transactionObject.PropertyMod = Convert.ToInt32(ds.Tables[0].Rows[i]["PropertyMod"]);
                routingKey = routingKey + ".property" + transactionObject.PropertyID.ToString();
                AtiBackendApiHelper.AccessApi(sessionUserId).PostPublisherMessage(transactionObject, routingKey, ((TransactionType)transactionObject.OutboundTransactionTypeID).ToTransactionString());
            }

        }

        public ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage ToPlayerEnrollmentS2SMessage126(EnrollForeignPlayerTransaction obj, out long messageID, string propId = "")
        {

            ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage();
            PlayerBLL playerBLL = new PlayerBLL();

            UC_PL_Player player = null;

            if (obj.UnivPlayerID == null || obj.UnivPlayerID.Trim() == string.Empty)
            {
                player = playerBLL.GetPlayerWithPlayerID(SafeDataUtil.SafeLong(obj.PlayerID));
                if (player != null)
                {
                    obj.UnivPlayerID = SafeDataUtil.SafeString(player.UniversalPlayerID);
                }


                if (obj.UnivPlayerID == null || obj.UnivPlayerID.Trim() == string.Empty)
                {
                    throw new ApplicationException("Player ID does not exist.");
                }
            }
            else
            {
                player = playerBLL.GetPlayerWithPlayerID(SafeDataUtil.SafeLong(obj.PlayerID));
                if (player != null)
                {
                    obj.UnivPlayerID = SafeDataUtil.SafeString(player.UniversalPlayerID);
                }
            }

            long playerID = SafeDataUtil.SafeLong(obj.PlayerID);

            result.Items = new Object[2];
            var header = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sHeader>(ref result.Items[0]);
            var body = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sBody>(ref result.Items[1]);

            body.Items = new Object[1];
            var patron = ObjectUtil.InitAndTypeCast<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patron>(ref body.Items[0]);
            patron.Item = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.addPatron();
            var addPatron = patron.Item as ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.addPatron;
            addPatron.patronTransData = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransData();
            addPatron.addPatronInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.addPatronAddPatronInfo[1];
            addPatron.addPatronInfo[0] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.addPatronAddPatronInfo();
            var patronInfo = addPatron.addPatronInfo[0];

            if (String.IsNullOrEmpty(propId))
                patron.propertyId = obj.PropertyIDCode;
            else
                patron.propertyId = propId;

            long propertyID = SafeDataUtil.SafeLong(patron.propertyId);

            if (patron.propertyId == null || patron.propertyId.Trim() == string.Empty)
            {
                throw new ApplicationException("Property code does not exist.");
            }

            header.fromSystem = SafeDataUtil.SafeString(PropertyUtils.UniversalPropertyOutboundHost(patron.propertyId));
            header.toSystem = SafeDataUtil.SafeString(PropertyUtils.PropertyInboundHost(patron.propertyId));

            header.messageId = SafeDataUtil.SafeLong(db.usp_UC_X_GetNewSequenceNumber());
            messageID = header.messageId;
            header.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(patron.propertyId);

            patron.gameDate = (DateUtils.GetSafeDate(obj.GamingDateTime) ?? DateTime.UtcNow).ToString(GlobalConstants.UtcDateTimeFormat);
            patron.dateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;
            patron.commandId = SafeDataUtil.SafeLong(header.messageId);
            patron.timeToLive = 30000;
            patron.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request;

            patron.sessionRetry = 0;

            addPatron.patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.add;
            addPatron.patronTransData.transDateTime = DateUtils.GetSafeDate(obj.TransDateTime) ?? DateTime.UtcNow;
            addPatron.patronTransData.transStation = GlobalConstants.TransStation;
            addPatron.patronTransData.postedBy = GlobalConstants.TransPostedBy;
            //addPatron.patronTransData.approvedBy = ;

            patronInfo.patronId = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronId();
            if (obj != null)
                patronInfo.patronId.Value = SafeDataUtil.SafeString(obj.UnivPlayerID).Trim();
            else
            {
                throw new ApplicationException("Player Universal ID does not exist.");
            }


            patronInfo.firstName = SafeDataUtil.SafeString(player.FirstName).ToUpper();
            patronInfo.lastName = SafeDataUtil.SafeString(player.LastName).ToUpper();
            patronInfo.birthDate = DateUtils.GetSafeDate(player.BirthDate) ?? DateTime.Now;
            string middleName = SafeDataUtil.SafeString(player.MiddleName).ToUpper();
            patronInfo.middleName = middleName.Length > 1 ? middleName.Substring(0, 1) : middleName;

            return result;
        }
    }
    public class PinCreateAndUpdateTransaction
    {
        /// <summary>
        /// Gets or sets the univ player identifier.
        /// </summary>
        /// <value>
        /// The univ player identifier.
        /// </value>
        public string UnivPlayerID { get; set; }
        /// <summary>
        /// Gets or sets the property identifier code.
        /// </summary>
        /// <value>
        /// The property identifier code.
        /// </value>
        public string PropertyIDCode { get; set; }
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public long PlayerID { get; set; }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyID { get; set; }
        /// <summary>
        /// Gets or sets the type of the transaction.
        /// </summary>
        /// <value>
        /// The type of the transaction.
        /// </value>
        public TransactionType TransactionType { get; set; }
        /// <summary>
        /// Gets or sets the transaction identifier.
        /// </summary>
        /// <value>
        /// The transaction identifier.
        /// </value>
        public long TransactionID { get; set; }
        /// <summary>
        /// Gets or sets the trans date time.
        /// </summary>
        /// <value>
        /// The trans date time.
        /// </value>
        public DateTime TransDateTime { get; set; }
        /// <summary>
        /// Gets or sets the trans station.
        /// </summary>
        /// <value>
        /// The trans station.
        /// </value>
        public string TransStation { get; set; }
        /// <summary>
        /// Gets or sets the tr trans employee.
        /// </summary>
        /// <value>
        /// The tr trans employee.
        /// </value>
        public string TrTransEmployee { get; set; }
        /// <summary>
        /// Gets or sets the gaming date time.
        /// </summary>
        /// <value>
        /// The gaming date time.
        /// </value>
        public DateTime GamingDateTime { get; set; }
        /// <summary>
        /// Gets or sets the transaction version.
        /// </summary>
        /// <value>
        /// The transaction version.
        /// </value>
        public ATI.Loyalty.Common.Shared.BusinessObjects.S2S.S2SVersion TransactionVersion { get; set; }
        /// <summary>
        /// Gets or sets the s2 s message.
        /// </summary>
        /// <value>
        /// The s2 s message.
        /// </value>
        public object S2SMessage { get; set; }
        /// <summary>
        /// Gets or sets the player mod.
        /// </summary>
        /// <value>
        /// The player mod.
        /// </value>
        public int PlayerMod { get; set; }
        /// <summary>
        /// Gets or sets the pin.
        /// </summary>
        /// <value>
        /// The pin.
        /// </value>
        public string Pin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [pin active].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [pin active]; otherwise, <c>false</c>.
        /// </value>
        public bool PinActive { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pin create.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is pin create; otherwise, <c>false</c>.
        /// </value>
        public bool IsPinCreate { get; set; }
    }
    public class EnrollForeignPlayerTransaction
    {
        public string UnivPlayerID { get; set; }
        public string PropertyIDCode { get; set; }
        public long PlayerID { get; set; }
        public long PropertyID { get; set; }
        public TransactionType TransactionType { get; set; }
        public DateTime GamingDateTime { get; set; }
        public DateTime TransDateTime { get; set; }
        public string TransStation { get; set; }
        public string EnrollSource { get; set; }
        public string ReferenceMessageId { get; set; }
        public DateTime EnrollSourceDate { get; set; }
        public bool IncludeProfile { get; set; }
        public bool IncludeAddresses { get; set; }
        public bool IncludePhones { get; set; }
        public bool IncludeEmails { get; set; }
        public bool IncludeIdents { get; set; }
        public bool IncludeStops { get; set; }
        public bool IncludeRelations { get; set; }
        public bool IncludeClubs { get; set; }
        public bool IncludePin { get; set; }
    }
}
