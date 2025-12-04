using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Cache.Limits;
using Ati.Buckets.Models.BO.CardPrint;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Dcomp;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.BO.Point;
using Ati.Buckets.Models.BO.Transactions;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages;
using Ati.Buckets.Models.Messages.Request;
using Ati.Buckets.Models.SearchOptions;
using ATI.EAPI.Entities.Verification;
using ATI.Loyalty.Common.Bus;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BackendAPIHelper;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Data.Models;
using ATI.Loyalty.Common.Data.VerificationAPIHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Lite.Business;
using ATI.Loyalty.Lite.Business.Interface;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity.Enum;
using ATI.Loyalty.Lite.Entity.ServiceInterface;
using ATI.Loyalty.Models.BO.Filter.Group;
using ATI.Loyalty.Models.BO.Group;
using GroupsAndRewards = ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using BalaceExp = Ati.Buckets.Models.BO.BalanceExpiration;
using BoTransaction = Ati.Buckets.Models.BO.Transactions;
using BucketType = ATI.Loyalty.Common.Shared.CoreCommonEnums.BucketType;
using CommonAuthentication = ATI.Loyalty.Common.Authentication;
using CommonUtility = ATI.Loyalty.Common.Business.Utilities;
using EbBucketStore = Ati.Buckets.Models.BO.BucketStore;
using EbBucketView = Ati.Buckets.Models.BO.BucketView;
using ExpirationRule = ATI.Loyalty.Lite.Entity.ExpirationRule;
using ExpirationRuleInfo = ATI.Loyalty.Common.Shared.Entity.ExpirationRuleInfo;
using reflection = System.Reflection;
using SharedEntity = ATI.Loyalty.Common.Shared.Entity;
using Transactions = Ati.Buckets.Models.Messages.Request.Transactions;
using UnityContainer = ATI.Loyalty.Common.Container.Unity;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Models.BO.Balance;

namespace ATI.Loyalty.Lite.Service
{
    [ServiceBehavior]
    public class ATILoyaltyLiteService : IATILoyaltyLiteService
    {
        #region constraint Declaration
        /// <summary>
        /// The void comp
        /// </summary>
        private const string VOID_COMP = "HALoSideCarDataAccess.VoidComp()";
        /// <summary>
        /// The sidecar
        /// </summary>
        private const string SIDECAR = "HALo.SideCar";
        /// <summary>
        /// The updateblockallocation
        /// </summary>
        private const string UPDATEBLOCKALLOCATION = "HALoSideCarService.UpdateBlockAllocation()";
        /// <summary>
        /// The deleteblockallocationguest
        /// </summary>
        private const string DELETEBLOCKALLOCATIONGUEST = "HALoSideCarService.DeleteBlockAllocationGuest()";
        /// <summary>
        /// The checkplayerdailyprintlimit
        /// </summary>
        private const string CHECKPLAYERDAILYPRINTLIMIT = "HALoSideCarService.CheckPlayerDailyPrintLimit";
        /// <summary>
        /// The ha lo side car data access redeem offer
        /// </summary>
        private const string HALoSideCarDataAccess_RedeemOffer = "HALoSideCarDataAccess.RedeemOffer()";
        /// <summary>
        /// The overridelog loginresult
        /// </summary>
        private const string OVERRIDELOG_LOGINRESULT = "HALoSideCarService.USP_UC_L_OverrideLog_LoginResult";

        /// <summary>
        /// The adjustment
        /// </summary>
        private const string ADJUSTMENT = "TransactionPromoInitiatorExpire";

        /// <summary>
        /// Source type name
        /// </summary>
        public const string SOURCETYPE = "LoyaltyLite";

        #endregion

        #region Constant Declaration
        /// <summary>
        /// The adjust bucket value
        /// </summary>
        private const string ADJUST_BUCKET_VALUE_METHOD = "HALoSideCarService.adjustBucketValue";

        /// <summary>
        /// The loyalty lite
        /// </summary>
        private const string LOYALTY_LITE = "LoyaltyLite";

        /// <summary>
        /// The get default promo expiration date
        /// </summary>
        private const string GET_DEFAULT_PROMO_EXPIRATION_DATE = "HALoSideCarService.GetDefaultPromoExpirationDate";

        /// <summary>
        /// The get bucket balance
        /// </summary>
        private const string GET_BUCKET_BALANCE = "HALoSideCarService.GetBucketBalance";
        private const string NOT_APPLICABLE = "NA";
        /// <summary>
        /// The getsecondaryuserauthorizationreasoncodes
        /// </summary>
        private const string GETSECONDARYUSERAUTHORIZATIONREASONCODES = "HALoSideCarService.GetSecondaryUserAuthorizationReasonCodes()";
        /// <summary>
        /// The loyalylite
        /// </summary>
        private const string LOYALYLITE = "LoyaltyLite";
        /// <summary>
        /// The getsecondaryuserauthorizationconfig
        /// </summary>
        private const string GETSECONDARYUSERAUTHORIZATIONCONFIG = "HALoSideCarService.GetSecondaryUserAuthorizationConfig()";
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
        /// The sc dap override
        /// </summary>
        private const string SC_DAP_OVERRIDE = "SC_DAPOVERRIDE";
        #endregion

        #region Property Declaration

        /// <summary>
        /// The data access layer
        /// </summary>
        private ITimeZoneWrapper _timeZoneWrapper;
        private IATILoyaltyLiteDataAccess _dataAccessLayer;
        private IExpirationDAL _expirationDAL = null;
        private IExpenseRevenueDAL _expenseRevenueDAL = null;
        private IExclusionManager _exclusionManager = null;
        private IConfigurationBLL _configurationBLL = null;
        private IUserLoginDAL _userLoginDAL = null;
        private IBucketPermissionDal _bucketPermissionDal = null;
        private IPlayerBll _playerBll = null;
        private CommonUtility.CardReaderHelper _cardReaderHelper;
        private IPlayerManager _playerManager = null;
        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ATILoyaltyLiteService"/> class.
        /// </summary>
        public ATILoyaltyLiteService()
        {
            if (!UnityContainer.IsRegistered<IRepositoryHelper>())
                UnityContainer.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(System.Configuration.ConfigurationManager.ConnectionStrings[GlobalConstants.PennDB].ConnectionString));
            _dataAccessLayer = new ATILoyaltyLiteDataAccess();
            _expirationDAL = new ExpirationDAL(GlobalConstants.PennDB);
            _expenseRevenueDAL = new ExpenseRevenueDAL(GlobalConstants.PennDB);
            _exclusionManager = new ExclusionManager(GlobalConstants.PennDB, SC_DAP_OVERRIDE);
            _configurationBLL = new ConfigurationBLL();
            _userLoginDAL = new UserLoginDAL(GlobalConstants.PennDB);
            _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.PennDB);
            _playerBll = new PlayerBLL();
            _timeZoneWrapper = new TimeZoneWrapper();
            _cardReaderHelper = new CommonUtility.CardReaderHelper();
            _playerManager = new PlayerManager();

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ATILoyaltyLiteService"/> class.
        /// </summary>
        /// <param name="dataAccessLayer">The data access layer.</param>
        /// <param name="bucketTransactionDal">The bucket transaction dal.</param>
        /// <param name="expirationDal">The expiration dal.</param>
        /// <param name="expenseRevenueDAL">The expense revenue dal.</param>
        /// <param name="exclusionManager">The exclusion manager.</param>
        public ATILoyaltyLiteService(IATILoyaltyLiteDataAccess dataAccessLayer, IExpirationDAL expirationDal, IExpenseRevenueDAL expenseRevenueDAL, IExclusionManager exclusionManager, IConfigurationBLL configurationBLL, IUserLoginDAL userLoginDAL, IBucketPermissionDal bucketPermissionDal, IPlayerBll playerBll, ITimeZoneWrapper timeZoneWrapper)
        {
            _dataAccessLayer = dataAccessLayer;
            _expirationDAL = expirationDal;
            _expenseRevenueDAL = expenseRevenueDAL;
            _exclusionManager = exclusionManager;
            _configurationBLL = configurationBLL;
            _userLoginDAL = userLoginDAL;
            _bucketPermissionDal = bucketPermissionDal;
            _playerBll = playerBll;
            _timeZoneWrapper = timeZoneWrapper;
        }

        #endregion

        #region Method Declaration
        /// <summary>
        /// Method to get the active directory domain List
        /// </summary>
        /// <returns>List&lt;DomainInfo&gt;.</returns>
        [OperationBehavior]
        public List<DomainInfo> getADDomain()
        {
            List<DomainInfo> objInfo = new List<DomainInfo>();

            try
            {
                objInfo = _dataAccessLayer.getAllDomain();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }


            return objInfo;


        }
        /// <summary>
        /// Method to authenticate a user
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="domainName">Name of the domain.</param>
        /// <param name="objprops">The objprops.</param>
        /// <param name="objFunctions">The object functions.</param>
        /// <param name="adGroups">The ad groups.</param>
        /// <param name="PWDExpInDays">The password exp in days.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool authenticateUser(string userName, string password, string domainName, out List<propertyIdDet> objprops, out List<ADGroupFunctions> objFunctions, out List<string> adGroups, out long PWDExpInDays, out bool isRestrictTransaction, out int sessionUserId)
        {
            bool result = false;
            objprops = null;
            objFunctions = null;
            adGroups = null;
            isRestrictTransaction = false;
            PWDExpInDays = 0;
            sessionUserId = 0;
            try
            {
                string ip = GetClientIpAddressAtWcfServer();
                if (!string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(domainName) && !string.IsNullOrWhiteSpace(ip))
                {
                    result = ATILoyaltyLiteDataAccess.userAuthentication(userName, password, domainName, out objprops, out objFunctions, out adGroups, out PWDExpInDays, out isRestrictTransaction, ip);
                    if (result)
                    {
                        UserLoginDataStore userlogin = this.GetUserLoginDetail(domainName, userName);
                        if (userlogin != null && userlogin.UserId > 0)
                        {
                            sessionUserId = userlogin.UserId;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }
        public static string GetClientIpAddressAtWcfServer()
        {
            OperationContext context = OperationContext.Current;
            MessageProperties prop = context.IncomingMessageProperties;
            System.ServiceModel.Channels.RemoteEndpointMessageProperty endpoint = prop[System.ServiceModel.Channels.RemoteEndpointMessageProperty.Name] as System.ServiceModel.Channels.RemoteEndpointMessageProperty;
            return endpoint.Address == "::1" ? Convert.ToString(IPAddress.Loopback) : endpoint.Address;
        }

        /// <summary>
        /// Method to authenticate a user
        /// </summary>
        /// <param name="_Username">The username.</param>
        /// <param name="_OldPassword">The old password.</param>
        /// <param name="_NewPassword">The new password.</param>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns>System.String.</returns>
        [OperationBehavior]
        public string ChangePassword(string _Username, string _OldPassword, string _NewPassword, string _configdetailcode)
        {
            string result = string.Empty;
            try
            {
                result = _dataAccessLayer.ChangePassword(_Username, _OldPassword, _NewPassword, _configdetailcode);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Method to Search a player Details
        /// </summary>
        /// <param name="objPlayer">The object player.</param>
        /// <returns>List&lt;PlayerSearch&gt;.</returns>
        [OperationBehavior]
        public List<PlayerSearch> searchPlayer(PlayerInfo objPlayer)
        {
            List<PlayerSearch> objPlayerList = new List<PlayerSearch>();

            try
            {
                objPlayerList = ATILoyaltyLiteDataAccess.SearchplayerInfo(objPlayer);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objPlayerList;
        }
        /// <summary>
        /// Method to Search a player Info
        /// </summary>
        /// <param name="universalplayerid">The  universal playerid.</param>
        /// <returns>&lt;PlayerInfo&gt;.</returns>
        [OperationBehavior]
        public PlayerInf GetPlayerName(string universalplayerid)
        {
            PlayerInf objPlayerInfo = new PlayerInf();

            try
            {
                objPlayerInfo = ATILoyaltyLiteDataAccess.GetPlayerNameInfo(universalplayerid);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objPlayerInfo;
        }

        /// <summary>
        /// Method to get the Property details
        /// </summary>
        /// <returns>List&lt;PropertyInfo&gt;.</returns>
        [OperationBehavior]
        public List<PropertyInfo> getPropertyList()
        {
            List<PropertyInfo> objprpList = new List<PropertyInfo>();

            try
            {
                objprpList = ATILoyaltyLiteDataAccess.GetPropertyListActive();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objprpList;
        }

        /// <summary>
        /// Retrieves the list of player flag related properties
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive list of related properties</param>
        /// <param name="playerFlagTypeName">Passed in player flag type for which we need the list of properties</param>
        /// <returns>Dataset of properties related to the passed in player and flag type name</returns>
        [OperationBehavior]
        public DataSet GetAllPlayerRelatedProperties(long playerID, string playerFlagTypeName)
        {
            try
            {
                return _dataAccessLayer.GetAllPlayerRelatedProperties(playerID, playerFlagTypeName);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
                return new DataSet();
            }
        }

        /// <summary>
        /// Gets the override types.
        /// </summary>
        /// <returns>List&lt;OverrideTypeInfo&gt;.</returns>
        public List<OverrideTypeInfo> GetOverrideTypes()
        {
            List<OverrideTypeInfo> overrideTypeList = new List<OverrideTypeInfo>();

            try
            {
                overrideTypeList = ATILoyaltyLiteDataAccess.GetOverrideTypes();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return overrideTypeList;
        }

        /// <summary>
        /// Method to get the Tier info
        /// </summary>
        /// <param name="adGroupIds">The ad group ids.</param>
        /// <returns>List&lt;TierInfo&gt;.</returns>
        [OperationBehavior]
        public List<TierInfo> ADGroupMaxTierAdjustmentAvailableTiers(string adGroupIds)
        {
            List<TierInfo> availableTierList = new List<TierInfo>();
            try
            {
                availableTierList = ATILoyaltyLiteDataAccess.ADGroupMaxTierAdjustmentAvailableTiers(adGroupIds);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return availableTierList;
        }

        /// <summary>
        /// Method to get the Tier info
        /// </summary>
        /// <param name="objTier">The object tier.</param>
        /// <returns>List&lt;TierInfo&gt;.</returns>
        [OperationBehavior]
        public List<TierInfo> getTierList(TierInfo objTier)
        {
            List<TierInfo> objTierList = new List<TierInfo>();
            try
            {
                objTierList = ATILoyaltyLiteDataAccess.GetTierInfo(objTier);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objTierList;
        }
        /// <summary>
        /// Method to get the Host details
        /// </summary>
        /// <returns>List&lt;ExecHostInfo&gt;.</returns>
        [OperationBehavior]
        public List<ExecHostInfo> getExecHostList()
        {
            return new List<ExecHostInfo>();
        }
        /// <summary>
        /// Method to get the account details
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="UniversalPlayerId">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ignoreCorporateRewardRestriction">if set to <c>true</c> [ignore corporate restriction].</param>
        /// <returns>
        /// AccountDetailsInfo.
        /// </returns>
        [OperationBehavior]
        public AccountDetailsInfo getAccountDetails(String PlayerId, String UniversalPlayerId, long propertyId, bool ignoreCorporateRewardRestriction)
        {
            AccountDetailsInfo objActInfo = new AccountDetailsInfo();
            try
            {
                if (!string.IsNullOrEmpty(PlayerId) && !string.IsNullOrEmpty(UniversalPlayerId))
                {
                    objActInfo = _dataAccessLayer.getAccountInfo(PlayerId, UniversalPlayerId, propertyId, ignoreCorporateRewardRestriction);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objActInfo;

        }
        /// <summary>
        /// Method to get the status types
        /// </summary>
        /// <returns>List&lt;StatusInfo&gt;.</returns>
        [OperationBehavior]
        public List<StatusInfo> getStatusTypes()
        {
            return new List<StatusInfo>();
        }
        /// <summary>
        /// Method to get the reason codes
        /// </summary>
        /// <returns>List&lt;ReasonCodeInfo&gt;.</returns>
        [OperationBehavior]
        public List<ReasonCodeInfo> getReasonCodes()
        {
            List<ReasonCodeInfo> objReasonList = new List<ReasonCodeInfo>();
            try
            {

                objReasonList = ATILoyaltyLiteDataAccess.reasonCodes();

            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objReasonList;
        }

        [OperationBehavior]
        public DuplicateEnrollmentCriteria getDuplicateEnrollmentCriteria()
        {
            DuplicateEnrollmentCriteria duplicateEnrollmentCriteria = new DuplicateEnrollmentCriteria();
            try
            {

                duplicateEnrollmentCriteria = ATILoyaltyLiteDataAccess.GetDuplicateEnrollmentCriteria();

            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "HALoSideCarService.getDuplicateEnrollmentCriteria()";
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return duplicateEnrollmentCriteria;
        }
        /// <summary>
        /// Methood to get the LockTypes
        /// </summary>
        /// <returns>List&lt;LockTypeInfo&gt;.</returns>
        [OperationBehavior]
        public List<LockTypeInfo> getLockTypes()
        {
            List<LockTypeInfo> objLockList = new List<LockTypeInfo>();
            try
            {
                objLockList = ATILoyaltyLiteDataAccess.getAdjustLockType();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objLockList;
        }

        /// <summary>
        /// Gets all ati screen definition.
        /// </summary>
        /// <returns>List&lt;ATIScreenDef&gt;.</returns>
        public List<ATIScreenDef> getAllATIScreenDef()
        {
            List<ATIScreenDef> objLockList = new List<ATIScreenDef>();
            try
            {
                objLockList = ATILoyaltyLiteDataAccess.getATIScreenDef();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objLockList;
        }

        /// <summary>
        /// Method to adjust the player status
        /// </summary>
        /// <param name="objstatus">The objstatus.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public DataSet adjustPlayerStatus(StatusInfo objstatus)
        {
            DataSet result = new DataSet();
            try
            {
                result = ATILoyaltyLiteDataAccess.adjustplayerStatus(objstatus);
            }
            catch (Exception ex)
            {
                result = null;
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Determines whether [has scheduled tours] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns><c>true</c> if [has scheduled tours] [the specified player identifier]; otherwise, <c>false</c>.</returns>
        [OperationBehavior]
        public bool HasScheduledTours(long PlayerID)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteDataAccess.HasScheduledTours(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Method to adjust the status point
        /// </summary>
        /// <param name="objStatus">The object status.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool adjustStatusPoints(StatusPointInfo objStatus)
        {
            bool result = false;
            try
            {
                if (objStatus.PlayerID != 0)
                {
                    result = ATILoyaltyLiteDataAccess.InsertTierPointDetails(objStatus);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Method to adjust the unlink players
        /// </summary>
        /// <param name="objLinkinfo">The object linkinfo.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public DataSet AdjustPlayerLinking(LinkInfo objLinkinfo, OverRideType overRideType)
        {
            DataSet res = new DataSet();

            try
            {
                res = ATILoyaltyLiteDataAccess.AdjustPlayerLinking(objLinkinfo, overRideType);
            }
            catch (Exception ex)
            {
                res = null;
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return res;
        }

        /// <summary>
        /// Method to get the status history
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>List&lt;StatusHistoryInfo&gt;.</returns>
        [OperationBehavior]
        public List<StatusHistoryInfo> getStatusHistory(long PlayerID)
        {
            List<StatusHistoryInfo> obstatusHistory = new List<StatusHistoryInfo>();


            try
            {
                //obstatusHistory = HALoSideCarDataAccess.getTierHistory(PlayerID);
                obstatusHistory = ATILoyaltyLiteDataAccess.getStatusHistory(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

            }
            return obstatusHistory;
        }


        [OperationBehavior]
        public List<CompItemSearch> GetCompItemDetails(string compItemName, string assignedProperties)
        {
            List<CompItemSearch> lstCompItemSearch = new List<CompItemSearch>();
            try
            {
                lstCompItemSearch = ATILoyaltyLiteDataAccess.GetCompItemDetails(compItemName, assignedProperties);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

            }
            return lstCompItemSearch;
        }

        /// <summary>
        /// To get Property list.
        /// </summary>
        /// <param name="AssignedPropertyIDs">The assigned property i ds.</param>
        /// <returns>List&lt;PropertyInfo&gt;.</returns>
        [OperationBehavior]
        public List<PropertyInfo> GetProperties(string AssignedPropertyIDs, bool isGlobal = false)
        {
            List<PropertyInfo> objStatusPoints = new List<PropertyInfo>();
            try
            {
                objStatusPoints = ATILoyaltyLiteDataAccess.GetAllProperties(AssignedPropertyIDs, isGlobal);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objStatusPoints;
        }

        /// <summary>
        /// Method to get the Status point earnings
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>List&lt;StatusPoint&gt;.</returns>
        [OperationBehavior]
        public List<StatusPoint> getStatusPointEarnings(long playerID, long? propertyId)
        {
            List<StatusPoint> objStatusPoints = new List<StatusPoint>();
            try
            {
                objStatusPoints = ATILoyaltyLiteDataAccess.getStatusPointEarnings(playerID, propertyId);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objStatusPoints;
        }

        /// <summary>
        /// Method to log all events
        /// </summary>
        /// <param name="objEvent">The object event.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool LogEvent(EventLogInfo objEvent)
        {
            return true;
        }

        /// <summary>
        /// Method to log all errors
        /// </summary>
        /// <param name="objError">The object error.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool LogError(ErrorLogInfo objError)
        {
            return true;
        }

        /// <summary>
        /// Gets the states.
        /// </summary>
        /// <param name="countryCodeId">The country code identifier.</param>
        /// <returns>List&lt;StateDetails&gt;.</returns>
        [OperationBehavior]
        public List<StateDetails> getStates(long? countryCodeId)
        {
            List<StateDetails> objStates = new List<StateDetails>();
            try
            {
                objStates = ATILoyaltyLiteDataAccess.getStatesDetails(countryCodeId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

            }
            return objStates;
        }

        /// <summary>
        /// Gets the reason adjust.
        /// </summary>
        /// <returns>List&lt;ReasonCodeInfo&gt;.</returns>
        [OperationBehavior]
        public List<ReasonCodeInfo> getReasonAdjust()
        {
            List<ReasonCodeInfo> objmsgs = new List<ReasonCodeInfo>();
            try
            {
                objmsgs = ATILoyaltyLiteDataAccess.getAdjustReasonCode();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

            }
            return objmsgs;
        }

        /// <summary>
        /// Gets the sreen definitions.
        /// </summary>
        /// <param name="spname">The spname.</param>
        /// <returns>List&lt;PageInfo&gt;.</returns>
        [OperationBehavior]
        public List<PageInfo> getSreenDefinitions(string spname)
        {

            List<PageInfo> objPageInfoList = null;
            try
            {
                objPageInfoList = ATILoyaltyLiteDataAccess.getSreenDefinitions(spname);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objPageInfoList;
        }

        /// <summary>
        /// Gets the messages.
        /// </summary>
        /// <returns>List&lt;AppMessages&gt;.</returns>
        [OperationBehavior]
        public List<AppMessages> getMessages()
        {

            List<AppMessages> objStates = new List<AppMessages>();
            try
            {
                objStates = ATILoyaltyLiteDataAccess.getMessages();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

            }
            return objStates;
        }

        #region IHALoSideCarService Members

        /// <summary>
        /// Gets the link reason codes.
        /// </summary>
        /// <returns>List&lt;ReasonCodeInfo&gt;.</returns>
        [OperationBehavior]
        public List<ReasonCodeInfo> getLinkReasonCodes(string reasonType)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteDataAccess.getLinkReasonCodes(reasonType);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objReasonCodeInfo;
        }

        /// <summary>
        /// Gets the override reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns>List&lt;ReasonCodeInfo&gt;.</returns>
        [OperationBehavior]
        public List<ReasonCodeInfo> getOverrideReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteDataAccess.getReasonCodes(OverrideTypeId);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objReasonCodeInfo;
        }

        #endregion


        #region
        /// <summary>
        /// Gets the timer interval.
        /// </summary>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public int getTimerInterval()
        {
            int timerInterval = 0;
            try
            {
                timerInterval = ATILoyaltyLiteDataAccess.getTimerInterval();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return timerInterval;
        }
        /// <summary>
        /// Gets the default comment expiration.
        /// </summary>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public int getDefaultCommentExpiration()
        {
            int expirationDays = 365;
            try
            {
                expirationDays = ATILoyaltyLiteDataAccess.getDefaultCommentExpiration();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return expirationDays;
        }

        /// <summary>
        /// Gets the reservation screen.
        /// </summary>
        /// <returns>System.String.</returns>
        [OperationBehavior]
        public string getReservationScreen()
        {
            string ReservationScreenName = null;
            try
            {
                ReservationScreenName = ATILoyaltyLiteDataAccess.getReservationScreen();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ReservationScreenName;
        }
        /// <summary>
        /// Getsinglepropertymodes this instance.
        /// </summary>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool getsinglepropertymode()
        {
            bool singlepropertymode = true;
            try
            {
                singlepropertymode = ATILoyaltyLiteDataAccess.getsinglepropertymode();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return singlepropertymode;
        }
        /// <summary>
        /// Gets the maximum comp qty.
        /// </summary>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public int getMaxCompQty()
        {
            int maxCompQty = 10;
            try
            {
                maxCompQty = ATILoyaltyLiteDataAccess.getMaxCompQty();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return maxCompQty;
        }
        /// <summary>
        /// Getcorpprops this instance.
        /// </summary>
        /// <returns>System.String.</returns>
        [OperationBehavior]
        public string getcorpprop()
        {
            string corpprop = "";
            try
            {
                corpprop = ATILoyaltyLiteDataAccess.getcorpprop();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return corpprop;
        }

        /// <summary>
        /// Gets the nine digit player identifier.
        /// </summary>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool getNineDigitPlayerId()
        {
            bool nineDigitPlayerId = true;
            try
            {
                nineDigitPlayerId = ATILoyaltyLiteDataAccess.getNineDigitPlayerId();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return nineDigitPlayerId;
        }
        [OperationBehavior]
        public bool IsEncoreSearchEnabled()
        {
            bool IsEncoreSearchEnabled = true;
            try
            {
                IsEncoreSearchEnabled = ATILoyaltyLiteDataAccess.IsEncoreSearchEnabled();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return IsEncoreSearchEnabled;
        }

        /// <summary>
        /// Determines whether [is hybrid CMS enabled].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is hybrid CMS enabled]; otherwise, <c>false</c>.
        /// </returns>
        [OperationBehavior]
        public bool IsHybridCMSEnabled()
        {
            bool IsHybridCMSEnabled = true;
            try
            {
                IsHybridCMSEnabled = ATILoyaltyLiteDataAccess.IsHybridCMSEnabled();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return IsHybridCMSEnabled;
        }
        /// <summary>
        /// Gets the password exp notify period.
        /// </summary>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long getPwdExpNotifyPeriod()
        {
            long pwdExpNotifyPeriod = 0;
            try
            {
                pwdExpNotifyPeriod = ATILoyaltyLiteDataAccess.getPwdExpNotifyPeriod();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return pwdExpNotifyPeriod;

        }
        #endregion

        /// <summary>
        /// Retrieves the reservations choice credits.
        /// </summary>
        /// <param name="objrequest">The objrequest.</param>
        /// <returns>List&lt;RedeemRoomRates&gt;.</returns>
        [OperationBehavior]
        public List<RedeemRoomRates> RetrieveReservationsChoiceCredits(RetrieveReservationDetails objrequest)
        {
            List<RedeemRoomRates> result = new List<RedeemRoomRates>();
            try
            {
                result = ATILoyaltyLiteDataAccess.RetrieveChoiceCreditInformation(objrequest);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Redeems the choice credit confirm.
        /// </summary>
        /// <param name="reservation">The reservation.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool RedeemChoiceCreditConfirm(string reservation, long PlayerID)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteDataAccess.BucketRedeemHotel_ConfirmStatus(reservation, PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the player information synchronize data.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns>PlayerInfoSyncData.</returns>
        public PlayerInfoSyncData GetPlayerInformationSyncData(string universalPlayerID)
        {
            return PlayerInformationSyncManager.GetPlayerInformationSyncData(universalPlayerID);
        }

        /// <summary>
        /// Synchronizes the player.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="properties">The properties.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool SyncPlayer(string universalPlayerID, List<propertyIdDet> properties, long userId)
        {
            var pushEnrollSuccess = false;
            var forceUpdate = PlayerInformationSyncManager.SyncPlayer(universalPlayerID, properties);
            if (forceUpdate != null && forceUpdate.Tables.Count > 0 && forceUpdate.Tables[0].Rows.Count > 0)
            {
                PostPublisherMessage(forceUpdate, userId);
                pushEnrollSuccess = true;
            }
            return pushEnrollSuccess;
        }

        /// <summary>
        /// Synchronizes the player pin.
        /// </summary>
        /// <param name="PlayerPin">The player pin.</param>
        /// <param name="DefaultPropId">The default property identifier.</param>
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
        public void SyncPlayerPin(string PlayerPin, long DefaultPropId, long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged, long userId)
        {
            PlayerInformationSyncManager.SyncPlayerPin(PlayerPin, DefaultPropId, playerId, universalPlayerId, transStation, transEmployee, propertyId, profileChanged, addressChanged, emailChanged, identChanged, stopChanged, phoneChanged, clubChanged, userId);
        }

        /// <summary>
        /// Synchronizes the player after update.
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
        public void SyncPlayerAfterUpdate(long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged, long userId)
        {
            PlayerInformationSyncManager.SyncPlayerAfterUpdate(playerId, universalPlayerId, transStation, transEmployee, propertyId, profileChanged, addressChanged, emailChanged, identChanged, stopChanged, phoneChanged, clubChanged, userId);
        }

        /// <summary>
        /// Gets the push enrollment data.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns>PushEnrollmentData.</returns>
        public PushEnrollmentData GetDeliveryEnrollmentData(string universalPlayerID)
        {
            return PushEnrollmentManager.GetPushEnrollmentData(universalPlayerID);
        }

        /// <summary>
        /// Pushes the enrollment.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="property">The property.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public void PushEnrollment(string universalPlayerId, long playerId, List<propertyIdDet> properties, long? sessionUserId)
        {

            List<PreferenceProperty> preferenceProperties = ATILoyaltyLiteDataAccess.GetAllActiveProperty();
            foreach (var item in properties)
            {
                var property = preferenceProperties.FirstOrDefault(x => x.PropertyID == item.PropertyID);

                UC_ST_Transaction transactionObject = new UC_ST_Transaction();
                transactionObject.TransactionID = IdGenerator.Next();
                transactionObject.MessageID = IdGenerator.Next();
                transactionObject.TransactionXML = "";
                transactionObject.PropertyID = property.PropertyID;
                transactionObject.TransactionDateTime = DateTime.Now;
                transactionObject.GameDateTime = DateTime.Now;
                transactionObject.MessageVersion = "1.5.1";
                transactionObject.TransactionType = "FORCEENROLLMENT";
                transactionObject.CreatedDate = DateTime.Now;
                transactionObject.CreatedBy = "SP";
                transactionObject.UniversalPlayerID = universalPlayerId;
                transactionObject.PropertyCode = property.CorpProp;
                transactionObject.PlayerID = playerId;

                RestApiHelper restApiAccessLayer = AtiBackendApiHelper.AccessApi(sessionUserId);
                restApiAccessLayer.PostPublisherMessage(transactionObject, BusConstant.RoutingKey.PatronLogix, transactionObject.TransactionType);
            }
        }

        /// <summary>
        /// Gets the display name of the bucket.
        /// </summary>
        /// <returns>List&lt;BucketDisplayName&gt;.</returns>
        public List<BucketDisplayName> GetBucketDisplayName()
        {
            List<BucketDisplayName> result = new List<BucketDisplayName>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetBucketDisplayName();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the display name of the tier.
        /// </summary>
        /// <returns>System.String.</returns>
        [OperationBehavior]
        public string getTierDisplayName()
        {
            string tierDisplayName = null;
            try
            {
                tierDisplayName = ATILoyaltyLiteDataAccess.getTierDisplayName();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return tierDisplayName;
        }

        /// <summary>
        /// Gets the comment priority.
        /// </summary>
        /// <returns>List&lt;CommentPriority&gt;.</returns>
        [OperationBehavior]
        public List<CommentPriority> GetCommentPriority()
        {
            List<CommentPriority> result = new List<CommentPriority>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetCommentPriority();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the comment types.
        /// </summary>
        /// <returns>List&lt;CommentType&gt;.</returns>
        [OperationBehavior]
        public List<CommentType> GetCommentTypes()
        {
            List<CommentType> result = new List<CommentType>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetCommentTypes();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the ad group department xref.
        /// </summary>
        /// <param name="ADGroupIDs">The ad group i ds.</param>
        /// <returns>List&lt;ADGroupDepartmentXref&gt;.</returns>
        [OperationBehavior]
        public List<ADGroupDepartmentXref> GetADGroupDepartmentXref(string ADGroupIDs)
        {
            List<ADGroupDepartmentXref> result = new List<ADGroupDepartmentXref>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetADGroupDepartmentXref(ADGroupIDs);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the comment.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="adGroupIDs">The ad group i ds.</param>
        /// <param name="user">The user.</param>
        /// <returns>List&lt;Comment&gt;.</returns>
        [OperationBehavior]
        public List<Comment> GetComment(long PlayerId, string adGroupIDs, string user)
        {
            List<Comment> result = new List<Comment>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetComment(PlayerId, adGroupIDs, user);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Inserts the comment.
        /// </summary>
        /// <param name="objCommen">The object commen.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool InsertComment(Comment objCommen, long? sessionUserId)
        {
            DataSet result = new DataSet();

            try
            {
                if (!string.IsNullOrEmpty(objCommen.User))
                {
                    result = ATILoyaltyLiteDataAccess.InsertComment(objCommen);
                    if (result != null)
                    {
                        PostPublisherMessage(result, sessionUserId);
                    }
                }
            }
            catch (Exception ex)
            {
                result = null;
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result != null;


        }

        /// <summary>
        /// Inserts the comment entry.
        /// </summary>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool InsertCommentEntry(CommentEntry objCommentEntry, long? sessionUserId)
        {
            DataSet ds = null;
            try
            {
                ds = ATILoyaltyLiteDataAccess.InsertCommentEntry(objCommentEntry);
                if (ds != null)
                {
                    PostPublisherMessage(ds, sessionUserId);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return ds != null;

        }

        /// <summary>
        /// Inserts the comment audit log.
        /// </summary>
        /// <param name="objCommentAuditLog">The object comment audit log.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool InsertCommentAuditLog(CommentAuditLog objCommentAuditLog)
        {
            bool result = false;

            try
            {
                result = ATILoyaltyLiteDataAccess.InsertCommentAuditLog(objCommentAuditLog);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;


        }

        /// <summary>
        /// Updates the comment.
        /// </summary>
        /// <param name="objComment">The object comment.</param>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool UpdateComment(Comment objComment, CommentEntry objCommentEntry, long? sessionUserId)
        {
            DataSet result = null;

            try
            {
                result = ATILoyaltyLiteDataAccess.UpdateComment(objComment, objCommentEntry);
                if (result != null)
                {
                    PostPublisherMessage(result, sessionUserId);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result != null;


        }

        /// <summary>
        /// Updates the comment entry.
        /// </summary>
        /// <param name="objCommentEntry">The object comment entry.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool UpdateCommentEntry(CommentEntry objCommentEntry, long? sessionUserId)
        {
            DataSet ds = null;
            try
            {
                if (!string.IsNullOrEmpty(objCommentEntry.User))
                {
                    ds = ATILoyaltyLiteDataAccess.UpdateCommentEntry(objCommentEntry);
                    if (ds != null)
                    {
                        PostPublisherMessage(ds, sessionUserId);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return ds != null;


        }

        /// <summary>
        /// Inserts the interest ins and update.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="interestList">The interest list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool InsertInterest_InsAndUpdate(long PlayerId, string interestList, string updatedBy)
        {
            bool result = false;

            try
            {
                result = ATILoyaltyLiteDataAccess.InsertInterest_InsAndUpdate(PlayerId, interestList, updatedBy);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;


        }

        /// <summary>
        /// Gets the player un selected interest.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>List&lt;ATI.Loyalty.Lite.Entity.Interest&gt;.</returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.Interest> GetPlayerUnSelectedInterest(long playerID)
        {
            List<ATI.Loyalty.Lite.Entity.Interest> result = new List<ATI.Loyalty.Lite.Entity.Interest>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetPlayerUnSelectedInterest(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the player selected interest.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>List&lt;ATI.Loyalty.Lite.Entity.Interest&gt;.</returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.Interest> GetPlayerSelectedInterest(long playerID)
        {
            List<ATI.Loyalty.Lite.Entity.Interest> result = new List<ATI.Loyalty.Lite.Entity.Interest>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetPlayerSelectedInterest(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the player hosts by player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>IEnumerable&lt;PlayerHost&gt;.</returns>
        public IEnumerable<PlayerHost> GetPlayerHostsByPlayerId(long playerId)
        {
            List<PlayerHost> result = new List<PlayerHost>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetPlayerHostsByPlayerId(playerId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
                return result;
            }

            return result;
        }

        /// <summary>
        /// Saving Player's primary host per host type
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="userId"></param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="playerHosts"></param>
        /// <returns></returns>
        public long PlayerHostDetail_Primary_Update(long playerId, string userId, long? sourcePropertyID, List<PlayerHost> playerHosts)
        {
            long resultId = 0;

            try
            {
                resultId = ATILoyaltyLiteDataAccess.PlayerHostDetail_Primary_Update(playerId, userId, sourcePropertyID, playerHosts);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{typeof(ATILoyaltyLiteDataAccess).Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = LOYALTY_LITE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return resultId;
        }

        /// <summary>
        /// Gets the player host detail by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>PlayerHostDetail.</returns>
        public PlayerHostDetail GetPlayerHostDetailById(long id)
        {
            PlayerHostDetail result = new PlayerHostDetail();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetPlayerHostDetailById(id);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }
        [OperationBehavior]
        /// <summary>
        /// Gets the player comp transactions.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List&lt;ChoiceCompTransactions&gt;.</returns>
        public List<Ati.Buckets.Models.BO.PlayerCompTransaction> GetPlayerCompTransactions(long playerId, long UpdatedBy, PlayerTransactionSearchOption playerTransactionSearchOption)
        {
            List<Ati.Buckets.Models.BO.PlayerCompTransaction> playerCompTransactions = new List<Ati.Buckets.Models.BO.PlayerCompTransaction>();
            try
            {
                object result = AtiBucketApiHandler.AccessApi(UpdatedBy).GetPlayerTransaction(playerId, playerTransactionSearchOption);
                if (result != null)
                {
                    playerCompTransactions = JsonConvert.DeserializeObject<List<Ati.Buckets.Models.BO.PlayerCompTransaction>>(result.ToString());
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return playerCompTransactions;
        }

        [OperationBehavior]
        /// <summary>
        /// Gets the player comp transactions.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List&lt;ChoiceCompTransactions&gt;.</returns>
        public List<Ati.Buckets.Models.BO.PlayerPromoTransactions> GetPlayerPromoTransactions(long playerId, long UpdatedBy, PlayerPromoTransactionSearchOption playerPromoTransactionSearchOption)
        {
            List<Ati.Buckets.Models.BO.PlayerPromoTransactions> playerPromoTransactions = new List<Ati.Buckets.Models.BO.PlayerPromoTransactions>();
            try
            {
                playerPromoTransactions = AtiBucketApiHandler.AccessApi(UpdatedBy).GetPlayerTransactionsPromo(playerId, playerPromoTransactionSearchOption);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return playerPromoTransactions;
        }

        [OperationBehavior]
        /// <summary>
        /// Get bucket views.
        /// </summary>        
        public List<BucketViewInfo> GetBucketViews(long UpdatedBy)
        {
            List<BucketViewInfo> bucketViews = new List<BucketViewInfo>();
            try
            {
                bucketViews = AtiBucketApiHandler.AccessApi(UpdatedBy).GetAllBucketViews();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return bucketViews;
        }

        [OperationBehavior]
        /// <summary>
        /// Gets the player comp transactions.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List&lt;ChoiceCompTransactions&gt;.</returns>
        public List<Ati.Buckets.Models.BO.PlayerPromoTransactionDetail> GetPlayerPromoTransactionDetail(long transactionId, long UpdatedBy)
        {
            List<Ati.Buckets.Models.BO.PlayerPromoTransactionDetail> playerPromoTransactionDetail = new List<Ati.Buckets.Models.BO.PlayerPromoTransactionDetail>();
            try
            {
                playerPromoTransactionDetail = AtiBucketApiHandler.AccessApi(UpdatedBy).GetPlayerTransactionDetailPromo(transactionId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return playerPromoTransactionDetail;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.PlayerNonCompTransaction> GetPlayerNonCompTransactions(long playerId, long UpdatedBy, PlayerTransactionSearchOption playerTransactionSearchOption)
        {
            List<Ati.Buckets.Models.BO.PlayerNonCompTransaction> playerNonCompTransactions = new List<Ati.Buckets.Models.BO.PlayerNonCompTransaction>();
            try
            {
                object result = AtiBucketApiHandler.AccessApi(UpdatedBy).GetPlayerTransaction(playerId, playerTransactionSearchOption);
                if (result != null)
                {
                    playerNonCompTransactions = JsonConvert.DeserializeObject<List<Ati.Buckets.Models.BO.PlayerNonCompTransaction>>(result.ToString());
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return playerNonCompTransactions;
        }

        [OperationBehavior]
        public Ati.Buckets.Models.BO.PlayerCompTransactionDetail GetPlayerCompTransactionsDetail(long transactionId, long UpdatedBy)
        {
            Ati.Buckets.Models.BO.PlayerCompTransactionDetail playerCompTransactions = new Ati.Buckets.Models.BO.PlayerCompTransactionDetail();
            try
            {
                object result = AtiBucketApiHandler.AccessApi(UpdatedBy).GetPlayerTransactionDetail(transactionId, true);
                if (result != null)
                {
                    var lstTransactionDetails = JsonConvert.DeserializeObject<List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail>>(result.ToString());
                    if (lstTransactionDetails != null && lstTransactionDetails.Any())
                    {
                        playerCompTransactions = lstTransactionDetails[0];
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return playerCompTransactions;
        }
        [OperationBehavior]
        public Ati.Buckets.Models.BO.PlayerNonCompTransactionDetail GetPlayerNonCompTransactionsDetail(long transactionId, long UpdatedBy)
        {
            Ati.Buckets.Models.BO.PlayerNonCompTransactionDetail playerNonCompTransactionsDetail = new Ati.Buckets.Models.BO.PlayerNonCompTransactionDetail();
            try
            {
                object result = AtiBucketApiHandler.AccessApi(UpdatedBy).GetPlayerTransactionDetail(transactionId, false);
                if (result != null)
                {
                    var lstTransactionDetails = JsonConvert.DeserializeObject<List<Ati.Buckets.Models.BO.PlayerNonCompTransactionDetail>>(result.ToString());
                    if (lstTransactionDetails != null && lstTransactionDetails.Any())
                    {
                        playerNonCompTransactionsDetail = lstTransactionDetails[0];
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return playerNonCompTransactionsDetail;
        }

        /// <summary>
        /// Gets the hotel stay.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<HotelStay> GetHotelStay(long playerId)
        {
            List<HotelStay> result = new List<HotelStay>();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetHotelStay(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }
        /// <summary>
        /// Gets the merge survivor.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>PlayerSurvivorInfo.</returns>
        public PlayerSurvivorInfo GetMergeSurvivor(long playerId)
        {
            PlayerSurvivorInfo result = new PlayerSurvivorInfo();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetMergeSurvivor(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the player promotions.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>List&lt;PlayerPromotion&gt;.</returns>
        public List<PlayerPromotion> GetPlayerPromotions(string universalPlayerId)
        {
            List<PlayerPromotion> result = new List<PlayerPromotion>();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetPlayerPromotions(universalPlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event achiever.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>List&lt;PromotionEvent&gt;.</returns>
        public List<PromotionEvent> GetPromotionEventAchiever(int promotionId, string universalPlayerId)
        {
            List<PromotionEvent> result = new List<PromotionEvent>();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetPromotionEventAchiever(promotionId, universalPlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event achiever prize.
        /// </summary>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List&lt;PromotionEventPrize&gt;.</returns>
        public List<PromotionEventPrize> GetPromotionEventAchieverPrize(long promotionEventId, long playerId)
        {
            List<PromotionEventPrize> result = new List<PromotionEventPrize>();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetPromotionEventAchieverPrize(promotionEventId, playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event achiever prize criteria.
        /// </summary>
        /// <param name="promotionEventPrizeId">The promotion event prize identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List&lt;PromotionEventPrizeCriteria&gt;.</returns>
        public List<PromotionEventPrizeCriteria> GetPromotionEventAchieverPrizeCriteria(long promotionEventPrizeId, long playerId)
        {
            List<PromotionEventPrizeCriteria> result = new List<PromotionEventPrizeCriteria>();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetPromotionEventAchieverPrizeCriteria(promotionEventPrizeId, playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event pick x.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>List&lt;PromotionEvent&gt;.</returns>
        public List<PromotionEvent> GetPromotionEventPickX(int promotionId, string universalPlayerId)
        {
            List<PromotionEvent> result = new List<PromotionEvent>();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetPromotionEventPickX(promotionId, universalPlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the promotion event entries detail.
        /// </summary>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>PromotionEventEntriesDetail.</returns>
        public PromotionEventEntriesDetail GetPromotionEventEntriesDetail(int promotionEventId, long playerId)
        {
            PromotionEventEntriesDetail result = new PromotionEventEntriesDetail();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetPromotionEventEntriesDetail(promotionEventId, playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the available un assigned promotions.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List&lt;PlayerPromotion&gt;.</returns>
        public List<PlayerPromotion> GetAvailableUnAssignedPromotions(long playerId)
        {
            List<PlayerPromotion> result = new List<PlayerPromotion>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetAvailableUnAssignedPromotions(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Method to get add player to promotion reason codes
        /// </summary>
        /// <returns>List&lt;ReasonCodeInfo&gt;.</returns>
        public List<ReasonCodeInfo> GetPlayerPromotionsReasonCodes()
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteDataAccess.GetPlayerPromotionsReasonCodes();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }


            return objReasonCodeInfo;
        }

        /// <summary>
        /// Adds the promotion to player.
        /// </summary>
        /// <param name="playerPromotion">The player promotion.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool AddPromotionToPlayer(PlayerPromotion playerPromotion)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.AddPromotionToPlayer(playerPromotion);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Adds the promotion event to player.
        /// </summary>
        /// <param name="promotionEvent">The promotion event.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool AddPromotionEventToPlayer(PromotionEvent promotionEvent)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.AddPromotionEventToPlayer(promotionEvent);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Qualifies the player for award.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="prizeId">The prize identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool QualifyPlayerForAward(long playerId, long prizeId, string source)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.QualifyPlayerForAward(playerId, prizeId, source);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Acvs the verify player for award redeem.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="PromoEventPrizeID">The promo event prize identifier.</param>
        /// <returns>DataSet.</returns>
        public DataSet acv_VerifyPlayerForAwardRedeem(string playerId, long PromoEventPrizeID)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.acv_VerifyPlayerForAwardRedeem(playerId, PromoEventPrizeID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Activates the remaining entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool ActivateRemainingEntries(long playerId, int promotionEventId, string source)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.ActivateRemainingEntries(playerId, promotionEventId, source);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Adjusts the activated entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="amount">The amount.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="comments">The comments.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool AdjustActivatedEntries(long playerId, int promotionEventId, decimal amount, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.AdjustActivatedEntries(playerId, promotionEventId, amount, propertyId, comments, reasonCodeId, loggedInUser, isPasswordUsed);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Adjusts the awarded entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionEventId">The promotion event identifier.</param>
        /// <param name="amount">The amount.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="comments">The comments.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool AdjustAwardedEntries(long playerId, int promotionEventId, decimal amount, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.AdjustAwardedEntries(playerId, promotionEventId, amount, propertyId, comments, reasonCodeId, loggedInUser, isPasswordUsed);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the pick x entry print template.
        /// </summary>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <returns>System.String.</returns>
        public string GetPickXEntryPrintTemplate(int promotionId)
        {
            string returnValue = null;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.GetPickXEntryPrintTemplate(promotionId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Records the printed pick x entries.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <param name="entryCount">The entry count.</param>
        /// <param name="action">The action.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool RecordPrintedPickXEntries(long playerId, int promotionId, int entryCount, string action, string loggedInUser)
        {
            bool returnValue = false;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.RecordPrintedPickXEntries(playerId, promotionId, entryCount, action, "HALo.SideCar", loggedInUser);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the available un assigned promotion events.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="promotionId">The promotion identifier.</param>
        /// <returns>List&lt;PromotionEvent&gt;.</returns>
        public List<PromotionEvent> GetAvailableUnAssignedPromotionEvents(long playerId, int promotionId)
        {
            List<PromotionEvent> promotionEventsList = new List<PromotionEvent>();
            try
            {
                promotionEventsList = ATILoyaltyLiteDataAccess.GetAvailableUnAssignedPromotionEvents(playerId, promotionId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return promotionEventsList;
        }

        /// <summary>
        /// Gets the player offers.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyIds">The property ids.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <param name="DapOverride">if set to <c>true</c> [dap override].</param>
        /// <returns>List&lt;Offer&gt;.</returns>
        public List<Offer> GetPlayerOffers(long playerId, string propertyIds, long defaultPropertyID, string statusList = "1", string offerName = "", DateTime? validFromDate = null, DateTime? validToDate = null)
        {
            List<Offer> playerOffersList = new List<Offer>();
            try
            {
                playerOffersList = ATILoyaltyLiteDataAccess.GetPlayerOffers(playerId, propertyIds, defaultPropertyID, statusList, offerName, validFromDate, validToDate);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return playerOffersList;
        }

        /// <summary>
        /// Gets all active offers not associated to player.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns>List&lt;Offer&gt;.</returns>
        public List<Offer> GetAllActiveOffersNotAssociatedToPlayer(long playerId, string propertyIDs, long defaultPropertyID, string offerName = null, DateTime? fromDate = null, DateTime? toDate = null, bool? isPrivate = false, int skip = 0, int top = 1000)
        {
            List<Offer> allActiveOffers = new List<Offer>();

            try
            {
                allActiveOffers = ATILoyaltyLiteDataAccess.GetAllActiveOffersNotAssociatedToPlayer(playerId, propertyIDs, defaultPropertyID, offerName, fromDate, toDate, isPrivate, skip: skip, top: top);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return allActiveOffers;
        }

        /// <summary>
        /// Gets the offer details.
        /// </summary>
        /// <param name="OfferMasterId">The offer master identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns>Offer.</returns>
        public Offer GetOfferDetails(long? OfferMasterId, long? playerId, string propertyIDs)
        {
            Offer objOffer = new Offer();
            try
            {
                objOffer = ATILoyaltyLiteDataAccess.GetOfferById(OfferMasterId, playerId, propertyIDs);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return objOffer;
        }

        /// <summary>
        /// Assigns the offer to player.
        /// </summary>
        /// <param name="offer">The offer.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="comments">The comments.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <param name="Source">The source.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="AuthorizerId">The authorizer identifier.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long AssignOfferToPlayer(Offer offer, long playerId, long propertyId, string comments, long reasonCodeId, string loggedInUser, bool isPasswordUsed, string Source, long PropertyId, string AuthorizerId, int sessionUserId, bool hasDapOverridePermission)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.AssignOfferToPlayer(offer, playerId, propertyId, comments, reasonCodeId, loggedInUser, isPasswordUsed, Source, PropertyId, AuthorizerId);
                if (offer.OfferType.Equals(GlobalConstants.PROMO_OFFER_TYPE, StringComparison.InvariantCultureIgnoreCase) && offer.OfferMasterId > 0)
                {
                    string response = this.AddPlayerOffer(sessionUserId, result, propertyId, hasDapOverridePermission);
                    if (!string.IsNullOrEmpty(response))
                    {
                        //if we keep it 0 then we can't identify if the service call fail OR stored procedure fail So Need to set a value to identify the case if any service call fails.
                        //Adverse testing scenario.

                        result = long.MaxValue;
                        ErrorLogInfo objErr = new ErrorLogInfo()
                        {
                            Active = true,
                            LogDate = DateTime.Now,
                            LogMessage = response,
                            LogType = reflection.MethodBase.GetCurrentMethod().Name,
                            SourceType = SOURCETYPE
                        };

                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the assign offers reason code.
        /// </summary>
        /// <returns>List&lt;ReasonCodeInfo&gt;.</returns>
        public List<ReasonCodeInfo> getAssignOffersReasonCode()
        {
            List<ReasonCodeInfo> result = new List<ReasonCodeInfo>();
            try
            {
                result = ATILoyaltyLiteDataAccess.getAssignOffersReasonCode();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the offer restrictions.
        /// </summary>
        /// <param name="offerId">The offer identifier.</param>
        /// <returns>List&lt;OfferRestrictions&gt;.</returns>
        public List<OfferRestrictions> GetOfferRestrictions(long offerId)
        {
            List<OfferRestrictions> restrictions = new List<OfferRestrictions>();
            try
            {
                restrictions = ATILoyaltyLiteDataAccess.GetOfferRestrictions(offerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return restrictions;
        }

        /// <summary>
        /// Removes the player offer.
        /// </summary>
        /// <param name="playerOfferID">The player offer identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="Source">The source.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="UserId">The user identifier.</param>
        /// <param name="AuthorizerId">The authorizer identifier.</param>
        /// <param name="TransactionDate">The transaction date.</param>
        [OperationBehavior]
        public void RemovePlayerOffer(long playerOfferID, string loggedInUser, string Source, long PropertyId, string UserId, string AuthorizerId, DateTime TransactionDate, string offerType, int sessionUserId, long playerId, string comments, long? reasonCodeId, bool? isPasswordUsed)
        {
            try
            {
                ATILoyaltyLiteDataAccess.RemovePlayerOffer(playerOfferID, loggedInUser, Source, PropertyId, UserId, AuthorizerId, TransactionDate, playerId, comments, reasonCodeId, isPasswordUsed);
                if (offerType.Equals(GlobalConstants.PROMO_OFFER_TYPE, StringComparison.InvariantCultureIgnoreCase))
                {
                    string response = this.DeletePlayerPromoOffer(sessionUserId, playerOfferID);
                    if (!string.IsNullOrEmpty(response))
                    {
                        ErrorLogInfo objErr = new ErrorLogInfo()
                        {
                            Active = true,
                            LogDate = DateTime.Now,
                            LogMessage = response,
                            LogType = reflection.MethodBase.GetCurrentMethod().Name,
                            SourceType = SOURCETYPE
                        };

                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }
        /// <summary>
        /// Reservers the player offer.
        /// </summary>
        /// <param name="playerOfferID">The player offer identifier.</param>
        /// <param name="isReserve">if set to <c>true</c> [is reserve].</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="strComments">The string comments.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="passwordEntered">if set to <c>true</c> [password entered].</param>
        /// <param name="Source">The source.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="UserId">The user identifier.</param>
        /// <param name="AuthorizerId">The authorizer identifier.</param>
        /// <param name="TransactionDate">The transaction date.</param>
        public void ReserverPlayerOffer(long playerOfferID, bool isReserve, string loggedInUser, string strComments, long playerId, long propertyId, long? reasonCodeId, bool? passwordEntered, string Source, long PropertyId, string UserId, string AuthorizerId, DateTime TransactionDate)
        {
            try
            {
                ATILoyaltyLiteDataAccess.ReserverPlayerOffer(playerOfferID, isReserve, loggedInUser, strComments, playerId, propertyId, reasonCodeId, passwordEntered, Source, PropertyId, UserId, AuthorizerId, TransactionDate);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }

        /// <summary>
        /// Gets the player bucket awards.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <param name="DapOverride">if set to <c>true</c> [dap override].</param>
        /// <returns>List&lt;BucketAward&gt;.</returns>
        public List<BucketAward> GetPlayerBucketAwards(long playerId, string statusList = "A", bool? DapOverride = false, List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null)
        {
            List<BucketAward> bucketAwardList = new List<BucketAward>();
            try
            {
                bucketAwardList = ATILoyaltyLiteDataAccess.GetPlayerBucketAwards(playerId, statusList, DapOverride, bucketViewId, propertyIds, bucketAwardName);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return bucketAwardList;
        }

        [OperationBehavior]
        public DataSet GetBucketAwardTransaction(long bucketAwardId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetBucketAwardTransaction(bucketAwardId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return ds;
        }

        /// <summary>
        /// Usps the uc x bucket award void by bucket award identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public string USP_UC_X_BucketAward_VoidByBucketAwardId(long BucketAwardId, long UpdatedBy, long defaultProperty, long playerId)
        {
            string result = string.Empty;
            try
            {
                ExternalTransaction externalTransaction = new ExternalTransaction();
                externalTransaction.InterfaceName = InterfacesEnum.LoyaltyLite.ToString();
                externalTransaction.PropertyId = defaultProperty;

                string response = AtiBucketApiHandler.AccessApi(UpdatedBy).VoidPlayerAward(playerId, BucketAwardId, externalTransaction);
                if (!string.IsNullOrEmpty(response))
                {
                    result = response;
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        public long VoidUploadedAwardBatch(long? batchId, long? bucketAwardID, long UpdatedBy, long userPropertyId, bool isDapOverrideGranted)
        {
            long processedCount = 0;
            try
            {
                processedCount = ATILoyaltyLiteDataAccess.VoidUploadedAwardBatch(batchId, bucketAwardID, UpdatedBy, userPropertyId, isDapOverrideGranted);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return processedCount;
        }

        /// <summary>
        /// Usps the uc pl bucket award insert.
        /// </summary>
        /// <param name="bucketAwardTypeId">The bucket award type identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public long usp_UC_PL_BucketAward_Insert(long bucketAwardTypeId, long playerId, int createdBy, long defaultProperty, DateTime? startDate, DateTime? endDate)
        {
            long result = -1;
            try
            {
                result = ATILoyaltyLiteDataAccess.usp_UC_PL_BucketAward_Insert(bucketAwardTypeId, playerId, createdBy, defaultProperty, startDate, endDate);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public string AddPlayerAward(long playerId, long bucketAwardId, int sessionId, long propertyId, bool hasDapOverridePermission, int bucketViewId = 0)
        {
            string result = string.Empty;
            try
            {
                ExternalTransaction externalTransaction = new ExternalTransaction();
                externalTransaction.InterfaceName = InterfacesEnum.LoyaltyLite.ToString();
                externalTransaction.PropertyId = propertyId;
                externalTransaction.HasDapOverridePermission = hasDapOverridePermission;
                result = AtiBucketApiHandler.AccessApi(sessionId).AddPlayerAward(playerId, bucketAwardId, externalTransaction, bucketViewId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the player bucket awards by identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="bucketTransId">The bucket trans identifier.</param>
        /// <returns>List&lt;BucketAwardDetail&gt;.</returns>
        public List<BucketAwardDetail> GetPlayerBucketAwardsByID(long? BucketAwardId, long? bucketTransId)
        {
            List<BucketAwardDetail> bucketAwardList = new List<BucketAwardDetail>();
            try
            {
                bucketAwardList = ATILoyaltyLiteDataAccess.GetPlayerBucketAwardsByID(BucketAwardId, bucketTransId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return bucketAwardList;
        }

        /// <summary>
        /// Gets the bucket award blackout by type identifier.
        /// </summary>
        /// <param name="BucketAwardBlackoutId">The bucket award blackout identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>List&lt;BucketAwardBlackoutDetail&gt;.</returns>
        public List<BucketAwardBlackoutDetail> GetBucketAwardBlackoutByTypeID(long BucketAwardBlackoutId, long PlayerID)
        {
            List<BucketAwardBlackoutDetail> bucketAwardBlackoutList = new List<BucketAwardBlackoutDetail>();
            try
            {
                bucketAwardBlackoutList = ATILoyaltyLiteDataAccess.GetBucketAwardBlackoutByTypeID(BucketAwardBlackoutId, PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return bucketAwardBlackoutList;
        }

        /// <summary>
        /// Gets the not assigned bucket award.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns>List&lt;BucketAward&gt;.</returns>
        public List<BucketAward> GetNotAssignedBucketAward(long playerId, string statusList = "A", List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null, bool? IsPrivate = null)
        {
            List<BucketAward> bucketAwardList = new List<BucketAward>();
            try
            {
                bucketAwardList = ATILoyaltyLiteDataAccess.GetNotAssignedBucketAward(playerId, statusList, bucketViewId, propertyIds, bucketAwardName, IsPrivate);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return bucketAwardList;
        }

        /// <summary>
        /// Gets the link types.
        /// </summary>
        /// <returns>List&lt;LinkTypeInfo&gt;.</returns>
        public List<LinkTypeInfo> getLinkTypes()
        {
            List<LinkTypeInfo> result = new List<LinkTypeInfo>();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetLinkTypes();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Verifies the player linking.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="linkedplayerID">The linkedplayer identifier.</param>
        /// <param name="PlayerLinkType">Type of the player link.</param>
        /// <returns>List&lt;System.String&gt;.</returns>
        public List<string> VerifyPlayerLinking(long playerID, long linkedplayerID, long PlayerLinkType)
        {
            List<string> result = new List<string>();
            try
            {
                result = ATILoyaltyLiteDataAccess.VerifyPlayerLinking(playerID, linkedplayerID, PlayerLinkType);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the ad group entry adjustment limits.
        /// </summary>
        /// <param name="adGroupIds">The ad group ids.</param>
        /// <returns>System.Decimal.</returns>
        public decimal GetADGroupEntryAdjustmentLimits(string adGroupIds)
        {
            decimal limit = 0;
            try
            {
                limit = ATILoyaltyLiteDataAccess.GetADGroupEntryAdjustmentLimits(adGroupIds);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return limit;
        }

        /// <summary>
        /// Gets the player running balances.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <returns>List&lt;RunningBalance&gt;.</returns>
        public List<Ati.Buckets.Models.BO.RunningBalance> GetPlayerRunningBalances(short bucketViewId, long playerId, DateTimeOffset? fromDTO, DateTimeOffset? toDTO, int sessionUserId)
        {
            List<Ati.Buckets.Models.BO.RunningBalance> balances = null;

            try
            {
                RunningBalanceRequest filters = new RunningBalanceRequest()
                {
                    BucketViewId = bucketViewId,
                    FromDTO = fromDTO,
                    ToDTO = toDTO,
                    PlayerId = playerId,
                    Top = 100000,
                    Skip = 0

                };
                balances = AtiBucketApiHandler.AccessApi(sessionUserId).GetNetRunningBalance(filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                _dataAccessLayer.LogError(objErr);
            }
            return balances;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.RunningBalanceDetail> GetPlayerRunningBalanceDetails(short bucketViewId, long playerId, DateTime gamingDate, int sessionUserId)
        {
            List<Ati.Buckets.Models.BO.RunningBalanceDetail> balances = null;

            try
            {
                RunningBalanceDetailRequest filters = new RunningBalanceDetailRequest()
                {
                    GamingDate = gamingDate,
                    PlayerId = playerId,
                    BucketViewId = bucketViewId,
                    FromDTO = null,
                    ToDTO = null,
                    Top = 100000,
                    Skip = 0

                };
                balances = AtiBucketApiHandler.AccessApi(sessionUserId).GetRunningBalanceDetails(filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                _dataAccessLayer.LogError(objErr);
            }
            return balances;
        }

        /// <summary>
        /// Gets the cash back earning history.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>List&lt;CashBackEarning&gt;.</returns>
        public List<CashBackEarning> GetCashBackEarningHistory(long PlayerId)
        {
            List<CashBackEarning> cashbackEarnings = null;
            try
            {

                cashbackEarnings = ATILoyaltyLiteDataAccess.GetCashBackEarningHistory(PlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return cashbackEarnings;
        }

        #region Issue Comp

        /// <summary>
        /// Gets the type of the outlet.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>List&lt;TypeInfo&gt;.</returns>
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetOutletType(long ID = 0)
        {
            var output = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetOutletType(ID);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Gets the type of the comp items by outlet.
        /// </summary>
        /// <param name="CompTypeId">The comp type identifier.</param>
        /// <param name="ADGroupList">The ad group list.</param>
        /// <returns>List&lt;CompItemInfo&gt;.</returns>
        public List<CompItemInfo> GetCompItemsByOutletType(long CompTypeId, string ADGroupList)
        {
            var output = new List<CompItemInfo>();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetCompItemsByOutletType(CompTypeId, ADGroupList);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        public List<OutletInfo> GetOutlets(long outletId, string outletName, bool active)
        {
            List<OutletInfo> lstOutletInfo = new List<OutletInfo>();
            try
            {
                lstOutletInfo = ATILoyaltyLiteDataAccess.GetOutlets(outletId, outletName, active);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = "Loyalty Lite"
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstOutletInfo;
        }

        /// <summary>
        /// Validates the user for issue comp.
        /// </summary>
        /// <param name="OutletId">The outlet identifier.</param>
        /// <param name="ADGroupList">The ad group list.</param>
        /// <returns>List&lt;OutletInfo&gt;.</returns>
        public List<OutletInfo> ValidateUserForIssueComp(long OutletId, string ADGroupList)
        {
            var output = new List<OutletInfo>();
            try
            {
                output = ATILoyaltyLiteDataAccess.ValidateUserForIssueComp(OutletId, ADGroupList);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Inserts the comp details audit.
        /// </summary>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="dtGamingDate">The dt gaming date.</param>
        /// <param name="dtActualDateTime">The dt actual date time.</param>
        /// <param name="strPlayerCompID">The string player comp identifier.</param>
        /// <param name="strAccountID">The string account identifier.</param>
        /// <param name="decPlayerCompBalance">The decimal player comp balance.</param>
        /// <param name="strCompItemId">The string comp item identifier.</param>
        /// <param name="strCompName">Name of the string comp.</param>
        /// <param name="strCompDesc">The string comp desc.</param>
        /// <param name="decCompQuantity">The decimal comp quantity.</param>
        /// <param name="decCompGross">The decimal comp gross.</param>
        /// <param name="decCompAmount">The decimal comp amount.</param>
        /// <param name="strCompAutoRedeem">The string comp automatic redeem.</param>
        /// <param name="strCompStatus">The string comp status.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool InsertCompDetailsAUDIT(long lnPlayerId, DateTime dtGamingDate, DateTime dtActualDateTime, string strPlayerCompID, string strAccountID, decimal decPlayerCompBalance, string strCompItemId, string strCompName, string strCompDesc, decimal decCompQuantity, decimal decCompGross, decimal decCompAmount, string strCompAutoRedeem, string strCompStatus)
        {
            var output = false;
            try
            {
                output = ATILoyaltyLiteDataAccess.InsertCompDetailsAUDIT(lnPlayerId, dtGamingDate, dtActualDateTime, strPlayerCompID, strAccountID, decPlayerCompBalance, strCompItemId, strCompName, strCompDesc, decCompQuantity, decCompGross, decCompAmount, strCompAutoRedeem, strCompStatus);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Inserts the comp issuance log.
        /// </summary>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <param name="lnPropertyID">The ln property identifier.</param>
        /// <param name="lnCompdetailID">The ln compdetail identifier.</param>
        /// <param name="strIssuedBy">The string issued by.</param>
        /// <param name="strIssuedIP">The string issued ip.</param>
        /// <param name="strSupervisor">The string supervisor.</param>
        /// <param name="strSupervisorComments">The string supervisor comments.</param>
        /// <returns>System.Int32.</returns>
        public int InsertCompIssuanceLog(long lnPlayerID, long lnPropertyID, long lnCompdetailID, string strIssuedBy, string strIssuedIP, string strSupervisor, string strSupervisorComments)
        {
            var output = 0;
            try
            {
                output = ATILoyaltyLiteDataAccess.InsertCompIssuanceLog(lnPlayerID, lnPropertyID, lnCompdetailID, strIssuedBy, strIssuedIP, strSupervisor, strSupervisorComments);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }
        /// <summary>
        /// Inserts the comp exception log.
        /// </summary>
        /// <param name="lnCompDetailID">The ln comp detail identifier.</param>
        /// <param name="lnReasonCodeID">The ln reason code identifier.</param>
        /// <param name="strExceptionLog">The string exception log.</param>
        /// <param name="strCreatedBy">The string created by.</param>
        /// <returns>System.Int32.</returns>
        public int InsertCompExceptionLog(long lnCompDetailID, long lnReasonCodeID, string strExceptionLog, string strCreatedBy)
        {
            var output = 0;
            try
            {
                output = ATILoyaltyLiteDataAccess.InsertCompExceptionLog(lnCompDetailID, lnReasonCodeID, strExceptionLog, strCreatedBy);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Inserts the comp details.
        /// </summary>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <param name="lnCompTransID">The ln comp trans identifier.</param>
        /// <param name="lnOutletID">The ln outlet identifier.</param>
        /// <param name="lnCompItemID">The ln comp item identifier.</param>
        /// <param name="decCompAmount">The decimal comp amount.</param>
        /// <param name="decCompGross">The decimal comp gross.</param>
        /// <param name="intCompQuantity">The int comp quantity.</param>
        /// <param name="strCompStatus">The string comp status.</param>
        /// <param name="dtTransactionDate">The dt transaction date.</param>
        /// <param name="dtGamingDate">The dt gaming date.</param>
        /// <param name="strCompDesc">The string comp desc.</param>
        /// <param name="strTransStation">The string trans station.</param>
        /// <param name="decPlayerCompBalance">The decimal player comp balance.</param>
        /// <param name="strCreatedBy">The string created by.</param>
        /// <param name="dtCreateddate">The dt createddate.</param>
        /// <param name="strTransEmployee">The string trans employee.</param>
        /// <returns>DataSet.</returns>
        public DataSet InsertCompDetails(long lnPlayerId, long lnPropId, long lnCompTransID, long lnOutletID, long lnCompItemID, decimal decCompAmount, decimal decCompGross, int intCompQuantity, string strCompStatus, DateTime dtTransactionDate, DateTime dtGamingDate, string strCompDesc, string strTransStation, decimal decPlayerCompBalance, string strCreatedBy, DateTime dtCreateddate, string strTransEmployee, long adGroupId)
        {
            var output = new DataSet();
            try
            {
                output = ATILoyaltyLiteDataAccess.InsertCompDetails(lnPlayerId, lnPropId, lnCompTransID, lnOutletID, lnCompItemID, decCompAmount, decCompGross, intCompQuantity, strCompStatus, dtTransactionDate, dtGamingDate, strCompDesc, strTransStation, decPlayerCompBalance, strCreatedBy, dtCreateddate, strTransEmployee, adGroupId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Gets the comp details by identifier.
        /// </summary>
        /// <param name="lnCompDetailId">The ln comp detail identifier.</param>
        /// <returns>DataSet.</returns>
        public DataSet GetCompDetailsById(long lnCompDetailId)
        {
            var output = new DataSet();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetCompDetailsById(lnCompDetailId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }
        /// <summary>
        /// Gets the comp issue details.
        /// </summary>
        /// <param name="CompDetailid">The comp detailid.</param>
        /// <returns>DataSet.</returns>
        public DataSet GetCompIssueDetails(long CompDetailid)
        {
            var output = new DataSet();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetCompIssueDetails(CompDetailid);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Gets the forms.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>List&lt;TypeInfo&gt;.</returns>
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetForms(long ID = 0)
        {
            var output = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetForms(ID);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }


        /// <summary>
        /// Inserts the overriding log.
        /// </summary>
        /// <param name="strIPAddress">The string ip address.</param>
        /// <param name="strComments">The string comments.</param>
        /// <param name="strSupervisorLogin">The string supervisor login.</param>
        /// <param name="strLoginUserName">Name of the string login user.</param>
        /// <param name="strNewValue">The string new value.</param>
        /// <param name="StrOriginalValue">The string original value.</param>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <param name="lnPropertyID">The ln property identifier.</param>
        /// <param name="lnOverrideTypeId">The ln override type identifier.</param>
        /// <param name="StrCreatedBy">The string created by.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="passwordUsed">The password used.</param>
        /// <returns>System.Int32.</returns>
        public int InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue, string StrOriginalValue, long lnPlayerID, long lnPropertyID, OverRideType lnOverrideTypeId, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed)
        {
            var output = 0;
            try
            {
                output = ATILoyaltyLiteDataAccess.InsertOverridingLog(strIPAddress, strComments, strSupervisorLogin, strLoginUserName, strNewValue, StrOriginalValue, lnPlayerID, lnPropertyID, lnOverrideTypeId, StrCreatedBy, transactionID, reasonID, passwordUsed);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Usps the uc l override log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        public void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogout = false)
        {
            try
            {
                ATILoyaltyLiteDataAccess.USP_UC_L_OverrideLog_LoginResult(userId, applicationName, result, propertyId, ipAddress, isLogout);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SIDECAR
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }
        /// <summary>
        /// Validates the property configuration.
        /// </summary>
        /// <param name="StrPropertyList">The string property list.</param>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="StrConfigCode">The string configuration code.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool ValidatePropertyConfig(string StrPropertyList, long lnPlayerId, string StrConfigCode)
        {
            var output = false;
            try
            {
                output = ATILoyaltyLiteDataAccess.ValidatePropertyConfig(StrPropertyList, lnPlayerId, StrConfigCode);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }
        #endregion

        /// <summary>
        /// Gets the player optin types.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List&lt;PlayerOptin&gt;.</returns>
        [OperationBehavior]
        public List<PlayerOptin> GetPlayerOptinTypes(long playerId)
        {
            List<PlayerOptin> optinTypes = new List<PlayerOptin>();
            try
            {
                optinTypes = ATILoyaltyLiteDataAccess.GetPlayerOptinTypes(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return optinTypes;
        }

        /// <summary>
        /// Inserts the player optins.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="optinTypeId">The optin type identifier.</param>
        /// <param name="flag">if set to <c>true</c> [flag].</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool InsertPlayerOptins(string universalPlayerId, int optinTypeId, bool flag)
        {
            bool returnValue = true;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.InsertPlayerOptins(universalPlayerId, optinTypeId, flag);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                LogError(objErr);

                returnValue = false;
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the cash back tier point ratings tables games get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<EarningRatingTableDetail> GetEarningTableRatingsById(long iRatingId)
        {
            var output = new List<EarningRatingTableDetail>();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetEarningTableRatingsById(iRatingId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }


        /// <summary>
        /// Gets the cash back tier point rating slot games get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns>List&lt;CashBackEarningRatingSlotDetail&gt;.</returns>
        [OperationBehavior]
        public List<EarningRatingSlotDetail> GetEarningSlotRatingById(long iRatingId)
        {
            var output = new List<EarningRatingSlotDetail>();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetEarningSlotRatingById(iRatingId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }


        /// <summary>
        /// Gets the cash back rating retail get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns>List&lt;CashBackEarningRatingDetail&gt;.</returns>
        [OperationBehavior]
        public List<EarningRetailRatingDetail> GetEarningRetailRatingById(long iRatingId)
        {
            var output = new List<EarningRetailRatingDetail>();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetEarningRetailRatingById(iRatingId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }


        /// <summary>
        /// Redeems the offer.
        /// </summary>
        /// <param name="playerofferId">The playeroffer identifier.</param>
        /// <param name="redemptionAmount">The redemption amount.</param>
        /// <param name="redeemedBy">The redeemed by.</param>
        /// <param name="OutletId">The outlet identifier.</param>
        /// <param name="RedeemPropertyID">The redeem property identifier.</param>
        /// <param name="overrideBy">The override by.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="source">The source.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <param name="isDapOverride">if set to <c>true</c> [is dap override].</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public long RedeemOffer(long playerofferId, decimal redemptionAmount, string redeemedBy, long? OutletId, long RedeemPropertyID, string overrideBy = null, long? playerId = null, long? propertyId = null, long? reasonCodeId = null, string source = null, long? sourcePropertyID = null, string authorizerID = null, bool? isDapOverride = false)
        {
            try
            {
                return ATILoyaltyLiteDataAccess.RedeemOffer(playerofferId, redemptionAmount, redeemedBy, OutletId, RedeemPropertyID, overrideBy, playerId, propertyId, reasonCodeId, source, sourcePropertyID, authorizerID, isDapOverride);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SIDECAR;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return 0;
        }

        /// <summary>
        /// Assigneds the offer by barcode.
        /// </summary>
        /// <param name="barCode">The bar code.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="_lnPropId">The ln property identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns>AssignedOffer.</returns>
        public AssignedOffer AssignedOfferByBarcode(string barCode, long PlayerID, string UserID, long _lnPropId, string propertyIDs, bool hasAssignPrivateOfferPermission)
        {
            try
            {
                return ATILoyaltyLiteDataAccess.AssignedOfferByBarcode(barCode, PlayerID, UserID, _lnPropId, propertyIDs, hasAssignPrivateOfferPermission);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return new AssignedOffer();
        }

        /// <summary>
        /// Gets the offer reason.
        /// </summary>
        /// <returns>List&lt;OfferReasonCode&gt;.</returns>
        public List<OfferReasonCode> GetOfferReason()
        {
            List<OfferReasonCode> reasons = new List<OfferReasonCode>();
            try
            {
                reasons = ATILoyaltyLiteDataAccess.GetOfferReason();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return reasons;
        }

        /// <summary>
        /// Gets the name of the offer printer.
        /// </summary>
        /// <returns>System.String.</returns>
        public string GetOfferPrinterName()
        {
            string printerName = "OfferXPS";
            try
            {
                printerName = ATILoyaltyLiteDataAccess.GetOfferPrinterName();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return printerName;
        }

        /// <summary>
        /// Gets the theo earning reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns>List&lt;ReasonCodeInfo&gt;.</returns>
        [OperationBehavior]
        public List<ReasonCodeInfo> GetTheoEarningReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteDataAccess.getReasonCodes(OverrideTypeId);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objReasonCodeInfo;
        }

        /// <summary>
        /// Gets the secondary user authorization reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<ReasonCodeInfo> GetSecondaryUserAuthorizationReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteDataAccess.getReasonCodes(OverrideTypeId);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALYLITE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objReasonCodeInfo;
        }

        /// <summary>
        /// Gets the transaction type identifier.
        /// </summary>
        /// <param name="transactionTypeName">Name of the transaction type.</param>
        /// <returns>System.Int64.</returns>
        public long GetTransactionTypeId(string transactionTypeName)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.GetTransactionTypeId(transactionTypeName);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Method to adjust the status point
        /// </summary>
        /// <param name="objStatus">The object status.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool adjustStatusPointsTheoCalc(StatusPointInfo objStatus)
        {
            bool result = false;
            try
            {
                if (objStatus.PlayerID != 0)
                {
                    result = ATILoyaltyLiteDataAccess.InsertTierPointDetailsTheoCalc(objStatus);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Adjusts the cashback points theo calculate.
        /// </summary>
        /// <param name="objCashbackPoint">The object cashback point.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool adjustCashbackPointsTheoCalc(CashbackPointInfo objCashbackPoint)
        {
            bool res = false;

            try
            {
                res = ATILoyaltyLiteDataAccess.InsertCashbackPointsAdjustmentTheoCalc(objCashbackPoint);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return res;

        }

        /// <summary>
        /// Redeems the comp.
        /// </summary>
        /// <param name="CompDetailID">The comp detail identifier.</param>
        /// <param name="CompAmount">The comp amount.</param>
        /// <param name="CompGross">The comp gross.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="CompStatus">The comp status.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool RedeemComp1(int bucketViewId, long playerId, long userId, long transactionId, decimal CompAmount, long PropertyID, ref string errorMessage)
        {
            var redeem = new CompIssueReversal()
            {
                Amount = CompAmount,
                BucketViewId = bucketViewId,
                DefaultPropertyId = PropertyID,
                InterfaceId = InterfacesEnum.LoyaltyLite,
                OverrideTypeId = null,
                ParentTransactionId = transactionId,
                PlayerId = playerId,
                UserId = userId,
                TransactionInitiator = TransactionInitiatorsEnum.CompItem
            };

            try
            {
                var result = AtiBucketApiHandler.AccessApi(userId).RedeemComp(redeem);
                if (!result.Item1)
                {
                    errorMessage = result.Item2;
                }
                return result.Item1;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return false;
        }

        public bool RedeemComp(long CompDetailID, decimal CompAmount, decimal CompGross, string UpdatedBy, string CompStatus, long PropertyID)
        {
            try
            {
                return ATILoyaltyLiteDataAccess.RedeemComp(CompDetailID, CompAmount, CompGross, UpdatedBy, CompStatus, PropertyID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return false;
        }

        /// <summary>
        /// Void Comp
        /// </summary>
        /// <param name="CompDetailID">The comp detail identifier.</param>
        /// <param name="CompStatus">The comp status.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="CompType">Type of the comp.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The Property identifier.</param>
        /// <param name="Comments"></param>
        /// <param name="ReasonCodeID"></param>
        /// <returns></returns>
        public bool EBVoidComp(int bucketViewId, decimal compValue, long PlayerId, long PropertyId, long transactionId, long SessionUserId, string Comments, long? ReasonCodeID, ref string errorMessage)
        {

            try
            {
                var voidcomp = new CompIssueReversal()
                {
                    Amount = (Math.Abs(compValue) > 0) ? (int?)null : 0,
                    BucketViewId = bucketViewId,
                    DefaultPropertyId = PropertyId,
                    InterfaceId = InterfacesEnum.LoyaltyLite,
                    OverrideTypeId = (long)OverRideType.VoidBucketBalance,
                    ParentTransactionId = transactionId,
                    PlayerId = PlayerId,
                    UserId = SessionUserId,
                    ReasonId = ReasonCodeID,
                    Comments = Comments,
                    TransactionInitiator = TransactionInitiatorsEnum.CompItem
                };

                List<CompIssueReversal> voidRequest = new List<CompIssueReversal>();
                voidRequest.Add(voidcomp);
                var result = AtiBucketApiHandler.AccessApi(SessionUserId).VoidComp(PlayerId, voidRequest);
                if (!result.Item1)
                {
                    errorMessage = result.Item2;
                }
                return result.Item1;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SIDECAR;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return false;
        }

        public bool RecoverIdVerified(long playerId)
        {
            try
            {
                return _dataAccessLayer.RecoverIdVerified(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo error = new ErrorLogInfo()
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = GlobalConstants.OasisLoyaltyLiteApp
                };
                ATILoyaltyLiteDataAccess.LogError(error);
                return true;
            }
        }

        public bool UpdateIdVerificationStatus(bool idVerified, long playerId, long loggedInUser)
        {
            try
            {
                return _dataAccessLayer.UpdateIdVerificationStatus(idVerified, playerId, loggedInUser);
            }
            catch (Exception ex)
            {
                ErrorLogInfo error = new ErrorLogInfo()
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = GlobalConstants.OasisLoyaltyLiteApp
                };
                ATILoyaltyLiteDataAccess.LogError(error);
                return false;
            }
        }

        public bool VoidComp(long CompDetailID, string CompStatus, string UpdatedBy, string CompType, long PlayerId, long PropertyId, string Comments, long? ReasonCodeID)
        {
            try
            {
                return ATILoyaltyLiteDataAccess.VoidComp(CompDetailID, CompStatus, UpdatedBy, CompType, PlayerId, PropertyId, Comments, ReasonCodeID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SIDECAR;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return false;
        }

        /// <summary>
        /// Gets the void comp reason codes.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns>List&lt;ReasonCodeInfo&gt;.</returns>
        public List<ReasonCodeInfo> GetVoidCompReasonCodes(long OverrideTypeId)
        {
            List<ReasonCodeInfo> objReasonCodeInfo = new List<ReasonCodeInfo>();
            try
            {
                objReasonCodeInfo = ATILoyaltyLiteDataAccess.getReasonCodes(OverrideTypeId);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objReasonCodeInfo;
        }

        /// <summary>
        /// Gets the player pending earning.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <returns>List&lt;PendingEarning&gt;.</returns>
        [OperationBehavior]
        public List<PlayerEarnings> GetPlayerPendingEarning(long playerId, int bucketViewId, long? propertyId, int? transactionInitiatorId, DateTime? fromDate, DateTime? toDate, int sessionUserId)
        {
            List<PlayerEarnings> balances = null;
            try
            {
                PlayerEarningSearchOption filters = new PlayerEarningSearchOption()
                {
                    BucketViewID = bucketViewId,
                    PropertyID = propertyId,
                    TransactionInitiatorID = transactionInitiatorId,
                    FromGamingDate = fromDate,
                    ToGamingDate = toDate,
                    Top = 100000,
                    Skip = 0

                };
                balances = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerPendingEarnings(playerId, filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return balances;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.Earnings.PlayerEarnings> GetPlayerOverflowEarning(long playerId, int bucketViewId, long? propertyId, int? transactionInitiatorId, DateTime? fromDate, DateTime? toDate, int sessionUserId)
        {
            List<PlayerEarnings> balances = null;
            try
            {
                PlayerEarningSearchOption filters = new PlayerEarningSearchOption()
                {
                    BucketViewID = bucketViewId,
                    PropertyID = propertyId,
                    TransactionInitiatorID = transactionInitiatorId,
                    FromGamingDate = fromDate,
                    ToGamingDate = toDate,
                    Top = 100000,
                    Skip = 0
                };
                balances = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerOverflowEarnings(playerId, filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return balances;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions> GetPlayerOverflowEarningTransactions(long playerId, int bucketViewId, int sessionUserId, DateTime gamingDate, long? propertyId)
        {
            List<PlayerEarningTransactions> balances = null;
            try
            {
                PlayerEarningDetailSearchOption filters = new PlayerEarningDetailSearchOption()
                {
                    BucketViewID = bucketViewId,
                    GamingDate = gamingDate,
                    PropertyID = propertyId,
                    TransactionInitiatorID = null,
                    Top = 100000,
                    Skip = 0
                };
                balances = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerOverflowEarningTransactionDetails(playerId, filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return balances;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.Earnings.PlayerEarnings> GetPlayerEarnings(long playerId, int bucketViewId, long? propertyId, long? ruleId, int? transactionInitiatorId, DateTime? fromGamingDate, DateTime? toGamingDate, int sessionUserId)
        {
            List<PlayerEarnings> balances = null;
            try
            {
                PlayerEarningSearchOption filters = new PlayerEarningSearchOption()
                {
                    BucketViewID = bucketViewId,
                    PropertyID = propertyId,
                    TransactionInitiatorID = transactionInitiatorId,
                    FromGamingDate = fromGamingDate,
                    ToGamingDate = toGamingDate,
                    RuleID = ruleId,
                    Top = 100000,
                    Skip = 0

                };
                balances = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerEarnings(playerId, filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return balances;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions> GetPlayerEarningTransactions(long playerId, int bucketViewId, int sessionUserId, DateTime gamingDate, long? propertyId)
        {
            List<PlayerEarningTransactions> balances = null;
            try
            {
                PlayerEarningDetailSearchOption filters = new PlayerEarningDetailSearchOption()
                {
                    BucketViewID = bucketViewId,
                    GamingDate = gamingDate,
                    PropertyID = propertyId,
                    TransactionInitiatorID = null,
                    Top = 100000,
                    Skip = 0
                };
                balances = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerEarningTransactionDetails(playerId, filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return balances;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.Earnings.PlayerEarningTransactions> GetPlayerPendingEarningTransactions(long playerId, int bucketViewId, long? propertyId, int sessionUserId, DateTime gamingDate)
        {
            List<PlayerEarningTransactions> balances = null;
            try
            {
                PlayerEarningDetailSearchOption filters = new PlayerEarningDetailSearchOption()
                {
                    BucketViewID = bucketViewId,
                    GamingDate = gamingDate,
                    PropertyID = propertyId,
                    TransactionInitiatorID = null,
                    Top = 100000,
                    Skip = 0
                };
                balances = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerPendingEarningTransactionDetails(playerId, filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return balances;
        }

        /// <summary>
        /// Updates the pending earning status.
        /// </summary>
        /// <param name="playerlID">The playerl identifier.</param>
        /// <param name="earningTypeID">The earning type identifier.</param>
        /// <param name="earningID">The earning identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="updatedby">The updatedby.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool UpdatePendingEarningStatus(long pendingEarningId, string status, int userId, long propertyId, long interfaceID)
        {
            try
            {
                return ATILoyaltyLiteDataAccess.UpdatePendingEarningStatus(pendingEarningId, status, userId, propertyId, interfaceID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return false;
        }

        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns>DateTime.</returns>
        [OperationBehavior]
        public DateTime usp_UC_X_Property_CurrentDatetime(long propertyID)
        {

            try
            {
                return ATILoyaltyLiteDataAccess.usp_UC_X_Property_CurrentDatetime(propertyID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
                return DateTime.Now;
            }
        }
        /// <summary>
        /// Gets the player contact information.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns>ContactInformatio.</returns>
        public ContactInformatio GetPlayerContactInfo(string universalPlayerId, long PlayerId)
        {
            ContactInformatio contactInfo = null;
            try
            {
                contactInfo = ATILoyaltyLiteDataAccess.GetPlayerContactInfo(universalPlayerId, PlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return contactInfo;
        }
        /// <summary>
        /// Gets the incomplete profile flags.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>List&lt;IncompleteProfileFlags&gt;.</returns>
        public List<IncompleteProfileFlags> GetIncompleteProfileFlags(long PlayerID)
        {
            List<IncompleteProfileFlags> objIncompleteProfileFlags = null;
            try
            {
                objIncompleteProfileFlags = ATILoyaltyLiteDataAccess.GetIncompleteProfileFlags(PlayerID);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objIncompleteProfileFlags;
        }

        /// <summary>
        /// Checks the do not contact flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool CheckDoNotContactFlag(long PlayerID)
        {
            bool check = false;
            try
            {
                check = ATILoyaltyLiteDataAccess.CheckDoNotContactFlag(PlayerID);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return check;
        }

        /// <summary>
        /// Checks the deceased flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool CheckDeceasedFlag(long PlayerID)
        {
            bool check = false;
            try
            {
                check = ATILoyaltyLiteDataAccess.CheckDeceasedFlag(PlayerID);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return check;
        }

        /// <summary>
        /// Determines whether [is temporary player] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns><c>true</c> if [is temporary player] [the specified player identifier]; otherwise, <c>false</c>.</returns>
        public bool IsTempPlayer(long PlayerID)
        {
            bool check = false;
            try
            {
                check = ATILoyaltyLiteDataAccess.IsTempPlayer(PlayerID);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return check;
        }

        /// <summary>
        /// Buckets the conversion get by bucket property.
        /// </summary>
        /// <param name="BucketTypeID">The bucket type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns>DataSet.</returns>
        public DataSet BucketConversion_GetByBucketProperty(long bucketViewId, long PropertyID)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.BucketConversion_GetByBucketProperty(bucketViewId, PropertyID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }
        /// <summary>
        /// Earnings the overflow reassign.
        /// </summary>
        /// <param name="EarningOverflowID">The earning overflow identifier.</param>
        /// <param name="BucketConversionID">The bucket conversion identifier.</param>
        /// <param name="UserName">Name of the user.</param>
        /// <returns>System.Int64.</returns>
        public long EarningOverflow_Reassign(long EarningOverflowID, long BucketConversionID, string UserName)
        {
            long returnValue = 0;
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.EarningOverflow_Reassign(EarningOverflowID, BucketConversionID, UserName);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }
        [OperationBehavior]
        public string EarningOverflow_ReinstateOrReassign(long playerId, Ati.Buckets.Models.Messages.Request.EarningRequestMessage earningRequestMessage, long? sessionUserId)
        {
            string errorMessage = string.Empty;
            try
            {
                errorMessage = AtiBucketApiHandler.AccessApi(sessionUserId).PostPlayerEarnings(playerId, earningRequestMessage);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return errorMessage;
        }

        [OperationBehavior]

        public string PendingEarning_Activate(long playerId, List<Ati.Buckets.Models.Messages.Request.PendingEarningActivateRequestMessage> earningRequestMessage, long? sessionUserId)
        {
            string errorMessage = string.Empty;
            try
            {
                errorMessage = AtiBucketApiHandler.AccessApi(sessionUserId).PostPlayerPendingActivatedEarnings(playerId, earningRequestMessage);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return errorMessage;
        }

        /// <summary>
        /// Gets the overflow earning detail get by identifier.
        /// </summary>
        /// <param name="detailId">The detail identifier.</param>
        /// <returns>List&lt;OveflowEarningsDet&gt;.</returns>
        public List<OveflowEarningsDet> GetOverflowEarningDetailGetById(long detailId)
        {
            List<OveflowEarningsDet> returnValue = new List<OveflowEarningsDet>();
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.GetOverflowEarningDetailGetById(detailId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        [OperationBehavior]
        public void UpdateEarningStatus(long earningOverflowId, bool active, long? bucketConversionId, int userId, long propertyId)
        {
            try
            {
                ATILoyaltyLiteDataAccess.UpdateEarningStatus(earningOverflowId, active, bucketConversionId, userId, (short)getInterfaceId(InterfacesEnum.LoyaltyLite.Description()), propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }

        /// <summary>
        /// Gets the ha lo connection string.
        /// </summary>
        /// <returns>System.String.</returns>
        public string GetLoyaltyConnectionString()
        {
            return ATILoyaltyLiteDataAccess.GetLoyaltyConnectionString();
        }
        /// <summary>
        /// Gets the player tier information.
        /// </summary>
        /// <param name="strUniversalPlayerId">The string universal player identifier.</param>
        /// <returns>List&lt;PlayerInfo&gt;.</returns>
        [OperationBehavior]
        public List<PlayerInfo> GetPlayerTierInfo(string strUniversalPlayerId)
        {
            List<PlayerInfo> retvalue = new List<PlayerInfo>();
            try
            {
                retvalue = ATILoyaltyLiteDataAccess.GetPlayerTierInfo(strUniversalPlayerId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return retvalue;
        }
        [OperationBehavior]
        public TierImageInfo LoadTierImageData(long TierID)
        {
            TierImageInfo retvalue = new TierImageInfo();
            try
            {
                retvalue = ATILoyaltyLiteDataAccess.GetTierImageInfoByTierID(TierID);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return retvalue;
        }
        /// <summary>
        /// Checks the player daily print limit.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <returns>System.Int32.</returns>
        public int CheckPlayerDailyPrintLimit(long PlayerId, long PropertyId, bool IsReIssue = false)
        {
            int result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.CheckPlayerDailyPrintLimit(PlayerId, PropertyId, IsReIssue);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SIDECAR
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the system messages.
        /// </summary>
        /// <param name="MessageConfigID">The message configuration identifier.</param>
        /// <returns>System.String.</returns>
        public string GetSystemMessages(long MessageConfigID)
        {
            string result = string.Empty;
            try
            {
                result = ATILoyaltyLiteDataAccess.GetSystemMessages(MessageConfigID);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }
        /// <summary>
        /// Gets the player address.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>List&lt;PlayerAddress&gt;.</returns>
        [OperationBehavior]
        public List<PlayerAddress> getPlayerAddress(string str_UniversalPlayerID)
        {
            List<PlayerAddress> lstObjPlayerAddressInfo = new List<PlayerAddress>();
            try
            {
                lstObjPlayerAddressInfo = ATILoyaltyLiteDataAccess.getPlayerAddress(str_UniversalPlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstObjPlayerAddressInfo;
        }
        /// <summary>
        /// Gets all email.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>List&lt;PlayerEmail&gt;.</returns>
        [OperationBehavior]
        public List<PlayerEmail> GetAllEmail(string str_UniversalPlayerID)
        {
            List<PlayerEmail> lstObjPlayerEmailInfo = new List<PlayerEmail>();
            try
            {
                lstObjPlayerEmailInfo = ATILoyaltyLiteDataAccess.GetAllEmail(str_UniversalPlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstObjPlayerEmailInfo;
        }

        /// <summary>
        /// Gets the player phone.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns>List&lt;PlayerPhone&gt;.</returns>
        [OperationBehavior]
        public List<PlayerPhone> getPlayerPhone(string str_UniversalPlayerID)
        {
            List<PlayerPhone> lstObjPlayerPhoneInfo = new List<PlayerPhone>();
            try
            {
                lstObjPlayerPhoneInfo = ATILoyaltyLiteDataAccess.getPlayerPhone(str_UniversalPlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstObjPlayerPhoneInfo;
        }

        /// <summary>
        /// Gets the player social.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>List&lt;ContactSocial&gt;.</returns>
        [OperationBehavior]
        public List<ContactSocial> getPlayerSocial(long PlayerID)
        {
            List<ContactSocial> lstPlayerSocialInfo = new List<ContactSocial>();
            try
            {
                lstPlayerSocialInfo = ATILoyaltyLiteDataAccess.getPlayerSocial(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstPlayerSocialInfo;
        }

        /// <summary>
        /// Gets the player SMS.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>List&lt;ContactSMS&gt;.</returns>
        [OperationBehavior]
        public List<ContactSMS> getPlayerSMS(long PlayerID)
        {
            List<ContactSMS> lstPlayerSMSInfo = new List<ContactSMS>();
            try
            {
                lstPlayerSMSInfo = ATILoyaltyLiteDataAccess.getPlayerSMS(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstPlayerSMSInfo;
        }

        /// <summary>
        /// Gets the address type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="AddressTypeID">The address type identifier.</param>
        /// <returns>List&lt;ATI.Loyalty.Lite.Entity.AddressType&gt;.</returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.AddressType> GetAddressTypeList(long? propertyId, long? AddressTypeID)
        {
            List<ATI.Loyalty.Lite.Entity.AddressType> dsAddressType = new List<ATI.Loyalty.Lite.Entity.AddressType>();
            try
            {
                dsAddressType = ATILoyaltyLiteDataAccess.GetAddressTypeList(propertyId, AddressTypeID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsAddressType;
        }
        /// <summary>
        /// Gets the country code list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="CountryCodeId">The country code identifier.</param>
        /// <returns>List&lt;CountryCode&gt;.</returns>
        [OperationBehavior]
        public List<CountryCode> GetCountryCodeList(long? propertyId, long? CountryCodeId, string countryCode = "")
        {
            List<CountryCode> dsCountryCode = new List<CountryCode>();
            try
            {
                dsCountryCode = ATILoyaltyLiteDataAccess.GetCountryCodeList(propertyId, CountryCodeId, countryCode);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsCountryCode;
        }

        /// <summary>
        /// Gets the email type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="EmailTypeID">The email type identifier.</param>
        /// <returns>List&lt;ATI.Loyalty.Lite.Entity.EmailType&gt;.</returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.EmailType> GetEmailTypeList(long? propertyId, long? EmailTypeID)
        {
            List<ATI.Loyalty.Lite.Entity.EmailType> dsEmailType = new List<ATI.Loyalty.Lite.Entity.EmailType>();
            try
            {
                dsEmailType = ATILoyaltyLiteDataAccess.GetEmailTypeList(propertyId, EmailTypeID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsEmailType;
        }
        /// <summary>
        /// Gets the phone type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="phoneTypeID">The phone type identifier.</param>
        /// <returns>List&lt;ATI.Loyalty.Lite.Entity.PhoneType&gt;.</returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.PhoneType> GetPhoneTypeList(long? propertyId, long? phoneTypeID)
        {
            List<ATI.Loyalty.Lite.Entity.PhoneType> dsPhoneType = new List<ATI.Loyalty.Lite.Entity.PhoneType>();
            try
            {
                dsPhoneType = ATILoyaltyLiteDataAccess.GetPhoneTypeList(propertyId, phoneTypeID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsPhoneType;
        }

        /// <summary>
        /// Gets the social type list.
        /// </summary>
        /// <returns>List&lt;ATI.Loyalty.Lite.Entity.SocialType&gt;.</returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.SocialType> GetSocialTypeList()
        {
            List<ATI.Loyalty.Lite.Entity.SocialType> dsSocialType = new List<ATI.Loyalty.Lite.Entity.SocialType>();
            try
            {
                dsSocialType = ATILoyaltyLiteDataAccess.GetSocialTypeList();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsSocialType;
        }
        /// <summary>
        /// Gets the SMS type list.
        /// </summary>
        /// <returns>List&lt;ATI.Loyalty.Lite.Entity.SmsType&gt;.</returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.SmsType> GetSMSTypeList()
        {
            List<ATI.Loyalty.Lite.Entity.SmsType> dsSMSType = new List<ATI.Loyalty.Lite.Entity.SmsType>();
            try
            {
                dsSMSType = ATILoyaltyLiteDataAccess.GetSMSTypeList();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsSMSType;
        }
        /// <summary>
        /// Updates the contact information address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdateContactInformationAddress(PlayerAddress address, bool enableContactVerification)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.UpdateContactInformationAddress(address, enableContactVerification);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Inserts the contact information address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertContactInformationAddress(PlayerAddress address, bool enableContactVerification)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.InsertContactInformationAddress(address, enableContactVerification);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Updates the contact information email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdateContactInformationEmail(PlayerEmail email, bool enableContactVerification)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.UpdateContactInformationEmail(email, enableContactVerification);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Inserts the contact information email.
        /// </summary>
        /// <param name="Email">The email.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertContactInformationEmail(PlayerEmail Email, bool enableContactVerification)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.InsertContactInformationEmail(Email, enableContactVerification);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }
        /// <summary>
        /// Updates the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdatePlayerPhone(PlayerPhone phone)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.UpdatePlayerPhone(phone);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Inserts the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertPlayerPhone(PlayerPhone phone)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.InsertPlayerPhone(phone);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }
        /// <summary>
        /// Updates the contact information social.
        /// </summary>
        /// <param name="ContactSocial">The contact social.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public long UpdateContactInfoSocial(ContactSocial ContactSocial)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.UpdateContactInfoSocial(ContactSocial);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Inserts the contact information social.
        /// </summary>
        /// <param name="ContactSocial">The contact social.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public long InsertContactInfoSocial(ContactSocial ContactSocial)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.InsertContactInfoSocial(ContactSocial);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }
        /// <summary>
        /// Updates the contact information SMS.
        /// </summary>
        /// <param name="ContactSMS">The contact SMS.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public long UpdateContactInfoSMS(ContactSMS ContactSMS)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.UpdateContactInfoSMS(ContactSMS);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }
        /// <summary>
        /// Inserts the contact information SMS.
        /// </summary>
        /// <param name="ContactSMS">The contact SMS.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public long InsertContactInfoSMS(ContactSMS ContactSMS)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.InsertContactInfoSMS(ContactSMS);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the player status flags list.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <returns>List&lt;FlagType&gt;.</returns>
        [OperationBehavior]
        public List<FlagType> GetPlayerStatusFlagsList(long playerid)
        {
            List<FlagType> dsFlagList = new List<FlagType>();
            try
            {
                dsFlagList = ATILoyaltyLiteDataAccess.GetPlayerStatusFlagsList(playerid);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsFlagList;
        }
        [OperationBehavior]
        public List<ATI.Loyalty.Models.BO.Flag.PlayerFlag> GetPlayerFlags(long playerid)

        {
            ATI.Loyalty.Common.Data2.DAL.Abstractions.IPlayerDAL playerDAL = new ATI.Loyalty.Common.Data2.DAL.Repositories.PlayerDAL(UnityContainer.Resolve<IRepositoryHelper>());
            return playerDAL.GetPlayerFlags(playerid)?.ToList();
        }


        /// <summary>
        /// Updates the player status flags.
        /// </summary>
        /// <param name="playerStatusFlag">The player status flag.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdatePlayerStatusFlags(PlayerStatusFlags playerStatusFlag)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.UpdatePlayerStatusFlags(playerStatusFlag);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Get the player flag details.
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="flagTypeId"></param>
        /// <param name="fetchHistory"></param>
        /// <returns></returns>
        [OperationBehavior]
        public DataSet GetPlayerFlagsDetail(long playerid, int flagTypeId, bool fetchHistory)
        {
            DataSet result = null;
            try
            {
                result = _dataAccessLayer.GetPlayerFlagsDetail(playerid, flagTypeId, fetchHistory);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Prs the get entry activation fail message.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="promoId">The promo identifier.</param>
        /// <param name="ticketCount">The ticket count.</param>
        /// <returns>System.String.</returns>
        public string pr_GetEntryActivationFailMessage(string universalPlayerId, long promoId, int ticketCount)
        {
            string result = string.Empty;
            try
            {
                result = ATILoyaltyLiteDataAccess.pr_GetEntryActivationFailMessage(universalPlayerId, promoId, ticketCount);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns>List&lt;PreferenceProperty&gt;.</returns>
        [OperationBehavior]
        public List<PreferenceProperty> ADGroupUserPropertyAccess(string groupList)
        {
            List<PreferenceProperty> result = new List<PreferenceProperty>();

            try
            {
                result = ATILoyaltyLiteDataAccess.ADGroupUserPropertyAccess(groupList);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets all active property.
        /// </summary>
        /// <returns>List&lt;PreferenceProperty&gt;.</returns>
        [OperationBehavior]
        public List<PreferenceProperty> GetAllActiveProperty()
        {
            List<PreferenceProperty> result = new List<PreferenceProperty>();

            try
            {
                result = ATILoyaltyLiteDataAccess.GetAllActiveProperty();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }
        /// <summary>
        /// Gets the category by property identifier.
        /// </summary>
        /// <param name="PropertyId">The property identifier.</param>
        /// <returns>List&lt;PreferenceCategory&gt;.</returns>
        [OperationBehavior]
        public List<PreferenceCategory> GetCategoryByPropertyID(long? PropertyId)
        {
            List<PreferenceCategory> result = new List<PreferenceCategory>();
            try
            {
                result = ATILoyaltyLiteDataAccess.GetCategoryByPropertyID(PropertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the preference entry by key.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetPreferenceEntryByKey(long ID)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.GetPreferenceEntryByKey(ID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the by key.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetByKey(long ID)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.GetByKey(ID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PreferenceCategoryID">The preference category identifier.</param>
        /// <param name="GroupList">The group list.</param>
        /// <param name="User">The user.</param>
        /// <param name="ADGroup">if set to <c>true</c> [ad group].</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetActive(long PlayerID, long? PropertyID, long? PreferenceCategoryID, string GroupList, string User, bool ADGroup = false)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.GetActive(PlayerID, PropertyID, PreferenceCategoryID, GroupList, User, ADGroup);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the preference entry by preference.
        /// </summary>
        /// <param name="PreferenceID">The preference identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetPreferenceEntryByPreference(long PreferenceID)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = ATILoyaltyLiteDataAccess.GetPreferenceEntryByPreference(PreferenceID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Updates the preference entry.
        /// </summary>
        /// <param name="Preferencesentry">The preferencesentry.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdatePreferenceEntry(CurrentPreferenceDetails Preferencesentry)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.UpdatePreferenceEntry(Preferencesentry);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Updates the preference.
        /// </summary>
        /// <param name="Preference">The preference.</param>
        /// <param name="PreferenceCategoryID">The preference category identifier.</param>
        /// <param name="isOriginal">if set to <c>true</c> [is original].</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long Update_Preference(CurrentPreferenceDetails Preference, long? PreferenceCategoryID, bool isOriginal)
        {
            long result = 0;
            try
            {
                result = _dataAccessLayer.Update_Preference(Preference, PreferenceCategoryID, isOriginal);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Inserts the preference entry.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertPreferenceEntry(CurrentPreferenceDetails entity)
        {
            long result = 0;
            try
            {
                result = _dataAccessLayer.InsertPreferenceEntry(entity);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Creates the preference.
        /// </summary>
        /// <param name="preferenceEntity">The preference entity.</param>
        /// <param name="User">The user.</param>
        /// <param name="Preference">The preference.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long Create_Preference(PreferenceEntity preferenceEntity, string User, string Preference)
        {
            long result = 0;
            try
            {
                result = _dataAccessLayer.Create_Preference(preferenceEntity, User, Preference);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        #region ENROLL Player

        /// <summary>
        /// Reads the spider configuration.
        /// </summary>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool ReadSpiderConfig()
        {
            bool isSpyderServiceEnabled = false;
            try
            {
                isSpyderServiceEnabled = ATILoyaltyLiteDataAccess.ReadSpiderConfig();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return isSpyderServiceEnabled;
        }

        #region DropDown / Comman
        /// <summary>
        /// Gets the identification type list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetIdentificationTypeList(long? propertyId)
        {
            DataSet dsIdentificationType = new DataSet();
            try
            {
                dsIdentificationType = ATILoyaltyLiteDataAccess.GetIdentificationTypeList(propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsIdentificationType;
        }
        /// <summary>
        /// Gets the prefix list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetPrefixList(long? propertyId)
        {
            DataSet dsIdentificationType = new DataSet();
            try
            {
                dsIdentificationType = ATILoyaltyLiteDataAccess.GetPrefixList(propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsIdentificationType;
        }
        /// <summary>
        /// Gets the suffix list.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetSuffixList(long? propertyId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetSuffixList(propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the enrollment type list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetEnrollmentTypeList(bool active, long? PropertyID, long? enrollmentTypeId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetEnrollmentTypeList(active, PropertyID, enrollmentTypeId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the default enrollment type list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetEnrollmentDefaultList()
        {
            DataSet ds = new DataSet();
            try
            {
                ds = _dataAccessLayer.GetEnrollmentDefaultList();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                _dataAccessLayer.LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the type of the gender.
        /// </summary>
        /// <returns>List&lt;TypeInfo&gt;.</returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetGenderType()
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> genders = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                genders = ATILoyaltyLiteDataAccess.GetGenderType();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return genders;
        }
        /// <summary>
        /// Gets the next univeral player identifier.
        /// </summary>
        /// <returns>System.String.</returns>
        [OperationBehavior]
        public string GetNextUniveralPlayerId()
        {
            string ds = "";
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetNextUniveralPlayerId();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return ds;
        }
        /// <summary>
        /// Gets the state code list.
        /// </summary>
        /// <param name="countryCodeId">The country code identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetStateCodeList(long? countryCodeId = null, string stateCode = "")
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetStateCodeList(countryCodeId, stateCode);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the nationality list.
        /// </summary>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetNationalityList()
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetNationalityList();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }

        #endregion

        #region Player Identity
        /// <summary>
        /// Updates the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdatePlayer(PlayerEnrollmentInfo playerInfo)
        {
            long playerId = 0;
            try
            {
                playerId = ATILoyaltyLiteDataAccess.UpdatePlayer(playerInfo);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return playerId;
        }

        /// <summary>
        /// Inserts the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>EnrollmentSpyder.</returns>
        [OperationBehavior]
        public EnrollmentSpyder InsertPlayer(PlayerEnrollmentInfo playerInfo, out string universalPlayerId)
        {
            universalPlayerId = string.Empty;
            EnrollmentSpyder objEnrollmentSpyder = new EnrollmentSpyder();
            try
            {
                //  playerId = HALoSideCarDataAccess.InsertPlayer(playerInfo, out universalPlayerId);
                objEnrollmentSpyder = ATILoyaltyLiteDataAccess.InsertPlayer(playerInfo, out universalPlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objEnrollmentSpyder;
        }

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>PlayerEnrollmentInfo.</returns>
        [OperationBehavior]
        public PlayerEnrollmentInfo GetPlayerInfo(long playerId)
        {
            var lstObjPlayerInfo = new PlayerEnrollmentInfo();
            try
            {
                lstObjPlayerInfo = _dataAccessLayer.GetPlayerInfo(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstObjPlayerInfo;
        }

        #endregion

        # region Address
        /// <summary>
        /// Deletes the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long DeleteAddress(PlayerAddress address)
        {
            long addressId = 0;
            try
            {
                addressId = ATILoyaltyLiteDataAccess.DeleteAddress(address);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return addressId;
        }
        /// <summary>
        /// Updates the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdateAddress(PlayerAddress address, bool enableContactVerification)
        {
            long addressId = 0;
            try
            {
                addressId = ATILoyaltyLiteDataAccess.UpdateAddress(address, enableContactVerification);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return addressId;
        }
        /// <summary>
        /// Inserts the address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertAddress(PlayerAddress address, bool enableContactVerification)
        {
            long addressId = 0;
            try
            {
                addressId = ATILoyaltyLiteDataAccess.InsertAddress(address, enableContactVerification);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return addressId;
        }
        /// <summary>
        /// Gets the address.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerAddressId">The player address identifier.</param>
        /// <returns>List&lt;PlayerAddress&gt;.</returns>
        [OperationBehavior]
        public List<PlayerAddress> GetAddress(long playerId, long? playerAddressId)
        {
            var lstObjPlayerInfo = new List<PlayerAddress>();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteDataAccess.GetAddress(playerId, playerAddressId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return lstObjPlayerInfo;
        }

        #endregion

        #region Identification
        /// <summary>
        /// Deletes the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long DeleteIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            try
            {
                identificationId = ATILoyaltyLiteDataAccess.DeleteIdentification(identity);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return identificationId;
        }
        /// <summary>
        /// Inserts the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            try
            {
                identificationId = ATILoyaltyLiteDataAccess.InsertIdentification(identity);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return identificationId;
        }
        /// <summary>
        /// Updates the identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdateIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            try
            {
                identificationId = ATILoyaltyLiteDataAccess.UpdateIdentification(identity);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return identificationId;
        }
        /// <summary>
        /// Gets the identification.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerIdentificationId">The player identification identifier.</param>
        /// <returns>List&lt;PlayerIdentification&gt;.</returns>
        [OperationBehavior]
        public List<PlayerIdentification> GetIdentification(long playerId, long? playerIdentificationId)
        {
            var lstObjPlayerInfo = new List<PlayerIdentification>();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteDataAccess.GetIdentification(playerId, playerIdentificationId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return lstObjPlayerInfo;
        }

        #endregion

        #region Email
        /// <summary>
        /// Deletes the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long DeleteEmail(PlayerEmail email)
        {
            long emailId = 0;
            try
            {
                emailId = ATILoyaltyLiteDataAccess.DeleteEmail(email);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return emailId;
        }
        /// <summary>
        /// Updates the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdateEmail(PlayerEmail email, bool enableContactVerification)
        {
            long emailId = 0;
            try
            {
                emailId = ATILoyaltyLiteDataAccess.UpdateEmail(email, enableContactVerification);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return emailId;
        }
        /// <summary>
        /// Inserts the email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertEmail(PlayerEmail email, bool enableContactVerification)
        {
            long emailId = 0;
            try
            {
                emailId = ATILoyaltyLiteDataAccess.InsertEmail(email, enableContactVerification);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return emailId;
        }
        /// <summary>
        /// Gets the email.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerEmailId">The player email identifier.</param>
        /// <returns>List&lt;PlayerEmail&gt;.</returns>
        [OperationBehavior]
        public List<PlayerEmail> GetEmail(long playerId, long? playerEmailId)
        {
            var lstObjPlayerInfo = new List<PlayerEmail>();

            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteDataAccess.GetEmail(playerId, playerEmailId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return lstObjPlayerInfo;
        }

        #endregion

        #region Telephone
        /// <summary>
        /// Deletes the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long DeletePhone(PlayerPhone phone)
        {
            long phoneId = 0;
            try
            {
                phoneId = ATILoyaltyLiteDataAccess.DeletePhone(phone);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return phoneId;
        }
        /// <summary>
        /// Updates the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long UpdatePhone(PlayerPhone phone)
        {
            long phoneId = 0;
            try
            {
                phoneId = ATILoyaltyLiteDataAccess.UpdatePhone(phone);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return phoneId;
        }
        /// <summary>
        /// Inserts the phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            try
            {
                phoneId = ATILoyaltyLiteDataAccess.InsertPhone(phone);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return phoneId;
        }
        /// <summary>
        /// Gets the phone.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerPhoneId">The player phone identifier.</param>
        /// <returns>List&lt;PlayerPhone&gt;.</returns>
        [OperationBehavior]
        public List<PlayerPhone> GetPhone(long playerId, long? playerPhoneId)
        {
            var lstObjPlayerInfo = new List<PlayerPhone>();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteDataAccess.GetPhone(playerId, playerPhoneId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return lstObjPlayerInfo;
        }

        #endregion

        #region SMS
        /// <summary>
        /// Deletes the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public long DeleteSms(ContactSMS contactSms)
        {
            long saved = 0;
            try
            {
                saved = ATILoyaltyLiteDataAccess.DeleteSms(contactSms);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return saved;
        }
        /// <summary>
        /// Updates the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public int UpdateSms(ContactSMS contactSms)
        {
            int saved = 0;
            try
            {
                saved = ATILoyaltyLiteDataAccess.UpdateSms(contactSms);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return saved;
        }
        /// <summary>
        /// Inserts the SMS.
        /// </summary>
        /// <param name="contactSms">The contact SMS.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public int InsertSms(ContactSMS contactSms)
        {
            int saved = 0;

            try
            {
                saved = ATILoyaltyLiteDataAccess.InsertSms(contactSms);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return saved;
        }
        /// <summary>
        /// Gets the SMS.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerSmsid">The player smsid.</param>
        /// <returns>List&lt;ContactSMS&gt;.</returns>
        [OperationBehavior]
        public List<ContactSMS> GetSms(long playerId, long? playerSmsid)
        {
            var lstObjPlayerInfo = new List<ContactSMS>();

            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteDataAccess.GetSms(playerId, playerSmsid);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return lstObjPlayerInfo;
        }
        #endregion

        #region Social Information
        /// <summary>
        /// Deletes the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public long DeleteSocial(ContactSocial contactSocial)
        {
            long saved = 0;
            try
            {
                saved = ATILoyaltyLiteDataAccess.DeleteSocial(contactSocial);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return saved;
        }
        /// <summary>
        /// Updates the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public int UpdateSocial(ContactSocial contactSocial)
        {
            int saved = 0;
            try
            {
                saved = ATILoyaltyLiteDataAccess.UpdateSocial(contactSocial);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return saved;
        }
        /// <summary>
        /// Inserts the social.
        /// </summary>
        /// <param name="contactSocial">The contact social.</param>
        /// <returns>System.Int32.</returns>
        [OperationBehavior]
        public int InsertSocial(ContactSocial contactSocial)
        {
            int saved = 0;

            try
            {
                saved = ATILoyaltyLiteDataAccess.InsertSocial(contactSocial);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return saved;
        }
        /// <summary>
        /// Gets the social.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerSocialId">The player social identifier.</param>
        /// <returns>List&lt;ContactSocial&gt;.</returns>
        [OperationBehavior]
        public List<ContactSocial> GetSocial(long playerId, long? playerSocialId)
        {
            var lstObjPlayerInfo = new List<ContactSocial>();
            try
            {
                lstObjPlayerInfo = ATILoyaltyLiteDataAccess.GetSocial(playerId, playerSocialId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return lstObjPlayerInfo;
        }
        #endregion

        #region Player PIN
        /// <summary>
        /// Inses the upd pin.
        /// </summary>
        /// <param name="pinInfo">The pin information.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsUpdPin(EnrollPlayerPin pinInfo)
        {
            long playerId = 0;
            try
            {
                playerId = ATILoyaltyLiteDataAccess.InsUpdPin(pinInfo);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return playerId;
        }

        /// <summary>
        /// Gets the encryption key.
        /// </summary>
        /// <returns>System.String.</returns>
        [OperationBehavior]
        public string getEncryptionKey()
        {
            string encryptionKey = string.Empty;
            try
            {
                encryptionKey = ATILoyaltyLiteDataAccess.getEncryptionKey();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return encryptionKey;
        }
        /// <summary>
        /// Adds the pin.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="EncryptionKey">The encryption key.</param>
        /// <param name="DefaultProprtyId">The default proprty identifier.</param>
        /// <param name="Pin">The pin.</param>
        /// <param name="UserHostAddress">The user host address.</param>
        /// <param name="LoginName">Name of the login.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool AddPin(long PlayerId, string EncryptionKey, long DefaultProprtyId, string Pin, string UserHostAddress, string LoginName)
        {
            bool result = false;
            try
            {
                result = ATILoyaltyLiteDataAccess.AddPin(PlayerId, EncryptionKey, DefaultProprtyId, Pin, UserHostAddress, LoginName);

            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        #endregion

        #region Duplicate Account
        /// <summary>
        /// Gets the duplicate account.
        /// </summary>
        /// <param name="firstName">The first name.</param>
        /// <param name="lastName">The last name.</param>
        /// <param name="birthDate">The birth date.</param>
        /// <param name="gender">The gender.</param>
        /// <param name="city">The city.</param>
        /// <param name="state">The state.</param>
        /// <param name="address">The address.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetDuplicateAccount(string firstName, string lastName, DateTime? birthDate, string gender, string city, string state, string address, string identificationType, string identificationId)
        {
            var ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetDuplicateAccount(firstName, lastName, birthDate, gender, city, state, address, identificationType, identificationId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }
        /// <summary>
        /// Gets the duplicate account detail.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetDuplicateAccountDetail(long playerId)
        {
            var ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetDuplicateAccountDetail(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }
        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetPropertyPlay(long playerId)
        {
            var ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetPropertyPlay(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }
        #endregion

        #region Status
        /// <summary>
        /// Gets the contact type status.
        /// </summary>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetContactTypeStatus()
        {
            var ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetContactTypeStatus();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }
        #endregion

        #region Get Required Field
        /// <summary>
        /// Gets the enrollment required field.
        /// </summary>
        /// <param name="EnrollmentTypeID">The enrollment type identifier.</param>
        /// <returns>EnrollmentTypeCriteria.</returns>
        [OperationBehavior]
        public EnrollmentTypeCriteria GetEnrollmentRequiredField(long? EnrollmentTypeID)
        {
            EnrollmentTypeCriteria enrollmentTypeCriteria = new EnrollmentTypeCriteria();
            try
            {
                enrollmentTypeCriteria = ATILoyaltyLiteDataAccess.GetEnrollmentRequiredField(EnrollmentTypeID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return enrollmentTypeCriteria;
        }
        /// <summary>
        /// Gets the other criteria.
        /// </summary>
        /// <returns>OtherCriteria.</returns>
        [OperationBehavior]
        public OtherCriteria GetOtherCriteria()
        {
            OtherCriteria otherCriteria = new OtherCriteria();

            try
            {
                otherCriteria = ATILoyaltyLiteDataAccess.GetOtherCriteria();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return otherCriteria;
        }
        /// <summary>
        /// Gets the enrollment exception.
        /// </summary>
        /// <returns>List&lt;EnrollmentException&gt;.</returns>
        [OperationBehavior]
        public List<EnrollmentException> GetEnrollmentException()
        {
            List<EnrollmentException> enrollmentExceptionlst = new List<EnrollmentException>();
            try
            {
                enrollmentExceptionlst = ATILoyaltyLiteDataAccess.GetEnrollmentException();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return enrollmentExceptionlst;
        }
        /// <summary>
        /// Gets the identification fields.
        /// </summary>
        /// <param name="IdentificationMasterID">The identification master identifier.</param>
        /// <returns>List&lt;IdentificationTypeField&gt;.</returns>
        [OperationBehavior]
        public List<IdentificationTypeField> GetIdentificationFields(long IdentificationMasterID)
        {
            List<IdentificationTypeField> lstIdentificationTypeField = new List<IdentificationTypeField>();

            try
            {
                lstIdentificationTypeField = ATILoyaltyLiteDataAccess.GetIdentificationFields(IdentificationMasterID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                LogError(objErr);
            }
            return lstIdentificationTypeField;
        }
        #endregion Get Required Field

        #region GetIdentificationDetails and flags
        /// <summary>
        /// Gets the indentification validation check.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetIndentificationValidationCheck(long playerId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = _dataAccessLayer.GetIndentificationValidationCheck(playerId);

            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }
        /// <summary>
        /// Checks the temporary account.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool CheckTempAccount(long PlayerID)
        {
            bool result = false;
            try
            {
                result = _dataAccessLayer.CheckTempAccount(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }
        /// <summary>
        /// Checks the temporary address flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        [OperationBehavior]
        public bool CheckTempAddressFlag(long PlayerID)
        {
            bool result = false;
            try
            {
                result = _dataAccessLayer.CheckTempAddressFlag(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        #endregion

        #endregion

        /// <summary>
        /// Gets the scan data by key.
        /// </summary>
        /// <param name="ScanDataKey">The scan data key.</param>
        /// <param name="propertyId">The scan data key.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetScanDataByKey(string ScanDataKey, long propertyId)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = _dataAccessLayer.GetScanDataByKey(ScanDataKey, propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Determines whether [is time frame overlap] [the specified player identifier].
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerAddrId">The player addr identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns><c>true</c> if [is time frame overlap] [the specified player identifier]; otherwise, <c>false</c>.</returns>
        [OperationBehavior]
        public bool IsTimeFrameOverlap(long playerId, long playerAddrId, DateTime startDate, DateTime endDate)
        {
            bool _return = true;
            try
            {
                _return = _dataAccessLayer.IsTimeFrameOverlap(playerId, playerAddrId, startDate, endDate);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return _return;
        }
        #region SideCarAutoUpdater
        /// <summary>
        /// Gets the current version.
        /// </summary>
        /// <returns>GetCurrentVersionResponse.</returns>
        public GetCurrentVersionResponse GetCurrentVersion()
        {
            return ATILoyaltyLiteDataAccess.GetCurrentVersionDetails();
        }

        /// <summary>
        /// Sets the client version.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>SetClientVersionResponse.</returns>
        public SetClientVersionResponse SetClientVersion(SetClientVersionRequest request)
        {
            string errorMsg = ATILoyaltyLiteDataAccess.SetClientVersion(request);

            SetClientVersionResponse response = new SetClientVersionResponse()
            {
                ErrorCode = string.IsNullOrEmpty(errorMsg) ? string.Empty : "M12", //Need to confirm.
                ErrorText = errorMsg
            };

            return response;
        }
        #endregion

        #region EventBlocks
        /// <summary>
        /// Gets the event blocks.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns>List&lt;EventBlocks&gt;.</returns>
        [OperationBehavior]
        public List<EventBlocks> GetEventBlocks(long playerid, string statusList)
        {
            List<EventBlocks> lstBlocks = new List<EventBlocks>();
            try
            {
                lstBlocks = ATILoyaltyLiteDataAccess.GetEventBlocks(playerid, statusList);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstBlocks;
        }

        /// <summary>
        /// Gets the event schedule.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="ADUserGroup">The ad user group.</param>
        /// <returns>List&lt;EventSchedule&gt;.</returns>
        [OperationBehavior]
        public List<EventSchedule> GetEventSchedule(long playerid, String ADUserGroup)
        {
            List<EventSchedule> lstSchedules = new List<EventSchedule>();
            try
            {
                lstSchedules = ATILoyaltyLiteDataAccess.GetEventSchedule(playerid, ADUserGroup);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstSchedules;
        }

        /// <summary>
        /// Gets the event schedule by event.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="eventid">The eventid.</param>
        /// <param name="BlockAllocationID">The block allocation identifier.</param>
        /// <returns>List&lt;EventSchedule&gt;.</returns>
        [OperationBehavior]
        public List<EventSchedule> GetEventScheduleByEvent(long playerid, long eventid, long BlockAllocationID)
        {
            List<EventSchedule> lstSchedules = new List<EventSchedule>();
            try
            {
                lstSchedules = ATILoyaltyLiteDataAccess.GetEventScheduleByEvent(playerid, eventid, BlockAllocationID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstSchedules;
        }

        /// <summary>
        /// Gets the guest list.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="blockAllocationId">The block allocation identifier.</param>
        /// <returns>List&lt;GuestList&gt;.</returns>
        [OperationBehavior]
        public List<GuestList> GetGuestList(long playerid, long eventId, long blockAllocationId)
        {
            List<GuestList> lstGuestList = new List<GuestList>();
            try
            {
                lstGuestList = ATILoyaltyLiteDataAccess.GetGuestList(playerid, eventId, blockAllocationId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstGuestList;
        }

        /// <summary>
        /// Gets the event shedule block.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns>List&lt;EventSheduleBlock&gt;.</returns>
        [OperationBehavior]
        public List<EventSheduleBlock> GetEventSheduleBlock(long eventId)
        {
            List<EventSheduleBlock> lstEventSheduleBlocks = new List<EventSheduleBlock>();
            try
            {
                lstEventSheduleBlocks = ATILoyaltyLiteDataAccess.GetEventSheduleBlock(eventId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstEventSheduleBlocks;
        }

        /// <summary>
        /// Gets the block allocation status.
        /// </summary>
        /// <returns>List&lt;BlockAllocationStatus&gt;.</returns>
        [OperationBehavior]
        public List<BlockAllocationStatus> GetBlockAllocationStatus()
        {
            List<BlockAllocationStatus> lstStatus = new List<BlockAllocationStatus>();
            try
            {
                lstStatus = ATILoyaltyLiteDataAccess.GetBlockAllocationStatus();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstStatus;
        }

        /// <summary>
        /// Inserts the block allocation.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="EventScheduleBlockID">The event schedule block identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertBlockAllocation(long playerid, long EventScheduleBlockID, long allocationStatusID, int allocationCount, string CreatedBy, long defaultPropertyID)
        {
            long result = 0;
            try
            {
                result = ATILoyaltyLiteDataAccess.InsertBlockAllocation(playerid, EventScheduleBlockID, allocationStatusID, allocationCount, CreatedBy, defaultPropertyID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Updates the block allocation.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public decimal UpdateBlockAllocation(long blockallocationId, long allocationStatusId, int allocationCount, string updatedBy, long? transactionId = null)
        {
            decimal result = 0;
            try
            {
                result = _dataAccessLayer.UpdateBlockAllocation(blockallocationId, allocationStatusId, allocationCount, updatedBy, transactionId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SIDECAR;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Inserts the block allocation guest.
        /// </summary>
        /// <param name="playeid">The playeid.</param>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long InsertBlockAllocationGuest(long playeid, long BlockallocationID, string CreatedBy)
        {
            long result = 0;
            try
            {
                result = _dataAccessLayer.InsertBlockAllocationGuest(playeid, BlockallocationID, CreatedBy);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the event block count.
        /// </summary>
        /// <param name="evenScheduleBlocktId">The even schedule blockt identifier.</param>
        /// <returns>EventBlockCount.</returns>
        [OperationBehavior]
        public EventBlockCount GetEventBlockCount(long evenScheduleBlocktId)
        {
            EventBlockCount objList = new EventBlockCount();
            try
            {
                objList = ATILoyaltyLiteDataAccess.GetEventBlockCount(evenScheduleBlocktId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objList;
        }

        /// <summary>
        /// Deletes the block allocation guest.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <returns>System.Int64.</returns>
        [OperationBehavior]
        public long DeleteBlockAllocationGuest(long BlockallocationID)
        {
            long result = 0;
            try
            {
                result = _dataAccessLayer.DeleteBlockAllocationGuest(BlockallocationID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SIDECAR;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }
        #endregion

        /// <summary>
        /// Gets the maximum name of the lengthfor player first and last.
        /// </summary>
        /// <returns>List&lt;System.String&gt;.</returns>
        [OperationBehavior]
        public List<string> GetMaxLengthforPlayerFirstAndLastName()
        {
            List<string> returnValue = new List<string>();
            try
            {
                returnValue = _dataAccessLayer.GetMaxLengthforPlayerFirstAndLastName();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        [OperationBehavior]
        public bool GetSecondaryUserAuthorizationConfig()
        {
            bool returnValue = false;
            try
            {
                returnValue = _dataAccessLayer.GetSecondaryUserAuthorizationConfig();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALYLITE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the scheduled tours by player identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="ActiveStatus">if set to <c>true</c> [active status].</param>
        /// <returns>List&lt;Tour&gt;.</returns>
        [OperationBehavior]
        public List<Tour> GetScheduledToursByPlayerId(long PlayerID, bool? ActiveStatus = null)
        {
            List<Tour> result = new List<Tour>();
            try
            {
                result = _dataAccessLayer.GetScheduledToursByPlayerId(PlayerID, ActiveStatus);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the property dap plan.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>DataSet.</returns>
        [OperationBehavior]
        public DataSet GetPropertyDapPlan(long PlayerID)
        {
            DataSet returnValue = new DataSet();
            try
            {
                returnValue = _dataAccessLayer.GetPropertyDapPlan(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return returnValue;
        }

        /// <summary>
        /// Gets the property da pby player identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List&lt;PropertyDAPPlayerPlans&gt;.</returns>
        public List<PropertyDAPPlayerPlans> GetPropertyDAPbyPlayerID(long playerId)
        {
            List<PropertyDAPPlayerPlans> result = new List<PropertyDAPPlayerPlans>();
            try
            {
                result = _dataAccessLayer.GetPropertyDAPbyPlayerID(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the user transaction log.
        /// </summary>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="CorpPropCode">The corp property code.</param>
        /// <param name="FromDate">From date.</param>
        /// <param name="ToDate">To date.</param>
        /// <param name="TranID">The tran identifier.</param>
        /// <returns>ObservableCollection&lt;PlayerTransactionLogs&gt;.</returns>
        [OperationBehavior]
        public ObservableCollection<PlayerTransactionLogs> getUserTransactionLog(string UserID = null, string CorpPropCode = null, DateTime? FromDate = null, DateTime? ToDate = null, long? TranID = null)
        {
            ObservableCollection<PlayerTransactionLogs> objPlayerTransactionLogs = new ObservableCollection<PlayerTransactionLogs>();
            try
            {
                objPlayerTransactionLogs = _dataAccessLayer.getUserTransactionLog(UserID, CorpPropCode, FromDate, ToDate, TranID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objPlayerTransactionLogs;
        }

        /// <summary>
        /// Gets the transaction log user identifier.
        /// </summary>
        /// <returns>List&lt;PlayerTransactionLogs&gt;.</returns>
        [OperationBehavior]
        public List<PlayerTransactionLogs> getTransactionLogUserID()
        {
            List<PlayerTransactionLogs> objPlayerTransactionLogs = new List<PlayerTransactionLogs>();
            try
            {
                objPlayerTransactionLogs = _dataAccessLayer.getTransactionLogUserID();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objPlayerTransactionLogs;
        }

        /// <summary>
        /// Gets the player transaction log.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="TranID">The tran identifier.</param>
        /// <returns>ObservableCollection&lt;PlayerTransactionLogs&gt;.</returns>
        [OperationBehavior]
        public ObservableCollection<PlayerTransactionLogs> getPlayerTransactionLog(long PlayerID, long? TranID = null)
        {
            ObservableCollection<PlayerTransactionLogs> objPlayerTransactionLogs = new ObservableCollection<PlayerTransactionLogs>();
            try
            {
                objPlayerTransactionLogs = _dataAccessLayer.getPlayerTransactionLog(PlayerID, TranID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objPlayerTransactionLogs;
        }
        [OperationBehavior]
        public string GetConfigDetailsByConfigValue(string StrCode)
        {
            string configValue2 = string.Empty;
            try
            {
                configValue2 = ATILoyaltyLiteDataAccess.GetConfigDetailsByConfigValue(StrCode);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return configValue2;
        }

        [OperationBehavior]
        public List<ConfigDetailValues> GetConfigDetailsListById(long configID)
        {
            return _dataAccessLayer.GetConfigDetailsListById(configID);
        }

        [OperationBehavior]
        public bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag, string Comments)
        {
            bool accessLogSuccessfull = false;
            try
            {
                accessLogSuccessfull = _dataAccessLayer.insertPlayerAccessLog(LogDateTime, UniversalPlayerID, UserName, PropertyID, AccountStatus, FailedAttemptFlag, Comments);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALYLITE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return accessLogSuccessfull;
        }

        [OperationBehavior]
        public long InsertCardTrackData(string TrackData, long playerID, string strlogin)
        {
            long ret = 0;
            try
            {
                ret = _dataAccessLayer.InsertCardTrackData(TrackData, playerID, strlogin);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ret;
        }

        [OperationBehavior]
        public string GetUniversalPlayerByEncoreID(string EncoreID)
        {
            string Result = string.Empty;
            try
            {
                Result = _dataAccessLayer.GetUniversalPlayerByEncoreID(EncoreID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }
        [OperationBehavior]
        public DataSet CheckDuplicateEncoreID(string EncoreID, long PlayerID, string CardString)
        {
            DataSet Result = new DataSet();
            try
            {
                Result = _dataAccessLayer.CheckDuplicateEncoreID(EncoreID, PlayerID, CardString);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }

        /// <summary>
        /// Gets the buckets.
        /// </summary>
        /// <returns>List&lt;BucketDisplayName&gt;.</returns>
        public List<BucketDisplayName> GetBuckets()
        {
            var output = new List<BucketDisplayName>();
            try
            {
                output = _dataAccessLayer.GetBuckets();
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Gets the default Expiration date for Promo's adjustment transaction.
        /// </summary>
        /// <returns></returns>
        public ExpirationRule getDefaultPromoExpirationDate(DateTime? adjustmentDate, long propertyID)
        {
            ExpirationRule expirationRule = null;
            ExpirationRuleInfo expirationRuleInfo = new ExpirationRuleInfo();
            try
            {
                expirationRuleInfo = _expirationDAL.GetPromoExpirationDate(adjustmentDate.Value, propertyID, ADJUSTMENT);
                expirationRule = new ExpirationRule()
                {
                    ExpirationDate = expirationRuleInfo.ExpirationDate,
                    Active = expirationRuleInfo.Active
                };
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                _dataAccessLayer.LogError(objErr);
            }
            return expirationRule;
        }

        /// <summary>
        /// Gets Player Profitability Data
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="propertyIdCsv"></param>
        /// <param name="currentPropertyDateTime"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="truncationLength"></param>
        /// <param name="userId"></param>
        /// <param name="adGroupIds"></param>
        /// <param name="isLinkedPlayerDetailNeeded"></param>
        /// <returns></returns>
        public PlayerProfitabilityData GetPlayerProfitabilityData(long playerId, string propertyIdCsv, DateTime currentPropertyDateTime, DateTime startDate, DateTime? endDate, int truncationLength, int userId, List<long> adGroupIds, bool isLinkedPlayerDetailNeeded = false)
        {
            PlayerProfitabilityData playerProfitabilityData = null;
            try
            {
                playerProfitabilityData = _expenseRevenueDAL.GetPlayerProfitabilityData(playerId, propertyIdCsv, currentPropertyDateTime, startDate, endDate, truncationLength, userId, adGroupIds, isLinkedPlayerDetailNeeded);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                LogError(objErr);
            }

            return playerProfitabilityData;
        }

        /// <summary>
        /// Determines whether [is player promotion balance freeze] [the specified player identifier].
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player promotion balance freeze] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public bool IsPlayerPromotionBalanceFreeze(long playerId)
        {
            return _dataAccessLayer.IsPlayerPromotionBalanceFreeze(playerId);
        }

        /// <summary>
        /// Gets the frozen bucket balance.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="bucketType">Type of the bucket.</param>
        /// <returns></returns>
        public List<BucketBalanceDataStore> GetFrozenBucketBalance(long playerID, BucketType bucketType)
        {
            return _dataAccessLayer.GetFrozenBucketBalance(playerID, bucketType);
        }

        /// <summary>
        /// Uns the freeze bucket balance.
        /// </summary>
        /// <param name="frozenBucketBalanceList">The frozen bucket balance list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <exception cref="System.NotImplementedException"></exception>
        public void UnFreezeBucketBalance(List<BucketBalanceDataStore> frozenBucketBalanceList, string updatedBy, long propertyId)
        {
            _dataAccessLayer.UnFreezeBucketBalance(frozenBucketBalanceList, updatedBy, propertyId);
        }

        public bool ValidateCompDetailID(long? transactionId, long playerid, long propertyid, long compDetailid, string accountId, bool checkForCashback = true)
        {
            IPlayerBll playerDLL = new PlayerBLL();
            return playerDLL.ValidateCompDetailID(transactionId, playerid, propertyid, compDetailid, accountId, null, GlobalConstants.OasisLoyaltyLiteApp, checkForCashback);
        }

        /// <summary>
        /// Search for configurations
        /// </summary>
        /// <param name="searchCriteria"></param>
        /// <returns></returns>
        [OperationBehavior]
        public List<LoyaltyConfiguration> SearchConfiguration(LoyaltyConfiguration searchCriteria)
        {
            return _dataAccessLayer.SearchConfiguration(searchCriteria);
        }

        [OperationBehavior]
        public decimal GetPlayerCompBaseBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = _dataAccessLayer.GetPlayerCompBaseBalance(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }

        [OperationBehavior]
        public decimal GetPlayerCompBonusBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = _dataAccessLayer.GetPlayerCompBonusBalance(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }

        [OperationBehavior]
        public decimal GetPlayerCompPromoBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = _dataAccessLayer.GetPlayerCompPromoBalance(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }

        [OperationBehavior]
        public decimal GetPlayerCashBackPointBaseBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = _dataAccessLayer.GetPlayerCashBackPointBaseBalance(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }

        [OperationBehavior]
        public decimal GetPlayerCashBackPointBonusBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = _dataAccessLayer.GetPlayerCashBackPointBonusBalance(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }
        [OperationBehavior]
        public decimal GetPlayerCashBackPointPromoBalance(long playerID)
        {
            decimal Result = 0;
            try
            {
                Result = _dataAccessLayer.GetPlayerCashBackPointPromoBalance(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }

        /// <summary>
        /// Adds the remove deaceased flag.
        /// </summary>
        /// <param name="isPlayerDeceased">if set to <c>true</c> [is player deceased].</param>
        /// <exception cref="System.NotImplementedException"></exception>
        [OperationBehavior]
        public DataSet AddRemoveDeaceasedFlag(long playerID, bool isPlayerDeceased, string userId)
        {
            DataSet ds = null;
            List<long> otherBallyProperties = _dataAccessLayer.GetOtherPlayerProperties(new long?(0L), new long?(playerID), BALLY);
            List<long> otherATIProperties = _dataAccessLayer.GetOtherPlayerProperties(new long?(0L), new long?(playerID), ATI);

            foreach (long PropertyID in otherBallyProperties)
            {
                if (isPlayerDeceased)
                {
                    ds = _dataAccessLayer.BALLYOutboundAddDeceasedMessage(playerID, PropertyID, DECEASED, DateTime.MaxValue, true, userId, DateTime.Now);
                }
                else
                {
                    ds = _dataAccessLayer.BALLYOutboundRemoveDeceasedMessage(playerID, PropertyID, DECEASED, userId, DateTime.Now);
                }
            }

            foreach (long PropertyID in otherATIProperties)
            {
                if (isPlayerDeceased)
                {
                    ds = _dataAccessLayer.ATIOutboundAddDeceasedMessage(playerID, PropertyID, DECEASED, DateTime.MaxValue, true, userId, DateTime.Now);
                }
                else
                {
                    ds = _dataAccessLayer.ATIOutboundRemoveDeceasedMessage(playerID, PropertyID, DECEASED, userId, DateTime.Now);
                }
            }
            return ds;
        }

        [OperationBehavior]
        public bool IsAccountDigitConversionEnabled()
        {
            bool IsAccountDigitConversion = true;
            try
            {
                IsAccountDigitConversion = _dataAccessLayer.IsAccountDigitConversionEnabled();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return IsAccountDigitConversion;
        }

        [OperationBehavior]
        string IATILoyaltyLiteService.ConvertFromNineDigitPlayerID(string strUnivPlayerId)
        {
            string Result = string.Empty;
            try
            {
                Result = ATILoyaltyLiteDataAccess.ConvertFromNineDigitPlayerID(strUnivPlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return Result;
        }

        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<EventSheduleBlock> GetEventBlockDetails(long playerId)
        {
            var result = new List<EventSheduleBlock>();
            try
            {
                result = _dataAccessLayer.GetEventBlockDetails(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public List<EventSheduleBlock> GetEventBlockDetail(long eventScheduleBlockId)
        {
            var result = new List<EventSheduleBlock>();
            try
            {
                result = _dataAccessLayer.GetEventBlockDetail(eventScheduleBlockId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public bool IsPlayerCheckedIn(long playerID, string groupList)
        {
            bool result = false;
            try
            {
                result = _dataAccessLayer.GetPlayerHotel_IsCheckedIN(playerID, groupList);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Determines whether [is player in house] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player in house] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        [OperationBehavior]
        public bool IsPlayerInHouse(long playerID, long propertyID)
        {
            bool result = false;
            try
            {
                result = _dataAccessLayer.IsPlayerInHouse(playerID, propertyID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Determines whether passed player contains the passed player flag type or not
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="flagType">The player flag type identifier.</param>
        /// <returns>
        ///   <c>true</c> if player has the passed in player flag type; otherwise, <c>false</c>.
        /// </returns>
        [OperationBehavior]
        public bool GetPlayer_ValidatePlayerFlagType(long playerID, PlayerFlagType flagType)
        {
            bool result = false;
            try
            {
                result = _dataAccessLayer.GetPlayer_ValidatePlayerFlagType(playerID, flagType);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>List of player flags</returns>
        [OperationBehavior]
        public List<string> GetPlayerExternalFlags(long playerId)
        {
            var playerFlags = new List<string>();
            try
            {
                playerFlags = _dataAccessLayer.GetPlayerExternalFlags(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return playerFlags;
        }

        /// <summary>
        /// Gets all properties.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PropertyName">Name of the property.</param>
        /// <param name="PropertyDesc">The property desc.</param>
        /// <param name="Active">The active.</param>
        /// <param name="RegionID">The region identifier.</param>
        /// <param name="CorpProp">The corp property.</param>
        /// <param name="CorpPropMsg">The corp property MSG.</param>
        /// <param name="CalcTierPoints">The calculate tier points.</param>
        /// <param name="CalcComps">The calculate comps.</param>
        /// <param name="CalcPoints">The calculate points.</param>
        /// <param name="IncludeFreePlay">The include free play.</param>
        /// <param name="TimeZone">The time zone.</param>
        /// <param name="TimeZoneDiff">The time zone difference.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="UpdatedDate">The updated date.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="DayLightSavingEnabled">The day light saving enabled.</param>
        /// <param name="CompOnDAP">The comp on dap.</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<UC_X_Property> GetAllProperties(long? PropertyID = null, string PropertyName = null, string PropertyDesc = null, bool? Active = null, long? RegionID = null, string CorpProp = null, string CorpPropMsg = null, bool? CalcTierPoints = null, bool? CalcComps = null, bool? CalcPoints = null, bool? IncludeFreePlay = null, string TimeZone = null, int? TimeZoneDiff = null, string CreatedBy = null, DateTime? CreatedDate = null, DateTime? UpdatedDate = null, string UpdatedBy = null, bool? DayLightSavingEnabled = null, bool? CompOnDAP = null)
        {
            List<UC_X_Property> result = new List<UC_X_Property>();

            try
            {
                ConfigurationBLL bll = new ConfigurationBLL();
                result = bll.GetAnyProperties(PropertyID, PropertyName, PropertyDesc, Active, RegionID, CorpProp, CorpPropMsg, CalcTierPoints, CalcComps, CalcPoints, IncludeFreePlay, TimeZone, TimeZoneDiff, CreatedBy, CreatedDate, UpdatedDate, UpdatedBy, DayLightSavingEnabled, CompOnDAP);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = $"{reflection.MethodBase.GetCurrentMethod().ReflectedType.Name}.{reflection.MethodBase.GetCurrentMethod().Name}";
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        /// <summary>
        /// Gets the name of the active properties by.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="propList">The property list.</param>
        /// <returns></returns>
        [OperationBehavior]
        public DataSet GetActivePropertiesByName(string name = null, string propList = null)
        {
            DataSet result = null;

            try
            {
                result = _configurationBLL.GetActivePropertiesByName(name, propList);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = $"{reflection.MethodBase.GetCurrentMethod().ReflectedType.Name}.{reflection.MethodBase.GetCurrentMethod().Name}";
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }


        /// <summary>
        /// Gets the earning hotel rating get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<EarningHotelRating> GetEarningHotelRatingById(long iRatingId)
        {
            var output = new List<EarningHotelRating>();
            try
            {
                output = _dataAccessLayer.GetEarningHotelRatingById(iRatingId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Gets the earning parimutuel rating get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<EarningParimutuelRating> GetEarningParimutuelRatingById(long iRatingId)
        {
            var output = new List<EarningParimutuelRating>();
            try
            {
                output = _dataAccessLayer.GetEarningParimutuelRatingById(iRatingId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        [OperationBehavior]
        public List<EarningRatingOtherDetail> GetEarningOtherRatingById(long iRatingId)
        {
            var output = new List<EarningRatingOtherDetail>();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetEarningOtherRatingById(iRatingId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Gets the player pin.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="encryptionKey">The encryption key.</param>
        /// <returns></returns>
        [OperationBehavior]
        public ATI.Loyalty.PlayerPin.PlayerPin GetPlayerPin(long playerID, string encryptionKey)
        {
            ATI.Loyalty.PlayerPin.PlayerPin playerPin = new ATI.Loyalty.PlayerPin.PlayerPin();
            try
            {
                playerPin = ATILoyaltyLiteDataAccess.GetPlayerPin(playerID, encryptionKey);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return playerPin;
        }

        /// <summary>
        /// Gets the pin change configuration.
        /// </summary>
        /// <returns></returns>
        [OperationBehavior]
        public long getPinChangeConfiguration()
        {
            long pinChangeConfiguration = 0;
            try
            {
                pinChangeConfiguration = ATILoyaltyLiteDataAccess.getPinChangeConfiguration();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return pinChangeConfiguration;
        }

        /// <summary>
        /// Processes the pin create update universe.
        /// </summary>
        /// <param name="str_PlayerCode">The string player code.</param>
        /// <param name="str_PropertyIDCode">The string property identifier code.</param>
        /// <param name="str_PlayerPIN">The string player pin.</param>
        /// <param name="str_CreatedUpdatedBy">The string created updated by.</param>
        /// <param name="str_sourcePropertyID">The string source property identifier.</param>
        /// <param name="str_userId">The string user identifier.</param>
        /// <param name="str_authorizerID">The string authorizer identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public DataSet ProcessPINCreateUpdateUniverse(string str_PlayerCode, string str_PropertyIDCode,
           string str_PlayerPIN, string str_CreatedUpdatedBy, long str_sourcePropertyID, string str_userId, string str_authorizerID)
        {
            DataSet pinCreateUpdate = new DataSet();
            try
            {
                pinCreateUpdate = ATILoyaltyLiteDataAccess.ProcessPINCreateUpdateUniverse(str_PlayerCode, str_PropertyIDCode, str_PlayerPIN, str_CreatedUpdatedBy, str_sourcePropertyID, str_userId, str_authorizerID);
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return pinCreateUpdate;
        }

        /// <summary>
        /// Gets the patron loigix mod configuration.
        /// </summary>
        /// <returns></returns>
        [OperationBehavior]
        public int getPatronLogixModConfig()
        {
            int lawsModConfig = 0;
            try
            {
                lawsModConfig = ATILoyaltyLiteDataAccess.getPatrinLogixModConfig();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lawsModConfig;
        }

        [OperationBehavior]
        public int getBadPinvaidateLimit()
        {
            int badPinLimitVaidate = 0;
            try
            {
                badPinLimitVaidate = ATILoyaltyLiteDataAccess.getBadPinLimitValidate();
            }
            catch (Exception ex)
            {

                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return badPinLimitVaidate;

        }
        /// <summary>
        /// Gets the type.
        /// </summary>
        /// <param name="str_TransactionType">Type of the string transaction.</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetType(string str_TransactionType)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> lstTypeInfo = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                lstTypeInfo = ATILoyaltyLiteDataAccess.GetType(str_TransactionType);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstTypeInfo;
        }

        /// <summary>
        /// Gets the universe property code.
        /// </summary>
        /// <param name="IsUniverse">if set to <c>true</c> [is universe].</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.TypeInfo> GetUniversePropCode(bool IsUniverse)
        {
            List<ATI.Loyalty.Lite.Entity.TypeInfo> lstTypeInfo = new List<ATI.Loyalty.Lite.Entity.TypeInfo>();
            try
            {
                lstTypeInfo = ATILoyaltyLiteDataAccess.GetUniversePropCode(IsUniverse);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstTypeInfo;
        }

        /// <summary>
        /// Transactions the insert.
        /// </summary>
        /// <param name="ln_MessageID">The ln message identifier.</param>
        /// <param name="ln_PropertyID">The ln property identifier.</param>
        /// <param name="ln_PlayerID">The ln player identifier.</param>
        /// <param name="int_PlayerMod">The int player mod.</param>
        /// <param name="str_MessageVersion">The string message version.</param>
        /// <param name="str_TransactionType">Type of the string transaction.</param>
        /// <param name="str_CreatedBy">The string created by.</param>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <param name="str_PropertyCode">The string property code.</param>
        /// <param name="int_Priority">The int priority.</param>
        /// <returns></returns>
        [OperationBehavior]
        public DataSet TransactionInsert(long ln_MessageID, long ln_PropertyID, long ln_PlayerID,
            int int_PlayerMod, string str_MessageVersion, string str_TransactionType,
            string str_CreatedBy, string str_UniversalPlayerID, string str_PropertyCode, int int_Priority)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.TransactionInsert(ln_MessageID, ln_PropertyID, ln_PlayerID, int_PlayerMod, str_MessageVersion, str_TransactionType, str_CreatedBy, str_UniversalPlayerID, str_PropertyCode, int_Priority);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Transactions the control insert.
        /// </summary>
        /// <param name="ln_TransactionID">The ln transaction identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public DataSet TransactionControlInsert(long ln_TransactionID)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.TransactionControlInsert(ln_TransactionID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }

        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public DataSet GetPropertyByPropID(long lnPropId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = ATILoyaltyLiteDataAccess.GetPropertyByPropID(lnPropId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return ds;
        }

        [OperationBehavior]
        public void EnrollForeignPlayer(long playerID, string universalPlayerID, long pushEnrollmentPropertyID, long userID)
        {
            try
            {
                ATILoyaltyLiteDataAccess.EnrollForeignPlayer(playerID, universalPlayerID, pushEnrollmentPropertyID, userID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }

        /// <summary>
        /// Determines whether [is player pin locked] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player pin locked] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        [OperationBehavior]
        public bool IsPlayerPinLocked(long playerID)
        {
            bool IsPinLocked = false;
            try
            {
                IsPinLocked = ATILoyaltyLiteDataAccess.IsPlayerPinLocked(playerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return IsPinLocked;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.BalanceExpiration> IsPlayerBucketBalanceExceptionApplied(long PlayerID)
        {
            List<Ati.Buckets.Models.BO.BalanceExpiration> lstBucketExceptions = new List<BalaceExp>();
            try
            {
                lstBucketExceptions = ATILoyaltyLiteDataAccess.IsPlayerBucketBalanceExceptionApplied(PlayerID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstBucketExceptions;

        }
        /// <summary>
        /// Gets the property configuration.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<UC_X_ConfigPropDetail> GetPropertyConfig(string configCode, long propertyId)
        {
            List<UC_X_ConfigPropDetail> result = new List<UC_X_ConfigPropDetail>();

            try
            {
                ConfigurationBLL configBll = new ConfigurationBLL();
                result = configBll.GetPropertyConfigByCode(configCode, propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = $"{reflection.MethodBase.GetCurrentMethod().ReflectedType.Name}.{reflection.MethodBase.GetCurrentMethod().Name}";
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public KioskUrl GetKioskUrl(string userName, string domainName)
        {
            KioskUrl kioskUrl = new KioskUrl();
            try
            {
                kioskUrl = _dataAccessLayer.GetKioskUrl(userName, domainName);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return kioskUrl;
        }

        [OperationBehavior]
        public void UpdateBadPinCount(long pinID, string universalPlayerID, string updatedBy, int badPinCount, long propertyID, string source, string userID)
        {
            try
            {
                _dataAccessLayer.UpdateBadPinCount(pinID, universalPlayerID, updatedBy, badPinCount, propertyID, source, userID);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }

        /// <summary>
        /// Validate player pin repeat process
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="playerPIN"></param>
        /// <returns></returns>
        [OperationBehavior]
        public bool ProcessPINRepeatValidate(long playerID, string playerPIN)
        {
            bool isPlayerPinValid = true;
            try
            {
                isPlayerPinValid = _dataAccessLayer.ProcessPINRepeatValidate(playerID, playerPIN);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return isPlayerPinValid;
        }

        [OperationBehavior]
        public bool PublishRequestToOutbound(List<UC_ST_OutboundTransaction> transactionObjects, long? sessionUserId)
        {
            bool isPublishSuccessful = true;
            try
            {
                foreach (var transactionObject in transactionObjects)
                {
                    string routingKey = BusConstant.RoutingKey.OutboundMessage;
                    routingKey = routingKey + ".property" + transactionObject.PropertyID.ToString();
                    RestApiHelper restApiAccessLayer = AtiBackendApiHelper.AccessApi(sessionUserId);
                    restApiAccessLayer.PostPublisherMessage(transactionObject, routingKey, ((ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType)transactionObject.OutboundTransactionTypeID).ToTransactionString());
                }
            }
            catch (Exception ex)
            {
                isPublishSuccessful = false;
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return isPublishSuccessful;
        }

        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetAllConfigurableExclusion(long? exclusionId = null, bool isIncludeRestrictedList = false, bool? active = null, string adGroups = "", long patronId = 0)
        {
            List<ATI.Loyalty.Lite.Entity.ExclusionPlan> lstExclusionPlan = new List<ATI.Loyalty.Lite.Entity.ExclusionPlan>();
            try
            {
                lstExclusionPlan = _dataAccessLayer.GetAllConfigurableExclusion(exclusionId, isIncludeRestrictedList, active, adGroups, patronId);
                lstExclusionPlan.ForEach(x =>
                {
                    var configuredName = _exclusionManager.GetConfiguredExclusionPlanName(x.ExclusionPlanName);
                    if (!string.IsNullOrWhiteSpace(configuredName))
                    {
                        x.ExclusionPlanName = configuredName;
                    }
                });
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstExclusionPlan;
        }

        [OperationBehavior]
        public long AssignExclusionToPatron(ATI.Loyalty.Lite.Entity.ExclusionPlan exclusionPlan, long patronId, DateTime startDate, DateTime? endDate)
        {
            long result = 0;
            try
            {
                result = _dataAccessLayer.AssignExclusionToPatron(exclusionPlan, patronId, startDate, endDate);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        /// <summary>
        /// Gets the patron exclusions.
        /// </summary>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="userGroup">The user group.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="isIncludeRestrictedList">if set to <c>true</c> [is include restricted list].</param>
        /// <returns></returns>
        [OperationBehavior]
        public List<ATI.Loyalty.Lite.Entity.ExclusionPlan> GetPatronExclusions(long patronId, DateTimeOffset currentDate, string userGroup, bool active = true, bool isIncludeRestrictedList = false)
        {
            List<ATI.Loyalty.Lite.Entity.ExclusionPlan> lstExclusionPlan = new List<ATI.Loyalty.Lite.Entity.ExclusionPlan>();
            try
            {
                lstExclusionPlan = _dataAccessLayer.GetPatronExclusions(patronId, currentDate.DateTime, userGroup, active, isIncludeRestrictedList);
                lstExclusionPlan.ForEach(x =>
                {
                    var configuredName = _exclusionManager.GetConfiguredExclusionPlanName(x.ExclusionPlanName);
                    if (!string.IsNullOrWhiteSpace(configuredName))
                    {
                        x.ExclusionPlanName = configuredName;
                    }

                    if (!string.IsNullOrWhiteSpace(x.ExcludedPropertyIds))
                    {
                        var lstPropertyName = new List<string>();
                        List<PropertyInfo> PropertyList = getPropertyList();
                        List<string> propertyIds = x.ExcludedPropertyIds.Split(',').ToList();
                        foreach (string prop in propertyIds)
                        {
                            PropertyInfo propInfo = PropertyList.Where(y => y.PropertyId.ToString() == prop).FirstOrDefault();
                            if (propInfo != null)
                                lstPropertyName.Add(propInfo.PropertyName);
                        }

                        x.ExcludedPropertyNames = string.Join(", ", lstPropertyName).ToString();
                    }

                });
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return lstExclusionPlan;
        }

        [OperationBehavior]
        public List<PlayerExclusionFlagStatus> GetPatronExclusionStatus(long patronId, DateTimeOffset currentDate)
        {
            List<PlayerExclusionFlagStatus> playerExclusionStatus = new List<PlayerExclusionFlagStatus>();
            try
            {
                playerExclusionStatus = _exclusionManager.GetPatronExclusionStatus(patronId, currentDate);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return playerExclusionStatus;
        }

        /// <summary>Get player's last activity.</summary>        
        /// <param name="playerId">The Player identifier.</param>
        /// <returns></returns>
        public DataTable GetPlayerArchivalActivity(long playerId)
        {
            DataTable dtPlayerArchival = new DataTable();
            try
            {
                dtPlayerArchival = _dataAccessLayer.FetchPlayerArchivalStatus(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dtPlayerArchival;
        }

        /// <summary>Get player's last activity.</summary>        
        /// <param name="playerId">The Player identifier.</param>
        /// <param name="defaultPropertyID">The User Default Property identifier.</param>
        /// <returns></returns>
        public DataTable GetArchivalLastActivity(long playerId, long defaultPropertyID)
        {
            DataTable dtPlayerArchival = new DataTable();
            try
            {
                dtPlayerArchival = _dataAccessLayer.FetchPlayerArchivalStatusActivity(playerId, defaultPropertyID);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dtPlayerArchival;
        }

        public DataSet InsertIntoPlayerArchivingDetailsMassUpload(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId)
        {
            DataSet dsPlayerMassUploadIns = new DataSet();
            try
            {
                dsPlayerMassUploadIns = _dataAccessLayer.InsertIntoPlayerArchivingDetailsMassUpload(playerArchivalData, operationType, userId, source, authorizerId, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsPlayerMassUploadIns;
        }

        public bool UpdatePlayerArchivingDetailsStopStatusCode(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId, DataTable propertiesGamingDates = null)
        {
            bool updateStatus = false;
            try
            {
                updateStatus = _dataAccessLayer.UpdatePlayerArchivingDetailsStopStatusCode(playerArchivalData, operationType, userId, source, authorizerId, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, propertyId, propertiesGamingDates);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return updateStatus;
        }
        /// <summary>
        /// Update a player as "Not Archived".
        /// </summary>
        public bool UpdateNotArchivePlayer(PlayerUnArchive unArchive)
        {
            bool updateStatus = false;
            try
            {
                updateStatus = _dataAccessLayer.UpdateNotArchivePlayer(unArchive);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return updateStatus;
        }

        /// <summary>Gets Login details.</summary>       
        /// <param name="domain">The domain.</param>
        /// <param name="userName">The user name.</param>
        /// <returns></returns>
        public UserLoginDataStore GetLoginDetails(string domain, string userName)
        {
            UserLoginDataStore objLogin = new UserLoginDataStore();
            try
            {
                objLogin = _dataAccessLayer.GetLoginDetails(domain, userName);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objLogin;
        }

        /// <summary>
        /// Gets the player restriction.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="hasDapOverridePermission">if set to <c>true</c> [has dap override permission].</param>
        /// <returns></returns>
        public PlayerRestriction GetPlayerRestriction(long propertyId, string universalPlayerId, Restrictions restriction, bool hasDapOverridePermission = false)
        {
            PlayerRestriction playerRestriction = new PlayerRestriction();
            try
            {
                playerRestriction = _exclusionManager.GetPlayerRestriction(propertyId, universalPlayerId, restriction, hasDapOverridePermission: hasDapOverridePermission);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return playerRestriction;
        }

        /// <summary>
        /// Resolves the restriction from rating type identifier.
        /// </summary>
        /// <param name="ratingTypeId">The rating type identifier.</param>
        /// <returns></returns>
        public Restrictions ResolveRestrictionFromRatingTypeId(long ratingTypeId)
        {
            Restrictions resolvedRestriction = default(Restrictions);
            try
            {
                resolvedRestriction = _exclusionManager.ResolveRestrictionFromRatingTypeId(ratingTypeId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return resolvedRestriction;
        }

        [OperationBehavior]
        public Restrictions ResolveRestrictionFromTransactionInitiator(string transactionType)
        {
            Restrictions resolvedRestriction = default(Restrictions);
            try
            {
                resolvedRestriction = _exclusionManager.ResolveRestrictionFromTransactionInitiator(transactionType);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return resolvedRestriction;
        }

        /// <summary>
        /// Clears the player restriction cache.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public bool ClearPlayerRestrictionCache(long propertyId, string universalPlayerId)
        {
            bool hasCleared = false;
            try
            {
                hasCleared = _exclusionManager.RebuildPlayerRestrictions(propertyId, universalPlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return hasCleared;
        }

        /// <summary>
        /// Synchronizes the player after enrollment.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="transEmployee">The trans employee.</param>
        /// <param name="sourceProperty">The source property.</param>
        public void SyncPlayerAfterEnrollment(long playerID, string universalPlayerID, long propertyId, long userId, string transEmployee, long? sourceProperty = null)
        {
            try
            {
                ATILoyaltyLiteDataAccess.SyncPlayerAfterEnrollment(playerID, universalPlayerID, propertyId, userId, transEmployee, sourceProperty);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }

        [OperationBehavior]
        public List<UC_X_Config> LoadAllConfiguration()
        {
            List<UC_X_Config> configs = new List<UC_X_Config>();
            try
            {
                configs.AddRange(this._configurationBLL.LoadAllConfiguration());
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return configs;
        }

        [OperationBehavior]
        public UserLoginDataStore GetUserLoginDetail(string domain, string userName)
        {
            UserLoginDataStore userLogin = new UserLoginDataStore();
            try
            {
                userLogin = _userLoginDAL.GetLoginDetails(domain, userName);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return userLogin;
        }

        [OperationBehavior]
        public EbBucketStore.BucketLookup GetBucketLookUps(long? sessionUserId)
        {
            EbBucketStore.BucketLookup bucketLookups = new EbBucketStore.BucketLookup();
            try
            {
                bucketLookups = AtiBucketApiHandler.AccessApi(sessionUserId).GetBucketLookUps();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return bucketLookups;
        }

        [OperationBehavior]
        public List<EbBucketView.BucketViewInfo> GetAllBucketViews(long? sessionUserId)
        {
            List<EbBucketView.BucketViewInfo> bucketViewInfos = new List<EbBucketView.BucketViewInfo>();
            try
            {
                bucketViewInfos = AtiBucketApiHandler.AccessApi(sessionUserId).GetAllBucketViews(true);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return bucketViewInfos;
        }


        [OperationBehavior]
        public List<EbBucketStore.Currencies> GetBucketCurrencies(long? sessionUserId)
        {
            List<EbBucketStore.Currencies> bucketCurrencies = new List<EbBucketStore.Currencies>();
            try
            {
                var bucketLookups = this.GetBucketLookUps(sessionUserId);
                var currencies = bucketLookups?.Currencies.ToList();
                if (!currencies.IsNullOrEmpty())
                {
                    bucketCurrencies.AddRange(currencies);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return bucketCurrencies;
        }

        [OperationBehavior]
        public List<EbBucketStore.BucketInfo> GetAllExtendedBuckets(long? sessionUserId)
        {
            List<EbBucketStore.BucketInfo> ebBucketInfos = new List<EbBucketStore.BucketInfo>();
            try
            {
                var bucketLookups = AtiBucketApiHandler.AccessApi(sessionUserId).GetAllExtendedBuckets(true);
                if (!bucketLookups.IsNullOrEmpty())
                {
                    ebBucketInfos.AddRange(bucketLookups);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return ebBucketInfos;
        }

        [OperationBehavior]
        public string AddPlayerOffer(long? sessionUserId, long offerId, long propertyId, bool hasDapOverridePermission)
        {
            string response = string.Empty;
            try
            {
                response = AtiBucketApiHandler.AccessApi(sessionUserId).AddPlayerOffer(offerId, sessionUserId.GetValueOrDefault(), propertyId, hasDapOverridePermission);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return response;
        }

        [OperationBehavior]
        public string DeletePlayerPromoOffer(long? sessionUserId, long offerId)
        {
            string response = string.Empty;
            try
            {
                response = AtiBucketApiHandler.AccessApi(sessionUserId).DeletePlayerPromoOffer(offerId, sessionUserId.GetValueOrDefault());
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return response;
        }

        private void PostPublisherMessage(DataSet ds, long? sessionUserId)
        {
            UC_ST_Transaction transactionObject = new UC_ST_Transaction();
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                transactionObject.TransactionID = IdGenerator.Next();
                transactionObject.MessageID = Convert.ToInt64(ds.Tables[0].Rows[i]["MessageID"]);
                transactionObject.TransactionXML = ds.Tables[0].Rows[i]["TransactionXML"].ToString();
                transactionObject.PropertyID = Convert.ToInt64(ds.Tables[0].Rows[i]["PropertyID"]);
                transactionObject.TransactionDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["TransactionDateTime"]);
                transactionObject.GameDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["GameDateTime"]);
                transactionObject.MessageVersion = ds.Tables[0].Rows[i]["MessageVersion"].ToString();
                transactionObject.TransactionType = ds.Tables[0].Rows[i]["TransactionType"].ToString();
                transactionObject.CreatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedDate"]);
                transactionObject.CreatedBy = ds.Tables[0].Rows[i]["CreatedBy"].ToString();
                transactionObject.UniversalPlayerID = ds.Tables[0].Rows[i]["UniversalPlayerID"].ToString();
                transactionObject.PropertyCode = ds.Tables[0].Rows[i]["PropertyCode"].ToString();
                transactionObject.PlayerID = Convert.ToInt64(ds.Tables[0].Rows[i]["PlayerID"]);
                AtiBackendApiHelper.AccessApi(sessionUserId).PostPublisherMessage(transactionObject, BusConstant.RoutingKey.PatronLogix, transactionObject.TransactionType);
            }
        }

        [OperationBehavior]
        public string PostAdjustment(long? sessionUserId, Transactions.AdjustmentRequestMessage adjustmentRequestMessage)
        {
            string response = string.Empty;
            long? transactionId;
            try
            {
                (response, transactionId) = AtiBucketApiHandler.AccessApi(sessionUserId).PostAdjustment(adjustmentRequestMessage.PlayerId, adjustmentRequestMessage);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return response;
        }

        [OperationBehavior]
        public string PostPromoAdjustment(long? sessionUserId, Transactions.PromoAdjustmentRequestMessage requestMessage)
        {
            string response = string.Empty;
            try
            {
                response = AtiBucketApiHandler.AccessApi(sessionUserId).PostPromoAdjustment(requestMessage.PlayerID, requestMessage);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return response;
        }

        [OperationBehavior]
        public IEnumerable<BucketViewAdGroup> GetAllBucketViewAdGroup(long? adGroupId)
        {
            IEnumerable<BucketViewAdGroup> response = new List<BucketViewAdGroup>();
            try
            {
                response = _dataAccessLayer.GetAllBucketViewAdGroup(adGroupId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return response;

        }
        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.PlayerCompTransaction> PlayerTransaction(long? sessionUserId, long playerId, PlayerTransactionSearchOption playerTransaction)
        {
            object playerTransactions = null;
            List<Ati.Buckets.Models.BO.PlayerCompTransaction> playerCompTransactions = new List<Ati.Buckets.Models.BO.PlayerCompTransaction>();

            try
            {
                playerTransactions = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerTransaction(playerId, playerTransaction);
                if (playerTransactions != null)
                {
                    playerCompTransactions = JsonConvert.DeserializeObject<List<Ati.Buckets.Models.BO.PlayerCompTransaction>>(playerTransactions.ToString());
                    playerCompTransactions.ForEach(pct =>
                    {
                        pct.FormattedCompAmount = FormatUtility.GetFormattedAmount(pct.CompAmount, pct.DataPrecision, pct.CurrencySymbol);
                    });
                }
            }

            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return playerCompTransactions;
        }

        [OperationBehavior]
        public List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail> PlayerTransactionDetail(long transactionId, long sessionUserId)
        {
            object playerTransactions = null;
            List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail> playerCompTransactions = new List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail>();

            try
            {
                playerTransactions = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerTransactionDetail(transactionId, true);
                if (playerTransactions != null)
                {
                    playerCompTransactions = JsonConvert.DeserializeObject<List<Ati.Buckets.Models.BO.PlayerCompTransactionDetail>>(playerTransactions.ToString());
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return playerCompTransactions;
        }

        /// <summary>
        /// Gets the exclusion plan names
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="statusCodeId"></param>
        /// <returns></returns>
        public List<ExclusionPlanName> GetExclusionPlanNames(long? playerId = null, long? statusCodeId = null)
        {
            List<ExclusionPlanName> planNames = new List<ExclusionPlanName>();
            try
            {
                var result = _exclusionManager.GetExclusionPlanNames(playerId, statusCodeId);
                if (!result.IsNullOrEmpty())
                {
                    planNames.AddRange(result);
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return planNames;
        }

        [OperationBehavior]
        public int ApplyExceptions(Ati.Buckets.Models.BO.BalanceExpiration balanceExpiration)
        {
            int result = -1;
            try
            {
                result = ATILoyaltyLiteDataAccess.ApplyExceptions(balanceExpiration.PlayerId, balanceExpiration.UserId, balanceExpiration.PropertyId, balanceExpiration.InterFaceId, balanceExpiration.BucketViewIds);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

            }
            return result;
        }
        [OperationBehavior]
        public int getInterfaceId(string interfaceName)
        {
            int result = -1;
            try
            {
                result = ATILoyaltyLiteDataAccess.GetInterfaceID(interfaceName);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

            }
            return result;
        }

        [OperationBehavior]
        public List<Outlet> GetEBOutlets(long sessionUserId)
        {
            List<Outlet> outlets = new List<Outlet>();
            try
            {
                outlets = AtiBucketApiHandler.AccessApi(sessionUserId).GetOutlets();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return outlets;

        }

        [OperationBehavior]
        public ADCompLimitsList GetCompLimits(long? sessionUserId, long adGroupId)
        {
            var result = new ADCompLimitsList();
            try
            {
                result = AtiBackendApiHelper.AccessApi(sessionUserId).GetCompLimits(adGroupId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public List<CompItem> GetCompItems(long? sessionUserId)
        {
            var result = new List<CompItem>();
            try
            {
                result = AtiBackendApiHelper.AccessApi(sessionUserId).GetCompItems();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public List<AllBucketLimits> GetAllBucketLimits(long? sessionUserId)
        {
            var result = new List<AllBucketLimits>();
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).GetAllBucketLimits();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public List<DcompBalance> GetDcompBalance(long? sessionUserId, long playerId, string propertyIds, string bucketViewIds)
        {
            var result = new List<DcompBalance>();
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).GetDcompBalance(playerId, propertyIds, bucketViewIds);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public List<ADGroup> GetCompLimitsForPlayer(long playerId, List<long> adGroupIDs, int bucketViewId, DateTime gamingDate, long userId)
        {

            List<ADGroup> result = null;
            try
            {
                result = _dataAccessLayer.GetPlayerCompLimits(playerId, adGroupIDs, bucketViewId, gamingDate, userId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

            }
            return result;
        }

        [OperationBehavior]
        public IEnumerable<BucketBalanceInfo> GetAllBucketBalanceInfo(long? sessionUserId, long playerId, bool isFreePlayUniversalOnly = false, long defaultPropertyId = 0)
        {
            var result = new List<BucketBalanceInfo>();
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).GetAllBucketBalanceInfo(playerId, isFreePlayUniversalOnly, defaultPropertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public Tuple<bool, string> IssueCompToPlayer(long? sessionUserId, CompIssueInfo compIssueInfo, ref string compNumber, ref long transactionId)
        {
            var result = new Tuple<bool, string>(false, string.Empty);
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).IssueCompToPlayer(compIssueInfo, ref compNumber, ref transactionId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public DateTime GetPropertyGamingDate(long propertyId, DateTimeOffset dto)
        {
            var gamingDate = _timeZoneWrapper.GetPropertyGamingDate(propertyId, dto);
            return gamingDate;
        }

        [OperationBehavior]
        public DateTimeOffset? GetPropertyTimeZoneDate(string timeZone, DateTime dateTime)
        {
            var gamingDate = _timeZoneWrapper.GetPropertyTimeZoneDate(timeZone, dateTime);
            return gamingDate;
        }

        [OperationBehavior]
        public DateTime ConvertedPropertyDateTimeByPropertyId(DateTime dateTime, long propertyId)
        {
            return _timeZoneWrapper.ConvertedPropertyDateTimeByPropertyId(dateTime, propertyId);
        }

        [OperationBehavior]
        public List<CommonAuthentication.ActiveDirectoryGroupInfo> GetActiveDirectoryGroups()
        {
            var result = new List<CommonAuthentication.ActiveDirectoryGroupInfo>();
            try
            {
                result = _dataAccessLayer.GetActiveDirectoryGroups();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public Tuple<bool, string> RedeemComps(long? sessionUserId, CompIssueReversal compIssueReversal)
        {
            var result = new Tuple<bool, string>(false, string.Empty);
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).RedeemComp(compIssueReversal);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public (bool, string, long) VoidComps(long? sessionUserId, long playerId, List<CompIssueReversal> compIssueReversal)
        {
            var result = new Tuple<bool, string, long>(false, string.Empty, 0);
            try
            {
                return AtiBucketApiHandler.AccessApi(sessionUserId).VoidComp(playerId, compIssueReversal);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);

                return (false, ex.ToString(), 0);
            }

        }

        [OperationBehavior]
        public List<TransactionTypes> GetTransactionInitiators()
        {
            var result = new List<TransactionTypes>();
            try
            {
                result = _dataAccessLayer.GetTransactionInitiators();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public List<SharedEntity.Rule> GetRules(bool? activeFlag, bool? editableFlag, bool? viewableFlag, int pageSize, int pageIndex)
        {
            var result = new List<SharedEntity.Rule>();
            try
            {
                result = _dataAccessLayer.GetRules(activeFlag, editableFlag, viewableFlag, pageSize, pageIndex);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                _dataAccessLayer.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public List<PlayerEarnings> GetPlayerTierPointEarnings(long? sessionUserId, long playerId, PlayerEarningSearchOption filters)
        {
            var result = new List<PlayerEarnings>();
            try
            {
                filters.Top = 100000;
                filters.Skip = 0;

                return AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerEarnings(playerId, filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                _dataAccessLayer.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public List<PlayerEarningTransactions> GetPlayerEarningTransactionDetails(long? sessionUserId, long playerId, PlayerEarningDetailSearchOption filters)
        {
            var result = new List<PlayerEarningTransactions>();
            try
            {
                filters.Top = 100000;
                filters.Skip = 0;
                return AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerEarningTransactionDetails(playerId, filters);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                _dataAccessLayer.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public List<PopupProperty> GetBucketBalancePopupProperties()
        {
            var result = new List<PopupProperty>();
            try
            {
                var allActiveProperties = _configurationBLL.GetAnyProperties(Active: true)?.OrderBy(x => x.PropertyName).ToList<UC_X_Property>();
                var universalHost = _configurationBLL.GetAllHost(isUniverse: true);
                allActiveProperties?.RemoveAll(x => universalHost.Any(y => y.PropertyID.Equals(x.PropertyID)));
                allActiveProperties?.OrderBy(x => x.PropertyName).ToList<UC_X_Property>().ForEach(p =>
                {
                    result.Add(new PopupProperty()
                    {
                        PropertyId = p.PropertyID,
                        PropertyName = p.PropertyName,
                        PBTPromoMethod = p.PBTPromoMethod
                    });
                });
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                _dataAccessLayer.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public DateTime GetPropertyDateTime(long propertyId)
        {
            DateTime result = DateTime.Now;
            try
            {
                result = CommonUtility.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public List<BucketViewPropertyBucketBalance> GetAllBucketViewBalanceByProperty(long playerId, long propertyId, long? sessionUserId)
        {
            List<BucketViewPropertyBucketBalance> result = new List<BucketViewPropertyBucketBalance>();
            try
            {
                result = AtiBucketApiHandler.AccessApi(GlobalConstants.PennDB, sessionUserId).GetAllBucketViewBalanceByProperty(playerId, propertyId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public List<BucketViewAdGroup> GetAllBucketViewAdGroups(List<long> adGroupIds, bool isForceReload = false)
        {
            List<BucketViewAdGroup> result = new List<BucketViewAdGroup>();
            try
            {
                result = _bucketPermissionDal.GetAllBucketViewAdGroup(adGroupIds, isForceReload);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }

            return result;
        }

        [OperationBehavior]
        public DataSet GetPlayerEarnedTodayBalance(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, List<int> bucketViewIds, bool hasDapOverridePermission)
        {
            DataSet dsResults = new DataSet();
            try
            {
                dsResults = _dataAccessLayer.GetPlayerEarnedTodayBalance(playerId, propertyId, propertyDateTime, tierBucketId, promoBucketId, bucketViewIds, hasDapOverridePermission);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }

            return dsResults;

        }

        public List<PlayerBucketBalanceInfo> GetPlayerBucketBalances(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, List<int> bucketViewIds, bool hasDapOverridePermission)
        {
            var resultSet = new List<PlayerBucketBalanceInfo>();
            try
            {
                resultSet = _dataAccessLayer.GetPlayerBucketBalances(playerId, propertyId, propertyDateTime, tierBucketId, promoBucketId, bucketViewIds, hasDapOverridePermission);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }

            return resultSet;
        }

        [OperationBehavior]
        public List<string> GetPlayerFlagNames(long playerId)
        {
            var resultSet = new List<string>();
            try
            {
                resultSet = _playerBll.GetPlayerFlagNames(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }

            return resultSet;
        }

        [OperationBehavior]
        public void AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<Ati.Buckets.Models.TVParameters.UserTransactionLogDetail> userTransactionLogDetail, string userId)
        {
            try
            {
                _dataAccessLayer.AddUserPlayerTransactionLog(userTransactionTypeId, propertyId, weekNo, userTransactionLogDetail, userId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }
        }

        [OperationBehavior]
        public long GetUserTransactionLogTypeId(string userTransactionLogType)
        {
            long userTransactionLogTypeId = 0;
            try
            {
                userTransactionLogTypeId = _dataAccessLayer.GetUserTransactionLogTypeId(userTransactionLogType);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = reflection.MethodBase.GetCurrentMethod().Name,
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }
            return userTransactionLogTypeId;
        }

        [OperationBehavior]
        public IEnumerable<BoTransaction.PlayerFrozenBucket> GetPlayerFrozenBuckets(long playerId, long? sessionUserId)
        {
            var result = new List<BoTransaction.PlayerFrozenBucket>();
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerFrozenBuckets(playerId).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }


        [OperationBehavior]
        public IEnumerable<BoTransaction.GroupFrozenBucket> GetPlayerFrozenGroups(long playerId, long? sessionUserId)
        {
            var result = new List<BoTransaction.GroupFrozenBucket>();
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).GetPlayerFrozenGroups(playerId).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public long UnFreezePlayerFrozenBuckets(long playerId, List<PlayerFrozenBucket> frozenBuckets, long? sessionUserId)
        {
            long result = 0;
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).UnFreezePlayerFrozenBuckets(playerId, frozenBuckets);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public long UnFreezePlayerFrozenGroups(long playerId, List<BoTransaction.GroupFrozenBucket> frozenGroups, long? sessionUserId)
        {
            long result = 0;
            try
            {
                result = AtiBucketApiHandler.AccessApi(sessionUserId).UnFreezePlayerFrozenGroups(playerId, frozenGroups);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        [OperationBehavior]
        public long PublishMessageForRedeemption(PointInfo redeemRequestMessage, long? sessionUserId, out string message)
        {
            message = string.Empty;
            long transactionId = 0;
            bool isSuccess = false;
            try
            {
                var result = AtiBackendApiHelper.AccessApi(sessionUserId).PostPublisherMessage(redeemRequestMessage, BusConstant.RoutingKey.TransactionAdjustments, MessageType.RedeemPoints, out message);
                transactionId = result.Item1;
                isSuccess = result.Item2;
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return transactionId;
        }

        [OperationBehavior]
        public void PublishMessageToOutbound(DataSet ds, long? sessionUserId)
        {
            try
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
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

                    transactionObject.UpdatedBy = ds.Tables[0].Rows[i]["UpdatedBy"].ToString();
                    transactionObject.PropertyMod = Convert.ToInt32(ds.Tables[0].Rows[i]["PropertyMod"]);
                    routingKey = routingKey + ".property" + transactionObject.PropertyID.ToString();
                    AtiBackendApiHelper.AccessApi(sessionUserId).PostPublisherMessage(transactionObject, routingKey, ((ATI.Loyalty.Common.Shared.BusinessObjects.Transaction.TransactionType)transactionObject.OutboundTransactionTypeID).ToTransactionString());
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                _dataAccessLayer.LogError(objErr);
            }

        }

        [OperationBehavior]
        public string GetPropertyTimeZoneInfo(long propertyId)
        {
            return _timeZoneWrapper.GetTimeZoneInfo(propertyId);
        }

        [OperationBehavior]
        public void ProcessTierEvaluation(long playerId, long propertyId, int bucketId, bool isDemoteOnRecalc)
        {
            try
            {
                _dataAccessLayer.ProcessTierEvaluation(playerId, propertyId, bucketId, isDemoteOnRecalc);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = LOYALTY_LITE;
                _dataAccessLayer.LogError(objErr);
            }
        }

        [OperationBehavior]
        public int ImageToDatabase(long playerID, byte[] playerImage, byte[] IDimage)
        {
            return _dataAccessLayer.ImageToDatabase(playerID, playerImage, IDimage);
        }

        /// <summary>
        /// GetAll NonUniverseProperties with GamingDate
        /// </summary>
        /// <param name="excludeChildAndNonCasino"></param>
        /// <returns></returns>
        [OperationBehavior]
        public DataTable GetAllNonUniversePropertiesGamingDate(bool excludeChildAndNonCasino = false)
        {
            return CommonUtility.TimeZoneHelper.Instance.GetAllNonUniversePropertiesGamingDate(excludeChildAndNonCasino);
        }

        /// <summary>
        /// Get Player Cards By PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        [OperationBehavior]
        public List<UC_PL_Card> GetPlayerCardsByPlayerId(long playerId)
        {
            var output = new List<UC_PL_Card>();
            try
            {
                output = _dataAccessLayer.GetPlayerCardsByPlayerId(playerId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Generate Player's New OCR
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        [OperationBehavior]
        public string GenerateNewOCR(long playerId)
        {
            return _playerBll.GenerateNewOCR(playerId);
        }

        /// <summary>
        /// Get All Player Card Seeds By PlayerId
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        [OperationBehavior]
        public List<PlayerCardSeeds> PlayerCardSeedsGetAll(long playerId)
        {
            var output = new List<PlayerCardSeeds>();
            try
            {
                output = _dataAccessLayer.PlayerCardSeedsGetAll(playerId);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }
            return output;
        }

        /// <summary>
        /// Gets the id corresponding to the passed in contact status
        /// </summary>
        /// <param name="contactStatus">the contact status</param>
        /// <returns>Returns the id corresponding to the passed in contact status</returns>
        [OperationBehavior]
        public long GetContactStatusId(ContactStatusTypeEnum contactStatus)
        {
            long output = 0;
            try
            {
                output = _dataAccessLayer.GetContactStatusId(GetValidContactStatus(contactStatus));
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }
            return output;
        }

        [OperationBehavior]
        public List<PlayerGroupParticipationFlags> GetPlayerGroupParticipationFlags(long playerId, DateTime todayDate, bool active)
        {
            List<PlayerGroupParticipationFlags> output = new List<PlayerGroupParticipationFlags>();
            try
            {
                output = _playerManager.GetPlayerGroupParticipationFlags(playerId, todayDate, active);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }
            return output;
        }
        private ContactStatusTypeEnum GetValidContactStatus(ContactStatusTypeEnum contactStatus)
        {
            if (contactStatus.GetDisplayShortName().IsIn(ContactStatusTypeEnum.No.GetDisplayShortName(), ContactStatusTypeEnum.NoneProvided.GetDisplayShortName()))
            {
                contactStatus = ContactStatusTypeEnum.RefusedNoneProvided;
            }

            return contactStatus;
        }

        public UC_PL_Player GetUniversalIdFromMagneticCardSwipeNumber(string cardSwipe)
        {
            return _cardReaderHelper.GetUniversalIdFromMagneticCardSwipeNumber(Convert.ToString(cardSwipe));

        }

        public DataSet AssignSameOffertoMultiplePatron(PatronOffer offer)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = _dataAccessLayer.PlayerOfferBulkUploadInsert(offer);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return ds;
        }

        public DataSet RemoveOfferFromMultiPlePlayers(long? offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource, string ipAddress, string comment, long? reasonId, long overrideTypeId)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = _dataAccessLayer.PlayerOfferBulkUpdate(offerMasterId, playerIds, updatedBy, sourcePropertyID, authorizerID, assignmentSource, ipAddress, comment, reasonId, overrideTypeId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return ds;
        }
        #endregion


        #region " Contact Verification Service "

        [OperationBehavior]
        public IEnumerable<ContactVerificationResponse> GetSugguestedContactsFromAPI(int sessionUserId, List<VerificationQueryParams> verificationQueryParams)
        {
            List<ContactVerificationResponse> verificationResponseList = new List<ContactVerificationResponse>();
            try
            {
                foreach (var verificationQueryParam in verificationQueryParams)
                {
                    ContactVerificationResponse contactVerificationResponse = new ContactVerificationResponse();
                    VerificationResponse verificationResponse = new VerificationResponse();
                    try
                    {
                        EAPIResultModel<IEnumerable<VerificationResponse>> eAPIResultModel
                            = AtiVerificationApiHelper.AccessApi(sessionUserId).VerifyAddressAndEmail(verificationQueryParam);

                        if (eAPIResultModel != null && eAPIResultModel.Success)
                        {
                            verificationResponse = eAPIResultModel.Result.Single.FirstOrDefault();
                            if (verificationResponse != null)
                            {
                                contactVerificationResponse.Success = eAPIResultModel.Success;
                                contactVerificationResponse.VerificationResponse = verificationResponse;
                            }
                        }
                        else if (eAPIResultModel != null && !eAPIResultModel.Success)
                        {
                            contactVerificationResponse.ErrorCode = eAPIResultModel.HttpStatusForResponse;
                            var eapiError = eAPIResultModel.Errors.FirstOrDefault();
                            if (eapiError != null)
                            {
                                contactVerificationResponse.ErrorMessage = string.IsNullOrWhiteSpace(eapiError.Message) ? Constants.ContactVerificationConstant.API_ERROR_GENERIC_MSSAGE : eapiError.Message;
                            }
                            verificationResponse.RefrenceNumber = verificationQueryParam.ReferenceNumber;
                            contactVerificationResponse.VerificationResponse = verificationResponse;
                        }
                        else
                        {
                            contactVerificationResponse.VerificationResponse.RefrenceNumber = verificationQueryParam.ReferenceNumber;
                            contactVerificationResponse.ErrorMessage = Constants.ContactVerificationConstant.API_ERROR_GENERIC_MSSAGE;
                            contactVerificationResponse.ErrorCode = Constants.ContactVerificationConstant.API_ERROR_GENERIC_CODE;
                        }
                        verificationResponseList.Add(contactVerificationResponse);
                    }
                    catch (Exception ex)
                    {
                        if (verificationResponse != null)
                        {
                            verificationResponse.RefrenceNumber = verificationQueryParam.ReferenceNumber;
                            contactVerificationResponse.VerificationResponse = verificationResponse;
                        }
                        contactVerificationResponse.ErrorMessage = Constants.ContactVerificationConstant.API_ERROR_GENERIC_MSSAGE;
                        contactVerificationResponse.ErrorCode = Constants.ContactVerificationConstant.API_ERROR_GENERIC_CODE;
                        verificationResponseList.Add(contactVerificationResponse);

                        ErrorLogInfo objErr = new ErrorLogInfo
                        {
                            Active = true,
                            LogDate = DateTime.Now,
                            LogMessage = ex.ToString(),
                            LogType = reflection.MethodBase.GetCurrentMethod().Name,
                            SourceType = SOURCETYPE
                        };
                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return verificationResponseList;
        }

        [OperationBehavior]
        public List<ContactVerificationStatus> GetContactVerificationStatus()
        {
            List<ContactVerificationStatus> output = new List<ContactVerificationStatus>();
            try
            {
                output = ATILoyaltyLiteDataAccess.GetContactVerificationStatus();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return output;
        }

        public bool AddPlayersToGroup(int groupMasterId, List<GroupsAndRewards.Patron> patrons, out string message, long sessionUserId, string source = "")
        {
            bool result = false;
            message = string.Empty;
            try
            {
                RestApiHelper restApiAccessLayer = AtiBackendApiHelper.AccessApi(sessionUserId);
                result = restApiAccessLayer.AddPlayersToGroup(groupMasterId, patrons, out message, source);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        public bool DeletePlayerFromGroup(int groupMasterId, string playerIds, long sessionUserId, out string errorMessage, string source = "")
        {
            bool result = false;
            errorMessage = string.Empty;
            try
            {
                RestApiHelper restApiAccessLayer = AtiBackendApiHelper.AccessApi(sessionUserId);
                result = restApiAccessLayer.DeletePlayerFromGroup(groupMasterId, playerIds, out errorMessage, source);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        public long PostPublisherMessage(GroupBenefitsAssignmentRemovalRequest data, string routingKey, string messageType, long sessionUserId)
        {
            long result = 0;
            try
            {
                RestApiHelper restApiAccessLayer = AtiBackendApiHelper.AccessApi(sessionUserId);
                result = restApiAccessLayer.PostPublisherMessage(data, routingKey, messageType);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        public List<Group> GetGroups(GroupFilter groupFilter, long sessionUserId)
        {
            List<Group> result = null;
            try
            {
                RestApiHelper restApiAccessLayer = AtiBackendApiHelper.AccessApi(sessionUserId);
                result = restApiAccessLayer.GetGroups(groupFilter).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        public List<GroupType> GetGroupTypes(GroupTypeFilter groupTypeFilter, long sessionUserId)
        {
            List<GroupType> result = null;
            try
            {
                RestApiHelper restApiAccessLayer = AtiBackendApiHelper.AccessApi(sessionUserId);
                result = restApiAccessLayer.GetGroupTypes(groupTypeFilter).ToList();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return result;
        }

        public PlayerValid IsPlayerValid(long? PlayerId, string UniversalPlayerId)
        {
            PlayerValid validResult = null;
            try
            {
                validResult = _playerManager.IsPlayerValid(PlayerId, UniversalPlayerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return validResult;
        }
        [OperationBehavior]
        (long, decimal) IATILoyaltyLiteService.GetTransactionToVoid(long? GroupTransactionID, long? EBTransactionID)
        {
            long output = 0;
            decimal amount = 0;

            try
            {
                (output, amount) = _dataAccessLayer.GetTransactionToVoid(GroupTransactionID, EBTransactionID);
            }
            catch (Exception ex)
            {
                var objErr = new ErrorLogInfo
                {
                    Active = true,
                    LogDate = DateTime.Now,
                    LogMessage = ex.ToString(),
                    LogType = $"{this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name}",
                    SourceType = SOURCETYPE
                };
                _dataAccessLayer.LogError(objErr);
            }
            return (output, amount);
        }

        public List<BucketBalanceExpiration> GetBucketBalanceExpirationByPlayerId(long playerId)
        {
            List<BucketBalanceExpiration> objInfo = new List<BucketBalanceExpiration>();

            try
            {
                objInfo = _dataAccessLayer.GetBucketBalanceExpirationByPlayerId(playerId);
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.ToString();
                objErr.LogType = reflection.MethodBase.GetCurrentMethod().Name;
                objErr.SourceType = SOURCETYPE;
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return objInfo;            
        }

        #endregion
    }
}

