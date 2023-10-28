using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration.Gateway;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Shared.Constants.Patron.Logix;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using Serilog;
using ATI.Loyalty.UniMergeService.Business.Publisher;

namespace ATI.Loyalty.UniMergeService.Business.DeliveryEnrollment
{
    public class DeliveryEnrollment : IDeliveryEnrollment
    {
        #region Variable Declaration        
        private IOutboundMessagePublisher _messagePublisher;
        private ILogger _logger;
        private readonly IPlayerBll _playerBll;
        private readonly long _propertyId;
        private readonly long _playerId;
        private readonly string _universalPlayerId;
        private readonly string _transStation;
        private readonly string _transEmployee;
        private readonly bool _profileChanged;
        private readonly bool _addressChanged;
        private readonly bool _emailChanged;
        private readonly bool _identChanged;
        private readonly bool _stopChanged;
        private readonly bool _phoneChanged;
        private readonly bool _clubChanged;
        private readonly string _applicationName;
        private int _pushEngineTotalPlayerMOD;
        private int _pushEngineTotalPropertyMOD;

        private readonly UC_X_AddressType _mailing;
        private readonly UC_X_AddressType _business;
        private IConfig _config;
        private IPlayerDAL _playerDAL;

        private IPennUnivDB _pennUnivDB;

        #endregion

        private IRepositoryHelper _helper
        {
            get
            {
                return ContainerUnity.Resolve<IRepositoryHelper>();
            }
        }

        public IOutboundMessagePublisher OutboundMessagePublisher
        {
            get
            {
                if (_messagePublisher == null)
                {
                    if (ContainerUnity.IsRegistered<IOutboundMessagePublisher>())
                    {
                        _messagePublisher = ContainerUnity.Resolve<IOutboundMessagePublisher>();
                    }
                }
                return _messagePublisher;
            }
        }

        #region Constructor
        public DeliveryEnrollment(long playerId, string universalPlayerId, long propertyId, string transStation, string transEmployee, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged, string applicationName, ILogger logger)
        {            
            this._logger = logger.ForContext<DeliveryEnrollment>();
            _playerBll = new PlayerBLL();
            _playerId = playerId;
            _propertyId = propertyId;
            _transStation = transStation;
            _transEmployee = transEmployee;
            _profileChanged = profileChanged;
            _addressChanged = addressChanged;
            _emailChanged = emailChanged;
            _identChanged = identChanged;
            _phoneChanged = phoneChanged;
            _stopChanged = stopChanged;
            _clubChanged = clubChanged;
            _universalPlayerId = universalPlayerId;
            _applicationName = applicationName;
            _config = new ConfigDAL(_helper);
            _pennUnivDB = new PennUnivDB(_helper);
            _playerDAL = new PlayerDAL(_helper);
            _mailing = GetMailingAddressType();
            _business = GetBusinessAddressType();


        }
        #endregion

        #region Method Declaration
        /// <summary>
        /// Pushes the player.
        /// </summary>
        /// <param name="isEnrollment">if set to <c>true</c> [is enrollment].</param>
        /// <param name="isExclusionMessage">if set to true then message will be published in exclusion queue</param>
        public void PushPlayer(bool isEnrollment = false, bool isExclusionMessage = false)
        {
            long messageID;
            int playerModValue;
            string outBoundMessage = string.Empty;
            long sourceId = 0;
            try
            {
                UC_X_Config pushEnginePlayerModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
                UC_X_Config pushEnginePropertyModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);

                if (pushEnginePlayerModConfig != null && pushEnginePropertyModConfig != null)
                {
                    _pushEngineTotalPlayerMOD = SafeDataUtil.SafeInt(pushEnginePlayerModConfig.ConfigValue1);
                    _pushEngineTotalPropertyMOD = SafeDataUtil.SafeInt(pushEnginePropertyModConfig.ConfigValue1);
                    playerModValue = SafeDataUtil.SafeInt(_playerId % _pushEngineTotalPlayerMOD);

                    if (_propertyId > 0)
                    {
                        List<UC_X_Property> otherATIPropertyList = _config.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(_propertyId, GlobalConstants.ATI);
                        List<UC_X_Property> otherBallyPropertyList = _config.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(_propertyId, "BALLY");
                        if (otherATIPropertyList.Count > 0 || otherBallyPropertyList.Count > 0)
                        {
                            string propCode = otherATIPropertyList.Count > 0 ? otherATIPropertyList.First().CorpProp : otherBallyPropertyList.First().CorpProp;
                            string propType = otherATIPropertyList.Count > 0 ? GlobalConstants.ATI : GlobalConstants.Bally;

                            ForeignEnrollTransaction playerObj = new ForeignEnrollTransaction();
                            playerObj.UnivPlayerID = _universalPlayerId;
                            playerObj.PlayerID = _playerId;
                            playerObj.PropertyID = _propertyId;
                            playerObj.PropertyIDCode = propCode;
                            playerObj.GamingDateTime = DateTime.Now;
                            playerObj.TransDateTime = DateTime.Now;
                            playerObj.TransStation = _applicationName;
                            playerObj.EnrollSource = _applicationName;
                            playerObj.EnrollSourceDate = DateTime.Now;
                            playerObj.TransactionType = ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.ForceEnrollment;

                            //Enrollment Source
                            var source = _config.usp_UC_X_EnrollSource_GetFirst(null, playerObj.EnrollSource);
                            if (source == null)
                            {
                                sourceId = _config.usp_UC_X_EnrollSource_Insert(playerObj.EnrollSource, playerObj.EnrollSource, true, DateTime.Now, _transEmployee, DateTime.Now, _transEmployee);
                            }
                            else
                            {
                                sourceId = source.EnrollSourceID;
                            }

                            if (_playerId > 0)
                            {
                                _playerDAL.usp_UC_PL_EnrollSource_Insert(_playerId, playerObj.PropertyID, sourceId, playerObj.EnrollSourceDate, _transEmployee, DateTime.Now, _transEmployee, DateTime.Now);
                                _playerDAL.usp_UC_PL_PropPlay_Create_Update(playerObj.PropertyID, _playerId, playerObj.GamingDateTime, DateTime.Now, _transEmployee, DateTime.Now, _transEmployee);
                            }


                            //This is for Player Update. Need to check if this logic is correct or not.
                            if (!isEnrollment)
                            {
                                _playerDAL.USP_UC_PL_ExternalFlags_Add(_playerId, playerObj.PropertyID, "ACCOUNTTYPE", "", "M", _transEmployee, _applicationName);
                            }

                            if (propType == GlobalConstants.ATI)
                            {
                                var s2smessage126Enroll = ToPlayerEnrollmentS2SMessage126(playerObj, out messageID, playerObj.PropertyIDCode);
                                string outBoundMessageEnroll = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126Enroll, S2SVersion.S2S126);

                                OutboundMessagePublisher.PublishMessage(messageID, playerObj.PropertyID, _playerId, playerModValue, ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.ForceEnrollment.ToInteger(), DateTime.Now, outBoundMessageEnroll, string.Empty, null, DateTime.Now, GlobalConstants.KIOSK_APPLICATION_NAME, null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID), isExclusionMessage: isExclusionMessage);

                                var s2smessage126 = ToPlayerUpdateS2SMessage126(playerObj.PropertyID, out messageID, playerObj.PropertyIDCode);
                                outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126);
                                OutboundMessagePublisher.PublishMessage(messageID, playerObj.PropertyID, _playerId, playerModValue, ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PlayerUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.KIOSK_APPLICATION_NAME, null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID), isExclusionMessage: isExclusionMessage);
                            }
                            else
                            {
                                var s2smessage151Enroll = ToPlayerEnrollmentS2SMessage151(playerObj, playerObj.PropertyID, out messageID, playerObj.PropertyIDCode);
                                string outBoundMessageEnroll = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessage>(s2smessage151Enroll, S2SVersion.S2S151);
                                OutboundMessagePublisher.PublishMessage(messageID, playerObj.PropertyID, _playerId, playerModValue, ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.ForceEnrollment.ToInteger(), DateTime.Now, outBoundMessageEnroll, string.Empty, null, DateTime.Now, GlobalConstants.KIOSK_APPLICATION_NAME, null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID), isExclusionMessage: isExclusionMessage);

                                var s2smessage151 = ToPlayerUpdateS2SMessage151(playerObj.PropertyID, out messageID, playerObj.PropertyIDCode);
                                outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage>(s2smessage151, S2SVersion.S2S151);
                                OutboundMessagePublisher.PublishMessage(messageID, playerObj.PropertyID, _playerId, playerModValue, ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PlayerUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.KIOSK_APPLICATION_NAME, null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID), isExclusionMessage: isExclusionMessage);
                            }

                            //Sync Player Pin
                            var playerPin = _playerDAL.usp_UC_PL_PlayerPIN_GetAll(null, _playerId);
                            if (playerPin != null && playerPin.Count > 0)
                            {
                                SyncPlayerPin(playerPin.First().PlayerPIN, playerObj.PropertyID, true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
        }

        /// <summary>
        /// Synchronizes the player pin.
        /// </summary>
        /// <param name="pin">The pin.</param>
        /// <param name="sourcePropertyId">The source property identifier.</param>
        /// <param name="isForeignEnrollment">if set to <c>true</c> [is foreign enrollment].</param>
        public void SyncPlayerPin(string pin, long sourcePropertyId, bool isForeignEnrollment = false)
        {
            long messageId = 0;
            int playerModValue;

            try
            {
                UC_X_Config pushEnginePlayerModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PLAYERMOD);
                UC_X_Config pushEnginePropertyModConfig = LoadConfigurationByName(ConfigSectionNames.PUSH_ENGINE_TOTAL_PROPERTYMOD);

                if (pushEnginePlayerModConfig != null && pushEnginePropertyModConfig != null)
                {
                    _pushEngineTotalPlayerMOD = SafeDataUtil.SafeInt(pushEnginePlayerModConfig.ConfigValue1);
                    _pushEngineTotalPropertyMOD = SafeDataUtil.SafeInt(pushEnginePropertyModConfig.ConfigValue1);
                    playerModValue = SafeDataUtil.SafeInt(_playerId % _pushEngineTotalPlayerMOD);

                    List<UC_X_Property> otherATIPropertyList = _playerDAL.usp_UC_GetOther_Player_Properties(_propertyId, _playerId, GlobalConstants.ATI);
                    List<UC_X_Property> otherBallyPropertyList = _playerDAL.usp_UC_GetOther_Player_Properties(_propertyId, _playerId, "BALLY");

                    if (isForeignEnrollment)
                    {
                        otherATIPropertyList = _config.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(sourcePropertyId, GlobalConstants.ATI);
                        otherBallyPropertyList = _config.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(sourcePropertyId, "BALLY");
                    }

                    string propCode = string.Empty;
                    UC_X_Property propertyDetail = _config.usp_UC_X_Property_GetByKey(sourcePropertyId);
                    propCode = propertyDetail.CorpProp;

                    PinTransaction cardCreateUpdateObj = new PinTransaction();
                    cardCreateUpdateObj.GamingDateTime = DateTime.Now;
                    cardCreateUpdateObj.IsPinCreate = true;
                    cardCreateUpdateObj.Pin = pin;
                    cardCreateUpdateObj.PinActive = true;
                    cardCreateUpdateObj.PlayerID = _playerId;
                    cardCreateUpdateObj.PlayerMod = playerModValue;
                    cardCreateUpdateObj.PropertyID = sourcePropertyId;
                    cardCreateUpdateObj.PropertyIDCode = propCode;
                    cardCreateUpdateObj.TransactionType = ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PinCreate;
                    cardCreateUpdateObj.TransactionVersion = S2SVersion.S2S151;
                    cardCreateUpdateObj.TransDateTime = DateTime.Now;
                    cardCreateUpdateObj.TransStation = _transStation;
                    cardCreateUpdateObj.TrTransEmployee = _transEmployee;
                    cardCreateUpdateObj.UnivPlayerID = _universalPlayerId;

                    string outBoundMessage = string.Empty;
                    foreach (UC_X_Property property in otherATIPropertyList)
                    {
                        var s2smessage126 = ToPinCreateS2SMessage126(cardCreateUpdateObj, false, out messageId, property);

                        outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126);

                        OutboundMessagePublisher.PublishMessage(messageId, property.PropertyID, _playerId, playerModValue, ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PinUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.KIOSK_APPLICATION_NAME, null, null, "N", PUSHPropertyMODValue(property.PropertyID));
                    }

                    foreach (UC_X_Property property in otherBallyPropertyList)
                    {
                        var s2smessage151 = ToPinUpdateS2SMessage151(cardCreateUpdateObj, true, out messageId, property);

                        outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.s2sMessage>(s2smessage151, S2SVersion.S2S151);

                        OutboundMessagePublisher.PublishMessage(messageId, property.PropertyID, _playerId, playerModValue, ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PinUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, GlobalConstants.KIOSK_APPLICATION_NAME, null, null, "N", PUSHPropertyMODValue(property.PropertyID));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
        }
        #endregion

        #region Private Methods
        private UC_X_Config LoadConfigurationByName(string configurationName)
        {
            UC_X_Config config = _config.usp_UC_X_Config_GetFirst(null, configurationName);
            return config;
        }

        private List<UC_X_ConfigDetail> LoadConfigurationDetailsByConfigurationName(string configurationName)
        {
            List<UC_X_ConfigDetail> configList = null;
            UC_X_Config config = LoadConfigurationByName(configurationName);
            if (config != null)
            {
                configList = _config.usp_UC_X_ConfigDetail_GetAll(null, config.ConfigID);
            }
            return configList;
        }

        public int PUSHPropertyMODValue(long propertyID)
        {
            return (int)propertyID % _pushEngineTotalPropertyMOD;
        }        

        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage ToPlayerUpdateS2SMessage151(long propertyId, out long messageID, string propId = "")
        {
            string propCode = propId;
            string title = null;
            ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage();

            result.s2sHeader = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessageS2sHeader();
            result.s2sHeader.fromSystem = PropertyUtils.UniversalPropertyOutboundHost(propertyId);
            result.s2sHeader.toSystem = PropertyUtils.PropertyInboundHost(propertyId);
            messageID = result.s2sHeader.messageId = _config.usp_UC_X_GetNewSequenceNumber();
            result.s2sHeader.dateTimeSent = (DateTime)ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now);

            result.s2sBody = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessageS2sBody();
            result.s2sBody.playerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfo();
            result.s2sBody.playerInfo.transDateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;
            result.s2sBody.playerInfo.transStation = _transStation;
            result.s2sBody.playerInfo.transEmployee = _transEmployee;
            result.s2sBody.playerInfo.gameDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;
            result.s2sBody.playerInfo.dateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;

            result.s2sBody.playerInfo.modifyPlayerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfo();

            UC_PL_Player player = _playerBll.GetPlayerWithPlayerID(_playerId);
            UC_X_Title playerTitle = _playerBll.GetTitleWithPlayerTitleID(player.TitleID ?? 0);
            if (playerTitle != null)
                title = playerTitle.Title;

            bool success = PopulateUpdatePlayerStructureFromDB(_playerId, _universalPlayerId, propertyId, propCode, ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PlayerUpdate, result, null, _profileChanged, _addressChanged, _emailChanged, _identChanged, _stopChanged, _phoneChanged, _clubChanged, false, (title != null && title.Trim() == string.Empty) ? true : false);

            return result;
        }

        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage ToPlayerUpdateS2SMessage126(long propertyID, out long messageID, string propId = "")
        {
            string propCode = propId;

            ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage();

            var player = _playerBll.GetPlayerWithPlayerID(_playerId);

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

            header.messageId = _config.usp_UC_X_GetNewSequenceNumber();
            messageID = header.messageId;
            header.dateTimeSent = Convert.ToDateTime(DateTime.Now.ToString(GlobalConstants.UtcDateTimeFormat));


            patron.gameDate = (DateTime.Now).ToString(GlobalConstants.UtcDateTimeFormat);
            patron.dateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.UtcNow;
            patron.commandId = header.messageId;
            patron.timeToLive = GatewayServiceConfig.BALLY_TimeToLive(ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PlayerUpdate);
            patron.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request;

            patron.sessionRetry = 0;

            updatePatron.patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.update;
            updatePatron.patronTransData.transDateTime = Convert.ToDateTime((DateTime.Now).ToString(GlobalConstants.UtcDateTimeFormat));
            updatePatron.patronTransData.transStation = "UNIV";
            updatePatron.patronTransData.postedBy = "UNIV";
            updatePatron.patronTransData.approvedBy = "";

            patronInfo.patronId = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronId();
            patronInfo.patronId.Value = _universalPlayerId;

            patronProfile.profileBirthday = DateUtils.GetSafeDate(player.BirthDate) ?? DateTime.Now;
            patronProfile.profileBirthdaySpecified = true;

            patronProfile.profileActive = true;

            #region

            #region Profile
            {
                if (_profileChanged)
                {
                    patronProfile.profileFirstName = SafeDataUtil.SafeString(player.FirstName).Trim().ToUpper();
                    patronProfile.profileLastName = SafeDataUtil.SafeString(player.LastName).Trim().ToUpper();
                    patronProfile.profileFullName = SafeDataUtil.SafeString(player.FullName).Trim().ToUpper();
                    patronProfile.profileSuffix = SafeDataUtil.SafeString(player.Suffix).Trim().ToUpper();

                    UC_X_Title xTitle = _playerBll.GetTitleWithPlayerTitleID(player.TitleID ?? 0);
                    UC_X_Title xNewTitle = null;


                    if (xTitle != null)
                    {
                        xNewTitle = _playerBll.GetTitleWithPropertyAndMasterTitle(propertyID, (long)xTitle.TitleMasterID);

                        if (xNewTitle != null)
                            patronProfile.profileTitle = SafeDataUtil.SafeStringNull(xNewTitle.Title).Trim();
                    }
                    else
                        patronProfile.profileTitle = null;


                    patronProfile.profilePreferred = SafeDataUtil.SafeString(player.PreferredName).Trim().ToUpper();
                    patronProfile.profileMiddleName = SafeDataUtil.SafeString(player.MiddleName).Trim().ToUpper();

                    var physDesc = _playerBll.GetPlayerPhysicalDesc(player.PlayerID);
                    if ((physDesc != null) && (String.IsNullOrEmpty(physDesc.GenderType) == false))
                    {
                        patronProfile.genderType = _playerBll.DBGenderTypeToATIGenderType(physDesc.GenderType.Trim());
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
                if (_addressChanged)
                {
                    List<UC_PL_Address> playerAddresses = GetConvertedAddress();

                    if (playerAddresses != null && playerAddresses.Any())
                    {

                        playerAddresses = ValidateAddresses(playerAddresses);

                        var objPatronProfileList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddress>();

                        foreach (UC_PL_Address address in playerAddresses)
                        {
                            var objPatronProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddress();

                            var addresstype = _playerBll.GetPlayerAddressTypeWithTypeID(address.AddressTypeID.Value, propertyID);
                            if (addresstype.AddressTypeMasterID == _mailing.AddressTypeMasterID)
                                objPatronProfile.patronAddressId = _mailing.AddressType;
                            else
                                objPatronProfile.patronAddressId = _business.AddressType;

                            objPatronProfile.addressCity = address.City.Trim();

                            objPatronProfile.addressLine = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressLine[3];
                            objPatronProfile.addressLine[0] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressLine();
                            objPatronProfile.addressLine[0].Value = SafeDataUtil.SafeString(address.Address1.Trim());
                            objPatronProfile.addressLine[0].line = 0;

                            objPatronProfile.addressLine[1] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressLine();
                            objPatronProfile.addressLine[1].Value = SafeDataUtil.SafeString(address.Address2.Trim());
                            objPatronProfile.addressLine[1].line = 1;

                            objPatronProfile.addressLine[2] = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressLine();
                            objPatronProfile.addressLine[2].Value = SafeDataUtil.SafeString(address.Address3.Trim());
                            objPatronProfile.addressLine[2].line = 2;

                            var country = _playerBll.GetSendingCountryType(propertyID, address.CountryCodeID ?? 0);
                            if (country != null)
                                objPatronProfile.countryId = country.CountryCode;

                            objPatronProfile.postCodeId = SafeDataUtil.SafeString(address.ZipCode.Trim());

                            var state = _playerBll.GetPlayerStateWithCountryID(address.StateCodeID ?? 0);
                            if (state != null)
                                objPatronProfile.stateProvId = SafeDataUtil.SafeStringNull(state.StateCode);

                            objPatronProfile.addressMailCode = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressMailCode.Complete;

                            //Added For Returned field added
                            objPatronProfile.addressRtnMail = address.Returned ?? false;
                            objPatronProfile.addressActive = address.Active ?? false;
                            objPatronProfile.addressPrimary = address.Primary ?? false;
                            objPatronProfile.addressMailTo = address.Active ?? false;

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
                if (_phoneChanged)
                {
                    List<UC_PL_Phone> playerPhonees = _playerBll.GetPlayerPhoneWithPlayerID(_playerId);
                    if (playerPhonees != null && playerPhonees.Any())
                    {
                        playerPhonees.RemoveAll(X => (X.Active ?? false) == false);

                        var objPatronPhoneList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronPhone>();
                        foreach (UC_PL_Phone Phone in playerPhonees)
                        {
                            var Phonetype = _playerBll.GetPlayerPhoneTypeWithTypeID(Phone.PhoneTypeID ?? 0, propertyID);
                            if (Phonetype != null)
                            {
                                var objPatronPhone = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronPhone();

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
                if (_emailChanged)
                {
                    List<UC_PL_Email> playerEmailes = _playerBll.GetPlayerEmailWithPlayerID(_playerId);
                    if (playerEmailes != null && playerEmailes.Any())
                    {
                        var objPatronEmailList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronEmail>();

                        for (var iCount = 0; iCount < playerEmailes.Count; ++iCount)
                        {
                            var emailType = _playerBll.GetPlayerEmailTypeWithTypeID(playerEmailes[iCount].EmailTypeID ?? 0, propertyID);

                            if (emailType != null)
                            {
                                var objPatronEmail = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronEmail();
                                objPatronEmail.emailAddress = playerEmailes[iCount].EmailAddress.Trim();
                                objPatronEmail.emailActive = playerEmailes[iCount].Active ?? false;
                                objPatronEmail.emailPrimary = playerEmailes[iCount].Primary ?? false;
                                objPatronEmail.emailExclude = playerEmailes[iCount].ExcludeEmail ?? false;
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
                if (_identChanged)
                {
                    List<UC_PL_Identification> playerIdentes = _playerBll.GetPlayerIdentificationWithPlayerID(_playerId);
                    if (playerIdentes != null && playerIdentes.Any())
                    {
                        List<UC_X_IdentificationTypeMaster> lstIdentificationTypeMaster = _playerBll.GetIdentificationTypeMaster();
                        bool IsSSN;
                        var objPatronIdentList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronIdent>();
                        for (var iCount = 0; iCount < playerIdentes.Count; ++iCount)
                        {
                            var idnt = _playerBll.GetPlayerIdentWithIdentTypeID((long)(SafeDataUtil.SafeLong(playerIdentes[iCount].IdentificationTypeID)), propertyID);
                            if (idnt != null)
                            {
                                IsSSN = lstIdentificationTypeMaster?.FirstOrDefault(x => x.IdentificationTypeMasterID == idnt.IdentificationTypeMasterID)?.IsSSN ?? false;
                                var objPatronIdent = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronIdent();

                                var country = _playerBll.GetPlayerDestinationCountryCode((long)(SafeDataUtil.SafeLong(playerIdentes[iCount].CountryCodeID)), propertyID);
                                if (country != null)
                                    objPatronIdent.countryId = country.CountryCode;

                                //Not setting ExpirationDate and State in case of Identification type is SSN
                                if (!IsSSN)
                                {
                                    var expDate = DateUtils.GetSafeDate(playerIdentes[iCount].ExpireDate);
                                    if (expDate != null)
                                        objPatronIdent.identExp = (playerIdentes[iCount].ExpireDate.Value.Date == DateUtils.FirstSqlServerDate()) ? DateTime.MinValue : playerIdentes[iCount].ExpireDate.Value; ;
                                    objPatronIdent.identExpSpecified = expDate != null;

                                    var state = _playerBll.GetPlayerStateWithCountryID((long)(SafeDataUtil.SafeLong(playerIdentes[iCount].StateCodeID)));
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
                if (_stopChanged)
                {
                    IExclusionManager _exclusionManager = new ExclusionManager(GlobalConstants.PennDB);
                    List<PlayerStopInfo> stopDetails = _exclusionManager.GetPlayerStopCodes(_playerId, null, patron.propertyId, string.Empty);
                    int dapCount = stopDetails.IsNullOrEmpty() ? 0 : stopDetails.Count;
                    if (dapCount > 0)
                    {
                        int nextIndex = 0;
                        patronInfo.patronStop = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronStop[dapCount];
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

                if (_clubChanged)
                {
                    UC_PL_Tier playerTier = _playerBll.GetPlayerTier(_playerId);
                    UC_X_Tier tier = null;
                    if (playerTier != null)
                    {
                        tier = _playerBll.GetTier(playerTier.TierID);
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

                    ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom playerCardCustom = null;
                    UC_PL_Card playerCard = _playerBll.GetPlayerCard(_playerId, true);
                    playerCardCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom();
                    playerCardCustom.patronCustomId = "cardSuffix";

                    if (playerCard != null)
                        playerCardCustom.patronCustomValue = SafeDataUtil.SafeString(playerCard.CardSuffix);

                    if (String.IsNullOrEmpty(playerCardCustom.patronCustomValue))
                        playerCardCustom.patronCustomValue = "0";

                    patronInfo.patronCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom[1];
                    patronInfo.patronCustom[0] = playerCardCustom;
                }
            }
            #endregion



            ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom playerPropertyCustom = null;


            if (playerPropertyCustom != null)
            {
                patronInfo.patronCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom[1];
                patronInfo.patronCustom[0] = playerPropertyCustom;
            }


            #endregion


            return result;
        }

        private bool PopulateUpdatePlayerStructureFromDB(long playerId, string univPlayerId, long propertyId, string propertyCode, ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType transactionType, ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.s2sMessage objResponse, long? transactionID, bool includeProfileChanged = true, bool includeAddress = true, bool includeEmail = true, bool includeIdent = true, bool includeStop = true, bool includePhone = true, bool includeCard = true, bool includePin = true, bool blankTitle = false, long OriginatingPropertyID = 0)
        {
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

            var player = _playerBll.GetPlayerWithPlayerID(playerId);
            var flags = _playerDAL.USP_UC_PL_ExternalFlags_Get(playerId, propertyId);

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

                UC_X_Title xTitle = _config.usp_UC_X_Title_GetByKey(player.TitleID);
                UC_X_Title xNewTitle = null;

                if (xTitle != null)
                    xNewTitle = _config.usp_UC_X_Title_GetFirst(null, null, null, propertyId, null, xTitle.TitleMasterID);
                else
                    _config.usp_UC_L_LawsProcess_AddLog(transactionID, "Error", "Title information not available with Player record.");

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

                var physDesc = _playerDAL.usp_UC_PL_PhysicalDesc_GetFirst(null, player.PlayerID);
                if (physDesc != null)
                {
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.eyeColor = physDesc.PlayerEyeColor;
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.genderType = _playerBll.DBGenderTypeToBallyGenderType(physDesc.GenderType);
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.hairColor = physDesc.PlayerHairColor;
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerHeight = SafeDataUtil.SafeLong(physDesc.PlayerHeight);
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerHeightSpecified = (objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerHeight != 0);
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerWeight = SafeDataUtil.SafeLong(physDesc.PlayerWeight);
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerWeightSpecified = (objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerWeight != 0);
                }
            }

            UC_PL_DomProp plDompProp = _playerBll.GetPlayerDompProp(playerId);
            if (plDompProp != null)
            {
                string corpProp = PropertyUtils.PropertyCodeFromId(plDompProp.DominantProperty ?? 0);
                if (corpProp != null && corpProp != string.Empty)
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.playerProperty = corpProp;
            }

            #region Clubs
            if (includeCard)
            {
                UC_PL_Tier playerTier = _playerBll.GetPlayerTier(playerId);
                UC_X_Tier tier = null;
                if (playerTier != null)
                {
                    tier = _playerBll.GetTier(playerTier.TierID);
                }

                if (tier != null)
                {
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerClub();

                    UC_PL_Card playerCard = _playerBll.GetPlayerCard(playerId, true);

                    if (PropertyUtils.PropertyVersion(propertyId) == S2SVersion.S2S126)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.clubId = tier.ATITierID;
                    }
                    else
                    {
                        if (playerCard != null)
                            objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.clubId = SafeDataUtil.SafeStringNull(SafeDataUtil.SafeString(playerCard.CardID));
                    }

                    if (playerTier.ExpirationDate != null)
                    {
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

                    // always set effective date to DateTime.Now and always send it
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubEffDate = DateTime.Now;
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.playerClubEffDateSpecified = true;

                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.clubName = tier.TierName;


                    if (playerCard != null)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerClub.cardSuffix = SafeDataUtil.SafeInt(playerCard.CardSuffix);
                    }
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

                if (playerAddresses != null && playerAddresses.Any())
                {
                    var objPatronAddressList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerAddress>();

                    ValidateAddresses(player.PlayerID, playerAddresses, propertyId);

                    foreach (UC_PL_Address address in playerAddresses)
                    {
                        var addresstype = _playerBll.GetPlayerAddressTypeWithTypeID(address.AddressTypeID ?? 0, propertyId);
                        if (addresstype != null)
                        {
                            var objPatronAddress = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerAddress();

                            objPatronAddress = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerAddress();

                            if (SafeDataUtil.SafeString(address.City).Trim() != string.Empty)
                                objPatronAddress.addressCity = address.City.Trim();


                            if (SafeDataUtil.SafeString(address.Address1).Trim() != string.Empty)
                                objPatronAddress.addressLine1 = address.Address1.Trim();


                            //Added For Returned field added
                            objPatronAddress.returnedMail = address.Returned ?? false;
                            objPatronAddress.returnedMailSpecified = true;

                            if (SafeDataUtil.SafeString(address.Address2).Trim() != string.Empty)
                                objPatronAddress.addressLine2 = address.Address2.Trim();

                            if (SafeDataUtil.SafeString(address.Address3).Trim() != string.Empty)
                                objPatronAddress.addressLine3 = address.Address3.Trim();

                            if (SafeDataUtil.SafeString(address.ZipCode).Trim() != string.Empty)
                                objPatronAddress.postCode = address.ZipCode.Trim();

                            // zip + 4 processing
                            if (SafeDataUtil.SafeString(address.ZipPlusFour).Trim() != string.Empty)
                                objPatronAddress.postCodeExt = address.ZipPlusFour.Trim();

                            objPatronAddress.primaryAddress = address.Primary ?? false;
                            objPatronAddress.primaryAddressSpecified = true;
                            objPatronAddress.mailToAddress = address.Active ?? false;
                            objPatronAddress.mailToAddressSpecified = true;

                            if (addresstype != null)
                            {
                                objPatronAddress.addressType = addresstype.AddressType;
                                objPatronAddress.addressId = addresstype.AddressTypeDesc;
                            }

                            var country = _playerBll.GetSendingCountryType(propertyId, address.CountryCodeID ?? 0);
                            if (country != null)
                                objPatronAddress.countryCode = country.CountryCode;

                            var state = _playerBll.GetPlayerStateWithCountryID(address.StateCodeID ?? 0);
                            if (state != null)
                                objPatronAddress.stateProvCode = SafeDataUtil.SafeString(state.StateCode);

                            if (flags.Exists(f => f.ExternalFlagType == ExternalFlagTypes.ADDRESS && f.ExternalFlag == objPatronAddress.addressType))
                                objPatronAddress.addressStatus = flags.Find(f => f.ExternalFlagType == ExternalFlagTypes.ADDRESS && f.ExternalFlag == objPatronAddress.addressType).ExternalFlagValue;

                            objPatronAddressList.Add(objPatronAddress);
                        }
                    }

                    if (objPatronAddressList != null && objPatronAddressList.Count > 0)
                    {
                        objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerAddress = objPatronAddressList.ToArray<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerAddress>();
                    }
                }
            }

            #endregion

            if (includeEmail)
            {
                List<UC_PL_Email> playerEmailes = _playerBll.GetPlayerEmailWithPlayerID(playerId);
                if (playerEmailes != null && playerEmailes.Any())
                {

                    var objPatronEmailList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerEmail>();
                    for (var iCount = 0; iCount < playerEmailes.Count; ++iCount)
                    {
                        var emailType = _playerBll.GetPlayerEmailTypeWithTypeID(playerEmailes[iCount].EmailTypeID ?? 0, propertyId);
                        if (emailType != null)
                        {
                            var objPatronEmail = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerEmail();

                            string ContactTypeName = playerEmailes[iCount].Name;
                            UC_X_Config contactValueConfig = LoadConfigurationByName("POPULATEEMPTYCONTACTVALUE");
                            string ConfigValue = contactValueConfig != null ? contactValueConfig.ConfigValue1 : string.Empty;

                            if ((ContactTypeName == "X" || ContactTypeName == "R") && ConfigValue == "Y")
                                objPatronEmail.emailAddress = string.Empty;
                            else
                                objPatronEmail.emailAddress = playerEmailes[iCount].EmailAddress;

                            objPatronEmail.emailStatus = ContactTypeName;
                            objPatronEmail.excludeEmail = playerEmailes[iCount].ExcludeEmail ?? false;
                            if (emailType != null)
                            {
                                objPatronEmail.emailId = emailType.EmailType;
                            }
                            objPatronEmailList.Add(objPatronEmail);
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
                List<UC_PL_Identification> playerIdentes = _playerBll.GetPlayerIdentificationWithPlayerID(playerId);

                if (playerIdentes != null && playerIdentes.Any())
                {
                    List<UC_X_IdentificationTypeMaster> lstIdentificationTypeMaster = _playerBll.GetIdentificationTypeMaster();
                    bool IsSSN;
                    var objPatronIdentList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerIdent>();

                    for (var iCount = 0; iCount < playerIdentes.Count; ++iCount)
                    {
                        var idnt = _playerBll.GetPlayerIdentWithIdentTypeID((long)(playerIdentes[iCount].IdentificationTypeID ?? 0), propertyId);
                        if (idnt != null)
                        {
                            IsSSN = lstIdentificationTypeMaster?.FirstOrDefault(x => x.IdentificationTypeMasterID == idnt.IdentificationTypeMasterID)?.IsSSN ?? false;

                            var objPatronIdent = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerIdent();

                            var country = _playerBll.GetPlayerDestinationCountryCode((long)(playerIdentes[iCount].CountryCodeID ?? 0), propertyId);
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

                                var state = _playerBll.GetPlayerStateWithCountryID((long)(playerIdentes[iCount].StateCodeID ?? 0));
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
                List<UC_PL_Phone> playerPhonees = _playerBll.GetPlayerPhoneWithPlayerID(playerId);

                if (playerPhonees != null && playerPhonees.Any())
                {
                    playerPhonees.RemoveAll(X => (X.Active ?? false) == false);

                    var objPatronPhoneList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerPhone>();
                    foreach (UC_PL_Phone Phone in playerPhonees)
                    {
                        var Phonetype = _playerBll.GetPlayerPhoneTypeWithTypeID(Phone.PhoneTypeID ?? 0, propertyId);
                        if (Phonetype != null)
                        {
                            string ContactTypeName = Phone.Name;

                            UC_X_Config contactValueConfig = LoadConfigurationByName("POPULATEEMPTYCONTACTVALUE");
                            string ConfigValue = contactValueConfig != null ? contactValueConfig.ConfigValue1 : string.Empty;

                            var objPatronPhone = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerPhone();
                            objPatronPhone.callToPhone = Phone.CallToPhone ?? false;
                            objPatronPhone.callToPhoneSpecified = true;
                            objPatronPhone.phoneCountry = Phone.PhoneCountry;
                            objPatronPhone.excludePhone = Phone.ExcludePhone ?? false;
                            if ((ContactTypeName == "X" || ContactTypeName == "R") && ConfigValue == "Y")
                                objPatronPhone.phoneNumber = string.Empty;
                            else
                                objPatronPhone.phoneNumber = string.Concat(SafeDataUtil.SafeString(Phone.PhoneAreaCode), SafeDataUtil.SafeString(Phone.PhoneNumber));

                            objPatronPhone.primaryPhone = Phone.Primary ?? false;
                            objPatronPhone.primaryPhoneSpecified = true;

                            if (Phonetype != null)
                            {
                                objPatronPhone.phoneId = Phonetype.PhoneTypeDesc;
                                objPatronPhone.phoneType = Phonetype.PhoneType;
                            }

                            objPatronPhone.phoneStatus = ContactTypeName;
                            objPatronPhoneList.Add(objPatronPhone);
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
                IExclusionManager _exclusionManager = new ExclusionManager(GlobalConstants.PennDB);
                List<PlayerStopInfo> stopDetails = _exclusionManager.GetPlayerStopCodes(playerId, null, objResponse.s2sBody.playerInfo.propertyId, string.Empty);
                int dapCount = stopDetails.IsNullOrEmpty() ? 0 : stopDetails.Count;
                if (dapCount > 0)
                {
                    int nextIndex = 0;
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerStop = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerStop[dapCount];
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
                UC_PL_PlayerPIN playerPin = _playerBll.GetPlayerPINWithPlayerID(playerId);
                if (playerPin != null && playerPin.PlayerPIN != string.Empty)
                {
                    if (objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile == null) objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyModifyPlayerInfoRequest.playerInfoModifyPlayerInfoPlayerProfile();
                    objResponse.s2sBody.playerInfo.modifyPlayerInfo.playerProfile.pinNumber = SafeDataUtil.SafeString(playerPin.PlayerPIN);
                }
            }

            return true;
        }

        private List<UC_PL_Address> GetConvertedAddress()
        {
            List<UC_PL_Address> playerAddress = new List<UC_PL_Address>();

            try
            {
                var addresses = _playerDAL.GetPlayerAddress(_playerId);

                addresses = addresses.Where(X => !X.IsTempAddress || (X.IsTempAddress && X.TempAddressStartDateTime <= DateTime.Now && X.TempAddressEndDateTime >= DateTime.Now)).ToList();

                var tempAddresses = addresses.Where(X => X.IsTempAddress).Select(A => A.AddressType).ToList();

                addresses.RemoveAll(X => !X.IsTempAddress && tempAddresses.Contains(X.AddressType));

                foreach (PatronAddress address in addresses)
                {
                    playerAddress.Add(new UC_PL_Address
                    {
                        PlayerAddrID = address.ID,
                        AddressTypeID = address.AddressTypeID,
                        City = address.City,
                        Address1 = address.Address1,
                        Address2 = address.Address2,
                        Address3 = address.Address3,
                        Returned = address.Bad,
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
                _logger.Error(ex.ToString());
            }

            return playerAddress;
        }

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
                        var addressType = _config.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 1, PropertyID: propertyId);
                        playerAddresses.RemoveAt(1);
                        address1.AddressTypeID = addressType.AddressTypeID;
                    }
                }
                else if (playerAddresses.Count == 1)
                {
                    // if 1 address and resi (i.e. addressTypeMaster = 1), set to S2S_home
                    // if 1 address and mail (i.e. addressTypeMaster = 3), set to S2S_business

                    // get address type to send 
                    var homeAddrType = _config.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 1, PropertyID: propertyId);
                    var businessAddrType = _config.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 3, PropertyID: propertyId);

                    if (homeAddrType == null)
                        _pennUnivDB.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "No address type found with master=1 for this propertyId");
                    else
                    {
                        var currentAddressType = _config.usp_UC_X_AddressType_GetFirst(AddressTypeID: playerAddresses[0].AddressTypeID);
                        if (currentAddressType == null)
                            _pennUnivDB.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "No address type found in player's address record");
                        else
                        {
                            if (currentAddressType.AddressTypeMasterID == 1)
                                playerAddresses[0].AddressTypeID = homeAddrType.AddressTypeID;
                            else if (currentAddressType.AddressTypeMasterID == 3)
                                playerAddresses[0].AddressTypeID = businessAddrType.AddressTypeID;
                            else
                                _pennUnivDB.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "player's address record type has invalid master type id");
                        }
                    }
                }
            }
        }

        private long GetPropertyIDFromAddressTypeID(long addressTypeID)
        {
            var addressType = _config.usp_UC_X_AddressType_GetFirst(AddressTypeID: addressTypeID);

            return addressType.PropertyID.Value;
        }

        private UC_X_AddressType GetMailingAddressType()
        {
            return _config.usp_UC_X_AddressType_GetFirst(PropertyID: _propertyId, AddressTypeMasterID: 1);
        }

        private UC_X_AddressType GetBusinessAddressType()
        {
            return _config.usp_UC_X_AddressType_GetFirst(PropertyID: _propertyId, AddressTypeMasterID: 3);
        }

        public List<UC_PL_Address> ValidateAddresses(List<UC_PL_Address> playerAddresses, long? transactionId = null)
        {
            long sourcePropertyId = GetPropertyIDFromAddressTypeID(playerAddresses[0].AddressTypeID.Value);

            // if source is ATI, ensure outbound records match the following
            // 
            if (PropertyUtils.IsATIProperty(sourcePropertyId))
                return playerAddresses;

            // this address list is sourced from a Bally property, so use the following rules to convert to an ATI source
            if (playerAddresses.Count == 1)
            {
                // if the address is a HOME address
                if (IsMailingAddress(playerAddresses[0])) // mailing is considered 'home' in ati
                {
                    // send two addresses to the ATI property, one as "mail" and one as "resi"
                    var cur = playerAddresses[0];
                    var newAddressList = new List<UC_PL_Address>();
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = _mailing.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = _business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = false, Returned = cur.Returned });

                    // send updated address list
                    return newAddressList;
                }
                else
                {
                    // send a single address to the ATI property as mail only
                    var cur = playerAddresses[0];
                    var newAddressList = new List<UC_PL_Address>();
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = _business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });

                    // send updated address list
                    return newAddressList;
                }
            }
            else if (playerAddresses.Count == 2)
            {
                // if no primary address is set, log and make no changes
                if (!playerAddresses.Exists(a => a.Primary.Value))
                {
                    _pennUnivDB.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, transactionId, playerAddresses[0].PlayerID, null, _propertyId, null, null, null, null, "Player has no primary address.");
                }
                else
                {
                    // get the first primary address
                    var primary = playerAddresses.First(a => a.Primary.Value);
                    var newAddressList = new List<UC_PL_Address>();
                    if (IsMailingAddress(primary))
                    {
                        // send two addresses to the ATI property, one as "mail" and one as "resi"
                        var cur = primary;
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = _mailing.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = _business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = false, Returned = cur.Returned });
                    }
                    else // the primary address is a business address
                    {
                        var resi = playerAddresses.First(a => a.Primary.Value == false); // get the other address
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = _business.AddressTypeID, Address1 = primary.Address1, Address2 = primary.Address2, Address3 = primary.Address3, City = primary.City, CountryCodeID = primary.CountryCodeID, StateCodeID = primary.StateCodeID, ZipCode = primary.ZipCode, ZipPlusFour = primary.ZipPlusFour, Active = primary.Active, Primary = true, Returned = primary.Returned });
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = _mailing.AddressTypeID, Address1 = resi.Address1, Address2 = resi.Address2, Address3 = resi.Address3, City = resi.City, CountryCodeID = resi.CountryCodeID, StateCodeID = resi.StateCodeID, ZipCode = resi.ZipCode, ZipPlusFour = resi.ZipPlusFour, Active = resi.Active, Primary = false, Returned = resi.Returned });
                    }

                    return newAddressList;
                }
            }

            return playerAddresses;
        }

        private bool IsMailingAddress(UC_PL_Address address)
        {
            var type = _config.usp_UC_X_AddressType_GetFirst(AddressTypeID: address.AddressTypeID);
            return (type != null && type.AddressTypeMasterID == 1);
        }

        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage ToPlayerEnrollmentS2SMessage126(ForeignEnrollTransaction obj, out long messageID, string propId = "")
        {

            ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage();
            UC_PL_Player player = null;

            if (obj.UnivPlayerID == null || obj.UnivPlayerID.Trim() == string.Empty)
            {
                player = _playerDAL.usp_UC_PL_Player_GetByKey(SafeDataUtil.SafeLong(obj.PlayerID));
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
                player = _playerDAL.usp_UC_PL_Player_GetByKey(SafeDataUtil.SafeLong(obj.PlayerID));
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

            if (patron.propertyId == null || patron.propertyId.Trim() == string.Empty)
            {
                throw new ApplicationException("Property code does not exist.");
            }

            header.fromSystem = SafeDataUtil.SafeString(PropertyUtils.UniversalPropertyOutboundHost(patron.propertyId));
            header.toSystem = SafeDataUtil.SafeString(PropertyUtils.PropertyInboundHost(patron.propertyId));

            header.messageId = SafeDataUtil.SafeLong(_config.usp_UC_X_GetNewSequenceNumber());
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
            patronInfo.middleName = SafeDataUtil.SafeString(player.MiddleName).ToUpper();

            return result;
        }

        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessage ToPlayerEnrollmentS2SMessage151(ForeignEnrollTransaction obj, long PropertyIDToSend, out long messageID, string propId = "")
        {

            ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessage result = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessage();

            UC_PL_Player player = null;

            if (obj.UnivPlayerID == null || obj.UnivPlayerID.Trim() == string.Empty)
            {
                player = _playerDAL.usp_UC_PL_Player_GetByKey(SafeDataUtil.SafeLong(obj.PlayerID));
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
                player = _playerDAL.usp_UC_PL_Player_GetByKey(SafeDataUtil.SafeLong(obj.PlayerID));
                if (player != null)
                {
                    obj.UnivPlayerID = SafeDataUtil.SafeString(player.UniversalPlayerID);
                }
            }

            result.s2sHeader = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessageS2sHeader();
            result.s2sBody = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.s2sMessageS2sBody();
            var header = result.s2sHeader;

            result.s2sBody.playerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.playerInfo();
            var playerInfo = result.s2sBody.playerInfo;

            result.s2sBody.playerInfo.addPlayerInfo = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyAddPlayerRequest.playerInfoAddPlayerInfo();
            var addPlayerInfo = result.s2sBody.playerInfo.addPlayerInfo;

            long propertyID = PropertyIDToSend;
            playerInfo.propertyId = PropertyUtils.PropertyCodeFromId(propertyID);


            if (playerInfo.propertyId == null || playerInfo.propertyId.Trim() == string.Empty)
            {
                throw new ApplicationException("Property code does not exist.");
            }

            header.fromSystem = SafeDataUtil.SafeString(PropertyUtils.UniversalPropertyOutboundHost(playerInfo.propertyId));
            header.toSystem = SafeDataUtil.SafeString(PropertyUtils.PropertyInboundHost(playerInfo.propertyId));

            header.messageId = SafeDataUtil.SafeLong(_config.usp_UC_X_GetNewSequenceNumber());
            messageID = header.messageId;
            header.referenceMessageId = 0;
            header.referenceMessageIdSpecified = true;

            header.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(playerInfo.propertyId);

            playerInfo.gameDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateUtils.GetSafeDate(obj.GamingDateTime) ?? DateTime.Now) ?? DateTime.Now;

            playerInfo.dateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.Now;

            playerInfo.timeToLive = GatewayServiceConfig.BALLY_TimeToLive(ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PlayerEnrollment);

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


            UC_X_Title xTitle = _config.usp_UC_X_Title_GetByKey(player.TitleID);
            UC_X_Title xNewTitle = null;

            if (xTitle != null)
                xNewTitle = _config.usp_UC_X_Title_GetFirst(null, null, null, PropertyIDToSend, null, xTitle.TitleMasterID);
            else
                _config.usp_UC_L_LawsProcess_AddLog(null, "Error", "Title information not available with Player record.");

            if (xNewTitle != null)
                addPlayerInfo.playerProfile.title = SafeDataUtil.SafeString(xNewTitle.Title);
            else
                addPlayerInfo.playerProfile.title = null;

            return result;

        }

        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage ToPinCreateS2SMessage126(PinTransaction obj, bool isBally, out long messageID, UC_X_Property property = null)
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


            header.messageId = _config.usp_UC_X_GetNewSequenceNumber();
            messageID = header.messageId;
            header.referencemessageId = SafeDataUtil.SafeLong(messageID);
            header.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(currenPropId);


            if (property == null)
            {
                patron.propertyId = obj.PropertyIDCode;
                patron.commandId = header.messageId;
            }
            else
            {
                patron.propertyId = property.CorpProp;
                patron.commandId = header.messageId;
            }

            patron.dateTime = DateTime.Now;

            patron.timeToLive = GatewayServiceConfig.ATI_TimeToLive(ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PinCreate); ;
            patron.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request;

            patroninfo[0].patronId = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronId { Value = obj.UnivPlayerID.Trim() };
            patronPin.pinNumber = SafeDataUtil.SafeString(obj.Pin);
            patronPin.pinActive = true;

            if (obj.TransactionType == ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PinCreate)
                patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.add;
            else if (obj.TransactionType == ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PinUpdate)
                patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.update;

            patronTransData.transDateTime = obj.TransDateTime;
            patronTransData.transStation = "UNIV";
            patronTransData.postedBy = "UNIV";
            patronTransData.approvedBy = "";

            #endregion

            return result;
        }

        private ATI.Loyalty.Common.Shared.BusinessObjects.S2S151.BallyPinUpdateRequest.s2sMessage ToPinUpdateS2SMessage151(PinTransaction obj, bool isBally, out long messageID, UC_X_Property property = null)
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

            result.s2sHeader.messageId = _config.usp_UC_X_GetNewSequenceNumber();
            messageID = result.s2sHeader.messageId;
            result.s2sHeader.referenceMessageId = 0;//SafeDataUtil.SafeLong(inBoundMessage.s2sHeader.messageId)
            result.s2sHeader.referenceMessageIdSpecified = true;
            result.s2sHeader.dateTimeSent = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(currenPropId);

            if (property == null)
            {
                result.s2sBody.playerInfo.propertyId = obj.PropertyIDCode;
                result.s2sBody.playerInfo.commandId = result.s2sHeader.messageId;
            }
            else
            {
                result.s2sBody.playerInfo.propertyId = property.CorpProp;
                result.s2sBody.playerInfo.commandId = result.s2sHeader.messageId;
            }
            result.s2sBody.playerInfo.dateTime = DateTime.Now;

            result.s2sBody.playerInfo.transEmployee = "UNIV";
            result.s2sBody.playerInfo.commandId = messageID;
            result.s2sBody.playerInfo.commandIdSpecified = true;
            result.s2sBody.playerInfo.timeToLive = GatewayServiceConfig.BALLY_TimeToLive(ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType.PinCreate);
            result.s2sBody.playerInfo.timeToLiveSpecified = true;
            result.s2sBody.playerInfo.retryCount = 0;
            result.s2sBody.playerInfo.retryCountSpecified = true;
            result.s2sBody.playerInfo.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request.ToString();
            result.s2sBody.playerInfo.clientId = GatewayServiceConfig.BALLY_CLIENTID;
            result.s2sBody.playerInfo.clientType = GlobalConstants.S2S_SYSTEM;
            result.s2sBody.playerInfo.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.add.ToString();
            result.s2sBody.playerInfo.transDateTime = DateTime.Now;
            result.s2sBody.playerInfo.transApproved = "";
            result.s2sBody.playerInfo.modifyPlayerPin.playerId = obj.UnivPlayerID.Trim();
            result.s2sBody.playerInfo.modifyPlayerPin.playerPin.pinNumber = SafeDataUtil.SafeString(obj.Pin);
            result.s2sBody.playerInfo.modifyPlayerPin.playerPin.pinActive = true;
            #endregion

            return result;
        }
        #endregion
    }
}
