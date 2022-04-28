using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using SubSonic.Schema;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Reflection;
using BUSINESS.Interfaces;
using System.Transactions;

namespace BUSINESS.DAL
{
    /// <summary>
    /// Dal Layer for Fetching the Rating Slot Game Exception.
    /// </summary>
    public class ExcessiveCoinRatingDAL : IExcessiveCoinRatingDAL
    {
        #region Constants        
        private const string GET_RATING_SLOT_EXCEPTION_ALL = "dbo.usp_UCPLRatingSlotGameException_sel";
        private const string GET_IGNORED_SLOT_EXCEPTION_PROC = "dbo.usp_UC_PL_RatingSlotGameExceptionHist_GetIgnored";
        private const string USP_UC_PL_PROCESSRATINGSLOTGAMEEXCEPTION = "dbo.usp_UC_PL_ProcessRatingSlotGameException";
        private const string TOP_PARAM_PROC = "@Top";
        private const string SKIP_PARAM_PROC = "@Skip";
        private const string CREDITS_WAGERED = "CreditsWagered";
        private const string CREDITS_WON = "CreditsWon";
        private const string DENOM_ID = "DenomID";
        private const string START_DATE_TIME = "StartDateTime";
        private const string END_DATE_TIME = "EndDateTime";
        private const string STATUS = "Status";
        private const string TIME_PLAYED = "TimePlayed";
        private const string RATING_ID = "RatingID";
        private const string NEWRATING_ID = "NewRatingID";
        private const string MACHINE_ID = "MachineID";
        private const string GAME_TYPE = "GameType";
        private const string Universal_PlayerID = "UniversalPlayerID";
        private const string PropertyName = "PropertyName";
        #endregion

        #region Get All Excessive Coin

        /// <summary>
        /// Gets all excessive coin.
        /// </summary>
        /// <param name="top">The top.</param>
        /// <param name="skip">The skip.</param>
        /// <returns></returns>
        public List<UC_PL_RatingSlotGameException> GetAllExcessiveCoin(int top, int skip, string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate, int? PropertyId = null, string MachineId = null, string Status = null)
        {
            List<UC_PL_RatingSlotGameException> dsExceptionRatings = new List<UC_PL_RatingSlotGameException>();            
            try
            {

                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand(GET_RATING_SLOT_EXCEPTION_ALL);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID == "" ? null : UniversalPlayerID);
                db.AddInParameter(dbCommand, "@StartDateTime", DbType.DateTime,  StartDate);
                db.AddInParameter(dbCommand, "@EndDateTime", DbType.DateTime,  EndDate);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyId > 0 ? PropertyId : null);
                db.AddInParameter(dbCommand, "@MachineID", DbType.String, MachineId == "" ? null : MachineId);                
                db.AddInParameter(dbCommand, "@Status", DbType.String, Status == "" ? null: Status);
                db.AddInParameter(dbCommand, TOP_PARAM_PROC, DbType.Int64, top);
                db.AddInParameter(dbCommand, SKIP_PARAM_PROC, DbType.Int64, skip);
               
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        UC_PL_RatingSlotGameException objException = new UC_PL_RatingSlotGameException();
                        objException.CreditsWagered = DataParser.GetSafeDecimal(dataReader, CREDITS_WAGERED, 0);
                        objException.CreditsWon = DataParser.GetSafeDecimal(dataReader, CREDITS_WON, 0);
                        objException.DenomID = DataParser.GetSafeDecimal(dataReader, DENOM_ID, 0);
                        objException.EndDateTime = DataParser.GetSafeDateTime(dataReader, END_DATE_TIME, DateTime.MinValue);
                        objException.GameType = DataParser.GetSafeString(dataReader, GAME_TYPE, string.Empty);
                        objException.MachineID = DataParser.GetSafeString(dataReader, MACHINE_ID, string.Empty);
                        objException.RatingID = DataParser.GetSafeLong(dataReader, RATING_ID, 0);
                        if (Status == "Processed")
                        {
                            objException.OldRatingID =  DataParser.GetSafeLong(dataReader, NEWRATING_ID, 0);                           
                        }
                        else
                        {
                            objException.OldRatingID = DataParser.GetSafeLong(dataReader, RATING_ID, 0);
                        }
                        

                        objException.StartDateTime = DataParser.GetSafeDateTime(dataReader, START_DATE_TIME, DateTime.MinValue);
                        objException.TimePlayed = DataParser.GetSafeInt(dataReader, TIME_PLAYED, 0);
                        objException.Status = DataParser.GetSafeString(dataReader, STATUS, string.Empty);
                        objException.UniversalPlayerID = DataParser.GetSafeString(dataReader, Universal_PlayerID, string.Empty).Trim();
                        objException.PropertyName = DataParser.GetSafeString(dataReader, PropertyName, string.Empty);
                        objException.isKey = false;
                        dsExceptionRatings.Add(objException);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            
            return dsExceptionRatings;
        }
        #endregion

        #region Get All Exception Rating
        /// <summary>
        /// Get All Exception Rating
        /// </summary>
        /// <param name="UniversalPlayerID"></param>
        /// <param name="StartDate"></param>
        /// <param name="EndDate"></param>
        /// <returns></returns>
        public List<UC_PL_RatingSlotGameException> GetAllExceptionRating(string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate)
        {
            List<UC_PL_RatingSlotGameException> dsExceptionRatings = new List<UC_PL_RatingSlotGameException>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_RatingSlotGameExceptionHist_GetAll");
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID == "" ? null : UniversalPlayerID);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, StartDate == DateTime.MinValue ? null : StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, EndDate == DateTime.MinValue ? null : EndDate);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        UC_PL_RatingSlotGameException objException = new UC_PL_RatingSlotGameException();
                        objException.CreditsWagered = DataParser.GetSafeDecimal(dataReader, "CreditsWagered", 0);
                        objException.CreditsWon = DataParser.GetSafeDecimal(dataReader, "CreditsWon", 0);
                        objException.DenomID = DataParser.GetSafeDecimal(dataReader, "DenomID", 0);
                        objException.EndDateTime = DataParser.GetSafeDateTime(dataReader, "EndDateTime", DateTime.MinValue);
                        objException.GameType = DataParser.GetSafeString(dataReader, "GameType", string.Empty);
                        objException.MachineID = DataParser.GetSafeString(dataReader, "MachineID", string.Empty);
                        objException.OldRatingID = DataParser.GetSafeLong(dataReader, "OldRatingID", 0);
                        objException.RatingID = DataParser.GetSafeLong(dataReader, "RatingID", 0);
                        objException.StartDateTime = DataParser.GetSafeDateTime(dataReader, "StartDateTime", DateTime.MinValue);
                        objException.TimePlayed = DataParser.GetSafeInt(dataReader, "TimePlayed", 0);
                        objException.Status = DataParser.GetSafeString(dataReader, "Status", string.Empty);
                        objException.UniversalPlayerID = DataParser.GetSafeString(dataReader, Universal_PlayerID, string.Empty).Trim();
                        objException.isKey = false;
                        dsExceptionRatings.Add(objException);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllExceptionRating", "ExcessiveCoinRatingDAL", ex.Message);
            }
            return dsExceptionRatings;
        }
        #endregion

        #region Get All Ignored Exception Rating
        /// <summary>
        /// Gets all ignored exception rating.
        /// </summary>
        /// <param name="UniversalPlayerID"></param>
        /// <param name="StartDate"></param>
        /// <param name="EndDate"></param>
        /// <returns></returns>
        public List<UC_PL_RatingSlotGameException> GetAllIgnoredExceptionRating(string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate)
        {
            List<UC_PL_RatingSlotGameException> dsExceptionRatings = new List<UC_PL_RatingSlotGameException>();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand(GET_IGNORED_SLOT_EXCEPTION_PROC);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID == "" ? null : UniversalPlayerID);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, StartDate == DateTime.MinValue ? null : StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, EndDate == DateTime.MinValue ? null : EndDate);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        UC_PL_RatingSlotGameException objException = new UC_PL_RatingSlotGameException();
                        objException.CreditsWagered = DataParser.GetSafeDecimal(dataReader, CREDITS_WAGERED, 0);
                        objException.CreditsWon = DataParser.GetSafeDecimal(dataReader, CREDITS_WON, 0);
                        objException.DenomID = DataParser.GetSafeDecimal(dataReader, DENOM_ID, 0);
                        objException.EndDateTime = DataParser.GetSafeDateTime(dataReader, END_DATE_TIME, DateTime.MinValue);
                        objException.GameType = DataParser.GetSafeString(dataReader, GAME_TYPE, string.Empty);
                        objException.MachineID = DataParser.GetSafeString(dataReader, MACHINE_ID, string.Empty);
                        objException.RatingID = DataParser.GetSafeLong(dataReader, RATING_ID, 0);
                        objException.StartDateTime = DataParser.GetSafeDateTime(dataReader, START_DATE_TIME, DateTime.MinValue);
                        objException.TimePlayed = DataParser.GetSafeInt(dataReader, TIME_PLAYED, 0);
                        objException.Status = DataParser.GetSafeString(dataReader, STATUS, string.Empty);
                        objException.UniversalPlayerID = DataParser.GetSafeString(dataReader, Universal_PlayerID, string.Empty).Trim();
                        objException.isKey = false;
                        dsExceptionRatings.Add(objException);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return dsExceptionRatings;
        }
        #endregion


        #region Get Exception Rating by Status
        /// <summary>
        /// Bind Rating Exception Coin By Key
        /// </summary>
        /// <param name="RatingID"></param>
        /// <returns></returns>
        public DataSet BindRatingExceptionCoinByKey(long RatingID)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_RatingSlotGameException_GetByKey");
                db.AddInParameter(dbCommand, "@RatingId", DbType.Int64, RatingID);
                ds= db.ExecuteDataSet(dbCommand);
      
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatingExceptionCoinByKey", "ExcessiveCoinRatingDAL", ex.ToString());
            }
            return ds;
        }
        #endregion

        #region Update Status

        public DataSet UpdateExceptionStatus(DataTable RatingIDs, string Status,string Createdby)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PROCESSRATINGSLOTGAMEEXCEPTION))
                    {
                        database.AddInParameter(dbCommand, "@Ratings", SqlDbType.Structured, RatingIDs);
                        database.AddInParameter(dbCommand, "@Status", DbType.String, Status);
                        database.AddInParameter(dbCommand, "@CreatedBy", DbType.String, Createdby);                        
                        ds = database.ExecuteDataSet(dbCommand);
                    }
                    scope.Complete();
                }
            }catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "ExcessiveCoinRatingDAL", ex.ToString());
            }
            return ds;
        }

        public static int IgnoreExceptionStatus(DataTable RatingIDs, string Status, string Createdby)
        {
            int result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PROCESSRATINGSLOTGAMEEXCEPTION))
                    {
                        database.AddInParameter(dbCommand, "@Ratings", SqlDbType.Structured, RatingIDs);
                        database.AddInParameter(dbCommand, "@Status", DbType.String, Status);
                        database.AddInParameter(dbCommand, "@CreatedBy", DbType.String, Createdby);
                        result = database.ExecuteNonQuery(dbCommand);
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, "ExcessiveCoinRatingDAL", ex.ToString());
            }
            return result;
        }

        #endregion
    }
}
