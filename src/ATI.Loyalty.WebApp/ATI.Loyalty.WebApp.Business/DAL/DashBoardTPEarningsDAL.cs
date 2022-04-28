using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using System.Transactions;

namespace HA.HALo.WebApp.Business
{
    public class DashBoardTPEarningsDAL: IDashboardTPEarningDAL
    {
        #region Constants

        private const string FLX_UC_PL_RatingOtherGames_getbyId = "FLX.UC_PL_RatingOtherGames_getbyId";
        private const string FLX_UC_PL_RatingHotel_getbyId = "FLX.UC_PL_RatingHotel_getbyId";

        #endregion

        #region GET Player Wise Tier Point Earnings

        public DataSet GetDashBoardTierPointRatingsTablesGamesGetById(long iRatingId)
        {
            DataSet dsTPDetails = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("UC_PL_RatingTableGames_getbyId");
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);

                dsTPDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDashBoardTierPointRatingsTablesGamesGetById", "DashBoardTPEarningsDAL", ex.Message);
            }
            return dsTPDetails;

        }
        //Code Added on Aug 10 2012
        public DataSet GetDashBoardTierPointRatingSlotGamesGetById(long iRatingId)
        {
            DataSet dsTPDetails = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("UC_PL_RatingSlotGames_getbyId");
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);

                dsTPDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDashBoardTierPointRatingSlotGamesGetById", "DashBoardTPEarningsDAL", ex.Message);
            }
            return dsTPDetails;

        }

        public DataSet GetDashBoardRatingRetailGetById(long iRatingId)
        {
            DataSet dsTPDetails = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_RatingRetail_Get");
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);

                dsTPDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDashBoardRatingRetailGetById", "DashBoardTPEarningsDAL", ex.Message);
            }
            return dsTPDetails;

        }

        /// <summary>
        /// Gets the dash board rating hotel get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public DataSet GetDashBoardRatingHotelGetById(long iRatingId)
        {
            DataSet dsTPDetails = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand(FLX_UC_PL_RatingHotel_getbyId);
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);

                dsTPDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDashBoardRatingHotelGetById", "DashBoardTPEarningsDAL", ex.Message);
            }

            return dsTPDetails;
        }

        /// <summary>
        /// Gets the dash board rating parimutuel get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public DataSet GetDashBoardRatingParimutuelGetById(long iRatingId)
        {
            DataSet dsTPDetails = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand(FLX_UC_PL_RatingOtherGames_getbyId);
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);

                dsTPDetails = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDashBoardRatingParimutuelGetById", "DashBoardTPEarningsDAL", ex.Message);
            }

            return dsTPDetails;
        }

        public DataSet GetDashBoardRatingOtherGetById(long iRatingId)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_RatingOtherGame_Get");
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, iRatingId);

                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDashBoardRatingOtherGetById", "DashBoardTPEarningsDAL", ex.Message);
            }

            return ds;
        }

        #endregion

        public void UpdatePendingEarningStatus(long pendingEarningId, char status,int userId, long propertyId, short interfaceID)
        {
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("EB.usp_PendingEarnings_upd");
                db.AddInParameter(dbCommand, "@PendingEarningID", DbType.Int64, pendingEarningId);
                db.AddInParameter(dbCommand, "@Status", DbType.AnsiStringFixedLength, status);
                db.AddInParameter(dbCommand, "@UserID", DbType.Int32, userId);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@InterfaceID", DbType.Int16, interfaceID);
                using (TransactionScope scope = new TransactionScope())
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePendingEarningStatus", "DashBoardTPEarningsDAL", ex.Message);
            }
        }
    }
}
