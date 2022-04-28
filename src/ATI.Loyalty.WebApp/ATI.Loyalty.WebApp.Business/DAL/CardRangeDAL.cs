#region Namespaces

using System;
using Entity;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using HA.HALo.WebApp.Entity;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Shared;


#endregion Namespaces

namespace BUSINESS.DAL
{
    public class CardRangeDal
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public CardRangeDal()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region CRUD Operations
        public DataSet GetActiveCardRange()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRange_GetActive");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CardRangeDAL", "GetActiveCardRange", ex);
            }
            return ds;
        }

        public long CardRange_Insert(CardRange cardRange)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CardRange_Insert");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRange.ID);
            _db.AddInParameter(dbCommand, "@AccountID", DbType.AnsiString, cardRange.AccountID);
            _db.AddInParameter(dbCommand, "@CardRangeID", DbType.Int64, cardRange.CardRangeID);
            _db.AddInParameter(dbCommand, "@Selected", DbType.Boolean, cardRange.Selected);
            _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, cardRange.PlayerID);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, cardRange.CreatedBy);
            _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, cardRange.CreatedDate);
          
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CardRangeDAL", "CardRange_Insert", ex);
                saved = 0;
            }
            return saved;
        }

       public long CardRange_Update(CardRange cardRange)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CardRange_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRange.ID);
            _db.AddInParameter(dbCommand, "@AccountID", DbType.AnsiString, cardRange.AccountID);
            _db.AddInParameter(dbCommand, "@CardRangeID", DbType.Int64, cardRange.CardRangeID);
            _db.AddInParameter(dbCommand, "@Selected", DbType.Boolean, cardRange.Selected);
            _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, cardRange.PlayerID);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, cardRange.UpdatedBy);
            _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, cardRange.UpdatedDate);
           
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CardRangeTypeDAL", "CardRange_Update", ex);
                saved = 0;
            }
            return saved;
        }

       public long CardRange_Selected(string universalplayerid, long playerid, string updatedby)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CardRange_Selected");
            _db.AddInParameter(dbCommand, "@AccountID", DbType.AnsiString, universalplayerid);
            _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerid);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, updatedby);
           
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CardRangeTypeDAL", "CardRange_Selected", ex);
                saved = 0;
            }
            return saved;
        }
       public long CardRange_Delete(CardRange cardRange)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_CardRange_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRange.ID);
         
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
               
            }
            catch (Exception ex)
            {
                _logger.InsertLog("CardRangeDAL", "CardRange_Delete", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet Get_All(CardRange cardRange)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRange_GetAll");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRange.ID);
                _db.AddInParameter(dbCommand, "@AccountID", DbType.AnsiString, cardRange.AccountID);
                _db.AddInParameter(dbCommand, "@CardRangeID", DbType.Int64, cardRange.CardRangeID);
                _db.AddInParameter(dbCommand, "@Selected", DbType.Boolean, cardRange.Selected);
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, cardRange.PlayerID);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, cardRange.CreatedBy);
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, cardRange.CreatedDate);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, cardRange.UpdatedBy);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, cardRange.UpdatedDate);
               ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "Get_All", ex.Message);
            }
            return ds;
        }

        public DataSet GetByKey(CardRange cardRange)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRange_GetByKey");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRange.ID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "GetByKey", ex.Message);
            }
            return ds;
        }

        public DataSet GetCount(CardRange cardRange)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRange_GetCount");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRange.ID);
                _db.AddInParameter(dbCommand, "@AccountID", DbType.AnsiString, cardRange.AccountID);
                _db.AddInParameter(dbCommand, "@CardRangeID", DbType.Int64, cardRange.CardRangeID);
                _db.AddInParameter(dbCommand, "@Selected", DbType.Boolean, cardRange.Selected);
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, cardRange.PlayerID);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, cardRange.CreatedBy);
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, cardRange.CreatedDate);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, cardRange.UpdatedBy);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, cardRange.UpdatedDate);
               ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "GetCount", ex.Message);
            }
            return ds;
        }

        public DataSet GetFirst(CardRange cardRange)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRange_GetFirst");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, cardRange.ID);
                _db.AddInParameter(dbCommand, "@AccountID", DbType.AnsiString, cardRange.AccountID);
                _db.AddInParameter(dbCommand, "@CardRangeID", DbType.Int64, cardRange.CardRangeID);
                _db.AddInParameter(dbCommand, "@Selected", DbType.Boolean, cardRange.Selected);
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, cardRange.PlayerID);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, cardRange.CreatedBy);
                _db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, cardRange.CreatedDate);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, cardRange.UpdatedBy);
                _db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, cardRange.UpdatedDate);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "GetFirst", ex.Message);
            }
            return ds;
        }

        public DataSet Get_AllByIndex(CardRange cardRange,int pageindex,int pagesize)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CardRange_GetByIndex");
                _db.AddInParameter(dbCommand, "@CardRangeID", DbType.Int64, cardRange.CardRangeID);
                _db.AddInParameter(dbCommand, "@PageIndex", DbType.Int32 , pageindex);
                _db.AddInParameter(dbCommand, "@PageSize", DbType.Int32, pagesize);
                
                ds = db.ExecuteDataSet(dbCommand);
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CommentDAL", "Get_All", ex.Message);
            }
            return ds;
        }


        #endregion CRUD Operations
    }
}
