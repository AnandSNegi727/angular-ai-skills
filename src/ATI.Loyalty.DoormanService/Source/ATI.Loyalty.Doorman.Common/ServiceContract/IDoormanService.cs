using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;
using System.Collections.Generic;
using System.ServiceModel;

namespace ATI.Loyalty.Doorman.Common.ServiceContract
{

    [ServiceContract]
    public interface IDoormanService
    {
        /// <summary>
        /// Determines whether [is registered client].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is registered client]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool IsRegisteredClient();

        /// <summary>
        /// Gets the application data.
        /// </summary>
        /// <param name="corpProp"></param>
        /// <returns></returns>
        [OperationContract]
        ApplicationData GetApplicationData(string corpProp);

        /// <summary>
        /// Determines whether [is nine digit on].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is nine digit on]; otherwise, <c>false</c>.
        /// </returns>
        [OperationContract]
        bool IsNineDigitOn();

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
        [OperationContract]
        LoginResponse Login(string UserName, string Password, string Domain, long LocationID, string corpProp, int employeeNumber, List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos, string IpAddress = null);

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <param name="corpProp">The Corp Prop</param>
        /// <param name="LoggedInUser">The logged in user.</param>
        /// <returns></returns>
        [OperationContract]
        PlayerInfoResponse GetPlayerInfo(string PlayerID, long doormanID, string corpProp, string LoggedInUser = null);

        /// <summary>
        /// Gets the guest information.
        /// </summary>
        /// <param name="primaryUPlayerID">The primary u player identifier.</param>
        /// <param name="guestUPlayerID">The guest u player identifier.</param>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <param name="corpProp">The Corp Prop</param>
        /// <returns></returns>
        [OperationContract]
        PlayerInfoResponse GetGuestInfo(string primaryUPlayerID, string guestUPlayerID, long doormanID, string corpProp);

        /// <summary>
        /// Redeems the Doorman entry.
        /// </summary>
        /// <param name="RedeemRequest">The redeem request.</param>
        /// <param name="adjustmentRequest">The adjustment request.</param>
        /// <param name="corpProp">The Corp Prop</param>
        /// <param name="groups">The AD groups</param>
        /// <returns></returns>
        [OperationContract]
        RedeemResponse RedeemDoormanEntry(RedeemRequest RedeemRequest, AdjustmentRequests adjustmentRequest, string corpProp, List<ActiveDirectoryGroupInfo> groups);


        /// <summary>
        /// Gets the type of the o verride.
        /// </summary>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        OverrideInfo GetOVerrideType(long overrideTypeId);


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
        /// <param name="StrCreatedBy">The string created by.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="passwordUsed">The password used.</param>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        [OperationContract]
        long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin,
            string strLoginUserName, string strNewValue,
            string StrOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID,
            long? reasonID, long? passwordUsed, long? overrideTypeId);


        /// <summary>
        /// Voids the trip.
        /// </summary>
        /// <param name="tripNumber">The trip number.</param>
        /// <param name="overrideInfo">The override information.</param>
        /// <returns></returns>
        [OperationContract]
        bool VoidTrip(List<long> tripNumber, OverrideLogInfo overrideInfo);

        /// <summary>
        /// Denies the Doorman trip.
        /// </summary>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="reason">The reason.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        [OperationContract]
        bool DenyDoormanTrip(long? doormanId, long? playerId, string reason, string createdBy);

        [OperationContract]
        void LogUserLogin(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false);

        /// <summary>
        /// Void Doorman Entry
        /// </summary>
        /// <param name="adjustmentRequest">The adjustment request</param>
        /// <param name="overrideInfo">The override info</param>
        /// <param name="corpProp">The corp prop</param>
        /// <returns></returns>
        [OperationContract]
        bool VoidDoormanEntry(AdjustmentRequests adjustmentRequest, OverrideLogInfo overrideInfo, string corpProp);

        /// <summary>
        ///  Get AD Helper object
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="corpProp"></param>
        /// <param name="employeeIdAttributeConfigValue"></param>
        /// <param name="hostMode">hostMode</param>
        /// <returns></returns>
        [OperationContract]
        ADSHelper GetActiveDirectorySearcher(string domain, string corpProp, out string employeeIdAttributeConfigValue, out HostMode hostMode);
    }
}
