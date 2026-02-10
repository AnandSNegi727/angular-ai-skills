using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Authentication.Factory;
using ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Common.ServiceContract;
using System;
using System.Collections.Generic;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.Doorman.Service
{

    public class DoormanService : IDoormanService
    {
        /// <summary>
        /// The login manager
        /// </summary>
        private ILoginManager _loginManager = null;
        /// <summary>
        /// The player information manager
        /// </summary>
        private IPlayerInfoManager _playerInfoManager = null;
        /// <summary>
        /// The redemption manager
        /// </summary>
        private IRedemptionManager _redemptionManager = null;
        /// <summary>
        /// The logger
        /// </summary>
        private ILogger _logger = null;
        /// <summary>
        /// The configuration
        /// </summary>
        private IConfig _config = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="DoormanService"/> class.
        /// </summary>
        public DoormanService()
        {
            _logger = ContainerUnity.Resolve<ILogger>();
            _config = ContainerUnity.Resolve<IConfig>();
            _loginManager = ContainerUnity.Resolve<ILoginManager>();
            _playerInfoManager = ContainerUnity.Resolve<IPlayerInfoManager>();
            _redemptionManager = ContainerUnity.Resolve<IRedemptionManager>();
            LoggingManager.NewCorrelationId();
        }
        /// <summary>
        /// Gets the application data.
        /// </summary>
        /// <param name="corpProp">The Corp Prop</param>
        /// <returns></returns>
        public ApplicationData GetApplicationData(string corpProp)
        {
            return _config.GetApplicationData(corpProp);
        }

        /// <summary>
        /// Determines whether [is nine digit on].
        /// </summary>
        /// <returns>
        /// <c>true</c> if [is nine digit on]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsNineDigitOn()
        {
            bool result = false;
            if (_config.NineDigitPlayerId)
            {
                result = true;
            }
            return result;
        }

        /// <summary>
        /// Determines whether [is registered client].
        /// </summary>
        /// <returns>
        /// <c>true</c> if [is registered client]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsRegisteredClient()
        {
            return true;
        }

        /// <summary>
        /// Logins the specified user name.
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="Password">The password.</param>
        /// <param name="Domain">The domain.</param>
        /// <param name="LocationID">The location identifier.</param>
        /// <param name="corpProp">The Corp Prop</param>
        /// <param name="IpAddress">The ip address.</param>
        /// <returns></returns>
        public LoginResponse Login(string UserName, string Password, string Domain, long LocationID, string corpProp, int employeeNumber, List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos, string IpAddress = null)
        {
            LoginResponse response = new LoginResponse { Success = false };
            try
            {
                response = _loginManager.Login(UserName, Password, Domain, LocationID, corpProp, employeeNumber, activeDirectoryGroupInfos, IpAddress);
            }
            catch (Exception ex)
            {
                response.Success = false;
                _logger.LogMessage(LogLevel.Error, ex.Message, 0, LocationID);
            }

            return response;
        }

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <param name="LoggedInUser">The logged in user.</param>
        /// <returns></returns>
        public PlayerInfoResponse GetPlayerInfo(string universalPlayerID, long doormanID, string corpProp, string LoggedInUser = null)
        {
            return _playerInfoManager.GetPlayerInfo(universalPlayerID, doormanID, corpProp, LoggedInUser);
        }

        /// <summary>
        /// Gets the guest information.
        /// </summary>
        /// <param name="primaryUPlayerID">The primary u player identifier.</param>
        /// <param name="guestUPlayerID">The guest u player identifier.</param>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <param name="corpProp">The Corp Prop</param>
        /// <returns></returns>
        public PlayerInfoResponse GetGuestInfo(string primaryUPlayerID, string guestUPlayerID, long doormanID, string corpProp)
        {
            return _playerInfoManager.GetGuestInfo(primaryUPlayerID, guestUPlayerID, doormanID, corpProp);
        }

        /// <summary>
        /// Inserts the overriding log.
        /// </summary>
        /// <param name="strIPAddress">The string ip address.</param>
        /// <param name="strComments">The string comments.</param>
        /// <param name="strSupervisorLogin">The string supervisor login.</param>
        /// <param name="strLoginUserName">Name of the string login user.</param>
        /// <param name="strNewValue">The string new value.</param>
        /// <param name="strOriginalValue">The string original value.</param>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <param name="lnPropertyID">The ln property identifier.</param>
        /// <param name="StrCreatedBy">The string created by.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="passwordUsed">The password used.</param>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
        string strOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed, long? overrideTypeId)
        {
            return _playerInfoManager.InsertOverridingLog(strIPAddress, strComments, strSupervisorLogin, strLoginUserName, strNewValue, strOriginalValue, lnPlayerID, lnPropertyID, StrCreatedBy, transactionID, reasonID, passwordUsed, overrideTypeId);
        }

        /// <summary>
        /// Redeems the Doorman entry.
        /// </summary>
        /// <param name="redeemRequest">The redeem request.</param>
        /// <param name="adjustmentRequest">The adjustment request.</param>
        /// <param name="corpProp">The Corp Prop</param>
        /// <returns></returns>
        public RedeemResponse RedeemDoormanEntry(RedeemRequest redeemRequest, AdjustmentRequests adjustmentRequest, string corpProp, List<ActiveDirectoryGroupInfo> groups)
        {
            return _redemptionManager.RedeemDoormanEntry(redeemRequest, adjustmentRequest, corpProp, groups);
        }

        /// <summary>
        /// Gets the type of the o verride.
        /// </summary>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public OverrideInfo GetOVerrideType(long overrideTypeId)
        {
            return _config.GetOVerrideType(overrideTypeId);
        }

        /// <summary>
        /// Voids the trip.
        /// </summary>
        /// <param name="tripNumbers">The trip numbers.</param>
        /// <param name="overrideInfo">The override information.</param>
        /// <returns></returns>
        public bool VoidTrip(List<long> tripNumbers, OverrideLogInfo overrideInfo)
        {
            foreach (long tripNumber in tripNumbers)
            {
                _playerInfoManager.VoidTrip(tripNumber,null);
                _playerInfoManager.InsertOverridingLog(string.Empty, overrideInfo.Comments, overrideInfo.SupervisorLogin, overrideInfo.LoginUserName, overrideInfo.NewValue, overrideInfo.OriginalValue, overrideInfo.PlayerId, overrideInfo.PropertyId, overrideInfo.CreatedBy, tripNumber, overrideInfo.ReasonId, overrideInfo.PasswordUsed, overrideInfo.OverrideTypeId);
            }

            return true;
        }

        /// <summary>
        /// Denies the Doorman trip.
        /// </summary>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="reason">The reason.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        public bool DenyDoormanTrip(long? doormanId, long? playerId, string reason, string createdBy)
        {
            return _playerInfoManager.DenyDoormanTrip(doormanId, playerId, reason, createdBy);
        }
        /// <summary>
        /// Gets AdGroup Id
        /// </summary>
        public long GetAdGroupId()
        {
            long adGroupId = 0;

            return adGroupId;
        }

        /// <summary>
        /// Void the Doorman entry for buckets.
        /// </summary>
        /// <param name="adjustmentRequest">The adjustment request.</param>
        /// <param name="overrideInfo">The override info</param>
        /// <param name="corpProp">The Corp Prop</param>
        /// <returns></returns>
        public bool VoidDoormanEntry(AdjustmentRequests adjustmentRequest, OverrideLogInfo overrideInfo, string corpProp)
        {          
            long? TransactionId = null;
            TransactionId = _redemptionManager.VoidDoormanEntry(adjustmentRequest, corpProp);
            if (!(TransactionId == 0 || TransactionId == null)) {
                _playerInfoManager.VoidTrip(adjustmentRequest.TripNumber, TransactionId);
                _playerInfoManager.InsertOverridingLog(string.Empty, overrideInfo.Comments, overrideInfo.SupervisorLogin, overrideInfo.LoginUserName, overrideInfo.NewValue, overrideInfo.OriginalValue, overrideInfo.PlayerId, overrideInfo.PropertyId, overrideInfo.CreatedBy, adjustmentRequest.TripNumber, overrideInfo.ReasonId, overrideInfo.PasswordUsed, overrideInfo.OverrideTypeId);
            }
            return true;
        }
        /// <summary>
        /// Logs the user login.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="isLogoff">if set to <c>true</c> [is logoff].</param>
        public void LogUserLogin(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
        {
            _logger.LogUserLogin(userId, applicationName, result, propertyId, ipAddress, isLogoff);
        }

        /// <summary>
        /// Get AD Helper object
        /// </summary>
        /// <param name="domain">domain</param>
        /// <param name="corpProp">propcode</param>
        /// <param name="employeeIdAttributeConfigValue">employeeIdAttributeConfigValue</param>
        /// <param name="hostMode">hostMode</param>
        /// <returns></returns>
        public ADSHelper GetActiveDirectorySearcher(string domain, string corpProp, out string employeeIdAttributeConfigValue, out HostMode hostMode)
        {
            ADSHelper adsHelper = null;
            employeeIdAttributeConfigValue = "EmployeeIDAttribute";
            hostMode = _config.HostMode;
            string connectionString = ATI.Loyalty.Common.Container.Unity.Resolve<IRepositoryHelper>().DbConnectionString;
            try
            {
                ADSHelperFactory adsHelperFactory = new ADSHelperFactory(connectionString);
                PermissionListFactory permissionsFactory = new PermissionListFactory(connectionString);
                adsHelper = (ADSHelper)adsHelperFactory.Create(domain);

                SafeData data = new SafeData();
                employeeIdAttributeConfigValue = data.SafeString(_config.GetConfigPropDetailValue(DoormanConstants.EmployeeIDAttributeConfigName, corpProp));
            }
            catch (Exception ex)
            {
                _logger.LogMessage(LogLevel.Error, string.Format("exception in GetActiveDirectorySearcher {0}", ex.ToString()));
                
            }
                                    
            _logger.LogMessage(LogLevel.Info, string.Format("returning ADhelper and employeeIdAttributeConfigValue as {0}", employeeIdAttributeConfigValue));
            return adsHelper;
        }
    }
}
