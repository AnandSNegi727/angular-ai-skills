using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using HA.Flex.DAL;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;
using System.Reflection;
using Entity;
using ATI.Loyalty.Common.Authentication;

namespace BUSINESS.DAL
{
    /// <summary>
    /// Awards Related Report Generation DAL
    /// </summary>
    public class AwardsReportDAL
    {
        #region Variables, Properties & Objects

        private readonly Database _db;
        private readonly LogDAL _logger;
        private const string AWA_USPPLEventRedemptionHistory = "AWA.usp_UC_PL_EventRedemptionHistory";
        private const string PLAYER_ID = "@PlayerID";
        private const string EVENT_DEFINITION_ID = "@EventDefinitionID";
        private const string FROM_DATE = "@FromDate";
        private const string TO_DATE = "@ToDate";
        private const string IS_RETURNED = "@IsReturned";
        private const string TOP = "@Top";
        private const string SKIP = "@Skip";



        #endregion

        #region Constructor
        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public AwardsReportDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region Get Data Operations
        /// <summary>
        /// Get Player Event/Prize Redemption History
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns>DataSet</returns>
        public List<PrizeRedemption> GetPlayerEventRedemptionHistory(long playerId, bool? isReturned, long eventDefinitionId, DateTime fromDate, DateTime toDate, int top = 50, int skip = 0)
        {
            var ds = new DataSet();
            var lstPrizeRedemptions = new List<PrizeRedemption>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 

            DbCommand dbCommand = db.GetStoredProcCommand(AWA_USPPLEventRedemptionHistory);
            db.AddInParameter(dbCommand, PLAYER_ID, DbType.Int64, playerId);
            if (eventDefinitionId > 0)
            {
                db.AddInParameter(dbCommand, EVENT_DEFINITION_ID, DbType.Int64, eventDefinitionId);
            }
            db.AddInParameter(dbCommand, IS_RETURNED, DbType.Boolean, isReturned);
            db.AddInParameter(dbCommand, FROM_DATE, DbType.DateTime, fromDate);
            db.AddInParameter(dbCommand, TO_DATE, DbType.DateTime, toDate);
            db.AddInParameter(dbCommand, TOP, DbType.Int32, top);
            db.AddInParameter(dbCommand, SKIP, DbType.Int32, skip);

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PrizeRedemption
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            RedemptionDate = DataParser.GetSafeDateTime(reader, "Date", DateTime.Now),
                            EventPrizeName = DataParser.GetSafeString(reader, "EventPrize", string.Empty),
                            EventName = DataParser.GetSafeString(reader, "EventName", string.Empty),
                            Status = DataParser.GetSafeString(reader, "Status", string.Empty),
                            User = DataParser.GetSafeString(reader, "User", string.Empty)
                        };
                        lstPrizeRedemptions.Add(data);
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.InsertLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex);
            }

            return lstPrizeRedemptions;

        }

        /// <summary>
        /// Get Inventory Adjustments
        /// </summary>
        /// <param name="eventDefinitionId"></param>
        /// <returns>DataSet</returns>
        public DataSet GetInventoryAdjustments(string eventDefinitionId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("AWA.Report_InventoryAdjustments");
                db.AddInParameter(dbCommand, "@eventDefinitionID", DbType.AnsiString, eventDefinitionId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Prize Drop Ship Address
        /// </summary>
        /// <param name="prizeId"></param>
        /// <param name="playerId"></param>
        /// <param name="eventDefinitionId"></param>
        /// <returns>DataSet</returns>
        public DataSet GetPrizeDropShipAddress(Int64 prizeId, Int64 playerId, Int64 eventDefinitionId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("AWA.Report_PrizeDropShipAddress");
                db.AddInParameter(dbCommand, "@PrizeID", DbType.Int64, prizeId);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@eventDefinitionID", DbType.Int64, eventDefinitionId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Redeemable Prizes
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns>DataSet</returns>
        public DataSet GetRedeemablePrizes(string playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("AWA.Report_RedeemablePrizes");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.AnsiString, playerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex);
            }
            return ds;
        }

        /// <summary>
        /// Get Returable Prizes
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns>DataSet</returns>
        public DataSet GetReturablePrizes(string playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("AWA.Report_ReturablePrizes");
                db.AddInParameter(dbCommand, "@PlayerID", DbType.AnsiString, playerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex);
            }
            return ds;
        }
        #endregion
    }
}
