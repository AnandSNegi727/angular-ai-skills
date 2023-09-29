using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace BUSINESS.DAL
{
    /// <summary>
    /// CRUD Operation for Prize Redemption
    /// </summary>
    public class PrizeRedemptionDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        private const string UNIVERSAL_ID = "@UniversalPlayerID";
        private const string EVENT_ID = "@EventID";
        private const string PRIZER_REDEMPTION_ID = "@PrizeRedemptionId";
        private const string PLAYER_ID = "@PlayerID";
        private const string PLAYER_EXISTANCE = "@PlayerExistance";
        private const string OVERRIDE_TYPE_ID = "@OverrideTypeId";


        // PROCS 
        private const string AWA_USPUCPLPlayerInfo_Get = "awa.usp_UC_PL_PlayerInfo_Get";
        private const string AWA_USPUCPLGetPlayerEvents = "awa.USP_UC_PL_GetPlayerEvents";
        private const string AWA_USPUCPLGetPlayerEventPrizes = "awa.USP_UC_PL_GetPlayerEventPrizes";
        private const string AWA_USPUCPLPrintRedeemedPrizesGet = "awa.usp_UC_PL_PrintRedeemedPrizes_Get";
        private const string USP_UCPLPLAYEREXISTS = "dbo.[USP_UC_PL_Player_Exists]";
        private const string USP_UCXOVERRIDEREASONGET = "dbo.usp_UC_X_OverrideReason_Get";


        #endregion

        #region Constructor
        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public PrizeRedemptionDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
        }
        #endregion

        #region Get Data Operations
        /// <summary>
        /// Get player information
        /// </summary>
        /// <param name="universalPlayerId"></param>
        /// <returns>PlayerID, Player Name, Tier, Reward Points and Free Slot Play / Comp Value</returns>
        public DataSet GetPlayerInfo(string universalPlayerId)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USPUCPLPlayerInfo_Get);
                _db.AddInParameter(dbCommand, UNIVERSAL_ID, DbType.AnsiString, universalPlayerId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeReturnDAL", "GetPlayerInfo", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get event in the list contains one or more prizes the player is eligible to redeem.
        /// </summary>
        /// <param name="universalPlayerId"></param>
        /// <returns>Event Name, Event ID</returns>
        public DataSet GetPlayerEvents(string universalPlayerId)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USPUCPLGetPlayerEvents);
                _db.AddInParameter(dbCommand, UNIVERSAL_ID, DbType.AnsiString, universalPlayerId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "GetPlayerEvents", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Prize in the list the player is eligible to redeem.
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="universalPlayerId"></param>
        /// <returns>EventDefinitionPrizeID,PrizeID as PrizeInventoryID,PrizeName,FullfillmentCode,RequiredCost,BucketID, MaySplitFlag, MaxSplit, PrizeValue</returns>
        public DataSet GetEventPrizesByPlayer(long eventId, string universalPlayerId, long propertyId, bool hasDapOverridePermission = false)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USPUCPLGetPlayerEventPrizes);
                _db.AddInParameter(dbCommand, UNIVERSAL_ID, DbType.AnsiString, universalPlayerId);
                _db.AddInParameter(dbCommand, EVENT_ID, DbType.Int64, eventId);
                _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                _db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverridePermission);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "GetEventPrizesByPlayer", ex);
            }
            return ds;
        }

        public DataSet GetRedeemedPrizes(long prizeRedemptionId)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USPUCPLPrintRedeemedPrizesGet);
                _db.AddInParameter(dbCommand, PRIZER_REDEMPTION_ID, DbType.AnsiString, prizeRedemptionId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "GetRedeemedPrizes", ex);
            }
            return ds;
        }

        public long GetPlayerByID(string universalPlID)
        {
            long result = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(USP_UCPLPLAYEREXISTS);
                _db.AddInParameter(dbCommand, PLAYER_ID, DbType.String, universalPlID.Trim());
                SqlParameter _playerexists = new SqlParameter(PLAYER_EXISTANCE, 0);
                dbCommand.Parameters.Add(_playerexists);
                _playerexists.Direction = ParameterDirection.Output;
                _db.ExecuteNonQuery(dbCommand);
                result = Convert.ToInt64(dbCommand.Parameters[PLAYER_EXISTANCE].Value);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerID", "Prize Redemption Dal", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Gets the redeemed prizes reason.
        /// </summary>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public DataSet GetRedeemedPrizesReason(long overrideTypeId)
        {
            DataSet ds = new DataSet();
            try
            {
                using (DbCommand dbCommand = _db.GetStoredProcCommand(USP_UCXOVERRIDEREASONGET))
                {
                    _db.AddInParameter(dbCommand, OVERRIDE_TYPE_ID, DbType.Int64, overrideTypeId);
                    ds = _db.ExecuteDataSet(dbCommand);
                }
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PrizeRedemptionDAL", "GetRedeemedPrizesReason", ex.Message);
            }
            return ds;
        }

        #endregion

        #region Insert/Update/Delete Operations
        /// <summary>
        /// Validate Redemption
        /// </summary>
        /// <param name="prizeRedemption"></param>
        /// <returns>reason</returns>
        public DataSet ValidatePrizeRedemptions(long playerid, long prizeid, int quantity, bool dropship, long eventid, long bucketTypeID, long propertyId, bool hasDapOverridePermission = false)
        {
            var ds = new DataSet();

            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.usp_UC_AWA_ValidateRedemption");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerid);
                _db.AddInParameter(dbCommand, "@PrizeID", DbType.Int64, prizeid);
                _db.AddInParameter(dbCommand, "@Quantity", DbType.Int32, quantity);
                _db.AddInParameter(dbCommand, "@DropShip", DbType.Boolean, dropship);
                _db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventid);
                _db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                _db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, hasDapOverridePermission);
                ds = _db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "ValidatePrizeRedemptions", ex);
            }
            return ds;
        }

        /// <summary>
        /// Insert Redemption Master Entries
        /// </summary>
        /// <param name="prizeRedemption"></param>
        /// <returns>RedemptionID</returns>
        public long InsertPrizeRedemptions(PrizeRedemption prizeRedemption, ref Int64 _errorcode, ref string _errormessage, DateTime gameDate, DateTimeOffset propDto, int? groupMasterId)
        {
            long saved;
            try
            {

                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = _db.GetStoredProcCommand("AWA.usp_UCPLPrizeRedemption_mrg"))
                    {
                        PopulatePrizeRedemptionCommand(prizeRedemption, dbCommand, gameDate, propDto, groupMasterId);
                        _db.ExecuteNonQuery(dbCommand);
                        string output = _db.GetParameterValue(dbCommand, "@PrizeRedemptionID").ToString();
                        scope.Complete();
                        Int64.TryParse(output, out saved);
                        return saved;
                    }
                }
            }
            catch (Exception ex)
            {
                _errormessage = ex.Message;
                saved = 0;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "AwardPrizeDetailDAL", ex.ToString());
            }
            return saved;
        }

        private void PopulatePrizeRedemptionCommand(PrizeRedemption prizeRedemption, System.Data.Common.DbCommand dbCommand, DateTime gameDate, DateTimeOffset propertyDto, int? groupMasterId)
        {
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(_db.ConnectionString);
            database.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, prizeRedemption.PlayerID);
            database.AddInParameter(dbCommand, "@EventDefinitionID", DbType.Int64, prizeRedemption.EventDefinitionID);
            database.AddInParameter(dbCommand, "@RedemptionDate", DbType.DateTime, prizeRedemption.RedemptionDate);
            database.AddInParameter(dbCommand, "@RedeemedLocation", DbType.AnsiString, prizeRedemption.RedeemedLocation);
            database.AddInParameter(dbCommand, "@RedeemedBy", DbType.AnsiString, prizeRedemption.RedeemedBy);
            database.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, prizeRedemption.PropertyID);
            database.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, gameDate);
            database.AddInParameter(dbCommand, "@PropCurrentDto", DbType.DateTimeOffset, propertyDto);
            database.AddOutParameter(dbCommand, "@PrizeRedemptionID", DbType.Int64, 0);
            database.AddInParameter(dbCommand, "@PrizeRedeemptionDetail", SqlDbType.Structured, CreateTVP(prizeRedemption));
            if (groupMasterId.HasValue)
                database.AddInParameter(dbCommand, "@GroupMasterID", DbType.Int32, groupMasterId.Value);
        }

        private DataTable CreateTVP(PrizeRedemption prizeRedemption)
        {
            DataTable dt = new DataTable();
            if (prizeRedemption.RedemptionDetails.Any())
            {
                dt.Columns.Add("PrizeID", typeof(Int64));
                dt.Columns.Add("EventDefinitionPrizeID", typeof(Int64));
                dt.Columns.Add("RedemptionAmount", typeof(decimal));
                dt.Columns.Add("BucketViewID", typeof(Int16));
                dt.Columns.Add("PrizeSplit", typeof(bool));
                dt.Columns.Add("PrizeSplitAmount", typeof(string));
                dt.Columns.Add("Address1", typeof(string));
                dt.Columns.Add("Address2", typeof(string));
                dt.Columns.Add("Address3", typeof(string));
                dt.Columns.Add("City", typeof(string));
                dt.Columns.Add("State", typeof(string));
                dt.Columns.Add("PostalCode", typeof(string));
                dt.Columns.Add("Country", typeof(string));
                dt.Columns.Add("PhoneNumber", typeof(string));
                dt.Columns.Add("Email", typeof(string));
                dt.Columns.Add("IsChargable", typeof(bool));
                dt.Columns.Add("IsDropshipable", typeof(bool));

                foreach (var redemptionDetail in prizeRedemption.RedemptionDetails)
                {
                    int prizeQuatity = redemptionDetail.Quantity;
                    for (int i = 0; i < prizeQuatity; i++)
                    {
                        DataRow dr = dt.NewRow();
                        dr["PrizeID"] = redemptionDetail.PrizeID;
                        dr["EventDefinitionPrizeID"] = redemptionDetail.EventDefinitionPrizeID;
                        dr["RedemptionAmount"] = redemptionDetail.RedemptionAmount;
                        dr["BucketViewID"] = redemptionDetail.BucketViewID;
                        dr["PrizeSplit"] = redemptionDetail.PrizeSplit;
                        dr["PrizeSplitAmount"] = redemptionDetail.SplitValues;
                        dr["Address1"] = redemptionDetail.Address1;
                        dr["Address2"] = redemptionDetail.Address2;
                        dr["Address3"] = redemptionDetail.Address3;
                        dr["City"] = redemptionDetail.City;
                        dr["State"] = redemptionDetail.State;
                        dr["PostalCode"] = redemptionDetail.PostalCode;
                        dr["Country"] = redemptionDetail.Country;
                        dr["PhoneNumber"] = redemptionDetail.PhoneNumber;
                        dr["Email"] = redemptionDetail.Email;
                        dr["IsChargable"] = redemptionDetail.RedemptionAmount > 0 ? redemptionDetail.IsChargable : false;
                        dr["IsDropshipable"] = redemptionDetail.IsDropshipable;
                        dt.Rows.Add(dr);
                    }
                }

            }
            return dt;
        }


        public decimal GetBucketViewAdjustmentLimit(short bucketViewID, List<string> ADGroupNames)
        {
            var ds = new DataSet();
            decimal maxAdjustment = 0;
            List<ADGroupLimit> objLimit = new List<ADGroupLimit>();

            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("dbo.usp_ADGroupLimits_sel");
                _db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int16, bucketViewID);
                ds = _db.ExecuteDataSet(dbCommand);

                if (ds != null && ds.Tables[0] != null)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        ADGroupLimit aDGroupLimit = new ADGroupLimit();
                        aDGroupLimit.ADGroupLimitID = Convert.ToInt64(dr["ADGroupLimitID"]);
                        aDGroupLimit.ADGroupID = Convert.ToInt64(dr["ADGroupID"]);
                        aDGroupLimit.BucketViewID = Convert.ToInt16(dr["BucketViewID"]);
                        aDGroupLimit.MaxAdjustment = Convert.ToDecimal(dr["MaxAdjustment"]);
                        aDGroupLimit.ADGroupName = dr["ADGroupName"].ToString();
                        objLimit.Add(aDGroupLimit);
                    }
                }

                foreach (string groupName in ADGroupNames)
                {
                    decimal adjustmentLimit = objLimit.Where(x => x.ADGroupName.Equals(groupName, StringComparison.InvariantCultureIgnoreCase)).Select(x => x.MaxAdjustment).FirstOrDefault();
                    if (adjustmentLimit > maxAdjustment)
                    {
                        maxAdjustment = adjustmentLimit;
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "ValidatePrizeRedemptions", ex);
            }
            return maxAdjustment;
        }

        #endregion
    }
}