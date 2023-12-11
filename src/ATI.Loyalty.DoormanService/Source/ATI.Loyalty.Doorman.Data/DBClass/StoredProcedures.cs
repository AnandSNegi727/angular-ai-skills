//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Transactions;
//using ATI.Loyalty.Doorman.Common.Entity;
////using SubSonic.Schema;

//namespace ATI.Loyalty.Doorman.Data123
//{
//    public partial class LoyaltyDoormanDBDB
//    {
//        /// <summary>
//        /// The propertyid parameter
//        /// </summary>
//        private const string PROPERTYID_PARAM = "@PropertyID";
//        /// <summary>
//        /// The userid
//        /// </summary>
//        private const string USERID = "@userId";

//        /// <summary>
//        /// The applicationname parameter
//        /// </summary>
//        private const string APPLICATIONNAME_PARAM = "@applicationName";
//        /// <summary>
//        /// The result parameter
//        /// </summary>
//        private const string RESULT_PARAM = "@result";
//        /// <summary>
//        /// The ipaddress parameter
//        /// </summary>
//        private const string IPADDRESS_PARAM = "@ipAddress";
//        /// <summary>
//        /// The islogout parameter
//        /// </summary>
//        private const string ISLOGOUT_PARAM = "@IsLogoff";
//        /// <summary>
//        /// The overridelog insert proc
//        /// </summary>
//        private const string OVERRIDELOG_INSERT_PROC = "dbo.USP_UC_L_OverrideLog_LoginResult";

//        /// <summary>
//        /// Add or Update User Login
//        /// </summary>
//        private const string USERLOGIN_MGR = "dbo.usp_UC_X_UserLogin_Mrg";

//        /// <summary>
//        /// Usps the uc u ad domains get all.
//        /// </summary>
//        /// <returns></returns>
//        public List<Domain> USP_UC_U_ADDomains_GetAll()
//        {
//            StoredProcedure sp = new StoredProcedure("dbo.USP_UC_U_ADDomains_GetAll", this.Provider);
//            return sp.ExecuteTypedList<Domain>();
//        }

//        /// <summary>
//        /// Gets the properties.
//        /// </summary>
//        /// <param name="CorpProp">The corp property.</param>
//        /// <returns></returns>
//        public List<UC_X_Property> GetProperties(string CorpProp = null)
//        {
//            //_repositoryHelper
//            StoredProcedure sp = new StoredProcedure("dbo.usp_UC_X_Property_GetAll", this.Provider);

//            sp.Command.AddParameter("CorpProp", CorpProp, DbType.AnsiString);
//            var reader = sp.ExecuteReader();
//            List<UC_X_Property> propertyList = new List<UC_X_Property>();
//            while (reader.Read())
//            {
//                UC_X_Property data = new UC_X_Property();

//                data.PropertyID = reader.IsDBNull(0) ? 0 : reader.GetInt64(0);
//                data.PropertyName = reader.IsDBNull(1) ? "" : reader.GetString(1);
//                data.CorpProp = reader.IsDBNull(5) ? "" : reader.GetString(5);

//                propertyList.Add(data);
//            }

//            return propertyList;
//        }

//        /// <summary>
//        /// Usps the uc x configuration detail get by configuration detail code.
//        /// </summary>
//        /// <param name="ConfigCode">The configuration code.</param>
//        /// <param name="ConfigDetailCode">The configuration detail code.</param>
//        /// <returns></returns>
//        public UC_X_ConfigDetail USP_UC_X_ConfigDetail_GetByConfigDetailCode(string ConfigCode = null, string ConfigDetailCode = null)
//        {
//            StoredProcedure sp = new StoredProcedure("dbo.USP_UC_X_ConfigDetail_GetByConfigDetailCode", this.Provider);

//            sp.Command.AddParameter("ConfigCode", ConfigCode, DbType.AnsiString);
//            sp.Command.AddParameter("ConfigDetailValue1", ConfigDetailCode, DbType.AnsiString);

//            var tempList = sp.ExecuteTypedList<UC_X_ConfigDetail>();
//            if (tempList.Count > 0)
//                return tempList[0];
//            else
//                return null;

//        }

//        /// <summary>
//        /// Usps the uc x configuration get.
//        /// </summary>
//        /// <param name="ConfigID">The configuration identifier.</param>
//        /// <param name="ConfigCode">The configuration code.</param>
//        /// <param name="ConfigDescription">The configuration description.</param>
//        /// <param name="ConfigValue1">The configuration value1.</param>
//        /// <param name="ConfigValue2">The configuration value2.</param>
//        /// <param name="GroupFlag">The group flag.</param>
//        /// <param name="GroupDictionary">The group dictionary.</param>
//        /// <param name="UpdatedDate">The updated date.</param>
//        /// <param name="UpdatedBy">The updated by.</param>
//        /// <returns></returns>
//        public UC_X_Config USP_UC_X_Config_Get(long? ConfigID = null, string ConfigCode = null, string ConfigDescription = null, string ConfigValue1 = null, string ConfigValue2 = null, bool? GroupFlag = null, string GroupDictionary = null, DateTime? UpdatedDate = null, string UpdatedBy = null)
//        {
//            StoredProcedure sp = new StoredProcedure("dbo.USP_UC_X_Config_Get", this.Provider);
//            sp.Command.AddParameter("ConfigID", ConfigID, DbType.Int64);
//            sp.Command.AddParameter("ConfigCode", ConfigCode, DbType.AnsiString);
//            sp.Command.AddParameter("ConfigDescription", ConfigDescription, DbType.AnsiString);
//            sp.Command.AddParameter("ConfigValue1", ConfigValue1, DbType.AnsiString);
//            sp.Command.AddParameter("ConfigValue2", ConfigValue2, DbType.AnsiString);
//            sp.Command.AddParameter("GroupFlag", GroupFlag, DbType.Boolean);
//            sp.Command.AddParameter("GroupDictionary", GroupDictionary, DbType.AnsiString);
//            sp.Command.AddParameter("UpdatedDate", UpdatedDate, DbType.DateTime);
//            sp.Command.AddParameter("UpdatedBy", UpdatedBy, DbType.AnsiString);

//            var tempList = sp.ExecuteTypedList<UC_X_Config>();
//            if (tempList.Count > 0)
//                return tempList[0];
//            else
//                return null;

//        }

//        /// <summary>
//        /// Usps the uc x configuration property detail get all by configuration code.
//        /// </summary>
//        /// <param name="ConfigID">The configuration identifier.</param>
//        /// <param name="PropertyID">The property identifier.</param>
//        /// <param name="ConfigPropDetailId">The configuration property detail identifier.</param>
//        /// <returns></returns>
//        public List<UC_X_ConfigPropDetail> USP_UC_X_ConfigPropDetail_GetAllByConfigCode(long? ConfigID = null, long? PropertyID = null, long? ConfigPropDetailId = null)
//        {
//            List<UC_X_ConfigPropDetail> list = new List<UC_X_ConfigPropDetail>();

//            StoredProcedure sp = new StoredProcedure("dbo.USP_UC_X_ConfigPropDetail_GetAllByConfigCode", this.Provider);
//            sp.Command.AddParameter("ConfigId", ConfigID, DbType.Int64);
//            sp.Command.AddParameter("PropertyId", PropertyID, DbType.Int64);
//            sp.Command.AddParameter("ConfigPropDetailId", ConfigPropDetailId, DbType.Int64);

//            var reader = sp.ExecuteReader();

//            while (reader.Read())
//            {
//                UC_X_ConfigPropDetail data = new UC_X_ConfigPropDetail();

//                data.ID = reader.IsDBNull(0) ? 0 : reader.GetInt64(0);
//                data.ConfigID = reader.IsDBNull(1) ? 0 : reader.GetInt64(1);
//                data.PropertyID = reader.IsDBNull(2) ? 0 : reader.GetInt64(2);
//                data.ConfigValue1 = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
//                data.ConfigValue2 = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);
//                data.ConfigValue3 = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
//                data.Active = reader.IsDBNull(13) ? false : reader.GetBoolean(13);

//                list.Add(data);
//            }

//            return list;
//        }

//        /// <summary>
//        /// Usps the uc pl lookup Doorman player.
//        /// </summary>
//        /// <param name="UniversalID">The universal identifier.</param>
//        /// <param name="propertyID">The property identifier.</param>
//        /// <param name="doormanID">The Doorman identifier.</param>
//        /// <returns></returns>
//        public PlayerInfoResponse usp_UC_PL_LookupDoormanPlayer(string UniversalID = null, long? propertyID = null, long? doormanID = null, bool hasDapOverridePermission = false)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_LookupLoungePlayer", this.Provider);
//            sp.Command.AddParameter("UniversalID", UniversalID, DbType.AnsiString);
//            sp.Command.AddParameter("PropertyID", propertyID, DbType.Int64);
//            sp.Command.AddParameter("LoungeID", doormanID, DbType.Int64);
//            sp.Command.AddParameter("IsDapOverrideGranted", hasDapOverridePermission, DbType.Boolean);

//            var tempList = sp.ExecuteTypedList<PlayerInfoResponse>();
//            if (tempList.Count > 0)
//                return tempList[0];
//            else
//                return null;

//        }

//        /// <summary>
//        /// Usps the uc pl lookup Doorman guest player.
//        /// </summary>
//        /// <param name="PrimaryUniversalID">The primary universal identifier.</param>
//        /// <param name="GuestUniversalID">The guest universal identifier.</param>
//        /// <param name="doormanID">The Doorman identifier.</param>
//        /// <returns></returns>
//        public PlayerInfoResponse usp_UC_PL_LookupDoormanGuestPlayer(string PrimaryUniversalID = null, string GuestUniversalID = null, long? doormanID = null)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_LookupLoungeGuestPlayer", this.Provider);
//            sp.Command.AddParameter("GuestUniversalID", GuestUniversalID, DbType.AnsiString);
//            var tempList = sp.ExecuteTypedList<PlayerInfoResponse>();
//            if (tempList.Count > 0)
//                return tempList[0];
//            else
//                return null;

//        }

//        /// <summary>
//        /// Usps the uc pl Doorman redemption insert.
//        /// </summary>
//        /// <param name="playerId">The player identifier.</param>
//        /// <param name="userId">The user identifier.</param>
//        /// <param name="doormanId">The Doorman identifier.</param>
//        /// <param name="redemptionType">Type of the redemption.</param>
//        /// <param name="entryAmount">The entry amount.</param>
//        /// <param name="entryCount">The entry count.</param>
//        /// <param name="reasonCodeId">The reason code identifier.</param>
//        /// <param name="comporID">The compor identifier.</param>
//        /// <param name="refID">The reference identifier.</param>
//        /// <param name="hostName">Name of the host.</param>
//        /// <param name="isOverride">The is override.</param>
//        /// <returns></returns>
//        public long usp_UC_PL_DoormanRedemption_Insert(long? playerId = null, string userId = null, long? doormanId = null, int? redemptionType = null, decimal? entryAmount = null, int? entryCount = null, long? reasonCodeId = null, string comporID = null, long? refID = null, String hostName = null, bool? isOverride = null,long? TransactionId=null)
//        {
//            long returnId = 0;
//            using (TransactionScope scope = new TransactionScope())
//            {
//                {
//                    StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_LoungeRedemption_Insert", this.Provider);
//                    sp.Command.AddParameter("playerId", playerId, DbType.Int64);
//                    sp.Command.AddParameter("userId", userId, DbType.String);
//                    sp.Command.AddParameter("loungeId", doormanId, DbType.Int64);
//                    sp.Command.AddParameter("redemptionType", redemptionType, DbType.Int32);
//                    sp.Command.AddParameter("entryAmount", entryAmount, DbType.Decimal);
//                    sp.Command.AddParameter("entryCount", entryCount, DbType.Int32);
//                    sp.Command.AddParameter("reasonCodeId", reasonCodeId, DbType.Int64);
//                    sp.Command.AddParameter("comporID", comporID, DbType.AnsiString);
//                    sp.Command.AddParameter("refID", refID, DbType.Int64);
//                    sp.Command.AddParameter("isoverride", isOverride, DbType.Boolean);
//                    sp.Command.AddParameter("TransactionID", TransactionId, DbType.Int64);
//                    returnId = sp.ExecuteScalar<long>();
//                    scope.Complete();
//                }               
//            }
//            return returnId;
//        } 
//        /// <summary>
//        /// Usps the uc pl Doorman redemption guest insert.
//        /// </summary>
//        /// <param name="redemptionId">The redemption identifier.</param>
//        /// <param name="universalPlayerId">The universal player identifier.</param>
//        /// <returns></returns>
//        public string usp_UC_PL_DoormanRedemptionGuest_Insert(long? redemptionId, string universalPlayerId)
//        {
//            StoredProcedure sp = new StoredProcedure("[LNG].[usp_UC_PL_LoungeRedemptionGuest_Insert]", this.Provider);
//            sp.Command.AddParameter("@RedemptionId", redemptionId, DbType.Int64);
//            sp.Command.AddParameter("@UniversalPlayerId", universalPlayerId, DbType.String);
//            return sp.ExecuteScalar<string>();
//        }

//        /// <summary>
//        /// Usps the uc x get Doorman entry price.
//        /// </summary>
//        /// <param name="doormanID">The Doorman identifier.</param>
//        /// <returns></returns>
//        public long usp_UC_X_GetDoormanEntryPrice(long? doormanID = null)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_X_GetLoungeEntryPrice", this.Provider);
//            sp.Command.AddParameter("LoungeID", doormanID, DbType.Int64);
//            return sp.ExecuteScalar<long>();
//        }


//        /// <summary>
//        /// Usps the uc x Doorman get.
//        /// </summary>
//        /// <param name="doormanID">The Doorman identifier.</param>
//        /// <param name="PropertyID">The property identifier.</param>
//        /// <returns></returns>
//        public List<DoormanLocation> usp_UC_X_Doorman_Get(long? doormanID = null, long? PropertyID = null)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_X_Lounge_Get", this.Provider);
//            sp.Command.AddParameter("LoungeID", doormanID, DbType.Int64);
//            sp.Command.AddParameter("PropertyID", PropertyID, DbType.Int64);
//            return sp.ExecuteTypedList<DoormanLocation>();
//        }


//        /// <summary>
//        /// Usps the uc x Doorman insert.
//        /// </summary>
//        /// <param name="Name">The name.</param>
//        /// <param name="Description">The description.</param>
//        /// <param name="Active">The active.</param>
//        /// <param name="NonGamingCompPrice">The non gaming comp price.</param>
//        /// <param name="RevenueCenter">The revenue center.</param>
//        /// <param name="CreatedBy">The created by.</param>
//        /// <returns></returns>
//        public long usp_UC_X_Doorman_Insert(string Name = null, string Description = null, bool? Active = null, decimal? NonGamingCompPrice = null, string RevenueCenter = null, string CreatedBy = null)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_X_Lounge_Insert", this.Provider);
//            sp.Command.AddParameter("Name", Name, DbType.String);
//            sp.Command.AddParameter("Description", Description, DbType.String);
//            sp.Command.AddParameter("Active", Active, DbType.Boolean);
//            sp.Command.AddParameter("NonGamingCompPrice", NonGamingCompPrice, DbType.Decimal);
//            sp.Command.AddParameter("RevenueCenter", RevenueCenter, DbType.AnsiString);
//            sp.Command.AddParameter("CreatedBy", CreatedBy, DbType.AnsiString);
//            return sp.ExecuteScalar<long>();
//        }

//        /// <summary>
//        /// Inserts the overriding log.
//        /// </summary>
//        /// <param name="strIPAddress">The string ip address.</param>
//        /// <param name="strComments">The string comments.</param>
//        /// <param name="strSupervisorLogin">The string supervisor login.</param>
//        /// <param name="strLoginUserName">Name of the string login user.</param>
//        /// <param name="strNewValue">The string new value.</param>
//        /// <param name="StrOriginalValue">The string original value.</param>
//        /// <param name="lnPlayerID">The ln player identifier.</param>
//        /// <param name="lnPropertyID">The ln property identifier.</param>
//        /// <param name="StrCreatedBy">The string created by.</param>
//        /// <param name="transactionID">The transaction identifier.</param>
//        /// <param name="reasonID">The reason identifier.</param>
//        /// <param name="passwordUsed">The password used.</param>
//        /// <param name="OverrideTypeId">The override type identifier.</param>
//        /// <returns></returns>
//        public long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
//        string StrOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed, long? OverrideTypeId)
//        {
//            StoredProcedure sp = new StoredProcedure("UC_L_OverrideLog_Ins", this.Provider);
//            sp.Command.AddParameter("@IPAddress", strIPAddress, DbType.String);
//            sp.Command.AddParameter("@Comments", strComments, DbType.String);
//            sp.Command.AddParameter("@SupervisorLogin", strSupervisorLogin, DbType.String);
//            sp.Command.AddParameter("@LoginUserName", strLoginUserName, DbType.String);
//            sp.Command.AddParameter("@NewValue", strNewValue, DbType.String);
//            sp.Command.AddParameter("@OriginalValue", StrOriginalValue, DbType.String);
//            sp.Command.AddParameter("@PlayerId", lnPlayerID, DbType.Int64);
//            sp.Command.AddParameter("@PropertyId", lnPropertyID, DbType.Int64);
//            sp.Command.AddParameter("@OverrideTypeId", OverrideTypeId, DbType.Int64);
//            sp.Command.AddParameter("@CreatedBy", StrCreatedBy, DbType.String);
//            if (transactionID != 0) sp.Command.AddParameter("@TransactionID", transactionID, DbType.Int64);
//            if (reasonID != null) sp.Command.AddParameter("@ReasonID", reasonID, DbType.Int64);
//            if (passwordUsed != null) sp.Command.AddParameter("@PasswordUsed", passwordUsed, DbType.Boolean);
//            return sp.ExecuteScalar<long>();
//        }

//        /// <summary>
//        /// Usps the uc x Doorman update.
//        /// </summary>
//        /// <param name="doormanID">The Doorman identifier.</param>
//        /// <param name="Name">The name.</param>
//        /// <param name="Description">The description.</param>
//        /// <param name="Active">The active.</param>
//        /// <param name="NonGamingCompPrice">The non gaming comp price.</param>
//        /// <param name="RevenueCenter">The revenue center.</param>
//        /// <param name="UpdatedBy">The updated by.</param>
//        /// <returns></returns>
//        public int usp_UC_X_Doorman_Update(long? doormanID = null, string Name = null, string Description = null, bool? Active = null, decimal? NonGamingCompPrice = null, string RevenueCenter = null, string UpdatedBy = null)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_X_Lounge_Update", this.Provider);
//            sp.Command.AddParameter("LoungeID", doormanID, DbType.Int64);
//            sp.Command.AddParameter("Name", Name, DbType.String);
//            sp.Command.AddParameter("Description", Description, DbType.String);
//            sp.Command.AddParameter("Active", Active, DbType.Boolean);
//            sp.Command.AddParameter("NonGamingCompPrice", NonGamingCompPrice, DbType.Decimal);
//            sp.Command.AddParameter("RevenueCenter", RevenueCenter, DbType.AnsiString);
//            sp.Command.AddParameter("UpdatedBy", UpdatedBy, DbType.AnsiString);
//            return sp.ExecuteScalar<int>();
//        }


//        /// <summary>
//        /// Usps the uc x reason code get Doorman.
//        /// </summary>
//        /// <param name="ID">The identifier.</param>
//        /// <returns></returns>
//        public List<DoormanReasonCode> usp_UC_X_ReasonCode_Get_Doorman(long? ID = null)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_X_ReasonCode_Get_Lounge", this.Provider);
//            sp.Command.AddParameter("ID", ID, DbType.Int64);
//            return sp.ExecuteTypedList<DoormanReasonCode>();
//        }

//        /// <summary>
//        /// Usps the uc x application version get.
//        /// </summary>
//        /// <param name="application">The application.</param>
//        /// <returns></returns>
//        public List<ApplicationVersion> usp_UC_X_ApplicationVersion_Get(String application = null)
//        {
//            StoredProcedure sp = new StoredProcedure("dbo.usp_UC_X_ApplicationVersion_Get", this.Provider);
//            sp.Command.AddParameter("Application", application, DbType.String);
//            return sp.ExecuteTypedList<ApplicationVersion>();
//        }

//        /// <summary>
//        /// Usps the uc x property get all.
//        /// </summary>
//        /// <returns></returns>
//        public List<DoormanProperty> usp_uc_x_property_getAll()
//        {
//            List<DoormanProperty> list = new List<DoormanProperty>();

//            StoredProcedure sp = new StoredProcedure("dbo.usp_uc_x_property_getAll", this.Provider);
//            sp.Command.AddParameter("@Active", true, DbType.Boolean);

//            var reader = sp.ExecuteReader();

//            while (reader.Read())
//            {
//                DoormanProperty data = new DoormanProperty();
//                data.PropCode = Convert.ToString(reader["CorpProp"]);
//                list.Add(data);
//            }
//            return list;
//        }

//        /// <summary>
//        /// Usps the uc pl validate Doorman player.
//        /// </summary>
//        /// <param name="doormanId">The Doorman identifier.</param>
//        /// <param name="universalPlayerId">The universal player identifier.</param>
//        /// <returns></returns>
//        public ValidateResponse usp_UC_PL_ValidateDoormanPlayer(long doormanId, string universalPlayerId)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_ValidateLoungePlayer", this.Provider);
//            sp.Command.AddParameter("LoungeID", doormanId, DbType.Int64);
//            sp.Command.AddParameter("UniversalPlayerID", universalPlayerId, DbType.AnsiString);

//            var tempList = sp.ExecuteTypedList<ValidateResponse>();
//            if (tempList.Count > 0)
//                return tempList[0];
//            else
//                return null;
//        }

//        /// <summary>
//        /// Usps the uc pl non play trips get.
//        /// </summary>
//        /// <param name="universalPlayerId">The universal player identifier.</param>
//        /// <param name="doormanId">The Doorman identifier.</param>
//        /// <returns></returns>
//        public List<PlayerTrip> usp_UC_PL_NonPlayTrips_Get(string universalPlayerId, long? doormanId)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_NonPlayTrips_Get", this.Provider);
//            sp.Command.AddParameter("UniversalPlayerID", universalPlayerId, DbType.AnsiString);
//            sp.Command.AddParameter("LoungeId", doormanId, DbType.Int64);
//            return sp.ExecuteTypedList<PlayerTrip>();

//        }

//        /// <summary>
//        /// Usps the uc pl trips get.
//        /// </summary>
//        /// <param name="universalPlayerId">The universal player identifier.</param>
//        /// <param name="doormanId">The Doorman identifier.</param>
//        /// <returns></returns>
//        public List<PlayerTrip> usp_UC_PL_Trips_Get(string universalPlayerId, long doormanId)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_Trips_Get", this.Provider);
//            sp.Command.AddParameter("UniversalPlayerID", universalPlayerId, DbType.AnsiString);
//            sp.Command.AddParameter("LoungeID", doormanId, DbType.Int64);
//            return sp.ExecuteTypedList<PlayerTrip>();

//        }

//        /// <summary>
//        /// Usps the uc pl non play trip void.
//        /// </summary>
//        /// <param name="TripNumber">The trip number.</param>
//        /// <returns></returns>
//        public bool usp_UC_PL_NonPlayTrip_Void(long TripNumber, long? TransactionId = null)
//        {          
//            using (TransactionScope scope = new TransactionScope())
//            {
//                StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_NonPlayTrip_Void", this.Provider);
//                sp.Command.AddParameter("TripNumber", TripNumber, DbType.Int64);
//                if (TransactionId == null || TransactionId==0)
//                {
//                    sp.Command.AddParameter("TransactionID", DBNull.Value, DbType.Int64);
//                }
//                else
//                {
//                    sp.Command.AddParameter("TransactionID", TransactionId, DbType.Int64);
//                }
               
//                sp.Execute();
//                scope.Complete();               
//            }
//            return true;
//        }

//        /// <summary>
//        /// Usps the uc pl denied Doorman trip ins.
//        /// </summary>
//        /// <param name="doormanId">The Doorman identifier.</param>
//        /// <param name="PlayerId">The player identifier.</param>
//        /// <param name="Reason">The reason.</param>
//        /// <param name="CreatedBy">The created by.</param>
//        /// <returns></returns>
//        public bool usp_UC_PL_DeniedDoormanTrip_Ins(long? doormanId = null, long? PlayerId = null, string Reason = null, string CreatedBy = null)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_DeniedLoungeTrip_Ins", this.Provider);
//            sp.Command.AddParameter("LoungeId", doormanId, DbType.Int64);
//            sp.Command.AddParameter("PlayerId", PlayerId, DbType.Int64);
//            sp.Command.AddParameter("Reason", Reason, DbType.String);
//            sp.Command.AddParameter("CreatedBy", CreatedBy, DbType.String);

//            return sp.ExecuteScalar<bool>();
//        }

//        /// <summary>
//        /// Usps the uc pl entries redeemed get.
//        /// </summary>
//        /// <param name="doormanId">The Doorman identifier.</param>
//        /// <param name="PlayerId">The player identifier.</param>
//        /// <returns></returns>
//        public int usp_UC_PL_EntriesRedeemed_Get(long? doormanId, long? PlayerId)
//        {
//            StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_EntriesRedeemed_Get", this.Provider);
//            sp.Command.AddParameter("LoungeId", doormanId, DbType.Int64);
//            sp.Command.AddParameter("PlayerId", PlayerId, DbType.Int64);

//            return sp.ExecuteScalar<int>();
//        }

//        /// <summary>
//        /// Usps the uc x override type get all.
//        /// </summary>
//        /// <param name="overrideTypeId">The override type identifier.</param>
//        /// <returns></returns>
//        public OverrideInfo usp_UC_X_OverrideType_GetAll(long overrideTypeId)
//        {
//            OverrideInfo data = new OverrideInfo();

//            StoredProcedure sp = new StoredProcedure("dbo.usp_UC_X_OverrideType_GetAll", this.Provider);
//            sp.Command.AddParameter("OverrideTypeId", overrideTypeId, DbType.Int64);

//            var reader = sp.ExecuteReader();

//            while (reader.Read())
//            {
//                if (reader["OverrideType"].ToString().Contains("Lounge Access"))
//                {
//                    data.RequireComment = Convert.ToBoolean(reader["RequireComment"]);
//                    data.ShowComment = Convert.ToBoolean(reader["ShowComment"]);
//                    data.ShowReasonCode = Convert.ToBoolean(reader["ShowReason"]);
//                    data.RequireReasonCode = Convert.ToBoolean(reader["RequireReason"]);
//                    data.ShowPassword = Convert.ToBoolean(reader["ShowPassword"]);
//                    data.RequirePassword = Convert.ToBoolean(reader["RequirePassword"]);

//                    //  return data;
//                }

//            }
//            return data;
//        }

//        /// <summary>
//        /// Usps the uc l override log login result.
//        /// </summary>
//        /// <param name="userId">The user identifier.</param>
//        /// <param name="applicationName">Name of the application.</param>
//        /// <param name="result">The result.</param>
//        /// <param name="propertyId">The property identifier.</param>
//        /// <param name="ipAddress">The ip address.</param>
//        /// <param name="isLogoff">if set to <c>true</c> [is logoff].</param>
//        public void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
//        {
//            StoredProcedure sp = new StoredProcedure(OVERRIDELOG_INSERT_PROC, this.Provider);
//            sp.Command.AddParameter(USERID, userId, DbType.String);
//            sp.Command.AddParameter(APPLICATIONNAME_PARAM, applicationName, DbType.String);
//            sp.Command.AddParameter(RESULT_PARAM, result, DbType.String);
//            sp.Command.AddParameter(PROPERTYID_PARAM, propertyId, DbType.Int64);
//            sp.Command.AddParameter(IPADDRESS_PARAM, ipAddress, DbType.String);
//            sp.Command.AddParameter(ISLOGOUT_PARAM, isLogoff, DbType.Boolean);
//            sp.Execute();

//        }

//        /// <summary>
//        /// Add or Update AD user login into the Loyaltycore DB uc_x_login
//        /// </summary>
//        /// <param name="domain"></param>
//        /// <param name="user"></param>
//        public void AddUpdateUserLogin(string domain, string user)
//        {
//            StoredProcedure sp = new StoredProcedure(USERLOGIN_MGR, this.Provider);
//            sp.Command.AddParameter("@Domain", domain, DbType.String);
//            sp.Command.AddParameter("@UserName", user, DbType.String);
//            sp.Command.AddParameter("@LastUpdatedUTCDateTime", DateTime.UtcNow, DbType.DateTime2);

//            sp.Command.AddParameter("@AccountLocked", false, DbType.Boolean);
//            sp.Command.AddParameter("@AccountDisabled", false, DbType.Boolean);

//            sp.Execute();
//        }

//        public DataSet getActiveDirectoryGroups()
//        {
//            DataSet dsADGroup = new DataSet();
//            StoredProcedure sp = new StoredProcedure("dbo.USP_UC_U_ADGroup_Get", this.Provider);
//            dsADGroup = sp.ExecuteDataSet();
//            return dsADGroup;
//        }

//        /// <summary>
//        /// Get user login details
//        /// </summary>
//        /// <returns></returns>
//        public DataSet GetLoginDetails(string domain, string userName)
//        {
//            StoredProcedure sp = new StoredProcedure("dbo.usp_UC_X_UserLogin_Sel", this.Provider);
//            sp.Command.AddParameter("@Domain", domain, DbType.String);
//            sp.Command.AddParameter("@UserName", userName, DbType.String);
//            DataSet ds = sp.ExecuteDataSet();
//            return ds;
//        }
//    }
//}
