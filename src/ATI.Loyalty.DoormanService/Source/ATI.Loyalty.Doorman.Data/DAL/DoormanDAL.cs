using System;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using ATI.Loyalty.Doorman.Common.Entity;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;
using ATI.Loyalty.Common.Data2.Helper;
using Dapper;
using System.Linq;
using Data2Config = ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Shared;
using Microsoft.Data.SqlClient;
using ATI.Loyalty.Doorman.Common.Enums;

namespace ATI.Loyalty.Doorman.Data.DAL
{
    public class DoormanDAL : IDoormanDAL
    {
        IRepositoryHelper _repositoryHelper = null;
        Data2Config.IConfig _config = null;
        public DoormanDAL()
        {
            _repositoryHelper = ContainerUnity.Resolve<IRepositoryHelper>();
            _config = ContainerUnity.Resolve<Data2Config.IConfig>();
        }
        #region constants
        /// <summary>
        /// The propertyid parameter
        /// </summary>
        private const string PROPERTYID_PARAM = "@PropertyID";
        /// <summary>
        /// The userid
        /// </summary>
        private const string USERID = "@userId";

        /// <summary>
        /// The applicationname parameter
        /// </summary>
        private const string APPLICATIONNAME_PARAM = "@applicationName";
        /// <summary>
        /// The result parameter
        /// </summary>
        private const string RESULT_PARAM = "@result";
        /// <summary>
        /// The ipaddress parameter
        /// </summary>
        private const string IPADDRESS_PARAM = "@ipAddress";
        /// <summary>
        /// The islogout parameter
        /// </summary>
        private const string ISLOGOUT_PARAM = "@IsLogoff";
        /// <summary>
        /// The overridelog insert proc
        /// </summary>
        private const string OVERRIDELOG_INSERT_PROC = "dbo.USP_UC_L_OverrideLog_LoginResult";

        /// <summary>
        /// Add or Update User Login
        /// </summary>
        private const string USERLOGIN_MGR = "dbo.usp_UC_X_UserLogin_Mrg";

        public string ConnectionString => _repositoryHelper.DbConnectionString;

        #endregion
        /// <summary>
        /// Usps the uc u ad domains get all.
        /// </summary>
        /// <returns></returns>
        public List<Domain> USP_UC_U_ADDomains_GetAll()
        {
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                return _repositoryHelper.Query<Domain>(connection, "dbo.USP_UC_U_ADDomains_GetAll").ToList();
            }
        }

        /// <summary>
        /// Gets the properties.
        /// </summary>
        /// <param name="CorpProp">The corp property.</param>
        /// <returns></returns>
        public List<Common.Entity.UC_X_Property> GetProperties(string CorpProp = null)
        {
           return _config.usp_UC_X_Property_GetAll(CorpProp: CorpProp).Select(x=> new Common.Entity.UC_X_Property { PropertyID=x.PropertyID, CorpProp= x.CorpProp,PropertyName=x.PropertyName}).ToList();
        }

        /// <summary>
        /// Usps the uc x configuration detail get by configuration detail code.
        /// </summary>
        /// <param name="ConfigCode">The configuration code.</param>
        /// <param name="ConfigDetailCode">The configuration detail code.</param>
        /// <returns></returns>
        public UC_X_ConfigDetail USP_UC_X_ConfigDetail_GetByConfigDetailCode(string ConfigCode = null, string ConfigDetailCode = null)
        {
            UC_X_ConfigDetail uc_X_ConfigDetail = null;
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@ConfigCode", dbType: DbType.String, direction: ParameterDirection.Input, value: ConfigCode);
            dynamicParameters.Add("@ConfigDetailValue1", dbType: DbType.String, direction: ParameterDirection.Input, value: ConfigDetailCode);

            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                uc_X_ConfigDetail = _repositoryHelper.QueryFirst<UC_X_ConfigDetail>(connection, "dbo.USP_UC_X_ConfigDetail_GetByConfigDetailCode", dynamicParameters, commandType: CommandType.StoredProcedure);
            }
            return uc_X_ConfigDetail;
        }

        /// <summary>
        /// Usps the uc x configuration get.
        /// </summary>
        /// <param name="ConfigID">The configuration identifier.</param>
        /// <param name="ConfigCode">The configuration code.</param>
        /// <param name="ConfigDescription">The configuration description.</param>
        /// <param name="ConfigValue1">The configuration value1.</param>
        /// <param name="ConfigValue2">The configuration value2.</param>
        /// <param name="GroupFlag">The group flag.</param>
        /// <param name="GroupDictionary">The group dictionary.</param>
        /// <param name="UpdatedDate">The updated date.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public UC_X_Config USP_UC_X_Config_Get(long? ConfigID = null, string ConfigCode = null, string ConfigDescription = null, string ConfigValue1 = null, string ConfigValue2 = null, bool? GroupFlag = null, string GroupDictionary = null, DateTime? UpdatedDate = null, string UpdatedBy = null)
        {
            UC_X_Config config = null;
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("ConfigID", ConfigID, DbType.Int64);
            dynamicParameters.Add("ConfigCode", ConfigCode, DbType.AnsiString);
            dynamicParameters.Add("ConfigDescription", ConfigDescription, DbType.AnsiString);
            dynamicParameters.Add("ConfigValue1", ConfigValue1, DbType.AnsiString);
            dynamicParameters.Add("ConfigValue2", ConfigValue2, DbType.AnsiString);
            dynamicParameters.Add("GroupFlag", GroupFlag, DbType.Boolean);
            dynamicParameters.Add("GroupDictionary", GroupDictionary, DbType.AnsiString);
            dynamicParameters.Add("UpdatedDate", UpdatedDate, DbType.DateTime);
            dynamicParameters.Add("UpdatedBy", UpdatedBy, DbType.AnsiString);

            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                config = _repositoryHelper.QueryFirst<UC_X_Config>(connection, "dbo.USP_UC_X_Config_Get", dynamicParameters, commandType: CommandType.StoredProcedure);
            }
            return config;
        }

        /// <summary>
        /// Usps the uc x configuration property detail get all by configuration code.
        /// </summary>
        /// <param name="ConfigID">The configuration identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="ConfigPropDetailId">The configuration property detail identifier.</param>
        /// <returns></returns>
        public List<Common.Entity.UC_X_ConfigPropDetail> USP_UC_X_ConfigPropDetail_GetAllByConfigCode(long? ConfigID = null, long? PropertyID = null, long? ConfigPropDetailId = null)
        {
            List<Common.Entity.UC_X_ConfigPropDetail> lstConfigPropDetails = new List<Common.Entity.UC_X_ConfigPropDetail>();

            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("ConfigId", ConfigID, DbType.Int64);
            dynamicParameters.Add("PropertyId", PropertyID, DbType.Int64);
            dynamicParameters.Add("ConfigPropDetailId", ConfigPropDetailId, DbType.Int64);

            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {

                using (var reader = connection.ExecuteReader("dbo.USP_UC_X_ConfigPropDetail_GetAllByConfigCode",
                    dynamicParameters, commandType: CommandType.StoredProcedure))
                {
                    while (reader.Read())
                    {
                        Common.Entity.UC_X_ConfigPropDetail data = new Common.Entity.UC_X_ConfigPropDetail();

                        data.ID = reader.IsDBNull(0) ? 0 : reader.GetInt64(0);
                        data.ConfigID = reader.IsDBNull(1) ? 0 : reader.GetInt64(1);
                        data.PropertyID = reader.IsDBNull(2) ? 0 : reader.GetInt64(2);
                        data.ConfigValue1 = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                        data.ConfigValue2 = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);
                        data.ConfigValue3 = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
                        data.Active = reader.IsDBNull(13) ? false : reader.GetBoolean(13);

                        lstConfigPropDetails.Add(data);
                    }
                }
            }
            return lstConfigPropDetails;
        }

        /// <summary>
        /// Usps the uc pl lookup Doorman player.
        /// </summary>
        /// <param name="UniversalID">The universal identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <returns></returns>
        public PlayerInfoResponse usp_UC_PL_LookupDoormanPlayer(string UniversalID, long? propertyID = null, long? doormanID = null, bool hasDapOverridePermission = false)
        {
            PlayerInfoResponse response = null;
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("UniversalID", UniversalID, DbType.AnsiString);
                dynamicParameters.Add("PropertyID", propertyID, DbType.Int64);
                dynamicParameters.Add("LoungeID", doormanID, DbType.Int64);
                dynamicParameters.Add("IsDapOverrideGranted", hasDapOverridePermission, DbType.Boolean);
                response = _repositoryHelper.QueryFirst<PlayerInfoResponse>(connection, "LNG.usp_UC_PL_LookupLoungePlayer",dynamicParameters,commandType:CommandType.StoredProcedure);
            }
            return response;
        }

        /// <summary>
        /// Usps the uc pl lookup Doorman guest player.
        /// </summary>
        /// <param name="PrimaryUniversalID">The primary universal identifier.</param>
        /// <param name="GuestUniversalID">The guest universal identifier.</param>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <returns></returns>
        public PlayerInfoResponse usp_UC_PL_LookupDoormanGuestPlayer(string PrimaryUniversalID = null, string GuestUniversalID = null, long? doormanID = null)
        {
            PlayerInfoResponse response = null;
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("GuestUniversalID", GuestUniversalID, DbType.AnsiString);
                response = _repositoryHelper.QueryFirst<PlayerInfoResponse>(connection, "LNG.usp_UC_PL_LookupLoungeGuestPlayer", dynamicParameters, commandType: CommandType.StoredProcedure);
            }
            return response;
        }

        /// <summary>
        /// Usps the uc pl Doorman redemption insert.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <param name="redemptionType">Type of the redemption.</param>
        /// <param name="entryAmount">The entry amount.</param>
        /// <param name="entryCount">The entry count.</param>
        /// <param name="reasonCodeId">The reason code identifier.</param>
        /// <param name="comporID">The compor identifier.</param>
        /// <param name="refID">The reference identifier.</param>
        /// <param name="hostName">Name of the host.</param>
        /// <param name="isOverride">The is override.</param>
        /// <returns></returns>
        public long usp_UC_PL_DoormanRedemption_Insert(long playerId, string userId, long doormanId, int redemptionType, decimal entryAmount, int entryCount, long? reasonCodeId = null, string comporID = null, long? refID = null, String hostName = null, bool? isOverride = null, long? TransactionId = null)
        {
            long returnId = 0;
            TransactionOptions options = new TransactionOptions
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
            };
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("playerId", playerId, DbType.Int64);
            dynamicParameters.Add("userId", userId, DbType.String);
            dynamicParameters.Add("loungeId", doormanId, DbType.Int64);
            dynamicParameters.Add("redemptionType", redemptionType, DbType.Int32);
            dynamicParameters.Add("entryAmount", entryAmount, DbType.Decimal);
            dynamicParameters.Add("entryCount", entryCount, DbType.Int32);
            dynamicParameters.Add("reasonCodeId", reasonCodeId, DbType.Int64);
            dynamicParameters.Add("comporID", comporID, DbType.AnsiString);
            dynamicParameters.Add("refID", refID, DbType.Int64);
            dynamicParameters.Add("isoverride", isOverride, DbType.Boolean);
            dynamicParameters.Add("TransactionID", TransactionId, DbType.Int64);
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
            {
                using (var connection = _repositoryHelper.CreateDbConnection())
                {
                    returnId = _repositoryHelper.ExecuteScalar<long>(connection, "LNG.usp_UC_PL_LoungeRedemption_Insert", 
                        dynamicParameters, commandType: CommandType.StoredProcedure);
                    scope.Complete();
                }
            }
            return returnId;
        }
        /// <summary>
        /// Usps the uc pl Doorman redemption guest insert.
        /// </summary>
        /// <param name="redemptionId">The redemption identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public string usp_UC_PL_DoormanRedemptionGuest_Insert(long? redemptionId, string universalPlayerId)
        {
            string result = null;
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@RedemptionId", redemptionId, DbType.Int64);
                dynamicParameters.Add("@UniversalPlayerId", universalPlayerId, DbType.String);
                result = _repositoryHelper.ExecuteScalar<string>(connection, "LNG.usp_UC_PL_LoungeRedemptionGuest_Insert", dynamicParameters, commandType: CommandType.StoredProcedure);
            }
            return result;
        }

        /// <summary>
        /// Usps the uc x get Doorman entry price.
        /// </summary>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <returns></returns>
        public long usp_UC_X_GetDoormanEntryPrice(long doormanID)
        {
            long result;
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("LoungeID", doormanID, DbType.Int64);
                result = _repositoryHelper.ExecuteScalar<long>(connection, "LNG.usp_UC_X_GetLoungeEntryPrice", dynamicParameters, commandType: CommandType.StoredProcedure);
            }
            return result;
        }

        /// <summary>
        /// Usps the uc x Doorman get.
        /// </summary>
        /// <param name="doormanID">The Doorman identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public List<DoormanLocation> usp_UC_X_Doorman_Get(long? doormanID = null, long? PropertyID = null)
        {
            List<DoormanLocation> result = null;
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("LoungeID", doormanID, DbType.Int64);
                dynamicParameters.Add("PropertyID", PropertyID, DbType.Int64);
                result = _repositoryHelper.Query<DoormanLocation>(connection, "LNG.usp_UC_X_Lounge_Get", dynamicParameters, commandType: CommandType.StoredProcedure)?.ToList();
            }
            return result;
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
        /// <param name="StrCreatedBy">The string created by.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="passwordUsed">The password used.</param>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
        string StrOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed, long? OverrideTypeId)
        {
            long result = 0;
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@IPAddress", strIPAddress, DbType.String);
            dynamicParameters.Add("@Comments", strComments, DbType.String);
            dynamicParameters.Add("@SupervisorLogin", strSupervisorLogin, DbType.String);
            dynamicParameters.Add("@LoginUserName", strLoginUserName, DbType.String);
            dynamicParameters.Add("@NewValue", strNewValue, DbType.String);
            dynamicParameters.Add("@OriginalValue", StrOriginalValue, DbType.String);
            dynamicParameters.Add("@PlayerId", lnPlayerID, DbType.Int64);
            dynamicParameters.Add("@PropertyId", lnPropertyID, DbType.Int64);
            dynamicParameters.Add("@OverrideTypeId", OverrideTypeId, DbType.Int64);
            dynamicParameters.Add("@CreatedBy", StrCreatedBy, DbType.String);
            if (transactionID != 0)
                dynamicParameters.Add("@TransactionID", transactionID, DbType.Int64);
            if (reasonID != null)
                dynamicParameters.Add("@ReasonID", reasonID, DbType.Int64);
            if (passwordUsed != null)
                dynamicParameters.Add("@PasswordUsed", passwordUsed, DbType.Boolean);
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                result = _repositoryHelper.ExecuteScalar<long>(connection, "UC_L_OverrideLog_Ins", dynamicParameters, commandType: CommandType.StoredProcedure);
            }
                return result;
        }

        /// <summary>
        /// Usps the uc x reason code get Doorman.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        public List<DoormanReasonCode> usp_UC_X_ReasonCode_Get_Doorman(long? ID = null)
        {
            List<DoormanReasonCode> result = null;
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("ID", ID, DbType.Int64);
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                result = _repositoryHelper.Query<DoormanReasonCode>(connection, "LNG.usp_UC_X_ReasonCode_Get_Lounge",
                    dynamicParameters, commandType: CommandType.StoredProcedure)?.ToList();
            }            
            return result;
        }

        /// <summary>
        /// Usps the uc x property get all.
        /// </summary>
        /// <returns></returns>
        public List<DoormanProperty> usp_uc_x_property_getAll()
        {
            List<DoormanProperty> list = new List<DoormanProperty>();
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Active", true, DbType.Boolean);
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                using (var reader = connection.ExecuteReader("dbo.usp_uc_x_property_getAll",
                    dynamicParameters, commandType: CommandType.StoredProcedure))
                {
                    while (reader.Read())
                    {
                        DoormanProperty data = new DoormanProperty();
                        data.PropCode = Convert.ToString(reader["CorpProp"]);
                        list.Add(data);
                    }

                }
            }
            return list;
        }

        /// <summary>
        /// Usps the uc pl validate Doorman player.
        /// </summary>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public ValidateResponse usp_UC_PL_ValidateDoormanPlayer(long doormanId, string universalPlayerId)
        {
            var response = new List<ValidateResponse>();
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("LoungeID", doormanId, DbType.Int64);
            dynamicParameters.Add("UniversalPlayerID", universalPlayerId, DbType.AnsiString);

            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                response = _repositoryHelper.Query<ValidateResponse>(connection,
                    "LNG.usp_UC_PL_ValidateLoungePlayer", dynamicParameters, commandType: CommandType.StoredProcedure)?.ToList();
            }
            if (response != null && response?.Count > 0)
                return response[0];
            else
                return null;
        }

        /// <summary>
        /// Usps the uc pl non play trips get.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <returns></returns>
        public List<PlayerTrip> usp_UC_PL_NonPlayTrips_Get(string universalPlayerId, long doormanId)
        {
            List<PlayerTrip> lstNonPlayTrips = new List<PlayerTrip>();
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("LoungeID", doormanId, DbType.Int64);
            dynamicParameters.Add("UniversalPlayerID", universalPlayerId, DbType.AnsiString);

            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                lstNonPlayTrips = _repositoryHelper.Query<PlayerTrip>(connection,
                    "LNG.usp_UC_PL_NonPlayTrips_Get", dynamicParameters, commandType: CommandType.StoredProcedure)?.ToList();
            }
            return lstNonPlayTrips;
        }

        /// <summary>
        /// Usps the uc pl trips get.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <returns></returns>
        public List<PlayerTrip> usp_UC_PL_Trips_Get(string universalPlayerId, long doormanId)
        {
            List<PlayerTrip> lstPlayTrips = new List<PlayerTrip>();
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("LoungeID", doormanId, DbType.Int64);
            dynamicParameters.Add("UniversalPlayerID", universalPlayerId, DbType.AnsiString);

            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {
                lstPlayTrips = _repositoryHelper.Query<PlayerTrip>(connection,
                    "LNG.usp_UC_PL_Trips_Get", dynamicParameters, commandType: CommandType.StoredProcedure)?.ToList();
            }
            return lstPlayTrips;
        }

        /// <summary>
        /// Usps the uc pl non play trip void.
        /// </summary>
        /// <param name="TripNumber">The trip number.</param>
        /// <returns></returns>
        public bool usp_UC_PL_NonPlayTrip_Void(long TripNumber, long? TransactionId = null)
        {
            bool ret = false;
            TransactionOptions options = new TransactionOptions
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
            };
            DynamicParameters dynamicParameters = new DynamicParameters();
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
            {
                using (var connection = _repositoryHelper.CreateDbConnection())
                {
                    //StoredProcedure sp = new StoredProcedure("LNG.usp_UC_PL_NonPlayTrip_Void", this.Provider);
                    dynamicParameters.Add("TripNumber", TripNumber, DbType.Int64);
                    if (TransactionId == null || TransactionId == 0)
                    {
                        dynamicParameters.Add("TransactionID", DBNull.Value, DbType.Int64);
                    }
                    else
                    {
                        dynamicParameters.Add("TransactionID", TransactionId, DbType.Int64);
                    }
                    _repositoryHelper.Execute(connection, "LNG.usp_UC_PL_NonPlayTrip_Void",
                        dynamicParameters, commandType: CommandType.StoredProcedure);
                    scope.Complete();
                    ret = true;
                }
            }
            return ret;
        }

        /// <summary>
        /// Usps the uc pl denied Doorman trip ins.
        /// </summary>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <param name="Reason">The reason.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public bool usp_UC_PL_DeniedDoormanTrip_Ins(long? doormanId, long? PlayerId, string Reason, string CreatedBy)
        {
            bool ret = false;
            TransactionOptions options = new TransactionOptions
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
            };
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("LoungeId", doormanId, DbType.Int64);
            dynamicParameters.Add("PlayerId", PlayerId, DbType.Int64);
            dynamicParameters.Add("Reason", Reason, DbType.String);
            dynamicParameters.Add("CreatedBy", CreatedBy, DbType.String);
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
            {
                using (var connection = _repositoryHelper.CreateDbConnection())
                {
                    ret = _repositoryHelper.ExecuteScalar<bool>(connection, "LNG.usp_UC_PL_DeniedLoungeTrip_Ins",
                        dynamicParameters, commandType: CommandType.StoredProcedure);
                    scope.Complete();
                }
            }
            return ret;
        }

        /// <summary>
        /// Usps the uc pl entries redeemed get.
        /// </summary>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        public int usp_UC_PL_EntriesRedeemed_Get(long doormanId, long PlayerId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("LoungeId", doormanId, DbType.Int64);
            dynamicParameters.Add("PlayerId", PlayerId, DbType.Int64);
            using (var connection = _repositoryHelper.CreateDbConnection())
            {
                return _repositoryHelper.ExecuteScalar<int>(connection, "LNG.usp_UC_PL_EntriesRedeemed_Get",
                    dynamicParameters, commandType: CommandType.StoredProcedure);
            }
        }

        /// <summary>
        /// Usps the uc x override type get all.
        /// </summary>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public OverrideInfo usp_UC_X_OverrideType_GetAll(long overrideTypeId)
        {
            OverrideInfo data = new OverrideInfo();
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("OverrideTypeId", overrideTypeId, DbType.Int64);
            using (IDbConnection connection = _repositoryHelper.CreateDbConnection())
            {

                using (var reader = connection.ExecuteReader("dbo.usp_UC_X_OverrideType_GetAll",
                    dynamicParameters, commandType: CommandType.StoredProcedure))
                {
                    while (reader.Read())
                    {
                        if (reader["OverrideType"].ToString().Contains("Venue Access"))
                        {
                            data.RequireComment = Convert.ToBoolean(reader["RequireComment"]);
                            data.ShowComment = Convert.ToBoolean(reader["ShowComment"]);
                            data.ShowReasonCode = Convert.ToBoolean(reader["ShowReason"]);
                            data.RequireReasonCode = Convert.ToBoolean(reader["RequireReason"]);
                            data.ShowPassword = Convert.ToBoolean(reader["ShowPassword"]);
                            data.RequirePassword = Convert.ToBoolean(reader["RequirePassword"]);
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Usps the uc l override log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="isLogoff">if set to <c>true</c> [is logoff].</param>
        public void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
        {
            TransactionOptions options = new TransactionOptions
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
            };
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add(USERID, userId, DbType.String);
            dynamicParameters.Add(APPLICATIONNAME_PARAM, applicationName, DbType.String);
            dynamicParameters.Add(RESULT_PARAM, result, DbType.String);
            dynamicParameters.Add(PROPERTYID_PARAM, propertyId, DbType.Int64);
            dynamicParameters.Add(IPADDRESS_PARAM, ipAddress, DbType.String);
            dynamicParameters.Add(ISLOGOUT_PARAM, isLogoff, DbType.Boolean);
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
            {
                using (var connection = _repositoryHelper.CreateDbConnection())
                {
                    _repositoryHelper.Execute(connection, OVERRIDELOG_INSERT_PROC,
                        dynamicParameters, commandType: CommandType.StoredProcedure);
                    scope.Complete();
                }
            }
        }

        /// <summary>
        /// Add or Update AD user login into the Loyaltycore DB uc_x_login
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="user"></param>
        public void AddUpdateUserLogin(string domain, string user)
        {
            TransactionOptions options = new TransactionOptions
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
            };
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Domain", domain, DbType.String);
            dynamicParameters.Add("@UserName", user, DbType.String);
            dynamicParameters.Add("@LastUpdatedUTCDateTime", DateTime.UtcNow, DbType.DateTime2);
            dynamicParameters.Add("@AccountLocked", false, DbType.Boolean);
            dynamicParameters.Add("@AccountDisabled", false, DbType.Boolean);
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
            {
                using (var connection = _repositoryHelper.CreateDbConnection())
                {
                    _repositoryHelper.Execute(connection, USERLOGIN_MGR,
                        dynamicParameters, commandType: CommandType.StoredProcedure);
                    scope.Complete();
                }
            }
        }

        /// <summary>
        /// Gets the active directory groups.
        /// </summary>
        /// <returns></returns>
        public DataSet getActiveDirectoryGroups()
        {
            DataSet dsADGroup = new DataSet();
            using (var connection = new SqlConnection(_repositoryHelper.DbConnectionString))
            {
                SqlCommand sqlCommand = new SqlCommand("dbo.USP_UC_U_ADGroup_Get", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(dsADGroup);
            }
            return dsADGroup;
        }

        /// <summary>
        /// Get user login details
        /// </summary>
        /// <returns></returns>
        public DataSet GetLoginDetails(string domain, string userName)
        {
            DataSet dsLoginDetails = new DataSet();
            using (var connection = new SqlConnection(_repositoryHelper.DbConnectionString))
            {
                SqlCommand sqlCommand = new SqlCommand("dbo.usp_UC_X_UserLogin_Sel", connection);
                sqlCommand.Parameters.AddWithValue("@Domain", domain);
                sqlCommand.Parameters.AddWithValue("@UserName", userName);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(dsLoginDetails);
            }
            return dsLoginDetails;
        }

        /// <summary>
        /// Gets the soft message.
        /// </summary>
        /// <param name="messageType">Type of the message.</param>
        /// <returns></returns>
        public string GetSoftMessage(DoormanMessageType messageType)
        {
            string message = null;

            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("loungeMessageTypeID", messageType, DbType.Int64);
            using (var connection = _repositoryHelper.CreateDbConnection())
            {
                using (var reader = connection.ExecuteReader("LNG.usp_UC_X_LoungeMessageGet",
                 dynamicParameters, commandType: CommandType.StoredProcedure))
                {
                    while (reader.Read())
                    {
                        message = reader["Message"]?.ToString();
                    }
                }
            }
            return message;
        }

        /// <summary>
        /// Gets the doorman list access.
        /// </summary>
        /// <param name="doormanId">The doorman identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        public DoormanListAccess GetDoormanListAccess(long doormanId, String universalPlayerID)
        {
            var access = new DoormanListAccess();
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("loungeId", doormanId, DbType.Int64);
            dynamicParameters.Add("universalPlayerID", universalPlayerID, DbType.String);
            using (var connection = _repositoryHelper.CreateDbConnection())
            {
                using (var reader = connection.ExecuteReader("lng.USP_UC_PL_LoungeListAccessCheck",
                 dynamicParameters, commandType: CommandType.StoredProcedure))
                {
                    while (reader.Read())
                    {
                        access.ListBasedAccess = reader.GetBoolean(0);
                        access.FreeEntryWithListAccess = reader.GetBoolean(1);
                        access.Invited = reader.GetBoolean(2);
                        access.BlackListed = reader.GetBoolean(3); 
                        if (!reader.IsDBNull(4))
                            access.GroupMasterID = reader.GetInt32(4);
                    }
                }
            }
            return access;
        }
    }
}