using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Transactions;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace BUSINESS.DAL
{
    /// <summary>
    /// CRUD Operation for Prize Return
    /// </summary>
    public class AwardPrizeReturnDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;

        private const string AWA_USPUCPL_RedeemPrizes = "awa.USP_UC_PL_RedeemedPrizes";
        private const string AWA_UCPL_PrizeReturn = "AWA.USP_UC_PL_PrizeReturn";
        private const string AWA_UCPL_PrizeRedemptionDetail_ByID = "awa.USP_UC_PL_PrizeRedemptionDetail_PrizeRedemptionID";
        private const string AWA_UCPL_PrizeRedemptionDetail_UpdateDropShip = "AWA.USP_UC_PL_PrizeRedemptionDetail_UpdateDropShip";
        private const string AWA_UCPL_PrizeRedemptionDetail_UpdateFulfilled = "AWA.USP_UC_PL_PrizeRedemptionDetail_UpdateFulfilled";
        private const string PlayerId = "@PlayerID";
        private const string EventId = "@EventID";
        private const string PrizeRedemptionID = "@PrizeRedemptionID";
        private const string ID = "ID";
        private const string PlayerID = "@PlayerID";
        private const string User = "@User";
        private const string Location = "@Location";
        private const string Adjustinventory = "@Adjustinventory";
        private const string DefaultPropertyID = "@DefaultPropertyID";
        private const string PropertyID = "@PropertyID";
        private const string PropertyDateTime = "@PropertyDateTime";
        private const string IsDropshipable = "@IsDropshipable";
        private const string IsFulFilled = "@IsFulFilled";
        private const string RedeemedTransactionID = "RedeemedTransactionID";
        private const string ReturnedTransactionID = "ReturnedTransactionID";

        #endregion

        #region Constructor
        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public AwardPrizeReturnDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region Get Data Operations

        /// <summary>
        /// Get list of events that contain returnable prizes for a selected player
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// Event Name, Event ID as DataSet
        /// </returns>
        public DataSet GetPlayerRedeemedEvents(long playerId)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("awa.USP_UC_PL_RedeemedEventList");
                _db.AddInParameter(dbCommand, PlayerId, DbType.Int64, playerId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeReturnDAL", "GetPlayerRedeemedEvents", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get list of redeemed prizes that are eligible for return for a selected player
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns>
        /// Redeemed Prize’s ID, the prize name, status and quantity as DataSet
        /// </returns>
        public DataSet GetRedeemedPrizesByPlayer(long eventId, long playerId)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand(AWA_USPUCPL_RedeemPrizes);
                _db.AddInParameter(dbCommand, PlayerId, DbType.Int64, playerId);
                _db.AddInParameter(dbCommand, EventId, DbType.Int64, eventId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeReturnDAL", "GetRedeemedPrizesByPlayer", ex);
            }
            return ds;
        }

        /// <summary>
        /// Gets the prize redemption detail by prize redeem identifier.
        /// </summary>
        /// <param name="prizeRedemptionID">The prize redemption identifier.</param>
        /// <returns></returns> 
        public List<PrizeRedemptionDetail> GetPrizeRedemptionDetailByPrizeRedeemID(long prizeRedemptionID, long prizeId = 0)
        {
            List<PrizeRedemptionDetail> prizeRedemptionDetail = new List<PrizeRedemptionDetail>();
            

            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand cmd = db.GetStoredProcCommand(AWA_UCPL_PrizeRedemptionDetail_ByID);
                db.AddInParameter(cmd, "@PrizeRedemptionID", DbType.Int64, prizeRedemptionID);
                if(prizeId>0)
                {
                    db.AddInParameter(cmd, "@PrizeID", DbType.Int64, prizeId);
                }
                ds = db.ExecuteDataSet(cmd);
                if(ds != null && ds.Tables[0]!=null && ds.Tables[0].Rows.Count > 0)
                {
                    for ( int i =0;i< ds.Tables[0].Rows.Count; i ++)
                    {
                        PrizeRedemptionDetail redemptionDetail = new PrizeRedemptionDetail();
                        redemptionDetail = new PrizeRedemptionDetail();
                        redemptionDetail.ID = Convert.ToInt64(ds.Tables[0].Rows[i][ID]);
                        redemptionDetail.RedeemedTransactionID = string.IsNullOrEmpty( ds.Tables[0].Rows[i][RedeemedTransactionID].ToString())? 0 : Convert.ToInt64(ds.Tables[0].Rows[i][RedeemedTransactionID]); 
                        redemptionDetail.ReturnedTransactionID = string.IsNullOrEmpty(ds.Tables[0].Rows[i][ReturnedTransactionID].ToString())? 0 : Convert.ToInt64(ds.Tables[0].Rows[i][ReturnedTransactionID]);                       
                        prizeRedemptionDetail.Add(redemptionDetail);
                    }
                } 
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "GetPrizeRedemptionDetailByPrizeRedeemID", ex);
            }
            return prizeRedemptionDetail;           
        }
        #endregion

        #region Insert/Update/Delete Operations
       
        /// <summary>
        /// Updates the type of the drop ship.
        /// </summary>
        /// <param name="prizeRedeemIDs">The prize redeem i ds.</param>
        /// <param name="isDropshipable">if set to <c>true</c> [is dropshipable].</param>
        /// <returns></returns>
        public long UpdateDropShipType(string prizeRedeemIDs, bool isDropshipable)
        {
            long result = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = _db.GetStoredProcCommand(AWA_UCPL_PrizeRedemptionDetail_UpdateDropShip))
                    {
                        PopulatePrizeReturnCommand(prizeRedeemIDs, dbCommand);
                        _db.AddInParameter(dbCommand, IsDropshipable, DbType.Boolean, isDropshipable);
                        result = _db.ExecuteNonQuery(dbCommand);
                        scope.Complete();
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "UpdateFulFilledStatus", ex);
                throw;
            }          
        }

        /// <summary>
        /// Updates the ful filled status.
        /// </summary>
        /// <param name="prizeRedeemIDs">The prize redeem i ds.</param>
        /// <param name="isFulFilled">if set to <c>true</c> [is ful filled].</param>
        /// <returns></returns>
        public long UpdateFulFilledStatus(string prizeRedeemIDs, bool isFulFilled)
        {
            long result = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = _db.GetStoredProcCommand(AWA_UCPL_PrizeRedemptionDetail_UpdateFulfilled))
                    {
                        PopulatePrizeReturnCommand(prizeRedeemIDs, dbCommand);
                        _db.AddInParameter(dbCommand, IsFulFilled, DbType.Boolean, isFulFilled);
                        result = _db.ExecuteNonQuery(dbCommand);
                        scope.Complete();
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PrizeRedemptionDAL", "UpdateFulFilledStatus", ex);
                throw;
            }
        }


        /// <summary>
        /// Inserts the return prize.
        /// </summary>
        /// <param name="prizeRedeemIDs">The prize redeem i ds.</param>
        /// <param name="isFulFilled">if set to <c>true</c> [is ful filled].</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="location">The location.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="defaultPropertyId">The default property identifier.</param>
        /// <param name="adjustmentIDs">The adjustment ids.</param>
        /// <returns></returns>
        public long InsertReturnPrize(string prizeRedeemIDs, string userName, string location, long playerID, ref string _errormessage )
        {
            long saved = 0;      
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = _db.GetStoredProcCommand(AWA_UCPL_PrizeReturn))
                    {
                        PopulatePrizeReturnCommand(prizeRedeemIDs, dbCommand);
                        _db.AddInParameter(dbCommand, PlayerID, DbType.Int64, playerID);
                        _db.AddInParameter(dbCommand, User, DbType.AnsiString, userName);
                        _db.AddInParameter(dbCommand, Location, DbType.AnsiString, location);
                        saved = _db.ExecuteNonQuery(dbCommand);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                _errormessage = "Error";
                saved = 0;
                _logger.InsertLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "AwardPrizeDetailDAL", ex);
            }
            return saved;
        }


        public DataTable CreateTVPRedemptionDetailsID(string redemptionDetailsIds)
        {
            string[] ids = redemptionDetailsIds.Split(',');
            DataTable dtRedemptionDetailsIds = new DataTable();
            dtRedemptionDetailsIds.Columns.Add("PrizeRedemptionDetailID", typeof(long));
            foreach (var val in ids)
            {
                DataRow dr = dtRedemptionDetailsIds.NewRow();
                dr["PrizeRedemptionDetailID"] = val;
                dtRedemptionDetailsIds.Rows.Add(dr);
            }
            return dtRedemptionDetailsIds;

        }

        private void PopulatePrizeReturnCommand(string prizeRedemptionIds, System.Data.Common.DbCommand dbCommand)
        {
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(_db.ConnectionString);
            database.AddInParameter(dbCommand, "@PrizeRedemptionDetailIDs", SqlDbType.Structured, CreateTVPRedemptionDetailsID(prizeRedemptionIds));
        }
        #endregion
    }
}
