using BUSINESS;
using BUSINESS.Interfaces;
using BUSINESS.SpyderService;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Web;
using System.Xml.Serialization;
using Ati.Buckets.Models.BO;
using ATI.Loyalty.Common.Data.DAL;
using ATI.Loyalty.Common.Shared.Enum;
using System.Linq;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// Class PlayerDAL.
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IPlayerDAL" />
    public class PlayerDAL : IPlayerDAL
    {
        #region Constants

        /// <summary>
        /// The xc CNN string
        /// </summary>
        private const string XCCnnString = "LoyaltyConnString";

        /// <summary>
        /// Constant for Usp_UC_PL_Players_GetAssociatedPlayers
        /// </summary>
        private const string Usp_UC_PL_Players_GetAssociatedPlayers = "usp_UC_PL_Players_GetAssociatedPlayers";

        /// <summary>
        /// The player input table
        /// </summary>
        private const string PlayerInputTable = "@PlayerInputTable";


        #endregion


        #region Member Variables
        /// <summary>
        /// The xc CNN string
        /// </summary>
        private const string DO_NOT_CONTACT_PROCEDURE = "USP_UC_PL_Player_CheckDoNotContactFlag";
        /// <summary>
        /// The parameter player identifier
        /// </summary>
        private const string PARAM_PLAYER_ID = "@PlayerID";
        /// <summary>
        /// The class name
        /// </summary>
        private const string CLASS_NAME = "PlayerDAL";
        /// <summary>
        /// The do not contact method
        /// </summary>
        private const string DO_NOT_CONTACT_METHOD = "PlayerDonotContact";
        /// <summary>
        /// The check temporary player procedure
        /// </summary>
        private const string CHECK_TEMP_PLAYER_PROCEDURE = "USP_UC_PL_CheckTempPlayer";
        /// <summary>
        /// The is temporary player method
        /// </summary>
        private const string IS_TEMP_PLAYER_METHOD = "IsTempPlayer";
        /// <summary>
        /// The player deceased procedure
        /// </summary>
        private const string PLAYER_DECEASED_PROCEDURE = "USP_UC_PL_Player_CheckDeceasedFlag";
        /// <summary>
        /// The player deceased method
        /// </summary>
        private const string PLAYER_DECEASED_METHOD = "PlayerDeceased";
        /// <summary>
        /// The player archived method
        /// </summary>
        private const string PLAYER_ARCHIVED_METHOD = "PlayerArchived";

        /// <summary>
        /// The player archived procedure
        /// </summary>
        private const string PLAYER_ARCHIVED_PROCEDURE = "usp_PlayerLastActivity_sel";

        /// <summary>
        /// The player wallet account procedure
        /// </summary>
        private const string PLAYER_WALLET_ACCOUNT_PROCEDURE = "usp_PlayerWalletFlagValidate_sel";
        /// <summary>
        /// The parameter player wallet
        /// </summary>
        private const string PARAM_PLAYER_WALLET = "WalletFlagValue";

        /// <summary>
        /// The has scheduled tours procedure
        /// </summary>
        private const string HAS_SCHEDULED_TOURS_PROCEDURE = "[BUS].[USP_UC_X_GetScheduledToursByPlayerId]";
        /// <summary>
        /// The has scheduled tour method
        /// </summary>
        private const string HAS_SCHEDULED_TOUR_METHOD = "PlayerScheduledTours";
        /// <summary>
        /// The advance booking available method
        /// </summary>
        private const string ADVANCE_BOOKING_AVAILABLE_METHOD = "fn_IsTripUpcoming";
        /// <summary>
        /// The upcoming trip query
        /// </summary>
        private const string UPCOMING_TRIP_QUERY = "SELECT dbo.fn_IsTripUpcoming(";
        /// <summary>
        /// The comma
        /// </summary>
        private const string COMMA = ",";
        /// <summary>
        /// The closing bracket
        /// </summary>
        private const string CLOSING_BRACKET = ")";
        /// <summary>
        /// The parameter bucket identifier
        /// </summary>
        private const string PARAM_BUCKET_ID = "@BucketID";
        /// <summary>
        /// The parameter property identifier
        /// </summary>
        private const string PARAM_PROPERTY_ID = "@PropertyID";

        /// <summary>
        /// The bucket identifier
        /// </summary>
        private const string BUCKET_ID = "BucketID";
        /// <summary>
        /// The bucket type
        /// </summary>
        private const string BUCKET_TYPE = "BucketType";
        /// <summary>
        /// The bucket balance
        /// </summary>
        private const string BUCKET_BALANCE = "BucketBalance";
        /// <summary>
        /// The get bucket balance method
        /// </summary>
        private const string GET_BUCKET_BALANCE_METHOD = "GetBucketBalance";
        /// <summary>
        /// The parameter statuscode
        /// </summary>
        private const string PARAM_STATUSCODE = "@StatusCode";
        /// <summary>
        /// The parameter stopeffective
        /// </summary>
        private const string PARAM_STOPEFFECTIVE = "@stopEffective";
        /// <summary>
        /// The parameter stopactive
        /// </summary>
        private const string PARAM_STOPACTIVE = "@stopActive";
        /// <summary>
        /// The parameter createddate
        /// </summary>
        private const string PARAM_CREATEDDATE = "@CreatedDate";
        /// <summary>
        /// The parameter createdby
        /// </summary>
        private const string PARAM_CREATEDBY = "@CreatedBy";
        /// <summary>
        /// The parameter updateddate
        /// </summary>
        private const string PARAM_UPDATEDDATE = "@UpdatedDate";
        /// <summary>
        /// The parameter updatedby
        /// </summary>
        private const string PARAM_UPDATEDBY = "@UpdatedBy";
        /// <summary>
        /// The outboundadddapmessage
        /// </summary>
        private const string OUTBOUNDADDDAPMESSAGE = "OutboundAddDAPMessage";
        /// <summary>
        /// The outboundremovedapmessage
        /// </summary>
        private const string OUTBOUNDREMOVEDAPMESSAGE = "OutboundRemoveDAPMessage";
        /// <summary>
        /// The proc getotherplayerproperties
        /// </summary>
        private const string PROC_GETOTHERPLAYERPROPERTIES = "usp_UC_GetOther_Player_Properties";
        /// <summary>
        /// The parameter syssupportedname
        /// </summary>
        private const string PARAM_SYSSUPPORTEDNAME = "@SysSupportedName";
        /// <summary>
        /// The getotherplayerproperties
        /// </summary>
        private const string GETOTHERPLAYERPROPERTIES = "GetOtherPlayerProperties";
        /// <summary>
        /// The proc stopremoveatioutbound
        /// </summary>
        private const string PROC_STOPREMOVEATIOUTBOUND = "USP_UC_PL_Stop_Remove_ATI_OutBound";
        /// <summary>
        /// The proc stopremoveballyoutbound
        /// </summary>
        private const string PROC_STOPREMOVEBALLYOUTBOUND = "USP_UC_PL_Stop_Remove_BALLY_OutBound";
        /// <summary>
        /// The proc stopmodifyatioutbound
        /// </summary>
        private const string PROC_STOPMODIFYATIOUTBOUND = "USP_UC_PL_Stop_Modify_ATI_OutBound";
        /// <summary>
        /// The proc stopmodifyballyoutbound
        /// </summary>
        private const string PROC_STOPMODIFYBALLYOUTBOUND = "USP_UC_PL_Stop_Modify_BALLY_OutBound";

        /// <summary>
        /// The logger
        /// </summary>
        static LogDAL logger = new LogDAL();

        #endregion


        #region Interface Implementation

        /// <summary>
        /// Gets the associated players.
        /// </summary>
        /// <param name="inputPlayerData">The input player data.</param>
        /// <param name="failedPlayers">The failed players.</param>
        /// <returns>List&lt;PlayerInfo&gt;.</returns>
        public List<PlayerInfo> GetAssociatedPlayers(List<PlayerInfo> inputPlayerData, List<PlayerInfo> failedPlayers, long propertyId, bool dapOverride)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(Usp_UC_PL_Players_GetAssociatedPlayers);
            OasisLoyaltyTableValueParameter<PlayerInfo> tvp = new OasisLoyaltyTableValueParameter<PlayerInfo>(GlobalConstants.CorporateRewardFilteredPlayerTVP);
            tvp.AddRange(inputPlayerData);
            dbCommand.Parameters.Add(tvp.PopulateInputParameter<PlayerInfo>(PlayerInputTable, inputPlayerData));
            db.AddInParameter(dbCommand, "@DefaultPropertyId", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@IsDapOverride", DbType.Boolean, dapOverride);
            try
            {
                using (DataSet dataset = db.ExecuteDataSet(dbCommand))
                {
                    lstObjPlayerInfo = this.ReadAssociatedPlayerInfo(dataset, 0, false);
                    failedPlayers.AddRange(this.ReadAssociatedPlayerInfo(dataset, 1, true));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAssociatedPlayers", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

        #endregion

        /// <summary>
        /// Serializes the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static String Serialize(Object obj)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(obj.GetType());
                StringBuilder sb = new StringBuilder();
                StringWriter writer = new StringWriter(sb);
                serializer.Serialize(writer, obj);
                return sb.ToString();
            }
            catch
            {
                return String.Empty;
            }
        }

        /// <summary>
        /// Gets the external balance.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="user">The user.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="workstation">The workstation.</param>
        /// <returns></returns>
        public static PointBalanceInfo GetExternalBalance(long PlayerID, string user, long propertyId, string workstation)
        {
            string UniversalPlayerID = GetUniversalPlayerID(PlayerID);
            string configValue2URL = ConfigDetailsDAL.GetConfigDetailsByConfigValue("EXTERNAL_SERVICE_URL");

            bool PointBalanceByPropertyEnabled = false;
            var data = ConfigDetailsDAL.GetConfigInfoByCode("EXTERNAL_BALANCE_ACTIVE");
            if (data != null && data.Tables[0].Rows.Count > 0)
                if (data.Tables[0].Rows[0]["ConfigValue2"].ToString().Trim() == "1")
                    PointBalanceByPropertyEnabled = true;

            string propCode = string.Empty;
            PropertyDetailDAL propDetailDal = new PropertyDetailDAL();
            DataSet ds = propDetailDal.GetPropertyByPropID(propertyId);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
                propCode = ds.Tables[0].Rows[0]["CorpProp"].ToString();

            PointBalanceInfo pointBalanceInfo = new PointBalanceInfo();
            try
            {
                int intCustomerID;
                if (int.TryParse(UniversalPlayerID, out intCustomerID))
                {
                    SpyderHaloServiceClient client = new SpyderHaloServiceClient("BasicHttpBinding_SpyderHaloService",
                        configValue2URL);

                    HaloSpyderException resp = new HaloSpyderException();
                    SpyderResultCode ResultCode = new SpyderResultCode();

                    if (PointBalanceByPropertyEnabled)
                    {
                        PointBalanceResponse response = new PointBalanceResponse();
                        response.ResultCode = new SpyderResultCode();
                        response.ResultData = new PointBalanceReturn();
                        response.ResultData.PointBalance = new PointsBalanceData();
                        response.ErrorDetails = new HaloSpyderException();

                        PointsBalanceReturn BalanceReturn = new PointsBalanceReturn();

                        PointsBalanceRequest request = new PointsBalanceRequest();
                        request.Parameters = new PointsBalanceNotification();
                        request.Parameters.CustomerID = intCustomerID;
                        request.Parameters.Audit = new AuditData();
                        request.Parameters.Audit.ActivityTimestamp = DateTime.Now;
                        request.Parameters.Audit.ProgramName = "HALoWebApp";
                        request.Parameters.Audit.SystemUserID = user;
                        request.Parameters.Audit.PropertyID = propCode;
                        request.Parameters.Audit.Workstation = workstation;
                        request.Parameters.Audit.UserID = user;

                        // request Log
                        var requestSerialized = Serialize(request);
                        logger.InsertLog(LogType.Trace, "GETEXTERNALBALANCE()", "REQUEST", requestSerialized);

                        resp = client.GetCustomerCurrentPointsByProperty(request.Parameters, out ResultCode, out BalanceReturn);

                        response.ResultCode = ResultCode;
                        response.ResultData.CustomerID = intCustomerID;

                        if (SpyderResultCode.SUCCESS == ResultCode)
                        {
                            response.ResultData.PointBalance.CardScore = BalanceReturn.PointsBalance.CardScore;
                            response.ResultData.PointBalance.SlotPoints = BalanceReturn.PointsBalance.SlotPoints;
                            response.ResultData.PointBalance.TableGamesPoints = BalanceReturn.PointsBalance.TableGamesPoints;

                            pointBalanceInfo.TierPoints = BalanceReturn.PointsBalance.CardScore;
                            pointBalanceInfo.CashbackPoints = BalanceReturn.PointsBalance.SlotPoints;
                            pointBalanceInfo.CompPoints = BalanceReturn.PointsBalance.TableGamesPoints;
                        }
                        else
                        {
                            response.ErrorDetails.InnerException = resp.InnerException.InnerException;
                            response.ErrorDetails.Message = resp.Message;
                        }

                        // response Log
                        var responseSerialized = Serialize(response);
                        logger.InsertLog(LogType.Trace, "GETEXTERNALBALANCE()", "RESPONSE", responseSerialized);
                    }
                    else
                    {
                        PointBalanceRequest request = new PointBalanceRequest();
                        request.Parameters = new PointBalanceNotification();
                        request.Parameters.CustomerID = intCustomerID;

                        PointBalanceResponse response = new PointBalanceResponse();
                        response.ResultCode = new SpyderResultCode();
                        response.ResultData = new PointBalanceReturn();
                        response.ResultData.PointBalance = new PointsBalanceData();
                        response.ErrorDetails = new HaloSpyderException();
                        PointBalanceReturn BalanceReturn = new PointBalanceReturn();
                        // request Log
                        var requestSerialized = Serialize(request);
                        logger.InsertLog(LogType.Trace, "GETEXTERNALBALANCE()", "REQUEST", requestSerialized);

                        resp = client.GetCustomerCurrentPoints(request.Parameters, out ResultCode, out BalanceReturn);

                        response.ResultCode = ResultCode;
                        response.ResultData.CustomerID = intCustomerID;

                        if (SpyderResultCode.SUCCESS == ResultCode)
                        {
                            response.ResultData.PointBalance.CardScore = BalanceReturn.PointBalance.CardScore;
                            response.ResultData.PointBalance.SlotPoints = BalanceReturn.PointBalance.SlotPoints;
                            response.ResultData.PointBalance.TableGamesPoints = BalanceReturn.PointBalance.TableGamesPoints;

                            pointBalanceInfo.TierPoints = BalanceReturn.PointBalance.CardScore;
                            pointBalanceInfo.CashbackPoints = BalanceReturn.PointBalance.SlotPoints;
                            pointBalanceInfo.CompPoints = BalanceReturn.PointBalance.TableGamesPoints;
                        }
                        else
                        {
                            response.ErrorDetails.InnerException = resp.InnerException.InnerException;
                            response.ErrorDetails.Message = resp.Message;
                        }

                        // response Log
                        var responseSerialized = Serialize(response);
                        logger.InsertLog(LogType.Trace, "GETEXTERNALBALANCE()", "RESPONSE", responseSerialized);
                    }
                }
                else
                {
                    ErrorLoggerDAL.ErrorLog("GETEXTERNALBALANCE()", "PlayerDAL", String.Format("{0} : Invalid UniversalplayerID", UniversalPlayerID));
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExternalBalance", "PlayerDAL", ex.Message);
            }

            return pointBalanceInfo;
        }

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        public static List<PlayerInfo> getPlayerInfo(string str_UniversalPlayerID, bool isArchivedAccount = false)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_Get");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
                db.AddInParameter(dbCommand, "@IncludeArchived", DbType.Boolean, isArchivedAccount);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerInfo(dataReader);
                }

                foreach (PlayerInfo objPlayerInfo in lstObjPlayerInfo)
                {
                    var playerFlags = GetPlayerFlagTypes(objPlayerInfo.PlayerId);
                    
                    if (playerFlags.IsNullOrEmpty())
                    {
                        break;
                    }

                    objPlayerInfo.IsCredit = playerFlags.Any(x => x.Equals(PlayerFlagType.Credit.GetDescription(),StringComparison.InvariantCultureIgnoreCase));
                    objPlayerInfo.IsLimited = playerFlags.Any(x => x.Equals(PlayerFlagType.CreditLimited.GetDescription(), StringComparison.InvariantCultureIgnoreCase));
                    objPlayerInfo.IsFrozenOasis = playerFlags.Any(x => x.Equals(PlayerFlagType.Frozen.GetDescription(), StringComparison.InvariantCultureIgnoreCase));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }



        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public static List<string> GetPlayerFlagTypes(long playerId)
        {
            var playerFlags = new List<string>();
            try
            {
                var _playerFlagDAL = new PlayerFlagDAL();
                playerFlags = _playerFlagDAL.GetPlayerFlagTypes(playerId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "EnrollmentDAL", ex.Message);
            }
            return playerFlags;
        }

        /// <summary>
        /// Gets the universal player identifier by card number.
        /// </summary>
        /// <param name="cardNumber">The card number.</param>
        /// <returns></returns>
        public string GetUniversalPlayerIDByCardNumber(string cardNumber)
        {
            string universalId = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[BYD].[USP_UC_PL_Player_GetByCardNumber]");

            db.AddInParameter(dbCommand, "@CardNumber", DbType.String, cardNumber);

            try
            {
                universalId = Convert.ToString(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUniversalPlayerIDByCardNumber", "PlayerDAL", ex.Message);
            }

            return universalId;
        }

        public static string USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreCard(string ExternalID)
        {
            string universalId = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreCard");

            db.AddInParameter(dbCommand, "@ExternalID", DbType.String, ExternalID);

            try
            {
                universalId = Convert.ToString(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUniversalPlayerIDByCardNumber", "PlayerDAL", ex.Message);
            }

            return universalId;
        }

        /// <summary>
        /// Gets the player address information.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        public static List<PlayerInfo> getPlayerAddressInfo(string str_UniversalPlayerID)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_Get");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerAddressInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerAddressInfo", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

        /// <summary>
        /// Gets the player address by adress identifier.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <param name="addressID">The address identifier.</param>
        /// <returns></returns>
        public static List<PlayerInfo> getPlayerAddressByAdressID(string str_UniversalPlayerID, int addressID)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_Get");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
            }
            if (addressID != 0)
            {
                db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int32, addressID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerAddressInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerAddressByAdressID", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

        /// <summary>
        /// Gets the Player ID Recovery Verified Flag.
        /// </summary>
        /// <param name="Playerid">The id of player</param>
        /// <returns>An integer value indicating whether the player is newly recovered one or not <c>0<c>player is recovered; <c>1<c>otherwise</c></returns>
        public bool GetPlayerRecoveryIDVerifiedFlag(long Playerid)
        {
            bool idVerified = true;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("usp_PlayerArchivingRecoverIDVerifiedFlag_Sel");

            try
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, Playerid);
                db.AddOutParameter(dbCommand, "@RecoverIDVerifiedFlagValue", DbType.Boolean, 1);
                db.ExecuteNonQuery(dbCommand);
                var output = db.GetParameterValue(dbCommand, "RecoverIDVerifiedFlagValue");
                idVerified = Convert.ToBoolean(output);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerRecoveryIDVerfiedFlag", "PlayerDAL", ex.ToString());
            }

            return idVerified;
        }

        /// <summary>
        /// Updates the Player ID Recovery Verified Flag.
        /// </summary>
        /// <param name="Playerid">The id of player</param>
        public bool UpdatePlayerArchivingRecoverIDVerifiedFlag(long Playerid, string userID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            bool success = false;
            int result = 0;
            try
            {
                using (TransactionScope transScope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PlayerArchivingRecoverIDVerifiedFlag_Upd")) 
                    {
                        database.AddInParameter(dbCommand, "@PlayerID ", DbType.Int64, Playerid);
                        database.AddInParameter(dbCommand, "@RecoverIDVerifiedFlagValue", DbType.Boolean, true);
                        database.AddInParameter(dbCommand, "@UserID", DbType.Int32, Convert.ToInt32(userID));
                        result = database.ExecuteNonQuery(dbCommand);
                        success = result == -1;
                        transScope.Complete();
                        transScope.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerArchivingRecoverIDVerifiedFlag", "PlayerDAL", ex.ToString());
                success = false;
            }
            return success;
        }

        /// <summary>
        /// Gets the player phone information.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        public static List<PlayerInfo> getPlayerPhoneInfo(string str_UniversalPlayerID)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Phone_Get");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerPhoneInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerPhoneInfo", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

        /// <summary>
        /// Gets the player tier information.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        public static List<PlayerInfo> getPlayerTierInfo(string str_UniversalPlayerID)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Tier_Name_Get");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerTierInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerTierInfo", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

		/// <summary>
		/// Players the alpha find.
		/// </summary>
		/// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
		/// <param name="str_FirstName">First name of the string.</param>
		/// <param name="str_MiddleName">Name of the string middle.</param>
		/// <param name="str_LastName">Last name of the string.</param>
		/// <param name="str_City">The string city.</param>
		/// <param name="str_State">State of the string.</param>
		/// <param name="dt_DateofBirth">The dt dateof birth.</param>
		/// <param name="ln_PropertyId">The ln property identifier.</param>
		/// <param name="int_recordCount">The int record count.</param>
		/// <returns></returns>
		public static DataSet PlayerAlphaFind(string str_UniversalPlayerID, string str_FirstName, string str_MiddleName,
			string str_LastName, string str_FullName, string str_City, string str_State, DateTime dt_DateofBirth, long ln_PropertyId, string str_email, string str_phone, string str_InHouse, int int_recordCount, DateTime clientDate, bool str_isArchived)
		{
			if (!string.IsNullOrEmpty(str_FirstName) && str_FirstName.Contains("€"))
				str_FirstName = Regex.Replace(str_FirstName, @"(€)", ",");
			if (!string.IsNullOrEmpty(str_LastName) && str_LastName.Contains("€"))
				str_LastName = Regex.Replace(str_LastName, @"(€)", ",");
			DataSet ds = new DataSet();
   DatabaseProviderFactory factory = new DatabaseProviderFactory();
			Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
			DbCommand dbCommand = db.GetStoredProcCommand("PUMA_PlayerAlphaFind");
			if (str_UniversalPlayerID != "")
				db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
			if (str_FirstName != "")
				db.AddInParameter(dbCommand, "@FirstName", DbType.String, str_FirstName);
			if (str_MiddleName != "")
				db.AddInParameter(dbCommand, "@MiddleName", DbType.String, str_MiddleName);
			if (str_LastName != "")
				db.AddInParameter(dbCommand, "@LastName", DbType.String, str_LastName);
			if(str_FullName != "")
				db.AddInParameter(dbCommand, "@FullName", DbType.String, str_FullName);
			if (str_City != "")
				db.AddInParameter(dbCommand, "@City", DbType.String, str_City);
			if (str_State != "")
				db.AddInParameter(dbCommand, "@State", DbType.String, str_State);
			if (dt_DateofBirth != DateTime.MinValue)
				db.AddInParameter(dbCommand, "@DateofBirth", DbType.DateTime, dt_DateofBirth);
			if (ln_PropertyId != 0)
				db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, ln_PropertyId);
			if (str_email != "")
				db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, str_email);
			if (str_phone != "")
				db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, str_phone);
			if (str_InHouse != "-1")
				db.AddInParameter(dbCommand, "@IsInHousePlayer", DbType.String, str_InHouse);
			if (int_recordCount != 0)
				db.AddInParameter(dbCommand, "@recordCount", DbType.Int32, int_recordCount);

			db.AddInParameter(dbCommand, "@IsArchived", DbType.String, str_isArchived);

			db.AddInParameter(dbCommand, "@Date", DbType.DateTime, clientDate);
			try
			{
				ds = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("PlayerAlphaFind", "PlayerDAL", ex.Message);
			}
			return ds;
		}

		/// <summary>
		/// Gets the property.
		/// </summary>
		/// <returns></returns>
		public static DataSet GetProperty()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_For_Search");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProperty", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the tier progress information.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="user">The user.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="workstation">The workstation.</param>
        /// <param name="ignoreRestriction">if set to <c>true</c> [ignore restriction].</param>
        /// <returns></returns>
        public static DataSet GetTierProgressInfo(long PlayerID, string user, long propertyId, string workstation, int? bucketViewId = null, bool ignoreRestriction = false)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierProgress_get");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
            db.AddInParameter(dbCommand, "@CorpProp", DbType.AnsiString, GetCropPropByPropertyId(propertyId));
            db.AddInParameter(dbCommand, "@BucketID", DbType.Int32, bucketViewId);
            db.AddInParameter(dbCommand, "@IgnoreRestriction", DbType.Boolean, ignoreRestriction);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);

                if (StaticGlobalInfo.objConfigInfo.EXTERNAL_BALANCE_ACTIVE)
                {
                    if (HttpContext.Current.Session != null && !Convert.ToBoolean(HttpContext.Current.Session["IsPlayerMerged"].ToString()))
                    {
                        PointBalanceInfo pointBalanceInfo = new PointBalanceInfo();
                        pointBalanceInfo = GetExternalBalance(PlayerID, user, propertyId, workstation);
                        ds.Tables[0].Rows[0]["TierPointBalance"] = pointBalanceInfo.TierPoints;
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierProgressInfo", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetPlayerEarnedTodayBalance(long playerId, long propertyId, DateTime propertyDateTime, bool isConfigValue, int tierBucketId, int promoBucketId, DataTable dtBucketViews, bool hasDapOverride)
        {
            var ds = new DataSet();
            int timeout = 1200; // 20 minutes CommandTimeOut as bulkupload might take time.
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EB.usp_BucketBalanceEarnedToday_sel");
            dbCommand.CommandTimeout = timeout;
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@Date", DbType.Date, propertyDateTime);
            db.AddInParameter(dbCommand, "@ConfigValue", DbType.Boolean, isConfigValue);
            db.AddInParameter(dbCommand, "@TierBucketID", DbType.Int32, tierBucketId);
            db.AddInParameter(dbCommand, "@PromoBucketID", DbType.Int32, promoBucketId);
            db.AddInParameter(dbCommand, "@BucketViews", SqlDbType.Structured, dtBucketViews);
            db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverride);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerEarnedTodayBalance", "PlayerDAL", ex.Message);
            }
            return ds;

        }


        public static List<PlayerBucketBalanceInfo> GetPlayerBucketBalances(long playerId, long propertyId, DateTime propertyDateTime, int tierBucketId, int promoBucketId, DataTable dtBucketViews, bool hasDapOverridePermission)
        {
            List<PlayerBucketBalanceInfo> lstPlayerBucketBalance = new List<PlayerBucketBalanceInfo>();
            int timeout = 1200; // 20 minutes CommandTimeOut as bulkupload might take time.
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EB.usp_PlayerBucketBalanceDashboard_sel");
            dbCommand.CommandTimeout = timeout;
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@PropertyDateTime", DbType.Date, propertyDateTime);
            db.AddInParameter(dbCommand, "@TierBucketID", DbType.Int32, tierBucketId);
            db.AddInParameter(dbCommand, "@PromoBucketID", DbType.Int32, promoBucketId);
            db.AddInParameter(dbCommand, "@BucketViews", SqlDbType.Structured, dtBucketViews);
            db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverridePermission);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstPlayerBucketBalance = ReadPlayerBalance(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerBucketBalances", "PlayerDAL", ex.Message);
            }
            return lstPlayerBucketBalance;

        }

        /// <summary>
        /// Reads the player bucket balance.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<PlayerBucketBalanceInfo> ReadPlayerBalance(IDataReader dataReader)
        {
            List<PlayerBucketBalanceInfo> lstPlayerInfo = new List<PlayerBucketBalanceInfo>();
            try
            {
                if (dataReader != null)
                {               
                    while (dataReader.Read())
                    {
                        lstPlayerInfo.Add(new PlayerBucketBalanceInfo()
                        {
                            BucketId = DataParser.GetSafeInt16(dataReader, "BucketID", 0),
                            BucketBalance = DataParser.GetSafeDecimal(dataReader, "BucketBalance", 0),
                            BucketAwardBalance = DataParser.GetSafeDecimal(dataReader, "BucketAwardBalance", 0),
                            BucketOfferBalance = DataParser.GetSafeDecimal(dataReader, "BucketOfferBalance", 0),
                            UniversalPromoAwardBalance = DataParser.GetSafeDecimal(dataReader, "UniversalPromoAwardBalance", 0)
                        });

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerBalance", "PlayerDAL", ex.Message);
            }
            return lstPlayerInfo;
        }

        /// <summary>
        /// Gets the dominant property.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetDominantProperty(long PlayerID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Dominant_Property_Get");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDominantProperty", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        public static string GetCropPropByPropertyId(long propertyid)
        {
            string cropProp = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetByKey");

            if (propertyid != 0)
            {
                db.AddInParameter(dbCommand, "@propertyid", DbType.Int64, propertyid);
            }

            try
            {
                var ds = db.ExecuteDataSet(dbCommand);
                if (ds != null)
                {
                    cropProp = Convert.ToString((ds.Tables[0].Rows[0]).ItemArray[5]);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("usp_UC_X_Property_GetByKey", "PlayerDAL", ex.Message);
            }
            return cropProp;

        }


        /// <summary>
        /// Reads the player information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<PlayerInfo> ReadPlayerInfo(IDataReader dataReader)
        {
            List<PlayerInfo> lstPlayerInfo = new List<PlayerInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        PlayerInfo objPlayerInfo = new PlayerInfo();
                        objPlayerInfo.PlayerId = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        objPlayerInfo.PlayerProfileId = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        objPlayerInfo.IdentificationValue = DataParser.GetSafeString(dataReader, "UniversalPlayerID", string.Empty);
                        objPlayerInfo.EnrollmentName = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        objPlayerInfo.FIRSTNAME = DataParser.GetSafeString(dataReader, "FirstName", string.Empty);
                        objPlayerInfo.MIDDLENAME = DataParser.GetSafeString(dataReader, "FullName", string.Empty);
                        objPlayerInfo.LASTNAME = DataParser.GetSafeString(dataReader, "LastName", string.Empty);
                        objPlayerInfo.DisplayName = DataParser.GetSafeString(dataReader, "LastName", string.Empty);
                        objPlayerInfo.JoinDate = DataParser.GetSafeDateTime(dataReader, "MemberSince", DateTime.MinValue);
                        objPlayerInfo.DATEOFBIRTH = DataParser.GetSafeDateTime(dataReader, "BirthDate", DateTime.MinValue);
                        objPlayerInfo.IsPlayerMerged = DataParser.GetSafeBool(dataReader, "IsMergedPayer", false);
                        objPlayerInfo.SurvivorPlayerId = DataParser.GetSafeString(dataReader, "SurvivorPlayerId", string.Empty);
                        objPlayerInfo.IsDiscreet = (dataReader["IsDiscreet"] != DBNull.Value);
                        objPlayerInfo.EnrollmentPropertyId = DataParser.GetSafeLong(dataReader, "EnrollmentPropertyId", 0);
                        objPlayerInfo.EnrollmentTypeId = DataParser.GetSafeLong(dataReader, "EnrollmentTypeId", 0);
                        objPlayerInfo.HasCredit = DataParser.GetSafeBool(dataReader, "Credit", false);
                        objPlayerInfo.EnrollmentTypeMasterId = DataParser.GetSafeLong(dataReader, "EnrollmentTypeMasterId", 0);
                        objPlayerInfo.EnrollCoreId = DataParser.GetSafeString(dataReader, "EnrollCoreID", string.Empty);
                        objPlayerInfo.Occupation = DataParser.GetSafeString(dataReader, "Occupation", string.Empty);
                        objPlayerInfo.NineDigitExternalID = DataParser.GetSafeString(dataReader, "NineDigitExternalID", string.Empty);
                        lstPlayerInfo.Add(objPlayerInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerInfo;
        }

        /// <summary>
        /// Reads the associated player information.
        /// </summary>
        /// <param name="dataSet">The data set.</param>
        /// <param name="tableNumber">The table number.</param>
        /// <param name="onlyUniversalPlayerId">if set to <c>true</c> [only universal player identifier].</param>
        /// <returns>List&lt;PlayerInfo&gt;.</returns>
        private List<PlayerInfo> ReadAssociatedPlayerInfo(DataSet dataSet, int tableNumber, bool onlyUniversalPlayerId)
        {
            List<PlayerInfo> lstPlayerInfo = new List<PlayerInfo>();
            try
            {
                if (dataSet != null && tableNumber < dataSet.Tables.Count && dataSet.Tables[tableNumber].Rows != null && dataSet.Tables[tableNumber].Rows.Count > 0)
                {
                    foreach (DataRow row in dataSet.Tables[tableNumber].Rows)
                    {
                        PlayerInfo objPlayerInfo = new PlayerInfo();
                        objPlayerInfo.UniversalPlayerId = row[GlobalConstants.UniversalPlayerId].ToString();
                        if (!onlyUniversalPlayerId)
                        {
                            objPlayerInfo.IsEarner = Convert.ToBoolean(row[GlobalConstants.IsEarner].ToString());
                            objPlayerInfo.IsRedeemer = Convert.ToBoolean(row[GlobalConstants.IsRedeemer].ToString());
                            objPlayerInfo.Active = true;
                            objPlayerInfo.IsActive = true;
                        }

                        lstPlayerInfo.Add(objPlayerInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadAssociatedPlayerInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerInfo;
        }

        /// <summary>
        /// Get eleven digit playerId from database for the specified universalPlayerId.
        /// </summary>
        /// <param name="defaultPropId">The property identifier.</param>
        /// <param name="uvPlayerId">The Universal player identifier.</param>
        /// <returns>Eleven digit playerId</returns>
        public string ConvertToElevenDigitPlayerId(long defaultPropId, string uvPlayerId)
        {
            string universalId = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ConvertToElevenDigitPlayerID");

            db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, defaultPropId);
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, uvPlayerId);

            try
            {
                universalId = Convert.ToString(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ConvertToElevenDigitPlayerId", "PlayerDAL", ex.Message);
            }

            return universalId;
        }

        /// <summary>
        /// Reads the player address information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<PlayerInfo> ReadPlayerAddressInfo(IDataReader dataReader)
        {
            List<PlayerInfo> lstPlayerAddressInfo = new List<PlayerInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        PlayerInfo objPlayerAddressInfo = new PlayerInfo();
                        objPlayerAddressInfo.ADDRESS1 = DataParser.GetSafeString(dataReader, "Address1", string.Empty);
                        objPlayerAddressInfo.ADDRESS2 = DataParser.GetSafeString(dataReader, "Address2", string.Empty);
                        objPlayerAddressInfo.ADDRESS3 = DataParser.GetSafeString(dataReader, "Address3", string.Empty);
                        objPlayerAddressInfo.ADDRESSTYPE = DataParser.GetSafeString(dataReader, "AddressType", string.Empty);
                        objPlayerAddressInfo.CITY = DataParser.GetSafeString(dataReader, "City", string.Empty);
                        objPlayerAddressInfo.Bargnay = DataParser.GetSafeString(dataReader, "BarnagayID", string.Empty);
                        objPlayerAddressInfo.COUNTRY = DataParser.GetSafeString(dataReader, "CountryCodeID", string.Empty);
                        objPlayerAddressInfo.STATE = DataParser.GetSafeString(dataReader, "StateCode", string.Empty);
                        objPlayerAddressInfo.ZIPCODE = DataParser.GetSafeString(dataReader, "ZipCode", string.Empty);
                        lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerAddressInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerAddressInfo;
        }

        /// <summary>
        /// Reads the email type information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<TypeInfo> ReadEmailTypeInfo(IDataReader dataReader)
        {
            List<TypeInfo> lstEmailTypeInfo = new List<TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        TypeInfo objTypeInfo = new TypeInfo();
                        objTypeInfo.TypeID = DataParser.GetSafeLong(dataReader, "EmailTypeID", 0);
                        objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "EmailType", string.Empty);
                        objTypeInfo.TypeDesc = DataParser.GetSafeString(dataReader, "EmailTypeDesc", string.Empty);
                        lstEmailTypeInfo.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadEmailTypeInfo", "PlayerDAL", ex.Message);
            }
            return lstEmailTypeInfo;
        }

        /// <summary>
        /// Reads the phone type information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<TypeInfo> ReadPhoneTypeInfo(IDataReader dataReader)
        {
            List<TypeInfo> lstPhoneTypeInfo = new List<TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        TypeInfo objTypeInfo = new TypeInfo();
                        objTypeInfo.TypeID = DataParser.GetSafeLong(dataReader, "PhoneTypeID", 0);
                        objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "PhoneType", string.Empty);
                        objTypeInfo.TypeDesc = DataParser.GetSafeString(dataReader, "PhoneTypeDesc", string.Empty);
                        lstPhoneTypeInfo.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPhoneTypeInfo", "PlayerDAL", ex.Message);
            }
            return lstPhoneTypeInfo;
        }

        private  List<Ati.Buckets.Models.BO.TripConfiguration.Property> ReadPropertyData(IDataReader dataReader)
        {
            List<Ati.Buckets.Models.BO.TripConfiguration.Property> lstPropertyData = new List<Ati.Buckets.Models.BO.TripConfiguration.Property>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPropertyData = new Ati.Buckets.Models.BO.TripConfiguration.Property
                        {
                            PropertyName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0)
                        };

                        lstPropertyData.Add(objPropertyData);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPropertyData", "PlayerDAL", ex.Message);
            }
            return lstPropertyData;
        }

        /// <summary>
        /// Reads the player email information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<PlayerInfo> ReadPlayerEmailInfo(IDataReader dataReader)
        {
            List<PlayerInfo> lstPlayerEmailInfo = new List<PlayerInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerEmailInfo = new PlayerInfo
                        {
                            EMAILADDRESS = DataParser.GetSafeString(dataReader, "EmailAddress", string.Empty),
                            EMAILTYPE = DataParser.GetSafeLong(dataReader, "EmailTypeID", 0)
                        };

                        lstPlayerEmailInfo.Add(objPlayerEmailInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerEmailInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerEmailInfo;
        }

        /// <summary>
        /// Reads the player phone information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<PlayerInfo> ReadPlayerPhoneInfo(IDataReader dataReader)
        {
            List<PlayerInfo> lstPlayerAddressInfo = new List<PlayerInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerAddressInfo = new PlayerInfo
                        {
                            PHONENUMBER = DataParser.GetSafeString(dataReader, "PhoneNumber", string.Empty),
                            PHONETYPE = DataParser.GetSafeLong(dataReader, "PhoneTypeID", 0)
                        };
                        lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerPhoneInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerAddressInfo;
        }

        /// <summary>
        /// Reads the player tier information.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<PlayerInfo> ReadPlayerTierInfo(IDataReader dataReader)
        {
            List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        PlayerInfo objPlayerTierInfo = new PlayerInfo();
                        objPlayerTierInfo.TITLE = DataParser.GetSafeString(dataReader, "TierName", string.Empty);
                        objPlayerTierInfo.TierId = DataParser.GetSafeLong(dataReader, "TierID", 0);
                        objPlayerTierInfo.EXPIRATIONDATE = DataParser.GetSafeDateTime(dataReader, "ExpirationDate", DateTime.MinValue);
                        objPlayerTierInfo.DiaplayExpiration = DataParser.GetSafeBool(dataReader, "DiaplayExpiration", false);
                        objPlayerTierInfo.PrintExpirationDate = DataParser.GetSafeBool(dataReader, "PrintExpirationDate", false);
                        lstPlayerTierInfo.Add(objPlayerTierInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerTierInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerTierInfo;
        }

        /// <summary>
        /// Gets the type of the address.
        /// </summary>
        /// <param name="ln_PlayerId">The ln player identifier.</param>
        /// <returns></returns>
        public DataSet GetAddressType(long ln_PlayerId)
        {
            DataSet dsAddress = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_AddressType_Get");
            if (ln_PlayerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerId", DbType.String, ln_PlayerId);
            }
            try
            {
                dsAddress = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAddressType", "PlayerDAL", ex.Message);
            }
            return dsAddress;
        }

        /// <summary>
        /// Gets the tier by ket.
        /// </summary>
        /// <param name="ln_TierId">The ln tier identifier.</param>
        /// <returns></returns>
        public static DataSet GetTierByKet(long ln_TierId)
        {
            DataSet dsTierDetails = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Tier_GetByKey");
            if (ln_TierId != 0)
            {
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, ln_TierId);
            }
            try
            {
                dsTierDetails = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierByKet", "PlayerDAL", ex.Message);
            }
            return dsTierDetails;
        }

        /// <summary>
        /// Gets the exp date for card print.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="Playerid">The playerid.</param>
        /// <param name="TierId">The tier identifier.</param>
        /// <returns></returns>
        public static DataSet GetExpDateForCardPrint(long propertyId, long Playerid, long TierId)
        {
            DataSet dsTierDetails = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Tier_getExpDateForCardPrint");
            if (propertyId != 0)
            {
                db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, propertyId);
            }
            if (TierId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, Playerid);
            }
            if (TierId != 0)
            {
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, TierId);
            }
            try
            {
                dsTierDetails = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getExpDateForCardPrint", "PlayerDAL", ex.Message);
            }
            return dsTierDetails;
        }

        /// <summary>
        /// Gets all email information.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <param name="lnEmailMasterTypeId">The ln email master type identifier.</param>
        /// <returns></returns>
        public static List<PlayerInfo> GetAllEmailInfo(string str_UniversalPlayerID, long lnEmailMasterTypeId)
        {
            List<PlayerInfo> lstObjPlayerInfo = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_GetEmailByUnivPlayer_ID");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UnivPlayerID", DbType.String, str_UniversalPlayerID);
            }
            if (lnEmailMasterTypeId != 0)
            {
                db.AddInParameter(dbCommand, "@EmailMasterTypeId", DbType.Int64, lnEmailMasterTypeId);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerEmailInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllEmailInfo", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

        /// <summary>
        /// Enrolls the player property.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        public int EnrollPlayerProperty(string UvplayerID, int PropertyID, string user)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ForceEnrollPlayer");
            db.AddInParameter(dbCommand, "@UnivPlayerID", DbType.String, UvplayerID);
            db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int32, PropertyID);
            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("EnrollPlayerProperty", "PlayerDAL", ex.Message);
            }
            return ret;
        }

        /// <summary>
        /// Gets the non adjust player tier.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetNonAdjustPlayerTier(long playerID)
        {
            DataSet dssProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_NotPlayed_Tier_Universal_Player_ID_Get");
            try
            {
                if (playerID != 0)
                {
                    db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                    dssProperty = db.ExecuteDataSet(dbCommand);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetNonPropPlayProperty", "PlayerDAL", ex.Message);
            }

            return dssProperty;

        }

        /// <summary>
        /// Gets the player history.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetPlayerHistory(long playerID)
        {
            DataSet dssProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PlayerHist_Get");
            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            }
            try
            {
                dssProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerHistory", "PlayerDAL", ex.Message);
            }

            return dssProperty;

        }

        /// <summary>
        /// Gets the synchronize property played.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetSyncPropertyPlayed(long playerID)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_Played_Properties_Universal_Player_ID_Get");
            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            }
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSyncPropertyPlayed", "PlayerDAL", ex.Message);
            }

            return dsSysnc;



        }

        /// <summary>
        /// Gets the synchronize property by property identifier list.
        /// </summary>
        /// <param name="PropertyIdList">The property identifier list.</param>
        /// <returns></returns>
        public DataSet GetSyncPropertyByPropertyIdList(string PropertyIdList)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_GetByPropIDList");

            if (!String.IsNullOrWhiteSpace(PropertyIdList))
            {
                db.AddInParameter(dbCommand, "PropertyList", DbType.String, PropertyIdList);
            }
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSyncPropertyByPropertyIdList", "PlayerDAL", ex.Message);
            }

            return dsSysnc;
        }

        public List<Ati.Buckets.Models.BO.TripConfiguration.Property> GetAvailablePropertiesForPropertyGroups(short interfaceId)
        {
            List<Ati.Buckets.Models.BO.TripConfiguration.Property> propertyList = new List<Ati.Buckets.Models.BO.TripConfiguration.Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);            
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_PropertyGroupsNonOverlappingProperties_sel");
            db.AddInParameter(dbCommand, "InterfaceID", DbType.Int16, interfaceId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    propertyList = ReadPropertyData(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAvailablePropertiesForPropertyGroups", "PlayerDAL", ex.Message);
            }

            return propertyList;
        }

        public List<LoyaltyInterface> GetLoyaltyInterfaces()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            List<LoyaltyInterface> lstLoyaltyInterface = new List<LoyaltyInterface>();           
            DbCommand dbCommand = db.GetStoredProcCommand("usp_Interfaces_sel");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            LoyaltyInterface loyaltyInterface = new LoyaltyInterface();
                            loyaltyInterface.InterfaceId = DataParser.GetSafeInt16(dataReader, "InterfaceID", 0);
                            loyaltyInterface.InterfaceName = DataParser.GetSafeString(dataReader, "InterfaceName", string.Empty);
                            lstLoyaltyInterface.Add(loyaltyInterface);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAvailablePropertiesForPropertyGroups", "PlayerDAL", ex.Message);
            }

            return lstLoyaltyInterface;
        }
        /// <summary>
        /// Adjusts the tier.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="tierPoint">The tier point.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <param name="propCode">The property code.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public long AdjustTier(String UvplayerID, decimal tierPoint, string strUserName, string propCode, string userId, string authorizerID = null)
        {
            long ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_TierCreditAdjust");
            db.AddInParameter(dbCommand, "@UnivPlayerID", DbType.String, UvplayerID);
            db.AddInParameter(dbCommand, "@TierPoint", DbType.Decimal, tierPoint);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, strUserName);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, strUserName);
            db.AddInParameter(dbCommand, "@PropertyCode", DbType.String, propCode);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@userId", DbType.String, userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, userId);
            db.AddOutParameter(dbCommand, "@TierPointDetailID", DbType.Int64, 0);
            try
            {
                db.ExecuteNonQuery(dbCommand);
                ret = Convert.ToInt64(db.GetParameterValue(dbCommand, "@TierPointDetailID"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AdjustTier", "PlayerDAL", ex.Message);

            }
            return ret;

        }

        /// <summary>
        /// Synchronizes the player.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="propertyList">The property list.</param>
        /// <returns></returns>
        public DataSet SyncPlayer(string UvplayerID, string propertyList, long? sessionUserId)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PlayerPropSync");
            db.AddInParameter(dbCommand, "@UnivPlayerID", DbType.String, UvplayerID);
            db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.String, propertyList);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    ds = db.ExecuteDataSet(dbCommand);
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        PublishHelper publishHelper = new PublishHelper();
                        publishHelper.PublishMessage(ds, sessionUserId);
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SyncPlayer", "PlayerDAL", ex.Message);

            }
            return ds;

        }

        /// <summary>
        /// Users the action audit insert.
        /// </summary>
        /// <param name="comment">The comment.</param>
        /// <param name="user">The user.</param>
        /// <param name="entityName">Name of the entity.</param>
        /// <returns></returns>
        public static int UserActionAuditInsert(string comment, string user, string entityName)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_UserActionAudit_insert");
            db.AddInParameter(dbCommand, "@AuditUserName", DbType.String, user);
            db.AddInParameter(dbCommand, "@EntityName", DbType.String, entityName);
            db.AddInParameter(dbCommand, "@EntityID", DbType.Int32, 0);
            db.AddInParameter(dbCommand, "@PasswordValidated", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Notes", DbType.String, comment);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, user);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, user);

            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UserActionAuditInsert", "PlayerDAL", ex.Message);

            }
            return ret;

        }

        /// <summary>
        /// Lookups the key value.
        /// </summary>
        /// <param name="sproc">The sproc.</param>
        /// <param name="idname">The idname.</param>
        /// <param name="keyname">The keyname.</param>
        /// <param name="keyvalue">The keyvalue.</param>
        /// <returns></returns>
        public static long LookupKeyValue(string sproc, string idname, string keyname, string keyvalue)
        {
            long retValue = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand(sproc);
            db.AddInParameter(dbCommand, keyname, DbType.String, keyvalue);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        retValue = DataParser.GetSafeLong(dataReader, idname, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LookupKeyValue", "PlayerDAL", ex.Message);
            }
            return retValue;
        }

        /// <summary>
        /// Gets the type of the email.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public static List<TypeInfo> getEmailType(long? playerId = null)
        {
            List<TypeInfo> lstObjEmailTypeInfo = new List<TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_EmailType_Get");
            if (playerId != null && playerId != 0)
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjEmailTypeInfo = ReadEmailTypeInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getEmailType", "PlayerDAL", ex.Message);
            }

            return lstObjEmailTypeInfo;
        }

        /// <summary>
        /// Gets the type of the phone.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public static List<TypeInfo> getPhoneType(long? playerId = null)
        {
            List<TypeInfo> lstObjPhoneTypeInfo = new List<TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PhoneType_Get");
            if (playerId != null && playerId != 0)
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPhoneTypeInfo = ReadPhoneTypeInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPhoneType", "PlayerDAL", ex.Message);
            }

            return lstObjPhoneTypeInfo;
        }
        //Theowin
        /// <summary>
        /// Gets the pro play theo win.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetProPlayTheoWin(long playerID, int tierBucketViewId, bool isTierPoint)
        {
            DataSet dsPro = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_ListPropPlay_TheoWin");
            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                db.AddInParameter(dbCommand, "@TierBucketViewID ", DbType.Int32, tierBucketViewId);
                db.AddInParameter(dbCommand, "@DisplayChoice ", DbType.Boolean, isTierPoint);
            }
            try
            {
                dsPro = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProPlaytheowin", "PlayerDAL", ex.Message);
            }

            return dsPro;

        }

        /// <summary>
        /// Gets the universal player identifier.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public static string GetUniversalPlayerID(long PlayerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Player_GetByKey");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    return (string)ds.Tables[0].Rows[0]["UniversalPlayerID"];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUniversalPlayerID", "PlayerDAL", ex.Message);
            }
            return "";
        }

        /// <summary>
        /// Gets the player hotel is checked in.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public static bool GetPlayerHotel_IsCheckedIN(long playerID, string groupList)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_IsPlayerCheckedIn(" + playerID + "," + "'" + groupList.Replace("'","''") + "'" + ")");
            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerHotel_IsCheckedIN", "PlayerDAL", ex.Message);
            }

            return result;

        }

        /// <summary>
        /// Gets the player wallet account.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static bool IsPlayerAccountWallet(long playerID)
        {
            bool result = false;
            try
            {
                if (playerID != 0)
                {
                    var playerFlags = GetPlayerFlagTypes(playerID);
                    result = !playerFlags.IsNullOrEmpty() 
                        && playerFlags.Any(x=> x.Equals(PlayerFlagType.Wallet.GetDescription(),StringComparison.InvariantCultureIgnoreCase));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "EnrollmentDAL", ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Gets the player PBTCash flag.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static bool IsPlayerHavingPBTCash(long playerID)
        {
            bool result = false;
            try
            {
                if (playerID != 0)
                {
                    var playerFlags = GetPlayerFlagTypes(playerID);
                    result = !playerFlags.IsNullOrEmpty()
                        && playerFlags.Any(x => x.Equals(PlayerFlagType.PBTCash.GetDescription(), StringComparison.InvariantCultureIgnoreCase));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "EnrollmentDAL", ex.ToString());
            }
            return result;
        }

        /// <summary>
        /// Gets the player hotel is logged in.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public bool GetPlayerHotel_IsLoggedIN(long playerID, long propertyID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_IsPlayerLoggedIn(" + playerID + "," + propertyID + ")");
            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerHotel_IsLoggedIN", "PlayerDAL", ex.Message);
            }

            return result;

        }

        /// <summary>
        /// Gets the player hotel is advance booking available.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public bool GetPlayerHotel_IsAdvanceBookingAvailable(long playerID, long propertyID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetSqlStringCommand(UPCOMING_TRIP_QUERY + playerID + COMMA + propertyID + CLOSING_BRACKET);
            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(ADVANCE_BOOKING_AVAILABLE_METHOD, CLASS_NAME, ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Gets the player hotel is player in house.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public bool GetPlayerHotel_IsPlayerInHouse(long playerID, long propertyID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetSqlStringCommand("SELECT dbo.fn_IsPlayerInHouse(" + playerID + "," + propertyID + ")");
            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("fn_IsPlayerInHouse", "PlayerDAL", ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Players the bad profile details.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet PlayerBadProfileDetails(long playerID)
        {
            DataSet dsPlayerId = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_IncompleteProfile_Get");
            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            }
            try
            {
                dsPlayerId = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerBadProfileDetails", "PlayerDAL", ex.Message);
            }

            return dsPlayerId;

        }

        /// <summary>
        /// Determines whether [has scheduled tours] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [has scheduled tours] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool HasScheduledTours(long playerID)
        {
            DataSet dsPlayerId = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand(HAS_SCHEDULED_TOURS_PROCEDURE);
            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
            }
            try
            {
                dsPlayerId = db.ExecuteDataSet(dbCommand);
                return (dsPlayerId.Tables.Count > 0) && (dsPlayerId.Tables[0].Rows.Count > 0);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(HAS_SCHEDULED_TOUR_METHOD, CLASS_NAME, ex.Message);
            }
            return false;
        }

        /// <summary>
        /// Determines whether [is player pin locked] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player pin locked] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerPinLocked(long playerID)
        {
            DataSet dsPlayerPin = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_PlayerPin_IsLocked");
            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
            }
            try
            {
                dsPlayerPin = db.ExecuteDataSet(dbCommand);
                return (dsPlayerPin.Tables.Count > 0) && (dsPlayerPin.Tables[0].Rows.Count > 0);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(HAS_SCHEDULED_TOUR_METHOD, CLASS_NAME, ex.Message);
            }
            return false;
        }


        /// <summary>
        /// Players the deceased.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerDeceased(long playerID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand(PLAYER_DECEASED_PROCEDURE);
            try
            {
                if (playerID != 0)
                {
                    db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
                    result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(PLAYER_DECEASED_METHOD, CLASS_NAME, ex.Message);
            }

            return result;

        }

        /// <summary>
        /// Archived the players.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>

        public bool PlayerArchived(long playerID)
        {
            bool result = false;
            var playerData = new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand(PLAYER_ARCHIVED_PROCEDURE);
            try
            {
                if (playerID != 0)
                {
                    db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
                    playerData = db.ExecuteDataSet(dbCommand).Tables[0];
                    result = Convert.ToBoolean(playerData.Rows[0]["Archived"]);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(PLAYER_ARCHIVED_METHOD, CLASS_NAME, ex.ToString());
            }

            return result;

        }
        /// <summary>
        /// Determines whether [is temporary player] [the specified player identifier].
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is temporary player] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsTempPlayer(long playerID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand(CHECK_TEMP_PLAYER_PROCEDURE);
            try
            {
                if (playerID != 0)
                {
                    db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
                    result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(IS_TEMP_PLAYER_METHOD, CLASS_NAME, ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Players the donot contact.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerDonotContact(long playerID)
        {
            bool result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand(DO_NOT_CONTACT_PROCEDURE);
            if (playerID != 0)
            {
                db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
            }
            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(DO_NOT_CONTACT_METHOD, CLASS_NAME, ex.Message);
            }

            return result;
        }

        #region Adjust Player Tier
        /// <summary>
        /// Gets the adjust player tier lookup.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetAdjustPlayerTierLookup(long playerID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_AdjustTierLookup");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAdjustPlayerTierLookup", "PlayerDAL", ex.Message);
            }
            return ds;
        }
        /// <summary>
        /// Gets the tier reason lookup.
        /// </summary>
        /// <returns></returns>
        public static DataSet GetTierReasonLookup()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_TierReason_Get");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierReasonLookup", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the override reasons.
        /// </summary>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public static DataSet GetOverrideReasons(long? overrideTypeId)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_OverrideReason_Get");
            if (overrideTypeId == null)
            {
                db.AddInParameter(dbCommand, "@OverrideTypeId", DbType.Int64, DBNull.Value);
            }
            else
            {
                db.AddInParameter(dbCommand, "@OverrideTypeId", DbType.Int64, overrideTypeId);
            }
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOverrideReasons", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Usps the uc x void reason get all.
        /// </summary>
        /// <returns></returns>
        public static DataSet USP_UC_X_VoidReason_GetAll()
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_VoidReason_GetAll");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_X_VoidReason_GetAll", "FormDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the tier lock type lookup.
        /// </summary>
        /// <returns></returns>
        public static DataSet GetTierLockTypeLookup()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_TierLockType_Get");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierLockTypeLookup", "PlayerDAL", ex.Message);
            }
            return ds;
        }
        /// <summary>
        /// Adjusts the player tier.
        /// </summary>
        /// <param name="UvplayerID">The uvplayer identifier.</param>
        /// <param name="tierID">The tier identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="locktypeID">The locktype identifier.</param>
        /// <param name="txtdate">The txtdate.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <param name="propCode">The property code.</param>
        /// <returns></returns>
        public DataSet AdjustPlayerTier(long playerID, long tierID, long reasonID, long locktypeID, DateTime? txtdate, string strUserName, long? sourcePropertyID, string userId, string authorizerID, string propCode = null)
        {
            DataSet ret = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_TierManualAdjust_mrg");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, tierID);
            if (reasonID != 0) db.AddInParameter(dbCommand, "@TierReasonID", DbType.Int64, reasonID);
            db.AddInParameter(dbCommand, "@TierLockTypeID", DbType.Int64, locktypeID);
            if (txtdate != null)
            {
                db.AddInParameter(dbCommand, "@GiftExpireDate", DbType.DateTime, txtdate);
            }
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@Source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, sourcePropertyID);
            db.AddInParameter(dbCommand, "@UserName", DbType.String, userId);

            db.AddParameter(dbCommand, "@returnvalue", DbType.Int64, ParameterDirection.ReturnValue, string.Empty, DataRowVersion.Default, null);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    ret = db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                }

            }
            catch (Exception ex)
            {
                ret = null;
                ErrorLoggerDAL.ErrorLog("AdjustPlayerTier", "PlayerDAL", ex.Message);

            }
            return ret;



        }
        /// <summary>
        /// Gets the first tier gift.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetFirstTierGift(long playerID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_TierGift_GetFirst");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetFirstTierGift", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        #endregion

        #region Link, Unlink Player
        /// <summary>
        /// Gets the link reason lookup.
        /// </summary>
        /// <returns></returns>
        public static DataSet GetLinkReasonLookup()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_LinkedPlayerReason_Get");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLinkReasonLookup", "PlayerDAL", ex.Message);
            }
            return ds;
        }
        /// <summary>
        /// Gets the linked player.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetLinkedPlayer(long playerID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerLink_GetByPlayerID");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLinkedPlayer", "PlayerDAL", ex.Message);
            }
            return ds;
        }
        /// <summary>
        /// Lookups the linked player.
        /// </summary>
        /// <param name="universalplayerID">The universalplayer identifier.</param>
        /// <returns></returns>
        public static DataSet LookupLinkedPlayer(string universalplayerID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerLink_LookupPlayerID");
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalplayerID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LookupLinkedPlayer", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Verifies the player linking.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="linkedplayerID">The linkedplayer identifier.</param>
        /// <param name="PlayerLinkType">Type of the player link.</param>
        /// <returns></returns>
        public static DataSet VerifyPlayerLinking(long playerID, long linkedplayerID, long PlayerLinkType)
        {
            DataSet ret = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerLink_IsValid");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@LinkedPlayerID", DbType.Int64, linkedplayerID);
            db.AddInParameter(dbCommand, "@PlayerLinkTypeId", DbType.Int64, PlayerLinkType);
            try
            {
                ret = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("VerifyPlayerLinking", "PlayerDAL", ex.Message);
            }
            return ret;
        }
        /// <summary>
        /// Verifies the player linking enrollment.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="linkedplayerID">The linkedplayer identifier.</param>
        /// <param name="PlayerLinkType">Type of the player link.</param>
        /// <returns></returns>
        public static DataSet VerifyPlayerLinkingEnrollment(long playerID, long linkedplayerID, long PlayerLinkType)
        {
            DataSet ret = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerLink_IsValid_Enrollment");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@LinkedPlayerID", DbType.Int64, linkedplayerID);
            db.AddInParameter(dbCommand, "@PlayerLinkTypeId", DbType.Int64, PlayerLinkType);
            try
            {
                ret = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("VerifyPlayerLinkingEnrollment", "PlayerDAL", ex.Message);
            }
            return ret;
        }

        /// <summary>
        /// Updates the linked player.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="linkedplayerId">The linkedplayer identifier.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="playerLinkTypeId">The player link type identifier.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <param name="str_sourcePropertyID">The string source property identifier.</param>
        /// <param name="str_userId">The string user identifier.</param>
        /// <param name="str_authorizerID">The string authorizer identifier.</param>
        /// <returns></returns>
        public static DataSet UpdateLinkedPlayer(long playerId, long linkedplayerId, bool active, long playerLinkTypeId, string strUserName, long str_sourcePropertyID, string str_userId, string str_authorizerID)
        {
            DataSet ret = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerLink_InsUpd"))
                    {
                        db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                        db.AddInParameter(dbCommand, "@LinkedPlayerID", DbType.Int64, linkedplayerId);
                        if (playerLinkTypeId == 0)
                            db.AddInParameter(dbCommand, "@LinkTypeID", DbType.Int64, DBNull.Value);
                        else
                            db.AddInParameter(dbCommand, "@LinkTypeID", DbType.Int64, playerLinkTypeId);
                        db.AddInParameter(dbCommand, "@active", DbType.Boolean, active);
                        db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, strUserName);
                        db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
                        db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, str_sourcePropertyID);
                        db.AddInParameter(dbCommand, "@userId", DbType.String, str_userId);
                        db.AddInParameter(dbCommand, "@authorizerID", DbType.String, str_userId);
                        db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);

                        ret = db.ExecuteDataSet(dbCommand);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ret = null;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "PlayerDAL", ex.Message);

            }

            return ret;
        }
        /// <summary>
        /// Process tier of player
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="propertyId"></param>
        /// <param name="bucketId"></param>
        /// <param name="isDemoteOnRecalc"></param>
        public static void ProcessTierEvaluation(long playerId, long propertyId, int bucketId, bool isDemoteOnRecalc)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
              
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_TierPromoteDemote_mrg"))
                    {
                        db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                        db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);                      
                        db.AddInParameter(dbCommand, "@BucketID", DbType.Int32, bucketId);
                        db.AddInParameter(dbCommand, "@DemoteOnRecalFlag", DbType.Boolean, isDemoteOnRecalc);
                        db.AddInParameter(dbCommand, "@Source", DbType.String, StaticGlobalValues._source);

                        db.ExecuteNonQuery(dbCommand);
                        scope.Complete();
                    }
                   
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "PlayerDAL", ex.Message);
            }
        }
        #endregion

        #region Choice Credit Spend History
        /// <summary>
        /// Gets the player choice credit spend history.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public static List<ChoiceCreditSpendHistory> GetPlayerChoiceCreditSpendHistory(long playerID)
        {
            List<ChoiceCreditSpendHistory> list = new List<ChoiceCreditSpendHistory>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_ChoiceCreditSpend");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        ChoiceCreditSpendHistory one = new ChoiceCreditSpendHistory();
                        one.PlayerID = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        one.RedeemDate = DataParser.GetSafeDateTime(dataReader, "RedeemDate", DateTime.MinValue);
                        one.SpendType = DataParser.GetSafeString(dataReader, "SpendType", string.Empty);
                        one.SpendInfo = DataParser.GetSafeString(dataReader, "SpendInfo", string.Empty);
                        one.RedeemAmount = DataParser.GetSafeDecimal(dataReader, "RedeemAmount", 0);
                        list.Add(one);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerChoiceCreditSpendHistory", "PlayerDAL", ex.Message);
            }
            return list;
        }
        #endregion

        #region Player Update

        /// <summary>
        /// Updates the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns></returns>
        public static long UpdatePlayer(PlayerInfo playerInfo)
        {
            long playerId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Player_Update");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerInfo.PlayerId);
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, playerInfo.UniversalPlayerId);
            db.AddInParameter(dbCommand, "@FirstName", DbType.String, playerInfo.FIRSTNAME);
            db.AddInParameter(dbCommand, "@MiddleName", DbType.String, playerInfo.MIDDLENAME);
            db.AddInParameter(dbCommand, "@LastName", DbType.String, playerInfo.LASTNAME);
            db.AddInParameter(dbCommand, "@Suffix", DbType.String, playerInfo.Suffix);
            db.AddInParameter(dbCommand, "@PreferredName", DbType.String, playerInfo.Preffered);
            db.AddInParameter(dbCommand, "@FullName", DbType.String, playerInfo.DisplayName);
            db.AddInParameter(dbCommand, "@PlayerVIP", DbType.Boolean, playerInfo.IsPlayerVIP);
            db.AddInParameter(dbCommand, "@Hosted", DbType.Boolean, playerInfo.IsHosted);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, playerInfo.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, playerInfo.CreatedDate);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, playerInfo.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, playerInfo.CreatedDate);
            db.AddInParameter(dbCommand, "@HexValue", DbType.String, playerInfo.HexValue);
            db.AddInParameter(dbCommand, "@BirthDate", DbType.DateTime, playerInfo.DATEOFBIRTH);
            db.AddInParameter(dbCommand, "@TitleID", DbType.Int64, playerInfo.TitleId);
            try
            {
                playerId = Convert.ToInt64(db.ExecuteScalar(dbCommand));

                if (playerInfo.Addresses != null && playerInfo.Addresses.Count > 0)
                {
                    foreach (var address in playerInfo.Addresses)
                    {
                        address.PlayerId = playerId;
                        UpdatePlayerAddress(address);
                    }
                }

                if (playerInfo.Phones != null && playerInfo.Phones.Count > 0)
                {
                    foreach (var phone in playerInfo.Phones)
                    {
                        phone.PlayerId = playerId;
                        UpdatePlayerPhone(phone);
                    }
                }

                if (playerInfo.Emails != null && playerInfo.Emails.Count > 0)
                {
                    foreach (var email in playerInfo.Emails)
                    {
                        email.PlayerId = playerId;
                        UpdatePlayerEmail(email);
                    }
                }

                if (playerInfo.Identities != null && playerInfo.Identities.Count > 0)
                {
                    foreach (var identity in playerInfo.Identities)
                    {
                        identity.PlayerId = playerId;
                        UpdatePlayerIdentification(identity);
                    }
                }

                if (playerInfo.OptIns != null && playerInfo.OptIns.Count > 0)
                {
                    foreach (var optin in playerInfo.OptIns)
                    {
                        optin.PlayerId = playerId;
                        UpdatePlayerOptIn(optin);
                    }
                }

                if (playerInfo.Languages != null && playerInfo.Languages.Count > 0)
                {
                    foreach (var language in playerInfo.Languages)
                    {
                        language.PlayerId = playerId;
                        UpdatePlayerLanguage(language);
                    }
                }

                if (playerInfo.Signature != null)
                {
                    playerInfo.Signature.PlayerId = playerId;
                    UpdatePlayerSignature(playerInfo.Signature);
                }

                if (playerInfo.Tier != null)
                {
                    playerInfo.Tier.PlayerId = playerId;
                    UpdatePlayerTier(playerInfo.Tier);
                }

                if (playerInfo.Pin != null)
                {
                    playerInfo.Pin.PlayerId = playerId;
                    UpdatePlayerPin(playerInfo.Pin);
                }

                if (playerInfo.IsDiscreet)
                {
                    UpdatePlayerDiscreet(playerInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayer", "PlayerDAL", ex.Message);
            }
            return playerId;
        }

        /// <summary>
        /// Updates the player address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        public static long UpdatePlayerAddress(PlayerAddress address)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Update");
            db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, address.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, address.PlayerId);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@Address3", DbType.String, address.Address3);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);
            db.AddInParameter(dbCommand, "@StateCodeID", DbType.Int64, address.StateCodeID);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
            db.AddInParameter(dbCommand, "@ZipPlusFour", DbType.String, address.ZipPlusFour);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, address.AddressTypeID);
            if (address.CountryCodeID > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, address.CountryCodeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, address.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, address.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, address.CreatedDate);
            db.AddInParameter(dbCommand, "@MunicipalityID", DbType.String, address.MunicipalityId);
            db.AddInParameter(dbCommand, "@CityID", DbType.Int64, address.CityId);
            db.AddInParameter(dbCommand, "@BarnagayID", DbType.Int64, address.BarnagayId);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, address.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, address.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, address.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerAddress", "PlayerDAL", ex.Message);
            }
            return addressId;
        }

        /// <summary>
        /// Updates the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns></returns>
        public static long UpdatePlayerPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Update");
            db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.Int64, phone.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            db.AddInParameter(dbCommand, "@PhoneCountry", DbType.String, phone.PhoneCountry);
            db.AddInParameter(dbCommand, "@CallToPhone", DbType.Boolean, phone.CallToPhone);
            db.AddInParameter(dbCommand, "@ExcludePhone", DbType.Boolean, phone.ExcludePhone);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, phone.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, phone.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, phone.CreatedDate);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, phone.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, phone.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, phone.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerPhone", "PlayerDAL", ex.Message);
            }
            return phoneId;
        }

        /// <summary>
        /// Updates the player email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        public static long UpdatePlayerEmail(PlayerEmail email)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Update");
            db.AddInParameter(dbCommand, "@PlayerEmailID", DbType.Int64, email.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            db.AddInParameter(dbCommand, "@EmailTypeID", DbType.Int64, email.EmailTypeId);
            db.AddInParameter(dbCommand, "@ExcludeEmail", DbType.Boolean, email.ExcludeEmail);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, email.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, email.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, email.CreatedDate);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, email.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, email.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, email.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerEmail", "PlayerDAL", ex.Message);
            }
            return emailId;
        }

        /// <summary>
        /// Updates the player identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns></returns>
        public static long UpdatePlayerIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Identification_Update");
            db.AddInParameter(dbCommand, "@PlayerIdentificationID", DbType.Int64, identity.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, identity.PlayerId);
            db.AddInParameter(dbCommand, "@IDNumber", DbType.String, identity.IDNumber);
            if (identity.ExpireDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, identity.ExpireDate);
            db.AddInParameter(dbCommand, "@IdentificationTypeID", DbType.Int64, identity.IdentificationTypeId);
            if (identity.Gender != "-1")
                db.AddInParameter(dbCommand, "@Gender", DbType.String, identity.Gender);
            if (identity.CountryCodeId > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, identity.CountryCodeId);
            if (identity.StateCodeId > 0)
                db.AddInParameter(dbCommand, "@StateCodeID", DbType.Int64, identity.StateCodeId);
            db.AddInParameter(dbCommand, "@IDVerify", DbType.Boolean, identity.IDVerify);
            if (identity.IDVerifyDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@IDVerifyDate", DbType.DateTime, identity.IDVerifyDate);
            if (identity.NationalityId > 0)
                db.AddInParameter(dbCommand, "@NationalityID", DbType.Int64, identity.NationalityId);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, identity.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, identity.CreatedDate);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, identity.Primary);
            try
            {
                identificationId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                if (identity.IDImage != null)
                {
                    UpdatePlayerIDImage(identity);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerIdentification", "PlayerDAL", ex.Message);
            }
            return identificationId;
        }

        /// <summary>
        /// Updates the player signature.
        /// </summary>
        /// <param name="signature">The signature.</param>
        /// <returns></returns>
        public static long UpdatePlayerSignature(PlayerSignature signature)
        {
            long signId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Signature_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, signature.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, signature.PlayerId);
            db.AddInParameter(dbCommand, "@Signature", DbType.Binary, signature.Signature);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, signature.Active);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, signature.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, signature.CreatedDate);
            try
            {
                signId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerIdentification", "PlayerDAL", ex.Message);
            }
            return signId;
        }

        /// <summary>
        /// Updates the player opt in.
        /// </summary>
        /// <param name="optIn">The opt in.</param>
        /// <returns></returns>
        public static long UpdatePlayerOptIn(PlayerOptin optIn)
        {
            long optinId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Optin_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, optIn.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, optIn.PlayerId);
            db.AddInParameter(dbCommand, "@OptinTypeId", DbType.Int64, optIn.OptinTypeId);
            db.AddInParameter(dbCommand, "@MultipleOptinTypeId", DbType.AnsiString, optIn.MultipleOptinTypeId);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, optIn.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, optIn.CreatedDate);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, optIn.UpdatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, optIn.UpdatedDate);
            try
            {
                optinId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerOptIn", "PlayerDAL", ex.Message);
            }
            return optinId;
        }

        /// <summary>
        /// Updates the player tier.
        /// </summary>
        /// <param name="tier">The tier.</param>
        /// <returns></returns>
        public static long UpdatePlayerTier(PlayerTier tier)
        {
            long tierId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Tier_Update");
            db.AddInParameter(dbCommand, "@PlayerTierID", DbType.Int64, tier.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, tier.PlayerId);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, tier.TierID);
            db.AddInParameter(dbCommand, "@EarnedDate", DbType.DateTime, tier.EarnedDate);
            db.AddInParameter(dbCommand, "@ExpirationDate", DbType.DateTime, tier.ExpirationDate);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, tier.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, tier.CreatedDate);
            try
            {
                tierId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerTier", "PlayerDAL", ex.Message);
            }
            return tierId;
        }

        /// <summary>
        /// Updates the player pin.
        /// </summary>
        /// <param name="pin">The pin.</param>
        /// <returns></returns>
        public static long UpdatePlayerPin(EnrollPlayerPin pin)
        {
            long pinId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerPin_Update");
            db.AddInParameter(dbCommand, "@PlayerPINID", DbType.Int64, pin.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, pin.PlayerId);
            db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, pin.PropertyID);
            db.AddInParameter(dbCommand, "@PlayerPin", DbType.String, pin.PlayerPIN);
            db.AddInParameter(dbCommand, "@PinActive", DbType.Boolean, pin.PINActive);
            db.AddInParameter(dbCommand, "@TransDateTime", DbType.DateTime, pin.TransDateTime);
            db.AddInParameter(dbCommand, "@TransStation", DbType.String, pin.TransStation);
            db.AddInParameter(dbCommand, "@TransEmployee", DbType.String, pin.TransEmployee);
            db.AddInParameter(dbCommand, "@GamingDateTime", DbType.DateTime, pin.GamingDateTime);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, pin.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, pin.CreatedDate);
            try
            {
                pinId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerPin", "PlayerDAL", ex.Message);
            }
            return pinId;
        }

        /// <summary>
        /// Updates the player discreet.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns></returns>
        public static long UpdatePlayerDiscreet(PlayerInfo playerInfo)
        {
            long discId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Discreet_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, playerInfo.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerInfo.PlayerId);
            db.AddInParameter(dbCommand, "@IsAdded", DbType.Boolean, playerInfo.IsDiscreet);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, playerInfo.CreatedBy);
            try
            {
                discId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerDiscreet", "PlayerDAL", ex.Message);
            }
            return discId;
        }

        /// <summary>
        /// Updates the player language.
        /// </summary>
        /// <param name="language">The language.</param>
        /// <returns></returns>
        public static long UpdatePlayerLanguage(PlayerLanguage language)
        {
            long languageId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Language_InsUpd");
            db.AddInParameter(dbCommand, "@MultipleLanguageId", DbType.String, language.MultipleLanguageId);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, language.PlayerId);
            db.AddInParameter(dbCommand, "@LanguageID", DbType.Int64, language.LanguageId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, language.Active);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, language.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, language.CreatedDate);
            try
            {
                languageId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerLanguage", "PlayerDAL", ex.Message);
            }
            return languageId;
        }

        /// <summary>
        /// Updates the player physical desc.
        /// </summary>
        /// <param name="playerPhysicalDesc">The player physical desc.</param>
        /// <returns></returns>
        public static long UpdatePlayerPhysicalDesc(PlayerPhysicalDesc playerPhysicalDesc)
        {
            long playerPhysicalId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PhysicalDesc_Update");
            db.AddInParameter(dbCommand, "@PlayerPhysicalDescID", DbType.Int64, playerPhysicalDesc.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerPhysicalDesc.PlayerID);
            db.AddInParameter(dbCommand, "@GenderType", DbType.String, playerPhysicalDesc.GenderType);
            db.AddInParameter(dbCommand, "@PlayerHeight", DbType.String, playerPhysicalDesc.PlayerHeight);
            db.AddInParameter(dbCommand, "@PlayerWeight", DbType.String, playerPhysicalDesc.PlayerWeight);
            db.AddInParameter(dbCommand, "@PlayerHairColor", DbType.String, playerPhysicalDesc.PlayerHairColor);
            db.AddInParameter(dbCommand, "@PlayerEyeColor", DbType.String, playerPhysicalDesc.PlayerEyeColor);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, playerPhysicalDesc.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, playerPhysicalDesc.CreatedDate);
            try
            {
                playerPhysicalId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerPhysicalDesc", "PlayerDAL", ex.Message);
            }

            return playerPhysicalId;
        }
        #endregion Player Update

        /// <summary>
        /// Gets the player complete detail.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetPlayerCompleteDetail(long playerId)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_GetPlayerDetailsByID");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
            }
            try
            {
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerCompleteDetail", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        #region Insert Operation
        /// <summary>
        /// Inserts the player address.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        public static long InsertPlayerAddress(PlayerAddress address)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, address.PlayerId);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@Address3", DbType.String, address.Address3);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);
            db.AddInParameter(dbCommand, "@StateCodeID", DbType.Int64, address.StateCodeID);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
            db.AddInParameter(dbCommand, "@ZipPlusFour", DbType.String, address.ZipPlusFour);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, address.AddressTypeID);
            if (address.CountryCodeID > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, address.CountryCodeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, address.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, address.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, address.CreatedDate);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, address.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, address.CreatedDate);
            db.AddInParameter(dbCommand, "@MunicipalityID", DbType.String, address.MunicipalityId);
            db.AddInParameter(dbCommand, "@CityID", DbType.Int64, address.CityId);
            db.AddInParameter(dbCommand, "@BarnagayID", DbType.Int64, address.BarnagayId);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, address.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, address.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, address.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CreatePlayerAddress", "EnrollPlayerDAL", ex.Message);
            }
            return addressId;
        }

        /// <summary>
        /// Inserts the player phone.
        /// </summary>
        /// <param name="phone">The phone.</param>
        /// <returns></returns>
        public static long InsertPlayerPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            if (phone.PhoneAreaCode != null)
                db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            db.AddInParameter(dbCommand, "@PhoneCountry", DbType.String, phone.PhoneCountry);
            db.AddInParameter(dbCommand, "@CallToPhone", DbType.Boolean, phone.CallToPhone);
            db.AddInParameter(dbCommand, "@ExcludePhone", DbType.Boolean, phone.ExcludePhone);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, phone.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, phone.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, phone.CreatedDate);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, phone.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, phone.CreatedDate);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, phone.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, phone.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, phone.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CreatePlayerPhone", "EnrollPlayerDAL", ex.Message);
            }
            return phoneId;
        }

        /// <summary>
        /// Inserts the player email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        public static long InsertPlayerEmail(PlayerEmail email)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            db.AddInParameter(dbCommand, "@EmailTypeID", DbType.Int64, email.EmailTypeId);
            db.AddInParameter(dbCommand, "@ExcludeEmail", DbType.Boolean, email.ExcludeEmail);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, email.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, email.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, email.CreatedDate);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, email.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, email.CreatedDate);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, email.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, email.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, email.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CreatePlayerEmail", "EnrollPlayerDAL", ex.Message);
            }
            return emailId;
        }

        /// <summary>
        /// Inserts the player identification.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns></returns>
        public static long InsertPlayerIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Identification_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, identity.PlayerId);
            db.AddInParameter(dbCommand, "@IDNumber", DbType.String, identity.IDNumber);
            if (identity.ExpireDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, identity.ExpireDate);
            if (identity.Gender != "-1")
                db.AddInParameter(dbCommand, "@Gender", DbType.String, identity.Gender);
            db.AddInParameter(dbCommand, "@IdentificationTypeID", DbType.Int64, identity.IdentificationTypeId);
            if (identity.CountryCodeId > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, identity.CountryCodeId);
            if (identity.StateCodeId > 0)
                db.AddInParameter(dbCommand, "@StateCodeID", DbType.Int64, identity.StateCodeId);
            db.AddInParameter(dbCommand, "@IDVerify", DbType.Boolean, identity.IDVerify);
            if (identity.IDVerifyDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@IDVerifyDate", DbType.DateTime, identity.IDVerifyDate);
            if (identity.NationalityId > 0)
                db.AddInParameter(dbCommand, "@NationalityID", DbType.Int64, identity.NationalityId);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, identity.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, identity.CreatedDate);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, identity.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, identity.CreatedDate);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, identity.Primary);
            try
            {
                identificationId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                if (identity.IDImage != null)
                {
                    identity.ID = identificationId;
                    UpdatePlayerIDImage(identity);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CreatePlayerIdentification", "PlayerDAL", ex.Message);
            }
            return identificationId;
        }

        /// <summary>
        /// Updates the player identifier image.
        /// </summary>
        /// <param name="identity">The identity.</param>
        /// <returns></returns>
        public static long UpdatePlayerIDImage(PlayerIdentification identity)
        {
            long signId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_IDImages_Update");
            db.AddInParameter(dbCommand, "@PlayerIdentificationID", DbType.Int64, identity.ID);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, identity.UpdatedBy);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, identity.PlayerId);
            db.AddInParameter(dbCommand, "@IDImage", DbType.Binary, identity.IDImage);
            try
            {
                signId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerIDImage", "PlayerDAL", ex.Message);
            }
            return signId;
        }


        /// <summary>
        /// Inserts the player signature.
        /// </summary>
        /// <param name="signature">The signature.</param>
        /// <returns></returns>
        public static long InsertPlayerSignature(PlayerSignature signature)
        {
            long signId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Signature_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, signature.PlayerId);
            db.AddInParameter(dbCommand, "@Signature", DbType.Binary, signature.Signature);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, signature.Active);
            db.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, signature.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, signature.CreatedDate);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, signature.CreatedBy);
            db.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, signature.CreatedDate);
            try
            {
                signId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CreatePlayerIdentification", "EnrollPlayerDAL", ex.Message);
            }
            return signId;
        }



        /// <summary>
        /// Inserts the player discreet.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns></returns>
        public static long InsertPlayerDiscreet(PlayerInfo playerInfo)
        {
            long discId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Discreet_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerInfo.PlayerId);
            db.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, playerInfo.CreatedBy);
            db.AddInParameter(dbCommand, "@DateAdded", DbType.DateTime, playerInfo.CreatedDate);
            try
            {
                discId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CreatePlayerDiscreet", "EnrollPlayerDAL", ex.Message);
            }
            return discId;
        }

        #endregion

        #region GetIdentificationDetails
        /// <summary>
        /// Gets the indentification validation check.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetIndentificationValidationCheck(long playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_IDENTIFICATION_CHECKEXPIRE");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetIndentificationValidationCheck", "USP_UC_PL_IDENTIFICATION_CHECKEXPIRE", ex.Message);
            }
            return ds;
        }
        #endregion

        #region GetTempPlayerDetails
        /// <summary>
        /// Gets the temporary player details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public static DataSet GetTempPlayerDetails(long playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CheckTempPlayer");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTempPlayerDetails", "USP_UC_PL_CheckTempPlayer", ex.Message);
            }
            return ds;
        }
        #endregion

        #region GetTempAddressFlagDetail - SA

        /// <summary>
        /// Checks the temporary address flag.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public static bool CheckTempAddressFlag(long PlayerID)
        {
            bool result = false;
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_TempAddress_Flag");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckTempAddressFlag", "PlayerDAL", ex.Message);
            }
            return result;
        }

        #endregion

        #region GetPlayerFlagDetails
        /// <summary>
        /// Gets the player flag ut details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public static DataTable GetPlayerFlagUtDetails(long playerId, long PropertyID)
        {
            DataSet dsReservationDetail = new DataSet();
            DataTable dt = null;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Get_UtFlagDetails");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, PropertyID);
            }
            try
            {
                dsReservationDetail = db.ExecuteDataSet(dbCommand);
                if (dsReservationDetail != null && dsReservationDetail.Tables != null && dsReservationDetail.Tables.Count > 0)
                {
                    dt = dsReservationDetail.Tables[0];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerFlagUtDetails", "PlayerDAL", ex.Message);
            }
            return dt;
        }
        /// <summary>
        /// Gets the player flag ld details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerFlagLDDetails(long playerId, long PropertyID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerLodgingStatus");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, PropertyID);
            }
            try
            {
                ds = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerFlagLDDetails", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the ParticipantTypes , whether the given player is either an earner or redeemer or both.
        /// </summary>
        /// <param name="playerId">Playerid whose ParticipantType has to be determined.</param>
        /// <param name="propertyID">propertyID for which the Corporate Reward ,to whom player is associated,is configured to be redeemed.</param>
        /// <returns>
        /// Dictionary with status of Earner and Redeemer flags respectively.
        /// </returns>
        public CorporateRewardInfo GetPlayerFlagParticipantTypeDetails(long playerId, long propertyID)
        {
            CorporateRewardInfo RewardDetails = new CorporateRewardInfo();
            RewardDetails.AssociatedPlayers = new List<PlayerInfo>();
            Dictionary<string, bool> flagDetails = new Dictionary<string, bool>() { { "Earner", false }, { "Redeemer", false } };
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);

            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_CheckRewardParticipantType");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, propertyID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        RewardDetails.AssociatedPlayers.Add(
                            new PlayerInfo()
                            {
                                PlayerId = playerId,
                                IsEarner = DataParser.GetSafeBool(dataReader, "IsEarner", false),
                                IsRedeemer = DataParser.GetSafeBool(dataReader, "IsRedeemer", false)
                            }
                         );

                        RewardDetails.CorporateRewardID = DataParser.GetSafeLong(dataReader, "CorporateRewardID", 0);
                        RewardDetails.Name = DataParser.GetSafeString(dataReader, "CorporateRewardName", "");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerFlagParticipantTypeDetails", "PlayerDAL", ex.Message);
            }
            return RewardDetails;
        }

        #endregion

        /// <summary>
        /// Determines whether this instance [can print expire date] the specified ln player identifier.
        /// </summary>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <returns>
        ///   <c>true</c> if this instance [can print expire date] the specified ln player identifier; otherwise, <c>false</c>.
        /// </returns>
        public static bool CanPrintExpireDate(long lnPlayerID)
        {
            bool canPrintExpireDate = false;
            try
            {
                long tierId = 0;
                DataSet ds = new DataSet();
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_PL_Tier_GetFirst");
                db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, lnPlayerID);

                try
                {
                    ds = db.ExecuteDataSet(Dbcmd);
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (ds.Tables[0].Rows[0]["TierID"] == DBNull.Value)
                                tierId = 0;
                            else
                                tierId = Convert.ToInt64(ds.Tables[0].Rows[0]["TierID"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("GetPlayerTier", "HAPrint", ex.Message);
                }
                ds = GetTier(tierId);

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    canPrintExpireDate = Convert.ToBoolean(ds.Tables[0].Rows[0]["PrintExpirationDate"]);
                }
            }
            catch (Exception)
            {
                canPrintExpireDate = false;
            }

            return canPrintExpireDate;
        }

        /// <summary>
        /// Gets the tier.
        /// </summary>
        /// <param name="tierId">The tier identifier.</param>
        /// <returns></returns>
        public static DataSet GetTier(long tierId)
        {
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand Dbcmd = db.GetStoredProcCommand("usp_UC_X_Tier_GetAllByFilter");
            db.AddInParameter(Dbcmd, "TierID", DbType.Int64, tierId);
            try
            {
                ds = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLowestTier", "HAPrint", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Gets the configuration details by configuration code.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <returns></returns>
        public static string GetConfigDetailsByConfigCode(string configCode)
        {
            string Result = string.Empty;
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand Dbcmd = db.GetStoredProcCommand("dbo.USP_UC_X_Config_Get");
            db.AddInParameter(Dbcmd, "@ConfigCode", DbType.String, configCode);
            try
            {
                ds = db.ExecuteDataSet(Dbcmd);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Result = ds.Tables[0].Rows[0]["ConfigValue1"].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUniversalPlayerIDByCardNumber", "PlayerDAL", ex.Message);
            }

            return Result;
        }

        public static long InsertCardTrackData(string TrackData, long playerID, string userId)
        {
            long result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand Dbcmd = db.GetStoredProcCommand("dbo.USP_UC_PL_ExternalID_CardTrackIns");
            db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, playerID);
            db.AddInParameter(Dbcmd, "TrackData", DbType.String, TrackData);
            db.AddInParameter(Dbcmd, "CreatedBy", DbType.String, userId);
            try
            {
                result = Convert.ToInt64(db.ExecuteScalar(Dbcmd));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCardTrackData", "PlayerDAL", ex.Message);
            }
            return result;
        }

        public static DataSet CheckDuplicateEncoreId(long playerId, string enrollcoreId, string CardString)
        {
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand Dbcmd = db.GetStoredProcCommand("dbo.USP_UC_PL_CheckDuplicateEncoreID");
            db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, playerId);
            db.AddInParameter(Dbcmd, "EncoreID", DbType.String, enrollcoreId);
            db.AddInParameter(Dbcmd, "CardString", DbType.String, CardString);
            try
            {
                ds = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckDuplicateEncoreId", "PlayerDAL", ex.Message);
            }
            return ds;
        }

        public static string GetUniversalPlayerByEncoreID(string EncoreID)
        {
            string Result = string.Empty;
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand Dbcmd = db.GetStoredProcCommand("dbo.USP_UC_PL_ExternalID_GetUniversalPlayerByEncoreID");
            db.AddInParameter(Dbcmd, "@ExternalID", DbType.String, EncoreID);
            try
            {
                ds = db.ExecuteDataSet(Dbcmd);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Result = ds.Tables[0].Rows[0]["UniversalPlayerID"].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUniversalPlayerByEncoreID", "PlayerDAL", ex.Message);
            }

            return Result;
        }

        /// <summary>
        /// Atis the outbound add dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        public DataSet ATIOutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate)
        {
            return OutboundAddDeceasedMessage(playerID, propertyID, StatusCode, stopEffectiveDate, stopActive, CreatedBy, CreatedDate, PROC_STOPMODIFYATIOUTBOUND);
        }


        /// <summary>
        /// Ballies the outbound add dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        public DataSet BALLYOutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate)
        {
            return OutboundAddDeceasedMessage(playerID, propertyID, StatusCode, stopEffectiveDate, stopActive, CreatedBy, CreatedDate, PROC_STOPMODIFYBALLYOUTBOUND);
        }

        /// <summary>
        /// Outbounds the add dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="stopEffectiveDate">The stop effective date.</param>
        /// <param name="stopActive">if set to <c>true</c> [stop active].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="procName">Name of the proc.</param>
        /// <returns></returns>
        private DataSet OutboundAddDeceasedMessage(long playerID, long propertyID, string StatusCode, DateTime stopEffectiveDate, bool stopActive, string CreatedBy, DateTime CreatedDate, string procName)
        {
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database database = factory.Create(XCCnnString);
            DbCommand dbCommand = database.GetStoredProcCommand(procName);
            database.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
            database.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, propertyID);
            database.AddInParameter(dbCommand, PARAM_STATUSCODE, DbType.String, StatusCode);
            database.AddInParameter(dbCommand, PARAM_STOPEFFECTIVE, DbType.DateTime, stopEffectiveDate);
            database.AddInParameter(dbCommand, PARAM_STOPACTIVE, DbType.Boolean, stopActive);
            database.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, CreatedDate);
            database.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, CreatedBy);
            database.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, CreatedDate);
            database.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, CreatedBy);
            try
            {
                 ds = database.ExecuteDataSet(dbCommand);             
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(OUTBOUNDADDDAPMESSAGE, this.GetType().Name, ex.Message);
                throw;
            }
            return ds;
        }

        /// <summary>
        /// Atis the outbound remove dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        public DataSet ATIOutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate)
        {
            return OutboundRemoveDeceasedMessage(playerID, propertyID, StatusCode, CreatedBy, CreatedDate, PROC_STOPREMOVEATIOUTBOUND);
        }

        /// <summary>
        /// Ballies the outbound remove dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <returns></returns>
        public DataSet BALLYOutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate)
        {
            return OutboundRemoveDeceasedMessage(playerID, propertyID, StatusCode, CreatedBy, CreatedDate, PROC_STOPREMOVEBALLYOUTBOUND);
        }

        /// <summary>
        /// Outbounds the remove dap message.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="StatusCode">The status code.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="procName">Name of the proc.</param>
        /// <returns></returns>
        private DataSet OutboundRemoveDeceasedMessage(long playerID, long propertyID, string StatusCode, string CreatedBy, DateTime CreatedDate, string procName)
        {
            DataSet ds = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database database = factory.Create(XCCnnString);
            DbCommand dbCommand = database.GetStoredProcCommand(procName);
            database.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, playerID);
            database.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, propertyID);
            database.AddInParameter(dbCommand, PARAM_STATUSCODE, DbType.String, StatusCode);
            database.AddInParameter(dbCommand, PARAM_CREATEDDATE, DbType.DateTime, CreatedDate);
            database.AddInParameter(dbCommand, PARAM_CREATEDBY, DbType.String, CreatedBy);
            database.AddInParameter(dbCommand, PARAM_UPDATEDDATE, DbType.DateTime, CreatedDate);
            database.AddInParameter(dbCommand, PARAM_UPDATEDBY, DbType.String, CreatedBy);
            try
            {
                ds = database.ExecuteDataSet(dbCommand);               
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(OUTBOUNDREMOVEDAPMESSAGE, this.GetType().Name, ex.Message);
                throw;
            }
            return ds;
        }

        /// <summary>
        /// Gets the other player properties.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="SysSupportedName">Name of the system supported.</param>
        /// <returns></returns>
        public List<long> GetOtherPlayerProperties(long? PropertyID = null, long? PlayerID = null, string SysSupportedName = null)
        {
            List<long> propertyList = new List<long>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand(PROC_GETOTHERPLAYERPROPERTIES);
            db.AddInParameter(dbCommand, PARAM_PLAYER_ID, DbType.Int64, PlayerID);
            db.AddInParameter(dbCommand, PARAM_PROPERTY_ID, DbType.Int64, PropertyID);
            db.AddInParameter(dbCommand, PARAM_SYSSUPPORTEDNAME, DbType.String, SysSupportedName);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                            propertyList.Add(Convert.ToInt64(dataReader[nameof(PropertyID)]));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GETOTHERPLAYERPROPERTIES, this.GetType().Name, ex.Message);
            }
            return propertyList;
        }

        internal static string ConvertFromNineDigitPlayerID(string uvPlayerId)
        {
            string universalId = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ConvertFromNineDigitPlayerID");

            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, uvPlayerId);

            try
            {
                universalId = Convert.ToString(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ConvertFromNineDigitPlayerID", "PlayerDAL", ex.Message);
            }

            return universalId;
        }

        public KioskUrl GetKioskUrl(string userName, string domainName)
        {
            KioskUrl kioskUrl = new KioskUrl();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbcommand = db.GetStoredProcCommand("OLKG.usp_UC_X_LookupURLs_Sel");

            db.AddInParameter(dbcommand, "@UserName", DbType.String, userName);
            db.AddInParameter(dbcommand, "@DomainName", DbType.String, domainName);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbcommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            kioskUrl.Browser = DataParser.GetSafeString(dataReader, "Browser", string.Empty);
                            kioskUrl.EncryptedUrl = DataParser.GetSafeString(dataReader, "EncryptedURL", string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GETOTHERPLAYERPROPERTIES, this.GetType().Name, ex.Message);
            }

            return kioskUrl;
        }

    }
}