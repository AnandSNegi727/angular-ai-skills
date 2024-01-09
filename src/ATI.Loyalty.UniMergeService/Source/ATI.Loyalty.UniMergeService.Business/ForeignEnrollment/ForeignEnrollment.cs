using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration.Gateway;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Publisher;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using CommonSharedEntity = ATI.Loyalty.Common.Shared.Entity;
using UnityContainer = ATI.Loyalty.Common.Container;

namespace ATI.Loyalty.UniMergeService.Business.Foreign_Enrollment
{
    /// <summary>
    /// 
    /// </summary>
    public class ForeignEnrollment
    {
        #region Private constants
        /// <summary>
        /// The univ
        /// </summary>
        private const string UNIV = "UNIV";
        /// <summary>
        /// The card suffix
        /// </summary>
        private const string CARD_SUFFIX = "cardSuffix";
        /// <summary>
        /// The text zero
        /// </summary>
        private const string TXT_ZERO = "0";
        /// <summary>
        /// The action
        /// </summary>
        private const string ACTION = "Action";
        /// <summary>
        /// The long status
        /// </summary>
        private const string LONG_STATUS = "LongStatus";
        /// <summary>
        /// The merge action identifier
        /// </summary>
        private const string MERGE_ACTION_ID = "MergeActionID";
        /// <summary>
        /// The merge inquiry session identifier
        /// </summary>
        private const string MERGE_INQUIRY_SESSION_ID = "MergeEnquirySessionID";
        /// <summary>
        /// The outbound transaction identifier
        /// </summary>
        private const string OUTBOUND_TRANSACTION_ID = "OutboundTransactionID";
        /// <summary>
        /// The property identifier
        /// </summary>
        private const string PROPERTY_ID = "PropertyID";
        /// <summary>
        /// The reason comment
        /// </summary>
        private const string REASON_COMMENT = "ReasonComment";
        /// <summary>
        /// The survivor player identifier
        /// </summary>
        private const string SURVIVOR_PLAYER_ID = "SurvivorPlayerID";
        /// <summary>
        /// The victim player identifier
        /// </summary>
        private const string VICTIM_PLAYER_ID = "VictimPlayerID";
        /// <summary>
        /// The transaction date time
        /// </summary>
        private const string TRANSACTION_DATE_TIME = "TransactionDateTime";
        /// <summary>
        /// The status
        /// </summary>
        private const string STATUS = "Status";

        private IOutboundMessagePublisher _publisher;
        #endregion

        #region Private variables
        /// <summary>
        /// The database
        /// </summary>
        private IPennUnivDB db = null;
        private IConfig _config = null;
        private IPlayerDAL _playerDAL = null;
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
        /// The trans employee
        /// </summary>
        private string TransEmployee;
        /// <summary>
        /// The trans station
        /// </summary>
        private string TransStation;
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
        /// The uni merge service dal
        /// </summary>
        private IUniMergeServiceDAL _uniMergeServiceDAL;
        /// <summary>
        /// The logger
        /// </summary>
        private ILogger _logger;

        public IOutboundMessagePublisher OutboundMessagePublisher
        {
            get
            {
                if (_publisher == null)
                {
                    if (UnityContainer.Unity.IsRegistered<IOutboundMessagePublisher>())
                    {
                        _publisher = UnityContainer.Unity.Resolve<IOutboundMessagePublisher>();
                    }
                }
                return _publisher;
            }
        }

        private IRepositoryHelper _helper
        {
            get
            {
                return UnityContainer.Unity.Resolve<IRepositoryHelper>();
            }
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ForeignEnrollment" /> class.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="profileChanged">if set to <c>true</c> [profile changed].</param>
        /// <param name="addressChanged">if set to <c>true</c> [address changed].</param>
        /// <param name="emailChanged">if set to <c>true</c> [email changed].</param>
        /// <param name="identChanged">if set to <c>true</c> [ident changed].</param>
        /// <param name="stopChanged">if set to <c>true</c> [stop changed].</param>
        /// <param name="phoneChanged">if set to <c>true</c> [phone changed].</param>
        /// <param name="clubChanged">if set to <c>true</c> [club changed].</param>
        public ForeignEnrollment(long playerId, string universalPlayerId, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged, string createdBy )
        {            
            db = new PennUnivDB(_helper);
            _config = new ConfigDAL(_helper);
            _playerDAL = new PlayerDAL(_helper);            
            _propertyId = propertyId;
            _uniMergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();
            PlayerId = playerId;
            UniversalPlayerId = universalPlayerId;
            ProfileChanged = profileChanged;
            AddressChanged = addressChanged;
            EmailChanged = emailChanged;
            IdentChanged = identChanged;
            StopChanged = stopChanged;
            PhoneChanged = phoneChanged;
            ClubChanged = clubChanged;
            TransEmployee = createdBy;
            TransStation = string.Empty;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Enrolls the foreign player.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <exception cref="System.Exception">Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId
        /// or
        /// Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId</exception>
        public void EnrollForeignPlayer(MergeTransactionDetail data)
        {
            long outBoundTransactionID = 0;
            long updateOutBoundTransactionID = 0;

            DateTimeOffset dtmDefaultValue;
            DateTimeOffset.TryParse(DateTime.Now.ToString(), out dtmDefaultValue);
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



                if (data.PropertyId > 0)
                {
                    otherATIPropertyList = _config.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(data.PropertyId, "ATI");


                    if (otherATIPropertyList.Count > 0)
                    {
                        string propCode = otherATIPropertyList.Count > 0 ? otherATIPropertyList.First().CorpProp : string.Empty;

                        EnrollForeignPlayerTransaction playerObj = new EnrollForeignPlayerTransaction();
                        playerObj.UnivPlayerID = UniversalPlayerId;
                        playerObj.PlayerID = PlayerId;
                        playerObj.PropertyID = data.PropertyId;
                        playerObj.PropertyIDCode = propCode;
                        playerObj.GamingDateTime = DateTime.Now;
                        playerObj.TransDateTime = DateTime.Now;
                        playerObj.TransStation = GlobalConstants.UniMerge;
                        playerObj.EnrollSource = GlobalConstants.UniMerge;
                        playerObj.EnrollSourceDate = DateTime.Now;
                        playerObj.TransactionType = TransactionType.ForceEnrollment;

                        var source = _config.usp_UC_X_EnrollSource_GetFirst(null, playerObj.EnrollSource);
                        long sourceId = 0;
                        if (source == null)
                        {
                            sourceId = _config.usp_UC_X_EnrollSource_Insert(playerObj.EnrollSource, playerObj.EnrollSource, true, DateTime.Now, TransEmployee, DateTime.Now, TransEmployee);
                        }
                        else
                            sourceId = source.EnrollSourceID;

                        if (PlayerId > 0)
                        {
                            _playerDAL.usp_UC_PL_EnrollSource_Insert(PlayerId, playerObj.PropertyID, sourceId, playerObj.EnrollSourceDate, TransEmployee, DateTime.Now, TransEmployee, DateTime.Now);
                            _playerDAL.usp_UC_PL_PropPlay_Create_Update(playerObj.PropertyID, PlayerId, playerObj.GamingDateTime, DateTime.Now, TransEmployee, DateTime.Now, TransEmployee);
                            _playerDAL.USP_UC_PL_ExternalFlags_Add(PlayerId, playerObj.PropertyID, "ACCOUNTTYPE", "", "M", TransEmployee, GlobalConstants.UniMerge);
                        }

                        var playerPin = _playerDAL.usp_UC_PL_PlayerPIN_GetAll(null, PlayerId);
                        string outBoundMessage = string.Empty;
                       
                        var s2smessage126Enroll = ToPlayerEnrollmentS2SMessage126(playerObj, out messageID, playerObj.PropertyIDCode);
                        string outBoundMessageEnroll = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126Enroll, S2SVersion.S2S126);
                        outBoundTransactionID = OutboundMessagePublisher.PublishMessage(messageID, playerObj.PropertyID, PlayerId, playerModValue, 
                            TransactionType.ForceEnrollment.ToInteger(), DateTime.Now, outBoundMessageEnroll, 
                            string.Empty, null, DateTime.Now, "UniMerge Service", DateTime.Now, "UniMerge Service", "N", 
                            PUSHPropertyMODValue(playerObj.PropertyID));

                        if (outBoundTransactionID > 0)
                        {
                            data.OutboundTransactionId = outBoundTransactionID;
                            data.Status = "In Progress";
                            _uniMergeServiceDAL.InsertUpdateMergeAction(data, data.PropertyId);
                        }
                        else
                        {
                            data.Status = "Failed";
                            data.ReasonComment = "Failed";
                            _uniMergeServiceDAL.InsertUpdateMergeAction(data, data.PropertyId);
                        }

                        var s2smessage126 = ToPlayerUpdateS2SMessage126(playerObj.PropertyID, out messageID, playerObj.PropertyIDCode);
                        outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126);
                        updateOutBoundTransactionID= OutboundMessagePublisher.PublishMessage(messageID, playerObj.PropertyID, PlayerId, playerModValue, TransactionType.PlayerUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, "UniMerge Service", null, null, "N", PUSHPropertyMODValue(playerObj.PropertyID));

                        if (updateOutBoundTransactionID > 0)
                        {
                            List<MergeTransactionDetail> _existingTransaction = GetExistingTransaction(data);
                            if(_existingTransaction.Any())
                            {
                                _existingTransaction.FirstOrDefault().Status = "Success";
                                _existingTransaction.FirstOrDefault().ReasonComment = "Success";
                                _uniMergeServiceDAL.InsertUpdateMergeAction(_existingTransaction.FirstOrDefault(), data.PropertyId);
                            }
                            else
                            {
                                MergeTransactionDetail updatedData = new MergeTransactionDetail();
                                updatedData.MergeEnquirySessionId = data.MergeEnquirySessionId;
                                updatedData.Action = "E";
                                updatedData.Status = "Success";
                                updatedData.OutboundTransactionId = updateOutBoundTransactionID;
                                updatedData.TransactionDateTime = dtmDefaultValue;
                                updatedData.ReasonComment = "Success";

                                _uniMergeServiceDAL.InsertUpdateMergeAction(updatedData, data.PropertyId);
                            }                         
                        }

                        else
                        {
                            List<MergeTransactionDetail> _existingTransaction = GetExistingTransaction(data);
                            if (_existingTransaction.Any())
                            {
                                _existingTransaction.FirstOrDefault().Status = "Failed";
                                _existingTransaction.FirstOrDefault().ReasonComment = "Failed";
                                _uniMergeServiceDAL.InsertUpdateMergeAction(_existingTransaction.FirstOrDefault(), data.PropertyId);
                            }
                            else
                            {
                                MergeTransactionDetail updatedData = new MergeTransactionDetail();
                                updatedData.MergeEnquirySessionId = data.MergeEnquirySessionId;
                                updatedData.Action = "E";
                                updatedData.Status = "Failed";
                                updatedData.OutboundTransactionId = updateOutBoundTransactionID;
                                updatedData.TransactionDateTime = dtmDefaultValue;
                                updatedData.ReasonComment = "Failed";

                                _uniMergeServiceDAL.InsertUpdateMergeAction(updatedData, data.PropertyId);
                            }
                          
                        }

                        if (playerPin != null && playerPin.Count > 0)
                        {
                            SyncPlayerPin(playerPin.First().PlayerPIN, playerObj.PropertyID, true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {             
                _logger.Log(ex.ToString());
            }
        }

        /// <summary>
        /// Gets the existing transaction.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns></returns>
        private List<MergeTransactionDetail> GetExistingTransaction(MergeTransactionDetail data)
        {
            List<MergeTransactionDetail> _existingTransaction = new List<MergeTransactionDetail>();
            IDataReader dataReader = _uniMergeServiceDAL.GetAllActiveTransactions(50, data.PropertyId, 'E', data.MergeEnquirySessionId,null, null);
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    MergeTransactionDetail transaction = new MergeTransactionDetail();
                    transaction.Action = DataParser.GetSafeString(dataReader, ACTION, string.Empty);
                    transaction.LongStatus = DataParser.GetSafeString(dataReader, LONG_STATUS, string.Empty);
                    transaction.MergeActionId = DataParser.GetSafeLong(dataReader, MERGE_ACTION_ID, 0);
                    transaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, MERGE_INQUIRY_SESSION_ID, 0);
                    transaction.OutboundTransactionId = DataParser.GetSafeLong(dataReader, OUTBOUND_TRANSACTION_ID, 0);
                    transaction.PropertyId = Convert.ToInt32(DataParser.GetSafeLong(dataReader, PROPERTY_ID, 0));
                    transaction.ReasonComment = DataParser.GetSafeString(dataReader, REASON_COMMENT, string.Empty);
                    transaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, SURVIVOR_PLAYER_ID, 0);
                    transaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, VICTIM_PLAYER_ID, 0);
                    transaction.TransactionDateTime = GetSafeDateTimeOffset(dataReader, TRANSACTION_DATE_TIME, DateTime.MaxValue);
                    transaction.Status = DataParser.GetSafeString(dataReader, STATUS, string.Empty);
                    transaction.ManualRetryCount = DataParser.GetSafeByte(dataReader, "ManualRetryCount", 0);
                    transaction.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);

                    _existingTransaction.Add(transaction);
                }

                dataReader.Close();
            }
            return _existingTransaction;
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
        /// <param name="isForeignEnrollment">if set to <c>true</c> [is foreign enrollment].</param>
        /// <exception cref="System.Exception">Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId
        /// or
        /// Push Engine Player Mod config not found. PlayerID:  " + UniversalPlayerId</exception>
        public void SyncPlayerPin(string pin, long sourcePropertyId, bool isForeignEnrollment = false)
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

            List<UC_X_Property> otherATIPropertyList = _playerDAL.usp_UC_GetOther_Player_Properties(_propertyId, PlayerId, "ATI");

            if (isForeignEnrollment)
            {
                otherATIPropertyList = _config.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(sourcePropertyId, "ATI");
            }

            string propCode = string.Empty;
            DataSet ds = _uniMergeServiceDAL.GetPropertyByPropID(sourcePropertyId);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
                propCode = ds.Tables[0].Rows[0]["CorpProp"].ToString();

            PinCreateAndUpdateTransaction cardCreateUpdateObj = new PinCreateAndUpdateTransaction();
            cardCreateUpdateObj.GamingDateTime = DateTime.Now;
            cardCreateUpdateObj.IsPinCreate = true;
            cardCreateUpdateObj.Pin = pin;
            cardCreateUpdateObj.PinActive = true;
            cardCreateUpdateObj.PlayerID = PlayerId;
            cardCreateUpdateObj.PlayerMod = playerModValue;
            cardCreateUpdateObj.PropertyID = sourcePropertyId;
            cardCreateUpdateObj.PropertyIDCode = propCode;
            cardCreateUpdateObj.TransactionType = TransactionType.PinCreate;
            cardCreateUpdateObj.TransactionVersion = S2SVersion.S2S151;
            cardCreateUpdateObj.TransDateTime = DateTime.Now;
            cardCreateUpdateObj.TransStation = TransStation;
            cardCreateUpdateObj.TrTransEmployee = TransEmployee;
            cardCreateUpdateObj.UnivPlayerID = UniversalPlayerId;

            string outBoundMessage = string.Empty;
            foreach (UC_X_Property property in otherATIPropertyList)
            {
                var s2smessage126 = ToPinCreateS2SMessage126(cardCreateUpdateObj, false, out messageId, property);

                outBoundMessage = SerializeUtils.SerializeObjectToXmlString<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.s2sMessage>(s2smessage126);

                OutboundMessagePublisher.PublishMessage(messageId, property.PropertyID, PlayerId, playerModValue, TransactionType.PinUpdate.ToInteger(), DateTime.Now, outBoundMessage, string.Empty, null, DateTime.Now, "UniMerge Service", null, null, "N", PUSHPropertyMODValue(property.PropertyID));
            }
        }

        /// <summary>
        /// To the player enrollment s2 s message126.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="messageID">The message identifier.</param>
        /// <param name="propId">The property identifier.</param>
        /// <returns></returns>
        /// <exception cref="System.ApplicationException">Player ID does not exist.
        /// or
        /// Property code does not exist.
        /// or
        /// Player Universal ID does not exist.</exception>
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
        #endregion

        #region Private Methods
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

            header.messageId = _config.usp_UC_X_GetNewSequenceNumber();
            messageID = header.messageId;
            header.dateTimeSent = Convert.ToDateTime(DateTime.Now.ToString(GlobalConstants.UtcDateTimeFormat));


            patron.gameDate = (DateTime.Now).ToString(GlobalConstants.UtcDateTimeFormat);
            patron.dateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyLocalUTCDateTime(DateTime.Now) ?? DateTime.UtcNow;
            patron.commandId = header.messageId;
            patron.timeToLive = GatewayServiceConfig.BALLY_TimeToLive(TransactionType.PlayerUpdate);
            patron.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request;

            patron.sessionRetry = 0;

            updatePatron.patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.update;
            updatePatron.patronTransData.transDateTime = Convert.ToDateTime((DateTime.Now).ToString(GlobalConstants.UtcDateTimeFormat));
            updatePatron.patronTransData.transStation = UNIV;
            updatePatron.patronTransData.postedBy = UNIV;
            updatePatron.patronTransData.approvedBy = string.Empty;

            patronInfo.patronId = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronId();
            patronInfo.patronId.Value = UniversalPlayerId.Trim();

            patronProfile.profileBirthday = DateUtils.GetSafeDate(player.BirthDate) ?? DateTime.Now;
            patronProfile.profileBirthdaySpecified = true;

            patronProfile.profileActive = true;

            #region

            #region Profile
            {
                if (ProfileChanged)
                {
                    patronProfile.profileFirstName = SafeDataUtil.SafeString(player.FirstName).Trim().ToUpper();
                    patronProfile.profileLastName = SafeDataUtil.SafeString(player.LastName).Trim().ToUpper();
                    patronProfile.profileFullName = SafeDataUtil.SafeString(player.FullName).Trim().ToUpper();
                    patronProfile.profileSuffix = SafeDataUtil.SafeString(player.Suffix).Trim().ToUpper();

                    UC_X_Title xTitle = playerBLL.GetTitleWithPlayerTitleID(player.TitleID ?? 0);
                    UC_X_Title xNewTitle = null;

                    if (xTitle != null)
                    {
                        xNewTitle = playerBLL.GetTitleWithPropertyAndMasterTitle(propertyID, (long)xTitle.TitleMasterID);

                        if (xNewTitle != null)
                            patronProfile.profileTitle = SafeDataUtil.SafeStringNull(xNewTitle.Title).Trim();
                    }
                    else
                        patronProfile.profileTitle = null;

                    patronProfile.profilePreferred = SafeDataUtil.SafeString(player.PreferredName).Trim().ToUpper();
                    patronProfile.profileMiddleName = SafeDataUtil.SafeString(player.MiddleName).Trim().ToUpper();

                    var physDesc = playerBLL.GetPlayerPhysicalDesc(player.PlayerID);
                    if ((physDesc != null) && (String.IsNullOrEmpty(physDesc.GenderType) == false))
                    {
                        patronProfile.genderType = playerBLL.DBGenderTypeToATIGenderType(physDesc.GenderType.Trim());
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
                    List<UC_PL_Address> playerAddresses = GetConvertedAddress();

                    if (playerAddresses != null && playerAddresses.Count() > 0)
                    {
                        var scrubber = new ATIAddressScrubber(propertyID);

                        playerAddresses = scrubber.ValidateAddresses(playerAddresses);

                        var objPatronProfileList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddress>();

                        foreach (UC_PL_Address address in playerAddresses)
                        {
                            var objPatronProfile = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddress();

                            var addresstype = playerBLL.GetPlayerAddressTypeWithTypeID(address.AddressTypeID.Value, propertyID);
                            if (addresstype.AddressTypeMasterID == scrubber.Mailing.AddressTypeMasterID)
                                objPatronProfile.patronAddressId = scrubber.Mailing.AddressType;
                            else
                                objPatronProfile.patronAddressId = scrubber.Business.AddressType;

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

                            var country = playerBLL.GetSendingCountryType(propertyID, address.CountryCodeID ?? 0);
                            if (country != null)
                                objPatronProfile.countryId = country.CountryCode;

                            objPatronProfile.postCodeId = SafeDataUtil.SafeString(address.ZipCode.Trim());

                            var state = playerBLL.GetPlayerStateWithCountryID(address.StateCodeID ?? 0);
                            if (state != null)
                                objPatronProfile.stateProvId = SafeDataUtil.SafeStringNull(state.StateCode);

                            objPatronProfile.addressMailCode = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronAddressAddressMailCode.Complete;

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
                if (PhoneChanged)
                {
                    List<UC_PL_Phone> playerPhonees = playerBLL.GetPlayerPhoneWithPlayerID(PlayerId);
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
                    List<UC_PL_Email> playerEmailes = playerBLL.GetPlayerEmailWithPlayerID(PlayerId);
                    if (playerEmailes != null && playerEmailes.Count() > 0)
                    {
                        var objPatronEmailList = new List<ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronEmail>();

                        for (var iCount = 0; iCount < playerEmailes.Count; ++iCount)
                        {
                            var emailType = playerBLL.GetPlayerEmailTypeWithTypeID(playerEmailes[iCount].EmailTypeID ?? 0, propertyID);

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
                                IsSSN = lstIdentificationTypeMaster?.FirstOrDefault(x => x.IdentificationTypeMasterID == idnt.IdentificationTypeMasterID)?.IsSSN ?? false;
                                var objPatronIdent = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronIdent();

                                var country = playerBLL.GetPlayerDestinationCountryCode((long)(SafeDataUtil.SafeLong(playerIdentes[iCount].CountryCodeID)), propertyID);
                                if (country != null)
                                    objPatronIdent.countryId = country.CountryCode;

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
                    IExclusionManager _exclusionManager = new ExclusionManager(GlobalConstants.PennDB);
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

                    ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom playerCardCustom = null;
                    UC_PL_Card playerCard = playerBLL.GetPlayerCard(PlayerId, true);
                    playerCardCustom = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronCustom();
                    playerCardCustom.patronCustomId = CARD_SUFFIX;

                    if (playerCard != null)
                        playerCardCustom.patronCustomValue = SafeDataUtil.SafeString(playerCard.CardSuffix);

                    if (String.IsNullOrEmpty(playerCardCustom.patronCustomValue))
                        playerCardCustom.patronCustomValue = TXT_ZERO;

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

        /// <summary>
        /// Gets the safe date time offset.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="strField">The string field.</param>
        /// <param name="dtmDefaultValue">The DTM default value.</param>
        /// <returns></returns>
        private DateTimeOffset GetSafeDateTimeOffset(IDataReader reader, string strField, DateTimeOffset dtmDefaultValue)
        {
            if (((reader == null) || (strField == null)) || (strField.Length == 0))
            {
                return dtmDefaultValue;
            }
            try
            {
                DateTimeOffset.TryParse(Convert.ToString(reader[TRANSACTION_DATE_TIME]), out dtmDefaultValue);
            }
            catch
            {
                return dtmDefaultValue;
            }

            return dtmDefaultValue;
        }

        /// <summary>
        /// Loads the name of the configuration by.
        /// </summary>
        /// <param name="configurationName">Name of the configuration.</param>
        /// <returns></returns>
        private UC_X_Config LoadConfigurationByName(string configurationName)
        {
            UC_X_Config config = _config.usp_UC_X_Config_GetFirst(null, configurationName);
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
            List<UC_X_ConfigDetail> configList = _config.usp_UC_X_ConfigDetail_GetAll(null, config.ConfigID);
            return configList;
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

            patron.timeToLive = GatewayServiceConfig.ATI_TimeToLive(TransactionType.PinCreate); ;
            patron.sessionType = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.sessionType.request;

            patroninfo[0].patronId = new ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronId { Value = obj.UnivPlayerID.Trim() };
            patronPin.pinNumber = SafeDataUtil.SafeString(obj.Pin);

            if (obj.TransactionType == TransactionType.PinCreate)
                patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.add;
            else if (obj.TransactionType == TransactionType.PinUpdate)
                patronTransData.transAction = ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages.patronTransDataTransAction.update;

            patronTransData.transDateTime = obj.TransDateTime;
            patronTransData.transStation = UNIV;
            patronTransData.postedBy = UNIV;
            patronTransData.approvedBy = string.Empty;
            #endregion

            return result;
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
                var addresses = _uniMergeServiceDAL.GetPlayerAddress(PlayerId);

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
                _logger.Log(ex.ToString());
            }
            return plAddresses;
        }
        #endregion
    }

    /// <summary>
    /// 
    /// </summary>
    public class ATIAddressScrubber
    {
        #region Private variables
        /// <summary>
        /// The database
        /// </summary>
        IPennUnivDB _db = null;
        IConfig _configDAL = null;
        /// <summary>
        /// The property identifier
        /// </summary>
        private long _propertyId = -1;
        #endregion

        #region Properties
        /// <summary>
        /// Gets the mailing.
        /// </summary>
        /// <value>
        /// The mailing.
        /// </value>
        public UC_X_AddressType Mailing { get; private set; }
        /// <summary>
        /// Gets the business.
        /// </summary>
        /// <value>
        /// The business.
        /// </value>
        public UC_X_AddressType Business { get; private set; }
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ATIAddressScrubber" /> class.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        public ATIAddressScrubber(long propertyId)
        {
            _db = UnityContainer.Unity.Resolve<IPennUnivDB>();
            _configDAL = UnityContainer.Unity.Resolve<IConfig>();
            _propertyId = propertyId;
            Mailing = GetMailingAddressType();
            Business = GetBusinessAddressType();
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Validates the addresses.
        /// </summary>
        /// <param name="playerAddresses">The player addresses.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public List<UC_PL_Address> ValidateAddresses(List<UC_PL_Address> playerAddresses, long? transactionId = null)
        {
            long sourcePropertyId = GetPropertyIDFromAddressTypeID(playerAddresses[0].AddressTypeID.Value);

            if (PropertyUtils.IsATIProperty(sourcePropertyId))
                return playerAddresses;

            if (playerAddresses.Count == 1)
            {
                // if the address is a HOME address
                if (IsMailingAddress(playerAddresses[0])) // mailing is considered 'home' in ati
                {
                    // send two addresses to the ATI property, one as "mail" and one as "resi"
                    var cur = playerAddresses[0];
                    var newAddressList = new List<UC_PL_Address>();
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = Mailing.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = Business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = false, Returned = cur.Returned });

                    // send updated address list
                    return newAddressList;
                }
                else
                {
                    // send a single address to the ATI property as mail only
                    var cur = playerAddresses[0];
                    var newAddressList = new List<UC_PL_Address>();
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = Business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });

                    // send updated address list
                    return newAddressList;
                }
            }
            else if (playerAddresses.Count == 2)
            {
                // if no primary address is set, log and make no changes
                if (!playerAddresses.Exists(a => a.Primary.Value))
                {
                    _db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, transactionId, playerAddresses[0].PlayerID, null, _propertyId, null, null, null, null, "Player has no primary address.");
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
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = Mailing.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = Business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = false, Returned = cur.Returned });
                    }
                    else // the primary address is a business address
                    {
                        var resi = playerAddresses.First(a => a.Primary.Value == false); // get the other address
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = Business.AddressTypeID, Address1 = primary.Address1, Address2 = primary.Address2, Address3 = primary.Address3, City = primary.City, CountryCodeID = primary.CountryCodeID, StateCodeID = primary.StateCodeID, ZipCode = primary.ZipCode, ZipPlusFour = primary.ZipPlusFour, Active = primary.Active, Primary = true, Returned = primary.Returned });
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = Mailing.AddressTypeID, Address1 = resi.Address1, Address2 = resi.Address2, Address3 = resi.Address3, City = resi.City, CountryCodeID = resi.CountryCodeID, StateCodeID = resi.StateCodeID, ZipCode = resi.ZipCode, ZipPlusFour = resi.ZipPlusFour, Active = resi.Active, Primary = false, Returned = resi.Returned });
                    }

                    return newAddressList;
                }
            }

            return playerAddresses;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Gets the property identifier from address type identifier.
        /// </summary>
        /// <param name="addressTypeID">The address type identifier.</param>
        /// <returns></returns>
        private long GetPropertyIDFromAddressTypeID(long addressTypeID)
        {
            var addressType = _configDAL.usp_UC_X_AddressType_GetFirst(AddressTypeID: addressTypeID);
            return addressType.PropertyID.Value;
        }

        /// <summary>
        /// Determines whether [is mailing address] [the specified address].
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>
        ///   <c>true</c> if [is mailing address] [the specified address]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsMailingAddress(UC_PL_Address address)
        {
            var type = _configDAL.usp_UC_X_AddressType_GetFirst(AddressTypeID: address.AddressTypeID);
            return (type != null && type.AddressTypeMasterID == 1);
        }

        /// <summary>
        /// Gets the type of the mailing address.
        /// </summary>
        /// <returns></returns>
        private UC_X_AddressType GetMailingAddressType()
        {
            var addressType = _configDAL.usp_UC_X_AddressType_GetFirst(PropertyID: _propertyId, AddressTypeMasterID: 1);
            return addressType;
        }

        /// <summary>
        /// Gets the type of the business address.
        /// </summary>
        /// <returns></returns>
        private UC_X_AddressType GetBusinessAddressType()
        {
            var addressType = _configDAL.usp_UC_X_AddressType_GetFirst(PropertyID: _propertyId, AddressTypeMasterID: 3);
            return addressType;
        }
        #endregion
    }
}
