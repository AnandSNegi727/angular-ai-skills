using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Enums;
using System;
using System.Collections.Generic;
using System.Data;

namespace ATI.Loyalty.Doorman.Data.DAL
{
    public interface IDoormanDAL
    {
        string ConnectionString { get; }
        List<Domain> USP_UC_U_ADDomains_GetAll();
        List<Common.Entity.UC_X_Property> GetProperties(string CorpProp = null);
        UC_X_ConfigDetail USP_UC_X_ConfigDetail_GetByConfigDetailCode(string ConfigCode = null, string ConfigDetailCode = null);
        UC_X_Config USP_UC_X_Config_Get(long? ConfigID = null, string ConfigCode = null, string ConfigDescription = null, string ConfigValue1 = null, string ConfigValue2 = null, bool? GroupFlag = null, string GroupDictionary = null, DateTime? UpdatedDate = null, string UpdatedBy = null);
        List<Common.Entity.UC_X_ConfigPropDetail> USP_UC_X_ConfigPropDetail_GetAllByConfigCode(long? ConfigID = null, long? PropertyID = null, long? ConfigPropDetailId = null);
        PlayerInfoResponse usp_UC_PL_LookupDoormanPlayer(string UniversalID, long? propertyID = null, long? doormanID = null, bool hasDapOverridePermission = false);
        PlayerInfoResponse usp_UC_PL_LookupDoormanGuestPlayer(string PrimaryUniversalID = null, string GuestUniversalID = null, long? doormanID = null);
        long usp_UC_PL_DoormanRedemption_Insert(long playerId, string userId, long doormanId, int redemptionType, decimal entryAmount, int entryCount, long? reasonCodeId = null, string comporID = null, long? refID = null, String hostName = null, bool? isOverride = null, long? TransactionId = null);
        string usp_UC_PL_DoormanRedemptionGuest_Insert(long? redemptionId, string universalPlayerId);
        long usp_UC_X_GetDoormanEntryPrice(long doormanID);
        List<DoormanLocation> usp_UC_X_Doorman_Get(long? doormanID = null, long? PropertyID = null);
        long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
        string StrOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed, long? OverrideTypeId);
        List<DoormanReasonCode> usp_UC_X_ReasonCode_Get_Doorman(long? ID = null);
        List<DoormanProperty> usp_uc_x_property_getAll();
        ValidateResponse usp_UC_PL_ValidateDoormanPlayer(long doormanId, string universalPlayerId);
        List<PlayerTrip> usp_UC_PL_NonPlayTrips_Get(string universalPlayerId, long doormanId);
        List<PlayerTrip> usp_UC_PL_Trips_Get(string universalPlayerId, long doormanId);
        bool usp_UC_PL_NonPlayTrip_Void(long TripNumber, long? TransactionId = null);
        bool usp_UC_PL_DeniedDoormanTrip_Ins(long? doormanId, long? PlayerId, string Reason, string CreatedBy);
        int usp_UC_PL_EntriesRedeemed_Get(long doormanId, long PlayerId);
        OverrideInfo usp_UC_X_OverrideType_GetAll(long overrideTypeId);
        void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false);
        void AddUpdateUserLogin(string domain, string user);
        DataSet getActiveDirectoryGroups();
        DataSet GetLoginDetails(string domain, string userName);
        string GetSoftMessage(DoormanMessageType messageType);
        DoormanListAccess GetDoormanListAccess(long doormanId, String universalPlayerID);
    }
}
